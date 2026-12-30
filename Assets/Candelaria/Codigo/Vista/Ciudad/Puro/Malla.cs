using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    /// <summary>Vértice empacado, tal como va a la GPU (28 bytes): posición float3, normal snorm8x4, color rgba8 (A = emisión) y uv snorm16x4 dividido por 32.</summary>
    [System.Runtime.InteropServices.StructLayout(System.Runtime.InteropServices.LayoutKind.Sequential)]
    public struct Vert
    {
        public const int Bytes = 28; public const float Rango = 32f;
        public float X, Y, Z; public uint N, C;
        /// <summary>U,V = losetas; K = capa del detalle; E = zona de luz + umbral (si emite) o vaivén (si es hoja). Todo /32.</summary>
        public short U, V, K, E;
        public static uint Normal(float x, float y, float z) { return (uint)(byte)(sbyte)Mate.Limitar((int)Math.Round(x * 127f), -127, 127) | (uint)(byte)(sbyte)Mate.Limitar((int)Math.Round(y * 127f), -127, 127) << 8 | (uint)(byte)(sbyte)Mate.Limitar((int)Math.Round(z * 127f), -127, 127) << 16; }
        public static short S(float v) { return (short)Mate.Limitar((int)Math.Round(v * (32767f / Rango)), -32767, 32767); }
        public V3 LaNormal { get { return new V3((sbyte)(N & 255) / 127f, (sbyte)(N >> 8 & 255) / 127f, (sbyte)(N >> 16 & 255) / 127f); } }
    }

    /// <summary>Con qué se pinta una cara: color, capa de textura y emisión.</summary>
    public struct Pinta
    {
        public uint C; public byte Capa; public float E, Esc;
        public static Pinta De(uint rgb, int capa = 0, float escala = 1f) { Pinta p; p.C = rgb & 0xFFFFFFu; p.Capa = (byte)capa; p.E = 0f; p.Esc = escala; return p; }
        /// <summary>Emite luz de noche. fuerza 0..1, zona de luz 0..31, umbral 0..1 (sobre 0.98 nunca se prende).</summary>
        public Pinta Emite(float fuerza, int zona, float umbral) { Pinta p = this; uint a = (uint)Mate.Limitar((int)(fuerza * 255f), 0, 255); p.C = (C & 0xFFFFFFu) | a << 24; p.E = zona + Mate.Limitar(umbral, 0.01f, 0.99f); return p; }
        public Pinta Vaiven(float v) { Pinta p = this; p.E = v; return p; }
        public Pinta Con(uint rgb) { Pinta p = this; p.C = (C & 0xFF000000u) | (rgb & 0xFFFFFFu); return p; }
        public Pinta Por(float k) { return Con(Tinta.Por(C, k)); }
    }

    /// <summary>Colores en 0xBBGGRR (así quedan los bytes R,G,B en memoria).</summary>
    public static class Tinta
    {
        public static uint Rgb(float r, float g, float b) { return (uint)Mate.Limitar((int)(r * 255f + 0.5f), 0, 255) | (uint)Mate.Limitar((int)(g * 255f + 0.5f), 0, 255) << 8 | (uint)Mate.Limitar((int)(b * 255f + 0.5f), 0, 255) << 16; }
        /// <summary>De 0xRRGGBB escrito como en la web.</summary>
        public static uint H(uint web) { return (web >> 16 & 255) | (web & 0xFF00) | (web & 255) << 16; }
        public static uint Leer(string s, uint def)
        {
            if (string.IsNullOrEmpty(s)) return def; if (s[0] == '#') s = s.Substring(1); if (s.Length != 6) return def; uint v = 0;
            foreach (char c in s) { int d = c >= '0' && c <= '9' ? c - '0' : c >= 'a' && c <= 'f' ? c - 'a' + 10 : c >= 'A' && c <= 'F' ? c - 'A' + 10 : -1; if (d < 0) return def; v = v << 4 | (uint)d; }
            return H(v);
        }
        public static float R(uint c) { return (c & 255) / 255f; }
        public static float G(uint c) { return (c >> 8 & 255) / 255f; }
        public static float B(uint c) { return (c >> 16 & 255) / 255f; }
        public static uint Por(uint c, float k) { return Rgb(R(c) * k, G(c) * k, B(c) * k); }
        public static uint Mezcla(uint a, uint b, float t) { return Rgb(Mate.Mezcla(R(a), R(b), t), Mate.Mezcla(G(a), G(b), t), Mate.Mezcla(B(a), B(b), t)); }
        public static float Luma(uint c) { return R(c) * 0.3f + G(c) * 0.59f + B(c) * 0.11f; }
        /// <summary>Variación chica de tono y brillo para que dos casas iguales no se vean iguales.</summary>
        public static uint Vario(uint c, Azar a, float k) { float b = 1f + a.Entre(-k, k); return Rgb(R(c) * b * (1f + a.Entre(-k, k) * 0.4f), G(c) * b, B(c) * b * (1f + a.Entre(-k, k) * 0.4f)); }
    }

    /// <summary>Ejes locales: X derecha, Y arriba, Z hacia adelante. Giro en rumbo (0 = norte, crece al este).</summary>
    public struct Marco
    {
        public V3 O; public float C, S;
        public Marco(V3 o, float rumbo) { O = o; C = Mate.Cos(rumbo); S = Mate.Sen(rumbo); }
        public static readonly Marco Mundo = new Marco(new V3(0, 0, 0), 0f);
        public V3 P(V3 p) { return new V3(O.X + p.X * C + p.Z * S, O.Y + p.Y, O.Z - p.X * S + p.Z * C); }
        public V3 D(V3 p) { return new V3(p.X * C + p.Z * S, p.Y, -p.X * S + p.Z * C); }
        public V2 P2(float x, float z) { return new V2(O.X + x * C + z * S, O.Z - x * S + z * C); }
        /// <summary>Marco hijo, expresado en coordenadas de este.</summary>
        public Marco Hijo(float x, float y, float z, float giro) { Marco m; m.O = P(new V3(x, y, z)); float c = Mate.Cos(giro), s = Mate.Sen(giro); m.C = C * c - S * s; m.S = S * c + C * s; return m; }
    }

    [Flags] public enum Lados { Nada = 0, Frente = 1, Atras = 2, Izq = 4, Der = 8, Arriba = 16, Abajo = 32, Muros = 15, SinPiso = 31, Todos = 63 }

    /// <summary>Malla en construcción, sin Unity. Los triángulos miran hacia donde apunta cruz(b-a, c-a).</summary>
    public sealed class Malla
    {
        public Vert[] V = new Vert[256]; public int[] I = new int[512]; public int NV, NI;
        public Marco M = Marco.Mundo;
        public V3 Min = new V3(1e9f, 1e9f, 1e9f), Max = new V3(-1e9f, -1e9f, -1e9f);
        public int Tris { get { return NI / 3; } }

        void Cabe(int v, int i)
        {
            if (NV + v > V.Length) Array.Resize(ref V, Math.Max(V.Length * 2, NV + v));
            if (NI + i > I.Length) Array.Resize(ref I, Math.Max(I.Length * 2, NI + i));
        }
        /// <summary>Recorta los arreglos a lo usado.</summary>
        public void Cerrar() { if (V.Length != NV) Array.Resize(ref V, NV); if (I.Length != NI) Array.Resize(ref I, NI); }

        /// <summary>Vértice con todo dado en coordenadas locales.</summary>
        public int Ver(V3 p, V3 n, Pinta q, float u, float v)
        {
            Cabe(1, 0); V3 w = M.P(p), d = M.D(n); Vert r; r.X = w.X; r.Y = w.Y; r.Z = w.Z; r.N = Vert.Normal(d.X, d.Y, d.Z); r.C = q.C; r.U = Vert.S(u); r.V = Vert.S(v); r.K = Vert.S(q.Capa); r.E = Vert.S(q.E); V[NV] = r;
            if (w.X < Min.X) Min.X = w.X; if (w.Y < Min.Y) Min.Y = w.Y; if (w.Z < Min.Z) Min.Z = w.Z; if (w.X > Max.X) Max.X = w.X; if (w.Y > Max.Y) Max.Y = w.Y; if (w.Z > Max.Z) Max.Z = w.Z;
            return NV++;
        }
        /// <summary>uv automática: caja en metros locales según hacia dónde mira la cara.</summary>
        public static void Uv(V3 p, V3 n, Pinta q, out float u, out float v)
        {
            float k = Capas.PorMetro(q.Capa) * q.Esc;
            if (Math.Abs(n.Y) > 0.72f) { u = p.X * k; v = p.Z * k; return; }
            float l = (float)Math.Sqrt(n.X * n.X + n.Z * n.Z); float tx = l > 1e-5f ? n.Z / l : 1f, tz = l > 1e-5f ? -n.X / l : 0f; u = (p.X * tx + p.Z * tz) * k; v = p.Y * k;
        }
        public int Auto(V3 p, V3 n, Pinta q) { float u, v; Uv(p, n, q, out u, out v); return Ver(p, n, q, u - ou, v - ov); }
        float ou, ov; public void Soltar() { ou = ov = 0; }
        /// <summary>Losetas enteras que se restan a toda la cara: las uv viajan en 16 bits.</summary>
        public void Ancla(V3 p, V3 n, Pinta q) { Uv(p, n, q, out ou, out ov); ou = (float)Math.Floor(ou); ov = (float)Math.Floor(ov); }
        public void T(int a, int b, int c) { Cabe(0, 3); I[NI++] = a; I[NI++] = b; I[NI++] = c; }
        public static V3 Cruz(V3 a, V3 b) { return new V3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X); }

        public void Tri(V3 a, V3 b, V3 c, Pinta q) { V3 n = Cruz(b - a, c - a).Normal; Ancla(a, n, q); int i = Auto(a, n, q); Auto(b, n, q); Auto(c, n, q); T(i, i + 1, i + 2); ou = ov = 0; }
        /// <summary>Cuadrilátero plano a,b,c,d. Mira hacia cruz(b-a, d-a).</summary>
        public void Cara(V3 a, V3 b, V3 c, V3 d, Pinta q) { V3 n = Cruz(b - a, d - a).Normal; if (n.Largo < 0.5f) n = Cruz(c - b, d - b).Normal; Ancla(a, n, q); int i = Auto(a, n, q); Auto(b, n, q); Auto(c, n, q); Auto(d, n, q); T(i, i + 1, i + 2); T(i, i + 2, i + 3); ou = ov = 0; }
        /// <summary>Igual que Cara pero con uv 0..1 (u de a hacia d, v de a hacia b).</summary>
        public void CaraUv(V3 a, V3 b, V3 c, V3 d, Pinta q, float u0, float v0, float u1, float v1) { V3 n = Cruz(b - a, d - a).Normal; int i = Ver(a, n, q, u0, v0); Ver(b, n, q, u0, v1); Ver(c, n, q, u1, v1); Ver(d, n, q, u1, v0); T(i, i + 1, i + 2); T(i, i + 2, i + 3); }
        /// <summary>Panel vertical que mira hacia +Z local (frente): centro x, base y, en el plano z.</summary>
        public void Panel(float x, float y, float z, float ancho, float alto, Pinta q) { float a = ancho * 0.5f; Cara(new V3(x + a, y, z), new V3(x + a, y + alto, z), new V3(x - a, y + alto, z), new V3(x - a, y, z), q); }
        /// <summary>Suelo horizontal (mira arriba).</summary>
        public void Piso(float x0, float z0, float x1, float z1, float y, Pinta q) { Cara(new V3(x0, y, z0), new V3(x0, y, z1), new V3(x1, y, z1), new V3(x1, y, z0), q); }

        /// <summary>Caja apoyada en y0, centrada en x,z. Por defecto sin la cara de abajo.</summary>
        public void Caja(float x, float y0, float z, float sx, float sy, float sz, Pinta q, Lados l = Lados.SinPiso) { Caja(x, y0, z, sx, sy, sz, q, q, l); }
        public void Caja(float x, float y0, float z, float sx, float sy, float sz, Pinta lado, Pinta tapa, Lados l)
        {
            float a = x - sx * 0.5f, b = x + sx * 0.5f, c = z - sz * 0.5f, d = z + sz * 0.5f, y1 = y0 + sy;
            if ((l & Lados.Frente) != 0) Cara(new V3(b, y0, d), new V3(b, y1, d), new V3(a, y1, d), new V3(a, y0, d), lado);
            if ((l & Lados.Atras) != 0) Cara(new V3(a, y0, c), new V3(a, y1, c), new V3(b, y1, c), new V3(b, y0, c), lado);
            if ((l & Lados.Der) != 0) Cara(new V3(b, y0, c), new V3(b, y1, c), new V3(b, y1, d), new V3(b, y0, d), lado);
            if ((l & Lados.Izq) != 0) Cara(new V3(a, y0, d), new V3(a, y1, d), new V3(a, y1, c), new V3(a, y0, c), lado);
            if ((l & Lados.Arriba) != 0) Cara(new V3(a, y1, c), new V3(a, y1, d), new V3(b, y1, d), new V3(b, y1, c), tapa);
            if ((l & Lados.Abajo) != 0) Cara(new V3(a, y0, d), new V3(a, y0, c), new V3(b, y0, c), new V3(b, y0, d), tapa);
        }
        /// <summary>Tronco de pirámide o cono con eje vertical y normales suaves.</summary>
        public void Cilindro(float x, float y0, float z, float r0, float r1, float alto, int n, Pinta q, bool tapa = true, bool suave = true)
        {
            float incl = (r0 - r1) / Math.Max(alto, 1e-3f), ny = incl / (float)Math.Sqrt(1f + incl * incl), nh = 1f / (float)Math.Sqrt(1f + incl * incl); float k = Capas.PorMetro(q.Capa) * q.Esc, per = Mate.DosPI * Math.Max(r0, r1) / n * k;
            for (int i = 0; i < n; i++)
            {
                float a0 = Mate.DosPI * i / n, a1 = Mate.DosPI * (i + 1) / n, am = (a0 + a1) * 0.5f; V2 d0 = Mate.Dir(a0), d1 = Mate.Dir(a1), e0 = suave ? d0 : Mate.Dir(am), e1 = suave ? d1 : e0;
                V3 n0 = new V3(e0.X * nh, ny, e0.Z * nh), n1 = new V3(e1.X * nh, ny, e1.Z * nh);
                int j = Ver(new V3(x + d0.X * r0, y0, z + d0.Z * r0), n0, q, i * per, y0 * k); Ver(new V3(x + d0.X * r1, y0 + alto, z + d0.Z * r1), n0, q, i * per, (y0 + alto) * k); Ver(new V3(x + d1.X * r1, y0 + alto, z + d1.Z * r1), n1, q, (i + 1) * per, (y0 + alto) * k); Ver(new V3(x + d1.X * r0, y0, z + d1.Z * r0), n1, q, (i + 1) * per, y0 * k);
                if (r1 > 1e-3f) T(j, j + 2, j + 1); if (r0 > 1e-3f) T(j, j + 3, j + 2);
            }
            if (tapa && r1 > 1e-3f) Disco(x, y0 + alto, z, r1, n, q);
        }
        public void Disco(float x, float y, float z, float r, int n, Pinta q)
        {
            V3 u = new V3(0, 1, 0); int c = Auto(new V3(x, y, z), u, q); for (int i = 0; i <= n; i++) { V2 d = Mate.Dir(Mate.DosPI * i / n); Auto(new V3(x + d.X * r, y, z + d.Z * r), u, q); if (i > 0) T(c, c + i, c + i + 1); }
        }
        /// <summary>Barra entre dos puntos cualquiera (n lados).</summary>
        public void Barra(V3 a, V3 b, float r, int n, Pinta q, bool tapas = false)
        {
            V3 e = (b - a).Normal, s = Cruz(Math.Abs(e.Y) > 0.9f ? new V3(1, 0, 0) : new V3(0, 1, 0), e).Normal, t = Cruz(e, s); int i0 = NV; float k = Capas.PorMetro(q.Capa) * q.Esc, l = V3.Dist(a, b) * k;
            for (int i = 0; i <= n; i++) { float w = Mate.DosPI * i / n; V3 d = s * Mate.Cos(w) + t * Mate.Sen(w); Ver(a + d * r, d, q, i * r * 6.28f / n * k, 0); Ver(b + d * r, d, q, i * r * 6.28f / n * k, l); if (i > 0) { int j = i0 + i * 2; T(j - 2, j, j + 1); T(j - 2, j + 1, j - 1); } }
            if (tapas) { int c = Ver(b, e, q, 0, 0); for (int i = 0; i <= n; i++) { float w = Mate.DosPI * i / n; V3 d = s * Mate.Cos(w) + t * Mate.Sen(w); Ver(b + d * r, e, q, 0, 0); if (i > 0) T(c, c + i, c + i + 1); } }
        }
        /// <summary>Viga de sección cuadrada entre dos puntos, sin tapas.</summary>
        public void Viga(V3 a, V3 b, float ancho, float alto, Pinta q)
        {
            V3 e = (b - a).Normal, s = Cruz(Math.Abs(e.Y) > 0.95f ? new V3(1, 0, 0) : new V3(0, 1, 0), e).Normal * (ancho * 0.5f), t = Cruz(e, s).Normal * (alto * 0.5f);
            V3 p0 = s + t, p1 = t - s, p2 = (s + t) * -1f, p3 = s - t; Cara(a + p0, a + p1, b + p1, b + p0, q); Cara(a + p1, a + p2, b + p2, b + p1, q); Cara(a + p2, a + p3, b + p3, b + p2, q); Cara(a + p3, a + p0, b + p0, b + p3, q);
        }
        /// <summary>Cable colgando entre dos puntos.</summary>
        public void Cable(V3 a, V3 b, float cuelga, float r, int tramos, Pinta q) { V3 p = a; for (int i = 1; i <= tramos; i++) { float t = i / (float)tramos; V3 c = V3.Mezcla(a, b, t); c.Y -= cuelga * 4f * t * (1f - t); Barra(p, c, r, 3, q); p = c; } }
        /// <summary>Bola achatable de pocas caras con normales suaves. nivel = anillos.</summary>
        public void Bola(V3 c, float rx, float ry, float rz, int lados, int anillos, Pinta q, float yMin = -1f, Azar bulto = null, float cuanto = 0f)
        {
            int i0 = NV; float k = Capas.PorMetro(q.Capa) * q.Esc;
            for (int j = 0; j <= anillos; j++)
            {
                float t = -Mate.PI * 0.5f + Mate.PI * j / anillos, y = Math.Max(Mate.Sen(t), yMin), h = Mate.Cos(t);
                for (int i = 0; i <= lados; i++)
                {
                    if (i == lados) { Vert w = V[i0 + j * (lados + 1)]; Cabe(1, 0); w.U = Vert.S(Mate.DosPI * rx * k); V[NV++] = w; }
                    else { V2 d = Mate.Dir(Mate.DosPI * (i + (j & 1) * 0.5f) / lados); float b = bulto != null && j > 0 && j < anillos ? 1f + bulto.Entre(-cuanto, cuanto) : 1f; V3 n = new V3(d.X * h / rx, y / ry, d.Z * h / rz).Normal; Ver(c + new V3(d.X * h * rx * b, y * ry * b, d.Z * h * rz * b), n, q, Mate.DosPI * i / lados * rx * k, t * ry * k); }
                    if (i > 0 && j > 0) { int a = i0 + j * (lados + 1) + i; int p = a - lados - 1; if ((j & 1) == 1) { T(p - 1, p, a - 1); T(p, a, a - 1); } else { T(p - 1, a, a - 1); T(p - 1, p, a); } }
                }
            }
        }
        /// <summary>Extrusión vertical de un polígono (contra reloj visto desde arriba o al revés: se corrige solo).</summary>
        public void Prisma(IList<V2> pol, float y0, float y1, Pinta lado, Pinta tapa, bool conTapa = true)
        {
            List<V2> p = new List<V2>(pol); if (Geo.Area(p) < 0) p.Reverse(); int n = p.Count; // área positiva = giro horario visto desde arriba en ejes X este, Z norte
            for (int i = 0; i < n; i++) { V2 a = p[i], b = p[(i + 1) % n]; Cara(b.Con(y0), b.Con(y1), a.Con(y1), a.Con(y0), lado); }
            if (conTapa) Tapa(p, y1, tapa);
        }
        public void Tapa(IList<V2> pol, float y, Pinta q)
        {
            List<int> t = Geo.Triangular(pol); V3 u = new V3(0, 1, 0); int i0 = NV; for (int i = 0; i < pol.Count; i++) Auto(pol[i].Con(y), u, q);
            for (int i = 0; i < t.Count; i += 3) { V2 a = pol[t[i]], b = pol[t[i + 1]], c = pol[t[i + 2]]; if (Cruz(b.Con(0) - a.Con(0), c.Con(0) - a.Con(0)).Y > 0) T(i0 + t[i], i0 + t[i + 1], i0 + t[i + 2]); else T(i0 + t[i], i0 + t[i + 2], i0 + t[i + 1]); }
        }
        /// <summary>Abanico convexo plano ya ordenado, con altura por vértice.</summary>
        public void Abanico(V3[] p, int n, V3 normal, Pinta q, float[] u, float[] v, uint[] col = null)
        {
            if (n < 3) return; int i0 = NV; for (int i = 0; i < n; i++) Ver(p[i], normal, col != null ? q.Con(col[i]) : q, u[i], v[i]);
            for (int i = 2; i < n; i++) { if (Cruz(p[i - 1] - p[0], p[i] - p[0]).Y > 0) T(i0, i0 + i - 1, i0 + i); else T(i0, i0 + i, i0 + i - 1); }
        }
    }

    public static class Geo
    {
        /// <summary>Positiva si va a favor del reloj visto desde arriba (X este, Z norte).</summary>
        public static float Area(IList<V2> p) { float a = 0; for (int i = 0; i < p.Count; i++) { V2 q = p[i], r = p[(i + 1) % p.Count]; a += q.Z * r.X - q.X * r.Z; } return a * 0.5f; }
        public static List<int> Triangular(IList<V2> p)
        {
            List<int> r = new List<int>(), id = new List<int>(); int n = p.Count; for (int i = 0; i < n; i++) id.Add(i); if (Area(p) < 0) id.Reverse(); int vueltas = 0;
            while (id.Count > 3 && vueltas < 4000)
            {
                bool corte = false;
                for (int i = 0; i < id.Count; i++)
                {
                    vueltas++; int a = id[(i + id.Count - 1) % id.Count], b = id[i], c = id[(i + 1) % id.Count]; float g = Giro(p[a], p[b], p[c]); if (g <= 1e-7f) continue; bool libre = true;
                    for (int j = 0; j < id.Count && libre; j++) { int k = id[j]; if (k == a || k == b || k == c) continue; if (Giro(p[a], p[b], p[k]) >= 0 && Giro(p[b], p[c], p[k]) >= 0 && Giro(p[c], p[a], p[k]) >= 0) libre = false; }
                    if (!libre) continue; r.Add(a); r.Add(b); r.Add(c); id.RemoveAt(i); corte = true; break;
                }
                if (!corte) break;
            }
            for (int i = 2; i < id.Count; i++) { r.Add(id[0]); r.Add(id[i - 1]); r.Add(id[i]); }
            return r;
        }
        static float Giro(V2 a, V2 b, V2 c) { return (b.Z - a.Z) * (c.X - a.X) - (b.X - a.X) * (c.Z - a.Z); }
        public static bool Dentro(IList<V2> p, V2 q) { bool d = false; for (int i = 0, j = p.Count - 1; i < p.Count; j = i++) if (p[i].Z > q.Z != p[j].Z > q.Z && q.X < (p[j].X - p[i].X) * (q.Z - p[i].Z) / (p[j].Z - p[i].Z) + p[i].X) d = !d; return d; }
        /// <summary>Distancia con signo a un polígono: negativa adentro.</summary>
        public static float DistPoligono(IList<V2> p, V2 q) { float d = 1e9f, t; for (int i = 0; i < p.Count; i++) d = Math.Min(d, Mate.DistSegmento(q, p[i], p[(i + 1) % p.Count], out t)); return Dentro(p, q) ? -d : d; }
        /// <summary>Cruce de los segmentos a-b y c-d.</summary>
        public static bool Cruce(V2 a, V2 b, V2 c, V2 d, out float t, out float s) { V2 r = b - a, q = d - c; float k = V2.Cruz(r, q); t = s = 0; if (Math.Abs(k) < 1e-6f) return false; t = V2.Cruz(c - a, q) / k; s = V2.Cruz(c - a, r) / k; return t >= 0 && t <= 1 && s >= 0 && s <= 1; }
        /// <summary>Esquinas de un rectángulo girado (rumbo).</summary>
        public static List<V2> Rect(V2 c, V2 tam, float rot) { Marco m = new Marco(c.Con(0), rot); float x = tam.X * 0.5f, z = tam.Z * 0.5f; return new List<V2> { m.P2(-x, -z), m.P2(-x, z), m.P2(x, z), m.P2(x, -z) }; }
    }
}
