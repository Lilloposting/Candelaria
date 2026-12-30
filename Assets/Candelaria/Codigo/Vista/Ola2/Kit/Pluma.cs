using System;

namespace Cande.Vista.Ola2
{
    /// <summary>Color de 8 bits, sin depender de Unity.</summary>
    public struct Tono
    {
        public byte R, G, B, A;
        public Tono(int r, int g, int b, int a = 255) { R = (byte)Mate.Limitar(r, 0, 255); G = (byte)Mate.Limitar(g, 0, 255); B = (byte)Mate.Limitar(b, 0, 255); A = (byte)Mate.Limitar(a, 0, 255); }
        public Tono(uint rgb) { R = (byte)(rgb >> 16); G = (byte)(rgb >> 8); B = (byte)rgb; A = 255; }
        /// <summary>"#rrggbb"; si no se entiende, crema.</summary>
        public static Tono Hex(string h)
        {
            uint n; int i = !string.IsNullOrEmpty(h) && h[0] == '#' ? 1 : 0; if (h == null || h.Length - i < 6 || !uint.TryParse(h.Substring(i, 6), System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out n)) return Crema;
            return new Tono(n);
        }
        public Tono Con(float alfa) { return new Tono(R, G, B, (int)(A * Mate.Uno(alfa) + 0.5f)); }
        public static Tono Mezcla(Tono a, Tono b, float t) { t = Mate.Uno(t); return new Tono((int)(a.R + (b.R - a.R) * t + 0.5f), (int)(a.G + (b.G - a.G) * t + 0.5f), (int)(a.B + (b.B - a.B) * t + 0.5f), (int)(a.A + (b.A - a.A) * t + 0.5f)); }
        public Tono Claro(float t) { return Mezcla(this, new Tono(255, 250, 235, A), t); }
        public Tono Oscuro(float t) { return Mezcla(this, new Tono(8, 7, 14, A), t); }
        public float Luz { get { return (R * 0.299f + G * 0.587f + B * 0.114f) / 255f; } }
        /// <summary>Aclara los colores oscuros para que se lean sobre la noche.</summary>
        public Tono Legible { get { float l = Luz; return l < 0.5f ? Claro((0.5f - l) * 1.1f) : this; } }

        public static readonly Tono Crema = new Tono(0xfdf3d6), Ambar = new Tono(0xfdb43a), Rosa = new Tono(0xff5fa2), Verde = new Tono(0x7ed07f), Rojo = new Tono(0xf2614c), Noche = new Tono(0x141218), Cafe = new Tono(0x3a1f0c), Celeste = new Tono(0x6fb4ff), Morado = new Tono(0x5b2a86);
    }

    /// <summary>Dibuja figuras con orilla suave como triángulos. C# puro: UI Toolkit copia los arreglos a su malla. Y crece hacia abajo. No pide memoria una vez que los arreglos crecieron.</summary>
    public sealed class Pluma
    {
        public float[] X = new float[1024], Y = new float[1024]; public Tono[] C = new Tono[1024]; public ushort[] I = new ushort[4096]; public int Nv, Ni;
        /// <summary>Unidades que mide un pixel: el ancho de la orilla suave.</summary>
        public float Pixel = 1f;
        /// <summary>Multiplica la opacidad de lo que se dibuje desde ahora.</summary>
        public float Alfa = 1f;
        float a = 1f, b, c, d = 1f, e, f, esc = 1f; readonly float[] pila = new float[6 * 24]; int np, n; float[] px = new float[128], py = new float[128];
        /// <summary>Recorte rectangular (lo usan los rodillos). Solo sirve sin giros.</summary>
        float rx0 = -1e9f, ry0 = -1e9f, rx1 = 1e9f, ry1 = 1e9f;

