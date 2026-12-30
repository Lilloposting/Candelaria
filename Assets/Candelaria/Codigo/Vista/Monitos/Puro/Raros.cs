using System;

namespace Cande.Puro
{
    /// <summary>Los que no caben en el molde de monito: el Quiltro, el Lomo de Toro y el Celular del Choma.</summary>
    public sealed partial class Cuerpo3
    {
        // ---------- quiltro ----------
        void Perro()
        {
            Rasgos r = R; centro = new V3(0f, 0.70f, 0.34f); float l = 0.62f; Tinte lomo = r.Segundo;
            Abs[H.Cadera] = new V3(0f, 0.42f, -0.24f); Abs[H.Pecho] = new V3(0f, 0.45f, 0.10f); Abs[H.Cabeza] = new V3(0f, 0.58f, 0.26f); Abs[H.Guata] = new V3(0f, 0.36f, -0.04f);
            for (int s = -1; s <= 1; s += 2)
            {
                int h = s < 0 ? H.HombroI : H.HombroD, m = s < 0 ? H.MusloI : H.MusloD; Abs[h] = new V3(0.085f * s, 0.40f, 0.17f); Abs[h + 1] = new V3(0.085f * s, 0.22f, 0.17f); Abs[h + 2] = new V3(0.085f * s, 0.045f, 0.17f); Abs[m] = new V3(0.085f * s, 0.40f, -0.25f); Abs[m + 1] = new V3(0.085f * s, 0.22f, -0.25f); Abs[m + 2] = new V3(0.085f * s, 0.045f, -0.25f);
            }
            Vista(); Abs[H.Cuelga] = new V3(0f, 0.50f, -0.36f); Abs[H.Cuelga2] = new V3(0f, 0.66f, -0.44f); Abs[H.Aparte] = new V3(0f, 0f, 0f);
            for (int d = 0; d < 2; d++) Abs[H.OrejaI + d] = EnCabeza(new V3(d == 0 ? -0.62f : 0.62f, 0.72f, -0.05f).Normal);
            Func<V3, V3, float, Tinte> manto = (p, n, a) => Tinte.Mezcla(r.Pelaje, lomo, G.Paso(0.35f, 0.85f, n.Y) * G.Paso(0.30f, 0.05f, p.Z)).ConA(a);
            M.Peluda(r.Pelaje, H.Cadera, l, 0.7f); M.HaciaPeine = new V3(0f, -0.35f, -1f); M.Pesar = p => new Peso(H.Pecho, H.Cadera, G.Paso(-0.24f, 0.08f, p.Z)); M.Pintar = (p, n) => Tinte.Mezcla(manto(p, n, Mate.Uno(l * r.LargoPelo)), r.Pelaje.Por(1.35f).ConA(Mate.Uno(l * r.LargoPelo)), G.Paso(-0.2f, -0.8f, n.Y));
            M.Superficie(10, d => new V3(d.X * (0.135f + 0.020f * d.Z), 0.42f + d.Y * (0.130f + 0.028f * d.Z), -0.045f + d.Z * 0.335f), 0.24f);
            M.Peluda(r.Pelaje, H.Pecho, Mate.Uno(l * r.LargoPelo), 0.6f); M.Pesar = p => new Peso(H.Cabeza, H.Pecho, G.Paso(0.46f, 0.64f, p.Y)); M.Tubo(10, new V3(0f, 0.44f, 0.14f), new V3(0f, 0.66f, 0.29f), 0.105f, 0.095f, true, 4);
            for (int s = -1; s <= 1; s += 2) for (int t = 0; t < 2; t++)
                {
                    int h = t == 0 ? (s < 0 ? H.HombroI : H.HombroD) : (s < 0 ? H.MusloI : H.MusloD), q = s; V3 a = Abs[h], m = Abs[h + 2]; float yr = Abs[h + 1].Y; M.Peluda(r.Pelaje, h, 0.40f, 0.6f); M.Pesar = p => p.Y > yr + 0.03f ? new Peso(h, t == 0 ? H.Pecho : H.Cadera, 0.9f) : p.Y > yr - 0.03f ? new Peso(h, h + 1, (p.Y - yr + 0.03f) / 0.06f) : new Peso(h + 1);
                    M.Pintar = (p, n) => Tinte.Mezcla(r.Pelaje.Por(1.3f), r.Pelaje, G.Paso(0.06f, 0.16f, p.Y)).ConA(0.38f); V3[] pts = new V3[6]; for (int i = 0; i < 6; i++) pts[i] = V3.Mezcla(a, m, i / 5f); float g = t == 1 ? 0.070f : 0.052f; M.Tubo(8, pts, k => g + (0.032f - g) * G.Raiz(k)); M.Peluda(r.Pelaje.Por(1.3f), h + 2, 0.22f).En(m.X, 0.030f, m.Z + 0.022f); M.Bola(4, 0.042f, 0.032f, 0.056f);
                }
            // cabeza con hocico
            V3 oi = Abs[H.OjoI], od = Abs[H.OjoD], bo = Abs[H.BocaSup]; M.Peluda(r.Pelaje, H.Cabeza, l, 0.5f); M.HaciaPeine = new V3(0f, -0.3f, -1f);
            M.Pintar = (p, n) => { float ojo = Math.Min(V3.Dist(p, oi), V3.Dist(p, od)) / r.OjoR, ho = G.Paso(centro.Z + 0.10f, centro.Z + 0.20f, p.Z), boca = V3.Dist(p, bo) / 0.075f; Tinte c = Tinte.Mezcla(Tinte.Mezcla(r.Pelaje, lomo, G.Paso(0.55f, 0.95f, n.Y) * (1f - ho)), r.Pelaje.Por(1.35f), ho); return c.ConA(Mate.Uno(l * r.LargoPelo * (1f - 0.75f * ho) * G.Paso(1.0f, 1.9f, ojo) * G.Paso(0.6f, 1.3f, boca))); };
            M.Superficie(12, EnCabeza, 0.24f); CaraCompleta();
            V3 na = Frente(0f, bo.Y + 0.056f); M.Liza(C(0x15110F), H.Cabeza, 0f, 0.9f).En(na + new V3(0f, 0.006f, 0.006f)); M.Bola(4, 0.028f, 0.020f, 0.020f);
            // una oreja parada y la otra pensandolo
            V3 e = Abs[H.OrejaD]; M.Peluda(lomo, H.OrejaD, 0.35f, 0.4f); M.Tubo(7, Malla.Arco(e + new V3(-0.01f, -0.02f, 0f), e + new V3(0.02f, 0.08f, 0f), e + new V3(0.035f, 0.155f, 0.01f), 6), t => 0.045f * (1.05f - t * 0.85f), true, 0.5f); M.Liza(C(0xD98A78), H.OrejaD); M.Tubo(5, Malla.Arco(e + new V3(0.0f, 0.02f, 0.022f), e + new V3(0.02f, 0.07f, 0.024f), e + new V3(0.032f, 0.125f, 0.022f), 5), t => 0.024f * (1.05f - t * 0.85f), true, 0.5f);
            e = Abs[H.OrejaI]; M.Peluda(lomo, H.OrejaI, 0.35f, 0.4f); M.Tubo(7, Malla.Arco(e + new V3(0.01f, -0.02f, 0f), e + new V3(-0.055f, 0.105f, 0f), e + new V3(-0.115f, 0.010f, 0.05f), 7), t => 0.043f * (1.05f - t * 0.70f), true, 0.5f);
            // cola de plumero
            M.Peluda(r.Pelaje, H.Cuelga, 1f, 0.4f); M.HaciaPeine = new V3(0f, 0.6f, -0.6f); V3 co = Abs[H.Cuelga]; M.Pesar = p => new Peso(H.Cuelga2, H.Cuelga, G.Paso(0.55f, 0.72f, p.Y)); M.Pintar = (p, n) => Tinte.Mezcla(lomo, r.Pelaje.Por(1.3f), G.Paso(0.62f, 0.86f, p.Y)).ConA(1f); M.Tubo(8, Malla.Arco(co + new V3(0f, -0.02f, 0.03f), co + new V3(0f, 0.12f, -0.16f), co + new V3(0f, 0.34f, -0.06f), 9), t => 0.030f + 0.022f * Mate.Sen(t * Mate.PI));
            for (int i = 0; i < 9; i++) { float z = 0.12f - i * 0.055f; V3 d = new V3((G.Azar(i) - 0.5f) * 0.7f, 1f, -0.5f); Mechon(lomo, new V3(0.02f * (i % 3 - 1), 0.525f, z), d, 0.085f, 0.030f, 0f, 0.2f, z > -0.08f ? H.Pecho : H.Cadera, 0.7f); }
            for (int i = 0; i < 4; i++) Mechon(lomo, EnCabeza(new V3((i - 1.5f) * 0.25f, 0.95f, 0.1f).Normal), new V3((i - 1.5f) * 0.4f, 0.8f, 0.2f - 0.2f * (i % 2)), 0.075f, 0.024f, 0f, 0.2f, H.Pelo, 0.6f);
            M.Liza(C(0xD9CDB0), H.Pecho).En(0f, 0.565f, 0.225f).Girada(-32f, 0f, 0f); M.Toro(6, 18, 0.128f, 0.014f); Cinta(C(0xD9CDB0), new V3(0.02f, 0.46f, 0.32f), new V3(0.05f, 0.40f, 0.36f), new V3(0.03f, 0.33f, 0.34f), 0.008f, H.Pecho); M.Liza(C(0xF6C534), H.Pecho, 0.05f, 1f).En(-0.015f, 0.455f, 0.325f); M.Bola(3, 0.022f, 0.024f, 0.010f);
            Palma = new V3(0f, 0f, 0f);
        }

