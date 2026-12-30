using System;

namespace Cande.Puro
{
    public sealed partial class Cuerpo3
    {
        Peso PesoPelo(V3 p) { return new Peso(H.Pelo, H.Cabeza, G.Paso(YCab + R.CabezaY * 0.55f, YCab + R.CabezaY * 1.25f, p.Y) * 0.9f); }

        float limF = 2f, limA = 2f, limL = 2f;
        /// <summary>Hasta donde baja el pelo por delante, atras y a los lados. La cabeza lo usa para no poner pelaje debajo.</summary>
        void LimitesPelo()
        {
            bool gorro = ConGorro; PeloCabeza k = R.Peinado; if (gorro && k != PeloCabeza.Mechas) { limF = 0.95f; limA = -0.15f; limL = 0.10f; return; }
            switch (k)
            {
                case PeloCabeza.Corto: P3(0.70f, -0.10f, 0.32f); break; case PeloCabeza.Peinado: P3(0.70f, -0.15f, 0.25f); break; case PeloCabeza.Atras: P3(0.70f, -0.30f, 0.20f); break; case PeloCabeza.Chascon: P3(0.68f, -0.35f, 0.15f); break; case PeloCabeza.Aplastado: P3(0.70f, -0.25f, 0.20f); break;
                case PeloCabeza.Parado: P3(0.72f, -0.15f, 0.30f); break; case PeloCabeza.Bowl: P3(0.60f, -0.42f, -0.02f); break; case PeloCabeza.Mullet: P3(0.72f, -0.55f, 0.35f); break; case PeloCabeza.Remolino: P3(0.72f, -0.15f, 0.30f); break; case PeloCabeza.Antenas: P3(0.72f, -0.15f, 0.28f); break; case PeloCabeza.Enchufado: P3(0.70f, -0.45f, 0.05f); break; case PeloCabeza.Tubos: P3(0.66f, -0.30f, 0.12f); break;
                case PeloCabeza.Mechas: if (R.Id == "bartender") P3(0.70f, -0.15f, 0.30f); else if (R.Id == "rena") P3(2f, 2f, 2f); else P3(gorro ? 0.52f : Cubre("visera", "visera_reves", "audifonos_luz") ? 0.74f : 0.68f, -0.75f, 0.05f); break; default: P3(2f, 2f, 2f); break;
            }
        }
        void P3(float f, float a, float l) { limF = f; limA = a; limL = l; }
        bool ConGorro { get { return Cubre("jockey_antena", "jockey_rojo", "jockey_reves", "gorra_paco", "gorro_chico", "boina", "gorro_papel", "cofia", "jockey", "gorro"); } }
        bool BajoPelo(V3 p, float margen) { float z = p.Z / R.CabezaZ, x = (p.Y - YCab) / R.CabezaY; return x > LimitePelo(z) + margen; }
        float LimitePelo(float z) { return z > 0f ? Mate.Mezcla(limL, limF, G.Paso(0.15f, 0.75f, z)) : Mate.Mezcla(limL, limA, G.Paso(0f, 0.6f, -z)); }

        /// <summary>Gorro de pelo pegado a la cabeza. Baja hasta LimitePelo.</summary>
        void Casco(Tinte c, float grosor, float largo, V3 peina, float peine = 0.6f, float irregular = 0f)
        {
            Rasgos r = R; M.Peluda(c, H.Cabeza, Mate.Uno(largo * r.LargoPelo), peine); M.HaciaPeine = peina; M.Pesar = PesoPelo;
            // en el borde la lamina se mete bajo la piel: si queda levantada se ve el cielo por la rendija
            M.Superficie(11, d => { V3 p = EnCabeza(d); float borde = Mate.Uno(((p.Y - YCab) / r.CabezaY - LimitePelo(p.Z / r.CabezaZ)) / 0.16f); return p + new V3(d.X, d.Y, d.Z) * Mate.Mezcla(-0.004f, grosor * (1f + irregular * Mate.Sen(d.X * 9f) * Mate.Cos(d.Z * 7f)), borde); }, 0.38f,
                p => BajoPelo(p, 0f));
        }
        void Mechon(Tinte c, V3 de, V3 dir, float largo, float r0, float cae = 0f, float punta = 0.25f, int hueso = H.Pelo, float pelo = 0.55f)
        {
            dir = dir.Normal; V3 m = de + dir * (largo * 0.55f), f = de + dir * largo + new V3(0f, -cae * largo, 0f); M.Peluda(c, hueso, Mate.Uno(pelo * R.LargoPelo), 0.5f); M.HaciaPeine = dir; if (hueso == H.Pelo) M.Pesar = p => new Peso(H.Pelo, H.Cabeza, Mate.Uno(V3.Dist(p, de) / (largo * 0.6f)));
            M.Tubo(7, Malla.Arco(de - dir * (r0 * 0.6f), m, f, 5), t => r0 * Mate.Mezcla(1f, punta, t * t), true);
        }
        V3 Coronilla(float x, float z) { V3 d = new V3(x, 0f, z); float q = x * x + z * z; d.Y = G.Raiz(Math.Max(0.02f, 1f - q)); return EnCabeza(d.Normal); }

