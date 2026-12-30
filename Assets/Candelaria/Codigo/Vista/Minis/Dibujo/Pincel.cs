using System;
using System.Collections.Generic;

namespace Cande.Minijuegos
{
    public struct Tono
    {
        public byte R, G, B, A;
        public Tono(int r, int g, int b, int a = 255) { R = (byte)Mate.Limitar(r, 0, 255); G = (byte)Mate.Limitar(g, 0, 255); B = (byte)Mate.Limitar(b, 0, 255); A = (byte)Mate.Limitar(a, 0, 255); }
        public static Tono Hex(string h) { int v; if (string.IsNullOrEmpty(h) || h.Length < 7 || !int.TryParse(h.Substring(1, 6), System.Globalization.NumberStyles.HexNumber, null, out v)) return new Tono(200, 150, 100); return new Tono(v >> 16 & 255, v >> 8 & 255, v & 255); }
        public Tono Con(float alfa) { return new Tono(R, G, B, (int)(A * Mate.Uno(alfa) + 0.5f)); }
        public static Tono Mezcla(Tono a, Tono b, float t) { t = Mate.Uno(t); return new Tono((int)(a.R + (b.R - a.R) * t + 0.5f), (int)(a.G + (b.G - a.G) * t + 0.5f), (int)(a.B + (b.B - a.B) * t + 0.5f), (int)(a.A + (b.A - a.A) * t + 0.5f)); }
        public Tono Luz(float t) { return Mezcla(this, new Tono(255, 246, 224, A), t); }
        public Tono Sombra(float t) { return Mezcla(this, new Tono(30, 12, 34, A), t); }
        public float Brillo { get { return (R * 0.3f + G * 0.59f + B * 0.11f) / 255f; } }
    }

    /// <summary>Los colores de la noche: ciruela de fondo, ámbar de ampolleta y crema.</summary>
    public static class Pal
    {
        public static readonly Tono Noche = new Tono(38, 20, 44), Ciruela = new Tono(74, 34, 68), Vino = new Tono(122, 46, 66), Ladrillo = new Tono(186, 78, 58), Ambar = new Tono(255, 180, 62), Miel = new Tono(255, 212, 120), Crema = new Tono(255, 243, 214),
            Rojo = new Tono(242, 82, 66), Verde = new Tono(132, 214, 92), Turquesa = new Tono(72, 200, 186), Rosa = new Tono(255, 128, 150), Tinta = new Tono(44, 22, 38), Blanco = new Tono(255, 255, 255), Negro = new Tono(16, 8, 20);
    }

    public struct Letrero { public string S; public float X, Y, Tam, Esc, Giro, Alfa; public Tono C, Filo; public int Alinea; }

    /// <summary>Un nivel del dibujo: triángulos y, encima, sus textos. 0 = adentro del marco (se recorta), 1 = encima, 2 = encima de todo.</summary>
    public sealed class Capa
    {
        public float[] X = new float[4096], Y = new float[4096]; public Tono[] C = new Tono[4096]; public ushort[] I = new ushort[12288]; public int Nv, Ni; public readonly List<Letrero> Textos = new List<Letrero>();
        public void Limpiar() { Nv = Ni = 0; Textos.Clear(); }
    }

    /// <summary>
    /// Pincel que arma triángulos con la orilla suavizada, sin conocer Unity: el mismo dibujo se sube a UI Toolkit o se pinta en un navegador para revisarlo.
    /// Existe porque Painter2D recién aparece en 2022. Eje Y hacia abajo, lienzo de 1200 x 660. Los triángulos salen siempre en el sentido del reloj.
    /// </summary>
    public sealed class Pincel
    {
        public const int Tope = 60000; public readonly Capa[] Capas = { new Capa(), new Capa(), new Capa() }; Capa k;
        float a = 1f, b, c, d = 1f, e, f, esc = 1f, giro; readonly float[] pila = new float[8 * 32]; int np; float[] px = new float[512], py = new float[512]; int n;
        /// <summary>Multiplica la transparencia de todo lo que sigue.</summary>
        public float Alfa = 1f; public float Pluma = 1.2f;
        /// <summary>Doble visión de los cuerpos enteros: cuánto se corre la copia y qué tan fuerte se ve. La usa Muneco.Cuerpo.</summary>
        public float EcoX, EcoAlfa;
        public Pincel() { k = Capas[0]; }
        public void Limpiar() { foreach (Capa q in Capas) q.Limpiar(); k = Capas[0]; a = d = esc = Alfa = 1f; b = c = e = f = giro = 0f; np = 0; }
        public void Nivel(int i) { k = Capas[i]; }