        public void Limpiar() { Nv = Ni = np = 0; a = d = esc = Alfa = 1f; b = c = e = f = 0f; SinRecorte(); }
        public void Guardar() { if (np >= 24) return; int k = np++ * 6; pila[k] = a; pila[k + 1] = b; pila[k + 2] = c; pila[k + 3] = d; pila[k + 4] = e; pila[k + 5] = f; }
        public void Volver() { if (np <= 0) return; int k = --np * 6; a = pila[k]; b = pila[k + 1]; c = pila[k + 2]; d = pila[k + 3]; e = pila[k + 4]; f = pila[k + 5]; Medir(); }
        void Medir() { esc = Math.Max(1e-4f, (float)Math.Sqrt(Math.Abs(a * d - b * c))); }
        public void Mover(float x, float y) { e += a * x + c * y; f += b * x + d * y; }
        public void Escalar(float sx, float sy) { a *= sx; b *= sx; c *= sy; d *= sy; Medir(); }
        public void Escalar(float s) { Escalar(s, s); }
        public void Girar(float grados) { float r = grados * Mate.PI / 180f, co = Mate.Cos(r), se = Mate.Sen(r), na = a * co + c * se, nb = b * co + d * se, nc = c * co - a * se, nd = d * co - b * se; a = na; b = nb; c = nc; d = nd; }
        /// <summary>Aplasta contra este rectángulo todo lo que se salga (en coordenadas ya movidas).</summary>
        public void Recortar(float x, float y, float w, float h) { rx0 = a * x + e; ry0 = d * y + f; rx1 = a * (x + w) + e; ry1 = d * (y + h) + f; }
        public void SinRecorte() { rx0 = ry0 = -1e9f; rx1 = ry1 = 1e9f; }

        int V(float x, float y, Tono t)
        {
            if (Nv >= 64000) return 0; if (Nv == X.Length) { int m = Nv * 2; Array.Resize(ref X, m); Array.Resize(ref Y, m); Array.Resize(ref C, m); }
            if (Alfa < 1f) t = t.Con(Alfa); X[Nv] = Mate.Limitar(a * x + c * y + e, rx0, rx1); Y[Nv] = Mate.Limitar(b * x + d * y + f, ry0, ry1); C[Nv] = t; return Nv++;
        }
        void Tri(int i, int j, int k)
        {
            if (Nv >= 64000) return; float cr = (X[j] - X[i]) * (Y[k] - Y[i]) - (Y[j] - Y[i]) * (X[k] - X[i]); if (Math.Abs(cr) < 1e-7f) return; if (cr < 0f) { int q = j; j = k; k = q; }        // siempre horario en pantalla
            if (Ni + 3 > I.Length) Array.Resize(ref I, I.Length * 2); I[Ni++] = (ushort)i; I[Ni++] = (ushort)j; I[Ni++] = (ushort)k;
        }
        void P(float x, float y) { if (n == px.Length) { Array.Resize(ref px, n * 2); Array.Resize(ref py, n * 2); } px[n] = x; py[n++] = y; }
        static int Lados(float r) { return Mate.Limitar((int)(8f + 3f * (float)Math.Sqrt(Math.Max(1f, r))), 12, 72); }
        void Normal(int i, bool cerrada, out float nx, out float ny)
        {
            int h = i > 0 ? i - 1 : cerrada ? n - 1 : 0, j = i + 1 < n ? i + 1 : cerrada ? 0 : n - 1; float x1 = px[i] - px[h], y1 = py[i] - py[h], x2 = px[j] - px[i], y2 = py[j] - py[i], l1 = (float)Math.Sqrt(x1 * x1 + y1 * y1), l2 = (float)Math.Sqrt(x2 * x2 + y2 * y2);
            if (l1 > 1e-5f) { x1 /= l1; y1 /= l1; } if (l2 > 1e-5f) { x2 /= l2; y2 /= l2; } nx = y1 + y2; ny = -(x1 + x2); float l = nx * nx + ny * ny; if (l < 0.05f || !cerrada && (i == 0 || i == n - 1)) { nx = l1 > 1e-5f ? y1 : y2; ny = l1 > 1e-5f ? -x1 : -x2; return; } float k = Math.Min(3f, 2f / l); nx *= k; ny *= k;
        }
        void Rellenar(Tono arriba, Tono abajo)
        {
            if (n < 3) return; float cx = 0f, cy = 0f, y0 = 1e9f, y1 = -1e9f, ar = 0f; for (int i = 0; i < n; i++) { int j = i + 1 < n ? i + 1 : 0; cx += px[i]; cy += py[i]; y0 = Math.Min(y0, py[i]); y1 = Math.Max(y1, py[i]); ar += px[i] * py[j] - px[j] * py[i]; }
            cx /= n; cy /= n; float al = Math.Max(1e-4f, y1 - y0), o = Pixel / esc * 0.5f, sg = ar >= 0f ? 1f : -1f; int ce = V(cx, cy, Tono.Mezcla(arriba, abajo, (cy - y0) / al)), b0 = Nv;
            for (int i = 0; i < n; i++) { float nx, ny; Normal(i, true, out nx, out ny); nx *= sg * o; ny *= sg * o; Tono t = Tono.Mezcla(arriba, abajo, (py[i] - y0) / al); V(px[i] - nx, py[i] - ny, t); V(px[i] + nx, py[i] + ny, t.Con(0f)); }
            for (int i = 0; i < n; i++) { int i0 = b0 + i * 2, j0 = b0 + (i + 1 < n ? i + 1 : 0) * 2; Tri(ce, i0, j0); Tri(i0, i0 + 1, j0 + 1); Tri(i0, j0 + 1, j0); }
        }
        void Trazar(float ancho, Tono t, bool cerrada)
        {
            if (n < 2) return; float o = Pixel / esc * 0.5f, w0 = Math.Max(0f, ancho * 0.5f - o), w1 = ancho * 0.5f + o; int b0 = Nv; Tono z = t.Con(0f);
            for (int i = 0; i < n; i++) { float nx, ny; Normal(i, cerrada, out nx, out ny); V(px[i] + nx * w1, py[i] + ny * w1, z); V(px[i] + nx * w0, py[i] + ny * w0, t); V(px[i] - nx * w0, py[i] - ny * w0, t); V(px[i] - nx * w1, py[i] - ny * w1, z); }
            for (int i = 0; i < (cerrada ? n : n - 1); i++) { int i0 = b0 + i * 4, j0 = b0 + (i + 1 < n ? i + 1 : 0) * 4; for (int s = 0; s < 3; s++) { Tri(i0 + s, i0 + s + 1, j0 + s + 1); Tri(i0 + s, j0 + s + 1, j0 + s); } }
        }

