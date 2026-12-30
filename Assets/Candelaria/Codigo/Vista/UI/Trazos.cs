using System;

namespace Cande.Vista
{
    /// <summary>Color de 8 bits por canal, sin depender de Unity.</summary>
    public struct Tinta
    {
        public byte R, G, B, A;
        public Tinta(int r, int g, int b, int a = 255) { R = (byte)Mate.Limitar(r, 0, 255); G = (byte)Mate.Limitar(g, 0, 255); B = (byte)Mate.Limitar(b, 0, 255); A = (byte)Mate.Limitar(a, 0, 255); }
        /// <summary>"#rrggbb" o "#rrggbbaa". Si no se entiende, crema.</summary>
        public static Tinta Hex(string h)
        {
            if (string.IsNullOrEmpty(h)) return new Tinta(253, 243, 214); int i = h[0] == '#' ? 1 : 0; if (h.Length - i < 6) return new Tinta(253, 243, 214);
            return new Tinta(Par(h, i), Par(h, i + 2), Par(h, i + 4), h.Length - i >= 8 ? Par(h, i + 6) : 255);
        }
        static int Par(string h, int i) { return Dig(h[i]) * 16 + Dig(h[i + 1]); }
        static int Dig(char c) { return c >= '0' && c <= '9' ? c - '0' : c >= 'a' && c <= 'f' ? c - 'a' + 10 : c >= 'A' && c <= 'F' ? c - 'A' + 10 : 0; }
        public Tinta Con(float alfa) { return new Tinta(R, G, B, (int)(A * Mate.Uno(alfa) + 0.5f)); }
        public static Tinta Mezcla(Tinta a, Tinta b, float t) { t = Mate.Uno(t); return new Tinta((int)(a.R + (b.R - a.R) * t + 0.5f), (int)(a.G + (b.G - a.G) * t + 0.5f), (int)(a.B + (b.B - a.B) * t + 0.5f), (int)(a.A + (b.A - a.A) * t + 0.5f)); }
        public Tinta Claro(float t) { return Mezcla(this, new Tinta(255, 250, 235, A), t); }
        public Tinta Oscuro(float t) { return Mezcla(this, new Tinta(8, 7, 14, A), t); }
        public float Luz { get { return (R * 0.299f + G * 0.587f + B * 0.114f) / 255f; } }
    }

    /// <summary>
    /// Pincel que arma triángulos con bordes suaves (una orilla transparente de un pixel). C# puro: UI Toolkit copia los arreglos a una malla y las
    /// herramientas los dibujan sin Unity. Eje Y hacia abajo. No pide memoria una vez que los arreglos crecieron.
    /// </summary>
    public sealed class Trazos
    {
        public float[] X = new float[1024], Y = new float[1024]; public Tinta[] C = new Tinta[1024]; public ushort[] I = new ushort[4096]; public int Nv, Ni;
        /// <summary>Coordenadas de textura (0..1, V hacia arriba). Solo valen en los tramos con foto.</summary>
        public float[] U = new float[1024], Vt = new float[1024];
        /// <summary>Tramos: desde CorteV/CorteI manda la foto CorteF (-1 = colores planos). Si Nc es 0 es todo plano.</summary>
        public readonly int[] CorteV = new int[130], CorteI = new int[130], CorteF = new int[130]; public int Nc;
        /// <summary>Ancho de la orilla suave, en unidades de dibujo antes de transformar.</summary>
        public float Pluma = 1f;
        const int Tope = 64000;
        float a = 1f, b, c, d = 1f, e, f;                         // matriz: x' = a x + c y + e ; y' = b x + d y + f
        readonly float[] pila = new float[6 * 24]; int np; float esc = 1f;
        float[] px = new float[256], py = new float[256]; int n; bool llena;

        public void Limpiar() { Nv = Ni = Nc = 0; a = d = 1f; b = c = e = f = 0f; np = 0; esc = 1f; llena = false; Alfa = 1f; }
        /// <summary>Multiplica el alfa de todo lo que se dibuje desde ahora.</summary>
        public float Alfa = 1f;

