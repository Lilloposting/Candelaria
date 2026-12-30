using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;

namespace Cande.Amanecer
{
    /// <summary>Vértice tal como va a la GPU (24 bytes): posición, normal + sombra de contacto (snorm8x4), color + emisión (unorm8x4) y material, sol, capa de pelo, libre (unorm8x4).</summary>
    [StructLayout(LayoutKind.Sequential)]
    public struct VertAma { public const int Bytes = 24; public float X, Y, Z; public uint N, C, M; }

    /// <summary>De qué está hecho algo. El shader le pone el detalle.</summary>
    public static class Mat { public const int Liso = 0, Peluche = 1, Brillo = 2, Madera = 3, Baldosa = 4, Tela = 5, Rayas = 6, Puntos = 7, Ladrillo = 8, Pasto = 9, Agua = 10, Metal = 11, Vidrio = 12, Concreto = 13, Tablas = 14, Cielo = 15, Carton = 16, Cuadros = 17, Tierra = 18; }

    /// <summary>Color 0xRRGGBB, material y luz propia. Un número suelto ya es una Pinta lisa.</summary>
    public struct Pinta
    {
        public uint C; public int M; public float Luz;
        public Pinta(uint c, int m = 0, float luz = 0f) { C = c & 0xFFFFFFu; M = m; Luz = luz; }
        public static implicit operator Pinta(int c) { return new Pinta((uint)c); }
        public static implicit operator Pinta(uint c) { return new Pinta(c); }
        public Pinta Con(int m) { return new Pinta(C, m, Luz); }
        public Pinta Brilla(float l) { return new Pinta(C, M, l); }
        /// <summary>k menor que 1 oscurece, mayor que 1 aclara hacia el blanco.</summary>
        public Pinta Por(float k) { return new Pinta(k <= 1f ? Mezcla(0, C, k) : Mezcla(C, 0xFFFFFF, k - 1f), M, Luz); }
        public Pinta Hacia(uint c, float t) { return new Pinta(Mezcla(C, c, t), M, Luz); }
        public static uint Mezcla(uint a, uint b, float t) { uint r = 0; for (int i = 0; i < 24; i += 8) r |= (uint)Mate.Limitar((int)(Mate.Mezcla(a >> i & 255, b >> i & 255, t) + 0.5f), 0, 255) << i; return r; }
        internal uint Empacada { get { return C >> 16 & 255 | C & 0xFF00 | (C & 255) << 16 | (uint)Mate.Limitar((int)(Luz * 255f + 0.5f), 0, 255) << 24; } }
    }

    /// <summary>Marco local: tres ejes y un origen.</summary>
    public struct Marco
    {
        public V3 X, Y, Z, O;
        public static readonly Marco Suelto = new Marco { X = new V3(1, 0, 0), Y = new V3(0, 1, 0), Z = new V3(0, 0, 1) };
        public V3 Punto(V3 p) { return O + X * p.X + Y * p.Y + Z * p.Z; }
        public V3 Dir(V3 p) { return X * p.X + Y * p.Y + Z * p.Z; }
        public Marco Por(Marco h) { Marco r; r.X = Dir(h.X); r.Y = Dir(h.Y); r.Z = Dir(h.Z); r.O = Punto(h.O); return r; }
        /// <summary>Gira en grados: guiñada como en Unity (crece de +Z a +X), después cabeceo en X y ladeo en Z.</summary>
        public static Marco De(V3 o, float guin, float cab = 0f, float lad = 0f, float esc = 1f)
        {
            float k = Mate.PI / 180f, a = Mate.Cos(guin * k), b = Mate.Sen(guin * k), c = Mate.Cos(cab * k), d = Mate.Sen(cab * k), e = Mate.Cos(lad * k), f = Mate.Sen(lad * k); Marco y = Suelto, x = Suelto, z = Suelto;
            y.X = new V3(a, 0, -b); y.Z = new V3(b, 0, a); x.Y = new V3(0, c, d); x.Z = new V3(0, -d, c); z.X = new V3(e, f, 0); z.Y = new V3(-f, e, 0); Marco r = y.Por(x).Por(z); r.X = r.X * esc; r.Y = r.Y * esc; r.Z = r.Z * esc; r.O = o; return r;
        }
        /// <summary>Mira hacia frente (el -Z local) con la coronilla hacia arriba.</summary>
        public static Marco Mirando(V3 o, V3 frente, V3 arriba, float esc = 1f) { V3 z = (frente * -1f).Normal, x = Barro.Cruz(arriba, z).Normal, y = Barro.Cruz(z, x); return new Marco { X = x * esc, Y = y * esc, Z = z * esc, O = o }; }
    }

