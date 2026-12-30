using System;
using System.Collections.Generic;

namespace Cande.Previa
{
    // Cada rincón de la disco. Las coordenadas salen de MedidasHub.
    public sealed partial class DecoradoHub
    {
        void Barra()
        {
            const float x0 = -11.7f, x1 = -10.8f, z0 = -2.6f, z1 = 5.6f, h = 1.1f; PintaHub teal = Q(0x1F5A60, CapaHub.Madera, 0.8f), osc = Q(0x143A40, CapaHub.Madera, 0.8f), tapa = Q(0x9A6238, CapaHub.Madera, 0.9f);
            m.Caja(x0, 0f, z0, x1 - 0.06f, h - 0.07f, z1, osc, 51); for (float z = z0 + 0.02f; z < z1 - 0.1f; z += 0.205f) m.Blanda(x1 - 0.075f, 0.14f, z, x1 - 0.01f, h - 0.12f, z + 0.165f, 0.018f, teal); m.Caja(x1 - 0.1f, 0f, z0, x1 - 0.02f, 0.13f, z1, Q(Negro), 58);
            m.Caja(-14f, 0f, 5.1f, x0, h - 0.07f, 5.6f, osc, 48); for (float x = -13.9f; x < x0 - 0.05f; x += 0.205f) m.Blanda(x, 0.14f, 5.585f, x + 0.165f, h - 0.12f, 5.63f, 0.018f, teal);
            m.Blanda(x0 - 0.05f, h - 0.07f, z0 - 0.08f, x1 + 0.14f, h, z1 + 0.09f, 0.025f, tapa); m.Blanda(-14f, h - 0.07f, 5.03f, x0 + 0.02f, h, 5.69f, 0.025f, tapa); m.Barra(new V3(x1 + 0.02f, h - 0.1f, z0), new V3(x1 + 0.02f, h - 0.1f, z1), 0.014f, 5, Luz(Ambar, 0.95f, EfectoHub.Fijo));
            m.Barra(new V3(x1 + 0.16f, 0.24f, z0 + 0.1f), new V3(x1 + 0.16f, 0.24f, z1 - 0.1f), 0.024f, 8, Q(Bronce, CapaHub.Metal)); for (int i = 0; i < 5; i++) m.Barra(new V3(x1 - 0.02f, 0.24f, z0 + 0.4f + i * 1.85f), new V3(x1 + 0.16f, 0.24f, z0 + 0.4f + i * 1.85f), 0.018f, 6, Q(Bronce, CapaHub.Metal));
            // repisa: refrigeradores abajo, espejo con luz y tres pisos de botellas
            m.Caja(-14f, 0f, -2.6f, -13.4f, 0.98f, 5.1f, Q(0x1B1A21, CapaHub.Metal), 58); m.Blanda(-14f, 0.98f, -2.64f, -13.32f, 1.04f, 5.1f, 0.015f, tapa); for (int i = 0; i < 5; i++) { float a = -2.45f + i * 1.5f; m.Caja(-13.42f, 0.14f, a, -13.385f, 0.9f, a + 1.36f, Luz(0x9FE4FF, 0.42f), 58); m.Caja(-13.40f, 0.1f, a - 0.04f, -13.365f, 0.14f, a + 1.4f, Q(Metal, CapaHub.Metal)); m.Caja(-13.40f, 0.9f, a - 0.04f, -13.365f, 0.94f, a + 1.4f, Q(Metal, CapaHub.Metal)); m.Caja(-13.40f, 0.14f, a + 0.66f, -13.36f, 0.9f, a + 0.7f, Q(Metal, CapaHub.Metal)); for (int k = 0; k < 12; k++) m.Caja(-13.384f, 0.18f + k / 6 * 0.36f, a + 0.08f + k % 6 * 0.21f, -13.378f, 0.42f + k / 6 * 0.36f, a + 0.17f + k % 6 * 0.21f, Luz(Vidrios[(k * 3 + i) % 7], 0.3f), 58); }
            m.Pano(new V3(-13.93f, 1.04f, -2.6f), new V3(-13.93f, 3.2f, -2.6f), new V3(-13.93f, 1.04f, 5.1f), 0.5f, Luz(0x8A4A14, 0.34f)); PintaHub marco = Q(MaderaOsc, CapaHub.Madera); foreach (float z in new[] { -2.6f, -0.06f, 2.48f, 5.02f }) m.Caja(-14f, 1.04f, z, -13.4f, 3.2f, z + 0.08f, marco); m.Caja(-14f, 3.12f, -2.64f, -13.3f, 3.28f, 5.12f, marco, 63);
            for (int f = 0; f < 3; f++)
            {
                float y = 1.05f + f * 0.62f; if (f > 0) { m.Caja(-13.95f, y - 0.035f, -2.6f, -13.42f, y, 5.1f, Q(0x5A3A26, CapaHub.Madera), 63); m.Barra(new V3(-13.41f, y - 0.018f, -2.55f), new V3(-13.41f, y - 0.018f, 5.05f), 0.011f, 5, Luz(0xFFC765, 1f)); }
                for (int v = 0; v < 2; v++) for (float z = -2.42f + v * 0.06f; z < 4.98f; z += Az(0.115f, 0.165f)) { float r = (z + 2.6f) % 2.54f; if (r < 0.16f || r > 2.46f) continue; if (f == 1 && v == 1 && z > 3.5f && z < 4.1f) continue; BotellaAlAzar(-13.80f + v * 0.2f, y, z); }
            }
            Letrero("1 CHELA 1 KM", -13.86f, 3.62f, 1.2f, -Mate.PI * 0.5f, 0.52f, Ambar, 0.15f, 5.4f, false);
            // sobre la barra: choperas, cosas y vasos
            foreach (float z in new[] { 0.4f, 3.4f }) { m.Blanda(-11.48f, h, z - 0.34f, -11.28f, h + 0.05f, z + 0.34f, 0.012f, Q(Bronce, CapaHub.Metal)); m.Torno(-11.38f, h + 0.05f, z, 10, Q(Bronce, CapaHub.Metal), true, 0.06f, 0f, 0.05f, 0.34f, 0.075f, 0.4f, 0f, 0.44f); for (int i = -1; i <= 1; i++) { V3 a = new V3(-11.36f, h + 0.3f, z + i * 0.09f); m.Barra(a, a + new V3(0.13f, 0f, i * 0.05f), 0.012f, 6, Q(Bronce)); m.Barra(a + new V3(0.13f, 0.02f, i * 0.05f), a + new V3(0.15f, 0.2f, i * 0.06f), 0.02f, 6, Q(i == 0 ? Rojo : i < 0 ? 0x2B5FC4u : 0xF1E7D2u)); } }
            uint[] trago = { 0x9A4A18, 0xF0B030, 0x7A3A14, 0xE8E4D2 }; for (int i = 0; i < 11; i++) { float z = -2.2f + i * 0.7f + Az(-0.15f, 0.15f); if (Math.Abs(z - 0.4f) < 0.42f || Math.Abs(z - 3.4f) < 0.42f) continue; Vaso(-11.02f + Az(-0.06f, 0.06f), h, z, trago[i % 4], Az(0.45f, 0.85f)); }
            m.Torno(-11.3f, h, -1.6f, 12, Q(0xB9C2C9, CapaHub.Metal), true, 0f, 0f, 0.11f, 0f, 0.15f, 0.2f, 0.14f, 0.2f, 0.11f, 0.14f); for (int i = 0; i < 7; i++) { float a = i * 0.9f; m.Blanda(-11.3f + Mate.Cos(a) * 0.07f - 0.03f, h + 0.14f, -1.6f + Mate.Sen(a) * 0.07f - 0.03f, -11.3f + Mate.Cos(a) * 0.07f + 0.03f, h + 0.2f, -1.6f + Mate.Sen(a) * 0.07f + 0.03f, 0.01f, Q(0xDDF2F6)); }
            m.Blanda(-11.55f, h, 1.75f, -11.25f, h + 0.02f, 2.15f, 0.008f, Q(0x2A2730, CapaHub.Cuero)); for (int i = 0; i < 6; i++) Vaso(-11.48f + i % 2 * 0.09f, h + 0.02f, 1.82f + i / 2 * 0.1f, 0xBFD6DE, 0.05f);
            foreach (float z in new[] { -1.7f, 0f, 1.7f, 3.4f, 5f }) Piso_(-10.28f, z); foreach (float z in new[] { -1.4f, 0.6f, 2.6f, 4.6f }) Lampara(-11.25f, 2.55f, z, 0xE9A03A);
            Cuadro("promo", -13.97f, 1.95f, 7.2f, 0.78f, 1.04f, -Mate.PI * 0.5f, 0x17151C); Cuadro("dj", -13.97f, 1.95f, 8.2f, 0.78f, 1.04f, -Mate.PI * 0.5f, 0x17151C, 0.03f);
        }
        void Piso_(float x, float z) { m.Torno(x, 0f, z, 12, Q(Metal, CapaHub.Metal), true, 0.17f, 0f, 0.16f, 0.02f, 0.03f, 0.05f, 0.024f, 0.66f); m.Torno(x, 0.66f, z, 14, Q(0x7B2436, CapaHub.Cuero), true, 0.12f, 0f, 0.165f, 0.025f, 0.165f, 0.07f, 0.14f, 0.09f, 0f, 0.095f); List<V3> a = new List<V3>(); for (int i = 0; i < 12; i++) { V2 d = Mate.Dir(i * Mate.DosPI / 12) * 0.13f; a.Add(new V3(x + d.X, 0.26f, z + d.Z)); } m.Tubo(a, 0.011f, 5, Q(Metal, CapaHub.Metal), true); }
        void Lampara(float x, float y, float z, uint c) { m.Barra(new V3(x, y + 0.2f, z), new V3(x, Al, z), 0.008f, 4, Q(0x0C0B10)); m.Torno(x, y, z, 12, Q(0x2B2A33), true, 0.19f, 0f, 0.15f, 0.09f, 0.05f, 0.17f, 0.03f, 0.22f, 0f, 0.22f); m.Torno(x, y, z, 12, Luz(c, 0.7f), true, 0f, 0.03f, 0.13f, 0.03f, 0.185f, 0.0f); m.Bola(x, y + 0.02f, z, 0.05f, 0.05f, 8, 6, Luz(0xFFE2B0, 1f)); }