        void Peinado()
        {
            Rasgos r = R; Tinte c = r.Pelo; V3 abajo = new V3(0f, -1f, -0.3f), atras = new V3(0f, 0.1f, -1f); int s0 = G.Semilla(r.Id); PeloCabeza k = r.Peinado;
            bool jockey = ConGorro; if (Cubre("capucha", "cabezal", "turbante", "capucha_boletas")) return;
            if (jockey && k != PeloCabeza.Mechas) { Casco(c, 0.006f, 0.45f, abajo); return; }
            switch (k)
            {
                case PeloCabeza.Nada: return;
                case PeloCabeza.Corto: Casco(c, 0.012f, 0.62f, new V3(0f, 0.6f, 0.6f), 0.3f); break;
                case PeloCabeza.Peinado:
                    Casco(c, 0.014f, 0.50f, new V3(1f, 0.1f, -0.2f), 0.8f);
                    for (int i = 0; i < 4; i++) Mechon(c, Coronilla(-0.40f + i * 0.13f, 0.62f), new V3(0.9f, 0.35f, 0.25f), 0.13f, 0.034f, 0.25f); break;
                case PeloCabeza.Atras:
                    Casco(c, 0.016f, 0.55f, atras, 0.85f); for (int i = -2; i <= 2; i++) Mechon(c, Coronilla(i * 0.20f, 0.58f), new V3(i * 0.06f, 0.75f, -0.9f), 0.15f, 0.038f, 0.05f); break;
                case PeloCabeza.Chascon:
                    Casco(c, 0.018f, 0.95f, new V3(0.3f, 0.5f, 0.2f), 0.35f, 0.5f);
                    for (int i = 0; i < 15; i++) { float a = i * 2.4f + G.Azar(s0 + i), q = 0.18f + 0.70f * G.Azar(s0 + i * 3); V3 b = Coronilla(Mate.Sen(a) * q, Mate.Cos(a) * q * 0.9f - 0.08f); Mechon(c, b, new V3(Mate.Sen(a) * 0.9f, 0.75f, Mate.Cos(a) * 0.7f), 0.09f + 0.05f * G.Azar(s0 + i * 7), 0.028f, 0.15f * G.Azar(s0 + i * 5)); } break;
                case PeloCabeza.Aplastado:
                    Casco(c, 0.014f, 0.60f, new V3(1f, -0.3f, 0f), 0.95f);   // un lado planchado, el otro disparado
                    for (int i = 0; i < 9; i++) { float z = -0.62f + i * 0.155f; V3 b = Coronilla(0.42f + 0.25f * G.Azar(s0 + i), z); Mechon(c, b, new V3(1f, 0.35f + 0.5f * G.Azar(s0 + i * 3), z * 0.4f), 0.10f + 0.06f * G.Azar(s0 + i * 7), 0.030f, 0.1f); } break;
                case PeloCabeza.Parado:
                    Casco(c, 0.010f, 0.50f, new V3(0f, 1f, 0.1f), 0.2f);
                    for (int i = 0; i < 7; i++) { float z = 0.72f - i * 0.22f; Mechon(c, Coronilla(0f, z), new V3((i % 2 - 0.5f) * 0.25f, 1f, 0.35f - i * 0.10f), 0.13f - Math.Abs(i - 2) * 0.012f, 0.036f); if (r.Id == "prato") for (int q = -1; q <= 1; q += 2) Mechon(c, Coronilla(0.28f * q, z * 0.85f), new V3(0.15f * q, 1f, 0.25f), 0.085f, 0.034f); } break;
                case PeloCabeza.Bowl:
                    Casco(c, 0.040f, 0.55f, new V3(0f, -1f, 0.1f), 0.95f); break;
                case PeloCabeza.Mullet:
                    Casco(c, 0.012f, 0.55f, new V3(0f, 0.4f, 0.5f), 0.4f); for (int i = -1; i <= 1; i++) Mechon(c, Coronilla(i * 0.25f, 0.6f), new V3(i * 0.2f, 1f, 0.5f), 0.07f, 0.030f);
                    for (int i = 0; i < 7; i++) { float x = (i - 3) / 3f; V3 b = new V3(x * r.CabezaX * 0.55f, YCab - r.CabezaY * 0.10f, -r.CabezaZ * (0.98f - 0.22f * x * x)); Mechon(c, b, new V3(x * 0.20f, -0.80f, -0.65f), 0.27f + 0.05f * G.Azar(i), 0.048f, 0.15f, 0.35f, H.Pelo, 0.9f); } break;
                case PeloCabeza.Remolino:
                    {
                        Casco(c, 0.012f, 0.55f, new V3(0.6f, 0.5f, 0.4f), 0.5f); V3 b = Coronilla(0f, -0.12f); V3[] p = new V3[18]; for (int i = 0; i < p.Length; i++) { float t = i / 17f, a = t * 9.5f, q = 0.085f * (1f - t * 0.85f); p[i] = b + new V3(Mate.Sen(a) * q, t * 0.17f - 0.01f, Mate.Cos(a) * q); }
                        M.Peluda(c, H.Pelo, 0.4f, 0.4f); M.Tubo(7, p, t => 0.032f * (1.05f - t * 0.72f), true); break;
                    }
                case PeloCabeza.Antenas:
                    Casco(c, 0.012f, 0.55f, new V3(0f, 1f, 0f), 0.2f); for (int s = -1; s <= 1; s += 2) { V3 b = Coronilla(0.24f * s, 0.25f), f = b + new V3(0.085f * s, 0.17f, 0.075f); M.Peluda(c, H.Pelo, 0.22f, 0.3f); M.Tubo(6, Malla.Arco(b - new V3(0, 0.02f, 0), b + new V3(0.01f * s, 0.13f, -0.01f), f, 7), t => 0.014f, true); M.Peluda(c, H.Pelo, 0.35f, 0.2f).En(f); M.Bola(4, 0.030f); }
                    for (int i = 0; i < 4; i++) Mechon(c, Coronilla((i - 1.5f) * 0.2f, 0.5f), new V3((i - 1.5f) * 0.2f, 1f, 0.4f), 0.05f, 0.026f); break;
                case PeloCabeza.Enchufado:
                    Casco(c, 0.012f, 0.8f, new V3(0f, 1f, 0f), 0.1f); for (int i = 0; i < 22; i++) { float a = i * 2.39996f, q = G.Raiz(i / 22f) * 0.98f; V3 b = Coronilla(Mate.Sen(a) * q, Mate.Cos(a) * q * 0.75f - 0.22f), d = b - new V3(0f, YCab - 0.05f, 0.02f); Mechon(c, b, d, 0.12f + 0.06f * G.Azar(i), 0.024f, 0f, 0.12f, H.Pelo, 0.35f); } break;
                case PeloCabeza.Ralo:
                    for (int i = 0; i < 9; i++) { float a = i * 2.4f; V3 b = EnCabeza(new V3(Mate.Sen(a) * 0.8f, 0.45f, Mate.Cos(a) * 0.5f - 0.45f).Normal); Mechon(c, b, new V3(Mate.Sen(a), 0.25f, Mate.Cos(a) - 0.4f), 0.075f, 0.022f, 0.1f, 0.2f, H.Cabeza, 0.7f); } if (r.Lleva("cejas_viejo")) Mechon(c, Coronilla(0f, 0f), new V3(0.4f, 1f, 0f), 0.12f, 0.010f, 0.2f); break;
                case PeloCabeza.Tubos:
                    Casco(c, 0.012f, 0.5f, abajo, 0.7f);
                    for (int f = 0; f < 5; f++) for (int i = -1; i <= 1; i++) { float a = -0.95f + f * 0.50f; V3 d = new V3(i * 0.52f, Mate.Cos(a), Mate.Sen(-a)).Normal; if (f == 0 && i != 0) continue; V3 p = EnCabeza(d) + d * 0.034f; Tinte tc = f % 2 == 0 ? Tinte.De(0xFF7FA8) : Tinte.De(0x6EC5E9); M.Liza(tc, H.Pelo, 0f, 0.2f).En(p).Girada(Q4.DeA(new V3(0, 0, 1), d) * Q4.RZ(Mate.PI * 0.5f)); M.Pesar = q => new Peso(H.Pelo, H.Cabeza, 0.75f); M.Torno(10, 0.022f, -0.058f, 0.032f, -0.058f, 0.032f, 0.058f, 0.022f, 0.058f); M.Peluda(c, H.Pelo, 0.12f).En(p).Girada(Q4.DeA(new V3(0, 0, 1), d) * Q4.RZ(Mate.PI * 0.5f)); M.Pesar = q => new Peso(H.Pelo, H.Cabeza, 0.75f); M.Tubo(8, new V3(0, -0.035f, 0), new V3(0, 0.035f, 0), 0.034f, 0.034f, false); } break;
                case PeloCabeza.Mechas: Melena(c); break;
            }
        }

