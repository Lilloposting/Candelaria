using System;

namespace Cande.Interiores
{
    /// <summary>Líquidos: tubos fríos, neón cian y rosado, botellas que se tambalean contigo, refrigerador celeste, torre de latas y la cortina que viene bajando.</summary>
    public sealed class DecoLiquidos : DecoradoI
    {
        public DecoLiquidos() : base(MedidasInteriores.Liquidos) { }
        protected override void Armar()
        {
            Tinte = 0xf4fbff; ColorClave = 0xdff0ff; FuerzaClave = 0.55f; ColorB = 0xff3a2a; Exposicion = 1.3f;
            M.Densidad = 9f; Piso(-MedX, -MedZ, MedX, MedZ, Pi(0xccd6d6, CapaI.Baldosa, 1f)); Muros(Pi(0x7d9aa2, CapaI.Ladrillo, 0.75f), Pi(0x2c4a58, CapaI.Ladrillo, 0.75f), 1.1f, new[] { null, null, new[] { Hc(2, -1.6f, 1.6f, 0f, 2.75f) }, null }); Cielo(-MedX, -MedZ, MedX, MedZ, Pi(0xa9b2b6, CapaI.Concreto, 0.5f)); M.Densidad = 0f;
            // vigas y tubos fluorescentes a lo largo de los pasillos
            for (int i = 0; i < 4; i++) { float z = -5f + i * 3.4f; M.Caja(-MedX, H - 0.2f, z - 0.08f, MedX, H, z + 0.08f, Pi(0x59666c, CapaI.Metal), 52); }
            float[] px = { -7.7f, -4.6f, -1.5f, 1.5f, 4.6f, 7.7f }; for (int i = 0; i < px.Length; i++) for (int j = 0; j < 3; j++) { float z = -4.6f + j * 4f; if (j == 0 && (i == 0 || i == 5)) continue; Tubo2(px[i], z, 1.5f, i == 3 && j == 1 ? EfectoI.Tubo + 0.7f : i == 1 && j == 2 ? EfectoI.Tubo + 0.2f : 0f); }
            M.Chico(true); for (int s = -1; s <= 1; s += 2) M.Mantel(0f, 0.004f, -MedZ + 2.2f + s * 0.0f + (s + 1) * 1.2f, 17.4f, 0.12f, Pi(0xf2b81c)); M.Chico(false);
            Gondolas(); Fondo(); Caja(); Entrada(); Oferta();
        }
        void Tubo2(float x, float z, float l, float efecto)
        {
            M.Chico(true); M.Caja(x - 0.12f, H - 0.26f, z - l * 0.5f - 0.05f, x + 0.12f, H - 0.21f, z + l * 0.5f + 0.05f, Pi(0xdfe4e6), 63); PintaI q = Pi(0xeaf8ff).Brilla(0.7f, efecto); for (int s = -1; s <= 1; s += 2) M.Barra(new V3(x + s * 0.06f, H - 0.285f, z - l * 0.5f), new V3(x + s * 0.06f, H - 0.285f, z + l * 0.5f), 0.022f, 6, q); for (int s = -1; s <= 1; s += 2) M.Barra(new V3(x, H - 0.22f, z + s * l * 0.4f), new V3(x, H, z + s * l * 0.4f), 0.006f, 4, Negro); M.Chico(false);
            Focos.Add(FocoI.Panel(new V3(x, H - 0.31f, z), new V3(0.11f, 0, 0), new V3(0, 0, l * 0.5f), new V3(0, -1, 0), 0xe6f6ff, 30f)); Bolita(x, H - 0.36f, z, 0xe6f6ff, 0.10f, 0.1f); Reflejo(x, z, 0.12f, l * 0.5f, 0xeaf8ff, 12f);
        }