        // ---------- figuras ----------
        public void Circulo(float x, float y, float r, Tono t) { Elipse(x, y, r, r, t, t); }
        public void Elipse(float x, float y, float rx, float ry, Tono arriba, Tono abajo, float grados = 0f)
        { if (rx <= 0f || ry <= 0f) return; n = 0; int k = Lados(Math.Max(rx, ry) * esc); float g = grados * Mate.PI / 180f, co = Mate.Cos(g), se = Mate.Sen(g); for (int i = 0; i < k; i++) { float q = i * Mate.DosPI / k, u = Mate.Cos(q) * rx, v = Mate.Sen(q) * ry; P(x + u * co - v * se, y + u * se + v * co); } Rellenar(arriba, abajo); }
        public void Rect(float x, float y, float w, float h, Tono arriba, Tono abajo, float r = 0f)
        {
            if (w <= 0f || h <= 0f) return; n = 0; r = Math.Min(r, Math.Min(w, h) * 0.5f); if (r < 0.01f) { P(x, y); P(x + w, y); P(x + w, y + h); P(x, y + h); } else Contorno(x, y, w, h, r); Rellenar(arriba, abajo);
        }
        public void Rect(float x, float y, float w, float h, Tono t, float r = 0f) { Rect(x, y, w, h, t, t, r); }
        void Contorno(float x, float y, float w, float h, float r) { n = 0; int k = Mate.Limitar((int)(2f + (float)Math.Sqrt(r * esc)), 3, 12); for (int q = 0; q < 4; q++) { float ox = q == 0 || q == 3 ? x + w - r : x + r, oy = q < 2 ? y + h - r : y + r; for (int i = 0; i <= k; i++) { float g = (q + (float)i / k) * Mate.PI * 0.5f; P(ox + Mate.Cos(g) * r, oy + Mate.Sen(g) * r); } } }
        public void Marco(float x, float y, float w, float h, float r, float ancho, Tono t) { Contorno(x + ancho * 0.5f, y + ancho * 0.5f, w - ancho, h - ancho, Math.Max(0.5f, r - ancho * 0.5f)); Trazar(ancho, t, true); }
        /// <summary>Halo que se apaga hacia afuera.</summary>
        public void Halo(float x, float y, float rx, float ry, Tono centro)
        { int k = Lados(Math.Max(rx, ry) * esc), ce = V(x, y, centro), b0 = Nv; Tono m = centro.Con(0.42f), z = centro.Con(0f); for (int i = 0; i < k; i++) { float q = i * Mate.DosPI / k, u = Mate.Cos(q), v = Mate.Sen(q); V(x + u * rx * 0.45f, y + v * ry * 0.45f, m); V(x + u * rx, y + v * ry, z); } for (int i = 0; i < k; i++) { int i0 = b0 + i * 2, j0 = b0 + (i + 1) % k * 2; Tri(ce, i0, j0); Tri(i0, i0 + 1, j0 + 1); Tri(i0, j0 + 1, j0); } }
        /// <summary>Rectángulo con un color por esquina: arriba izquierda, arriba derecha, abajo derecha, abajo izquierda.</summary>
        public void Degradado(float x, float y, float w, float h, Tono ai, Tono ad, Tono bd, Tono bi) { int i = V(x, y, ai), j = V(x + w, y, ad), k = V(x + w, y + h, bd), l = V(x, y + h, bi); Tri(i, j, k); Tri(i, k, l); }
        /// <summary>Franja entre una línea inclinada y un piso parejo: lo que queda debajo de una curva.</summary>
        public void Bajo(float x0, float y0, float x1, float y1, float piso, Tono arriba, Tono abajo) { int i = V(x0, y0, arriba), j = V(x1, y1, arriba), k = V(x1, piso, abajo), l = V(x0, piso, abajo); Tri(i, j, k); Tri(i, k, l); }
        public void Linea(float x0, float y0, float x1, float y1, float ancho, Tono t) { n = 0; P(x0, y0); P(x1, y1); Trazar(ancho, t, false); Circulo(x0, y0, ancho * 0.5f, t); Circulo(x1, y1, ancho * 0.5f, t); }
        /// <summary>Línea quebrada con puntos x,y,x,y…</summary>
        public void Quebrada(float[] xy, int puntos, float ancho, Tono t) { n = 0; for (int i = 0; i < puntos; i++) P(xy[i * 2], xy[i * 2 + 1]); Trazar(ancho, t, false); }
        /// <summary>Grados: 0 a la derecha, crecen en sentido horario.</summary>
        public void Arco(float x, float y, float r, float ancho, float g0, float g1, Tono t)
        { float da = g1 - g0; if (Math.Abs(da) < 0.05f) return; bool todo = Math.Abs(da) >= 359.9f; n = 0; int k = Math.Max(2, (int)(Lados(r * esc) * 1.2f * Math.Min(1f, Math.Abs(da) / 360f)) + 2); for (int i = 0; i < (todo ? k : k + 1); i++) { float q = (g0 + da * i / k) * Mate.PI / 180f; P(x + Mate.Cos(q) * r, y + Mate.Sen(q) * r); } Trazar(ancho, t, todo); }
        /// <summary>Porción de torta.</summary>
        public void Porcion(float x, float y, float r, float g0, float g1, Tono t) { n = 0; P(x, y); int k = Math.Max(2, (int)(Lados(r * esc) * Math.Abs(g1 - g0) / 360f) + 1); for (int i = 0; i <= k; i++) { float q = (g0 + (g1 - g0) * i / k) * Mate.PI / 180f; P(x + Mate.Cos(q) * r, y + Mate.Sen(q) * r); } Rellenar(t, t); }
        /// <summary>Polígono convexo con puntos x,y,x,y…</summary>
        public void Convexo(Tono arriba, Tono abajo, params float[] xy) { n = 0; for (int i = 0; i + 1 < xy.Length; i += 2) P(xy[i], xy[i + 1]); Rellenar(arriba, abajo); }
        public void Convexo(Tono t, params float[] xy) { Convexo(t, t, xy); }
        public void Estrella(float x, float y, int puntas, float r0, float r1, float grados, Tono t) { n = 0; for (int i = 0; i < puntas * 2; i++) { float q = (grados - 90f) * Mate.PI / 180f + i * Mate.PI / puntas, r = i % 2 == 0 ? r0 : r1; P(x + Mate.Cos(q) * r, y + Mate.Sen(q) * r); } Rellenar(t, t); }
    }
}