        // ---------- transformaciones ----------
        public void Meter() { if (np >= 32) throw new InvalidOperationException("Meter sin Sacar"); int q = np++ * 8; pila[q] = a; pila[q + 1] = b; pila[q + 2] = c; pila[q + 3] = d; pila[q + 4] = e; pila[q + 5] = f; pila[q + 6] = giro; pila[q + 7] = Alfa; }
        public void Sacar() { int q = --np * 8; a = pila[q]; b = pila[q + 1]; c = pila[q + 2]; d = pila[q + 3]; e = pila[q + 4]; f = pila[q + 5]; giro = pila[q + 6]; Alfa = pila[q + 7]; Medir(); }
        public int Pendientes { get { return np; } }
        void Medir() { esc = Math.Max(0.0001f, (float)Math.Sqrt(Math.Abs(a * d - b * c))); }
        public void Mover(float x, float y) { e += a * x + c * y; f += b * x + d * y; }
        public void Escalar(float sx, float sy) { a *= sx; b *= sx; c *= sy; d *= sy; Medir(); }
        public void Escalar(float s) { Escalar(s, s); }
        /// <summary>Radianes, en el sentido del reloj.</summary>
        public void Girar(float r) { float co = Mate.Cos(r), se = Mate.Sen(r), na = a * co + c * se, nb = b * co + d * se, nc = c * co - a * se, nd = d * co - b * se; a = na; b = nb; c = nc; d = nd; giro += r; }