        void Dj()
        {
            const float t = MedidasHub.TarimaAlto; m.Caja(-3.7f, 0f, 6.2f, 3.7f, t, 9f, Q(0x1B1922, CapaHub.Madera, 0.7f), Q(0x2A2631, CapaHub.Madera, 0.7f)); m.Barra(new V3(-3.7f, t - 0.04f, 6.18f), new V3(3.7f, t - 0.04f, 6.18f), 0.02f, 6, Luz(Rosa, 1f, EfectoHub.Tira)); m.Barra(new V3(-3.7f, 0.05f, 6.18f), new V3(3.7f, 0.05f, 6.18f), 0.014f, 6, Luz(Cian, 0.9f, EfectoHub.Tira + 0.5f)); for (int i = 0; i < 9; i++) m.Caja(-3.55f + i * 0.79f, 0.12f, 6.185f, -2.8f + i * 0.79f, t - 0.1f, 6.2f, Q(0x24212B, CapaHub.Metal), 59);
            // mesa con frente de rombos de luz
            m.Caja(-1.7f, t, 7f, 1.7f, 1.5f, 7.75f, Q(0x121016), 51); m.Blanda(-1.78f, 1.48f, 6.94f, 1.78f, 1.55f, 7.8f, 0.02f, Q(0x2A2730, CapaHub.Metal)); for (int i = 0; i < 10; i++) for (int j = 0; j < 3; j++) { float x = -1.53f + i * 0.34f, y = 0.68f + j * 0.29f; V3 a = new V3(x, y - 0.125f, 6.985f), b = new V3(x - 0.15f, y, 6.985f), c = new V3(x, y + 0.125f, 6.985f), d = new V3(x + 0.15f, y, 6.985f); m.Cara(a, b, c, d, Luz(i % 2 == 0 ? Rosa : Violeta, 0.62f, EfectoHub.Ampolleta + (i * 0.09f + j * 0.21f) % 0.99f)); }
            foreach (V3 v in Vinilos) { m.Blanda(v.X - 0.27f, 1.55f, v.Z - 0.24f, v.X + 0.27f, 1.57f, v.Z + 0.24f, 0.008f, Q(0x3A3742, CapaHub.Metal)); m.Barra(new V3(v.X + 0.21f, 1.6f, v.Z + 0.17f), new V3(v.X + 0.1f, 1.6f, v.Z - 0.06f), 0.008f, 5, Q(0xD8D5DE)); m.Torno(v.X + 0.21f, 1.57f, v.Z + 0.17f, 8, Q(Metal), true, 0.035f, 0f, 0.03f, 0.04f, 0f, 0.045f); }
            m.Blanda(-0.42f, 1.55f, 7.1f, 0.42f, 1.62f, 7.58f, 0.012f, Q(0x1B1922, CapaHub.Metal)); for (int i = 0; i < 12; i++) { m.Torno(-0.33f + i % 6 * 0.13f, 1.62f, 7.42f + i / 6 * 0.09f, 6, Q(i % 3 == 0 ? Ambar : 0xB9B4C2u), true, 0.018f, 0f, 0.015f, 0.022f, 0f, 0.023f); } for (int i = 0; i < 6; i++) { m.Caja(-0.34f + i * 0.13f, 1.62f, 7.16f, -0.32f + i * 0.13f, 1.622f, 7.36f, Q(0x050508), 8); m.Caja(-0.352f + i * 0.13f, 1.622f, 7.2f + i % 3 * 0.05f, -0.308f + i * 0.13f, 1.64f, 7.225f + i % 3 * 0.05f, Q(0xF1E7D2)); m.Caja(-0.345f + i * 0.13f, 1.621f, 7.385f, -0.315f + i * 0.13f, 1.626f, 7.4f, Luz(i % 2 == 0 ? Verde : Rosa, 1f, EfectoHub.Ampolleta + i * 0.16f), 63); }
            // pantalla gigante con marco
            m.Blanda(-2.25f, 0.95f, 8.80f, 2.25f, 2.86f, 8.95f, 0.03f, Q(Negro, CapaHub.Metal)); m.CaraUv(new V3(-2.17f, 1.03f, 8.79f), new V3(-2.17f, 2.78f, 8.79f), new V3(2.17f, 2.78f, 8.79f), new V3(2.17f, 1.03f, 8.79f), Luz(0xFFFFFF, 1f, EfectoHub.Pantalla));
            Letrero("CANDELARIA", 0f, 3.62f, 8.84f, 0f, 0.92f, Rosa, 0f, 7.6f, false); for (int i = 0; i < 2; i++) m.Barra(new V3(-3.9f, 3.5f - i * 0.02f + i * 1.24f, 8.9f), new V3(3.9f, 3.5f - i * 0.02f + i * 1.24f, 8.9f), 0.016f, 6, Luz(Violeta, 0.9f, EfectoHub.Neon + 0.5f));
            // parlantes: dos cajones por lado con sus conos
            foreach (float s in new[] { -1f, 1f }) { float c = s * 2.95f; m.Blanda(c - 0.65f, t, 7.72f, c + 0.65f, 1.85f, 9f, 0.035f, Q(0x1C1A22, CapaHub.Cuero)); m.Blanda(c - 0.65f, 1.87f, 7.72f, c + 0.65f, 3.1f, 9f, 0.035f, Q(0x1C1A22, CapaHub.Cuero)); Cono(c, 1.17f, 7.71f, 0.5f); Cono(c, 2.28f, 7.71f, 0.33f); Cono(c - 0.34f, 2.84f, 7.71f, 0.13f); Cono(c + 0.34f, 2.84f, 7.71f, 0.13f); }
        }
        void Cono(float x, float y, float z, float r) { m.Eje(x, y, z, new V3(0, 0, -1)); m.Torno(0, 0, 0, 18, Q(0x4A4754, CapaHub.Metal), true, r, 0f, r, 0.03f, r * 0.9f, 0.035f); PintaHub q = Q(0x2E2B36); q.Efecto = EfectoHub.Golpe; m.Torno(0, 0, 0, 18, q, true, r * 0.9f, 0.035f, r * 0.8f, 0.045f, r * 0.72f, 0.03f, r * 0.34f, -0.04f); q = Q(0x7A7786); q.Efecto = EfectoHub.Golpe; m.Torno(0, 0, 0, 14, q, true, r * 0.34f, -0.04f, r * 0.26f, 0.0f, 0f, 0.03f); m.Suelta(); }

