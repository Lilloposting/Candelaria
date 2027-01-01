using System;

namespace Cande.Puro
{
    /// <summary>Lo que ponen los encuentros y la ola 2: utileria del mundo (TipoObjeto.Mesa, Carrito y Utileria) y los items de sus tiendas.</summary>
    public static partial class Utiles
    {
        /// <summary>Numeros de TipoObjeto que agrega el modulo encuentros. Van a mano para compilar con o sin el.</summary>
        public const int OMesa = 15, OCarrito = 16, OUtileria = 17, Utilerias = 21;

        /// <summary>Items nuevos. false si la clave no es de aqui.</summary>
        static bool Nuevos(Malla m, string k)
        {
            Tinte blanco = C(0xF4F1E6), negro = C(0x1D1E24), metal = C(0xC9CDD2);
            switch (k)
            {
                case "regla": m.Liza(blanco, 0).En(0f, 0.105f, 0f); m.Caja(3, 0.130f, 0.190f, 0.006f, 8f); m.Liza(new Tinte(1f, 1f, 1f), 0, 0.12f).En(0f, 0.105f, 0.0040f); m.Celda = Atlas.Regla; m.Cartel(0.122f, 0.180f); break;
                case "boton": m.Liza(negro, 0, 0f, 0.3f).En(0f, 0.022f, 0f); m.Caja(4, 0.130f, 0.044f, 0.130f, 6f); m.Liza(C(0xE8242E), 0, 0.35f, 0.8f).En(0f, 0.046f, 0f); m.Torno(14, 0.048f, 0f, 0.048f, 0.014f, 0.036f, 0.030f, 0.001f, 0.034f); break;
                case "control": m.Liza(negro, 0, 0f, 0.4f).En(0f, 0.080f, 0f); m.Caja(4, 0.044f, 0.160f, 0.024f, 5f); m.Liza(C(0xE8242E), 0, 0.5f).En(0f, 0.125f, 0.013f); m.Bola(3, 0.011f, 0.011f, 0.005f); m.Liza(C(0x8A8F99), 0); for (int i = 0; i < 6; i++) { m.En((i % 2 - 0.5f) * 0.018f, 0.095f - (i / 2) * 0.020f, 0.0125f); m.Bola(2, 0.006f, 0.006f, 0.003f); } break;
                case "ropa": m.Liza(C(0xFF7A1A), 0, 0.12f).En(0f, 0.030f, 0f); m.Caja(3, 0.26f, 0.055f, 0.20f, 4f); m.Liza(C(0xE8F0B0), 0, 0.55f); for (int s = -1; s <= 1; s += 2) { m.En(0.060f * s, 0.032f, 0f); m.Bloque(0.030f, 0.056f, 0.203f); } break;
                case "paraguas":
                    m.Liza(C(0x2F7FD1), 0, 0f, 0.3f).En(0f, 0.30f, 0f); m.Torno(8, 0.200f, -0.045f, 0.165f, 0.030f, 0.095f, 0.080f, 0.001f, 0.098f); m.Liza(C(0xF4F1E6), 0).En(0f, 0.30f, 0f); m.Torno(8, 0.203f, -0.050f, 0.196f, -0.030f);
                    m.Liza(metal, 0, 0f, 0.9f).En(0f, 0f, 0f); m.Tubo(6, new V3(0f, 0.05f, 0f), new V3(0f, 0.43f, 0f), 0.006f, 0.004f); m.Liza(C(0x6B4527), 0, 0f, 0.4f); m.Tubo(6, Malla.Arco(new V3(0f, 0.07f, 0f), new V3(0.004f, 0.006f, 0f), new V3(0.050f, 0.030f, 0f), 7), t => 0.010f); break;
                case "paleta": m.Liza(C(0x1E2A5A), 0, 0f, 0.4f).En(0f, 0.255f, 0f); m.Superficie(5, d => new V3(d.X * 0.098f, d.Y * 0.118f, Mate.Limitar(d.Z * 3f, -1f, 1f) * 0.014f), 0.1f); m.Liza(C(0xF2C14E), 0).En(0f, 0.255f, 0f).Girada(90f, 0f, 0f); m.Toro(4, 20, 0.106f, 0.009f); m.Liza(negro, 0); m.Tubo(8, new V3(0f, 0f, 0f), new V3(0f, 0.15f, 0f), 0.016f, 0.015f); m.Liza(C(0xF4F1E6), 0, 0.1f); for (int i = 0; i < 9; i++) { m.En((i % 3 - 1) * 0.042f, 0.255f + (i / 3 - 1) * 0.045f, 0.0145f); m.Bola(2, 0.007f, 0.007f, 0.002f); } break;
                case "pistola":
                    m.Liza(C(0xFF7A1A), 0, 0f, 0.5f).En(0f, 0.115f, 0.03f); m.Caja(4, 0.045f, 0.060f, 0.240f, 4f); m.En(0f, 0.055f, -0.045f).Girada(-14f, 0f, 0f); m.Caja(3, 0.036f, 0.100f, 0.050f, 5f); m.Liza(C(0x2FA35A), 0, 0f, 0.4f).En(0f, 0.112f, 0.170f).Girada(90f, 0f, 0f); m.Torno(10, 0.022f, -0.02f, 0.018f, 0.045f, 0.001f, 0.046f);
                    m.Liza(C(0x9FDDF2), 0, 0.08f, 0.9f).En(0f, 0.180f, -0.01f); m.Bola(5, 0.032f, 0.045f, 0.055f); break;
                case "trombon":
                    { Tinte oro = C(0xE0A92E); m.Liza(oro, 0, 0.04f, 1f); for (int s = -1; s <= 1; s += 2) m.Tubo(7, new V3(0.030f * s, 0.10f, -0.20f), new V3(0.030f * s, 0.10f, 0.24f), 0.007f, 0.007f); m.Tubo(7, Malla.Arco(new V3(-0.030f, 0.10f, 0.24f), new V3(0f, 0.10f, 0.285f), new V3(0.030f, 0.10f, 0.24f), 7), t => 0.007f); m.Tubo(7, Malla.Arco(new V3(0.030f, 0.10f, -0.20f), new V3(0.030f, 0.155f, -0.30f), new V3(0.030f, 0.21f, -0.20f), 7), t => 0.009f); m.Tubo(12, new V3[] { new V3(0.030f, 0.21f, -0.20f), new V3(0.030f, 0.21f, 0f), new V3(0.030f, 0.21f, 0.09f), new V3(0.030f, 0.21f, 0.15f) }, t => 0.010f + 0.075f * t * t * t, false); break; }
                case "tubo": m.Liza(C(0x6DFF4A), 0, 1f).En(0f, 0.030f, 0f).Girada(90f, 0f, 0f); m.Tubo(10, new V3(0f, -0.10f, 0f), new V3(0f, 0.34f, 0f), 0.022f, 0.022f); m.Liza(C(0xB98A56), 0); m.Tubo(10, new V3(0f, -0.20f, 0f), new V3(0f, -0.08f, 0f), 0.025f, 0.025f); break;
                case "malvavisco": m.Liza(C(0x8C6538), 0); m.Tubo(5, new V3(0f, 0f, 0f), new V3(0f, 0.26f, 0f), 0.004f, 0.003f); for (int i = 0; i < 2; i++) { m.Liza(i == 0 ? C(0xE9BE7A) : C(0xFBF3E6), 0, 0.03f).En(0f, 0.165f + i * 0.062f, 0f); m.Superficie(4, d => { float q = G.Pot(G.Pot(G.Raiz(d.X * d.X + d.Z * d.Z), 4f) + G.Pot(G.Abs(d.Y), 4f), -0.25f); return new V3(d.X * q * 0.034f, d.Y * q * 0.029f, d.Z * q * 0.034f); }, 0.04f); } break;
                case "balde":
                    for (int i = 0; i < 10; i++) { m.Liza(i % 2 == 0 ? C(0xF08A24) : blanco, 0); float a = i * Mate.DosPI / 10f; m.En(0f, 0f, 0f).Girada(0f, a * 57.2958f, 0f); m.Lamina(2, 1, (u, v) => { float q = (u - 0.5f) * Mate.DosPI / 10f, r = 0.062f + 0.020f * v; return new V3(Mate.Sen(q) * r, 0.135f * v, Mate.Cos(q) * r); }); }
                    m.Liza(C(0xC9853C), 0, 0f, 0.2f); for (int i = 0; i < 5; i++) { float a = i * 1.26f; m.En(Mate.Sen(a) * 0.038f, 0.140f + 0.012f * (i % 2), Mate.Cos(a) * 0.038f); m.Bola(4, 0.034f, 0.030f, 0.030f); } m.Liza(blanco, 0); for (int i = 0; i < 2; i++) { m.En(0.025f - i * 0.05f, 0.180f, 0.01f).Girada(0f, 0f, i * 40f - 20f); m.Bola(3, 0.009f, 0.030f, 0.009f); } break;
                case "bolsa": m.Liza(C(0xEDEFF2), 0, 0f, 0.4f).En(0f, 0.075f, 0f); m.Superficie(6, d => { float y = d.Y, q = 1f - 0.55f * G.Paso(0.2f, 1f, y) + 0.06f * Mate.Sen(d.X * 11f + d.Z * 7f); return new V3(d.X * 0.088f * q, y * 0.080f, d.Z * 0.075f * q); }, 0.08f); for (int s = -1; s <= 1; s += 2) { m.En(0.018f * s, 0.170f, 0f).Girada(0f, 0f, -28f * s); m.Bola(3, 0.011f, 0.034f, 0.016f); } break;
                case "cajita": m.Liza(C(0x2FA8A0), 0).En(0f, 0.055f, 0f); m.Superficie(3, d => { float q = 1f / Math.Max(G.Abs(d.X), Math.Max(G.Abs(d.Y), G.Abs(d.Z))); V3 v = d * q; return new V3(v.X * 0.075f, v.Y * 0.055f, v.Z * (0.055f - 0.008f * v.Y)); }, 0.06f); m.Liza(C(0xFF8A1F), 0).En(0f, 0.112f, 0f); m.Toro(4, 14, 0.040f, 0.008f, 0f, 0.5f); m.Liza(blanco, 0).En(0f, 0.058f, 0.0555f); m.Bola(3, 0.026f, 0.026f, 0.004f); break;
                case "empanada": m.Liza(C(0xDD9E4E), 0, 0f, 0.25f).En(0f, 0.034f, 0f); m.Superficie(6, d => new V3(d.X * 0.105f, G.Abs(d.Y) * 0.036f, (d.Z > 0f ? d.Z * 0.072f : d.Z * 0.020f)), 0.08f); m.Liza(C(0xC4853A), 0); for (int i = 0; i < 9; i++) { float a = -1.45f + i * 0.3625f; m.En(Mate.Sen(a) * 0.104f, 0.034f, Mate.Cos(a) * 0.070f); m.Bola(2, 0.016f, 0.010f, 0.014f); } break;
                case "pizza":
                    m.Liza(C(0xE0A85A), 0).En(0f, 0.012f, 0f).Girada(-90f, 0f, 0f); m.Perfil(0.014f, -0.085f, 0.085f, 0.085f, 0.085f, 0f, -0.130f); m.Liza(C(0xF6CF5A), 0, 0.03f).En(0f, 0.021f, 0f).Girada(-90f, 0f, 0f); m.Perfil(0.006f, -0.070f, 0.072f, 0.070f, 0.072f, 0f, -0.110f);
                    m.Liza(C(0x5A3320), 0).En(0f, 0.018f, -0.088f).Girada(0f, 0f, 90f); m.Tubo(7, new V3(0f, -0.088f, 0f), new V3(0f, 0.088f, 0f), 0.017f, 0.017f); m.Liza(C(0xC0392B), 0); for (int i = 0; i < 4; i++) { m.En(i == 3 ? 0f : (i - 1) * 0.040f, 0.026f, i == 3 ? 0.055f : i == 1 ? 0.005f : -0.040f); m.Bola(3, 0.018f, 0.004f, 0.018f); } break;
                case "torta": m.Base(new V3(0f, 0f, 0f), Q4.Id, 0.62f); Cuna(m, C(0xE9B27A), 0f, 0.215f, 0f, 0.05f); Cuna(m, C(0xC0485E), 0f, 0.217f, 0.05f, 0.064f); Cuna(m, C(0xE9B27A), 0f, 0.215f, 0.064f, 0.10f); Cuna(m, C(0xFFF3F0), 0f, 0.224f, 0.10f, 0.16f); m.Liza(C(0xD7263D), 0, 0f, 0.7f).En(0.09f, 0.185f, -0.09f); m.Bola(4, 0.028f); break;
                case "vela": Vela(m, 0.17f, 0); break;
                case "zapato": m.Liza(C(0x1C1C22), 0, 0f, 0.6f).En(0f, 0.040f, 0.035f); m.Bola(5, 0.044f, 0.034f, 0.090f); m.En(0f, 0.052f, -0.035f); m.Bola(4, 0.042f, 0.040f, 0.050f); m.Liza(C(0x6B4527), 0).En(0f, 0.008f, 0.020f); m.Caja(3, 0.088f, 0.018f, 0.205f, 4f); break;
                default: return false;
            }
            return true;
        }