        // qué va en cada góndola: etiqueta de las botellas y lámina del pasillo
        void Gondolas()
        {
            int k = 0; int[][] que = { new[] { 0, 7 }, new[] { 0, 2 }, new[] { 4, 6 }, new[] { 3, 5 }, new[] { 5, 1 } }; uint[] col = { 0x2f6a38, 0x2f6a38, 0x8a4a1c, 0x6a1522, 0x5a4a8c }; int[] pas = { 0, 0, 1, 2, 4 };
            foreach (CajaInterior c in Todos("gondola"))
            {
                float cx = (c.X0 + c.X1) * 0.5f, l = c.Z1 - c.Z0; PintaI p = Pi(0xd5dadb, CapaI.Metal), rep = Pi(0xe9ecec, CapaI.Metal); M.Densidad = 7f; M.Caja(c.X0, 0f, c.Z0, c.X1, 0.14f, c.Z1, Pi(0x3a444a, CapaI.Metal)); M.Caja(cx - 0.02f, 0.14f, c.Z0, cx + 0.02f, c.Y1, c.Z1, Pi(0xb9c4c8, CapaI.Metal), 11); M.Densidad = 0f; for (int s = 0; s < 2; s++) M.Caja(c.X0 - 0.006f, 0f, s == 0 ? c.Z0 - 0.02f : c.Z1 - 0.01f, c.X1 + 0.006f, c.Y1 + 0.01f, s == 0 ? c.Z0 + 0.01f : c.Z1 + 0.02f, p, 63);
                float[] ys = { 0.14f, 0.66f, 1.14f, 1.56f }; for (int r = 1; r < 4; r++) { M.Caja(c.X0 + 0.02f, ys[r] - 0.03f, c.Z0 + 0.012f, c.X1 - 0.02f, ys[r], c.Z1 - 0.012f, rep, 15); for (int s = 0; s < 2; s++) { float x = s == 0 ? c.X0 + 0.018f : c.X1 - 0.018f; M.Caja(x - 0.004f, ys[r] - 0.045f, c.Z0 + 0.03f, x + 0.004f, ys[r] + 0.012f, c.Z1 - 0.03f, Pi(0xffd23a), s == 0 ? 1 : 2); } }
                for (int s = 0; s < 2; s++) for (int r = 0; r < 4; r++) for (float z = c.Z0 + 0.13f; z < c.Z1 - 0.1f;)
                        {
                            float x = s == 0 ? c.X0 + 0.15f : c.X1 - 0.15f, g = s == 0 ? Q : -Q; if (r == 0) { M.Chico(true); if (z > c.Z1 - 0.3f) { z += 0.2f; M.Chico(false); continue; } CajaLam(x + (s == 0 ? 0.06f : -0.06f), ys[0], z + 0.14f, 0.27f, 0.36f, 0.3f, (k + s) % 2 == 0 ? "caja_vino" : "caja_cerveza", 0xb08a58, 0f); M.Chico(false); z += 0.31f; continue; }
                            if (k == 4 && s == 0 && r < 3) { M.Chico(true); Envase(x, ys[r], z, 0.055f, 0.34f, "vasos", 0xffffff, g); M.Chico(false); z += 0.15f; continue; }
                            if (Az.Prob(0.05f)) { z += 0.15f; continue; } M.Chico(true); int t = que[k][s]; Botella(x + Az.Entre(-0.015f, 0.015f), ys[r], z, r == 3 && Az.Prob(0.4f) ? Az.Entre(0, 8) : t, Az.Entre(0.31f, 0.35f), g + Az.Entre(-0.25f, 0.25f)); M.Chico(false); z += 0.155f;
                        }
                // cabecera con cartel del pasillo
                M.Chico(true); M.En(cx, 0f, c.Z0 - 0.024f); M.Caja(-0.36f, 2.05f, 0f, 0.36f, 2.26f, 0.03f, Pi(col[k]), 63); Lam("pasillo" + pas[k], 0f, 2.055f, -0.006f, 0.70f, 0.2f, 0.25f); M.Barra(new V3(-0.3f, 1.9f, 0.02f), new V3(-0.3f, 2.06f, 0.02f), 0.01f, 4, Acero); M.Barra(new V3(0.3f, 1.9f, 0.02f), new V3(0.3f, 2.06f, 0.02f), 0.01f, 4, Acero); if (k != 2) Lam(k == 1 ? "se_cobra" : k == 3 ? "carnet" : k == 0 ? "loteria" : "no_fiado", 0f, 1.0f, -0.004f, 0.5f); M.Suelta(); M.Chico(false); k++;
            }
            // repisa del muro oeste: vinos caros y cajas
            CajaInterior w = Uno("repisa"); M.Densidad = 0f; M.Caja(w.X0, 0f, w.Z0, w.X1, 0.1f, w.Z1, MaderaO); for (int r = 0; r < 4; r++) M.Caja(w.X0, 0.1f + r * 0.48f, w.Z0, w.X1, 0.14f + r * 0.48f, w.Z1, MaderaO, 63); for (float z = w.Z0; z <= w.Z1 + 0.01f; z += (w.Z1 - w.Z0) / 6f) M.Caja(w.X0, 0.1f, z - 0.02f, w.X1, w.Y1, z + 0.02f, MaderaO, 59); M.Caja(w.X0, w.Y1 - 0.04f, w.Z0, w.X1, w.Y1, w.Z1, MaderaO, 63); M.Chico(true); for (int r = 0; r < 4; r++) for (float z = w.Z0 + 0.14f; z < w.Z1 - 0.1f; z += 0.17f) { if (Az.Prob(0.12f)) continue; Botella(w.X1 - 0.16f, 0.14f + r * 0.48f, z, r < 2 ? 5 : 3, 0.33f, -Q + Az.Entre(-0.2f, 0.2f)); } M.Chico(false);
        }

