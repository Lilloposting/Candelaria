using System;
using System.Collections.Generic;

namespace Cande.Interiores
{
    /// <summary>Hoja para dibujar con código: figuras con borde suave y letras de trazo. Coordenadas en pixeles, x a la derecha, y hacia ABAJO. Colores 0xRRGGBB.</summary>
    public sealed class PapelI
    {
        public readonly int W, H; public readonly byte[] Px; int x0, y0, x1, y1; float ox, oy, k = 1f;
        public PapelI(int w, int h) { W = w; H = h; Px = new byte[w * h * 4]; x1 = w; y1 = h; }
        /// <summary>Limita el dibujo a un recuadro y mueve el origen ahí.</summary>
        public PapelI Ventana(int x, int y, int w, int h) { x0 = x; y0 = y; x1 = Math.Min(W, x + w); y1 = Math.Min(H, y + h); ox = x; oy = y; k = 1f; return this; }
        /// <summary>Lo que sigue se dibuja con el origen en x, y (de la ventana) y a escala.</summary>
        public PapelI Mover(float x, float y, float escala = 1f) { ox = x0 + x; oy = y0 + y; k = escala; return this; }
        static float R(uint c) { return c >> 16 & 255; } static float G(uint c) { return c >> 8 & 255; } static float B(uint c) { return c & 255; }
        void Pon(int i, uint c, float a) { if (a <= 0f) return; if (a > 1f) a = 1f; Px[i] = (byte)(Px[i] + (R(c) - Px[i]) * a + 0.5f); Px[i + 1] = (byte)(Px[i + 1] + (G(c) - Px[i + 1]) * a + 0.5f); Px[i + 2] = (byte)(Px[i + 2] + (B(c) - Px[i + 2]) * a + 0.5f); Px[i + 3] = (byte)Math.Max(Px[i + 3], a * 255f); }
        /// <summary>Pinta donde la distancia firmada (en pixeles, negativa adentro) lo diga.</summary>
        void Sdf(float ax, float ay, float bx, float by, uint c, float alfa, Func<float, float, float> d)
        {
            int i0 = Math.Max(x0, (int)Math.Floor(ox + ax * k - 1.5f)), i1 = Math.Min(x1 - 1, (int)Math.Ceiling(ox + bx * k + 1.5f)), j0 = Math.Max(y0, (int)Math.Floor(oy + ay * k - 1.5f)), j1 = Math.Min(y1 - 1, (int)Math.Ceiling(oy + by * k + 1.5f)); float ik = 1f / k;
            for (int j = j0; j <= j1; j++) for (int i = i0; i <= i1; i++) { float v = d((i + 0.5f - ox) * ik, (j + 0.5f - oy) * ik) * k; if (v < 0.75f) Pon((j * W + i) * 4, c, alfa * Mate.Uno(0.5f - v * 0.75f)); }
        }
        public PapelI Fondo(uint c) { for (int j = y0; j < y1; j++) for (int i = x0; i < x1; i++) { int q = (j * W + i) * 4; Px[q] = (byte)R(c); Px[q + 1] = (byte)G(c); Px[q + 2] = (byte)B(c); Px[q + 3] = 255; } return this; }
        /// <summary>Degradado de arriba hacia abajo en toda la ventana.</summary>
        public PapelI Degrade(uint a, uint b) { for (int j = y0; j < y1; j++) { uint c = PintaI.Mezcla(a, b, (j - y0) / (float)Math.Max(1, y1 - y0 - 1)); for (int i = x0; i < x1; i++) { int q = (j * W + i) * 4; Px[q] = (byte)R(c); Px[q + 1] = (byte)G(c); Px[q + 2] = (byte)B(c); Px[q + 3] = 255; } } return this; }
        public PapelI Rect(float x, float y, float w, float h, uint c, float r = 0f, float alfa = 1f)
        { float cx = x + w * 0.5f, cy = y + h * 0.5f, hx = w * 0.5f - r, hy = h * 0.5f - r; Sdf(x, y, x + w, y + h, c, alfa, (px, py) => { float qx = Math.Abs(px - cx) - hx, qy = Math.Abs(py - cy) - hy, ex = Math.Max(qx, 0f), ey = Math.Max(qy, 0f); return (float)Math.Sqrt(ex * ex + ey * ey) + Math.Min(Math.Max(qx, qy), 0f) - r; }); return this; }
        public PapelI Marco(float x, float y, float w, float h, uint c, float g, float r = 0f)
        { float cx = x + w * 0.5f, cy = y + h * 0.5f, hx = w * 0.5f - r, hy = h * 0.5f - r; Sdf(x - g, y - g, x + w + g, y + h + g, c, 1f, (px, py) => { float qx = Math.Abs(px - cx) - hx, qy = Math.Abs(py - cy) - hy, ex = Math.Max(qx, 0f), ey = Math.Max(qy, 0f); return Math.Abs((float)Math.Sqrt(ex * ex + ey * ey) + Math.Min(Math.Max(qx, qy), 0f) - r) - g * 0.5f; }); return this; }
        public PapelI Circulo(float x, float y, float r, uint c, float alfa = 1f) { Sdf(x - r, y - r, x + r, y + r, c, alfa, (px, py) => (float)Math.Sqrt((px - x) * (px - x) + (py - y) * (py - y)) - r); return this; }
        public PapelI Aro(float x, float y, float r, float g, uint c) { Sdf(x - r - g, y - r - g, x + r + g, y + r + g, c, 1f, (px, py) => Math.Abs((float)Math.Sqrt((px - x) * (px - x) + (py - y) * (py - y)) - r) - g * 0.5f); return this; }
        public PapelI Elipse(float x, float y, float rx, float ry, uint c, float alfa = 1f, float giro = 0f)
        { float co = Mate.Cos(giro), se = Mate.Sen(giro), m = Math.Max(rx, ry), n = Math.Min(rx, ry); Sdf(x - m, y - m, x + m, y + m, c, alfa, (px, py) => { float dx = px - x, dy = py - y, u = (dx * co + dy * se) / rx, v = (-dx * se + dy * co) / ry; float l = (float)Math.Sqrt(u * u + v * v); return (l - 1f) * n; }); return this; }
        /// <summary>Media luna de pan, techo o cúpula: elipse cortada bajo la línea y.</summary>
        public PapelI Domo(float x, float y, float rx, float ry, uint c) { float n = Math.Min(rx, ry); Sdf(x - rx, y - ry, x + rx, y, c, 1f, (px, py) => { float u = (px - x) / rx, v = (py - y) / ry; return Math.Max(((float)Math.Sqrt(u * u + v * v) - 1f) * n, py - y); }); return this; }
        public PapelI Linea(float ax, float ay, float bx, float by, float g, uint c, float alfa = 1f)
        { float h = g * 0.5f, dx = bx - ax, dy = by - ay, l2 = Math.Max(1e-6f, dx * dx + dy * dy); Sdf(Math.Min(ax, bx) - h, Math.Min(ay, by) - h, Math.Max(ax, bx) + h, Math.Max(ay, by) + h, c, alfa, (px, py) => { float t = Mate.Uno(((px - ax) * dx + (py - ay) * dy) / l2), ex = px - ax - dx * t, ey = py - ay - dy * t; return (float)Math.Sqrt(ex * ex + ey * ey) - h; }); return this; }
        /// <summary>Polígono cualquiera, pares x, y.</summary>
        public PapelI Poli(uint c, params float[] p)
        {
            float ax = 1e9f, ay = 1e9f, bx = -1e9f, by = -1e9f; for (int i = 0; i < p.Length; i += 2) { ax = Math.Min(ax, p[i]); bx = Math.Max(bx, p[i]); ay = Math.Min(ay, p[i + 1]); by = Math.Max(by, p[i + 1]); }
            Sdf(ax, ay, bx, by, c, 1f, (x, y) =>
            {
                float d = 1e18f; bool dentro = false; int n = p.Length / 2; for (int i = 0, j = n - 1; i < n; j = i++)
                {
                    float xi = p[i * 2], yi = p[i * 2 + 1], xj = p[j * 2], yj = p[j * 2 + 1], ex = xj - xi, ey = yj - yi, wx = x - xi, wy = y - yi, t = Mate.Uno((wx * ex + wy * ey) / Math.Max(1e-9f, ex * ex + ey * ey)), qx = wx - ex * t, qy = wy - ey * t; d = Math.Min(d, qx * qx + qy * qy); if (yi > y != yj > y && x < (xj - xi) * (y - yi) / (yj - yi) + xi) dentro = !dentro;
                }
                d = (float)Math.Sqrt(d); return dentro ? -d : d;
            }); return this;
        }
        /// <summary>Rayos de sol desde un punto, para los fondos de oferta.</summary>
        public PapelI Rayos(float x, float y, int n, uint c, float giro = 0f, float alfa = 1f)
        { for (int j = y0; j < y1; j++) for (int i = x0; i < x1; i++) { float dx = (i + 0.5f - ox) / k - x, dy = (j + 0.5f - oy) / k - y, a = ((float)Math.Atan2(dy, dx) + giro) / Mate.DosPI * n, f = a - (float)Math.Floor(a), l = (float)Math.Sqrt(dx * dx + dy * dy) * Mate.DosPI / n * k, s = Math.Min(f, 0.5f - f) * l; if (f < 0.5f) Pon((j * W + i) * 4, c, alfa * Mate.Uno(s + 0.5f)); } return this; }
        /// <summary>Estrella de oferta, con puntas.</summary>
        public PapelI Estrella(float x, float y, float r, float r2, int n, uint c, float giro = 0f) { float[] p = new float[n * 4]; for (int i = 0; i < n * 2; i++) { V2 d = Mate.Dir(Mate.PI * i / n + giro); float q = i % 2 == 0 ? r : r2; p[i * 2] = x + d.X * q; p[i * 2 + 1] = y - d.Z * q; } return Poli(c, p); }
        /// <summary>Texto de trazo. ancla 0 izquierda, 0.5 centro, 1 derecha. y = línea de arriba de las mayúsculas. Devuelve el ancho.</summary>
        public float Texto(string t, float x, float y, float alto, uint c, float grueso = 0.15f, float ancla = 0.5f, float anchoMax = 0f, float inclina = 0f)
        {
            float w = LetrasI.Ancho(t) * alto / 6f; if (anchoMax > 0f && w > anchoMax) { float f = anchoMax / w; y += alto * (1f - f) * 0.5f; alto *= f; w = anchoMax; } float e = alto / 6f, g = Math.Max(alto * grueso, 1.1f / k), bx = x - w * ancla;
            LetrasI.Trazos(t, (ax, ay, zx, zy) => Linea(bx + (ax + ay * inclina) * e, y + alto - ay * e, bx + (zx + zy * inclina) * e, y + alto - zy * e, g, c)); return w;
        }
        /// <summary>Texto con borde de otro color.</summary>
        public float Grito(string t, float x, float y, float alto, uint c, uint borde, float grueso = 0.17f, float ancla = 0.5f, float anchoMax = 0f) { float w = LetrasI.Ancho(t) * alto / 6f; if (anchoMax > 0f && w > anchoMax) { float f = anchoMax / w; y += alto * (1f - f) * 0.5f; alto *= f; } Texto(t, x, y + alto * 0.05f, alto, borde, grueso + 0.15f, ancla); return Texto(t, x, y, alto, c, grueso, ancla); }
        /// <summary>Manchitas al azar.</summary>
        public PapelI Pecas(int n, float r0, float r1, uint c, float alfa, int semilla) { Azar a = new Azar(semilla); for (int i = 0; i < n; i++) Circulo(a.Entre(0f, (x1 - x0) / k), a.Entre(0f, (y1 - y0) / k), a.Entre(r0, r1), c, alfa); return this; }
        public PapelI Grano(float fuerza, int semilla) { Azar a = new Azar(semilla); for (int j = y0; j < y1; j++) for (int i = x0; i < x1; i++) { int q = (j * W + i) * 4; float d = (a.F() - 0.5f) * fuerza; for (int b = 0; b < 3; b++) Px[q + b] = (byte)Mate.Limitar((int)(Px[q + b] + d), 0, 255); } return this; }
    }