    /// <summary>Malla en construcción, sin Unity. El frente de cada cosa es -Z y la base está en y = 0. Los triángulos se dan vuelta solos para mirar hacia sus normales.</summary>
    public sealed class Barro
    {
        public VertAma[] V = new VertAma[1024]; public int[] I = new int[3072]; public int Nv, Ni;
        /// <summary>Por triángulo: no tapa el sol (muros y ventana: de eso se encarga el shader) / no tapa nada (cielo, vidrio).</summary>
        public byte[] Tapa = new byte[1024]; public byte TapaAhora;
        /// <summary>Largo máximo de cara antes de partirse, para que la sombra tenga dónde dibujarse.</summary>
        public float Paso = 0.32f;
        Marco m = Marco.Suelto; readonly Stack<Marco> pila = new Stack<Marco>();
        public Marco Marco { get { return m; } set { m = value; } }
        /// <summary>Lo que se mueve solo y los focos chicos que dejan los objetos.</summary>
        public readonly List<Pieza> Piezas = new List<Pieza>(); public readonly List<Foco> Focos = new List<Foco>();
        /// <summary>Hace un pedazo aparte que se anima (ver Pieza.En). f lo dibuja en su propio marco, con el origen en x, y, z.</summary>
        public Pieza Viva(string anim, float x, float y, float z, float fase, Action<Barro> f) { return Viva(anim, Marco.De(new V3(x, y, z), 0f), fase, f); }
        public Pieza Viva(string anim, Marco h, float fase, Action<Barro> f)
        {
            Barro c = new Barro { Paso = Paso, TapaAhora = TapaAhora }; Pieza p = new Pieza { Malla = c, Base = m.Por(h), Anim = anim, Fase = fase }; f(c); foreach (Pieza q in c.Piezas) { q.Base = p.Base.Por(q.Base); Piezas.Add(q); } foreach (Foco q in c.Focos) { Foco g = q; g.P = p.Base.Punto(q.P); Focos.Add(g); } c.Piezas.Clear(); c.Focos.Clear(); Piezas.Add(p); return p;
        }
        public void Foco(float x, float y, float z, float alcance, float fuerza, uint color) { Focos.Add(new Foco { P = m.Punto(new V3(x, y, z)), Alcance = alcance, Fuerza = fuerza, Color = color }); }
        public void TapaTodas(byte k) { for (int i = 0; i < Ni / 3; i++) Tapa[i] = k; }
        public Barro Entra(Marco h) { pila.Push(m); m = m.Por(h); return this; }
        public Barro Entra(float x, float y, float z, float guin = 0f, float cab = 0f, float lad = 0f, float esc = 1f) { return Entra(Marco.De(new V3(x, y, z), guin, cab, lad, esc)); }
        public void Sale() { m = pila.Pop(); }

        public static V3 Cruz(V3 a, V3 b) { return new V3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X); }
        public static float Punto(V3 a, V3 b) { return a.X * b.X + a.Y * b.Y + a.Z * b.Z; }
        static uint S8(float v) { return (byte)(sbyte)Mate.Limitar((int)Math.Round(v * 127f), -127, 127); }
        static float D8(uint v) { return (sbyte)(byte)v / 127f; }
        public static uint Norma(V3 n, float ao) { return S8(n.X) | S8(n.Y) << 8 | S8(n.Z) << 16 | S8(ao) << 24; }
        public V3 Pos(int i) { return new V3(V[i].X, V[i].Y, V[i].Z); }
        public V3 Nor(int i) { uint n = V[i].N; return new V3(D8(n), D8(n >> 8), D8(n >> 16)); }

