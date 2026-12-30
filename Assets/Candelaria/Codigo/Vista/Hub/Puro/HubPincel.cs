using System;
using System.Collections.Generic;

namespace Cande.Previa
{
    /// <summary>
    /// Dibuja figuras planas con triángulos, sin Unity. Y hacia abajo. Lo mismo sirve para la interfaz (UI Toolkit copia los arreglos)
    /// y para el atlas de afiches de la disco (AtlasHub lo pasa a pixeles). Colores 0xRRGGBB y alfa aparte.
    /// </summary>
    public sealed class PincelHub
    {
        public float[] X = new float[2048], Y = new float[2048]; public uint[] C = new uint[2048]; public ushort[] I = new ushort[6144]; public int Nv, Ni;
        /// <summary>Ancho de la orilla suave en unidades finales. 0 = sin orilla.</summary>
        public float Orilla = 1f;
        public float Alfa = 1f;
        float ox, oy, ex = 1f, ey = 1f, co = 1f, se; readonly float[] px = new float[160], py = new float[160]; int n;
        struct Marco { public float Ox, Oy, Ex, Ey, Co, Se; }
        readonly Stack<Marco> pila = new Stack<Marco>();

        public PincelHub Limpiar() { Nv = Ni = 0; ox = oy = se = 0f; ex = ey = co = 1f; Alfa = 1f; pila.Clear(); return this; }
        public void Guardar() { pila.Push(new Marco { Ox = ox, Oy = oy, Ex = ex, Ey = ey, Co = co, Se = se }); }
        public void Volver() { if (pila.Count == 0) return; Marco m = pila.Pop(); ox = m.Ox; oy = m.Oy; ex = m.Ex; ey = m.Ey; co = m.Co; se = m.Se; }
        void A(float x, float y, out float u, out float v) { x *= ex; y *= ey; u = ox + x * co - y * se; v = oy + x * se + y * co; }
        /// <summary>Corre el origen, gira en grados (horario) y escala; se acumula.</summary>
        public void Mover(float x, float y, float grados = 0f, float escX = 1f, float escY = 0f)
        { float u, v; A(x, y, out u, out v); ox = u; oy = v; float g = grados * Mate.PI / 180f, c = Mate.Cos(g), s = Mate.Sen(g), nc = co * c - se * s; se = se * c + co * s; co = nc; ex *= escX; ey *= escY == 0f ? escX : escY; }