        void Vip()
        {
            const float h = MedidasHub.VipAlto; m.Caja(7.6f, 0f, -9f, 14f, h, -4.6f, Q(0x2A1A24, CapaHub.Madera), 33); m.Pano(new V3(7.6f, h, -9f), new V3(7.6f, h, -4.6f), new V3(14f, h, -9f), 0.4f, Q(0x5A1838, CapaHub.Tela, 1.5f)); m.Caja(7.58f, h - 0.05f, -4.62f, 14f, h + 0.015f, -4.56f, Q(Bronce, CapaHub.Metal), 63); m.Caja(7.56f, h - 0.05f, -9f, 7.62f, h + 0.015f, -4.56f, Q(Bronce, CapaHub.Metal), 63); m.Barra(new V3(7.6f, 0.06f, -4.55f), new V3(14f, 0.06f, -4.55f), 0.014f, 5, Luz(Rosa, 1f, EfectoHub.Tira)); m.Barra(new V3(7.55f, 0.06f, -9f), new V3(7.55f, 0.06f, -4.6f), 0.014f, 5, Luz(Rosa, 1f, EfectoHub.Tira));
            for (int i = 0; i <= 4; i++) m.Barra(new V3(7.6f, h, -4.62f - i * 1.08f), new V3(7.6f, 1.26f, -4.62f - i * 1.08f), 0.026f, 8, Q(Bronce, CapaHub.Metal)); m.Barra(new V3(7.6f, 1.27f, -4.6f), new V3(7.6f, 1.27f, -9f), 0.034f, 8, Q(Bronce, CapaHub.Metal)); for (int i = 0; i < 4; i++) m.Caja(7.59f, 0.42f, -5.62f - i * 1.08f, 7.61f, 1.18f, -4.7f - i * 1.08f, Luz(0x3A1630, 0.12f), 3);
            float[] po = { 7.72f, 9.55f, 11.65f, 13.85f }; foreach (float x in po) { m.Torno(x, h, -4.6f, 12, Q(Bronce, CapaHub.Metal), true, 0.15f, 0f, 0.14f, 0.025f, 0.03f, 0.05f, 0.026f, 0.84f, 0.05f, 0.87f, 0.055f, 0.92f, 0.03f, 0.96f, 0f, 0.965f); }
            for (int i = 0; i < 4; i += 2) { List<V3> p = new List<V3>(); for (int k = 0; k <= 12; k++) { float t = k / 12f; p.Add(new V3(Mate.Mezcla(po[i], po[i + 1], t), h + 0.84f - 0.26f * 4f * t * (1f - t), -4.6f)); } m.Tubo(p, 0.032f, 8, Q(0xA01C3A, CapaHub.Tela, 3f)); }
            Sofa(8.4f, -9f, 12.8f, -8.05f, h, 0); Sofa(13.05f, -8.4f, 14f, -5.4f, h, 1);
            // mesa de vidrio con balde y botellas
            m.Blanda(9.9f, 0.8f, -7.2f, 11.5f, 0.85f, -6.3f, 0.015f, Q(0x2F3A44, CapaHub.Metal)); foreach (float x in new[] { 10.05f, 11.35f }) foreach (float z in new[] { -7.05f, -6.45f }) m.Barra(new V3(x, h, z), new V3(x, 0.8f, z), 0.024f, 6, Q(Bronce, CapaHub.Metal)); m.Barra(new V3(9.95f, 0.79f, -6.29f), new V3(11.45f, 0.79f, -6.29f), 0.01f, 5, Luz(Violeta, 1f));
            m.Torno(10.7f, 0.85f, -6.78f, 14, Q(0xCBD3D9, CapaHub.Metal), true, 0f, 0f, 0.13f, 0f, 0.17f, 0.24f, 0.18f, 0.25f, 0.16f, 0.25f, 0.13f, 0.16f); m.Torno(10.7f, 0.85f, -6.78f, 14, Luz(0xCDEFF7, 0.15f), true, 0.15f, 0.2f, 0f, 0.22f); Botella(10.68f, 0.93f, -6.8f, 0x2E7D46, 0xFDB43A, 1, 0.2f); Botella(10.77f, 0.92f, -6.72f, 0xD8EEF2, 0xD6423B, 0, 0.2f); Botella(11.1f, 0.85f, -6.95f, 0x7A4316, 0xF1E7D2, 2, 0.1f); for (int i = 0; i < 6; i++) Vaso(10.15f + i % 3 * 0.42f, 0.85f, -6.45f - i / 3 * 0.6f, i % 2 == 0 ? 0x9A4A18u : 0xF0B030u, 0.6f);
            // tele, cortinas y letrero
            m.Blanda(13.93f, 1.6f, -7.45f, 14f, 2.6f, -5.75f, 0.02f, Q(Negro)); Lamina(m, "abeja", 13.93f, 2.1f, -6.6f, 1.6f, 0.9f, Mate.PI * 0.5f, 0f, false, 0.8f); foreach (float x in new[] { 8.25f, 12.35f }) for (int i = 0; i < 9; i++) m.Torno(x + i * 0.155f - 0.6f, h, -8.94f, 7, Q(i % 2 == 0 ? 0x7A1C40u : 0x651634u, CapaHub.Tela, 1.4f), true, 0.085f, 0f, 0.075f, 1.2f, 0.09f, 4.4f); m.Barra(new V3(7.6f, 4.72f, -8.92f), new V3(13.9f, 4.72f, -8.92f), 0.03f, 8, Q(Bronce, CapaHub.Metal));
            Letrero("VIP", 10.6f, 2f, -8.9f, Mate.PI, 0.72f, Ambar, 0.6f, 2.4f); m.Torno(13.6f, h, -8.72f, 10, Q(0x3A3742), true, 0.16f, 0f, 0.2f, 0.45f, 0.16f, 0.45f, 0f, 0.4f); for (int i = 0; i < 13; i++) { float a = i * 2.4f; Hoja_(new V3(13.6f, h + 0.4f, -8.72f), new V3(Math.Min(13.95f, 13.6f + Mate.Cos(a) * Az(0.2f, 0.55f)), h + 0.4f + Az(0.7f, 1.6f), Math.Max(-8.9f, -8.72f + Mate.Sen(a) * Az(0.2f, 0.5f))), 0.09f, 0x2F6B45); }
        }
        void Sofa(float x0, float z0, float x1, float z1, float y, int lado)
        {
            PintaHub q = Q(0x9C1F4E, CapaHub.Cuero, 1.3f), b = Q(0x7C1740, CapaHub.Cuero, 1.3f); m.Caja(x0, y, z0, x1, y + 0.12f, z1, Q(Negro)); float asiento = y + 0.42f, alto = MedidasHub.VipAlto + 0.62f; int n = lado == 0 ? 5 : 3;
            for (int i = 0; i < n; i++) if (lado == 0) { float w = (x1 - x0 - 0.36f) / n, a = x0 + 0.18f + w * i; m.Blanda(a + 0.01f, y + 0.12f, z0 + 0.2f, a + w - 0.01f, asiento, z1, 0.06f, q); m.Blanda(a + 0.01f, asiento - 0.06f, z0, a + w - 0.01f, alto + 0.12f, z0 + 0.26f, 0.07f, b); } else { float w = (z1 - z0 - 0.36f) / n, a = z0 + 0.18f + w * i; m.Blanda(x0, y + 0.12f, a + 0.01f, x1 - 0.2f, asiento, a + w - 0.01f, 0.06f, q); m.Blanda(x1 - 0.26f, asiento - 0.06f, a + 0.01f, x1, alto + 0.12f, a + w - 0.01f, 0.07f, b); }
            if (lado == 0) { m.Blanda(x0, y + 0.1f, z0, x0 + 0.18f, asiento + 0.14f, z1, 0.06f, b); m.Blanda(x1 - 0.18f, y + 0.1f, z0, x1, asiento + 0.14f, z1, 0.06f, b); } else { m.Blanda(x0, y + 0.1f, z0, x1, asiento + 0.14f, z0 + 0.18f, 0.06f, b); m.Blanda(x0, y + 0.1f, z1 - 0.18f, x1, asiento + 0.14f, z1, 0.06f, b); }
        }