        // ---------- lomo de toro ----------
        void Lomo()
        {
            Rasgos r = R; centro = new V3(0f, 0.12f, 0f); for (int i = 0; i < H.Total; i++) Abs[i] = new V3(0f, 0.05f, 0f); Abs[H.Raiz] = new V3(0f, 0f, 0f); Abs[H.Cabeza] = new V3(0f, 0.10f, 0f);
            Func<V3, V3> f = d => new V3(Math.Sign(d.X) * G.Pot(G.Abs(d.X), 0.8f) * 1.98f, Math.Max(0f, d.Y) * 0.36f * (1f - 0.30f * d.X * d.X * d.X * d.X), d.Z * (0.50f - 0.12f * d.X * d.X)); float l = 0.62f;
            M.Peluda(r.Pelaje, H.Cadera, l, 0.3f); M.Pintar = (p, n) => { float q = p.X * 1.15f + p.Z * 0.75f, k = q - (float)Math.Floor(q); bool raya = k < 0.30f && !(p.X > 0.25f && p.X < 1.05f && p.Z < 0f); Tinte c = raya ? r.Segundo : r.Pelaje; float ojo = Math.Min(V3.Dist(p, new V3(-0.20f, 0.33f, 0.24f)), V3.Dist(p, new V3(0.20f, 0.33f, 0.24f))); float boca = p.Z > 0f ? G.Raiz(p.X * p.X / 0.018f + (p.Y - 0.13f) * (p.Y - 0.13f) / 0.004f) : 9f; return Tinte.Mezcla(c, r.Pelaje, G.Paso(1.6f, 1.1f, boca)).ConA(l * G.Paso(0.10f, 0.20f, ojo) * G.Paso(0.8f, 1.5f, boca) * (p.Y < 0.02f ? 0.3f : 1f)); }; M.Superficie(26, f, 0.9f);
            for (int s = -1; s <= 1; s += 2) { M.Peluda(r.Pelaje.Por(0.8f), H.Cadera, 0.35f); M.En(1.88f * s, 0.055f, 0.24f); M.Bola(5, 0.10f, 0.075f, 0.075f); M.En(1.88f * s, 0.055f, -0.22f); M.Bola(5, 0.10f, 0.075f, 0.075f); }
            for (int d = 0; d < 2; d++) { int s = d == 0 ? -1 : 1; V3 o = new V3(0.20f * s, 0.335f, 0.235f); r.OjoR = 0.130f; Abs[H.OjoI + d] = o; Abs[H.ParpI + d] = o; Abs[H.BajoI + d] = o; Abs[H.CejaI + d] = o + new V3(0f, 0.175f, 0.02f); }
            Abs[H.BocaSup] = new V3(0f, 0.144f, 0.485f); Abs[H.BocaInf] = new V3(0f, 0.136f, 0.487f); Abs[H.BocaIzq] = new V3(-0.105f, 0.14f, 0.482f); Abs[H.BocaDer] = new V3(0.105f, 0.14f, 0.482f); BocaAncho = 0.105f; BocaAbajo = new V3(0f, -0.95f, 0.3f); r.CabezaX = 1f; r.CabezaY = 0.5f; r.CabezaZ = 0.500f; r.Hocico = 0f; r.Huevo = 0f; r.Cachetes = 0f; Ojos(); Boca3();
        }