        public int Ver(V3 p, V3 n, Pinta q)
        {
            if (Nv == V.Length) Array.Resize(ref V, Nv * 2); V3 w = m.Punto(p), d = m.Dir(n).Normal; VertAma r; r.X = w.X; r.Y = w.Y; r.Z = w.Z; r.N = Norma(d, 1f); r.C = q.Empacada; r.M = (uint)q.M | 255u << 8; V[Nv] = r; return Nv++;
        }
        void T(int a, int b, int c) { if (Ni + 3 > I.Length) Array.Resize(ref I, I.Length * 2); int t = Ni / 3; if (t >= Tapa.Length) Array.Resize(ref Tapa, Tapa.Length * 2); Tapa[t] = TapaAhora; I[Ni++] = a; I[Ni++] = b; I[Ni++] = c; }
        /// <summary>Triángulo entre vértices ya puestos; mira hacia sus normales.</summary>
        public void Tri(int a, int b, int c) { V3 p = Pos(a), g = Cruz(Pos(b) - p, Pos(c) - p); if (Punto(g, g) < 1e-14f) return; if (Punto(g, Nor(a) + Nor(b) + Nor(c)) >= 0f) T(a, b, c); else T(a, c, b); }
        public void Cuad(int a, int b, int c, int d) { Tri(a, b, c); Tri(a, c, d); }
        /// <summary>Paño plano desde o, con lados u y v; mira hacia n. Se parte según Paso.</summary>
        public void Pano(V3 o, V3 u, V3 v, V3 n, Pinta q, float paso = 0f)
        {
            if (paso <= 0f) paso = Paso; int a = Math.Max(1, (int)Math.Ceiling(u.Largo / paso - 0.01f)), b = Math.Max(1, (int)Math.Ceiling(v.Largo / paso - 0.01f)), i0 = Nv;
            for (int j = 0; j <= b; j++) for (int i = 0; i <= a; i++) Ver(o + u * (i / (float)a) + v * (j / (float)b), n, q); for (int j = 0; j < b; j++) for (int i = 0; i < a; i++) { int k = i0 + j * (a + 1) + i; Cuad(k, k + 1, k + a + 2, k + a + 1); }
        }
        /// <summary>Lámina que mira al frente (-Z), centrada en x, y.</summary>
        public void Lamina(float x, float y, float z, float w, float h, Pinta q) { Pano(new V3(x - w / 2f, y - h / 2f, z), new V3(w, 0, 0), new V3(0, h, 0), new V3(0, 0, -1), q); }
        /// <summary>Lámina acostada que mira hacia arriba, centrada en x, z.</summary>
        public void Tapete(float x, float y, float z, float w, float d, Pinta q) { Pano(new V3(x - w / 2f, y, z - d / 2f), new V3(w, 0, 0), new V3(0, 0, d), new V3(0, 1, 0), q); }