        void Fondo()
        {
            CajaInterior f = Uno("refrigerador"), g = Uno("congelador"); Refris(f.X0, f.X1, f.Z0, f.Z1, f.Y1, 9, 0x1c2830, 0xc8efff, 1.7f, "fria", (r, a, b, y, z) => { int c = (int)((a + 9f) / 1.44f); for (float x = a + 0.06f; x < b - 0.04f; x += r == 3 ? 0.1f : 0.105f) { if (Az.Prob(0.04f)) continue; if (c < 4) Envase(x, y, z + 0.06f, 0.035f, 0.13f + (r % 2) * 0.05f, "chapa_cerveza", 0xd0d4d8, Az.Entre(-0.5f, 0.5f), 0f, 7); else if (c < 7) Envase(x, y, z + 0.06f, 0.044f, 0.3f, c == 5 ? "bebida_n" : "bebida", c == 5 ? 0xf08a1eu : 0xc8302au, Az.Entre(-0.5f, 0.5f), 0f, 7); else Botella(x, y, z + 0.06f, r % 2 == 0 ? 1 : 6, 0.27f, Az.Entre(-0.3f, 0.3f), false); } });
            // congelador de hielo
            M.Blanda(g.X0, 0.06f, g.Z0, g.X1, g.Y1 - 0.06f, g.Z1, 0.05f, Pi(0xe6eef2, CapaI.Plastico)); M.Caja(g.X0 + 0.06f, g.Y1 - 0.07f, g.Z0 + 0.06f, g.X1 - 0.06f, g.Y1 - 0.05f, g.Z1 - 0.06f, Pi(0x9ad8f0).Brilla(0.35f), 8); M.Caja(g.X0, g.Y1 - 0.06f, g.Z0, g.X1, g.Y1, g.Z0 + 0.06f, Acero, 63); M.Caja(g.X0, g.Y1 - 0.06f, g.Z1 - 0.06f, g.X1, g.Y1, g.Z1, Acero, 63); M.Caja(g.X0, g.Y1 - 0.06f, g.Z0, g.X0 + 0.06f, g.Y1, g.Z1, Acero, 63); M.Caja(g.X1 - 0.06f, g.Y1 - 0.06f, g.Z0, g.X1, g.Y1, g.Z1, Acero, 63); M.Chico(true); M.En((g.X0 + g.X1) * 0.5f, 0f, g.Z0 - 0.004f); SitioI s = LaminasI.De("pasillo6"); M.Cuadro(0f, 0.32f, 0f, 1.7f, 0.42f, La("pasillo6"), s.U0, s.V0, s.U1, s.V1); M.Suelta(); for (int i = 0; i < 5; i++) { M.En(g.X0 + 0.45f + i * 0.58f, g.Y1 - 0.1f, (g.Z0 + g.Z1) * 0.5f, Az.Entre(-0.3f, 0.3f)); Bolsa(0.36f, 0.16f, 0.5f); M.Suelta(); } M.Chico(false); Focos.Add(FocoI.Panel(new V3((g.X0 + g.X1) * 0.5f, g.Y1 + 0.02f, (g.Z0 + g.Z1) * 0.5f), new V3(1.4f, 0, 0), new V3(0, 0, 0.35f), new V3(0, 1, 0), 0x8adcff, 2.2f)); Vapor((g.X0 + g.X1) * 0.5f, g.Y1, g.Z0 + 0.3f, 0.7f, 0.5f, 0.12f, 0xd8f4ff, 4);
            EnMuro("camion", 0, 7f, 2.35f, 1.5f, Pi(0x2a343a)); // puerta de la trastienda
            Pared(1, 2f); M.Caja(-0.5f, 0f, -0.04f, 0.5f, 2.1f, 0f, Pi(0x4a5a62, CapaI.Metal), 31); M.Chico(true); M.Bola(0.38f, 1f, -0.08f, 0.035f, 0.035f, 8, 6, Acero); Letrero("TRASTIENDA", 0f, 1.55f, -0.045f, 0.09f, 0.009f, 0xffe08a); Letrero("NO PASE", 0f, 1.38f, -0.045f, 0.07f, 0.008f, 0xff9080); M.Chico(false); M.Suelta(); for (int i = 0; i < 6; i++) { M.Suelta(); CajaCarton(8.55f, i % 3 * 0.42f, 3.4f + i / 3 * 0.62f, 0.52f, 0.41f, 0.56f, i % 2 == 0 ? 0xc08d54u : 0xa97842u, Az.Entre(-0.1f, 0.1f)); }
        }
        /// <summary>Bolsa de hielo echada.</summary>
        void Bolsa(float w, float h, float d) { SitioI s = LaminasI.De("hielo"); M.Blanda(-w * 0.5f, 0f, -d * 0.5f, w * 0.5f, h, d * 0.5f, h * 0.45f, Pi(0xcfeefa, CapaI.Plastico)); M.Mantel(0f, h + 0.002f, 0f, w * 0.66f, d * 0.74f, La("hielo"), s.U0, s.V0, s.U1, s.V1); }