        // ---------- transformaciones ----------
        public void Guardar() { if (np >= 24) return; int k = np++ * 6; pila[k] = a; pila[k + 1] = b; pila[k + 2] = c; pila[k + 3] = d; pila[k + 4] = e; pila[k + 5] = f; }
        public void Volver() { if (np <= 0) return; int k = --np * 6; a = pila[k]; b = pila[k + 1]; c = pila[k + 2]; d = pila[k + 3]; e = pila[k + 4]; f = pila[k + 5]; Escala(); }
        void Escala() { esc = Math.Max(0.0001f, (float)Math.Sqrt(Math.Abs(a * d - b * c))); }
        public void Mover(float x, float y) { e += a * x + c * y; f += b * x + d * y; }
        public void Escalar(float s) { Escalar(s, s); }
        public void Escalar(float sx, float sy) { a *= sx; b *= sx; c *= sy; d *= sy; Escala(); }
        public void Girar(float grados) { float r = grados * Mate.PI / 180f, co = Mate.Cos(r), se = Mate.Sen(r), na = a * co + c * se, nb = b * co + d * se, nc = c * co - a * se, nd = d * co - b * se; a = na; b = nb; c = nc; d = nd; }
        float Orilla { get { return Pluma / esc; } }

        // ---------- base ----------
        int V(float x, float y, Tinta t)
        {
            if (Nv >= Tope) { llena = true; return 0; }
            if (Nv == X.Length) { int m = Nv * 2; Array.Resize(ref X, m); Array.Resize(ref Y, m); Array.Resize(ref C, m); Array.Resize(ref U, m); Array.Resize(ref Vt, m); }
            if (Alfa < 1f) t = t.Con(Alfa); X[Nv] = a * x + c * y + e; Y[Nv] = b * x + d * y + f; C[Nv] = t; return Nv++;
        }
        void Tri(int i, int j, int k)
        {
            if (llena) return; if (Ni + 3 > I.Length) Array.Resize(ref I, I.Length * 2);
            float cr = (X[j] - X[i]) * (Y[k] - Y[i]) - (Y[j] - Y[i]) * (X[k] - X[i]); if (cr < 0f) { int q = j; j = k; k = q; }   // siempre horario en pantalla
            I[Ni++] = (ushort)i; I[Ni++] = (ushort)j; I[Ni++] = (ushort)k;
        }
        void P(float x, float y) { if (n == px.Length) { Array.Resize(ref px, n * 2); Array.Resize(ref py, n * 2); } px[n] = x; py[n++] = y; }

        /// <summary>Triángulo suelto con un color por punta, sin orilla suave.</summary>
        public void Triangulo(float x0, float y0, float x1, float y1, float x2, float y2, Tinta c0, Tinta c1, Tinta c2) { int i = V(x0, y0, c0), j = V(x1, y1, c1), k = V(x2, y2, c2); Tri(i, j, k); }
        public void Triangulo(float x0, float y0, float x1, float y1, float x2, float y2, Tinta t) { n = 0; P(x0, y0); P(x1, y1); P(x2, y2); Rellenar(t, t); }
        /// <summary>Rectángulo con un color por esquina (degradado), sin orilla suave: arriba izq, arriba der, abajo der, abajo izq.</summary>
        public void Degradado(float x, float y, float w, float h, Tinta ai, Tinta ad, Tinta bd, Tinta bi) { int i = V(x, y, ai), j = V(x + w, y, ad), k = V(x + w, y + h, bd), l = V(x, y + h, bi); Tri(i, j, k); Tri(i, k, l); }
        public void Degradado(float x, float y, float w, float h, Tinta arriba, Tinta abajo) { Degradado(x, y, w, h, arriba, arriba, abajo, abajo); }