        /// <summary>Caja con cantos redondeados: centrada en x y z, apoyada en y.</summary>
        public void Caja(float cx, float y, float cz, float w, float h, float d, Pinta q, float canto = 0.014f)
        {
            float x0 = cx - w / 2f, y0 = y, z0 = cz - d / 2f, x1 = cx + w / 2f, y1 = y + h, z1 = cz + d / 2f, r = Math.Min(canto, Math.Min(w, Math.Min(h, d)) * 0.49f); bool grande = w > Paso * 1.3f || h > Paso * 1.3f || d > Paso * 1.3f; int b0 = Nv;
            // 24 vértices: por esquina uno para cada cara
            for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) for (int k = 0; k < 2; k++) for (int e = 0; e < 3; e++)
                        { float sx = i * 2 - 1, sy = j * 2 - 1, sz = k * 2 - 1; Ver(new V3((i == 0 ? x0 : x1) - (e == 0 ? 0f : sx * r), (j == 0 ? y0 : y1) - (e == 1 ? 0f : sy * r), (k == 0 ? z0 : z1) - (e == 2 ? 0f : sz * r)), new V3(e == 0 ? sx : 0f, e == 1 ? sy : 0f, e == 2 ? sz : 0f), q); }
            for (int s = 0; s < 2; s++)
            {
                if (grande)
                {
                    float f = s * 2 - 1; V3 a = new V3(x0 + r, y0 + r, z0 + r), t = new V3(w - 2f * r, h - 2f * r, d - 2f * r); Pano(new V3(s == 0 ? x0 : x1, a.Y, a.Z), new V3(0, t.Y, 0), new V3(0, 0, t.Z), new V3(f, 0, 0), q);
                    Pano(new V3(a.X, s == 0 ? y0 : y1, a.Z), new V3(t.X, 0, 0), new V3(0, 0, t.Z), new V3(0, f, 0), q); Pano(new V3(a.X, a.Y, s == 0 ? z0 : z1), new V3(t.X, 0, 0), new V3(0, t.Y, 0), new V3(0, 0, f), q); continue;
                }
                Cuad(E(b0, s, 0, 0, 0), E(b0, s, 1, 0, 0), E(b0, s, 1, 1, 0), E(b0, s, 0, 1, 0)); Cuad(E(b0, 0, s, 0, 1), E(b0, 0, s, 1, 1), E(b0, 1, s, 1, 1), E(b0, 1, s, 0, 1)); Cuad(E(b0, 0, 0, s, 2), E(b0, 0, 1, s, 2), E(b0, 1, 1, s, 2), E(b0, 1, 0, s, 2));
            }
            for (int a = 0; a < 2; a++) for (int b = 0; b < 2; b++) { Cuad(E(b0, a, b, 0, 0), E(b0, a, b, 1, 0), E(b0, a, b, 1, 1), E(b0, a, b, 0, 1)); Cuad(E(b0, a, 0, b, 0), E(b0, a, 1, b, 0), E(b0, a, 1, b, 2), E(b0, a, 0, b, 2)); Cuad(E(b0, 0, a, b, 1), E(b0, 1, a, b, 1), E(b0, 1, a, b, 2), E(b0, 0, a, b, 2)); }
            for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) for (int k = 0; k < 2; k++) Tri(E(b0, i, j, k, 0), E(b0, i, j, k, 1), E(b0, i, j, k, 2));
        }
        static int E(int b, int i, int j, int k, int e) { return b + ((i * 2 + j) * 2 + k) * 3 + e; }

        /// <summary>Figura de torno: pares radio, altura de abajo hacia arriba. Cada tramo tiene su canto marcado.</summary>
        public void Torno(float x, float y, float z, int n, Pinta q, params float[] ry)
        {
            for (int j = 0; j + 3 < ry.Length; j += 2)
            {
                float r0 = ry[j], y0 = ry[j + 1], r1 = ry[j + 2], y1 = ry[j + 3], dr = r0 - r1, dy = y1 - y0, l = (float)Math.Sqrt(dr * dr + dy * dy); if (l < 1e-5f) continue; float ny = dr / l, nh = dy / l; int partes = Math.Max(1, (int)(l / (Paso * 1.5f)) + (l > Paso * 1.5f ? 1 : 0)), i0 = Nv;
                for (int k = 0; k <= partes; k++) { float t = k / (float)partes, r = Mate.Mezcla(r0, r1, t), yy = Mate.Mezcla(y0, y1, t); for (int i = 0; i <= n; i++) { V2 d = Mate.Dir(Mate.DosPI * i / n); Ver(new V3(x + d.X * r, y + yy, z + d.Z * r), new V3(d.X * nh, ny, d.Z * nh), q); } }
                for (int k = 0; k < partes; k++) for (int i = 0; i < n; i++) { int a = i0 + k * (n + 1) + i, b = a + n + 1; Cuad(a, a + 1, b + 1, b); }
            }
        }
        /// <summary>Cilindro (o cono si r2 es distinto) apoyado en y.</summary>
        public void Cil(float x, float y, float z, float r, float h, Pinta q, int n = 14, float r2 = -1f) { if (r2 < 0f) r2 = r; Torno(x, y, z, n, q, 0f, 0f, r, 0f, r2, h, 0f, h); }
        public void Bola(float x, float y, float z, float rx, float ry, float rz, Pinta q, int n = 14, int m = 9, float desde = 0f, float hasta = 1f)
        {
            int i0 = Nv; for (int j = 0; j <= m; j++) { float a = Mate.PI * Mate.Mezcla(desde, hasta, j / (float)m), s = Mate.Sen(a), c = -Mate.Cos(a); for (int i = 0; i <= n; i++) { V2 d = Mate.Dir(Mate.DosPI * i / n); Ver(new V3(x + d.X * s * rx, y + c * ry, z + d.Z * s * rz), new V3(d.X * s / rx, c / ry, d.Z * s / rz).Normal, q); } }
            for (int j = 0; j < m; j++) for (int i = 0; i < n; i++) { int a = i0 + j * (n + 1) + i, b = a + n + 1; Cuad(a, a + 1, b + 1, b); }
        }
        public void Bola(float x, float y, float z, float r, Pinta q, int n = 12, int m = 8) { Bola(x, y, z, r, r, r, q, n, m); }
        /// <summary>Superficie libre: f(u, v) con u y v entre 0 y 1. cierraU la une consigo misma. afuera: un punto de adentro, para saber hacia dónde mirar (o hacia arriba si es null).</summary>
        public void Forma(int nu, int nv, Func<float, float, V3> f, Pinta q, bool cierraU, V3? adentro = null, Func<float, float, Pinta> color = null)
        {
            V3[] p = new V3[(nu + 1) * (nv + 1)]; for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++) p[j * (nu + 1) + i] = f(i / (float)nu, j / (float)nv); int i0 = Nv;
            for (int j = 0; j <= nv; j++) for (int i = 0; i <= nu; i++)
                {
                    int a = cierraU ? (i + nu - 1) % nu : Math.Max(0, i - 1), b = cierraU ? (i + 1) % nu : Math.Min(nu, i + 1), c = Math.Max(0, j - 1), d = Math.Min(nv, j + 1); V3 k = p[j * (nu + 1) + i], n = Cruz(p[j * (nu + 1) + b] - p[j * (nu + 1) + a], p[d * (nu + 1) + i] - p[c * (nu + 1) + i]), fuera = adentro.HasValue ? k - adentro.Value : new V3(0, 1, 0);
                    if (n.Largo < 1e-9f) n = fuera; if (Punto(n, fuera) < 0f) n = n * -1f; Ver(k, n.Normal, color != null ? color(i / (float)nu, j / (float)nv) : q);
                }
            for (int j = 0; j < nv; j++) for (int i = 0; i < nu; i++) { int a = i0 + j * (nu + 1) + i, b = a + nu + 1; Cuad(a, a + 1, b + 1, b); }
        }
        /// <summary>Tubo de radio r0 a r1 que pasa suave por los puntos, con las puntas redondas.</summary>
        public void Tubo(IList<V3> pts, float r0, float r1, Pinta q, int n = 7, int suave = 4)
        {
            List<V3> p = new List<V3>(); if (pts.Count > 2 && suave > 1) { for (int i = 0; i + 1 < pts.Count; i++) { V3 a = pts[Math.Max(0, i - 1)], b = pts[i], c = pts[i + 1], d = pts[Math.Min(pts.Count - 1, i + 2)]; for (int k = 0; k < suave; k++) { float t = k / (float)suave, t2 = t * t, t3 = t2 * t; p.Add(b * (1f - 2.5f * t2 + 1.5f * t3) + a * (-0.5f * t + t2 - 0.5f * t3) + c * (0.5f * t + 2f * t2 - 1.5f * t3) + d * (-0.5f * t2 + 0.5f * t3)); } } p.Add(pts[pts.Count - 1]); } else p.AddRange(pts);
            int m = p.Count, i0 = Nv, filas = 0; V3 s = new V3(0, 0, 0);
            for (int j = -1; j <= m; j++)
            {
                int w = Mate.Limitar(j, 0, m - 1); V3 e = (p[Math.Min(m - 1, w + 1)] - p[Math.Max(0, w - 1)]).Normal; float r = Mate.Mezcla(r0, r1, w / (float)Math.Max(1, m - 1)); if (j < 0) s = Cruz(Math.Abs(e.Y) > 0.9f ? new V3(1, 0, 0) : new V3(0, 1, 0), e).Normal; else s = (s - e * Punto(s, e)).Normal; V3 u = Cruz(e, s);
                // las puntas: un anillo chico un poco más afuera
                bool punta = j < 0 || j == m; float k = punta ? 0.5f : 1f; V3 c = p[w] + e * (punta ? (j < 0 ? -0.75f : 0.75f) * r : 0f);
                for (int i = 0; i <= n; i++) { float a = Mate.DosPI * i / n; V3 d = s * Mate.Cos(a) + u * Mate.Sen(a); Ver(c + d * (r * k), punta ? (d + e * (j < 0 ? -1.2f : 1.2f)).Normal : d, q); } filas++;
            }
            for (int j = 0; j + 1 < filas; j++) for (int i = 0; i < n; i++) { int a = i0 + j * (n + 1) + i, b = a + n + 1; Cuad(a, a + 1, b + 1, b); }
            for (int f = 0; f < 2; f++) { int a = i0 + (f == 0 ? 0 : (filas - 1) * (n + 1)); V3 e = f == 0 ? (p[0] - p[1]).Normal : (p[m - 1] - p[m - 2]).Normal; int c = Ver(p[f == 0 ? 0 : m - 1] + e * (f == 0 ? r0 : r1), e, q); for (int i = 0; i < n; i++) Tri(c, a + i, a + i + 1); }
        }
        public void Palo(float x0, float y0, float z0, float x1, float y1, float z1, float r, Pinta q, int n = 7) { Tubo(new[] { new V3(x0, y0, z0), new V3(x1, y1, z1) }, r, r, q, n, 1); }
        /// <summary>Silueta (pares x, y, vista desde su centro) con grosor, de z hacia atrás.</summary>
        public void Prisma(float cx, float cy, float z, float grosor, Pinta q, params float[] xy)
        {
            int n = xy.Length / 2; V3 c = new V3(cx, cy, z), atras = new V3(0, 0, grosor); for (int s = 0; s < 2; s++) { V3 no = new V3(0, 0, s == 0 ? -1 : 1); int k = Ver(c + atras * s, no, q), i0 = Nv; for (int i = 0; i < n; i++) Ver(c + new V3(xy[i * 2], xy[i * 2 + 1], 0) + atras * s, no, q); for (int i = 0; i < n; i++) Tri(k, i0 + i, i0 + (i + 1) % n); if (grosor <= 0f) return; }
            for (int i = 0; i < n; i++) { int j = (i + 1) % n; V3 a = new V3(xy[i * 2], xy[i * 2 + 1], 0), b = new V3(xy[j * 2], xy[j * 2 + 1], 0), d = b - a, no = new V3(d.Y, -d.X, 0).Normal; if (Punto(no, a + b) < 0f) no = no * -1f; int k = Ver(c + a, no, q); Ver(c + b, no, q); Ver(c + b + atras, no, q); Ver(c + a + atras, no, q); Cuad(k, k + 1, k + 2, k + 3); }
        }
        public void Estrella(float cx, float cy, float z, float r, float grosor, Pinta q, int puntas = 5, float adentro = 0.45f) { float[] f = new float[puntas * 4]; for (int i = 0; i < puntas * 2; i++) { V2 d = Mate.Dir(Mate.PI * i / puntas) * (i % 2 == 0 ? r : r * adentro); f[i * 2] = d.X; f[i * 2 + 1] = d.Z; } Prisma(cx, cy, z, grosor, q, f); }
        public void Corazon(float cx, float cy, float z, float r, float grosor, Pinta q) { float[] f = new float[36]; for (int i = 0; i < 18; i++) { float a = Mate.DosPI * i / 18f, s = Mate.Sen(a); f[i * 2] = r * s * s * s; f[i * 2 + 1] = r * (0.8125f * Mate.Cos(a) - 0.3125f * Mate.Cos(2f * a) - 0.125f * Mate.Cos(3f * a) - 0.0625f * Mate.Cos(4f * a)); } Prisma(cx, cy, z, grosor, q, f); }
        /// <summary>Texto pintado que mira al frente, centrado en x y con la base en y. Si no cabe en anchoMax se achica. "/" con espacios a los lados separa líneas.</summary>
        public void Texto(string t, float x, float y, float z, float alto, Pinta q, float anchoMax = 0f, float grueso = 0.17f)
        {
            string[] l = (t ?? "").Split(new[] { " / " }, StringSplitOptions.None); if (l.Length > 1) { float a = alto; if (anchoMax > 0f) foreach (string s in l) a = Math.Min(a, alto * Math.Min(1f, anchoMax / Math.Max(0.001f, Letras.Ancho(s, alto)))); for (int i = 0; i < l.Length; i++) Texto(l[i], x, y + (l.Length - 1 - i) * a * 1.42f, z, a, q, 0f, grueso); return; }
            float w = Letras.Ancho(t, alto); if (anchoMax > 0f && w > anchoMax) { float k = anchoMax / w; y += alto * (1f - k) * 0.5f; alto *= k; w = anchoMax; } float g = alto * grueso * 0.5f; V3 n = new V3(0, 0, -1);
            foreach (float[] s in Letras.Trazos(t, alto)) for (int i = 0; i + 3 < s.Length; i += 2) { V3 a = new V3(x - w / 2f + s[i], y + s[i + 1], z), b = new V3(x - w / 2f + s[i + 2], y + s[i + 3], z), d = (b - a).Normal, p = new V3(-d.Y, d.X, 0) * g; a = a - d * (g * 0.8f); b = b + d * (g * 0.8f); int k = Ver(a + p, n, q); Ver(b + p, n, q); Ver(b - p, n, q); Ver(a - p, n, q); Cuad(k, k + 1, k + 2, k + 3); }
        }
        /// <summary>Agrega capas de pelo sobre lo que es de peluche: copias de la piel que el shader infla y recorta. Se llama al final, con la luz ya horneada.</summary>
        public void Pelaje(int capas)
        {
            if (capas <= 0) return; int nv = Nv, ni = Ni; int[] nuevo = new int[nv]; for (int k = 1; k <= capas; k++)
            {
                for (int i = 0; i < nv; i++) { nuevo[i] = -1; if ((V[i].M & 255) != Mat.Peluche) continue; if (Nv == V.Length) Array.Resize(ref V, Math.Max(16, Nv * 2)); VertAma r = V[i]; r.M = r.M & 0xFF00FFFFu | (uint)(255 * k / capas) << 16; V[Nv] = r; nuevo[i] = Nv++; }
                for (int i = 0; i < ni; i += 3) { int a = nuevo[I[i]], b = nuevo[I[i + 1]], c = nuevo[I[i + 2]]; if (a >= 0 && b >= 0 && c >= 0) T(a, b, c); }
            }
        }
        public void Cerrar() { Array.Resize(ref V, Nv); Array.Resize(ref I, Ni); Array.Resize(ref Tapa, Ni / 3); }
    }

    /// <summary>Letras de palitos sobre una grilla de 4 x 6: cada punto son dos cifras (x, y con y hacia arriba) y la coma separa trazos.</summary>
    public static class Letras
    {
        const string A = "A000416364440,0242|B00063645443303,3342413000|C4536160501103041|D00062644422000|E46060040,0333|F460600,0333|G45361605011030414323|H0006,4046,0343|I2026|J4641301001|K0006,460340|L060040|M0006234640|N00064046|O100105163645413010|P00063645443303|Q100105163645413010,2240|R00063645443303,2340|S453616050413334241301001|T0646,2620|U060110304146|V062046|W0610233046|X0046,0640|Y062346,2320|Z06460040|0100105163645413010,1135|1152620,1030|205163645440040|305163645443342413010 01,3313|430360242|546060434434130 1001|63616040110304142330 3|7064610|813040516364544331302011030414233|9103042453616050413 43|-1333|+0343,2521|/0046|:2122,2425|.2021|!2622,2021|?0516364544232 2,2021|¿4130100102131415,1516|¡2024,2526|%0046,0506161505,3040413130|$453616050413334241301001,2620|@3432222434404000060646|#1016,3036,0242,0444|=0242,0444|'2624|,2120|(361410|)163430|°16153536 16|<461341|>063502|*2125,0145,0541|&4025163625033 01030";
        static readonly Dictionary<char, float[][]> tabla = Leer();
        static Dictionary<char, float[][]> Leer()
        {
            Dictionary<char, float[][]> r = new Dictionary<char, float[][]>(); foreach (string g in A.Split('|')) { if (g.Length < 3) continue; string[] t = g.Substring(1).Replace(" ", "").Split(','); if (g[0] == ',') t = new[] { g.Substring(1) }; float[][] l = new float[t.Length][]; for (int i = 0; i < t.Length; i++) { l[i] = new float[t[i].Length / 2 * 2]; for (int k = 0; k < l[i].Length; k++) l[i][k] = t[i][k] - '0'; } r[g[0]] = l; } return r;
        }
        const string Tildes = "ÁÉÍÓÚÑÜ", Peladas = "AEIOUNU"; static bool Flaca(char c) { return c == 'I' || c == '!' || c == '.' || c == ':' || c == ',' || c == '\'' || c == '¡'; }
        static float Avance(char c) { return c == ' ' ? 3.2f : Flaca(c) ? 2.6f : 5.5f; }
        static char Base(char c, out int t) { t = Tildes.IndexOf(c); return t >= 0 ? Peladas[t] : c; }
        public static float Ancho(string s, float alto) { float x = 0f; int t; foreach (char c in (s ?? "").ToUpperInvariant()) x += Avance(Base(c, out t)); return Math.Max(0f, x - 1.5f) * alto / 6f; }
        public static List<float[]> Trazos(string s, float alto)
        {
            List<float[]> r = new List<float[]>(); float k = alto / 6f, x = 0f; foreach (char ch in (s ?? "").ToUpperInvariant())
            {
                int t; char c = Base(ch, out t); float d = Flaca(c) ? -1.4f : 0f; float[][] g; if (tabla.TryGetValue(c, out g)) foreach (float[] l in g) { float[] m = new float[l.Length]; for (int i = 0; i < l.Length; i += 2) { m[i] = (x + d + l[i]) * k; m[i + 1] = l[i + 1] * k; } r.Add(m); }
                if (t == 5) r.Add(new[] { (x + 0.6f) * k, 7f * k, (x + 1.6f) * k, 7.5f * k, (x + 2.4f) * k, 7f * k, (x + 3.4f) * k, 7.5f * k }); else if (t >= 0) r.Add(new[] { (x + d + 1.8f) * k, 7f * k, (x + d + 3f) * k, 8f * k }); x += Avance(c);
            }
            return r;
        }
    }
}
