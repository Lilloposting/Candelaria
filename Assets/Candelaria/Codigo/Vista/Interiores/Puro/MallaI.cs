using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Cande.Interiores
{
    /// <summary>
    /// Vértice tal como va a la GPU (52 bytes): posición float3, normal snorm8x4, color unorm8x4 (a = emisión), TEXCOORD0 float4 (u, v, capa, efecto + fase),
    /// TEXCOORD1 unorm16x2 (uv en el mapa de luz), TEXCOORD2 unorm8x4 (luz propia: raíz de rgb y del segundo circuito) y TEXCOORD3 half4 (eje del movimiento y su dato).
    /// </summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct VertI { public const int Bytes = 52; public float X, Y, Z; public uint N, C; public float U, V, K, E; public ushort Lu, Lv; public uint L; public ushort Px, Py, Pz, Pw; }

    /// <summary>Con qué se pinta una cara: color 0xRRGGBB, capa de textura, emisión y movimiento.</summary>
    public struct PintaI
    {
        public uint C; public int Capa; public float Luz, Efecto, Esc;
        public PintaI(uint rgb, int capa = 0, float esc = 1f) { C = rgb & 0xFFFFFFu; Capa = capa; Luz = 0f; Efecto = 0f; Esc = esc; }
        /// <summary>Emite luz: fuerza 0..1. No alumbra por sí sola: para eso el decorado agrega un Foco.</summary>
        public PintaI Brilla(float fuerza, float efecto = 0f) { PintaI p = this; p.Luz = fuerza; p.Efecto = efecto; return p; }
        public PintaI Con(uint rgb) { PintaI p = this; p.C = rgb & 0xFFFFFFu; return p; }
        public PintaI Por(float k) { PintaI p = this; p.C = k <= 1f ? Mezcla(0u, C, k) : Mezcla(C, 0xFFFFFFu, k - 1f); return p; }
        public static uint Mezcla(uint a, uint b, float t) { uint r = 0; for (int i = 0; i < 24; i += 8) { float x = Mate.Mezcla(a >> i & 255, b >> i & 255, t); r |= (uint)Mate.Limitar((int)(x + 0.5f), 0, 255) << i; } return r; }
        /// <summary>RGBA8 en memoria (R primero).</summary>
        public uint Empacada { get { return C >> 16 & 255 | C & 0xFF00 | (C & 255) << 16 | (uint)Mate.Limitar((int)(Luz * 255f + 0.5f), 0, 255) << 24; } }
    }

    /// <summary>Qué hace en el shader un vértice con efecto. La parte decimal es la fase.</summary>
    public static class EfectoI
    {
        public const float Fijo = 0f,
            Tubo = 1f,       // tubo fluorescente que a veces parpadea
            Pantalla = 2f,   // pantalla: barrido suave
            Neon = 3f,       // respira
            Ampolleta = 4f,  // guirnalda que se persigue
            Gira = 5f,       // rueda sobre un eje X que pasa por Eje (los completos). Dato = vueltas por segundo
            Botella = 6f,    // se tambalea sobre su base (Eje); más si alguien pasa cerca. Dato = fase
            Cuelga = 7f,     // se mece desde arriba (Eje). Dato = fase
            Disco = 8f,      // color del segundo circuito
            Corre = 9f,      // la imagen corre hacia el lado
            Aspa = 10f,      // gira sobre un eje vertical. Dato = vueltas por segundo
            Vapor = 11f;     // solo en la malla de aire: sube y se deshace
    }

    /// <summary>Un paño plano que recibe su propio rectángulo en el mapa de luz.</summary>
    public sealed class PanoI { public V3 A, U, V, N; /// <summary>Nu = 0: cuatro vértices a, b, c, d; si no, rejilla de (Nu + 1) x (Nv + 1).</summary>
        public int V0, Nu, Nv, Tw, Th, Tx, Ty; public float Dens; public uint Color; public bool Emite; }

    /// <summary>Malla en construcción, sin Unity. Los triángulos miran hacia cruz(b-a, c-a), igual que Unity (reloj visto de frente).</summary>
    public sealed class MallaI
    {
        public VertI[] V = new VertI[1024]; public int[] I = new int[2048]; public int Nv, Ni;
        public readonly List<PanoI> Panos = new List<PanoI>();
        /// <summary>Por triángulo: 1 si tapa la luz. Los adornos chicos no.</summary>
        public readonly List<bool> Tapa = new List<bool>();
        /// <summary>Rangos de vértices que toman la luz de las sondas (chicos) en vez de calcularla.</summary>
        public readonly List<int> Sondas = new List<int>();
        /// <summary>Lo que se agregue ahora tapa la luz de lo demás.</summary>
        public bool Opaca = true;
        /// <summary>Texeles por metro de los paños que se agreguen; 0 = la luz va por vértice.</summary>
        public float Densidad = 0f;
        /// <summary>Eje y dato del movimiento de lo que se agregue (en metros del interior).</summary>
        public V3 Eje; public float Dato; public bool EjeLocal = true;
        bool sonda; int sonda0;
        /// <summary>Desde aquí, cosas chicas: no tapan luz y se iluminan con las sondas.</summary>
        public void Chico(bool si) { if (si == sonda) return; sonda = si; if (si) { sonda0 = Nv; Opaca = false; } else { Sondas.Add(sonda0); Sondas.Add(Nv); Opaca = true; } }

        // marco local: origen, giro en rumbo y escala
        V3 o; float co = 1f, se, es = 1f; readonly Stack<float[]> pila = new Stack<float[]>();
        public MallaI En(float x, float y, float z, float rumbo = 0f, float escala = 1f) { o = new V3(x, y, z); co = Mate.Cos(rumbo); se = Mate.Sen(rumbo); es = escala; return this; }
        /// <summary>Marco adentro del marco actual. Se deshace con Sale.</summary>
        public MallaI Entra(float x, float y, float z, float rumbo = 0f, float escala = 1f) { pila.Push(new[] { o.X, o.Y, o.Z, co, se, es }); V3 n = P(new V3(x, y, z)); float c = Mate.Cos(rumbo), s = Mate.Sen(rumbo), c2 = co * c - se * s, s2 = se * c + co * s; o = n; co = c2; se = s2; es *= escala; return this; }
        public MallaI Sale() { float[] p = pila.Pop(); o = new V3(p[0], p[1], p[2]); co = p[3]; se = p[4]; es = p[5]; return this; }
        public MallaI Suelta() { pila.Clear(); return En(0f, 0f, 0f); }
        public V3 P(V3 p) { return new V3(o.X + (p.X * co + p.Z * se) * es, o.Y + p.Y * es, o.Z + (-p.X * se + p.Z * co) * es); }
        public V3 D(V3 p) { return new V3(p.X * co + p.Z * se, p.Y, -p.X * se + p.Z * co); }
        public static V3 Cruz(V3 a, V3 b) { return new V3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X); }
        public static float Punto(V3 a, V3 b) { return a.X * b.X + a.Y * b.Y + a.Z * b.Z; }
        static uint S8(float v) { return (byte)(sbyte)Mate.Limitar((int)Math.Round(v * 127f), -127, 127); }
        /// <summary>float a half (sin infinitos ni subnormales finos: alcanza para ejes).</summary>
        public static ushort Medio(float v)
        {
            int b = BitConverter.ToInt32(BitConverter.GetBytes(v), 0), s = b >> 16 & 0x8000, e = (b >> 23 & 255) - 112, m = b & 0x7FFFFF; if (e <= 0) return (ushort)s; if (e >= 31) return (ushort)(s | 0x7BFF); m += 0x1000; if ((m & 0x800000) != 0) { m = 0; e++; } return (ushort)(s | e << 10 | m >> 13);
        }

        public int Ver(V3 p, V3 n, PintaI q, float u, float v)
        {
            if (Nv == V.Length) Array.Resize(ref V, Nv * 2); V3 w = P(p), d = D(n); VertI r = new VertI(); r.X = w.X; r.Y = w.Y; r.Z = w.Z; r.N = S8(d.X) | S8(d.Y) << 8 | S8(d.Z) << 16 | 127u << 24; r.C = q.Empacada; r.U = u; r.V = v; r.K = q.Capa; r.E = q.Efecto;
            r.L = 0x80808080u; if (q.Efecto != 0f) { V3 e = EjeLocal ? P(Eje) : Eje; r.Px = Medio(e.X); r.Py = Medio(e.Y); r.Pz = Medio(e.Z); r.Pw = Medio(Dato); } V[Nv] = r; return Nv++;
        }
        /// <summary>uv en metros según hacia dónde mira la cara.</summary>
        public int Auto(V3 p, V3 n, PintaI q)
        {
            float k = q.Esc; V3 a = new V3(Math.Abs(n.X), Math.Abs(n.Y), Math.Abs(n.Z)); V3 w = P(p); if (q.Capa >= CapaI.Lamina) return Ver(p, n, q, 0f, 0f);
            if (a.Y >= a.X && a.Y >= a.Z) return pila.Count == 0 && se == 0f ? Ver(p, n, q, w.X * k, w.Z * k) : Ver(p, n, q, p.X * es * k, p.Z * es * k); if (a.X > a.Z) return Ver(p, n, q, p.Z * es * k + o.X * 0.37f, w.Y * k); return Ver(p, n, q, p.X * es * k + o.Z * 0.37f, w.Y * k);
        }
        public void T(int a, int b, int c) { if (Ni + 3 > I.Length) Array.Resize(ref I, I.Length * 2); I[Ni++] = a; I[Ni++] = b; I[Ni++] = c; Tapa.Add(Opaca); }

        const float Largo = 1.3f;
        // ---------- planos ----------
        /// <summary>Cuadrado plano a,b,c,d (paralelogramo): mira hacia cruz(b-a, d-a). Con Densidad recibe mapa de luz.</summary>
        public void Cara(V3 a, V3 b, V3 c, V3 d, PintaI q)
        {
            if (!sonda && q.Efecto == 0f && q.Capa < CapaI.Lamina && (Densidad <= 0f || q.Luz >= 0.05f) && ((d - a).Largo > Largo || (b - a).Largo > Largo) && (c - b - (d - a)).Largo < 1e-3f) { float den = Densidad; Densidad = 0f; Pano(a, b, d, Largo, q); Densidad = den; return; }
            V3 n = Cruz(b - a, d - a).Normal; int i = Auto(a, n, q); Auto(b, n, q); Auto(c, n, q); Auto(d, n, q); T(i, i + 1, i + 2); T(i, i + 2, i + 3);
            if (Densidad > 0f && !sonda && q.Luz < 0.05f && (c - b - (d - a)).Largo < 1e-3f) { V3 A = P(a), U = P(d) - A, W = P(b) - A; if (U.Largo * W.Largo > 0.05f) Pano0(A, U, W, D(n), i, 0, 0, q); }
        }
        void Pano0(V3 A, V3 U, V3 W, V3 N, int v0, int nu, int nv, PintaI q)
        {
            PanoI p = new PanoI { A = A, U = U, V = W, N = N, V0 = v0, Nu = nu, Nv = nv, Dens = Densidad, Color = q.C, Emite = q.Luz > 0.05f }; p.Tw = Mate.Limitar((int)(U.Largo * Densidad + 0.63f), 1, 500) + 1; p.Th = Mate.Limitar((int)(W.Largo * Densidad + 0.63f), 1, 500) + 1; Panos.Add(p);
        }
        /// <summary>Igual, con uv entre u0,v0 y u1,v1: u de a hacia d, v de a hacia b.</summary>
        public void CaraUv(V3 a, V3 b, V3 c, V3 d, PintaI q, float u0 = 0f, float v0 = 0f, float u1 = 1f, float v1 = 1f) { V3 n = Cruz(b - a, d - a).Normal; int i = Ver(a, n, q, u0, v0); Ver(b, n, q, u0, v1); Ver(c, n, q, u1, v1); Ver(d, n, q, u1, v0); T(i, i + 1, i + 2); T(i, i + 2, i + 3); }
        /// <summary>Cuadro parado que mira a -Z local, centrado en x, con la base en y. Para carteles, pantallas y láminas.</summary>
        public void Cuadro(float x, float y, float z, float w, float h, PintaI q, float u0 = 0f, float v0 = 0f, float u1 = 1f, float v1 = 1f)
        { float m = w * 0.5f; bool op = Opaca; Opaca = false; CaraUv(new V3(x - m, y, z), new V3(x - m, y + h, z), new V3(x + m, y + h, z), new V3(x + m, y, z), q, u0, v0, u1, v1); Opaca = op; }
        /// <summary>Cuadro acostado que mira para arriba; el pie de la lámina queda hacia -Z.</summary>
        public void Mantel(float x, float y, float z, float w, float d, PintaI q, float u0 = 0f, float v0 = 0f, float u1 = 1f, float v1 = 1f)
        { float m = w * 0.5f, k = d * 0.5f; bool op = Opaca; Opaca = false; CaraUv(new V3(x - m, y, z - k), new V3(x - m, y, z + k), new V3(x + m, y, z + k), new V3(x + m, y, z - k), q, u0, v0, u1, v1); Opaca = op; }
        /// <summary>Cara grande partida en cuadritos (para luz por vértice o para que se mueva).</summary>
        public void Pano(V3 a, V3 b, V3 d, float paso, PintaI q)
        {
            V3 u = d - a, v = b - a, n = Cruz(v, u).Normal; int nu = Math.Max(1, (int)Math.Ceiling(u.Largo / paso - 0.01f)), nv = Math.Max(1, (int)Math.Ceiling(v.Largo / paso - 0.01f)), i0 = Nv;
            for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++) Auto(a + u * (i / (float)nu) + v * (j / (float)nv), n, q);
            for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) { int k = i0 + j * (nu + 1) + i, l = k + nu + 1; T(k, l, l + 1); T(k, l + 1, k + 1); }
            if (Densidad > 0f && !sonda) { V3 A = P(a); Pano0(A, P(d) - A, P(b) - A, D(n), i0, nu, nv, q); }
        }

        // ---------- cajas ----------
        /// <summary>Caja por esquinas. lados: bits 1 -X, 2 +X, 4 abajo, 8 arriba, 16 -Z, 32 +Z.</summary>
        public void Caja(float x0, float y0, float z0, float x1, float y1, float z1, PintaI q, int lados = 59) { Caja(x0, y0, z0, x1, y1, z1, q, q, lados); }
        public void Caja(float x0, float y0, float z0, float x1, float y1, float z1, PintaI q, PintaI tapa, int lados = 59)
        {
            if ((lados & 1) != 0) Cara(new V3(x0, y0, z1), new V3(x0, y1, z1), new V3(x0, y1, z0), new V3(x0, y0, z0), q); if ((lados & 2) != 0) Cara(new V3(x1, y0, z0), new V3(x1, y1, z0), new V3(x1, y1, z1), new V3(x1, y0, z1), q);
            if ((lados & 4) != 0) Cara(new V3(x0, y0, z1), new V3(x0, y0, z0), new V3(x1, y0, z0), new V3(x1, y0, z1), q); if ((lados & 8) != 0) Cara(new V3(x0, y1, z0), new V3(x0, y1, z1), new V3(x1, y1, z1), new V3(x1, y1, z0), tapa);
            if ((lados & 16) != 0) Cara(new V3(x0, y0, z0), new V3(x0, y1, z0), new V3(x1, y1, z0), new V3(x1, y0, z0), q); if ((lados & 32) != 0) Cara(new V3(x1, y0, z1), new V3(x1, y1, z1), new V3(x0, y1, z1), new V3(x0, y0, z1), q);
        }
        /// <summary>Caja por centro de la base y tamaño.</summary>
        public void CajaC(float x, float y, float z, float w, float h, float d, PintaI q, int lados = 59) { Caja(x - w * 0.5f, y, z - d * 0.5f, x + w * 0.5f, y + h, z + d * 0.5f, q, q, lados); }
        /// <summary>Caja con orillas redondeadas (un chaflán con normales suaves).</summary>
        public void Blanda(float x0, float y0, float z0, float x1, float y1, float z1, float r, PintaI q)
        {
            r = Math.Min(r, Math.Min(x1 - x0, Math.Min(y1 - y0, z1 - z0)) * 0.49f); int[] id = new int[24];
            for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) for (int k = 0; k < 2; k++) for (int e = 0; e < 3; e++)
                        {
                            float sx = i * 2 - 1, sy = j * 2 - 1, sz = k * 2 - 1; V3 c = new V3(i == 0 ? x0 : x1, j == 0 ? y0 : y1, k == 0 ? z0 : z1), n = new V3(e == 0 ? sx : 0f, e == 1 ? sy : 0f, e == 2 ? sz : 0f);
                            V3 p = c - new V3(e == 0 ? 0f : sx * r, e == 1 ? 0f : sy * r, e == 2 ? 0f : sz * r); id[i * 12 + j * 6 + k * 3 + e] = Auto(p, n, q);
                        }
            Func<int, int, int, int, int> v = (i, j, k, e) => id[i * 12 + j * 6 + k * 3 + e];
            for (int s = 0; s < 2; s++) { CuadG(v(s, 0, 0, 0), v(s, 1, 0, 0), v(s, 1, 1, 0), v(s, 0, 1, 0)); CuadG(v(0, s, 0, 1), v(0, s, 1, 1), v(1, s, 1, 1), v(1, s, 0, 1)); CuadG(v(0, 0, s, 2), v(0, 1, s, 2), v(1, 1, s, 2), v(1, 0, s, 2)); }
            for (int a = 0; a < 2; a++) for (int b = 0; b < 2; b++) { Cuad(v(a, b, 0, 0), v(a, b, 1, 0), v(a, b, 1, 1), v(a, b, 0, 1)); Cuad(v(a, 0, b, 0), v(a, 1, b, 0), v(a, 1, b, 2), v(a, 0, b, 2)); Cuad(v(0, a, b, 1), v(1, a, b, 1), v(1, a, b, 2), v(0, a, b, 2)); }
            for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) for (int k = 0; k < 2; k++) Tri(v(i, j, k, 0), v(i, j, k, 1), v(i, j, k, 2));
        }
        public void BlandaC(float x, float y, float z, float w, float h, float d, float r, PintaI q) { Blanda(x - w * 0.5f, y, z - d * 0.5f, x + w * 0.5f, y + h, z + d * 0.5f, r, q); }
        V3 Pos(int i) { return new V3(V[i].X, V[i].Y, V[i].Z); }
        public static V3 Nor(uint n) { return new V3((sbyte)(n & 255) / 127f, (sbyte)(n >> 8 & 255) / 127f, (sbyte)(n >> 16 & 255) / 127f); }
        /// <summary>Triángulo entre vértices ya puestos: se da vuelta solo para mirar hacia sus normales.</summary>
        public void Tri(int a, int b, int c) { V3 g = Cruz(Pos(b) - Pos(a), Pos(c) - Pos(a)); if (Punto(g, Nor(V[a].N) + Nor(V[b].N) + Nor(V[c].N)) >= 0f) T(a, b, c); else T(a, c, b); }
        void Cuad(int a, int b, int c, int d) { Tri(a, b, c); Tri(a, c, d); }
        /// <summary>Cuad entre vértices ya puestos; si es largo lo parte para que la luz por vértice alcance.</summary>
        void CuadG(int a, int b, int c, int d)
        {
            float u = (Pos(d) - Pos(a)).Largo, v = (Pos(b) - Pos(a)).Largo; int nu = sonda ? 1 : Math.Max(1, (int)(u / Largo + 0.4f)), nv = sonda ? 1 : Math.Max(1, (int)(v / Largo + 0.4f)); if (nu * nv == 1) { Cuad(a, b, c, d); return; } int i0 = Nv; VertI A = V[a], B = V[b], C = V[c], D = V[d];
            for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++) { float s = i / (float)nu, t = j / (float)nv; VertI r = A; r.X = Bi(A.X, B.X, C.X, D.X, s, t); r.Y = Bi(A.Y, B.Y, C.Y, D.Y, s, t); r.Z = Bi(A.Z, B.Z, C.Z, D.Z, s, t); r.U = Bi(A.U, B.U, C.U, D.U, s, t); r.V = Bi(A.V, B.V, C.V, D.V, s, t); if (Nv == V.Length) Array.Resize(ref V, Nv * 2); V[Nv++] = r; }
            for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) { int k = i0 + j * (nu + 1) + i, l = k + nu + 1; Cuad(k, l, l + 1, k + 1); }
        }
        static float Bi(float a, float b, float c, float d, float s, float t) { return (a * (1f - s) + d * s) * (1f - t) + (b * (1f - s) + c * s) * t; }

        // ---------- redondos ----------
        /// <summary>Figura de torno: perfil de pares radio, altura (de abajo hacia arriba). Las normales se suavizan salvo en quiebres fuertes.</summary>
        public void Torno(float x, float y, float z, int n, PintaI q, bool suave, params float[] ry)
        {
            int m = ry.Length / 2; float vv = 0f; for (int j = 0; j + 1 < m; j++)
            {
                float r0 = ry[j * 2], y0 = ry[j * 2 + 1], r1 = ry[j * 2 + 2], y1 = ry[j * 2 + 3], dr = r0 - r1, dy = y1 - y0, l = (float)Math.Sqrt(dr * dr + dy * dy); if (l < 1e-5f) continue; float ny = dr / l, nh = dy / l; int i0 = Nv; float n0y = ny, n0h = nh, n1y = ny, n1h = nh;
                if (suave) { if (j > 0) Junta(ry, j - 1, ny, nh, ref n0y, ref n0h); if (j + 2 < m) Junta(ry, j + 1, ny, nh, ref n1y, ref n1h); }
                float ru = Math.Max(r0, r1) * q.Esc; bool lam = q.Capa >= CapaI.Lamina;
                for (int i = 0; i <= n; i++)
                {
                    V2 d = Mate.Dir(Mate.DosPI * i / n), e = suave ? d : Mate.Dir(Mate.DosPI * (i + 0.5f) / n); float u = lam ? i / (float)n : i * Mate.DosPI / n * ru;
                    Ver(new V3(x + d.X * r0, y + y0, z + d.Z * r0), new V3(e.X * n0h, n0y, e.Z * n0h), q, u, lam ? j / (float)(m - 1) : vv); Ver(new V3(x + d.X * r1, y + y1, z + d.Z * r1), new V3(e.X * n1h, n1y, e.Z * n1h), q, u, lam ? (j + 1) / (float)(m - 1) : vv + l * q.Esc);
                }
                for (int i = 0; i < n; i++) { int k = i0 + i * 2; if (r1 > 1e-4f) T(k, k + 3, k + 1); if (r0 > 1e-4f) T(k, k + 2, k + 3); } vv += l * q.Esc;
            }
        }
        static void Junta(float[] ry, int j, float ny, float nh, ref float sy, ref float sh) { float dr = ry[j * 2] - ry[j * 2 + 2], dy = ry[j * 2 + 3] - ry[j * 2 + 1], l = (float)Math.Sqrt(dr * dr + dy * dy); if (l < 1e-5f) return; float ay = dr / l, ah = dy / l; if (ay * ny + ah * nh < 0.55f) return; float my = ay + ny, mh = ah + nh, k = (float)Math.Sqrt(my * my + mh * mh); sy = my / k; sh = mh / k; }
        /// <summary>Cilindro parado con tapa.</summary>
        public void Tarro(float x, float y, float z, float r, float h, int n, PintaI q) { Torno(x, y, z, n, q, true, r, 0f, r, h, 0f, h); }
        public void Bola(float x, float y, float z, float rx, float ry, int n, int m, PintaI q, bool suave = true, float desde = 0f, float hasta = 1f)
        { float[] f = new float[(m + 1) * 2]; for (int j = 0; j <= m; j++) { float a = Mate.PI * Mate.Mezcla(desde, hasta, j / (float)m); f[j * 2] = Math.Max(0f, Mate.Sen(a) * rx); f[j * 2 + 1] = -Mate.Cos(a) * ry; } Torno(x, y, z, n, q, suave, f); }
        /// <summary>Tubo que sigue unos puntos. Para neones, cables, patas y barandas.</summary>
        public void Tubo(IList<V3> p, float r, int n, PintaI q, bool cerrado = false)
        {
            int m = p.Count; if (m < 2) return; int i0 = Nv, t = cerrado ? m + 1 : m; float largo = 0f;
            for (int j = 0; j < t; j++)
            {
                V3 c = p[j % m], a = j > 0 ? p[j - 1] : cerrado ? p[m - 1] : c, b = j + 1 < m ? p[j + 1] : cerrado ? p[(j + 1) % m] : c, e = ((c - a).Normal + (b - c).Normal).Normal; if (e.Largo < 0.5f) e = (b - a).Normal; if (j > 0) largo += (c - a).Largo;
                V3 s = Cruz(Math.Abs(e.Y) > 0.93f ? new V3(1, 0, 0) : new V3(0, 1, 0), e).Normal, u = Cruz(e, s); V3 d0 = (c - a).Normal; float k = d0.Largo > 0.5f ? 1f / Math.Max(0.6f, Punto(d0, e)) : 1f;
                for (int i = 0; i <= n; i++) { float w = Mate.DosPI * i / n; V3 d = s * Mate.Cos(w) + u * Mate.Sen(w); Ver(c + d * (r * k), d, q, i / (float)n * r * 6.28f * q.Esc, largo * q.Esc); }
            }
            for (int j = 0; j + 1 < t; j++) for (int i = 0; i < n; i++) { int a = i0 + j * (n + 1) + i, b = a + n + 1; Tri(a, a + 1, b + 1); Tri(a, b + 1, b); }
            if (!cerrado) for (int s = 0; s < 2; s++) { int j = s == 0 ? 0 : t - 1; V3 e = (s == 0 ? p[0] - p[1] : p[m - 1] - p[m - 2]).Normal; int c = Ver(p[j % m] + e * (r * 0.6f), e, q, 0f, 0f); for (int i = 0; i < n; i++) { int a = i0 + j * (n + 1) + i; Tri(c, a, a + 1); } }
        }
        public void Barra(V3 a, V3 b, float r, int n, PintaI q) { int k = sonda ? 1 : Math.Max(1, (int)(V3.Dist(a, b) / Largo + 0.4f)); V3[] p = new V3[k + 1]; for (int i = 0; i <= k; i++) p[i] = V3.Mezcla(a, b, i / (float)k); Tubo(p, r, n, q); }
        /// <summary>Lámina extruida: contorno convexo o no (en abanico desde el primer punto) en XY local, de z0 a z1, mirando a -Z.</summary>
        public void Placa(float[] xy, float z0, float z1, PintaI q, PintaI canto)
        {
            int n = xy.Length / 2; float area = 0f; for (int i = 0; i < n; i++) { int j = (i + 1) % n; area += xy[i * 2] * xy[j * 2 + 1] - xy[j * 2] * xy[i * 2 + 1]; } int s = area > 0f ? -1 : 1; V3 nf = new V3(0, 0, -1); int i0 = Nv; for (int i = 0; i < n; i++) Auto(new V3(xy[i * 2], xy[i * 2 + 1], z0), nf, q); for (int i = 1; i + 1 < n; i++) Tri(i0, i0 + i, i0 + i + 1);
            for (int i = 0; i < n; i++) { int j = (i + 1) % n; V3 a = new V3(xy[i * 2], xy[i * 2 + 1], z0), b = new V3(xy[j * 2], xy[j * 2 + 1], z0), c = new V3(b.X, b.Y, z1), d = new V3(a.X, a.Y, z1); if (s > 0) Cara(a, d, c, b, canto); else Cara(a, b, c, d, canto); }
        }
        public MallaI Cerrar() { if (sonda) Chico(false); Array.Resize(ref V, Nv); Array.Resize(ref I, Ni); return this; }
    }
}
