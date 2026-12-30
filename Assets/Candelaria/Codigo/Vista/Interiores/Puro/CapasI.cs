using System;

namespace Cande.Interiores
{
    /// <summary>Capas del detalle (256 x 256, se repiten cada metro con Esc = 1). rgb gris 0.5 = no cambia el color del vértice; alfa = brillo de la superficie. Desde Lamina en adelante son hojas del atlas de dibujos.</summary>
    public static class CapaI
    {
        public const int Liso = 0, Baldosa = 1, Azulejo = 2, Madera = 3, Ladrillo = 4, Concreto = 5, Metal = 6, Tela = 7, CieloFalso = 8, Terrazo = 9, Cuero = 10, Pasto = 11, Cortina = 12, Carton = 13, Alfombra = 14, Yeso = 15, Plastico = 16, Tablas = 17, Total = 18, Lamina = 32;
        public const int Lado = 256;

        static float Fr(float v) { return v - (float)Math.Floor(v); }
        static uint H(int x, int y, int s) { uint h = (uint)(x * 374761393 + y * 668265263 + s * 1442695041); h = (h ^ h >> 13) * 1274126177u; return h ^ h >> 16; }
        static float R(int x, int y, int s) { return (H(x, y, s) & 0xFFFF) / 65535f; }
        /// <summary>Ruido suave que se repite cada n celdas.</summary>
        static float Ru(float u, float v, int n, int s) { float x = u * n, y = v * n; int i = (int)Math.Floor(x), j = (int)Math.Floor(y); float a = Mate.Suave(x - i), b = Mate.Suave(y - j); int i1 = (i + 1) % n, j1 = (j + 1) % n; i %= n; j %= n; return Mate.Mezcla(Mate.Mezcla(R(i, j, s), R(i1, j, s), a), Mate.Mezcla(R(i, j1, s), R(i1, j1, s), a), b); }
        static float Nube(float u, float v, int n, int s) { return Ru(u, v, n, s) * 0.55f + Ru(u, v, n * 2, s + 1) * 0.28f + Ru(u, v, n * 4, s + 2) * 0.17f; }
        static float Raya(float d, float g) { return Mate.Uno((g - Math.Abs(d)) * 256f * 0.8f + 0.5f); }