        // ---------- base ----------
        int V(float x, float y, Tono t)
        {
            if (k.Nv >= Tope) return 0; if (k.Nv == k.X.Length) { int m = k.Nv * 2; Array.Resize(ref k.X, m); Array.Resize(ref k.Y, m); Array.Resize(ref k.C, m); } if (Alfa < 1f) t = t.Con(Alfa); k.X[k.Nv] = a * x + c * y + e; k.Y[k.Nv] = b * x + d * y + f; k.C[k.Nv] = t; return k.Nv++;
        }
        void Tri(int i, int j, int l)
        {
            if (k.Nv >= Tope) return; if (k.Ni + 3 > k.I.Length) Array.Resize(ref k.I, k.I.Length * 2); float cr = (k.X[j] - k.X[i]) * (k.Y[l] - k.Y[i]) - (k.Y[j] - k.Y[i]) * (k.X[l] - k.X[i]); if (cr < 0f) { int q = j; j = l; l = q; }
            k.I[k.Ni++] = (ushort)i; k.I[k.Ni++] = (ushort)j; k.I[k.Ni++] = (ushort)l;
        }
        /// <summary>Agrega un punto al contorno que se está armando.</summary>
        public void P(float x, float y) { if (n == px.Length) { Array.Resize(ref px, n * 2); Array.Resize(ref py, n * 2); } px[n] = x; py[n++] = y; }
        void Normal(int i, float sg, out float nx, out float ny)
        {
            int h = i == 0 ? n - 1 : i - 1, j = i + 1 == n ? 0 : i + 1; float ux = px[i] - px[h], uy = py[i] - py[h], vx = px[j] - px[i], vy = py[j] - py[i], l = (float)Math.Sqrt(ux * ux + uy * uy) + 1e-6f, m = (float)Math.Sqrt(vx * vx + vy * vy) + 1e-6f; ux /= l; uy /= l; vx /= m; vy /= m;
            nx = uy + vy; ny = -(ux + vx); float q = (float)Math.Sqrt(nx * nx + ny * ny); if (q < 1e-4f) { nx = uy; ny = -ux; q = 1f; } nx /= q; ny /= q; float z = 1f / Math.Max(0.45f, nx * uy - ny * ux); nx *= z * sg; ny *= z * sg;
        }
        float Sentido() { float ar = 0f; for (int i = 0; i < n; i++) { int j = i + 1 == n ? 0 : i + 1; ar += px[i] * py[j] - px[j] * py[i]; } return ar >= 0f ? 1f : -1f; }
        /// <summary>Rellena el contorno desde su centro (sirve para convexos, estrellas y pelusas). Con dos colores hace degradado de arriba a abajo.</summary>
        public void Relleno(Tono arriba, Tono abajo)
        {
            if (n < 3) { n = 0; return; } float cx = 0f, cy = 0f, y0 = 1e9f, y1 = -1e9f; for (int i = 0; i < n; i++) { cx += px[i]; cy += py[i]; y0 = Math.Min(y0, py[i]); y1 = Math.Max(y1, py[i]); } cx /= n; cy /= n; float o = Pluma / esc * 0.5f, al = Math.Max(1e-4f, y1 - y0), sg = Sentido();
            int ce = V(cx, cy, Tono.Mezcla(arriba, abajo, (cy - y0) / al)), b0 = k.Nv;
            for (int i = 0; i < n; i++) { float nx, ny; Normal(i, sg, out nx, out ny); Tono t = Tono.Mezcla(arriba, abajo, (py[i] - y0) / al); V(px[i] - nx * o, py[i] - ny * o, t); V(px[i] + nx * o, py[i] + ny * o, t.Con(0f)); }
            for (int i = 0; i < n; i++) { int j = i + 1 == n ? 0 : i + 1, p = b0 + i * 2, q = b0 + j * 2; Tri(ce, p, q); Tri(p, p + 1, q + 1); Tri(p, q + 1, q); } n = 0;
        }
        public void Relleno(Tono t) { Relleno(t, t); }
        /// <summary>Línea por el contorno que se está armando. Los extremos de una abierta quedan redondos.</summary>
        public void Trazo(float ancho, Tono t, bool cerrado = false) { Trazo(ancho, ancho, t, cerrado); }
        public void Trazo(float ancho0, float ancho1, Tono t, bool cerrado = false)
        {
            int m = n; if (m < 2) { n = 0; return; } float o = Pluma / esc * 0.5f; int b0 = k.Nv;
            for (int i = 0; i < m; i++)
            {
                int h = i > 0 ? i - 1 : cerrado ? m - 1 : 0, j = i < m - 1 ? i + 1 : cerrado ? 0 : m - 1; float ux = px[i] - px[h], uy = py[i] - py[h], vx = px[j] - px[i], vy = py[j] - py[i], l = (float)Math.Sqrt(ux * ux + uy * uy), q = (float)Math.Sqrt(vx * vx + vy * vy); if (l < 1e-5f) { ux = vx; uy = vy; l = q; } if (q < 1e-5f) { vx = ux; vy = uy; q = l; } l = Math.Max(l, 1e-5f); q = Math.Max(q, 1e-5f);
                float nx = uy / l + vy / q, ny = -ux / l - vx / q, z = (float)Math.Sqrt(nx * nx + ny * ny); if (z < 0.2f) { nx = uy / l; ny = -ux / l; z = 1f; } nx /= z; ny /= z; float es = 1f / Math.Max(0.5f, nx * uy / l - ny * ux / l), w = Mate.Mezcla(ancho0, ancho1, m < 2 ? 0f : i / (float)(m - 1)) * 0.5f, r0 = Math.Max(0f, w - o) * es, r1 = (w + o) * es;
                V(px[i] + nx * r1, py[i] + ny * r1, t.Con(0f)); V(px[i] + nx * r0, py[i] + ny * r0, t); V(px[i] - nx * r0, py[i] - ny * r0, t); V(px[i] - nx * r1, py[i] - ny * r1, t.Con(0f));
            }
            int tr = cerrado ? m : m - 1; for (int i = 0; i < tr; i++) { int p = b0 + i * 4, q = b0 + (i + 1) % m * 4; for (int s = 0; s < 3; s++) { Tri(p + s, p + s + 1, q + s + 1); Tri(p + s, q + s + 1, q + s); } }
            float x0 = px[0], y0 = py[0], x1 = px[m - 1], y1 = py[m - 1]; n = 0; if (!cerrado && t.A == 255 && Alfa >= 1f) { if (ancho0 > 3f) Circulo(x0, y0, ancho0 * 0.5f, t); if (ancho1 > 3f) Circulo(x1, y1, ancho1 * 0.5f, t); }
        }