        void Caja()
        {
            M.Densidad = 8f; int i = 0; foreach (CajaInterior c in Todos("mostrador")) { M.Caja(c.X0, 0f, c.Z0, c.X1, c.Y1 - 0.05f, c.Z1, Pi(0x24506a, CapaI.Tablas, 1f), 51); M.Densidad = 0f; M.Blanda(c.X0 - 0.03f, c.Y1 - 0.05f, c.Z0 - 0.03f, c.X1 + 0.03f, c.Y1, c.Z1 + (i == 0 ? 0.03f : -0.02f), 0.02f, MaderaC); M.Densidad = 8f; i++; } M.Densidad = 0f; CajaInterior m = Uno("mostrador"); M.Chico(true);
            M.En(m.X0 + 1.1f, m.Y1, m.Z0 + 0.32f, 0f); M.Blanda(-0.22f, 0f, -0.16f, 0.22f, 0.14f, 0.18f, 0.02f, Pi(0x2a2c32)); M.Caja(-0.2f, 0.14f, 0.0f, 0.2f, 0.36f, 0.06f, Pi(0x2a2c32), 63); Lam("caja_reg", 0f, 0.16f, -0.004f, 0.36f, 0.19f, 0.45f, EfectoI.Pantalla); M.Suelta();
            M.En(m.X0 + 0.35f, m.Y1, m.Z1 - 0.14f, PI); M.Caja(-0.24f, 0f, -0.02f, 0.24f, 0.36f, 0.1f, Pi(0x1f6a38), 63); Lam("loteria", 0f, 0.01f, -0.026f, 0.45f, 0.34f, 0.2f); M.Suelta(); for (int k = 0; k < 6; k++) { M.En(m.X0 + 1.75f + k % 3 * 0.17f, m.Y1, m.Z1 - 0.2f - k / 3 * 0.2f); Envase(0f, 0f, 0f, 0.05f, 0.14f, "vasos", 0xffffff, k); M.Suelta(); } for (int k = 0; k < 5; k++) Botella(m.X1 - 0.75f + k * 0.13f, m.Y1, m.Z0 + 0.16f, 4 + k % 3, 0.24f, PI, true); M.Chico(false);
            // repisa del dependiente con lo caro y neón
            Pared(2, 5f); for (int r = 0; r < 2; r++) M.Caja(-1.3f, 1.35f + r * 0.5f, -0.24f, 1.3f, 1.39f + r * 0.5f, 0f, MaderaO, 63); M.Chico(true); for (int r = 0; r < 2; r++) for (int b = 0; b < 13; b++) Botella(-1.18f + b * 0.195f, 1.39f + r * 0.5f, -0.13f, (b * 3 + r) % 8, 0.32f, Az.Entre(-0.2f, 0.2f), true); M.Chico(false); Neon("LÍQUIDOS", 0f, 2.52f, -0.05f, 0.42f, 0.022f, 0x4aeaff, 0.1f, 2.7f); M.Suelta(); Focos.Add(FocoI.Panel(new V3(5f, 2.7f, -MedZ + 0.1f), new V3(1.3f, 0, 0), new V3(0, 0.2f, 0), new V3(0, -0.2f, 1), 0x3adcff, 9f)); Halo(5f, 2.72f, -MedZ + 0.3f, 1.6f, 0x3adcff, 0.14f);
            // tele chica con el partido
            M.En(8.6f, 2.35f, -6.6f, Q * 1.5f); M.Chico(true); M.Blanda(-0.36f, 0f, 0f, 0.36f, 0.44f, 0.08f, 0.02f, Negro); Lam("tele", 0f, 0.03f, -0.004f, 0.66f, 0.38f, 0.6f, EfectoI.Pantalla + 0.5f); M.Chico(false); M.Suelta(); EnMuro("oferta_promo", 3, -5.4f, 2.35f, 2.1f, Pi(0xc02a26), 0.35f); EnMuro("cierra_ya", 2, -2.7f, 1.75f, 0.85f); EnMuro("no_fiado", 2, 2.9f, 1.75f, 0.7f); Focos.Add(FocoI.Panel(new V3(-MedX + 0.1f, 2.35f, -5.4f), new V3(0, 0, 1f), new V3(0, 0.5f, 0), new V3(1, 0, 0), 0xffd040, 1.6f));
            // cajones de bebida apilados
            CajaInterior q = Uno("cajones"); for (int a = 0; a < 3; a++) for (int b = 0; b < 3; b++) for (int d = 0; d < 3; d++) { if (d == 2 && a + b > 2) continue; float x = q.X0 + 0.27f + a * 0.53f, z = q.Z0 + 0.24f + b * 0.46f; Cajon(x, d * 0.4f, z, (a + b * 2 + d) % 3 == 0 ? 0xc8302au : (a + b + d) % 3 == 1 ? 0xe2a01cu : 0x2f6ab0u, d == 2 || d == 1 && a + b > 2); }
        }
        void Cajon(float x, float y, float z, uint c, bool llena)
        {
            PintaI q = Pi(c, CapaI.Plastico); const float w = 0.25f, d = 0.21f, h = 0.38f; M.Caja(x - w, y, z - d, x + w, y + 0.05f, z + d, q); for (int s = -1; s <= 1; s += 2) { M.Caja(x - w, y + 0.12f, z + s * d - 0.012f, x + w, y + 0.2f, z + s * d + 0.012f, q, 63); M.Caja(x - w, y + 0.29f, z + s * d - 0.012f, x + w, y + h, z + s * d + 0.012f, q, 63); M.Caja(x + s * w - 0.012f, y + 0.12f, z - d, x + s * w + 0.012f, y + 0.2f, z + d, q, 63); M.Caja(x + s * w - 0.012f, y + 0.29f, z - d, x + s * w + 0.012f, y + h, z + d, q, 63); for (int t = -1; t <= 1; t += 2) M.Caja(x + s * w - 0.02f, y, z + t * d - 0.02f, x + s * w + 0.02f, y + h, z + t * d + 0.02f, q, 51); }
            if (!llena) return; M.Chico(true); for (int i = 0; i < 12; i++) Botella(x - 0.18f + i % 4 * 0.12f, y + 0.05f, z - 0.12f + i / 4 * 0.12f, 1, 0.33f, Az.Entre(0f, 6f), false); M.Chico(false);
        }