        void Casilleros()
        {
            const float x0 = 5.6f, x1 = 13.2f, z = 8.35f, h = 2.2f; m.Caja(x0, 0f, z + 0.03f, x1, h, 9f, Q(0x1E3E44, CapaHub.Metal), 27); m.Blanda(x0 - 0.02f, h - 0.02f, z - 0.02f, x1 + 0.02f, h + 0.03f, 9f, 0.012f, Q(0x16282C, CapaHub.Metal)); uint[] k = { 0x2F7A7E, 0x2F7A7E, 0xC25A3A, 0x2F7A7E, 0xD9A441, 0x2F7A7E, 0x2F7A7E, 0x7B4FA0 };
            for (int f = 0; f < 2; f++) for (int i = 0; i < 13; i++)
                {
                    float w = (x1 - x0) / 13f, a = x0 + i * w + 0.012f, b = a + w - 0.024f, y = 0.09f + f * 1.055f, t = y + 1.03f; uint c = k[(i * 5 + f * 3) % 8]; m.Blanda(a, y, z - 0.005f, b, t, z + 0.05f, 0.012f, Q(c, CapaHub.Metal)); for (int r = 0; r < 4; r++) m.Caja(a + 0.14f, t - 0.14f - r * 0.05f, z - 0.012f, b - 0.14f, t - 0.12f - r * 0.05f, z - 0.004f, Q(PintaHub.Mezcla(c, 0u, 0.55f)), 28);
                    m.Blanda(b - 0.085f, y + 0.44f, z - 0.035f, b - 0.045f, y + 0.6f, z, 0.012f, Q(0xC9C6D0, CapaHub.Metal)); m.Caja(a + 0.18f, t - 0.42f, z - 0.01f, b - 0.18f, t - 0.32f, z - 0.004f, Q(0xE9E1D0), 28); LetrasHub.Neon(m, (f * 13 + i + 1).ToString(), (a + b) * 0.5f, t - 0.405f, z - 0.014f, 0.07f, 0.005f, Q(Negro));
                }
            Letrero("RECUERDOS", 9.4f, 2.78f, 8.86f, 0f, 0.44f, Cian, 0.25f, 3.6f, false);
            for (int i = 0; i < 4; i++) m.Blanda(7.6f, 0.38f, 6.1f + i * 0.128f, 11.2f, 0.45f, 6.21f + i * 0.128f, 0.015f, Q(Madera, CapaHub.Madera)); foreach (float x in new[] { 7.95f, 9.4f, 10.85f }) { m.Caja(x - 0.04f, 0f, 6.16f, x + 0.04f, 0.38f, 6.22f, Q(Negro, CapaHub.Metal)); m.Caja(x - 0.04f, 0f, 6.48f, x + 0.04f, 0.38f, 6.54f, Q(Negro, CapaHub.Metal)); m.Caja(x - 0.03f, 0.3f, 6.16f, x + 0.03f, 0.37f, 6.54f, Q(Negro, CapaHub.Metal)); }
            // muro de fotos: tablero, placa, ampolletas y focos
            m.Caja(Mx - 0.06f, 0.42f, -3.75f, Mx, 3.42f, 5.75f, Q(0x4C301F, CapaHub.Madera, 0.8f), 61); foreach (float zz in new[] { -3.75f, 5.68f }) m.Caja(Mx - 0.1f, 0.38f, zz, Mx, 3.46f, zz + 0.07f, Q(0x2A1B14, CapaHub.Madera), 61); foreach (float y in new[] { 0.38f, 3.39f }) m.Caja(Mx - 0.1f, y, -3.75f, Mx, y + 0.07f, 5.75f, Q(0x2A1B14, CapaHub.Madera), 61);
            Lamina(m, "placa", Mx - 0.09f, 3.68f, 1.08f, 1.9f, 0.5f, Mate.PI * 0.5f, 0f, false, 0.12f); { List<V3> p = new List<V3>(); for (int i = 0; i <= 24; i++) { float t = i / 24f, s = (t * 4f) % 1f; V3 q = new V3(Mx - 0.16f, 3.95f - 0.16f * 4f * s * (1f - s), 5.7f - t * 9.4f); p.Add(q); if (i % 2 == 1) m.Bola(q.X, q.Y - 0.05f, q.Z, 0.038f, 0.05f, 7, 5, Luz(0xFFD58A, 1f, EfectoHub.Ampolleta + i * 0.041f)); } m.Tubo(p, 0.008f, 4, Q(0x0C0B10)); }
        }