        // contorno convexo en px/py -> relleno con orilla suave; el color puede ir en degradado vertical
        void Rellenar(Tinta arriba, Tinta abajo)
        {
            if (n < 3) return; float cx = 0f, cy = 0f, y0 = 1e9f, y1 = -1e9f; for (int i = 0; i < n; i++) { cx += px[i]; cy += py[i]; if (py[i] < y0) y0 = py[i]; if (py[i] > y1) y1 = py[i]; }
            cx /= n; cy /= n; float o = Orilla * 0.5f, al = Math.Max(1e-4f, y1 - y0); bool deg = arriba.R != abajo.R || arriba.G != abajo.G || arriba.B != abajo.B || arriba.A != abajo.A;
            int ce = V(cx, cy, deg ? Tinta.Mezcla(arriba, abajo, (cy - y0) / al) : arriba), b0 = Nv;
            float ar = 0f; for (int i = 0; i < n; i++) { int j = i + 1 == n ? 0 : i + 1; ar += px[i] * py[j] - px[j] * py[i]; }
            float sg = ar >= 0f ? 1f : -1f;
            for (int i = 0; i < n; i++)
            {
                int h = i == 0 ? n - 1 : i - 1, j = i + 1 == n ? 0 : i + 1; float nx, ny; Normal(px[h], py[h], px[i], py[i], px[j], py[j], sg, out nx, out ny);
                Tinta t = deg ? Tinta.Mezcla(arriba, abajo, (py[i] - y0) / al) : arriba; V(px[i] - nx * o, py[i] - ny * o, t); V(px[i] + nx * o, py[i] + ny * o, t.Con(0f));
            }
            for (int i = 0; i < n; i++) { int j = i + 1 == n ? 0 : i + 1, i0 = b0 + i * 2, j0 = b0 + j * 2; Tri(ce, i0, j0); Tri(i0, i0 + 1, j0 + 1); Tri(i0, j0 + 1, j0); }
        }
        static void Normal(float ax, float ay, float bx, float by, float cx, float cy, float sg, out float nx, out float ny)
        {
            float x1 = bx - ax, y1 = by - ay, x2 = cx - bx, y2 = cy - by, l1 = (float)Math.Sqrt(x1 * x1 + y1 * y1), l2 = (float)Math.Sqrt(x2 * x2 + y2 * y2);
            if (l1 > 1e-5f) { x1 /= l1; y1 /= l1; } if (l2 > 1e-5f) { x2 /= l2; y2 /= l2; }
            nx = (y1 + y2) * sg; ny = -(x1 + x2) * sg; float l = nx * nx + ny * ny; if (l < 0.05f) { nx = y1 * sg; ny = -x1 * sg; return; } float k = 2f / l; if (k > 3f) k = 3f; nx *= k; ny *= k;
        }

