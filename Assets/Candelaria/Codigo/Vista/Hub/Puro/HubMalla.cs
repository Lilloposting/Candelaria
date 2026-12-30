using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Cande.Previa
{
    /// <summary>Vértice tal como va a la GPU (36 bytes): posición, normal + sombra de contacto (snorm8x4), color + emisión (unorm8x4) y uv = textura u, v, capa, efecto.</summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct VertHub { public const int Bytes = 36; public float X, Y, Z; public uint N, C; public float U, V, K, E; }

    /// <summary>Con qué se pinta una cara.</summary>
    public struct PintaHub
    {
        public uint C; public int Capa; public float Luz, Efecto, Esc;
        /// <summary>rgb como en la web, 0xRRGGBB.</summary>
        public PintaHub(uint rgb, int capa = 0, float esc = 1f) { C = rgb & 0xFFFFFFu; Capa = capa; Luz = 0f; Efecto = 0f; Esc = esc; }
        /// <summary>Emite luz: fuerza 0..1; efecto: ver EfectoHub.</summary>
        public PintaHub Brilla(float fuerza, float efecto = 0f) { PintaHub p = this; p.Luz = fuerza; p.Efecto = efecto; return p; }
        public PintaHub Por(float k) { PintaHub p = this; p.C = Mezcla(0u, C, k); return p; }
        public static uint Mezcla(uint a, uint b, float t) { uint r = 0; for (int i = 0; i < 24; i += 8) { float x = Mate.Mezcla(a >> i & 255, b >> i & 255, t); r |= (uint)Mate.Limitar((int)(x + 0.5f), 0, 255) << i; } return r; }
        public uint Empacada { get { return C >> 16 & 255 | C & 0xFF00 | (C & 255) << 16 | (uint)Mate.Limitar((int)(Luz * 255f + 0.5f), 0, 255) << 24; } }
    }

    /// <summary>Capas de la textura de detalle (gris 0.5 = no cambia).</summary>
    public static class CapaHub { public const int Liso = 0, Concreto = 1, Ladrillo = 2, Madera = 3, Metal = 4, Tela = 5, Baldosa = 6, Cuero = 7, Total = 8;
        /// <summary>No es detalle: usa el atlas de AtlasHub.</summary>
        public const int Foto = 8; }
    /// <summary>Cómo se mueve la luz de lo que emite. La parte decimal es la fase.</summary>
    public static class EfectoHub { public const float Fijo = 0f, Pista = 1f, Pantalla = 2f, Neon = 3f, Ampolleta = 4f, Tira = 5f, Puerta = 6f, Espejo = 7f, Gris = 8f, Golpe = 9f, Cabezal = 10f; }

    /// <summary>Malla en construcción, sin Unity. Los triángulos miran hacia cruz(b-a, c-a), igual que Unity (reloj visto de frente).</summary>
    public sealed class MallaHub
    {
        public VertHub[] V = new VertHub[512]; public int[] I = new int[1024]; public int Nv, Ni;
        /// <summary>Cuánto tapa el resto a cada punto (0..1). Lo pone el decorado; sin esto, 1.</summary>
        public Func<V3, V3, float> Sombra;
        // marco local: origen y giro en rumbo
        V3 o, ux = new V3(1, 0, 0), uy = new V3(0, 1, 0), uz = new V3(0, 0, 1);
        public MallaHub En(float x, float y, float z, float rumbo = 0f) { float co = Mate.Cos(rumbo), se = Mate.Sen(rumbo); o = new V3(x, y, z); ux = new V3(co, 0, -se); uy = new V3(0, 1, 0); uz = new V3(se, 0, co); return this; }
        /// <summary>Acuesta lo que sigue: el eje Y local apunta hacia "eje" (para tornos de lado: conos de parlante, ruedas, botellas tiradas).</summary>
        public MallaHub Eje(float x, float y, float z, V3 eje) { o = new V3(x, y, z); uy = eje.Normal; ux = Cruz(uy, Math.Abs(uy.Y) > 0.9f ? new V3(0, 0, 1) : new V3(0, 1, 0)).Normal; uz = Cruz(ux, uy); return this; }
        /// <summary>Ladea el marco actual sobre su propio eje Z (cuadros chuecos).</summary>
        public MallaHub Ladear(float g) { float c = Mate.Cos(g), s = Mate.Sen(g); V3 a = ux, b = uy; ux = a * c + b * s; uy = b * c - a * s; return this; }
        /// <summary>Marco cualquiera (ejes perpendiculares de largo 1): para cuerpos acostados.</summary>
        public MallaHub Marco(V3 org, V3 x, V3 y, V3 z) { o = org; ux = x; uy = y; uz = z; return this; }
        public MallaHub Suelta() { return En(0f, 0f, 0f); }
        public V3 P(V3 p) { return o + D(p); }
        V3 D(V3 p) { return ux * p.X + uy * p.Y + uz * p.Z; }
        public static V3 Cruz(V3 a, V3 b) { return new V3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X); }
        static float Punto(V3 a, V3 b) { return a.X * b.X + a.Y * b.Y + a.Z * b.Z; }
        static uint S8(float v) { return (byte)(sbyte)Mate.Limitar((int)Math.Round(v * 127f), -127, 127); }

        public int Ver(V3 p, V3 n, PintaHub q, float u, float v)
        {
            if (Nv == V.Length) Array.Resize(ref V, Nv * 2); V3 w = P(p), d = D(n); float s = Sombra != null && q.Luz <= 0.01f ? Mate.Uno(Sombra(w, d)) : 1f;
            VertHub r; r.X = w.X; r.Y = w.Y; r.Z = w.Z; r.N = S8(d.X) | S8(d.Y) << 8 | S8(d.Z) << 16 | S8(s) << 24; r.C = q.Empacada; r.U = u; r.V = v; r.K = q.Capa; r.E = q.Efecto; V[Nv] = r; return Nv++;
        }
        /// <summary>uv en metros según hacia dónde mira la cara.</summary>
        public int Auto(V3 p, V3 n, PintaHub q)
        {
            float k = q.Esc; V3 a = new V3(Math.Abs(n.X), Math.Abs(n.Y), Math.Abs(n.Z)); V3 w = P(p);
            if (a.Y >= a.X && a.Y >= a.Z) return Ver(p, n, q, w.X * k, w.Z * k); if (a.X > a.Z) return Ver(p, n, q, p.Z * k + o.X * 0.37f, w.Y * k); return Ver(p, n, q, p.X * k + o.Z * 0.37f, w.Y * k);
        }
        public void T(int a, int b, int c) { if (Ni + 3 > I.Length) Array.Resize(ref I, I.Length * 2); I[Ni++] = a; I[Ni++] = b; I[Ni++] = c; }
        /// <summary>Cuadrado plano a,b,c,d: mira hacia cruz(b-a, d-a).</summary>
        public void Cara(V3 a, V3 b, V3 c, V3 d, PintaHub q) { V3 n = Cruz(b - a, d - a).Normal; int i = Auto(a, n, q); Auto(b, n, q); Auto(c, n, q); Auto(d, n, q); T(i, i + 1, i + 2); T(i, i + 2, i + 3); }
        /// <summary>Un triángulo suelto que se ve por los dos lados.</summary>
        public void Poli_(V3 a, V3 b, V3 c, PintaHub q) { for (int s = 0; s < 2; s++) { V3 n = Cruz(b - a, c - a).Normal; int i = Auto(a, n, q); Auto(b, n, q); Auto(c, n, q); T(i, i + 1, i + 2); V3 t = b; b = c; c = t; } }
        /// <summary>Igual, con uv 0..1: u de a hacia d, v de a hacia b.</summary>
        public void CaraUv(V3 a, V3 b, V3 c, V3 d, PintaHub q, float u1 = 1f, float v1 = 1f) { V3 n = Cruz(b - a, d - a).Normal; int i = Ver(a, n, q, 0f, 0f); Ver(b, n, q, 0f, v1); Ver(c, n, q, u1, v1); Ver(d, n, q, u1, 0f); T(i, i + 1, i + 2); T(i, i + 2, i + 3); }
        /// <summary>Cara grande partida en cuadritos, para que la sombra de contacto tenga dónde dibujarse.</summary>
        public void Pano(V3 a, V3 b, V3 d, float paso, PintaHub q)
        {
            V3 u = d - a, v = b - a, n = Cruz(v, u).Normal; int nu = Math.Max(1, (int)Math.Ceiling(u.Largo / paso)), nv = Math.Max(1, (int)Math.Ceiling(v.Largo / paso)), i0 = Nv;
            for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++) Auto(a + u * (i / (float)nu) + v * (j / (float)nv), n, q);
            for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) { int k = i0 + j * (nu + 1) + i, l = k + nu + 1; T(k, l, l + 1); T(k, l + 1, k + 1); }
        }
        /// <summary>Caja por esquinas. lados: bits 1 -X, 2 +X, 4 abajo, 8 arriba, 16 -Z, 32 +Z.</summary>
        public void Caja(float x0, float y0, float z0, float x1, float y1, float z1, PintaHub q, int lados = 59) { Caja(x0, y0, z0, x1, y1, z1, q, q, lados); }
        public void Caja(float x0, float y0, float z0, float x1, float y1, float z1, PintaHub q, PintaHub tapa, int lados = 59)
        {
            if ((lados & 1) != 0) Cara(new V3(x0, y0, z1), new V3(x0, y1, z1), new V3(x0, y1, z0), new V3(x0, y0, z0), q); if ((lados & 2) != 0) Cara(new V3(x1, y0, z0), new V3(x1, y1, z0), new V3(x1, y1, z1), new V3(x1, y0, z1), q);
            if ((lados & 4) != 0) Cara(new V3(x0, y0, z1), new V3(x0, y0, z0), new V3(x1, y0, z0), new V3(x1, y0, z1), q); if ((lados & 8) != 0) Cara(new V3(x0, y1, z0), new V3(x0, y1, z1), new V3(x1, y1, z1), new V3(x1, y1, z0), tapa);
            if ((lados & 16) != 0) Cara(new V3(x0, y0, z0), new V3(x0, y1, z0), new V3(x1, y1, z0), new V3(x1, y0, z0), q); if ((lados & 32) != 0) Cara(new V3(x1, y0, z1), new V3(x1, y1, z1), new V3(x0, y1, z1), new V3(x0, y0, z1), q);
        }
        /// <summary>Caja con orillas redondeadas.</summary>
        public void Blanda(float x0, float y0, float z0, float x1, float y1, float z1, float r, PintaHub q)
        {
            r = Math.Min(r, Math.Min(x1 - x0, Math.Min(y1 - y0, z1 - z0)) * 0.49f); int[,,,] id = new int[2, 2, 2, 3];
            for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) for (int k = 0; k < 2; k++) for (int e = 0; e < 3; e++)
                        {
                            float sx = i * 2 - 1, sy = j * 2 - 1, sz = k * 2 - 1; V3 c = new V3(i == 0 ? x0 : x1, j == 0 ? y0 : y1, k == 0 ? z0 : z1), n = new V3(e == 0 ? sx : 0f, e == 1 ? sy : 0f, e == 2 ? sz : 0f);
                            V3 p = c - new V3(e == 0 ? 0f : sx * r, e == 1 ? 0f : sy * r, e == 2 ? 0f : sz * r); id[i, j, k, e] = Auto(p, n, q);
                        }
            for (int s = 0; s < 2; s++) { Cuad(id[s, 0, 0, 0], id[s, 1, 0, 0], id[s, 1, 1, 0], id[s, 0, 1, 0]); Cuad(id[0, s, 0, 1], id[0, s, 1, 1], id[1, s, 1, 1], id[1, s, 0, 1]); Cuad(id[0, 0, s, 2], id[0, 1, s, 2], id[1, 1, s, 2], id[1, 0, s, 2]); }
            for (int a = 0; a < 2; a++) for (int b = 0; b < 2; b++) { Cuad(id[a, b, 0, 0], id[a, b, 1, 0], id[a, b, 1, 1], id[a, b, 0, 1]); Cuad(id[a, 0, b, 0], id[a, 1, b, 0], id[a, 1, b, 2], id[a, 0, b, 2]); Cuad(id[0, a, b, 1], id[1, a, b, 1], id[1, a, b, 2], id[0, a, b, 2]); }
            for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) for (int k = 0; k < 2; k++) Tri(id[i, j, k, 0], id[i, j, k, 1], id[i, j, k, 2]);
        }
        V3 Pos(int i) { return new V3(V[i].X, V[i].Y, V[i].Z); }
        V3 Nor(int i) { uint n = V[i].N; return new V3((sbyte)(n & 255), (sbyte)(n >> 8 & 255), (sbyte)(n >> 16 & 255)); }
        /// <summary>Triángulo entre vértices ya puestos: se da vuelta solo para mirar hacia sus normales.</summary>
        void Tri(int a, int b, int c) { V3 g = Cruz(Pos(b) - Pos(a), Pos(c) - Pos(a)); if (Punto(g, Nor(a) + Nor(b) + Nor(c)) >= 0f) T(a, b, c); else T(a, c, b); }
        void Cuad(int a, int b, int c, int d) { Tri(a, b, c); Tri(a, c, d); }

        /// <summary>Figura de torno: perfil de pares radio, altura (de abajo hacia arriba). suave = normales redondas.</summary>
        public void Torno(float x, float y, float z, int n, PintaHub q, bool suave, params float[] ry)
        {
            int m = ry.Length / 2; for (int j = 0; j + 1 < m; j++)
            {
                float r0 = ry[j * 2], y0 = ry[j * 2 + 1], r1 = ry[j * 2 + 2], y1 = ry[j * 2 + 3], dr = r0 - r1, dy = y1 - y0, l = (float)Math.Sqrt(dr * dr + dy * dy); if (l < 1e-5f) continue; float ny = dr / l, nh = dy / l; int i0 = Nv;
                for (int i = 0; i <= n; i++) { float a = Mate.DosPI * i / n; V2 d = Mate.Dir(a); V3 no = new V3(d.X * nh, ny, d.Z * nh); if (!suave) { V2 e = Mate.Dir(Mate.DosPI * (i + 0.5f) / n); no = new V3(e.X * nh, ny, e.Z * nh); }
                    Ver(new V3(x + d.X * r0, y + y0, z + d.Z * r0), no, q, i * Mate.DosPI / n * Math.Max(r0, r1) * q.Esc, (y + y0) * q.Esc); Ver(new V3(x + d.X * r1, y + y1, z + d.Z * r1), no, q, i * Mate.DosPI / n * Math.Max(r0, r1) * q.Esc, (y + y0 + l) * q.Esc); }
                for (int i = 0; i < n; i++) { int k = i0 + i * 2; if (r1 > 1e-4f) T(k, k + 3, k + 1); if (r0 > 1e-4f) T(k, k + 2, k + 3); }
            }
        }
        /// <summary>Tubo que sigue unos puntos. Para neones, cables y barandas.</summary>
        public void Tubo(IList<V3> p, float r, int n, PintaHub q, bool cerrado = false)
        {
            int m = p.Count; if (m < 2) return; int i0 = Nv, t = cerrado ? m + 1 : m; V3 arr = new V3(0, 1, 0);
            for (int j = 0; j < t; j++)
            {
                V3 c = p[j % m], a = j > 0 ? p[j - 1] : cerrado ? p[m - 1] : c, b = j + 1 < m ? p[j + 1] : cerrado ? p[(j + 1) % m] : c, e = ((c - a).Normal + (b - c).Normal).Normal; if (e.Largo < 0.5f) e = (b - a).Normal;
                V3 s = Cruz(Math.Abs(e.Y) > 0.93f ? new V3(1, 0, 0) : arr, e).Normal, u = Cruz(e, s); V3 d0 = (c - a).Normal; float k = d0.Largo > 0.5f ? 1f / Math.Max(0.6f, Punto(d0, e)) : 1f;
                for (int i = 0; i <= n; i++) { float w = Mate.DosPI * i / n; V3 d = s * Mate.Cos(w) + u * Mate.Sen(w); Ver(c + d * (r * k), d, q, i / (float)n, j); }
            }
            for (int j = 0; j + 1 < t; j++) for (int i = 0; i < n; i++) { int a = i0 + j * (n + 1) + i, b = a + n + 1; Tri(a, a + 1, b + 1); Tri(a, b + 1, b); }
            if (!cerrado) for (int s = 0; s < 2; s++) { int j = s == 0 ? 0 : t - 1; V3 e = (s == 0 ? p[0] - p[1] : p[m - 1] - p[m - 2]).Normal; int c = Ver(p[j] + e * (r * 0.7f), e, q, 0f, 0f); for (int i = 0; i < n; i++) { int a = i0 + j * (n + 1) + i; Tri(c, a, a + 1); } }
        }
        public void Barra(V3 a, V3 b, float r, int n, PintaHub q) { Tubo(new[] { a, b }, r, n, q); }
        /// <summary>Bola de caras planas o suaves.</summary>
        public void Bola(float x, float y, float z, float rx, float ry, int n, int m, PintaHub q, bool suave = true, float desde = 0f, float hasta = 1f)
        { float[] f = new float[(m + 1) * 2]; for (int j = 0; j <= m; j++) { float a = Mate.PI * Mate.Mezcla(desde, hasta, j / (float)m); f[j * 2] = Mate.Sen(a) * rx; f[j * 2 + 1] = -Mate.Cos(a) * ry; } Torno(x, y, z, n, q, suave, f); }
        /// <summary>Estrella plana mirando hacia -Z.</summary>
        public void Astro(float x, float y, float z, float r, PintaHub q) { V3[] p = new V3[10]; for (int i = 0; i < 10; i++) { float a = Mate.PI * i / 5f, d = i % 2 == 0 ? r : r * 0.45f; p[i] = new V3(x + Mate.Sen(a) * d, y + Mate.Cos(a) * d, z); } V3 c = new V3(x, y, z); for (int i = 0; i < 10; i += 2) Cara(c, p[(i + 9) % 10], p[i], p[(i + 1) % 10], q); }
        public MallaHub Cerrar() { Array.Resize(ref V, Nv); Array.Resize(ref I, Ni); return this; }
    }
}