        static uint Col(uint rgb, float a) { return rgb & 0xFFFFFFu | (uint)Mate.Limitar((int)(a * 255f + 0.5f), 0, 255) << 24; }
        int Ver(float u, float v, uint c, float a) { if (Nv >= 64000) return 0; if (Nv == X.Length) { Array.Resize(ref X, Nv * 2); Array.Resize(ref Y, Nv * 2); Array.Resize(ref C, Nv * 2); } X[Nv] = u; Y[Nv] = v; C[Nv] = Col(c, a * Alfa); return Nv++; }
        void T(int a, int b, int c)
        {
            if (Nv >= 64000) return; if (Ni + 3 > I.Length) Array.Resize(ref I, I.Length * 2);
            if ((X[b] - X[a]) * (Y[c] - Y[a]) - (Y[b] - Y[a]) * (X[c] - X[a]) < 0f) { int q = b; b = c; c = q; }
            I[Ni++] = (ushort)a; I[Ni++] = (ushort)b; I[Ni++] = (ushort)c;
        }
        void P(float x, float y) { if (n < px.Length) A(x, y, out px[n], out py[n++]); }
        /// <summary>Rellena el contorno convexo que está en px/py. c2 = color de abajo si es degradado.</summary>
        void Llenar(uint c, float a = 1f, uint? c2 = null)
        {
            if (n < 3) return; float cx = 0f, cy = 0f, y0 = 1e9f, y1 = -1e9f, ar = 0f; for (int i = 0; i < n; i++) { cx += px[i]; cy += py[i]; y0 = Math.Min(y0, py[i]); y1 = Math.Max(y1, py[i]); int j = (i + 1) % n; ar += px[i] * py[j] - px[j] * py[i]; }
            cx /= n; cy /= n; float sg = ar >= 0f ? 1f : -1f, o = Orilla * 0.5f, al = Math.Max(1e-4f, y1 - y0); int ce = Ver(cx, cy, c2.HasValue ? PintaHub.Mezcla(c, c2.Value, (cy - y0) / al) : c, a), b = Nv;
            for (int i = 0; i < n; i++)
            {
                uint q = c2.HasValue ? PintaHub.Mezcla(c, c2.Value, (py[i] - y0) / al) : c; if (o <= 0f) { Ver(px[i], py[i], q, a); continue; }
                int h = (i + n - 1) % n, j = (i + 1) % n; float ax = px[i] - px[h], ay = py[i] - py[h], bx = px[j] - px[i], by = py[j] - py[i], l1 = (float)Math.Sqrt(ax * ax + ay * ay) + 1e-6f, l2 = (float)Math.Sqrt(bx * bx + by * by) + 1e-6f;
                float nx = (ay / l1 + by / l2) * sg, ny = -(ax / l1 + bx / l2) * sg, k = Math.Min(3f, 2f / Math.Max(0.1f, nx * nx + ny * ny)); nx *= k; ny *= k; Ver(px[i] - nx * o, py[i] - ny * o, q, a); Ver(px[i] + nx * o, py[i] + ny * o, q, 0f);
            }
            for (int i = 0; i < n; i++) { int j = (i + 1) % n; if (o <= 0f) { T(ce, b + i, b + j); continue; } int i0 = b + i * 2, j0 = b + j * 2; T(ce, i0, j0); T(i0, i0 + 1, j0 + 1); T(i0, j0 + 1, j0); }
        }
        public void Poli(uint c, params float[] xy) { n = 0; for (int i = 0; i + 1 < xy.Length; i += 2) P(xy[i], xy[i + 1]); Llenar(c); }
        public void Rect(float x, float y, float w, float h, uint c, float a = 1f) { n = 0; P(x, y); P(x + w, y); P(x + w, y + h); P(x, y + h); Llenar(c, a); }
        public void Degradado(float x, float y, float w, float h, uint arriba, uint abajo) { n = 0; P(x, y); P(x + w, y); P(x + w, y + h); P(x, y + h); Llenar(arriba, 1f, abajo); }
        /// <summary>Franja de un color cuya opacidad cambia de izquierda a derecha.</summary>
        public void Velo(float x, float y, float w, float h, uint c, float izq, float der) { float u, v; int b = Nv; A(x, y, out u, out v); Ver(u, v, c, izq); A(x + w, y, out u, out v); Ver(u, v, c, der); A(x + w, y + h, out u, out v); Ver(u, v, c, der); A(x, y + h, out u, out v); Ver(u, v, c, izq); T(b, b + 1, b + 2); T(b, b + 2, b + 3); }
        public void Redondo(float x, float y, float w, float h, float r, uint c, float a = 1f) { n = 0; r = Math.Min(r, Math.Min(w, h) * 0.5f); for (int q = 0; q < 4; q++) { float cx = q == 0 || q == 3 ? x + w - r : x + r, cy = q < 2 ? y + h - r : y + r; for (int i = 0; i <= 6; i++) { float g = (q + i / 6f) * Mate.PI * 0.5f; P(cx + Mate.Cos(g) * r, cy + Mate.Sen(g) * r); } } Llenar(c, a); }
        public void Elipse(float x, float y, float rx, float ry, uint c, float a = 1f, int lados = 28) { n = 0; for (int i = 0; i < lados; i++) { float g = i * Mate.DosPI / lados; P(x + Mate.Cos(g) * rx, y + Mate.Sen(g) * ry); } Llenar(c, a); }
        public void Circulo(float x, float y, float r, uint c, float a = 1f) { Elipse(x, y, r, r, c, a); }
        /// <summary>Tajada de elipse entre dos ángulos en grados (0 = derecha, 90 = abajo).</summary>
        public void Tajada(float x, float y, float rx, float ry, float g0, float g1, uint c, float a = 1f) { n = 0; for (int i = 0; i <= 20; i++) { float g = Mate.Mezcla(g0, g1, i / 20f) * Mate.PI / 180f; P(x + Mate.Cos(g) * rx, y + Mate.Sen(g) * ry); } Llenar(c, a); }
        /// <summary>Palito con puntas redondas.</summary>
        public void Palo(float x0, float y0, float x1, float y1, float g, uint c, float a = 1f) { float t = (float)Math.Atan2(y1 - y0, x1 - x0), r = g * 0.5f; n = 0; for (int i = 0; i <= 5; i++) { float w = t - Mate.PI * 0.5f + Mate.PI * i / 5f; P(x1 + Mate.Cos(w) * r, y1 + Mate.Sen(w) * r); } for (int i = 0; i <= 5; i++) { float w = t + Mate.PI * 0.5f + Mate.PI * i / 5f; P(x0 + Mate.Cos(w) * r, y0 + Mate.Sen(w) * r); } Llenar(c, a); }
        public void Linea(float g, uint c, params float[] xy) { for (int i = 0; i + 3 < xy.Length; i += 2) Palo(xy[i], xy[i + 1], xy[i + 2], xy[i + 3], g, c); }
        /// <summary>Arco de anillo entre dos ángulos en grados.</summary>
        public void Arco(float x, float y, float r, float g, float g0, float g1, uint c, float a = 1f)
        {
            int k = Math.Max(3, (int)(Math.Abs(g1 - g0) / 9f)); float d = r - g * 0.5f, f = r + g * 0.5f; for (int i = 0; i < k; i++) { float u = Mate.Mezcla(g0, g1, i / (float)k) * Mate.PI / 180f, v = Mate.Mezcla(g0, g1, (i + 1.02f) / k) * Mate.PI / 180f; float o = Orilla; Orilla = Math.Min(o, g * 0.4f); n = 0; P(x + Mate.Cos(u) * d, y + Mate.Sen(u) * d); P(x + Mate.Cos(u) * f, y + Mate.Sen(u) * f); P(x + Mate.Cos(v) * f, y + Mate.Sen(v) * f); P(x + Mate.Cos(v) * d, y + Mate.Sen(v) * d); Llenar(c, a); Orilla = o; }
        }
        public void Estrella(float x, float y, float r, uint c, int puntas = 5, float hondo = 0.45f, float giro = -90f)
        { float[] ex_ = new float[puntas * 2], ey_ = new float[puntas * 2]; for (int i = 0; i < puntas * 2; i++) { float g = (giro + i * 180f / puntas) * Mate.PI / 180f, q = i % 2 == 0 ? r : r * hondo; ex_[i] = x + Mate.Cos(g) * q; ey_[i] = y + Mate.Sen(g) * q; } for (int i = 0; i < puntas; i++) { int a = i * 2, b = (a + 1) % (puntas * 2), d = (a + puntas * 2 - 1) % (puntas * 2); Poli(c, ex_[a], ey_[a], ex_[b], ey_[b], x, y, ex_[d], ey_[d]); } }
        /// <summary>Texto a pulso con las letras de LetrasHub. y = base de las letras. centro: -1 parte en x, 0 centrado, 1 termina en x.</summary>
        public void Texto(string s, float x, float y, float alto, float g, uint c, float anchoMax = 0f, int lado = 0)
        {
            float w; List<float[]> l = LetrasHub.Trazos(s, alto, out w); float k = anchoMax > 0f && w > anchoMax ? anchoMax / w : 1f; if (lado < 0) x += w * k * 0.5f; else if (lado > 0) x -= w * k * 0.5f;
            foreach (float[] t in l) for (int i = 0; i + 3 < t.Length; i += 2) Palo(x + t[i] * k, y - t[i + 1] * k, x + t[i + 2] * k, y - t[i + 3] * k, g * Math.Max(0.6f, k), c);
        }
    }
}