    /// <summary>Letra de trazo sobre una grilla de 4 x 6, y hacia arriba. "x,y x,y; x,y x,y"; una C al final del trazo lo cierra.</summary>
    public static class LetrasI
    {
        const string A = "A=0,0 0,4.4 1.2,6 2.8,6 4,4.4 4,0;0,2.4 4,2.4|B=0,0 0,6 2.6,6 3.7,5.2 3.7,4 2.8,3.2 0,3.2;2.8,3.2 4,2.2 4,1 2.8,0 0,0|C=4,5 3,6 1,6 0,4.8 0,1.2 1,0 3,0 4,1|D=0,0 0,6 2.6,6 4,4.6 4,1.4 2.6,0 0,0|E=4,6 0,6 0,0 4,0;0,3.1 3.2,3.1|F=4,6 0,6 0,0;0,3 3.2,3|G=4,5 3,6 1,6 0,4.8 0,1.2 1,0 3,0 4,1.2 4,2.8 2.4,2.8|H=0,0 0,6;4,0 4,6;0,3 4,3|I=2,0 2,6|J=3.6,6 3.6,1.4 2.4,0 1.2,0 0,1.2|K=0,0 0,6;4,6 0.2,2.6;1.4,3.6 4,0|L=0,6 0,0 3.8,0|M=0,0 0,6 2,2.8 4,6 4,0|N=0,0 0,6 4,0 4,6|O=1.2,0 0,1.4 0,4.6 1.2,6 2.8,6 4,4.6 4,1.4 2.8,0C|P=0,0 0,6 2.8,6 4,5 4,3.6 2.8,2.6 0,2.6|Q=1.2,0 0,1.4 0,4.6 1.2,6 2.8,6 4,4.6 4,1.4 2.8,0C;2.6,1.6 4.2,-0.4|R=0,0 0,6 2.8,6 4,5 4,3.8 2.8,2.8 0,2.8;2,2.8 4,0|S=3.9,5 2.9,6 1.1,6 0.1,5 0.1,4 1.1,3.2 2.9,2.8 3.9,2 3.9,1 2.9,0 1.1,0 0.1,1|T=0,6 4,6;2,6 2,0|U=0,6 0,1.3 1.2,0 2.8,0 4,1.3 4,6|V=0,6 2,0 4,6|W=0,6 0.9,0 2,3.6 3.1,0 4,6|X=0,0 4,6;0,6 4,0|Y=0,6 2,3 4,6;2,3 2,0|Z=0,6 4,6 0,0 4,0|0=1.2,0 0,1.4 0,4.6 1.2,6 2.8,6 4,4.6 4,1.4 2.8,0C|1=0.8,4.8 2.2,6 2.2,0;0.8,0 3.6,0|2=0.1,4.8 1.1,6 2.9,6 3.9,4.9 3.9,3.7 0,0 4,0|3=0.1,5 1.1,6 2.9,6 3.8,5 3.8,4 2.9,3.2 1.6,3.2;2.9,3.2 4,2.2 4,1 2.9,0 1.1,0 0.1,1|4=3,0 3,6 0,2 4,2|5=3.8,6 0.4,6 0.2,3.4 2.8,3.6 4,2.6 4,1.1 2.8,0 1.1,0 0.1,0.9|6=3.6,5.4 2.6,6 1.3,6 0,4.4 0,1.3 1.2,0 2.8,0 4,1.2 4,2.4 2.8,3.5 1.2,3.5 0,2.4|7=0,6 4,6 1.6,0|8=1.2,3.2 0.2,4.1 0.2,5.1 1.2,6 2.8,6 3.8,5.1 3.8,4.1 2.8,3.2C;1.2,3.2 0,2.1 0,1 1.2,0 2.8,0 4,1 4,2.1 2.8,3.2|9=0.4,0.6 1.4,0 2.7,0 4,1.6 4,4.7 2.8,6 1.2,6 0,4.8 0,3.6 1.2,2.5 2.8,2.5 4,3.6|-=0.8,3 3.2,3|:=2,1.4 2,1.8;2,4 2,4.4|.=2,0 2,0.2|,=2,0.3 1.6,-0.9|!=2,6 2,2;2,0 2,0.2|¡=2,0 2,4;2,6 2,5.8|?=0.1,4.8 1.1,6 2.9,6 3.9,4.9 3.9,4 2,2.8 2,1.8;2,0 2,0.2|¿=3.9,1.2 2.9,0 1.1,0 0.1,1.1 0.1,2 2,3.2 2,4.2;2,6 2,5.8|+=2,1 2,5;0,3 4,3|/=0,0 4,6|%=0,0 4,6;0.4,5.2 1,5.2;3,0.8 3.6,0.8|$=3.9,4.6 2.9,5.3 1.1,5.3 0.1,4.6 0.1,3.9 1.1,3.2 2.9,2.8 3.9,2.1 3.9,1.4 2.9,0.7 1.1,0.7 0.1,1.4;2,6.2 2,-0.2|'=2,6 2,5|\"=1.2,6 1.2,5;2.8,6 2.8,5|(=2.8,6.4 1.6,4.6 1.6,1.4 2.8,-0.4|)=1.2,6.4 2.4,4.6 2.4,1.4 1.2,-0.4|#=1.2,0 1.6,6;2.6,0 3,6;0.2,2 3.8,2;0.4,4 4,4|<=3.4,5.4 0.8,3 3.4,0.6|>=0.6,5.4 3.2,3 0.6,0.6|==0.4,3.9 3.6,3.9;0.4,2.1 3.6,2.1|*=2,5.4 2,2.6;0.7,4.7 3.3,3.3;0.7,3.3 3.3,4.7";
        static readonly Dictionary<char, float[][]> tabla = Leer();
        static Dictionary<char, float[][]> Leer()
        {
            Dictionary<char, float[][]> r = new Dictionary<char, float[][]>(); System.Globalization.CultureInfo ci = System.Globalization.CultureInfo.InvariantCulture; foreach (string g in A.Split('|'))
            {
                string[] t = g.Substring(2).Split(';'); float[][] l = new float[t.Length][]; for (int i = 0; i < t.Length; i++) { bool c = t[i].EndsWith("C", StringComparison.Ordinal); string[] p = (c ? t[i].Substring(0, t[i].Length - 1) : t[i]).Trim().Split(' '); int n = p.Length + (c ? 1 : 0); l[i] = new float[n * 2]; for (int k = 0; k < n; k++) { string[] q = p[k % p.Length].Split(','); l[i][k * 2] = float.Parse(q[0], ci); l[i][k * 2 + 1] = float.Parse(q[1], ci); } }
                r[g[0]] = l;
            }
            return r;
        }
        const string Tildes = "ÁÉÍÓÚÑÜ", Peladas = "AEIOUNU";
        static bool Flaca(char c) { return c == 'I' || c == ':' || c == '.' || c == ',' || c == '!' || c == '¡' || c == '\'' || c == 'Í'; }
        static float Paso(char c) { return c == ' ' ? 3.2f : Flaca(c) ? 2.8f : 5.5f; }
        /// <summary>Ancho en unidades de grilla (alto = 6).</summary>
        public static float Ancho(string t) { float x = 0f; foreach (char c in (t ?? "").ToUpperInvariant()) x += Paso(c); return Math.Max(0f, x - 1.5f); }
        public static void Trazos(string t, Action<float, float, float, float> linea)
        {
            float x = 0f; foreach (char ch in (t ?? "").ToUpperInvariant())
            {
                char c = ch; int i = Tildes.IndexOf(c); if (i >= 0) c = Peladas[i]; float[][] g; float d = x + (Flaca(ch) ? -1.35f : 0f); if (ch != ' ' && tabla.TryGetValue(c, out g)) foreach (float[] l in g) for (int j = 0; j + 3 < l.Length; j += 2) linea(d + l[j], l[j + 1], d + l[j + 2], l[j + 3]);
                if (i == 5) { linea(d + 0.8f, 7.1f, d + 1.6f, 7.5f); linea(d + 1.6f, 7.5f, d + 2.4f, 7.1f); linea(d + 2.4f, 7.1f, d + 3.2f, 7.5f); } else if (i >= 0) linea(d + 1.8f, 7f, d + 2.9f, 8f); x += Paso(ch);
            }
        }
    }
}