        void Guardarropia()
        {
            const float x0 = -12.8f, x1 = -5.2f, z = -6.7f, a = -11.5f, b = -6.5f; PintaHub muro = Q(0x5A2F45, CapaHub.Ladrillo, 0.5f), mad = Q(Madera, CapaHub.Madera, 0.8f);
            m.Pano(new V3(x1, 0f, z), new V3(x1, Al, z), new V3(b, 0f, z), 0.5f, muro); m.Pano(new V3(a, 0f, z), new V3(a, Al, z), new V3(x0, 0f, z), 0.5f, muro); m.Pano(new V3(b, 2.55f, z), new V3(b, Al, z), new V3(a, 2.55f, z), 0.5f, muro); m.Pano(new V3(b, 0f, z), new V3(b, 1.02f, z), new V3(a, 0f, z), 0.5f, Q(MaderaOsc, CapaHub.Madera, 0.7f)); m.Pano(new V3(x1, 0f, -9f), new V3(x1, Al, -9f), new V3(x1, 0f, z), 0.5f, muro); m.Pano(new V3(x0, 0f, z), new V3(x0, Al, z), new V3(x0, 0f, -9f), 0.5f, muro);
            m.Blanda(a - 0.1f, 1f, z - 0.42f, b + 0.1f, 1.07f, z + 0.2f, 0.02f, mad); m.Caja(a - 0.09f, 1.07f, z - 0.02f, a, 2.6f, z + 0.05f, mad); m.Caja(b, 1.07f, z - 0.02f, b + 0.09f, 2.6f, z + 0.05f, mad); m.Caja(a - 0.09f, 2.52f, z - 0.02f, b + 0.09f, 2.62f, z + 0.05f, mad, 63);
            // adentro
            m.Pano(new V3(b, 1f, -8.85f), new V3(b, 2.7f, -8.85f), new V3(a, 1f, -8.85f), 0.6f, Q(0x3A2A3A)); m.Cara(new V3(b, 1f, z), new V3(b, 2.7f, z), new V3(b, 2.7f, -8.85f), new V3(b, 1f, -8.85f), Q(0x3A2A3A)); m.Cara(new V3(a, 1f, -8.85f), new V3(a, 2.7f, -8.85f), new V3(a, 2.7f, z), new V3(a, 1f, z), Q(0x3A2A3A)); m.Cara(new V3(a, 2.7f, z), new V3(a, 2.7f, -8.85f), new V3(b, 2.7f, -8.85f), new V3(b, 2.7f, z), Q(0x241A26)); m.Cara(new V3(a, 1f, -8.85f), new V3(a, 1f, z), new V3(b, 1f, z), new V3(b, 1f, -8.85f), Q(0x241A26));
            m.Barra(new V3(a, 2.3f, -7.9f), new V3(b, 2.3f, -7.9f), 0.022f, 7, Q(Metal, CapaHub.Metal)); uint[] ropa = { 0x2B5FC4, 0x17151C, 0xD6423B, 0x7A9E6B, 0xF1E7D2, 0x6A4028, 0x6A4C9C, 0xE58A3C, 0x2A9D8F, 0x46536B, 0xD6459B, 0x3A3D46 };
            for (int i = 0; i < 24; i++) { float x = a + 0.2f + i * 0.2f; uint c = ropa[(i * 7) % 12]; float l = Az(0.72f, 1.05f), g = Az(0.05f, 0.08f); PintaHub q = Q(c, CapaHub.Tela, 1.8f); m.Barra(new V3(x, 2.3f, -7.9f), new V3(x, 2.21f, -7.9f), 0.006f, 4, Q(Metal)); m.Blanda(x - g, 2.2f - l, -8.16f, x + g, 2.2f, -7.62f, 0.05f, q); m.Blanda(x - g * 0.8f, 2.12f - l * 0.62f, -7.66f, x + g * 0.8f, 2.17f, -7.5f, 0.04f, q.Por(0.86f)); }
            m.Barra(new V3(a, 2.66f, z - 0.08f), new V3(b, 2.66f, z - 0.08f), 0.02f, 6, Luz(0xFFD9A0, 1f)); Letrero("GUARDARROPÍA", -9f, 2.98f, z + 0.05f, Mate.PI, 0.42f, Verde, 0.45f, 4.6f);
            // sobre el mesón: timbre, talonario, la maleta de Pepo con su jockey
            m.Torno(-7.1f, 1.07f, z - 0.08f, 12, Q(Bronce, CapaHub.Metal), true, 0.07f, 0f, 0.065f, 0.03f, 0.03f, 0.06f, 0.012f, 0.075f, 0f, 0.09f); m.Blanda(-8.1f, 1.07f, z - 0.2f, -7.8f, 1.1f, z + 0.02f, 0.006f, Q(0xF27CA6)); m.Blanda(-11.2f, 1.07f, z - 0.38f, -10.55f, 1.49f, z - 0.12f, 0.05f, Q(0xB3202C, CapaHub.Cuero)); m.Barra(new V3(-10.98f, 1.52f, z - 0.25f), new V3(-10.77f, 1.52f, z - 0.25f), 0.014f, 5, Q(Negro)); m.Bola(-10.4f, 1.07f, z - 0.1f, 0.12f, 0.12f, 12, 8, Q(Rojo, CapaHub.Tela), true, 0.5f, 1f); m.Blanda(-10.46f, 1.075f, z - 0.02f, -10.34f, 1.09f, z + 0.14f, 0.006f, Q(Rojo));
        }