        // ---------- celular del choma ----------
        void Celular()
        {
            Rasgos r = R; float yb = centro.Y - r.CabezaY; Abs[H.Cadera] = new V3(0f, yb + 0.02f, 0f); Abs[H.Pecho] = new V3(0f, yb + 0.05f, 0f); Abs[H.Cabeza] = new V3(0f, yb + 0.08f, 0f);
            for (int s = -1; s <= 1; s += 2) { int m = s < 0 ? H.MusloI : H.MusloD, h = s < 0 ? H.HombroI : H.HombroD; Abs[m] = new V3(0.11f * s, yb + 0.03f, 0f); Abs[m + 1] = new V3(0.11f * s, 0.07f + (yb - 0.04f) * 0.5f, 0f); Abs[m + 2] = new V3(0.11f * s, 0.07f, 0f); Abs[h] = new V3((r.CabezaX + 0.01f) * s, centro.Y - 0.04f, 0f); Abs[h + 1] = Abs[h] + new V3(0f, -0.19f, 0f); Abs[h + 2] = Abs[h] + new V3(0f, -0.38f, 0f); }
            Abs[H.Cuelga] = new V3(0.10f, yb + 0.06f, -0.09f); Abs[H.Cuelga2] = new V3(0.12f, 0.06f, -0.40f);
            M.Peluda(r.Pelaje, H.Cabeza, 0.75f, 0.3f); M.Pesar = null; M.Superficie(9, EnCabeza, 0.36f, p => !(p.Z > r.CabezaZ * 0.86f && G.Abs(p.X) < r.CabezaX * 0.86f && G.Abs(p.Y - centro.Y) < r.CabezaY * 0.90f));
            M.Liza(C(0x15171C), H.Cabeza, 0f, 0.8f).En(0f, centro.Y, r.CabezaZ * 0.90f); M.Caja(5, r.CabezaX * 1.86f, r.CabezaY * 1.90f, 0.05f, 9f); float z = r.CabezaZ * 0.90f + 0.0262f; M.Liza(C(0x2A1440), H.Cabeza, 0.55f).En(0f, centro.Y, z); M.Cartel(r.CabezaX * 1.62f, r.CabezaY * 1.66f);
            // trizadura
            M.Liza(C(0xD8C8FF), H.Cabeza, 0.7f); V3 c = new V3(0.12f, centro.Y + 0.20f, z + 0.002f); for (int i = 0; i < 7; i++) { float a = i * 0.9f + 0.3f, q = 0.08f + 0.12f * G.Azar(i); V3 f = c + new V3(Mate.Sen(a) * q, Mate.Cos(a) * q, 0f); f.X = Mate.Limitar(f.X, -0.19f, 0.19f); f.Y = Mate.Limitar(f.Y, centro.Y - 0.29f, centro.Y + 0.29f); M.Tubo(4, new V3[] { c, V3.Mezcla(c, f, 0.5f) + new V3(0.012f, -0.008f, 0f), f }, t => 0.0022f * (1.3f - t), false); }
            for (int d = 0; d < 2; d++) { V3 o = Abs[H.OjoI + d]; o.Z = z; Abs[H.OjoI + d] = o; M.Liza(new Tinte(1f, 1f, 1f), H.OjoI + d, 0.9f).En(o + new V3(0f, 0f, 0.004f)); M.Celda = Atlas.Espiral; M.Casquete(2, 20, r.OjoR, 0f, 1.45f, true); for (int i = 0; i < 1; i++) { V3 ce = Abs[H.CejaI + d]; ce.Z = z; Abs[H.CejaI + d] = ce; M.Liza(C(0xFF8FE4), H.CejaI + d, 0.9f).En(ce); M.Caja(3, 0.11f, 0.018f, 0.012f, 4f); } }
            Vista2(z); Boca3();
            for (int s = -1; s <= 1; s += 2)
            {
                int m = s < 0 ? H.MusloI : H.MusloD, h = s < 0 ? H.HombroI : H.HombroD, q = s; V3 a = Abs[h]; M.Liza(C(0xDDE1E6), h, 0f, 0.4f); M.Pesar = p => PesoBrazo(p, q); V3[] pts = new V3[8]; for (int i = 0; i < 8; i++) pts[i] = V3.Mezcla(a, Abs[h + 2], i / 7f); M.Tubo(6, pts, t => 0.013f); M.Peluda(r.Pelaje.Por(0.8f), h + 2, 0.25f).En(Abs[h + 2] + new V3(0f, -0.03f, 0f)); M.Bola(4, 0.036f, 0.046f, 0.036f);
                M.Peluda(r.Pelaje, m, 0.35f); M.Pesar = p => PesoPierna(p, q); pts = new V3[6]; for (int i = 0; i < 6; i++) pts[i] = V3.Mezcla(Abs[m], Abs[m + 2], i / 5f); M.Tubo(8, pts, t => 0.036f); M.Peluda(r.Pelaje.Por(0.8f), m + 2, 0.25f).En(Abs[m + 2] + new V3(0f, -0.030f, 0.025f)); M.Bola(4, 0.052f, 0.036f, 0.075f);
            }
            V3 ca = Abs[H.Cuelga], cb = Abs[H.Cuelga2]; M.Liza(C(0xF4F4F2), H.Cuelga, 0f, 0.3f); M.Pesar = p => new Peso(H.Cuelga2, H.Cuelga, Mate.Uno(-(p.Z - ca.Z) / 0.35f)); M.Tubo(6, Malla.Arco(ca, new V3(0.10f, 0.05f, -0.16f), cb, 9), t => 0.010f); M.Liza(C(0xF4F4F2), H.Cuelga2, 0f, 0.3f).En(cb + new V3(0f, 0.01f, -0.05f)); M.Caja(4, 0.075f, 0.075f, 0.075f, 6f); M.Liza(C(0xFFE34D), H.Cuelga2, 1f).En(cb + new V3(0f, 0.012f, -0.10f)); M.Bola(2, 0.012f);
        }
        void Vista2(float z) { foreach (int h in new[] { H.BocaSup, H.BocaInf, H.BocaIzq, H.BocaDer }) { V3 p = Abs[h]; p.Z = z; Abs[h] = p; } BocaAbajo = new V3(0f, -1f, 0f); BocaLado = new V3(1f, 0f, 0f); }
    }
}