        // ---------- figuras ----------
        int Lados(float r, float esc) { return Mate.Limitar((int)(6f + 3.2f * (float)Math.Sqrt(Math.Max(1f, r * esc / Math.Max(0.1f, Pluma)))), 10, 96); }        // en 4K la pluma es más fina y hacen falta más lados
        public void Circulo(float x, float y, float r, Tinta t) { Elipse(x, y, r, r, 0f, t, t); }
        public void Elipse(float x, float y, float rx, float ry, Tinta t) { Elipse(x, y, rx, ry, 0f, t, t); }
        public void Elipse(float x, float y, float rx, float ry, float grados, Tinta arriba, Tinta abajo)
        { if (rx <= 0f || ry <= 0f) return; n = 0; int k = Lados(Math.Max(rx, ry), esc); float g = grados * Mate.PI / 180f, co = Mate.Cos(g), se = Mate.Sen(g); for (int i = 0; i < k; i++) { float q = i * Mate.DosPI / k, u = Mate.Cos(q) * rx, v = Mate.Sen(q) * ry; P(x + u * co - v * se, y + u * se + v * co); } Rellenar(arriba, abajo); }
        /// <summary>Superelipse: con pot 2 es elipse y con más se pone cuadradita. arribaAncha > 0 ensancha la mitad de arriba (cabeza de huevo).</summary>
        public void Huevo(float x, float y, float rx, float ry, float pot, float arribaAncha, Tinta arriba, Tinta abajo) { ContornoHuevo(x, y, rx, ry, pot, arribaAncha, 48); Rellenar(arriba, abajo); }
        void ContornoHuevo(float x, float y, float rx, float ry, float pot, float an, int k) { n = 0; for (int i = 0; i < k; i++) { float q = i * Mate.DosPI / k, u = Sup(Mate.Cos(q), pot), v = Sup(Mate.Sen(q), pot); P(x + u * rx * (1f - v * an), y + v * ry); } }
        static float Sup(float v, float pot) { return v < 0f ? -(float)Math.Pow(-v, 2f / pot) : (float)Math.Pow(v, 2f / pot); }
        /// <summary>Halo que se apaga hacia afuera.</summary>
        public void Halo(float x, float y, float rx, float ry, Tinta centro) { int k = Lados(Math.Max(rx, ry), esc), ce = V(x, y, centro), b0 = Nv; Tinta m = centro.Con(0.42f), z = centro.Con(0f); for (int i = 0; i < k; i++) { float q = i * Mate.DosPI / k, u = Mate.Cos(q), v = Mate.Sen(q); V(x + u * rx * 0.45f, y + v * ry * 0.45f, m); V(x + u * rx, y + v * ry, z); } for (int i = 0; i < k; i++) { int j = (i + 1) % k, i0 = b0 + i * 2, j0 = b0 + j * 2; Tri(ce, i0, j0); Tri(i0, i0 + 1, j0 + 1); Tri(i0, j0 + 1, j0); } }
        public void Rect(float x, float y, float w, float h, Tinta t) { n = 0; P(x, y); P(x + w, y); P(x + w, y + h); P(x, y + h); Rellenar(t, t); }
        public void RectRedondo(float x, float y, float w, float h, float r, Tinta t) { RectRedondo(x, y, w, h, r, t, t); }
        public void RectRedondo(float x, float y, float w, float h, float r, Tinta arriba, Tinta abajo) { if (w <= 0f || h <= 0f) return; Contorno(x, y, w, h, r); Rellenar(arriba, abajo); }
        void Contorno(float x, float y, float w, float h, float r)
        {
            n = 0; r = Math.Min(r, Math.Min(w, h) * 0.5f); if (r < 0.01f) { P(x, y); P(x + w, y); P(x + w, y + h); P(x, y + h); return; }
            int k = Mate.Limitar((int)(2f + 1.1f * (float)Math.Sqrt(r * esc / Math.Max(0.1f, Pluma))), 3, 24); for (int q = 0; q < 4; q++) { float ox = q == 0 || q == 3 ? x + w - r : x + r, oy = q < 2 ? y + h - r : y + r; for (int i = 0; i <= k; i++) { float g = (q + (float)i / k) * Mate.PI * 0.5f, ax = ox + Mate.Cos(g) * r, ay = oy + Mate.Sen(g) * r; if (n > 0 && Math.Abs(px[n - 1] - ax) + Math.Abs(py[n - 1] - ay) < 0.002f) continue; P(ax, ay); } } if (n > 1 && Math.Abs(px[n - 1] - px[0]) + Math.Abs(py[n - 1] - py[0]) < 0.002f) n--;        // sin puntos repetidos: dejaban una rayita en las píldoras transparentes
        }
        /// <summary>
        /// Una foto cuadrada (número que entiende quien sube la malla) recortada en un rectángulo redondo; con r = la mitad del lado es un círculo.
        /// La foto cubre todo el rectángulo sin deformarse. zoom mayor que 1 acerca; cy corre el centro hacia abajo (fracción de la foto). tinta multiplica.
        /// </summary>
        public void Foto(int foto, float x, float y, float w, float h, float r, Tinta tinta, float zoom = 1f, float cy = 0f)
        {
            if (w <= 0f || h <= 0f || Nc > 126) return; Contorno(x, y, w, h, r); Corte(foto); float mx = x + w * 0.5f, my = y + h * 0.5f, k = 1f / (Math.Max(w, h) * Math.Max(0.01f, zoom)), o = Orilla * 0.5f; int m = n, ce = Nv; Uv(V(mx, my, tinta), 0.5f, 0.5f - cy); int b0 = Nv; Tinta z = tinta.Con(0f);
            for (int i = 0; i < m; i++) { int p = i == 0 ? m - 1 : i - 1, j = i + 1 == m ? 0 : i + 1; float nx, ny; Normal(px[p], py[p], px[i], py[i], px[j], py[j], 1f, out nx, out ny); float ax = px[i] - nx * o, ay = py[i] - ny * o, bx = px[i] + nx * o, by = py[i] + ny * o; Uv(V(ax, ay, tinta), 0.5f + (ax - mx) * k, 0.5f - (ay - my) * k - cy); Uv(V(bx, by, z), 0.5f + (bx - mx) * k, 0.5f - (by - my) * k - cy); }
            for (int i = 0; i < m; i++) { int j = i + 1 == m ? 0 : i + 1, i0 = b0 + i * 2, j0 = b0 + j * 2; Tri(ce, i0, j0); Tri(i0, i0 + 1, j0 + 1); Tri(i0, j0 + 1, j0); } Corte(-1);
        }
        void Uv(int i, float u, float v) { U[i] = Mate.Uno(u); Vt[i] = Mate.Uno(v); }
        void Corte(int foto) { if (Nc == 0 && (Nv > 0 || foto < 0)) { CorteV[0] = CorteI[0] = 0; CorteF[0] = -1; Nc = 1; } if (Nc > 0 && CorteV[Nc - 1] == Nv) { CorteF[Nc - 1] = foto; return; } CorteV[Nc] = Nv; CorteI[Nc] = Ni; CorteF[Nc++] = foto; }
        /// <summary>Borde de un rectángulo redondo, por dentro.</summary>
        public void Marco(float x, float y, float w, float h, float r, float ancho, Tinta t) { Contorno(x + ancho * 0.5f, y + ancho * 0.5f, w - ancho, h - ancho, Math.Max(0f, r - ancho * 0.5f)); Trazar(ancho, t, true); }
        /// <summary>Sombra suave de un rectángulo redondo.</summary>
        public void Sombra(float x, float y, float w, float h, float r, float difusa, Tinta t)
        {
            Contorno(x, y, w, h, Math.Max(r, 2f)); int b0 = Nv, m = n; float cx = x + w * 0.5f, cy = y + h * 0.5f; int ce = V(cx, cy, t); b0 = Nv; Tinta q = t.Con(0.38f), z = t.Con(0f);
            for (int i = 0; i < m; i++) { int p = i == 0 ? m - 1 : i - 1, j = i + 1 == m ? 0 : i + 1; float nx, ny; Normal(px[p], py[p], px[i], py[i], px[j], py[j], 1f, out nx, out ny); float l = (float)Math.Sqrt(nx * nx + ny * ny); nx /= l; ny /= l; V(px[i] - nx * difusa * 0.35f, py[i] - ny * difusa * 0.35f, t); V(px[i] + nx * difusa * 0.35f, py[i] + ny * difusa * 0.35f, q); V(px[i] + nx * difusa, py[i] + ny * difusa, z); }
            for (int i = 0; i < m; i++) { int j = i + 1 == m ? 0 : i + 1, i0 = b0 + i * 3, j0 = b0 + j * 3; Tri(ce, i0, j0); for (int s = 0; s < 2; s++) { Tri(i0 + s, i0 + s + 1, j0 + s + 1); Tri(i0 + s, j0 + s + 1, j0 + s); } }
        }

