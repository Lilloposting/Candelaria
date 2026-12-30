using System;

namespace Cande.Previa
{
    /// <summary>Detalle de superficies: 256 x 256 por capa, se repite. R = cuánto aclara u oscurece (128 no cambia), G = brillo, B = relieve.</summary>
    public static class TexturasHub
    {
        public const int Lado = 256;
        static float Ruido(int x, int y, int per, uint s) { x = (x % per + per) % per; y = (y % per + per) % per; uint h = (uint)(x * 374761393 + y * 668265263) ^ s * 2654435761u; h = (h ^ h >> 13) * 1274126177u; return ((h ^ h >> 16) & 0xFFFF) / 65535f; }
        static float Suave(float x, float y, int per, uint s) { int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y); float u = Mate.Suave(x - ix), v = Mate.Suave(y - iy); return Mate.Mezcla(Mate.Mezcla(Ruido(ix, iy, per, s), Ruido(ix + 1, iy, per, s), u), Mate.Mezcla(Ruido(ix, iy + 1, per, s), Ruido(ix + 1, iy + 1, per, s), u), v); }
        /// <summary>Nubes que calzan en los bordes. x, y de 0 a 1.</summary>
        static float Nube(float x, float y, int per, int oct, uint s) { float r = 0f, a = 0.5f, t = 0f; for (int i = 0; i < oct; i++) { r += Suave(x * per, y * per, per, s + (uint)i) * a; t += a; a *= 0.5f; per *= 2; } return r / t; }
        static float Junta(float v, float ancho) { v -= (float)Math.Floor(v); float d = Math.Min(v, 1f - v); return Mate.Suave(d / ancho); }

        public static byte[] Capa(int capa)
        {
            byte[] r = new byte[Lado * Lado * 4]; for (int y = 0; y < Lado; y++) for (int x = 0; x < Lado; x++)
                {
                    float u = (x + 0.5f) / Lado, v = (y + 0.5f) / Lado, c = 0.5f, g = 0.2f, h = 0.5f; float fino = Ruido(x, y, Lado, 3);
                    switch (capa)
                    {
                        case CapaHub.Concreto: { float n = Nube(u, v, 5, 5, 11); c = 0.5f + (n - 0.5f) * 0.5f + (fino - 0.5f) * 0.05f; g = 0.15f; h = n; break; }
                        case CapaHub.Ladrillo:
                            {
                                float f = v * 8f; int fila = (int)Math.Floor(f); float q = u * 4f + (fila % 2) * 0.5f; int col = (int)Math.Floor(q) % 4; float j = Math.Min(Junta(f, 0.10f), Junta(q, 0.05f)), t = Ruido(col, fila, 97, 5), n = Nube(u, v, 12, 3, 21);
                                c = Mate.Mezcla(0.27f, 0.5f + (t - 0.5f) * 0.24f + (n - 0.5f) * 0.22f, j) + (fino - 0.5f) * 0.05f; g = 0.12f + 0.25f * j * t; h = j * (0.8f + 0.2f * n); break;
                            }
                        case CapaHub.Madera:
                            { float q = u * 4f; int tab = (int)Math.Floor(q); float w = Nube(u, v, 3, 3, (uint)(31 + tab)), veta = Mate.Sen((q * 9f + w * 7f + tab * 3f)) * 0.5f + 0.5f, larga = Nube(u * 1f, v, 32, 2, 41); c = 0.5f + (veta - 0.5f) * 0.2f + (larga - 0.5f) * 0.16f + (Ruido(tab, 0, 50, 7) - 0.5f) * 0.14f; float j = Junta(q, 0.03f); c = Mate.Mezcla(0.24f, c, j); g = 0.35f; h = j; break; }
                        case CapaHub.Metal: { float ray = Suave(u * 3f, v * 128f, 128, 51), n = Nube(u, v, 6, 3, 52); c = 0.5f + (ray - 0.5f) * 0.12f + (n - 0.5f) * 0.18f; g = 0.75f - (n - 0.5f) * 0.6f; h = 0.5f; break; }
                        case CapaHub.Tela: { float a = Mate.Sen(u * Mate.DosPI * 32f), b = Mate.Sen(v * Mate.DosPI * 32f), n = Nube(u, v, 6, 3, 61); c = 0.5f + (a * b) * 0.10f + (n - 0.5f) * 0.18f + (fino - 0.5f) * 0.08f; g = 0.03f; h = a * b * 0.5f + 0.5f; break; }
                        case CapaHub.Baldosa:
                            { float j = Math.Min(Junta(u * 2f, 0.018f), Junta(v * 2f, 0.018f)), n = Nube(u, v, 4, 5, 71), t = Ruido((int)(u * 2f), (int)(v * 2f), 9, 72), sucio = Nube(u, v, 3, 2, 73); c = Mate.Mezcla(0.22f, 0.5f + (n - 0.5f) * 0.32f + (t - 0.5f) * 0.10f, j); g = j * Mate.Limitar(0.95f - Math.Max(0f, sucio - 0.5f) * 1.6f - (n - 0.5f) * 0.4f, 0.25f, 1f); h = j; break; }
                        case CapaHub.Cuero: { float n = Nube(u, v, 24, 3, 81), m = Nube(u, v, 4, 2, 82); c = 0.5f + (n - 0.5f) * 0.20f + (m - 0.5f) * 0.14f; g = 0.45f + (n - 0.5f) * 0.5f; h = n; break; }
                        default: { float n = Nube(u, v, 8, 3, 91); c = 0.5f + (n - 0.5f) * 0.06f; g = 0.4f; break; }
                    }
                    int k = (y * Lado + x) * 4; r[k] = B(c); r[k + 1] = B(g); r[k + 2] = B(h); r[k + 3] = 255;
                }
            return r;
        }
        static byte B(float v) { return (byte)Mate.Limitar((int)(v * 255f + 0.5f), 0, 255); }
    }
}