        void Juegos()
        {
            // beerpong
            const float x0 = -8.7f, x1 = -7.7f, z0 = -3.2f, z1 = -0.6f, y = 0.78f; m.Blanda(x0, y - 0.05f, z0, x1, y, z1, 0.015f, Q(0x1F5FA8)); PintaHub b = Q(0xF4F1EA); m.Caja(x0 + 0.02f, y, z0 + 0.02f, x0 + 0.06f, y + 0.003f, z1 - 0.02f, b, 8); m.Caja(x1 - 0.06f, y, z0 + 0.02f, x1 - 0.02f, y + 0.003f, z1 - 0.02f, b, 8); m.Caja(x0 + 0.06f, y, z0 + 0.02f, x1 - 0.06f, y + 0.003f, z0 + 0.06f, b, 8); m.Caja(x0 + 0.06f, y, z1 - 0.06f, x1 - 0.06f, y + 0.003f, z1 - 0.02f, b, 8); m.Caja(-8.215f, y, z0 + 0.06f, -8.185f, y + 0.003f, z1 - 0.06f, b, 8); foreach (float x in new[] { x0 + 0.08f, x1 - 0.08f }) foreach (float z in new[] { z0 + 0.12f, z1 - 0.12f }) m.Barra(new V3(x, 0f, z), new V3(x, y - 0.04f, z), 0.024f, 6, Q(Metal, CapaHub.Metal));
            for (int l = 0; l < 2; l++) for (int f = 0; f < 3; f++) for (int i = 0; i <= f; i++) if (l == 0 || f != 1 || i != 0) VasoRojo(-8.2f + (i - f * 0.5f) * 0.1f, y, l == 0 ? z0 + 0.42f - f * 0.09f : z1 - 0.42f + f * 0.09f); m.Bola(-8.05f, y + 0.02f, -1.7f, 0.02f, 0.02f, 8, 6, Q(0xFFFFFF)); m.Bola(-8.4f, 0.02f, -0.35f, 0.02f, 0.02f, 8, 6, Q(0xFFFFFF)); Lampara(-8.2f, 2.35f, -1.9f, 0xF4F1EA); m.Caja(-8.62f, 0f, -2.05f, -8.32f, 0.28f, -1.75f, Q(0x8A5A34, CapaHub.Madera)); for (int i = 0; i < 6; i++) Botella(-8.55f + i % 2 * 0.14f, 0.12f, -2f + i / 2 * 0.08f, 0x7A4316, 0xFDB43A, 3, 0.05f);
            // máquina de combos
            m.Blanda(-8.6f, 0f, 8.2f, -7.5f, 1.05f, 9f, 0.04f, Q(0xB3202C, CapaHub.Metal)); m.Blanda(-8.6f, 1.05f, 8.5f, -7.5f, 2.05f, 9f, 0.03f, Q(0x8C1824, CapaHub.Metal)); m.Blanda(-8.6f, 2.03f, 7.8f, -7.5f, 2.3f, 9f, 0.03f, Q(0x24212B, CapaHub.Metal)); m.Caja(-8.52f, 1.25f, 8.485f, -7.58f, 1.98f, 8.5f, Q(0x101018), 16); LetrasHub.Neon(m, "089", -8.05f, 1.5f, 8.47f, 0.28f, 0.018f, Luz(0xFF4A3A, 1f, EfectoHub.Ampolleta + 0.1f)); LetrasHub.Neon(m, "RECORD: PEPO 100M", -8.05f, 1.32f, 8.475f, 0.06f, 0.005f, Luz(Ambar, 1f), 0.8f);
            m.Caja(-8.55f, 2.06f, 7.785f, -7.55f, 2.27f, 7.8f, Luz(0xFFD24F, 0.8f), 16); LetrasHub.Neon(m, "COMBOS", -8.05f, 2.1f, 7.775f, 0.13f, 0.014f, Q(Rojo)); m.Caja(-8.15f, 0.6f, 8.185f, -7.95f, 0.82f, 8.2f, Q(0x3A3742, CapaHub.Metal), 16); m.Caja(-8.06f, 0.66f, 8.18f, -8.04f, 0.76f, 8.186f, Luz(Ambar, 1f, EfectoHub.Ampolleta), 16); for (int i = 0; i < 3; i++) m.Astro(-8.4f + i * 0.35f, 0.3f, 8.19f, 0.1f, Q(0xFFD24F));
            // reja de práctica
            PintaHub r = Q(0x2A3A34, CapaHub.Metal); m.Caja(-12.9f, 0f, 8.62f, -12.78f, 2.3f, 9f, r); m.Caja(-10.82f, 0f, 8.62f, -10.7f, 2.3f, 9f, r); foreach (float yy in new[] { 0.12f, 1.05f, 2.08f }) m.Caja(-12.78f, yy, 8.72f, -10.82f, yy + 0.07f, 8.8f, r, 63); for (int i = 0; i < 15; i++) { float x = -12.68f + i * 0.127f; m.Barra(new V3(x, 0.14f, 8.76f), new V3(x, 2.22f, 8.76f), 0.014f, 6, r); m.Torno(x, 2.2f, 8.76f, 6, Q(Bronce, CapaHub.Metal), false, 0.026f, 0f, 0f, 0.12f); }
            m.Blanda(-12f, 0.92f, 8.6f, -11.6f, 1.36f, 8.74f, 0.03f, Q(Bronce, CapaHub.Metal)); m.Eje(-11.8f, 1.16f, 8.6f, new V3(0, 0, -1)); m.Torno(0, 0, 0, 20, Luz(Verde, 0.8f, EfectoHub.Ampolleta + 0.3f), true, 0.15f, 0.004f, 0.12f, 0.006f); m.Torno(0, 0, 0, 14, Q(Negro), true, 0.045f, 0.003f, 0.04f, 0.02f, 0f, 0.022f); m.Suelta(); m.Caja(-11.81f, 1.0f, 8.585f, -11.79f, 1.1f, 8.6f, Q(Negro), 16); Letrero("PRACTICA LA REJA", -11.8f, 2.62f, 8.9f, 0f, 0.2f, Verde, 0.85f, 2f, false);
            Bano();
        }
        void Bano()
        {
            // nicho del baño, al lado de la puerta: la hoja mira al norte
            const float x0 = 4.3f, x1 = 7.1f, z = -6.9f, c = 5.7f; PintaHub muro = Q(0x2C4A63, CapaHub.Baldosa, 1.6f), alto = Q(0x2B3547, CapaHub.Ladrillo, 0.5f); foreach (bool ar in new[] { false, true })
            { float y0 = ar ? 2.3f : 0f, y1 = ar ? Al : 2.3f; PintaHub q = ar ? alto : muro; m.Pano(new V3(x1, y0, z), new V3(x1, y1, z), new V3(x0, y0, z), 0.4f, q); m.Pano(new V3(x0, y0, z), new V3(x0, y1, z), new V3(x0, y0, -9f), 0.4f, q); m.Pano(new V3(x1, y0, -9f), new V3(x1, y1, -9f), new V3(x1, y0, z), 0.4f, q); }
            m.Caja(x0 - 0.03f, 2.28f, -9f, x1 + 0.03f, 2.35f, z + 0.03f, Q(0xE9E1D0), 59); m.Caja(c - 0.58f, 0f, z, c + 0.58f, 2.18f, z + 0.05f, Q(0x1B1A22)); m.En(c, 0f, z + 0.05f, Mate.PI); m.Blanda(-0.48f, 0.02f, -0.05f, 0.48f, 2.1f, 0f, 0.012f, Q(0x3F6FB0, CapaHub.Madera, 0.7f)); m.Caja(-0.36f, 0.1f, -0.062f, 0.36f, 0.36f, -0.05f, Q(Metal, CapaHub.Metal), 31); m.Blanda(0.32f, 0.98f, -0.11f, 0.4f, 1.12f, -0.04f, 0.02f, Q(Bronce, CapaHub.Metal)); m.Barra(new V3(-0.4f, 0.015f, -0.05f), new V3(0.4f, 0.015f, -0.05f), 0.012f, 5, Luz(0xBFE8FF, 0.8f));
            string[] rayas = { "YO APAÑO", "EFE", "NYET", "DD?", "FACTS", "FALTA 1", "NEL" }; for (int i = 0; i < rayas.Length; i++) LetrasHub.Neon(m, rayas[i], -0.22f + i % 3 * 0.2f, 0.5f + i * 0.115f, -0.053f, 0.045f + i % 3 * 0.012f, 0.003f, Q(i % 2 == 0 ? 0x17151Cu : 0xF1E7D2u)); m.Suelta();
            Lamina(m, "bano", c, 1.66f, z + 0.1f, 0.62f, 0.37f, Mate.PI, 0f, false, 0f, 0.004f); Letrero("BAÑO", c, 2.52f, z + 0.12f, Mate.PI, 0.3f, Cian, 0.2f, 1.6f); m.Barra(new V3(x0, 0.02f, z + 0.02f), new V3(x1, 0.02f, z + 0.02f), 0.02f, 5, Q(Negro));
        }

        void Mesitas()
        {
            foreach (CajaHub c in MedidasHub.Solidos) if (c.Id == "mesita")
                {
                    float x = (c.X0 + c.X1) * 0.5f, z = (c.Z0 + c.Z1) * 0.5f, h = c.Y1; m.Torno(x, 0f, z, 16, Q(0x2B2833, CapaHub.Metal), true, 0.26f, 0f, 0.25f, 0.03f, 0.05f, 0.06f, 0.04f, h - 0.06f, 0.1f, h - 0.04f); m.Torno(x, h, z, 20, Q(0x3A2C28, CapaHub.Madera), true, 0f, -0.045f, 0.34f, -0.045f, 0.355f, -0.02f, 0.34f, 0f, 0f, 0f); m.Torno(x, h, z, 20, Luz(Violeta, 0.9f, EfectoHub.Tira + 0.2f), true, 0.357f, -0.03f, 0.357f, -0.018f);
                    m.Torno(x - 0.03f, h, z + 0.02f, 8, Luz(0xFF9A3A, 0.8f, EfectoHub.Neon + 0.2f), true, 0.04f, 0f, 0.045f, 0.06f, 0.03f, 0.08f); Vaso(x + 0.14f, h, z + 0.1f, 0x9A4A18, 0.5f); Vaso(x - 0.18f, h, z - 0.08f, 0xF0B030, 0.75f); if (x > 0f) Botella(x + 0.05f, h, z - 0.2f, 0x7A4316, 0xD6423B, 3, 0.08f);
                }
        }