        // ---------- lineas ----------
        public void Linea(float x0, float y0, float x1, float y1, float ancho, Tinta t) { n = 0; P(x0, y0); P(x1, y1); Trazar(ancho, t, false); Puntas(ancho, t); }
        public void Arco(float x, float y, float r, float ancho, float g0, float g1, Tinta t, bool puntas = true) { ArcoE(x, y, r, r, ancho, g0, g1, t, puntas); }
        /// <summary>Grados: 0 a la derecha, crecen en sentido horario (Y hacia abajo).</summary>
        public void ArcoE(float x, float y, float rx, float ry, float ancho, float g0, float g1, Tinta t, bool puntas = true)
        {
            float da = g1 - g0; if (Math.Abs(da) < 0.05f) return; bool todo = Math.Abs(da) >= 359.9f; n = 0; int k = Math.Max(2, (int)(Lados(Math.Max(rx, ry), esc) * 1.3f * Math.Min(1f, Math.Abs(da) / 360f)) + 2); int m = todo ? k : k + 1;
            for (int i = 0; i < m; i++) { float q = (g0 + da * i / k) * Mate.PI / 180f; P(x + Mate.Cos(q) * rx, y + Mate.Sen(q) * ry); } Trazar(ancho, t, todo); if (puntas && !todo) Puntas(ancho, t);
        }
        public void Anillo(float x, float y, float r, float ancho, Tinta t) { Arco(x, y, r, ancho, 0f, 360f, t, false); }
        /// <summary>Curva de Bézier cúbica.</summary>
        public void Curva(float x0, float y0, float x1, float y1, float x2, float y2, float x3, float y3, float ancho, Tinta t) { n = 0; for (int i = 0; i <= 16; i++) { float q = i / 16f, u = 1f - q; P(u * u * u * x0 + 3f * u * u * q * x1 + 3f * u * q * q * x2 + q * q * q * x3, u * u * u * y0 + 3f * u * u * q * y1 + 3f * u * q * q * y2 + q * q * q * y3); } Trazar(ancho, t, false); Puntas(ancho, t); }
        /// <summary>Línea quebrada con puntos x,y,x,y…</summary>
        public void Quebrada(float[] xy, int puntos, float ancho, Tinta t, bool cerrada = false) { n = 0; for (int i = 0; i < puntos; i++) P(xy[i * 2], xy[i * 2 + 1]); Trazar(ancho, t, cerrada); if (!cerrada) Puntas(ancho, t); }
        void Puntas(float ancho, Tinta t) { float x0 = px[0], y0 = py[0], x1 = px[n - 1], y1 = py[n - 1], ux = px[1] - x0, uy = py[1] - y0, vx = x1 - px[n - 2], vy = y1 - py[n - 2]; Media(x0, y0, -ux, -uy, ancho, t); Media(x1, y1, vx, vy, ancho, t); }
        void Media(float x, float y, float dx, float dy, float ancho, Tinta t)
        {
            float l = (float)Math.Sqrt(dx * dx + dy * dy); if (l < 1e-5f) { dx = 1f; dy = 0f; } else { dx /= l; dy /= l; } float o = Orilla * 0.5f, r0 = Math.Max(0f, ancho * 0.5f - o), r1 = ancho * 0.5f + o; int k = Mate.Limitar((int)(2f + (float)Math.Sqrt(ancho * esc) * 1.4f), 3, 12), ce = V(x, y, t), b0 = Nv; Tinta z = t.Con(0f);
            for (int i = 0; i <= k; i++) { float q = ((float)i / k - 0.5f) * Mate.PI, co = Mate.Cos(q), se = Mate.Sen(q), ux = dx * co - dy * se, uy = dx * se + dy * co; V(x + ux * r0, y + uy * r0, t); V(x + ux * r1, y + uy * r1, z); }
            for (int i = 0; i < k; i++) { int i0 = b0 + i * 2, j0 = i0 + 2; Tri(ce, i0, j0); Tri(i0, i0 + 1, j0 + 1); Tri(i0, j0 + 1, j0); }
        }
        // cinta sobre los puntos px/py con orilla a los dos lados
        void Trazar(float ancho, Tinta t, bool cerrada)
        {
            if (n < 2) return; float o = Orilla * 0.5f, w0 = Math.Max(0f, ancho * 0.5f - o), w1 = ancho * 0.5f + o; int b0 = Nv; Tinta z = t.Con(0f); if (ancho < Orilla) t = t.Con(ancho / Orilla);
            for (int i = 0; i < n; i++)
            {
                int h = i == 0 ? cerrada ? n - 1 : 0 : i - 1, j = i + 1 == n ? cerrada ? 0 : i : i + 1; float nx, ny; Normal(px[h], py[h], px[i], py[i], px[j], py[j], 1f, out nx, out ny); if (!cerrada && (i == 0 || i == n - 1)) { float l = (float)Math.Sqrt(nx * nx + ny * ny); if (l > 1e-4f) { nx /= l; ny /= l; } }
                V(px[i] + nx * w1, py[i] + ny * w1, z); V(px[i] + nx * w0, py[i] + ny * w0, t); V(px[i] - nx * w0, py[i] - ny * w0, t); V(px[i] - nx * w1, py[i] - ny * w1, z);
            }
            int m = cerrada ? n : n - 1; for (int i = 0; i < m; i++) { int j = i + 1 == n ? 0 : i + 1, i0 = b0 + i * 4, j0 = b0 + j * 4; for (int s = 0; s < 3; s++) { Tri(i0 + s, i0 + s + 1, j0 + s + 1); Tri(i0 + s, j0 + s + 1, j0 + s); } }
        }