        // ---------- utileria del mundo ----------
        /// <summary>Mesa plegable de beerpong. patas: 1 a 3 = las que le quedan; 0 o 4 = entera.</summary>
        static void Mesa(Malla m, int patas)
        {
            if (patas <= 0 || patas > 4) patas = 4; m.Liza(C(0xE9E4D6), 0, 0f, 0.2f).En(0f, 0.74f, 0f); m.Caja(3, 0.76f, 0.045f, 1.90f, 9f); m.Liza(C(0x2A6FBF), 0).En(0f, 0.764f, 0f); m.Bloque(0.03f, 0.004f, 1.84f); m.Bloque(0.70f, 0.004f, 0.03f);
            m.Liza(C(0x8A8F99), 0, 0f, 0.8f); for (int i = 0; i < patas; i++) { float x = (i & 1) == 0 ? -0.31f : 0.31f, z = i < 2 ? 0.78f : -0.78f; m.Tubo(6, new V3(x, 0.72f, z * 0.90f), new V3(x, 0f, z), 0.017f, 0.015f); }
            for (int s = -1; s <= 1; s += 2) for (int f = 0; f < 3; f++) for (int i = 0; i <= f; i++) { V3 p = new V3((i - f * 0.5f) * 0.098f, 0.765f, s * (0.62f + f * 0.085f)); m.Liza(C(0xD7263D), 0, 0f, 0.4f).En(p); m.Torno(9, 0.001f, 0f, 0.030f, 0f, 0.044f, 0.115f); m.Liza(C(0xF4F1E6), 0).En(p); m.Torno(9, 0.0445f, 0.110f, 0.0445f, 0.120f, 0.038f, 0.120f, 0.036f, 0.090f, 0.001f, 0.088f); }
        }
        /// <summary>Carrito de supermercado con numero de carrera.</summary>
        static void Carrito(Malla m)
        {
            Tinte a = C(0xB9C0C8); m.Liza(a, 0, 0f, 0.8f); Func<float, float, float, V3> P = (x, y, z) => new V3(x * (0.24f + 0.05f * y), 0.42f + 0.44f * y, z < 0f ? -0.36f - 0.06f * y : 0.30f + 0.14f * y);
            for (int k = 0; k <= 4; k++) { float y = k / 4f; V3 q0 = P(-1f, y, -1f), q1 = P(1f, y, -1f), q2 = P(1f, y, 1f), q3 = P(-1f, y, 1f); float r = k == 4 ? 0.014f : 0.007f; m.Tubo(5, q0, q1, r, r); m.Tubo(5, q1, q2, r, r); m.Tubo(5, q2, q3, r, r); m.Tubo(5, q3, q0, r, r); }
            for (int i = 0; i <= 5; i++) { float u = i / 5f; for (int s = -1; s <= 1; s += 2) m.Tubo(4, V3.Mezcla(P(s, 0f, -1f), P(s, 0f, 1f), u), V3.Mezcla(P(s, 1f, -1f), P(s, 1f, 1f), u), 0.006f, 0.006f); m.Tubo(4, V3.Mezcla(P(-1f, 0f, 1f), P(1f, 0f, 1f), u), V3.Mezcla(P(-1f, 1f, 1f), P(1f, 1f, 1f), u), 0.006f, 0.006f); m.Tubo(4, V3.Mezcla(P(-1f, 0f, -1f), P(1f, 0f, -1f), u), V3.Mezcla(P(-1f, 1f, -1f), P(1f, 1f, -1f), u), 0.006f, 0.006f); m.Tubo(4, V3.Mezcla(P(-1f, 0f, -1f), P(1f, 0f, -1f), u), V3.Mezcla(P(-1f, 0f, 1f), P(1f, 0f, 1f), u), 0.006f, 0.006f); }
            for (int s = -1; s <= 1; s += 2) { m.Liza(a, 0, 0f, 0.8f); m.Tubo(6, new V3[] { new V3(0.26f * s, 0.98f, -0.52f), new V3(0.25f * s, 0.84f, -0.42f), new V3(0.23f * s, 0.16f, -0.34f), new V3(0.23f * s, 0.14f, 0.36f) }, t => 0.014f); for (int z = -1; z <= 1; z += 2) { m.Liza(C(0x1D1E24), 0).En(0.23f * s, 0.065f, z * 0.34f).Girada(0f, 0f, 90f); m.Torno(12, 0.001f, -0.018f, 0.062f, -0.018f, 0.062f, 0.018f, 0.001f, 0.018f); } }
            m.Liza(C(0xD7263D), 0, 0f, 0.4f); m.Tubo(8, new V3(-0.28f, 0.98f, -0.52f), new V3(0.28f, 0.98f, -0.52f), 0.020f, 0.020f); m.Liza(new Tinte(1f, 1f, 1f), 0).En(0f, 0.64f, 0.405f).Girada(-14f, 0f, 0f); m.Celda = Atlas.Diez; m.Cartel(0.24f, 0.24f);
        }