        void Detalles()
        {
            // afiches en las columnas y muros
            Cuadro("promo", 5.4f, 1.75f, 5.02f, 0.5f, 0.665f, 0f, Negro); Cuadro("dj", -5.4f, 1.75f, -4.38f, 0.5f, 0.665f, 0f, Negro, -0.03f); Cuadro("dj", 4.62f, 1.9f, 8.97f, 0.78f, 1.04f, 0f, Negro, 0.02f); Lamina(m, "se_busca", -5.17f, 1.6f, -7.7f, 0.62f, 0.775f, -Mate.PI * 0.5f, -0.04f, false, 0f, 0.012f); Cuadro("los24", -13.97f, 1.75f, -6.3f, 1.2f, 0.8f, -Mate.PI * 0.5f, Bronce);
            // los easter eggs, cada uno donde dice MedidasHub.Huevos
            foreach (HuevoHub h in MedidasHub.Huevos) Huevo(h.Id, h.Pos.X, h.Pos.Y, h.Pos.Z, h.Rumbo);
            // cosas tiradas: bolsas de basura, trapero, zapatillas y crocs de la entrada, vasos
            foreach (float z in new[] { -8.5f, -8.05f }) m.Bola(-13.6f + (z + 8.5f) * 0.5f, 0.24f, z, 0.26f, 0.28f, 9, 7, Q(0x24232B, CapaHub.Cuero), true); m.Barra(new V3(-13.85f, 0.1f, -6.95f), new V3(-13.95f, 1.45f, -7f), 0.016f, 6, Q(Madera)); for (int i = 0; i < 9; i++) m.Barra(new V3(-13.85f, 0.14f, -6.95f), new V3(-13.85f + Mate.Cos(i * 0.7f) * 0.14f, 0.015f, -6.95f + Mate.Sen(i * 0.7f) * 0.12f), 0.018f, 5, Q(0xD8D2C4)); m.Torno(-13.3f, 0f, -8.45f, 12, Q(0xE8C52E), true, 0f, 0.01f, 0.13f, 0.01f, 0.16f, 0.26f, 0.15f, 0.26f, 0.13f, 0.2f, 0f, 0.2f);
            for (int i = 0; i < 2; i++) { float x = -4.55f + i * 0.17f, z = -8.62f; PintaHub v = Q(0x3E7F63); m.Blanda(x - 0.055f, 0f, z - 0.14f, x + 0.055f, 0.035f, z + 0.14f, 0.012f, v); m.Bola(x, 0.035f, z + 0.05f, 0.056f, 0.055f, 10, 6, v, true, 0.5f, 1f); m.Barra(new V3(x - 0.05f, 0.05f, z - 0.02f), new V3(x + 0.05f, 0.05f, z - 0.02f), 0.008f, 5, v.Por(0.7f)); }
            foreach (V3 p in new[] { new V3(-6.6f, 0f, 1.1f), new V3(6.9f, 0f, -3f), new V3(-3.1f, 0f, 5.75f), new V3(12.9f, 0f, 6.9f) }) { m.Eje(p.X, 0.045f, p.Z, new V3(Az(-1f, 1f), 0.05f, Az(-1f, 1f))); m.Torno(0, 0, 0, 9, Q(0xD8332B), true, 0f, 0.002f, 0.032f, 0.002f, 0.046f, 0.12f, 0.042f, 0.118f, 0.03f, 0.01f); m.Suelta(); }
            for (int i = 0; i < 90; i++) { float x = Az(-6.5f, 6.5f), z = Az(-5.5f, 6f); if (Math.Abs(x) < 4.2f && z > -3.6f && z < 4.8f) continue; m.En(x, 0.004f, z, Az(0f, 6f)); m.Caja(-0.018f, 0f, -0.009f, 0.018f, 0.002f, 0.009f, Q(new[] { Rosa, Cian, Ambar, Verde, Violeta, 0xF4F1EAu }[(int)(Az() * 5.99f)]), 8); m.Suelta(); }
        }

        void Huevo(string id, float x, float y, float z, float rumbo)
        {
            switch (id)
            {
                case "patente": Lamina(m, "patente", x, y, z, 0.62f, 0.223f, rumbo, 0.06f, false, 0f, 0.02f); break;
                case "foto_banca": Cuadro("cuadro_banca", x + 0.02f, y, z, 0.42f, 0.42f, rumbo, Bronce, 0.05f); break;
                case "encuesta": Lamina(m, "encuesta", x, y, z, 0.6f, 0.75f, rumbo, 0.04f, false, 0f, 0.012f); break;
                case "falta_1": m.En(x, y, z, rumbo).Ladear(-0.05f); m.Caja(-0.43f, -0.23f, -0.02f, 0.43f, 0.23f, 0.03f, Q(0xB99560), 31); m.Suelta(); Lamina(m, "falta1", x, y, z, 0.8f, 0.4f, rumbo, -0.05f, false, 0f, 0.026f); break;
                case "contacto": Servilleta("contacto", x + 0.1f, y + 0.002f, z - 0.15f, 0.24f, 0.187f, 0.5f); break;
                case "mayonesa": { x -= 0.12f; y = 1.05f; m.Torno(x, y, z, 12, Q(0xFBF3D2), true, 0f, 0f, 0.085f, 0f, 0.09f, 0.02f, 0.09f, 0.17f, 0.07f, 0.2f); m.Torno(x, y, z, 12, Q(0x2B5FC4), true, 0.0915f, 0.04f, 0.0915f, 0.13f); m.Torno(x, y, z, 12, Q(0x2B5FC4), true, 0.078f, 0.19f, 0.078f, 0.235f, 0f, 0.237f); m.En(x + 0.095f, y + 0.065f, z, rumbo); LetrasHub.Neon(m, "MAYO", 0f, 0f, 0f, 0.04f, 0.005f, Q(0xFFFFFF)); m.Suelta(); break; }
                case "maximini":
                    { y += 0.03f; const float k = 1.7f; PintaHub v = Q(0x4F7A3A); m.Blanda(x - 0.04f * k, y, z - 0.03f * k, x + 0.04f * k, y + 0.008f * k, z + 0.03f * k, 0.003f, v); foreach (float s in new[] { -0.012f, 0.012f }) m.Barra(new V3(x + s * k, y, z), new V3(x + s * k, y + 0.05f * k, z), 0.007f * k, 5, v); m.Blanda(x - 0.02f * k, y + 0.045f * k, z - 0.012f * k, x + 0.02f * k, y + 0.09f * k, z + 0.012f * k, 0.008f, v); m.Bola(x, y + 0.105f * k, z, 0.015f * k, 0.016f * k, 8, 6, v); m.Bola(x, y + 0.108f * k, z, 0.021f * k, 0.016f * k, 8, 6, v.Por(0.8f), true, 0.5f, 1f); m.Tubo(new[] { new V3(x + 0.02f * k, y + 0.085f * k, z), new V3(x + 0.045f * k, y + 0.092f * k, z - 0.01f * k), new V3(x + 0.017f * k, y + 0.112f * k, z - 0.014f * k) }, 0.005f * k, 5, v); m.Barra(new V3(x - 0.028f * k, y + 0.02f * k, z - 0.01f * k), new V3(x - 0.026f * k, y + 0.125f * k, z - 0.01f * k), 0.0035f * k, 4, v.Por(0.7f)); break; }
                case "bulla":
                    { m.Caja(x - 0.3f, 0f, z - 0.2f, x + 0.3f, y - 0.12f, z + 0.2f, Q(0x8A5A34, CapaHub.Madera)); y -= 0.12f; m.Blanda(x - 0.24f, y, z - 0.08f, x + 0.24f, y + 0.24f, z + 0.08f, 0.03f, Q(0x2B5FC4)); m.Blanda(x - 0.245f, y + 0.1f, z - 0.085f, x + 0.245f, y + 0.135f, z + 0.085f, 0.004f, Q(Rojo)); foreach (float s in new[] { -0.14f, 0.14f }) { m.Eje(x + s, y + 0.12f, z - 0.082f, new V3(0, 0, -1)); PintaHub q = Q(0x24212B); q.Efecto = EfectoHub.Golpe; m.Torno(0, 0, 0, 12, Q(Metal), true, 0.075f, 0f, 0.07f, 0.012f); m.Torno(0, 0, 0, 12, q, true, 0.07f, 0.012f, 0f, 0.002f); m.Suelta(); } m.Caja(x - 0.05f, y + 0.15f, z - 0.086f, x + 0.05f, y + 0.19f, z - 0.08f, Luz(Ambar, 1f), 16); m.Barra(new V3(x + 0.2f, y + 0.22f, z), new V3(x + 0.38f, y + 0.55f, z), 0.005f, 4, Q(Metal)); break; }
                case "helado":
                    { m.Torno(x, 0.004f, z, 14, Luz(0xF6C7D8, 0.05f), true, 0.19f, 0f, 0.16f, 0.012f, 0f, 0.014f); m.Torno(x + 0.2f, 0.004f, z - 0.1f, 9, Luz(0xF6C7D8, 0.05f), true, 0.05f, 0f, 0f, 0.008f); m.Bola(x, 0.06f, z, 0.085f, 0.07f, 10, 6, Q(0xF3A9C4)); m.Eje(x + 0.02f, 0.11f, z, new V3(0.5f, 0.75f, 0.35f)); m.Torno(0, 0, 0, 10, Q(0xD9A05A, CapaHub.Tela, 8f), true, 0.068f, 0f, 0.062f, 0.022f, 0.006f, 0.19f, 0f, 0.191f); m.Suelta(); break; }
            }
        }