        // ---------- poligonos ----------
        /// <summary>Polígono convexo con puntos x,y,x,y…</summary>
        public void Convexo(Tinta t, params float[] xy) { n = 0; for (int i = 0; i + 1 < xy.Length; i += 2) P(xy[i], xy[i + 1]); Rellenar(t, t); }
        // los mas usados van sin params para no botar arreglos
        public void Convexo(Tinta t, float a0, float b0, float a1, float b1, float a2, float b2) { n = 0; P(a0, b0); P(a1, b1); P(a2, b2); Rellenar(t, t); }
        public void Convexo(Tinta t, float a0, float b0, float a1, float b1, float a2, float b2, float a3, float b3) { n = 0; P(a0, b0); P(a1, b1); P(a2, b2); P(a3, b3); Rellenar(t, t); }
        public void Convexo(Tinta t, float a0, float b0, float a1, float b1, float a2, float b2, float a3, float b3, float a4, float b4) { n = 0; P(a0, b0); P(a1, b1); P(a2, b2); P(a3, b3); P(a4, b4); Rellenar(t, t); }
        public void Convexo(Tinta arriba, Tinta abajo, float a0, float b0, float a1, float b1, float a2, float b2, float a3, float b3) { n = 0; P(a0, b0); P(a1, b1); P(a2, b2); P(a3, b3); Rellenar(arriba, abajo); }
        public void Convexo(Tinta arriba, Tinta abajo, params float[] xy) { n = 0; for (int i = 0; i + 1 < xy.Length; i += 2) P(xy[i], xy[i + 1]); Rellenar(arriba, abajo); }
        /// <summary>Estrella o engranaje: puntas alternadas entre dos radios.</summary>
        public void Estrella(float x, float y, int puntas, float r0, float r1, float grados, Tinta t) { n = 0; for (int i = 0; i < puntas * 2; i++) { float q = (grados - 90f) * Mate.PI / 180f + i * Mate.PI / puntas, r = i % 2 == 0 ? r0 : r1; P(x + Mate.Cos(q) * r, y + Mate.Sen(q) * r); } Rellenar(t, t); }