        /// <summary>La pantalla de radiografías con ruedas de la clínica (ModuloClinica). Apagada muestra unas costillas cualquiera; prendida, los dos cocos de Abdo.</summary>
        static void Negatoscopio(Malla m, bool cocos)
        {
            Tinte metal = C(0xC9CDD2), negro = C(0x1D1E24), marco = C(0xEEF1F3);
            m.Liza(metal, 0, 0f, 0.8f); for (int s = -1; s <= 1; s += 2) { m.En(0.50f * s, 0.075f, 0f); m.Bloque(0.07f, 0.04f, 0.60f); } m.En(0f, 0.075f, 0f); m.Bloque(1.06f, 0.04f, 0.07f);
            m.Liza(negro, 0, 0f, 0.3f); for (int i = 0; i < 4; i++) { m.En(((i & 1) * 2 - 1) * 0.50f, 0.038f, ((i >> 1) * 2 - 1) * 0.27f); m.Bola(3, 0.038f); }
            m.Liza(metal, 0, 0f, 0.8f); for (int s = -1; s <= 1; s += 2) m.Tubo(6, new V3(0.50f * s, 0.09f, 0f), new V3(0.50f * s, 1.95f, 0f), 0.022f, 0.020f);
            m.Liza(marco, 0, 0f, 0.4f).En(0f, 1.45f, 0f); m.Caja(3, 1.22f, 0.92f, 0.08f, 14f); m.Liza(C(0xD7263D), 0, 0.6f).En(0.52f, 1.86f, 0.045f); m.Bola(3, 0.020f, 0.020f, 0.010f);
            m.Liza(cocos ? C(0x1B3B6E) : C(0x22395C), 0, cocos ? 0.55f : 0.25f, 0.2f).En(0f, 1.45f, 0.042f); m.Bloque(1.10f, 0.80f, 0.006f);
            if (!cocos)
            {   // las costillas de cualquiera
                m.Liza(C(0xA9D4F2), 0, 0.45f).En(0f, 1.44f, 0.047f); m.Bloque(0.045f, 0.62f, 0.004f); for (int i = 0; i < 5; i++) for (int s = -1; s <= 1; s += 2) { m.En(0.15f * s, 1.68f - i * 0.11f, 0.047f).Girada(0f, 0f, -14f * s); m.Bloque(0.25f, 0.024f, 0.004f); }
                return;
            }
            for (int s = -1; s <= 1; s += 2)
            {   // los medios cocos: dos bolas blancas que casi no caben en la pantalla, peludas, con sus tres ojitos
                float x = 0.265f * s; m.Liza(C(0x9CCBEF), 0, 0.9f).En(x, 1.43f, 0.046f); m.Bola(5, 0.250f, 0.270f, 0.010f); m.Liza(C(0xF6FCFF), 0, 1f).En(x, 1.43f, 0.050f); m.Bola(5, 0.228f, 0.248f, 0.014f);
                m.Liza(C(0x7FB2DE), 0, 0.7f); for (int i = 0; i < 16; i++) { float a = i * 2.39996f + s, r = 0.05f + 0.16f * (float)Math.Sqrt((i + 0.5f) / 16f); m.En(x + Mate.Sen(a) * r, 1.43f + Mate.Cos(a) * r * 1.06f, 0.065f).Girada(0f, 0f, a * 57.3f + 90f); m.Bloque(0.045f, 0.009f, 0.003f); }
                m.Liza(C(0x15284A), 0, 0.2f); for (int i = 0; i < 3; i++) { float a = i * 2.094f; m.En(x + Mate.Sen(a) * 0.06f, 1.55f + Mate.Cos(a) * 0.05f, 0.068f); m.Bola(3, 0.032f, 0.032f, 0.006f); }
            }
        }
        /// <summary>Coco gigante, café y peludo, con los tres ojitos de los cocos.</summary>
        static void Coco(Malla m, float r)
        {
            m.Liza(C(0x6B4527), 0, 0f, 0.25f).En(0f, r, 0f); m.Bola(6, r, r * 0.95f, r);
            m.Liza(C(0x8F6238), 0, 0f, 0.05f); for (int i = 0; i < 34; i++) { float y = 1f - (i + 0.5f) / 34f * 2f, q = (float)Math.Sqrt(Math.Max(0f, 1f - y * y)), a = i * 2.39996f; m.En(Mate.Sen(a) * q * r * 1.01f, r + y * r * 0.96f, Mate.Cos(a) * q * r * 1.01f).Girada(i * 37f, a * 57.3f, i * 23f); m.Bola(2, 0.060f * r / 0.4f, 0.010f, 0.022f * r / 0.4f); }
            m.Liza(C(0x2A1A10), 0, 0f, 0.4f); float[] ox = { -0.14f, 0.14f, 0f }, oy = { 0.50f, 0.50f, 0.28f }; for (int i = 0; i < 3; i++) { float z = (float)Math.Sqrt(Math.Max(0f, 1f - ox[i] * ox[i] - oy[i] * oy[i] / 0.9f)); m.En(ox[i] * r, r + oy[i] * r, z * r * 0.99f); m.Bola(3, r * 0.085f, r * 0.085f, r * 0.05f); }
        }

