using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    /// <summary>Alturas del suelo. Son las mismas fórmulas de Terreno y MapaDatos (módulo mapa): si cambian allá, cambiar acá.</summary>
    public static class Cotas
    {
        public const float Calzada = 0f, Vereda = 0.12f, Isla = 0.22f, Tierra = 0f, Solera = 0.24f, Tablero = 0.5f;
        public const float TaludCanal = 1.5f, TaludRio = 4f, AguaCanal = 0.18f, AguaRio = -1.8f, AguaLaguna = -0.25f, PendienteCerro = 0.6f;
        public static float Cerro(float d, float alto) { return d <= 0f ? 0f : Math.Min(alto, d < 3f ? d * d * PendienteCerro / 6f : PendienteCerro * (d - 1.5f)); }
    }

    /// <summary>Distancias con signo a calles, veredas y agua. Con esto se arma todo el suelo: cruces, curvas y puentes salen solos.</summary>
    public sealed class Campo
    {
        struct Seg { public V2 A, B, D; public float R, V; public int Calle; }
        readonly Plano pl; readonly List<Seg> segs = new List<Seg>(), aguas = new List<Seg>(); readonly List<Seg>[] rej, rejAgua; const float Lado = 32f; readonly int nx, nz; readonly V2 o;
        public Campo(Plano p)
        {
            pl = p; o = p.Min - new V2(96, 96); nx = (int)((p.Max.X - p.Min.X + 192) / Lado) + 1; nz = (int)((p.Max.Z - p.Min.Z + 192) / Lado) + 1; rej = new List<Seg>[nx * nz]; rejAgua = new List<Seg>[nx * nz];
            for (int i = 0; i < p.Calles.Count; i++) { CalleP c = p.Calles[i]; if (!c.Rodada) continue; for (int j = 1; j < c.Pts.Count; j++) Poner(rej, segs, new Seg { A = c.Pts[j - 1], B = c.Pts[j], D = (c.Pts[j] - c.Pts[j - 1]).Normal, R = c.Ancho * 0.5f, V = c.Vereda, Calle = i }, 14f); }
            for (int i = 0; i < p.Aguas.Count; i++) { AguaP a = p.Aguas[i]; for (int j = 1; j < a.Pts.Count; j++) Poner(rejAgua, aguas, new Seg { A = a.Pts[j - 1], B = a.Pts[j], D = (a.Pts[j] - a.Pts[j - 1]).Normal, R = a.Ancho * 0.5f, Calle = i }, 12f); }
        }
        void Poner(List<Seg>[] r, List<Seg> l, Seg s, float margen)
        {
            l.Add(s); float m = s.R + s.V + margen; int x0 = CX(Math.Min(s.A.X, s.B.X) - m), x1 = CX(Math.Max(s.A.X, s.B.X) + m), z0 = CZ(Math.Min(s.A.Z, s.B.Z) - m), z1 = CZ(Math.Max(s.A.Z, s.B.Z) + m); float t;
            for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++) { V2 c = new V2(o.X + (x + 0.5f) * Lado, o.Z + (z + 0.5f) * Lado); if (Mate.DistSegmento(c, s.A, s.B, out t) > m + Lado * 0.71f) continue; int k = z * nx + x; if (r[k] == null) r[k] = new List<Seg>(); r[k].Add(s); }
        }
        int CX(float x) { return Mate.Limitar((int)((x - o.X) / Lado), 0, nx - 1); }
        int CZ(float z) { return Mate.Limitar((int)((z - o.Z) / Lado), 0, nz - 1); }
        static float Min2(float a, float b, float k) { if (k < 0.05f) return Math.Min(a, b); float h = Math.Max(k - Math.Abs(a - b), 0f) / k; return Math.Min(a, b) - h * h * k * 0.25f; }

        /// <summary>asfalto y vereda: distancia al borde (negativa adentro). Lejos de todo vale 20.</summary>
        public void Calles(V2 p, out float asfalto, out float vereda)
        {
            asfalto = vereda = 20f; float a2 = 20f, v2 = 20f; int ca = -1, cv = -1; V2 da = new V2(), dv = da, da2 = da, dv2 = da; List<Seg> l = rej[CZ(p.Z) * nx + CX(p.X)];
            if (l != null) for (int i = 0; i < l.Count; i++)
                {
                    Seg s = l[i]; float t, d = Mate.DistSegmento(p, s.A, s.B, out t), a = d - s.R, v = a - s.V;
                    if (a < asfalto) { if (s.Calle != ca) { a2 = asfalto; da2 = da; } asfalto = a; ca = s.Calle; da = s.D; } else if (s.Calle != ca && a < a2) { a2 = a; da2 = s.D; }
                    if (v < vereda) { if (s.Calle != cv) { v2 = vereda; dv2 = dv; } vereda = v; cv = s.Calle; dv = s.D; } else if (s.Calle != cv && v < v2) { v2 = v; dv2 = s.D; }
                }
            asfalto = Min2(asfalto, a2, 3.6f * Math.Abs(V2.Cruz(da, da2))); vereda = Min2(vereda, v2, 2.4f * Math.Abs(V2.Cruz(dv, dv2)));
            for (int i = 0; i < pl.Rotondas.Count; i++) { RotondaP r = pl.Rotondas[i]; float d = V2.Dist(p, r.Pos); if (d > r.Radio + 24f) continue; asfalto = Math.Max(Min2(asfalto, d - r.Radio, 3f), r.Isla - d); vereda = Min2(vereda, d - r.Radio - 3f, 2f); }
        }
        /// <summary>Agua: distancia al borde (negativa adentro) e índice de la que manda.</summary>
        public float Agua(V2 p, out int cual)
        {
            float m = 20f, t; cual = -1; List<Seg> l = rejAgua[CZ(p.Z) * nx + CX(p.X)]; if (l != null) for (int i = 0; i < l.Count; i++) { Seg s = l[i]; float d = Mate.DistSegmento(p, s.A, s.B, out t) - s.R; if (d < m) { m = d; cual = s.Calle; } }
            for (int i = 0; i < pl.Aguas.Count; i++) if (pl.Aguas[i].Contorno != null && Math.Abs(pl.Aguas[i].Contorno[0].X - p.X) < 110f && Math.Abs(pl.Aguas[i].Contorno[0].Z - p.Z) < 110f) { float d = Geo.DistPoligono(pl.Aguas[i].Contorno, p); if (d < m) { m = d; cual = i; } }
            return m;
        }
        /// <summary>Tramo de calle más cercano: para orientar las losas de la vereda.</summary>
        public bool Cerca(V2 p, out V2 a, out V2 dir, out int calle) { List<Seg> l = rej[CZ(p.Z) * nx + CX(p.X)]; float m = 1e9f, t; a = dir = new V2(0, 1); calle = -1; if (l == null) return false; for (int i = 0; i < l.Count; i++) { float d = Mate.DistSegmento(p, l[i].A, l[i].B, out t) - l[i].R; if (d < m) { m = d; a = l[i].A; dir = l[i].D; calle = l[i].Calle; } } return calle >= 0; }
        /// <summary>Distancia al asfalto de cualquier calle distinta de la dada.</summary>
        public float Otras(V2 p, int calle) { List<Seg> l = rej[CZ(p.Z) * nx + CX(p.X)]; float m = 20f, t; if (l != null) for (int i = 0; i < l.Count; i++) if (l[i].Calle != calle) m = Math.Min(m, Mate.DistSegmento(p, l[i].A, l[i].B, out t) - l[i].R); foreach (RotondaP r in pl.Rotondas) m = Math.Min(m, V2.Dist(p, r.Pos) - r.Radio); return m; }

        /// <summary>Lomo de los puentes: cuánto sube la calzada en ese punto.</summary>
        public float Puente(V2 p)
        {
            for (int i = 0; i < pl.Puentes.Count; i++) { PuenteP u = pl.Puentes[i]; V2 d = p - u.Pos; if (d.Largo2 > 3600f) continue; V2 f = Mate.Dir(u.Rot); float a = V2.Punto(d, f) / (u.Largo * 0.5f), b = Math.Abs(V2.Punto(d, f.Derecha)); if (b > u.Ancho * 0.5f + 0.3f || a > 1f || a < -1f) continue; return u.Alto * (1f - a * a); }
            return 0f;
        }
        public bool CercaPuente(V2 p, float m) { for (int i = 0; i < pl.Puentes.Count; i++) if (V2.Dist(p, pl.Puentes[i].Pos) < pl.Puentes[i].Largo * 0.5f + 11f + m) return true; return false; }

        /// <summary>Altura del terreno por cerros, 0 fuera de ellos.</summary>
        public float Cerro(V2 p)
        {
            if (pl.Altura != null) return pl.Altura(p.X, p.Z); float h = 0f;
            for (int i = 0; i < pl.Cerros.Count; i++)
            {
                CerroP c = pl.Cerros[i]; if (c.Caja == null) c.Caja = new Caja2(c.Contorno); if (c.Caja.Dentro(p, 1f)) h = Math.Max(h, Cotas.Cerro(-Geo.DistPoligono(c.Contorno, p), c.Alto));
            }
            return h;
        }
    }
    public sealed class Caja2 { public V2 A, B; public Caja2(IList<V2> p) { A = B = p[0]; foreach (V2 q in p) { A = new V2(Math.Min(A.X, q.X), Math.Min(A.Z, q.Z)); B = new V2(Math.Max(B.X, q.X), Math.Max(B.Z, q.Z)); } } public bool Dentro(V2 p, float m) { return p.X > A.X - m && p.Z > A.Z - m && p.X < B.X + m && p.Z < B.Z + m; } public bool Toca(V2 a, V2 b, float m) { return a.X < B.X + m && b.X > A.X - m && a.Z < B.Z + m && b.Z > A.Z - m; } }

    /// <summary>Una superficie especial del suelo: estacionamiento, plaza, cancha, patio.</summary>
    public sealed class Zona { public List<V2> Pol; public Caja2 Caja; public Pinta P; public float Cota; public Zona(List<V2> pol, Pinta p, float cota) { Pol = pol; P = p; Cota = cota; Caja = new Caja2(pol); } }

    /// <summary>Arma el suelo de una celda recortando cuadrados adaptables contra los campos de distancia.</summary>
    public sealed class Suelo
    {
        readonly Plano pl; readonly Campo c; readonly List<Zona> zonas = new List<Zona>(); readonly List<CalleP> atajos = new List<CalleP>(); readonly List<Zona> aqui = new List<Zona>(); readonly List<CalleP> atajosAqui = new List<CalleP>();
        const int A = 0, V = 1, W = 2, H = 3, B = 4, Fijos = 5, MaxC = 26, MaxV = 24;
        sealed class Pol { public int N; public readonly V2[] P = new V2[MaxV]; public readonly float[][] F = new float[MaxV][]; public Pol() { for (int i = 0; i < MaxV; i++) F[i] = new float[MaxC]; } }
        readonly Pol[] pila = new Pol[96]; int libre; int campos;
        Pol Nuevo() { Pol p = pila[libre] ?? (pila[libre] = new Pol()); libre++; p.N = 0; return p; }

        public static readonly uint ColAsfalto = Tinta.H(0x5b636b), ColVereda = Tinta.H(0xbdb9b2), ColSolera = Tinta.H(0xd3d1cc), ColPasto = Tinta.H(0x6f8a4c), ColPasto2 = Tinta.H(0x86914f), ColPavimento = Tinta.H(0xa39d92), ColRoca = Tinta.H(0x84868a), ColCanal = Tinta.H(0x9da0a1), ColAguaCanal = Tinta.H(0x4f7f8c), ColRio = Tinta.H(0x5f9aa6), ColTierra = Tinta.H(0x9a7f5c), ColCerro = Tinta.H(0x7c8a50);
        readonly Pinta pAsf = Pinta.De(ColAsfalto, Capas.Asfalto), pVer = Pinta.De(ColVereda, Capas.Losa), pSol = Pinta.De(ColSolera, Capas.Hormigon), pPasto = Pinta.De(ColPasto, Capas.Pasto), pPav = Pinta.De(ColPavimento, Capas.Hormigon), pRoca = Pinta.De(ColRoca, Capas.Roca), pCanal = Pinta.De(ColCanal, Capas.Hormigon), pAguaC = Pinta.De(ColAguaCanal, Capas.Agua), pRio = Pinta.De(ColRio, Capas.Agua), pTierra = Pinta.De(ColTierra, Capas.Tierra);

        public Campo Campos { get { return c; } }
        public List<Zona> Zonas { get { return zonas; } }
        public Suelo(Plano p) { pl = p; c = new Campo(p); foreach (CalleP k in p.Calles) if (!k.Rodada) atajos.Add(k); }

        // --- evaluación con memoria por celda (rejilla de 1 m) ---
        const int Celda = 64; readonly float[] mem = new float[(Celda + 1) * (Celda + 1) * MaxC]; readonly bool[] hecho = new bool[(Celda + 1) * (Celda + 1)]; V2 esquina; int cualAgua; bool conCerro, conPuente;
        int Eval(int x, int z)
        {
            int k = (z * (Celda + 1) + x), i = k * MaxC; if (hecho[k]) return i; hecho[k] = true; V2 p = new V2(esquina.X + x, esquina.Z + z); float a, v; c.Calles(p, out a, out v); mem[i + A] = a; mem[i + V] = v; int cu; mem[i + W] = c.Agua(p, out cu); mem[i + H] = conCerro ? c.Cerro(p) : 0f; mem[i + B] = pl.Dureza(p);
            int n = Fijos; for (int q = 0; q < aqui.Count; q++) mem[i + n++] = aqui[q].Caja.Dentro(p, 6f) ? Geo.DistPoligono(aqui[q].Pol, p) : 6f;
            for (int q = 0; q < atajosAqui.Count; q++) { float d = 20f, t; CalleP w = atajosAqui[q]; for (int j = 1; j < w.Pts.Count; j++) d = Math.Min(d, Mate.DistSegmento(p, w.Pts[j - 1], w.Pts[j], out t)); mem[i + n++] = d - w.Ancho * 0.5f; }
            return i;
        }
        Malla m;
        /// <summary>Celda de 64 m con esquina suroeste en e.</summary>
        public void Hacer(Malla destino, V2 e)
        {
            m = destino; m.M = Marco.Mundo; esquina = e; Array.Clear(hecho, 0, hecho.Length); V2 f = e + new V2(Celda, Celda); aqui.Clear(); atajosAqui.Clear();
            for (int i = 0; i < zonas.Count && aqui.Count < MaxC - Fijos - 4; i++) if (zonas[i].Caja.Toca(e, f, 1f)) aqui.Add(zonas[i]);
            foreach (CalleP w in atajos) { if (atajosAqui.Count >= 4) break; foreach (V2 _ in w.Pts) { if (new Caja2(w.Pts).Toca(e, f, 3f)) atajosAqui.Add(w); break; } }
            conPuente = c.CercaPuente(e + new V2(32, 32), 45f); campos = Fijos + aqui.Count + atajosAqui.Count; conCerro = false; foreach (CerroP q in pl.Cerros) if (new Caja2(q.Contorno).Toca(e, f, 2f)) conCerro = true;
            for (int z = 0; z < Celda; z += 32) for (int x = 0; x < Celda; x += 32) Bajar(x, z, 32);
        }
        void Bajar(int x, int z, int l)
        {
            if (l > 1)
            {
                int a = Eval(x, z), b = Eval(x, z + l), cc = Eval(x + l, z + l), d = Eval(x + l, z), h = l / 2, e = Eval(x + h, z + h), f0 = Eval(x + h, z), f1 = Eval(x, z + h), f2 = Eval(x + h, z + l), f3 = Eval(x + l, z + h); bool partir = l > 16 || conPuente && l > 2 && c.CercaPuente(new V2(esquina.X + x + h, esquina.Z + z + h), h * 1.4f);
                for (int k = 0; k < campos && !partir; k++)
                {
                    float va = mem[a + k], vb = mem[b + k], vc = mem[cc + k], vd = mem[d + k];
                    if (k == H) { float tol = 0.24f; if (l > 2) if (Math.Abs(mem[e + k] - (va + vb + vc + vd) * 0.25f) > tol || Math.Abs(mem[f0 + k] - (va + vd) * 0.5f) > tol || Math.Abs(mem[f1 + k] - (va + vb) * 0.5f) > tol || Math.Abs(mem[f2 + k] - (vb + vc) * 0.5f) > tol || Math.Abs(mem[f3 + k] - (vc + vd) * 0.5f) > tol) partir = true; continue; }
                    float me = mem[e + k], rr = l * 0.7072f; if (k == W ? me > rr || me < -rr - Cotas.TaludRio : k == A ? me > rr + Cotas.Solera || me < -rr : me > rr || me < -rr) continue;
                    float t2 = k == B ? 0.8f : 0.045f; if (Math.Abs(mem[e + k] - (va + vb + vc + vd) * 0.25f) > t2 || Math.Abs(mem[f0 + k] - (va + vd) * 0.5f) > t2 || Math.Abs(mem[f1 + k] - (va + vb) * 0.5f) > t2 || Math.Abs(mem[f2 + k] - (vb + vc) * 0.5f) > t2 || Math.Abs(mem[f3 + k] - (vc + vd) * 0.5f) > t2) partir = true;
                }
                if (partir) { Bajar(x, z, h); Bajar(x + h, z, h); Bajar(x, z + h, h); Bajar(x + h, z + h, h); return; }
            }
            libre = 0; Pol p = Nuevo(); p.N = 4; Esq(p, 0, x, z); Esq(p, 1, x, z + l); Esq(p, 2, x + l, z + l); Esq(p, 3, x + l, z); V2 med = new V2(esquina.X + x + l * 0.5f, esquina.Z + z + l * 0.5f); c.Agua(med, out cualAgua); int queda = libre; Agua(p); libre = queda; Arriba(p);
        }
        void Esq(Pol p, int i, int x, int z) { int k = Eval(x, z); p.P[i] = new V2(esquina.X + x, esquina.Z + z); Array.Copy(mem, k, p.F[i], 0, campos); }

        /// <summary>Corta p por el campo k en el nivel iso. Devuelve si hubo corte; ca-cb es el borde nuevo.</summary>
        bool Cortar(Pol p, int k, float iso, out Pol dentro, out Pol fuera, out V2 ca, out V2 cb)
        {
            ca = cb = new V2(); int neg = 0, pos = 0; for (int i = 0; i < p.N; i++) { if (p.F[i][k] < iso) neg++; else pos++; }
            if (neg == 0) { dentro = null; fuera = p; return false; } if (pos == 0) { dentro = p; fuera = null; return false; }
            dentro = Nuevo(); fuera = Nuevo(); int cortes = 0;
            for (int i = 0; i < p.N; i++)
            {
                int j = (i + 1) % p.N; float a = p.F[i][k] - iso, b = p.F[j][k] - iso; Copiar(p, i, a < 0 ? dentro : fuera);
                if (a < 0 != b < 0) { float t = a / (a - b); Medio(p, i, j, t, dentro); Medio(p, i, j, t, fuera); if (cortes++ == 0) ca = dentro.P[dentro.N - 1]; else cb = dentro.P[dentro.N - 1]; }
            }
            if (dentro.N < 3) dentro = null; if (fuera.N < 3) fuera = null; return cortes >= 2;
        }
        void Copiar(Pol p, int i, Pol d) { if (d.N >= MaxV) return; d.P[d.N] = p.P[i]; Array.Copy(p.F[i], d.F[d.N], campos); d.N++; }
        void Medio(Pol p, int i, int j, float t, Pol d) { if (d.N >= MaxV) return; d.P[d.N] = V2.Mezcla(p.P[i], p.P[j], t); for (int k = 0; k < campos; k++) d.F[d.N][k] = p.F[i][k] + (p.F[j][k] - p.F[i][k]) * t; d.N++; }

        readonly V3[] vp = new V3[MaxV]; readonly float[] vu = new float[MaxV], vv = new float[MaxV]; readonly uint[] vc = new uint[MaxV];
        static readonly V3 Sube = new V3(0, 1, 0);
        void Poner(Pol p, Pinta q, float cota, bool conAltura, bool deCalle)
        {
            if (p == null || p.N < 3) return; V2 a = new V2(), d = new V2(0, 1), der = new V2(1, 0); int k; float e = Capas.PorMetro(q.Capa) * q.Esc; bool girar = false;
            if (deCalle) { V2 cen = new V2(); for (int i = 0; i < p.N; i++) cen = cen + p.P[i] * (1f / p.N); if (c.Cerca(cen, out a, out d, out k)) { girar = true; der = d.Derecha; } }
            for (int i = 0; i < p.N; i++) { V2 w = p.P[i]; float y = cota + (conAltura ? p.F[i][H] : 0f); if (deCalle || q.Capa == Capas.Asfalto) if (conPuente) y += c.Puente(w); vp[i] = w.Con(y); if (girar) { V2 r = w - a; vu[i] = V2.Punto(r, der) * e + 0.5f; vv[i] = V2.Punto(r, d) * e; } else { vu[i] = w.X * e; vv[i] = w.Z * e; } if (q.Capa == Capas.Pasto) vc[i] = Tinta.Mezcla(q.C, ColPasto2, Mancha(w.X, w.Z, 34f)); }
            Envolver(p.N); m.Abanico(vp, p.N, Sube, q, vu, vv, q.Capa == Capas.Pasto ? vc : null);
        }
        /// <summary>Resta losetas enteras para que las uv quepan en 16 bits.</summary>
        void Envolver(int n) { float u = (float)Math.Floor(vu[0]), v = (float)Math.Floor(vv[0]); for (int i = 0; i < n; i++) { vu[i] -= u; vv[i] -= v; } }
        void Pared(V2 a, V2 b, float y0, float y1, V2 hacia, Pinta q) { if (V2.Dist2(a, b) < 1e-4f) return; float la = conPuente ? c.Puente(a) : 0f, lb = conPuente ? c.Puente(b) : 0f, ba = y0 < -0.2f ? 0f : la, bb = y0 < -0.2f ? 0f : lb; V3 a0 = a.Con(y0 + ba), a1 = a.Con(y1 + la), b1 = b.Con(y1 + lb), b0 = b.Con(y0 + bb); V3 n = Malla.Cruz(a1 - a0, b0 - a0); if (n.X * hacia.X + n.Z * hacia.Z >= 0) m.Cara(a0, a1, b1, b0, q); else m.Cara(b0, b1, a1, a0, q); }
        static V2 Centro(Pol p) { V2 r = new V2(); if (p == null) return r; for (int i = 0; i < p.N; i++) r = r + p.P[i] * (1f / p.N); return r; }

        void Agua(Pol p)
        {
            Pol den, fue; V2 a, b; if (cualAgua < 0) return; AguaP w = pl.Aguas[cualAgua]; bool canal = w.Tipo == "canal", lag = w.Contorno != null; Cortar(p, W, 0f, out den, out fue, out a, out b); if (den == null) return; float hondo = -w.Hondo;
            float talud = canal ? Cotas.TaludCanal : Cotas.TaludRio, yAgua = canal ? hondo + Cotas.AguaCanal : lag ? Cotas.AguaLaguna : Cotas.AguaRio, yPie = canal ? hondo : hondo; Pol centro, orilla; bool hay = Cortar(den, W, -talud, out centro, out orilla, out a, out b);
            if (orilla != null) // talud: la altura baja derecho desde el borde
            {
                Pinta q = canal ? pCanal : lag ? pTierra : pRoca; for (int i = 0; i < orilla.N; i++) { V2 r = orilla.P[i]; float y = Mate.Mezcla(Cotas.Tierra, yPie, Mate.Uno(-orilla.F[i][W] / talud)); vp[i] = r.Con(y); float e = Capas.PorMetro(q.Capa); vu[i] = (r.X + r.Z * 0.4f) * e; vv[i] = (r.Z - r.X * 0.4f + y) * e; }
                V3 n = Malla.Cruz(vp[1] - vp[0], vp[2] - vp[0]); for (int i = 3; i < orilla.N; i++) { V3 n2 = Malla.Cruz(vp[i - 1] - vp[0], vp[i] - vp[0]); if (n2.Largo > n.Largo) n = n2; } n = n.Normal; if (n.Y < 0) n = n * -1f; Envolver(orilla.N); m.Abanico(vp, orilla.N, n, q, vu, vv);
            }
            if (canal) { Pol nada, hilo; Poner(centro, pCanal.Por(0.8f), hondo, false, false); Cortar(den, W, -talud - 0.02f, out hilo, out nada, out a, out b); Poner(hilo, pAguaC, yAgua, false, false); }
            else { Pol nada, esp; Cortar(den, W, lag ? -0.7f : -talud * 0.40f, out esp, out nada, out a, out b); Poner(esp, lag ? pRio.Por(0.8f) : pRio, yAgua, false, false); }
        }

        void Arriba(Pol p)
        {
            Pol den, fue, den2, fue2; V2 a, b; bool hay = Cortar(p, A, 0f, out den, out fue, out a, out b); bool mojado = false; for (int i = 0; i < p.N; i++) if (p.F[i][W] < 0.3f) mojado = true;
            if (den != null) { Poner(den, pAsf, Cotas.Calzada, false, false); if (mojado) Debajo(den); }
            if (fue == null) return; V2 haciaCalle = den != null ? Centro(den) - Centro(fue) : new V2(); if (hay && den != null) Pared(a, b, Cotas.Calzada, Cotas.Vereda, haciaCalle, pSol);
            // solera
            bool hayS = Cortar(fue, A, Cotas.Solera, out den2, out fue2, out a, out b); if (den2 != null) { Poner(den2, pSol, Cotas.Vereda, false, true); if (mojado) Debajo(den2); } if (fue2 == null) return;
            // isla de la rotonda
            for (int i = 0; i < pl.Rotondas.Count; i++) if (V2.Dist(Centro(fue2), pl.Rotondas[i].Pos) < pl.Rotondas[i].Isla) { Poner(fue2, pPasto, Cotas.Isla, false, false); return; }
            Pol ver, res; bool hayV = Cortar(fue2, V, 0f, out ver, out res, out a, out b); if (ver != null) { Poner(ver, pVer, Cotas.Vereda, false, true); if (mojado) Debajo(ver); }
            if (hayV && ver != null && res != null) Pared(a, b, mojado ? -Cotas.Tablero : 0f, Cotas.Vereda, Centro(res) - Centro(ver), pSol); if (res == null) return;
            Pol seco = res, agua; if (cualAgua >= 0) { Cortar(res, W, 0f, out agua, out seco, out a, out b); if (seco == null) return; }
            for (int i = 0; i < atajosAqui.Count; i++) { Pol cam; CalleP w = atajosAqui[i]; bool sen = w.Tipo == "sendero"; Cortar(seco, Fijos + aqui.Count + i, 0f, out cam, out seco, out a, out b); if (cam != null) { if (sen) Terreno(cam, pTierra, 0.02f); else Poner(cam, Pinta.De(Tinta.H(0x9c958b), Capas.Baldosa), 0.012f, false, false); } if (seco == null) return; }
            for (int i = 0; i < aqui.Count; i++) { Pol z; Zona w = aqui[i]; bool hayZ = Cortar(seco, Fijos + i, 0f, out z, out seco, out a, out b); if (z != null) Terreno(z, w.P, w.Cota); if (hayZ && z != null && w.Cota > Cotas.Tierra + 0.03f && seco != null) Pared(a, b, 0f, w.Cota, Centro(seco) - Centro(z), pSol); if (seco == null) return; }
            Pol du, bl; Cortar(seco, B, 0f, out du, out bl, out a, out b); if (du != null) { bool plano2 = true; for (int i = 0; i < du.N; i++) if (du.F[i][H] > 0.02f) plano2 = false; Terreno(du, plano2 ? pPav : pPasto, Cotas.Tierra); } Terreno(bl, pPasto, Cotas.Tierra);
        }
        /// <summary>Terreno natural: con altura, pasto donde se puede parar uno y roca donde no.</summary>
        void Terreno(Pol p, Pinta q, float cota)
        {
            if (p == null || p.N < 3) return; float hm = 0; for (int i = 0; i < p.N; i++) hm = Math.Max(hm, p.F[i][H]); if (hm < 0.02f) { Poner(p, q, cota, false, false); return; }
            float e = Capas.PorMetro(q.Capa); for (int i = 0; i < p.N; i++) { V2 w = p.P[i]; vp[i] = w.Con(cota + p.F[i][H]); vu[i] = w.X * e; vv[i] = w.Z * e; } Envolver(p.N); int i0 = m.NV; for (int i = 0; i < p.N; i++)
            {
                V2 w = p.P[i]; const float d = 1.5f; V3 n = new V3(c.Cerro(new V2(w.X - d, w.Z)) - c.Cerro(new V2(w.X + d, w.Z)), d * 2f, c.Cerro(new V2(w.X, w.Z - d)) - c.Cerro(new V2(w.X, w.Z + d))).Normal; Pinta k = q; if (q.Capa != Capas.Tierra) { float t = Mancha(w.X, w.Z, 26f), seco = Mate.Uno((Mancha(w.X + 90f, w.Z, 13f) - 0.62f) * 5f); k = q.Con(Tinta.Mezcla(Tinta.Mezcla(ColCerro, Tinta.H(0x5f7a48), t), Tinta.H(0xa3936a), seco * 0.7f)); }
                m.Ver(vp[i], n, k, vu[i], vv[i]);
            }
            for (int i = 2; i < p.N; i++) { if (Malla.Cruz(vp[i - 1] - vp[0], vp[i] - vp[0]).Y > 0) m.T(i0, i0 + i - 1, i0 + i); else m.T(i0, i0 + i, i0 + i - 1); }
        }
        /// <summary>Panza del puente, mirando hacia abajo.</summary>
        void Debajo(Pol p) { bool h = false; for (int i = 0; i < p.N; i++) if (p.F[i][W] < 0.3f) h = true; if (!h) return; int i0 = m.NV; V3 n = new V3(0, -1, 0); m.Ancla(p.P[0].Con(0), n, pCanal); for (int i = 0; i < p.N; i++) { V3 w = p.P[i].Con(-Cotas.Tablero); m.Auto(w, n, pCanal.Por(0.8f)); } m.Soltar(); for (int i = 2; i < p.N; i++) { if (Malla.Cruz(p.P[i - 1].Con(0) - p.P[0].Con(0), p.P[i].Con(0) - p.P[0].Con(0)).Y < 0) m.T(i0, i0 + i - 1, i0 + i); else m.T(i0, i0 + i, i0 + i - 1); } }

        public static float Mancha(float x, float z, float t) { x /= t; z /= t; int ix = (int)Math.Floor(x), iz = (int)Math.Floor(z); float fx = Mate.Suave(x - ix), fz = Mate.Suave(z - iz); return Mate.Mezcla(Mate.Mezcla(Pto(ix, iz), Pto(ix + 1, iz), fx), Mate.Mezcla(Pto(ix, iz + 1), Pto(ix + 1, iz + 1), fx), fz); }
        static float Pto(int x, int z) { uint h = (uint)(x * 374761393 + z * 668265263); h = (h ^ h >> 13) * 1274126177u; return ((h ^ h >> 16) & 1023) / 1023f; }
    }
}