        void Entrada()
        {
            // rieles y tambor de la cortina; la hoja que baja es una parte
            float z = -MedZ, w = 1.6f; M.Caja(-w - 0.14f, 0f, z, -w, 2.8f, z + 0.12f, Pi(0x39444c, CapaI.Metal), 63); M.Caja(w, 0f, z, w + 0.14f, 2.8f, z + 0.12f, Pi(0x39444c, CapaI.Metal), 63); M.Blanda(-w - 0.2f, 2.62f, z, w + 0.2f, 3.08f, z + 0.42f, 0.08f, Pi(0x4d5a62, CapaI.Metal)); M.Chico(true); M.En(0f, 0f, z + 0.42f, PI); Letrero("ABIERTO POR AHORA", 0f, 2.78f, -0.012f, 0.13f, 0.012f, 0xffd23a, 0.4f, 2.6f); M.En(1.95f, 2.45f, z + 0.1f); M.Bola(0f, 0f, 0f, 0.09f, 0.09f, 9, 6, Pi(0xffffff).Brilla(1f, EfectoI.Disco)); M.Torno(0f, -0.1f, 0f, 9, Negro, true, 0.1f, 0f, 0.1f, 0.05f, 0f, 0.05f); M.Suelta(); M.Chico(false); Bolita(1.95f, 2.45f, z + 0.35f, 0xffffff, 2.4f, 0.1f, 1);
            ParteI c = Parte("cortina", 0f, 0f, z + 0.06f); c.M.Densidad = 0f; c.M.Pano(new V3(w, 0f, 0f), new V3(w, 2.75f, 0f), new V3(-w, 0f, 0f), 0.35f, Pi(0x9fb0b8, CapaI.Cortina, 1f)); c.M.Pano(new V3(-w, 0f, -0.02f), new V3(-w, 2.75f, -0.02f), new V3(w, 0f, -0.02f), 0.35f, Pi(0x9fb0b8, CapaI.Cortina, 1f)); c.M.Caja(-w, 0f, -0.05f, w, 0.09f, 0.03f, Pi(0xe8b820, CapaI.Metal), 63); Calle(z, 24f, 0x55585a);
            M.Mantel(0f, 0.012f, z + 0.9f, 2.4f, 1f, Pi(0x26343c, CapaI.Alfombra, 2f));
            // torre de latas: pirámide de base 4 x 3
            ZonaInterior t = Zn("torre"); V3 o = t.Centro; int n = 0; for (int f = 0; f < 6; f++) { int a = Math.Max(1, 6 - f), b = f < 3 ? 4 - f : 1; if (f == 5) { a = 1; b = 1; } for (int i = 0; i < a; i++) for (int j = 0; j < b; j++) { MallaI viejo = M; ParteI p = Parte("lata" + n++, o.X + (i - (a - 1) * 0.5f) * 0.165f, f * 0.2f, o.Z + (j - (b - 1) * 0.5f) * 0.165f, Az.Entre(-0.3f, 0.3f)); Lata(p.M); } }
            M.Chico(true); M.En(o.X, 0f, o.Z); M.CajaC(0f, 0f, 0f, 1.15f, 0.004f, 0.8f, Pi(0xffd23a), 8); M.Suelta(); M.Chico(false); Planta(-8.4f, -4.6f, 1.0f, 0x24506a, 3);
        }
        /// <summary>Estrella de OFERTA que gira sobre la repisa del fondo cuando toca.</summary>
        void Oferta() { PuntoInterior o = Pto("oferta"); ParteI p = Parte("oferta", o.Pos.X - 0.6f, 2.55f, o.Pos.Z); MallaI v = p.M; SitioI s = LaminasI.De("oferta"); for (int k = 0; k < 2; k++) { v.En(0f, 0f, 0f, k * PI); v.Cuadro(0f, -0.4f, -0.02f, 0.8f, 0.8f, La("oferta", 0.3f), s.U0, s.V0, s.U1, s.V1); } v.Suelta(); }
        static void Lata(MallaI m)
        {
            SitioI s = LaminasI.De("chapa_cerveza"); PintaI q = new PintaI(0xffffff, s.Capa); const int n = 10; const float r = 0.078f, h = 0.2f; for (int i = 0; i <= n; i++) { V2 d = Mate.Dir(-Mate.DosPI * i / n + Mate.PI); V3 no = new V3(d.X, 0, d.Z); float u = Mate.Mezcla(s.U0, s.U1, i / (float)n); m.Ver(new V3(d.X * r, 0.008f, d.Z * r), no, q, u, s.V0); m.Ver(new V3(d.X * r, h - 0.012f, d.Z * r), no, q, u, s.V1); } for (int i = 0; i < n; i++) { int j = i * 2; m.Tri(j, j + 1, j + 3); m.Tri(j, j + 3, j + 2); } m.Torno(0, 0, 0, n, Acero, true, r, h - 0.012f, r * 0.86f, h, r * 0.8f, h - 0.006f, 0f, h - 0.006f); m.Torno(0, 0, 0, n, Acero, true, 0f, 0.001f, r * 0.8f, 0f, r, 0.008f);
        }
    }
}