        /// <summary>Pelusa: mechones triangulares alrededor de una cabeza de huevo. semilla cambia el despeinado.</summary>
        public void Pelusa(float x, float y, float rx, float ry, float pot, float an, int mechones, float largo, int semilla, Tinta arriba, Tinta abajo, float mece)
        {
            uint s = (uint)semilla * 2654435761u + 12345u; float o = Orilla;
            for (int i = 0; i < mechones; i++)
            {
                s ^= s << 13; s ^= s >> 17; s ^= s << 5; float az = (s & 1023) / 1023f; s ^= s << 13; s ^= s >> 17; s ^= s << 5; float az2 = (s & 1023) / 1023f;
                float q = (i + (az - 0.5f) * 0.7f) * Mate.DosPI / mechones, u = Sup(Mate.Cos(q), pot), v = Sup(Mate.Sen(q), pot), bx = x + u * rx * (1f - v * an) * 0.97f, by = y + v * ry * 0.97f, l = largo * (0.6f + az2 * 0.7f), dq = Mate.DosPI / mechones * 0.95f;
                float nx = Mate.Cos(q), ny = Mate.Sen(q) * (ry / rx); float ln = (float)Math.Sqrt(nx * nx + ny * ny); nx /= ln; ny /= ln; float tx = -ny, ty = nx, an2 = Math.Min(rx, ry) * dq * 0.72f, cu = (az - 0.5f) * 0.9f + 0.25f + mece;
                Tinta t = Tinta.Mezcla(arriba, abajo, v * 0.5f + 0.5f); Triangulo(bx - tx * an2, by - ty * an2, bx + nx * l + tx * l * cu, by + ny * l + ty * l * cu, bx + tx * an2, by + ty * an2, t);
            }
        }
    }
}