        // ---------- figuras ----------
        int Lados(float r) { return Mate.Limitar((int)(8f + (float)Math.Sqrt(Math.Max(0f, r) * esc) * 2.6f), 10, 64); }
        public void Elipse(float x, float y, float rx, float ry, Tono arriba, Tono abajo, float g = 0f)
        {
            if (rx <= 0f || ry <= 0f) return; int m = Lados(Math.Max(rx, ry)); float co = Mate.Cos(g), se = Mate.Sen(g); n = 0; for (int i = 0; i < m; i++) { float q = Mate.DosPI * i / m, u = Mate.Cos(q) * rx, v = Mate.Sen(q) * ry; P(x + u * co - v * se, y + u * se + v * co); } Relleno(arriba, abajo);
        }
        public void Elipse(float x, float y, float rx, float ry, Tono t, float g = 0f) { Elipse(x, y, rx, ry, t, t, g); }
        public void Circulo(float x, float y, float r, Tono t) { Elipse(x, y, r, r, t, t); }
        /// <summary>Huevo: más ancho abajo si cola es positiva.</summary>
        public void Huevo(float x, float y, float rx, float ry, float cola, Tono arriba, Tono abajo) { int m = Lados(Math.Max(rx, ry)); n = 0; for (int i = 0; i < m; i++) { float q = Mate.DosPI * i / m, v = Mate.Sen(q); P(x + Mate.Cos(q) * rx * (1f + cola * v), y + v * ry); } Relleno(arriba, abajo); }
        /// <summary>Borde peludo: un huevo de puntas disparejas. Va debajo del relleno liso.</summary>
        public void Pelusa(float x, float y, float rx, float ry, float cola, float largo, int puntas, int sem, Tono arriba, Tono abajo, float mece = 0f)
        {
            n = 0; uint h = (uint)sem * 2654435761u ^ 0x9E3779B9u; for (int i = 0; i < puntas; i++)
            {
                h ^= h << 13; h ^= h >> 17; h ^= h << 5; float z = (h & 1023) / 1023f, q = Mate.DosPI * i / puntas, w = Mate.DosPI / puntas, v = Mate.Sen(q), l = largo * (0.55f + 0.75f * z), q2 = q + w * (0.45f + mece + (z - 0.5f) * 0.5f), v2 = Mate.Sen(q2);
                P(x + Mate.Cos(q) * rx * (1f + cola * v), y + v * ry); P(x + Mate.Cos(q2) * (rx + l) * (1f + cola * v2), y + v2 * (ry + l));
            }
            Relleno(arriba, abajo);
        }
        public void Anillo(float x, float y, float r, float ancho, Tono t, float a0 = 0f, float a1 = Mate.DosPI)
        {
            float w = a1 - a0; if (Math.Abs(w) < 0.01f) return; bool todo = Math.Abs(w) >= Mate.DosPI - 0.01f; int m = Math.Max(3, (int)(Lados(r) * Math.Abs(w) / Mate.DosPI) + 2); n = 0; for (int i = 0; i < m; i++) { float q = a0 + w * i / (todo ? m : m - 1); P(x + Mate.Cos(q) * r, y + Mate.Sen(q) * r); } Trazo(ancho, t, todo);
        }
        public void Caja(float x, float y, float w, float h, float r, Tono arriba, Tono abajo)
        {
            r = Math.Min(r, Math.Min(w, h) * 0.5f); n = 0; if (r < 0.5f) { P(x, y); P(x + w, y); P(x + w, y + h); P(x, y + h); } else { int m = Mate.Limitar((int)(2 + (float)Math.Sqrt(r * esc) * 0.8f), 3, 12); for (int s = 0; s < 4; s++) { float ox = s == 0 || s == 3 ? x + r : x + w - r, oy = s < 2 ? y + r : y + h - r; for (int i = 0; i <= m; i++) { float q = Mate.PI * (1f + s * 0.5f) + Mate.PI * 0.5f * i / m; P(ox + Mate.Cos(q) * r, oy + Mate.Sen(q) * r); } } } Relleno(arriba, abajo);
        }
        public void Caja(float x, float y, float w, float h, float r, Tono t) { Caja(x, y, w, h, r, t, t); }
        public void Borde(float x, float y, float w, float h, float r, float ancho, Tono t) { n = 0; int m = 8; for (int s = 0; s < 4; s++) { float ox = s == 0 || s == 3 ? x + r : x + w - r, oy = s < 2 ? y + r : y + h - r; for (int i = 0; i <= m; i++) { float q = Mate.PI * (1f + s * 0.5f) + Mate.PI * 0.5f * i / m; P(ox + Mate.Cos(q) * r, oy + Mate.Sen(q) * r); } } Trazo(ancho, t, true); }
        /// <summary>Rectángulo con un color arriba y otro abajo, sin orilla: para fondos.</summary>
        public void Fondo(float x, float y, float w, float h, Tono arriba, Tono abajo) { int i = V(x, y, arriba), j = V(x + w, y, arriba), l = V(x + w, y + h, abajo), m = V(x, y + h, abajo); Tri(i, j, l); Tri(i, l, m); }
        /// <summary>Cuatro puntas sin orilla, para juntar pedazos sin que se note la unión. El primer color va en los dos primeros puntos.</summary>
        public void Pedazo(float x0, float y0, float x1, float y1, float x2, float y2, float x3, float y3, Tono t0, Tono t1) { int i = V(x0, y0, t0), j = V(x1, y1, t0), l = V(x2, y2, t1), m = V(x3, y3, t1); Tri(i, j, l); Tri(i, l, m); }
        public void Cuatro(float x0, float y0, float x1, float y1, float x2, float y2, float x3, float y3, Tono arriba, Tono abajo) { n = 0; P(x0, y0); P(x1, y1); P(x2, y2); P(x3, y3); Relleno(arriba, abajo); }
        public void Cuatro(float x0, float y0, float x1, float y1, float x2, float y2, float x3, float y3, Tono t) { Cuatro(x0, y0, x1, y1, x2, y2, x3, y3, t, t); }
        public void Tres(float x0, float y0, float x1, float y1, float x2, float y2, Tono t) { n = 0; P(x0, y0); P(x1, y1); P(x2, y2); Relleno(t); }
        public void Linea(float x0, float y0, float x1, float y1, float ancho, Tono t) { n = 0; P(x0, y0); P(x1, y1); Trazo(ancho, t); }
        /// <summary>Curva con un tirador. Brazos, piernas, bocas.</summary>
        public void Curva(float x0, float y0, float cx, float cy, float x1, float y1, float ancho0, float ancho1, Tono t) { n = 0; const int m = 12; for (int i = 0; i <= m; i++) { float u = i / (float)m, v = 1f - u; P(v * v * x0 + 2f * v * u * cx + u * u * x1, v * v * y0 + 2f * v * u * cy + u * u * y1); } Trazo(ancho0, ancho1, t); }
        public void Curva(float x0, float y0, float cx, float cy, float x1, float y1, float ancho, Tono t) { Curva(x0, y0, cx, cy, x1, y1, ancho, ancho, t); }
        /// <summary>Luz redonda que se apaga hacia afuera.</summary>
        public void Halo(float x, float y, float rx, float ry, Tono t) { int m = 28, ce = V(x, y, t), b0 = k.Nv; for (int i = 0; i < m; i++) { float q = Mate.DosPI * i / m, u = Mate.Cos(q), v = Mate.Sen(q); V(x + u * rx * 0.5f, y + v * ry * 0.5f, t.Con(0.38f)); V(x + u * rx, y + v * ry, t.Con(0f)); } for (int i = 0; i < m; i++) { int p = b0 + i * 2, q = b0 + (i + 1) % m * 2; Tri(ce, p, q); Tri(p, p + 1, q + 1); Tri(p, q + 1, q); } }
        /// <summary>Cono de luz: del punto ancho0 al ancho1.</summary>
        public void Foco(float x0, float y0, float w0, float x1, float y1, float w1, Tono t) { int i = V(x0 - w0, y0, t), j = V(x0 + w0, y0, t), l = V(x1 + w1, y1, t.Con(0f)), m = V(x1 - w1, y1, t.Con(0f)); Tri(i, j, l); Tri(i, l, m); }
        public void Estrella(float x, float y, float r, int puntas, float adentro, float g, Tono t) { n = 0; for (int i = 0; i < puntas * 2; i++) { float q = g - Mate.PI * 0.5f + Mate.PI * i / puntas, l = i % 2 == 0 ? r : r * adentro; P(x + Mate.Cos(q) * l, y + Mate.Sen(q) * l); } Relleno(t); }
        public void Corazon(float x, float y, float r, Tono t) { n = 0; for (int i = 0; i < 24; i++) { float q = Mate.DosPI * i / 24f, s = Mate.Sen(q); P(x + r * s * s * s, y - r * (0.81f * Mate.Cos(q) - 0.31f * Mate.Cos(2f * q) - 0.125f * Mate.Cos(3f * q) - 0.06f * Mate.Cos(4f * q))); } Relleno(t); }
        /// <summary>Flecha gorda que apunta a: 0 izquierda, 1 abajo, 2 arriba, 3 derecha.</summary>
        public void Flecha(float x, float y, float r, int hacia, Tono t) { Meter(); Mover(x, y); Girar(hacia == 0 ? Mate.PI : hacia == 1 ? Mate.PI * 0.5f : hacia == 2 ? -Mate.PI * 0.5f : 0f); Caja(-r * 0.92f, -r * 0.3f, r * 1.05f, r * 0.6f, r * 0.14f, t); n = 0; P(r, 0f); P(r * 0.02f, r * 0.82f); P(r * 0.02f, -r * 0.82f); Relleno(t); Sacar(); }