        void Sueltos()
        {
            // bola disco: espejitos planos
            const int n = 28, k = 16; const float r = 0.44f; for (int j = 0; j < k; j++) for (int i = 0; i < n; i++)
                {
                    float a0 = Mate.DosPI * i / n, a1 = Mate.DosPI * (i + 1) / n, b0 = Mate.PI * j / k, b1 = Mate.PI * (j + 1) / k, g = 0.90f; float am = (a0 + a1) * 0.5f, bm = (b0 + b1) * 0.5f, da = (a1 - a0) * 0.5f * g, db = (b1 - b0) * 0.5f * g; Func<float, float, V3> f = (a, b) => new V3(Mate.Sen(a) * Mate.Sen(b) * r, -Mate.Cos(b) * r, Mate.Cos(a) * Mate.Sen(b) * r);
                    PintaHub q = Q(PintaHub.Mezcla(0x9AA0B4, 0xF6F8FF, Az()), CapaHub.Metal); q.Efecto = EfectoHub.Espejo + Az() * 0.98f; Bola.Cara(f(am + da, bm - db), f(am + da, bm + db), f(am - da, bm + db), f(am - da, bm - db), q);
                }
            Bola.Bola(0f, 0f, 0f, r * 0.965f, r * 0.965f, 20, 12, Q(0x1C1A24)); Bola.Torno(0f, r - 0.03f, 0f, 10, Q(Metal, CapaHub.Metal), true, 0.09f, 0f, 0.07f, 0.06f, 0f, 0.07f);
            // vinilo con etiqueta
            Vinilo.Torno(0f, 0f, 0f, 24, Q(0x121016), true, 0.215f, 0f, 0.215f, 0.008f, 0.07f, 0.010f); Vinilo.Torno(0f, 0f, 0f, 16, Q(0xF2A03A), true, 0.07f, 0.010f, 0f, 0.011f); Vinilo.Caja(0.02f, 0.0112f, -0.01f, 0.06f, 0.012f, 0.01f, Q(0xF7F2E6), 8); for (int i = 0; i < 3; i++) Vinilo.Torno(0f, 0f, 0f, 24, Q(0x2A2733), true, 0.10f + i * 0.036f, 0.0092f, 0.106f + i * 0.036f, 0.0092f);
            // cabezal robótico
            Cabezal.Blanda(-0.12f, -0.12f, -0.17f, 0.12f, 0.12f, 0.1f, 0.05f, Q(0x201E27, CapaHub.Metal)); Cabezal.Eje(0f, 0f, 0.1f, new V3(0, 0, 1)); Cabezal.Torno(0, 0, 0, 14, Q(0x2E2B36, CapaHub.Metal), true, 0.105f, 0f, 0.115f, 0.07f, 0.095f, 0.07f, 0.09f, 0.03f); Cabezal.Torno(0, 0, 0, 14, Luz(0xFFFFFF, 1f, EfectoHub.Cabezal), true, 0.09f, 0.035f, 0f, 0.05f); Cabezal.Suelta();
            // hoja de la puerta: 1.25 x 2.4 con ojo de buey
            Hoja.Blanda(0f, 0.02f, -0.03f, 1.24f, 2.4f, 0.03f, 0.012f, Q(0x4A1C2A, CapaHub.Cuero, 0.9f)); for (int s = -1; s <= 1; s += 2) { Hoja.Eje(0.62f, 1.62f, s * 0.03f, new V3(0, 0, s)); Hoja.Torno(0, 0, 0, 20, Q(Bronce, CapaHub.Metal), true, 0.25f, 0f, 0.245f, 0.02f, 0.2f, 0.02f, 0.2f, 0.006f); Hoja.Torno(0, 0, 0, 20, Luz(0x5A86C8, 0.35f), true, 0.2f, 0.006f, 0f, 0.007f); Hoja.Suelta(); Hoja.Caja(0.08f, 0.94f, s > 0 ? 0.03f : -0.06f, 1.16f, 1.02f, s > 0 ? 0.06f : -0.03f, Q(Bronce, CapaHub.Metal), 63); Hoja.Caja(0.06f, 0.06f, s > 0 ? 0.03f : -0.036f, 1.18f, 0.34f, s > 0 ? 0.036f : -0.03f, Q(0x8A7A4A, CapaHub.Metal), 63); }
            // saco de la máquina de combos
            Saco.Barra(new V3(0, 0, 0), new V3(0, -0.16f, 0), 0.02f, 6, Q(Metal, CapaHub.Metal)); Saco.Torno(0f, -0.62f, 0f, 14, Q(0xC8302C, CapaHub.Cuero, 1.5f), true, 0f, 0f, 0.1f, 0.02f, 0.16f, 0.12f, 0.17f, 0.24f, 0.13f, 0.38f, 0.06f, 0.46f, 0f, 0.47f); Saco.Torno(0f, -0.62f, 0f, 14, Q(0xF7F2E6, CapaHub.Cuero), true, 0.173f, 0.17f, 0.176f, 0.21f, 0.172f, 0.25f);
            // haz de luz
            const int h = 24; for (int j = 0; j <= 6; j++) for (int i = 0; i <= h; i++) { float a = Mate.DosPI * i / h, t = j / 6f; V3 p = new V3(Mate.Cos(a) * (0.03f + 0.97f * t), Mate.Sen(a) * (0.03f + 0.97f * t), t); Haz.Ver(p, new V3(Mate.Cos(a), Mate.Sen(a), -0.2f), Luz(0xFFFFFF), i / (float)h, t); } for (int j = 0; j < 6; j++) for (int i = 0; i < h; i++) { int a = j * (h + 1) + i, b = a + h + 1; Haz.T(a, a + 1, b + 1); Haz.T(a, b + 1, b); }
        }
        /// <summary>La corona que cuelga de la bola disco: solo la ve quien ya salió con los 24.</summary>
        public static MallaHub Corona()
        {
            MallaHub c = new MallaHub(); V3 p = MedidasHub.Huevos[MedidasHub.Huevo("corona")].Pos; PintaHub o = Luz(0xFFC93A, 0.22f); o.Capa = CapaHub.Metal; c.Barra(new V3(p.X, p.Y + 0.2f, p.Z), new V3(p.X, MedidasHub.Bola.Y - 0.42f, p.Z), 0.005f, 4, Q(0xE9E1D0)); c.Torno(p.X, p.Y, p.Z, 20, o, true, 0.2f, 0f, 0.215f, 0.02f, 0.2f, 0.04f, 0.205f, 0.12f); c.Torno(p.X, p.Y, p.Z, 20, Q(0x8C1F2E, CapaHub.Tela, 3f), true, 0.19f, 0.03f, 0.17f, 0.15f, 0f, 0.19f);
            for (int i = 0; i < 8; i++) { float a = i * Mate.DosPI / 8f, d = Mate.DosPI / 16f; Func<float, float, V3> f = (g, y) => new V3(p.X + Mate.Sen(g) * 0.206f, p.Y + y, p.Z + Mate.Cos(g) * 0.206f); c.Cara(f(a + d, 0.11f), f(a, 0.27f), f(a, 0.27f), f(a - d, 0.11f), o); c.Cara(f(a - d, 0.11f), f(a, 0.27f), f(a, 0.27f), f(a + d, 0.11f), o); c.Cara(f(a + d, 0.11f), f(a, 0.27f), f(a - d, 0.11f), f(a, 0.1f), o); c.Bola(p.X + Mate.Sen(a) * 0.206f, p.Y + 0.285f, p.Z + Mate.Cos(a) * 0.206f, 0.02f, 0.02f, 8, 6, Luz(i % 2 == 0 ? 0xFF4A6Au : 0x5FE0FFu, 0.6f)); }
            return c.Cerrar();
        }
    }
}