        /// <summary>RGBA de una capa, fila 0 abajo.</summary>
        public static byte[] Hacer(int capa)
        {
            int l = Lado; byte[] b = new byte[l * l * 4]; for (int j = 0; j < l; j++) for (int i = 0; i < l; i++)
                {
                    float u = (i + 0.5f) / l, v = (j + 0.5f) / l, g = 0.5f, a = 0.1f, r = 1f, z = 1f;
                    switch (capa)
                    {
                        case Liso: g = 0.5f + (R(i, j, 1) - 0.5f) * 0.012f; a = 0.12f; break;
                        case Baldosa: { float x = u * 2f, y = v * 2f; int c = (int)x, d = (int)y; float fx = Fr(x), fy = Fr(y), m = Math.Max(Raya(Math.Min(fx, 1f - fx) * 0.5f, 0.006f), Raya(Math.Min(fy, 1f - fy) * 0.5f, 0.006f)); g = 0.5f + (R(c, d, 7) - 0.5f) * 0.05f + (Nube(u, v, 5, 3) - 0.5f) * 0.05f; g = Mate.Mezcla(g, 0.33f, m); a = Mate.Mezcla(0.75f, 0.15f, m); break; }
                        case Azulejo: { float y = v * 10f; int d = (int)y; float x = u * 5f + (d % 2) * 0.5f; int c = (int)x % 5; float fx = Fr(x), fy = Fr(y), m = Math.Max(Raya(Math.Min(fx, 1f - fx) * 0.2f, 0.0045f), Raya(Math.Min(fy, 1f - fy) * 0.1f, 0.0045f)); g = 0.5f + (R(c, d, 11) - 0.5f) * 0.07f + (0.5f - fy) * -0.03f; g = Mate.Mezcla(g, 0.36f, m); a = Mate.Mezcla(0.6f, 0.05f, m); break; }
                        case Madera: { float y = v * 4f; int d = (int)y; float fy = Fr(y), x = Fr(u + R(d, 0, 21)); float w = Ru(x, v, 4, 23 + d) * 0.6f; float f = Fr(y * 1.7f + w * 2.2f + d * 0.37f); f = Math.Abs(f - 0.5f) * 2f; g = 0.46f + (R(d, 1, 25) - 0.5f) * 0.09f + f * 0.05f + (Ru(x, v, 64, 27) - 0.5f) * 0.05f; float t = Math.Abs(x - 0.5f), m = Math.Max(Raya(Math.Min(fy, 1f - fy) * 0.25f, 0.004f), Raya(t, 0.003f)); g = Mate.Mezcla(g, 0.24f, m); a = 0.34f; break; }
                        case Ladrillo: { float y = v * 12f; int d = (int)y; float x = u * 4f + (d % 2) * 0.5f; int c = (int)x % 4; float fx = Fr(x), fy = Fr(y), m = Math.Max(Raya(Math.Min(fx, 1f - fx) * 0.25f, 0.006f), Raya(Math.Min(fy, 1f - fy) / 12f, 0.006f)); float n = R(c, d, 31); g = 0.42f + n * 0.17f + (Nube(u, v, 16, 33) - 0.5f) * 0.10f; r = 1f + (R(c, d, 35) - 0.5f) * 0.12f; g = Mate.Mezcla(g, 0.62f, m * 0.75f); a = 0.03f; break; }
                        case Concreto: { g = 0.46f + (Nube(u, v, 4, 41) - 0.5f) * 0.20f + (R(i, j, 43) - 0.5f) * 0.05f; a = 0.10f; break; }
                        case Metal: { g = 0.5f + (R(0, j, 51) - 0.5f) * 0.05f + (Ru(u, v, 3, 53) - 0.5f) * 0.06f; a = 0.7f; break; }
                        case Tela: { float x = Fr(u * 64f), y = Fr(v * 64f); g = 0.46f + (((int)(u * 64f) + (int)(v * 64f)) % 2 == 0 ? x : y) * 0.07f + (Nube(u, v, 6, 61) - 0.5f) * 0.07f; a = 0f; break; }
                        case CieloFalso: { float x = u * 2f, y = v * 2f, fx = Fr(x), fy = Fr(y), m = Math.Max(Raya(Math.Min(fx, 1f - fx) * 0.5f, 0.011f), Raya(Math.Min(fy, 1f - fy) * 0.5f, 0.011f)); float p = Ru(u, v, 84, 71) > 0.82f ? 0.09f : 0f; g = 0.5f - p + (R((int)x, (int)y, 73) - 0.5f) * 0.03f; g = Mate.Mezcla(g, 0.56f, m); a = 0f; break; }
                        case Terrazo: { float q = Ru(u, v, 40, 81), q2 = Ru(u, v, 52, 83); g = 0.5f + (Nube(u, v, 3, 85) - 0.5f) * 0.05f; if (q > 0.78f) { g = 0.36f; r = 1.08f; } else if (q2 > 0.80f) { g = 0.62f; } else if (q < 0.17f) { g = 0.45f; z = 1.1f; r = 0.92f; } a = 0.8f; break; }
                        case Cuero: { g = 0.48f + (Ru(u, v, 48, 91) - 0.5f) * 0.07f + (Nube(u, v, 3, 93) - 0.5f) * 0.08f; a = 0.42f; break; }
                        case Pasto: { g = 0.42f + (Ru(u, v, 70, 101) - 0.5f) * 0.34f + (Nube(u, v, 4, 103) - 0.5f) * 0.18f; a = 0f; break; }
                        case Cortina: { float y = Fr(v * 10f), k = Mate.Sen(y * Mate.PI); g = 0.34f + k * 0.22f - (y > 0.93f ? 0.12f : 0f) + (R(i, (int)(v * 10f), 111) - 0.5f) * 0.02f; a = 0.45f; break; }
                        case Carton: { g = 0.5f + (Nube(u, v, 8, 121) - 0.5f) * 0.09f + (R(i / 2, 0, 123) - 0.5f) * 0.03f; a = 0f; break; }
                        case Alfombra: { g = 0.45f + (R(i, j, 131) - 0.5f) * 0.18f + (Nube(u, v, 5, 133) - 0.5f) * 0.08f; a = 0f; break; }
                        case Yeso: { g = 0.5f + (Nube(u, v, 3, 141) - 0.5f) * 0.05f + (Ru(u, v, 60, 143) - 0.5f) * 0.025f; a = 0.03f; break; }
                        case Plastico: { g = 0.5f + (Nube(u, v, 2, 151) - 0.5f) * 0.03f; a = 0.5f; break; }
                        case Tablas: { float x = u * 7f; int c = (int)x; float fx = Fr(x), f = Math.Abs(Fr(Ru(u, v, 3, 161 + c) * 3f + v * 0.6f) - 0.5f); g = 0.45f + (R(c, 0, 163) - 0.5f) * 0.12f + f * 0.07f; float m = Raya(Math.Min(fx, 1f - fx) / 7f, 0.006f); g = Mate.Mezcla(g, 0.16f, m); a = 0.08f; break; }
                    }
                    int k0 = (j * l + i) * 4; b[k0] = Q(g * r); b[k0 + 1] = Q(g); b[k0 + 2] = Q(g * z); b[k0 + 3] = Q(a);
                }
            return b;
        }
        static byte Q(float v) { return (byte)Mate.Limitar((int)(v * 255f + 0.5f), 0, 255); }
    }
}