        /// <summary>Extra de TipoObjeto.Utileria, en el orden de ENCUENTROS.md.</summary>
        static void DeEncuentro(Malla m, int k)
        {
            Tinte negro = C(0x1D1E24), metal = C(0xC9CDD2), blanco = C(0xF4F1E6), uno = new Tinte(1f, 1f, 1f);
            switch (k)
            {
                case 0: m.Liza(C(0x3A2A22), 0).En(0f, 1.06f, 0f); m.Caja(3, 1.10f, 2.12f, 0.12f, 14f); m.Liza(C(0xC0392B), 0, 0f, 0.4f).En(0f, 1.02f, 0.05f); m.Caja(3, 0.90f, 2.00f, 0.08f, 12f); m.Liza(C(0xFFC23A), 0, 1f).En(0f, 1.62f, 0.092f).Girada(90f, 0f, 0f); m.Torno(14, 0.13f, 0f, 0.001f, 0.004f); m.Liza(C(0xE0B040), 0, 0f, 1f).En(0.36f, 1.00f, 0.115f); m.Bola(4, 0.040f); break;
                case 1: for (int i = 0; i < 2; i++) { m.Liza(negro, 0, 0f, 0.2f).En(0f, 0.36f + i * 0.72f, 0f); m.Caja(3, 0.62f, 0.70f, 0.50f, 12f); for (int j = 0; j < 2; j++) { float r = j == 0 ? 0.19f : 0.085f; V3 p = new V3(0f, 0.27f + i * 0.72f + j * 0.31f, 0.252f); m.Liza(C(0x3A3D48), 0).En(p).Girada(90f, 0f, 0f); m.Torno(16, r, 0f, r * 0.45f, -0.03f, 0.001f, -0.01f); m.Liza(j == 0 ? C(0xFF3DF2) : C(0x00E5FF), 0, 0.9f).En(p).Girada(90f, 0f, 0f); m.Toro(5, 20, r, 0.012f); } } break;
                case 2: m.Liza(C(0x6B4A2E), 0).En(0f, 0.13f, 0f); m.Caja(3, 2.60f, 0.26f, 1.60f, 14f); m.Liza(C(0x8C6538), 0); for (int i = 0; i < 6; i++) { m.En(0f, 0.266f, -0.66f + i * 0.265f); m.Bloque(2.56f, 0.012f, 0.245f); } m.Liza(C(0xFFC86A), 0, 1f); for (int i = 0; i < 9; i++) { m.En(-1.20f + i * 0.30f, 0.20f, 0.815f); m.Bola(3, 0.028f); } break;
                case 3: for (int s = -1; s <= 1; s += 2) { m.Liza(C(0xE0B040), 0, 0f, 1f).En(0.75f * s, 0f, 0f); m.Torno(14, 0.001f, 0f, 0.16f, 0f, 0.15f, 0.025f, 0.024f, 0.045f, 0.022f, 0.92f, 0.001f, 0.92f); m.En(0.75f * s, 0.96f, 0f); m.Bola(4, 0.045f); } m.Liza(C(0xB3263A), 0); m.Tubo(8, Malla.Arco(new V3(-0.75f, 0.86f, 0f), new V3(0f, 0.36f, 0f), new V3(0.75f, 0.86f, 0f), 11), t => 0.026f); break;
                case 4: { Tinte c = C(0x7A4A8C); m.Liza(c, 0).En(0f, 0.24f, 0f); m.Caja(4, 1.90f, 0.34f, 0.82f, 7f); m.En(0f, 0.62f, -0.36f).Girada(-9f, 0f, 0f); m.Caja(4, 1.90f, 0.66f, 0.24f, 6f); for (int s = -1; s <= 1; s += 2) { m.En(0.92f * s, 0.42f, 0.02f); m.Caja(4, 0.24f, 0.44f, 0.84f, 5f); m.Liza(c.Por(1.15f), 0).En(0.43f * s, 0.46f, 0.06f); m.Caja(4, 0.82f, 0.18f, 0.66f, 5f); m.Liza(c, 0); } m.Liza(C(0xF2C14E), 0).En(-0.62f, 0.66f, -0.12f).Girada(-20f, 24f, 18f); m.Caja(4, 0.34f, 0.34f, 0.13f, 3f); break; }
                case 5: m.Liza(metal, 0, 0f, 0.9f).En(0f, 0.012f, 0f); m.Torno(18, 0.001f, 0f, 0.20f, 0f, 0.225f, 0.022f, 0.205f, 0.022f, 0.19f, 0.008f, 0.001f, 0.008f); for (int i = 0; i < 5; i++) { float a = i * 1.257f; V3 p = new V3(Mate.Sen(a) * 0.12f, 0.02f, Mate.Cos(a) * 0.12f); m.Liza(C(0xDCEFF2), 0, 0.05f, 0.9f).En(p); m.Torno(9, 0.022f, 0f, 0.030f, 0.075f); m.Liza(i % 2 == 0 ? C(0x6A2E12) : C(0xF2C14E), 0, 0f, 0.7f).En(p); m.Torno(9, 0.0225f, 0.008f, 0.0275f, 0.052f, 0.001f, 0.053f); } break;
                case 6: for (int s = -1; s <= 1; s += 2) { m.Liza(metal, 0, 0f, 0.7f); m.Tubo(8, new V3(1.75f * s, 0f, 0f), new V3(1.75f * s, 2.70f, 0f), 0.045f, 0.040f); m.Liza(negro, 0).En(1.75f * s, 0.03f, 0f); m.Caja(3, 0.46f, 0.06f, 0.46f, 9f); } for (int i = 0; i < 14; i++) for (int j = 0; j < 2; j++) { m.Liza((i + j) % 2 == 0 ? negro : blanco, 0).En(-1.625f + i * 0.25f, 2.28f + j * 0.25f, 0f); m.Bloque(0.25f, 0.25f, 0.03f); } break;
                case 7: Cono(m, 0.72f); break;
                case 18: case 19: Negatoscopio(m, k == 19); break;
                case 20: Coco(m, 0.40f); break;
                case 8: m.Liza(C(0xEDF3F6), 0, 0f, 0.4f).En(0f, 0.44f, 0f); m.Caja(3, 1.40f, 0.88f, 0.70f, 10f); m.Liza(C(0x9FDDF2), 0, 0.25f, 0.9f).En(0f, 0.89f, 0f).Girada(5f, 0f, 0f); m.Bloque(1.30f, 0.03f, 0.60f); m.Liza(C(0x2A6FBF), 0).En(0f, 0.48f, 0.353f); m.Bloque(1.10f, 0.30f, 0.006f); m.Liza(blanco, 0, 0.2f); for (int i = 0; i < 3; i++) { m.En(0f, 0.48f, 0.358f).Girada(0f, 0f, i * 60f); m.Bloque(0.24f, 0.026f, 0.006f); } break;
                case 9: for (int s = -1; s <= 1; s += 2) { m.Liza(C(0x6B4527), 0); m.Tubo(6, new V3(0.36f * s, 0f, -0.05f), new V3(0.36f * s, 1.28f, 0f), 0.026f, 0.024f); } m.Liza(C(0x8C6538), 0).En(0f, 1.02f, 0.022f); m.Caja(3, 0.98f, 0.54f, 0.035f, 14f); m.Liza(uno, 0, 0.25f).En(0f, 1.02f, 0.042f); m.Celda = Atlas.Buscada; m.Cartel(0.90f, 0.45f); break;
                case 10: m.Base(new V3(0f, 0.04f, 0f), Q4.Id, 2.4f); m.Liza(C(0xD7263D), 0, 0.15f, 0.5f).En(0f, 0.012f, 0f); m.Caja(3, 0.030f, 0.014f, 0.070f, 5f); m.Liza(metal, 0, 0f, 1f).En(0f, 0.012f, 0.045f); m.Bloque(0.022f, 0.008f, 0.024f); break;
                case 11: m.Liza(C(0x5A4A42), 0, 0f, 0.2f); m.Torno(14, 0.001f, 0f, 0.27f, 0f, 0.28f, 0.28f, 0.27f, 0.30f, 0.28f, 0.58f, 0.27f, 0.80f, 0.24f, 0.80f, 0.23f, 0.60f, 0.001f, 0.58f); for (int i = 0; i < 7; i++) { float a = i * 2.4f, r = i == 0 ? 0f : 0.11f, h = i == 0 ? 0.34f : 0.20f + 0.05f * (i % 3); m.Liza(i % 2 == 0 ? C(0xFFC23A) : C(0xFF6A1A), 0, 1f).En(Mate.Sen(a) * r, 0.74f, Mate.Cos(a) * r); m.Torno(7, 0.001f, -0.05f, 0.075f, 0.04f, 0.050f, h * 0.55f, 0.001f, h); } break;
                case 12: m.Base(new V3(0f, 0f, 0f), Q4.Id, 2.0f); Dibujar(m, "bebida"); break;
                case 15: m.Base(new V3(0f, 0f, 0f), Q4.Id, 1.9f); Dibujar(m, "hielo"); break;
                case 16: m.Liza(C(0x8C5A34), 0); for (int i = 0; i < 3; i++) { m.En(0f, 0.45f, -0.14f + i * 0.14f); m.Caja(3, 1.70f, 0.045f, 0.12f, 10f); } for (int i = 0; i < 2; i++) { m.En(0f, 0.66f + i * 0.15f, -0.23f - i * 0.03f).Girada(-10f, 0f, 0f); m.Caja(3, 1.70f, 0.11f, 0.040f, 10f); } m.Liza(negro, 0, 0f, 0.4f); for (int s = -1; s <= 1; s += 2) { float x = 0.68f * s; m.Tubo(6, new V3[] { new V3(x, 0f, 0.20f), new V3(x, 0.42f, 0.17f), new V3(x, 0.42f, -0.20f), new V3(x, 0.88f, -0.30f) }, q => 0.024f); m.Tubo(6, new V3(x, 0.42f, -0.18f), new V3(x, 0f, -0.26f), 0.024f, 0.024f); } break;
                case 17:
                    m.Liza(negro, 0, 0f, 0.4f).En(0f, 0.13f, -0.04f); m.Caja(3, 0.17f, 0.05f, 0.76f, 6f); m.Liza(C(0x36E07A), 0, 0.5f).En(0f, 0.159f, -0.04f); m.Bloque(0.11f, 0.006f, 0.60f); for (int z = -1; z <= 1; z += 2) { m.Liza(C(0x101014), 0).En(0f, 0.10f, z * 0.46f).Girada(0f, 0f, 90f); m.Torno(14, 0.001f, -0.024f, 0.100f, -0.024f, 0.100f, 0.024f, 0.001f, 0.024f); }
                    m.Liza(C(0x36E07A), 0, 0f, 0.6f); m.Tubo(7, new V3(0f, 0.16f, 0.44f), new V3(0f, 1.05f, 0.34f), 0.024f, 0.021f); m.Liza(negro, 0); m.Tubo(7, new V3(-0.24f, 1.06f, 0.33f), new V3(0.24f, 1.06f, 0.33f), 0.018f, 0.018f); m.Liza(C(0xFDFED6), 0, 1f).En(0f, 0.94f, 0.385f); m.Bola(3, 0.032f); break;
                default: Paquete(m, 0.40f, 0.30f, 0.32f); break;
            }
        }
    }
}