        // ---------- textos ----------
        /// <summary>Un renglón centrado en y. alinea: -1 a la izquierda de x, 0 centrado, 1 a la derecha. filo = sombra que lo despega del fondo.</summary>
        public void Texto(string s, float x, float y, float tam, Tono t, int alinea = 0, float zoom = 1f, Tono filo = default(Tono)) { if (string.IsNullOrEmpty(s) || Alfa <= 0.01f) return; k.Textos.Add(new Letrero { S = s, X = a * x + c * y + e, Y = b * x + d * y + f, Tam = tam, Esc = esc * zoom, Giro = giro, Alfa = Alfa, C = t, Filo = filo, Alinea = alinea }); }
        /// <summary>Ancho aproximado, para globos y placas.</summary>
        public static float Mide(string s, float tam) { float w = 0f; if (s != null) foreach (char h in s) w += h == ' ' || h == '.' || h == ',' || h == 'i' || h == 'l' || h == '!' || h == '¡' || h == '\'' || h == ':' || h == 'j' || h == 'I' ? 0.31f : h == 'm' || h == 'w' || h == 'M' || h == 'W' || h == '%' ? 0.90f : char.IsUpper(h) ? 0.72f : 0.59f; return w * tam; }
        /// <summary>Parte un texto en renglones que quepan.</summary>
        public static List<string> Partir(string s, float tam, float ancho) { List<string> r = new List<string>(); string l = ""; foreach (string w in (s ?? "").Split(' ')) { string q = l == "" ? w : l + " " + w; if (l != "" && Mide(q, tam) > ancho) { r.Add(l); l = w; } else l = q; } if (l != "") r.Add(l); return r; }
        /// <summary>Repite lo dibujado en este nivel corrido hacia un lado y transparente: doble visión.</summary>
        public void Doble(float dx, float dy, float alfa) { int nv = k.Nv, ni = k.Ni; if (nv * 2 >= Tope) return; for (int i = 0; i < nv; i++) { if (k.Nv == k.X.Length) { int m = k.Nv * 2; Array.Resize(ref k.X, m); Array.Resize(ref k.Y, m); Array.Resize(ref k.C, m); } k.X[k.Nv] = k.X[i] + dx; k.Y[k.Nv] = k.Y[i] + dy; k.C[k.Nv++] = k.C[i].Con(alfa); } if (k.Ni + ni > k.I.Length) Array.Resize(ref k.I, (k.Ni + ni) * 2); for (int i = 0; i < ni; i++) k.I[k.Ni++] = (ushort)(k.I[i] + nv); }
    }
}