        /// <summary>Pelo largo: casquete, chasquilla y mechones que cuelgan por los lados y atras con rebote propio.</summary>
        void Melena(Tinte c)
        {
            Rasgos r = R; bool corta = r.Id == "bartender", rena = r.Id == "rena"; if (rena) { for (int i = 0; i < 7; i++) Mechon(c, Coronilla((i - 3) * 0.10f, 0.45f), new V3((i - 3) * 0.16f, 0.55f, 0.85f), 0.15f, 0.042f, 0.55f, 0.3f, H.Pelo, 0.9f); return; }
            if (corta) { Casco(c, 0.012f, 0.5f, new V3(0f, 1f, 0f), 0.3f); for (int i = 0; i < 4; i++) Mechon(c, Coronilla((i - 1.5f) * 0.30f, 0.35f), new V3((i - 1.5f) * 0.35f, 1f, 0.15f), 0.19f, 0.030f, -0.1f, 0.2f); return; }
            bool gorro = ConGorro; Casco(c, gorro ? 0.006f : 0.022f, gorro ? 0.25f : 0.70f, new V3(0f, -1f, -0.2f), 0.9f);
            Tinte c2 = r.Id == "dj" ? Tinte.De(0x26242C) : c;
            for (int i = 0; i < 13; i++)
            {
                float a = Mate.Mezcla(1.22f, Mate.DosPI - 1.22f, i / 12f), x = Mate.Sen(a), z = Mate.Cos(a); V3 b = EnCabeza(new V3(x, 0.15f, z).Normal) + new V3(x, 0f, z) * 0.012f; float l = r.Id == "dj" ? 0.40f : 0.34f;
                Mechon(r.Id == "dj" && i % 2 == 0 ? c : c2, b, new V3(x * 0.42f, -1f, z * 0.42f), l * (0.9f + 0.2f * G.Azar(i)), 0.050f, -0.02f, 0.45f, H.Pelo, 0.75f);
            }
            if (!gorro) for (int i = 0; i < 4; i++) Mechon(i == 1 && r.Id == "dj" ? c : c2, Coronilla(-0.30f + i * 0.17f, 0.62f), new V3(0.95f, 0.15f, 0.40f), 0.13f, 0.030f, 0.30f, 0.3f, H.Cabeza, 0.5f);
        }
    }
}
