using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    /// <summary>Árboles por capas: versión de cerca en Arbol y otra de pocas caras en Lejos.</summary>
    public sealed partial class Taller
    {
        static readonly uint[] Pinos = { Tinta.H(0x3f7a4c), Tinta.H(0x356b48), Tinta.H(0x4a8450), Tinta.H(0x2f6246) }, Copas = { Tinta.H(0x5f9147), Tinta.H(0x4f8344), Tinta.H(0x779a4a), Tinta.H(0x4a7a48), Tinta.H(0x8a9b45) };

        public void Arbol(ArbolP a, float y)
        {
            En(a.Pos, 0f, y); Az = new Azar((int)(a.Pos.X * 91f) ^ (int)(a.Pos.Z * 57f)); Malla m = Celda[Nivel.Arbol]; Marco g = m.M; m.M = new Marco(a.Pos.Con(y), Az.Entre(0f, Mate.DosPI)); L.M = m.M; float h = a.Alto, r = a.Radio;
            switch (a.Tipo)
            {
                case "pino": Pino(m, h, r * 1.05f, Tinta.Vario(Pinos[Az.Entre(0, Pinos.Length)], Az, 0.10f)); break;
                case "alamo": Alamo(m, h * 1.15f, r * 0.62f, Tinta.Vario(Az.Prob(0.3f) ? Tinta.H(0xb09a42) : Tinta.H(0x6f9a4a), Az, 0.10f)); break;
                case "palmera": Palmera(m, h, r); break;
                case "arbusto": Arbusto(m, Math.Min(1.5f, h * 0.5f), r * 0.8f, Tinta.Vario(Copas[Az.Entre(0, 4)], Az, 0.10f)); break;
                default: Redondo(m, h, r * 1.15f, Tinta.Vario(Copas[Az.Entre(0, Copas.Length)], Az, 0.10f)); break;
            }
            m.M = g; Fin();
        }
        /// <summary>Falda de cono con el borde en puntas: la capa de un pino.</summary>
        void Falda(Malla m, float y0, float y1, float r, int puntas, float giro, uint color, float cae, bool panza)
        {
            Pinta arr = Pinta.De(Tinta.Por(color, 1.16f), Capas.Hoja).Vaiven(y1 * 0.05f), bor = Pinta.De(Tinta.Por(color, 0.92f), Capas.Hoja).Vaiven(y0 * 0.05f + 0.10f), hon = Pinta.De(Tinta.Por(color, 0.40f), Capas.Hoja).Vaiven(y0 * 0.05f); int n = puntas * 2; float k = Capas.PorMetro(Capas.Hoja);
            int c = m.Ver(new V3(0, y1, 0), new V3(0, 1, 0), arr, 0.5f, y1 * k), ab = m.NV; for (int i = 0; i <= n; i++) { bool p = (i & 1) == 0; float a = giro + Mate.DosPI * i / n, rr = p ? r : r * 0.66f; V2 d = Mate.Dir(a); V3 q = new V3(d.X * rr, y0 - (p ? cae : -cae * 0.5f), d.Z * rr); m.Ver(q, new V3(d.X * 0.78f, 0.62f, d.Z * 0.78f).Normal, bor, i * 0.3f * r * k, y0 * k); }
            for (int i = 0; i < n; i++) m.T(c, ab + i, ab + i + 1);
            if (!panza) return; int cb = m.Ver(new V3(0, y0 + (y1 - y0) * 0.30f, 0), new V3(0, -1, 0), hon, 0, 0), bb = m.NV; for (int i = 0; i <= n; i++) { bool p = (i & 1) == 0; float a = giro + Mate.DosPI * i / n, rr = p ? r : r * 0.66f; V2 d = Mate.Dir(a); m.Ver(new V3(d.X * rr, y0 - (p ? cae : -cae * 0.5f), d.Z * rr), new V3(d.X * 0.3f, -0.95f, d.Z * 0.3f).Normal, hon, 0.3f, 0.3f); }
            for (int i = 0; i < n; i++) m.T(cb, bb + i + 1, bb + i);
        }
        void Pino(Malla m, float h, float r, uint color)
        {
            m.Cilindro(0, 0, 0, 0.17f, 0.10f, h * 0.34f, 5, Pinta.De(Tronco, Capas.Madera), false); int capas = h > 8f ? 5 : h > 6f ? 4 : 3; float y0 = h * 0.17f, paso = (h - y0) / (capas + 0.35f);
            for (int i = 0; i < capas; i++) { float t = i / (float)capas, rr = r * (1f - t * 0.74f) * Az.Entre(0.94f, 1.08f); Falda(m, y0 + i * paso, y0 + i * paso + paso * 1.9f - (i == capas - 1 ? paso * 0.55f : 0f), rr, 6 + (i == 0 ? 1 : 0), Az.F() * 3f, Tinta.Por(color, 0.90f + t * 0.24f), r * 0.16f, i < 2); }
            Pinta q = Pinta.De(Tinta.Por(color, 0.95f), Capas.Hoja); L.Cilindro(0, y0 * 0.8f, 0, r * 0.88f, 0f, h * 0.52f, 5, q, false); L.Cilindro(0, h * 0.45f, 0, r * 0.62f, 0f, h * 0.55f, 5, q.Por(1.08f), false);
        }
        void Copa(Malla m, V3 c, float r, float ry, uint color, int lados = 7) { m.Bola(c, r, ry, r, lados, 4, Pinta.De(color, Capas.Hoja).Vaiven(c.Y * 0.045f), -1f, Az, 0.10f); }
        void Redondo(Malla m, float h, float r, uint color)
        {
            float tr = h * 0.42f; m.Cilindro(0, 0, 0, 0.20f, 0.12f, tr + 0.4f, 6, Pinta.De(Tinta.H(0x77563c), Capas.Madera), false); r = Math.Min(r, h * 0.36f); float cy = tr + (h - tr) * 0.48f, ry = (h - tr) * 0.50f; Copa(m, new V3(0, cy, 0), r * 0.82f, ry, Tinta.Por(color, 0.96f)); int n = 4; float g = Az.F() * 6f;
            for (int i = 0; i < n; i++) { float a = g + i * Mate.DosPI / n; V2 d = Mate.Dir(a); Copa(m, new V3(d.X * r * 0.50f, cy - ry * Az.Entre(0.12f, 0.42f), d.Z * r * 0.50f), r * Az.Entre(0.50f, 0.62f), ry * 0.60f, Tinta.Por(color, Az.Entre(0.84f, 0.98f)), 6); } Copa(m, new V3(Az.Entre(-0.2f, 0.2f) * r, cy + ry * 0.55f, Az.Entre(-0.2f, 0.2f) * r), r * 0.54f, ry * 0.56f, Tinta.Por(color, 1.12f), 6);
            L.Bola(new V3(0, cy, 0), r, ry * 1.12f, r, 5, 3, Pinta.De(color, Capas.Hoja)); L.Cilindro(0, 0, 0, 0.16f, 0.12f, tr + 0.3f, 3, Pinta.De(Tronco), false);
        }
        void Alamo(Malla m, float h, float r, uint color)
        {
            m.Cilindro(0, 0, 0, 0.17f, 0.1f, h * 0.3f, 5, Pinta.De(Tinta.H(0x8a7a63), Capas.Madera), false); for (int i = 0; i < 4; i++) { float t = i / 3f; Copa(m, new V3(Az.Entre(-0.1f, 0.1f), h * (0.28f + t * 0.50f), Az.Entre(-0.1f, 0.1f)), r * (1f - t * 0.42f), h * 0.21f, Tinta.Por(color, 0.86f + t * 0.24f), 6); }
            L.Bola(new V3(0, h * 0.56f, 0), r, h * 0.44f, r, 5, 3, Pinta.De(color, Capas.Hoja));
        }
        void Palmera(Malla m, float h, float r)
        {
            float tr = h * 0.82f; m.Cilindro(0, 0, 0, 0.30f, 0.21f, tr * 0.5f, 7, Pinta.De(Tinta.H(0x94806a), Capas.Madera), false); m.Cilindro(0, tr * 0.5f, 0, 0.23f, 0.17f, tr * 0.5f, 7, Pinta.De(Tinta.H(0x8a7762), Capas.Madera), false); int n = 9; uint c = Tinta.H(0x5f8f3f);
            for (int i = 0; i < n; i++)
            {
                float a = i * Mate.DosPI / n + Az.Entre(-0.15f, 0.15f), l = r * Az.Entre(1.1f, 1.35f), sube = Az.Entre(0.35f, 0.8f); V2 d = Mate.Dir(a), s = d.Derecha; V3 p0 = new V3(0, tr, 0), p1 = new V3(d.X * l * 0.5f, tr + sube, d.Z * l * 0.5f), p2 = new V3(d.X * l, tr - 0.35f - (i & 1) * 0.35f, d.Z * l); V3 q = new V3(s.X, 0, s.Z) * 0.30f, ba = new V3(0, -0.22f, 0); Pinta f = Pinta.De(Tinta.Por(c, Az.Entre(0.85f, 1.1f)), Capas.Hoja).Vaiven(0.3f), o = f.Por(0.6f);
                m.Cara(p0, p0 - q * 0.3f, p1 - q + ba, p1, f); m.Cara(p0 + q * 0.3f, p0, p1, p1 + q + ba, f); m.Tri(p1, p1 - q + ba, p2, f); m.Tri(p1 + q + ba, p1, p2, f); m.Cara(p1, p1 - q + ba, p0 - q * 0.3f, p0, o); m.Cara(p1 + q + ba, p1, p0, p0 + q * 0.3f, o); m.Tri(p2, p1 - q + ba, p1, o); m.Tri(p2, p1, p1 + q + ba, o);
            }
            L.Cilindro(0, 0, 0, 0.26f, 0.18f, tr, 4, Pinta.De(Tinta.H(0x94806a)), false); L.Bola(new V3(0, tr + 0.05f, 0), r * 0.95f, 0.55f, r * 0.95f, 6, 3, Pinta.De(Tinta.Por(c, 0.9f), Capas.Hoja));
        }
        /// <summary>Peñasco de pocas caras.</summary>
        public void Roca(V2 p, float y, float r) { En(p, Az == null ? 0f : p.X, y); Az = new Azar((int)(p.X * 31f) ^ (int)(p.Z * 17f)); int n = 6, a = 3; Malla m = C; V3[,] g = new V3[a + 1, n]; for (int j = 0; j <= a; j++) for (int i = 0; i < n; i++) { float t = -0.35f + j * (Mate.PI * 0.5f + 0.35f) / a, u = (i + (j & 1) * 0.5f) * Mate.DosPI / n, b = Az.Entre(0.78f, 1.12f); g[j, i] = new V3(Mate.Sen(u) * Mate.Cos(t) * r * b, Mate.Sen(t) * r * 0.8f * b, Mate.Cos(u) * Mate.Cos(t) * r * b * 0.85f); } V3 pico = new V3(0, r * 0.74f, 0); uint c = Tinta.Vario(Tinta.H(0x8d8f92), Az, 0.10f); for (int j = 0; j < a; j++) for (int i = 0; i < n; i++) { int i1 = (i + 1) % n; V3 p0 = g[j, i], p1 = g[j, i1], q0 = j == a - 1 ? pico : g[j + 1, i], q1 = j == a - 1 ? pico : g[j + 1, i1]; Pinta k = Pinta.De(Tinta.Por(c, Az.Entre(0.92f, 1.06f)), Capas.Roca, 1.5f); if ((j & 1) == 0) { m.Tri(p0, p1, q0, k); if (j < a - 1) m.Tri(p1, q1, q0, k); } else { if (j < a - 1) m.Tri(p0, q1, q0, k); m.Tri(p0, p1, j == a - 1 ? pico : q1, k); } } Fin(); }
        void Arbusto(Malla m, float h, float r, uint color) { Copa(m, new V3(0, h * 0.45f, 0), r * 0.8f, h * 0.55f, color, 7); Copa(m, new V3(r * 0.45f, h * 0.35f, r * 0.2f), r * 0.5f, h * 0.42f, Tinta.Por(color, 0.9f), 6); Copa(m, new V3(-r * 0.4f, h * 0.38f, -r * 0.25f), r * 0.52f, h * 0.45f, Tinta.Por(color, 1.08f), 6); }

        // ---------- muros, rejas y setos ----------
        public void Muro(MuroP w)
        {
            int n = w.Pts.Count; bool cerrado = n > 2 && V2.Dist2(w.Pts[0], w.Pts[n - 1]) < 0.01f; Pinta q = Pinta.De(w.Color, Capas.Estuco), tapa = Pinta.De(Tinta.H(0xb9b3a7), Capas.Hormigon);
            for (int i = 0; i + 1 < n; i++)
            {
                V2 a = w.Pts[i], b = w.Pts[i + 1], u = (b - a).Normal; float largo = V2.Dist(a, b); if (largo < 0.2f) continue; float g = w.Tipo == "reja" ? 0.12f : w.Tipo == "seto" ? 0.7f : 0.25f;
                for (float s = 0; s < largo; s += 12f) // por tramos, para que cada uno caiga en su celda
                {
                    float l = Math.Min(12f, largo - s); if (largo - s - l < 2f && largo - s - l > 0f) l = largo - s; V2 c = a + u * (s + l * 0.5f); En(c, Mate.Rumbo(u)); bool ini = s == 0f && (i > 0 || cerrado), fin = s + l >= largo - 0.01f && (i + 2 < n || cerrado); float ex0 = ini ? g * 0.5f : 0f, ex1 = fin ? g * 0.5f : 0f, lt = l + ex0 + ex1, cz = (ex1 - ex0) * 0.5f;
                    if (w.Tipo == "seto") { uint v = Tinta.Vario(Tinta.H(0x4f7f45), Az, 0.10f); C.Caja(0, 0, cz, g, w.Alto - 0.08f, lt, Pinta.De(v, Capas.Hoja), Pinta.De(Tinta.Por(v, 1.12f), Capas.Hoja), Lados.SinPiso); }
                    else if (w.Tipo == "reja") { C.Caja(0, 0, cz, 0.22f, 0.45f, lt, Pinta.De(Tinta.H(0xa9a297), Capas.Hormigon)); Barrotes(new V3(0, 0.45f, -l * 0.5f), new V3(0, 0.45f, l * 0.5f), w.Alto - 0.45f, Pinta.De(Fierro)); }
                    else { C.Caja(0, 0, cz, g, w.Alto - 0.09f, lt, q, Lados.Muros); C.Caja(0, w.Alto - 0.09f, cz, g + 0.10f, 0.09f, lt + 0.06f, tapa, Lados.Todos); C.Caja(0, 0, cz, g + 0.05f, 0.35f, lt + 0.03f, q.Por(0.72f), Lados.SinPiso); }
                    if (s + l >= largo - 0.01f) break;
                }
                if (i == 0 || i + 2 == n) { V2 p = i == 0 ? a : b; if (!cerrado) { En(p, Mate.Rumbo(u)); Pilar(w.Tipo == "seto" ? Tinta.H(0xc9beab) : w.Tipo == "reja" ? Tinta.H(0xa9a297) : w.Color, Math.Max(w.Alto + 0.25f, 1.5f)); } }
            }
            Fin();
        }
        void Pilar(uint color, float alto) { Pinta q = Pinta.De(color, Capas.Estuco); C.Caja(0, 0, 0, 0.46f, alto, 0.46f, q, Lados.Muros); C.Caja(0, alto, 0, 0.60f, 0.12f, 0.60f, q.Por(0.85f), Lados.Todos); D.Cilindro(0, alto + 0.12f, 0, 0.28f, 0.0f, 0.18f, 4, q.Por(0.95f), false); }
        /// <summary>Reja fija de barrotes con lanza: barrotes en Detalle, travesaños en Cuerpo para que de lejos no desaparezca.</summary>
        public void Barrotes(V3 a, V3 b, float alto, Pinta q, Malla barras = null) { float l = V3.Dist(a, b); int n = Math.Max(2, (int)(l / 0.17f)); C.Viga(a + new V3(0, alto - 0.22f, 0), b + new V3(0, alto - 0.22f, 0), 0.05f, 0.05f, q); C.Viga(a + new V3(0, 0.12f, 0), b + new V3(0, 0.12f, 0), 0.05f, 0.05f, q); for (int i = 0; i <= n; i++) { V3 p = V3.Mezcla(a, b, i / (float)n); Lanza(barras ?? D, p, alto, q); } }
        static void Lanza(Malla m, V3 p, float alto, Pinta q) { float g = 0.030f; int n = 3, i0 = m.NV; for (int i = 0; i <= n; i++) { V2 d = Mate.Dir(Mate.DosPI * i / n); V3 nn = new V3(d.X, 0, d.Z); m.Ver(p + nn * g, nn, q, 0, 0); m.Ver(p + nn * g + new V3(0, alto, 0), nn, q, 0, 0); if (i > 0) { int j = i0 + i * 2; m.T(j - 2, j + 1, j - 1); m.T(j - 2, j, j + 1); } } }
    }
}
