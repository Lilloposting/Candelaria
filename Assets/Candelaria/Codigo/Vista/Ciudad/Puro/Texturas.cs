using System;

namespace Cande.Ciudad
{
    /// <summary>Capas del arreglo de texturas de detalle. El color lo pone el vértice; la capa solo aclara, oscurece o destiñe.</summary>
    public static class Capas
    {
        public const int Liso = 0, Ladrillo = 1, Tabla = 2, Estuco = 3, Asfalto = 4, Losa = 5, Hormigon = 6, Pasto = 7, Teja = 8, Zinc = 9, Madera = 10, Roca = 11, Bloque = 12, Agua = 13, Tierra = 14, Hoja = 15, Baldosa = 16, Vidrio = 17, Total = 18;
        /// <summary>Metros que cubre una repetición de cada capa.</summary>
        static readonly float[] metros = { 4f, 2.4f, 2.4f, 5f, 6f, 4f, 6f, 9f, 3f, 2f, 2f, 9f, 3.2f, 8f, 6f, 3f, 2f, 4f };
        public static float PorMetro(int capa) { return 1f / metros[capa]; }
        public static float Metros(int capa) { return metros[capa]; }
    }

    /// <summary>Pinta las capas de detalle en bytes RGBA. RGB: 128 = neutro (multiplica por 2). A: 255 = color del vértice, 0 = gris de mortero.</summary>
    public static class Texturas
    {
        public const int Lado = 256;
        static float Azar2(int x, int y, int s) { uint h = (uint)(x * 374761393 + y * 668265263 + s * 1274126177); h = (h ^ h >> 13) * 1274126177u; h ^= h >> 16; return (h & 0xFFFFFF) / 16777216f; }
        /// <summary>Ruido suave que se repite cada n celdas.</summary>
        static float Ruido(float x, float y, int n, int s)
        {
            int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y); float fx = x - ix, fy = y - iy; fx = fx * fx * (3 - 2 * fx); fy = fy * fy * (3 - 2 * fy); int x0 = ((ix % n) + n) % n, y0 = ((iy % n) + n) % n, x1 = (x0 + 1) % n, y1 = (y0 + 1) % n;
            float a = Azar2(x0, y0, s), b = Azar2(x1, y0, s), c = Azar2(x0, y1, s), d = Azar2(x1, y1, s); return a + (b - a) * fx + (c - a) * fy + (a - b - c + d) * fx * fy;
        }
        /// <summary>Nubes: varias octavas, 0..1, se repite en el borde de la textura.</summary>
        static float Nube(float u, float v, int n, int oct, int s) { float r = 0, a = 0.5f, t = 0; for (int i = 0; i < oct; i++) { r += Ruido(u * n, v * n, n, s + i * 17) * a; t += a; a *= 0.5f; n *= 2; } return r / t; }
        static float Escalon(float a, float b, float v) { return Mate.Suave((v - a) / (b - a)); }
        /// <summary>Distancia al borde más cercano de una celda de ancho 1 (0 en la junta, 0.5 al centro).</summary>
        static float Junta(float v) { v -= (float)Math.Floor(v); return Math.Min(v, 1f - v); }
        /// <summary>Grietas: cerca de cero sobre líneas irregulares.</summary>
        static float Grieta(float u, float v, int n, int s) { return Math.Abs(Nube(u, v, n, 4, s) - 0.5f) * 2f; }

        public static byte[] Capa(int capa)
        {
            byte[] o = new byte[Lado * Lado * 4];
            for (int y = 0; y < Lado; y++) for (int x = 0; x < Lado; x++)
                {
                    float d, a, tinte; Punto(capa, (x + 0.5f) / Lado, (y + 0.5f) / Lado, x, y, out d, out a, out tinte); int i = (y * Lado + x) * 4;
                    // tinte: + tibio, - frío
                    o[i] = B(d * (1f + tinte * 0.10f)); o[i + 1] = B(d); o[i + 2] = B(d * (1f - tinte * 0.10f)); o[i + 3] = B(a);
                }
            return o;
        }
        static byte B(float v) { return (byte)Mate.Limitar((int)(v * 255f + 0.5f), 0, 255); }

        static void Punto(int capa, float u, float v, int x, int y, out float d, out float a, out float tinte)
        {
            a = 1f; tinte = 0f; float g = Azar2(x, y, capa) - 0.5f, n = Nube(u, v, 4, 4, capa * 31);
            switch (capa)
            {
                case Capas.Ladrillo:
                    {
                        float fv = v * 16f; int fila = (int)fv; float fu = u * 8f + (fila & 1) * 0.5f; int col = (int)Math.Floor(fu) % 8; float t = Azar2(col, fila, 5);
                        float j = Math.Min(Junta(fu) * 0.30f, Junta(fv) * 0.15f) * 100f; // cm a la junta
                        float ladr = 0.36f + t * 0.24f + (n - 0.5f) * 0.18f + g * 0.05f; if (t > 0.93f) ladr *= 0.62f; float m = Escalon(0.45f, 1.0f, j); d = Mate.Mezcla(0.50f + g * 0.06f, ladr, m); a = 0.30f + 0.70f * m; tinte = (t - 0.5f) * 1.6f; break;
                    }
                case Capas.Tabla:
                    {
                        float fv = v * 12f; int fila = (int)fv; float p = fv - fila, veta = Nube(u, v * 6f, 8, 3, 70 + fila % 3) - 0.5f; float peladura = Escalon(0.68f, 0.76f, Nube(u, v, 5, 5, 91));
                        d = 0.52f + (Azar2(fila, 3, 9) - 0.5f) * 0.05f + veta * 0.07f + g * 0.02f; d *= 1f - 0.45f * Escalon(0.14f, 0.0f, p) - 0.06f * p; d = Mate.Mezcla(d, d * 0.84f, peladura); a = 1f - 0.16f * peladura; if (Junta(u * 2f + Azar2(fila, 1, 4)) < 0.004f) d *= 0.6f; break;
                    }
                case Capas.Estuco: d = 0.50f + (n - 0.5f) * 0.16f + (Nube(u, v, 24, 2, 7) - 0.5f) * 0.10f + g * 0.05f; tinte = (Nube(u, v, 3, 3, 44) - 0.5f) * 0.8f; if (Grieta(u, v, 5, 202) < 0.012f) d *= 0.86f; break;
                case Capas.Asfalto:
                    {
                        d = 0.48f + (Nube(u, v, 5, 3, 12) - 0.5f) * 0.12f + g * 0.17f + (Azar2(x / 2, y / 2, 8) - 0.5f) * 0.07f; if (Azar2(x, y, 77) > 0.985f) d += 0.16f;
                        float gr = Grieta(u, v, 3, 313), donde = Nube(u, v, 4, 2, 51); if (gr < 0.011f && donde > 0.55f) d *= 0.70f; break;
                    }
                case Capas.Losa:
                    {
                        float fu = u * 2f, fv = v * 2f; int cu = (int)fu, cv = (int)fv; float j = Math.Min(Junta(fu), Junta(fv)) * 200f; float t = Azar2(cu, cv, 21);
                        d = 0.49f + (t - 0.5f) * 0.09f + (n - 0.5f) * 0.15f + g * 0.07f; float mancha = Escalon(0.62f, 0.72f, Nube(u, v, 5, 4, 66)); d *= 1f - 0.10f * mancha; d *= j < 1.4f ? 0.60f : j < 3.4f ? 0.90f : 1f; tinte = 0.35f * (t - 0.5f);
                        if (t > 0.70f && Grieta(u, v, 4, 99) < 0.014f) d *= 0.74f; break;
                    }
                case Capas.Hormigon:
                    {
                        float ju = Junta(u * 2f) * 300f, jv = Junta(v * 2f) * 300f; d = 0.50f + (n - 0.5f) * 0.20f + g * 0.05f; float cho = Escalon(0.55f, 0.95f, Nube(u * 1f, v * 0.25f, 16, 2, 31)); d *= 1f - 0.14f * cho; if (Math.Min(ju, jv) < 2f) d *= 0.78f; if (Math.Abs(Junta(u * 2f + 0.25f) - 0.0f) * 300f < 3.5f && Math.Abs(Junta(v * 2f + 0.25f)) * 300f < 3.5f) d *= 0.7f; break;
                    }
                case Capas.Pasto:
                    {
                        float b = Nube(u, v, 6, 4, 19), c = Nube(u, v, 40, 2, 23); d = 0.50f + (b - 0.5f) * 0.32f + (c - 0.5f) * 0.20f + g * 0.10f; tinte = (Nube(u, v, 5, 3, 81) - 0.5f) * 2.4f; if (Azar2(x, y / 3, 3) > 0.94f) d += 0.07f; break;
                    }
                case Capas.Teja:
                    {
                        float fv = v * 10f; int fila = (int)fv; float p = fv - fila, fu = u * 8f + (fila & 1) * 0.5f; float t = Azar2((int)Math.Floor(fu) % 8, fila, 33); d = 0.46f + (t - 0.5f) * 0.16f + g * 0.05f + 0.08f * p; d *= 1f - 0.42f * Escalon(0.16f, 0f, p); d *= Junta(fu) < 0.035f ? 0.68f : 1f; tinte = (t - 0.5f); break;
                    }
                case Capas.Zinc: { float s = Mate.Sen(u * Mate.DosPI * 10f); d = 0.50f + s * 0.13f + (n - 0.5f) * 0.10f + g * 0.02f; float ox = Escalon(0.62f, 0.75f, Nube(u, v * 0.5f, 6, 4, 61)); d *= 1f - 0.22f * ox; tinte = ox * 2.2f; if (Junta(v) < 0.006f) d *= 0.7f; break; }
                case Capas.Madera:
                    {
                        float fu = u * 8f; int c = (int)fu; float p = Junta(fu), veta = Nube(u * 5f, v, 8, 4, 40 + c); d = 0.48f + (Azar2(c, 2, 9) - 0.5f) * 0.18f + (veta - 0.5f) * 0.28f + g * 0.03f; if (p < 0.05f) d *= 0.52f; tinte = (Azar2(c, 7, 3) - 0.5f) * 0.8f; break;
                    }
                case Capas.Roca: { float f = Grieta(u, v, 4, 71); d = 0.50f + (n - 0.5f) * 0.26f + g * 0.04f; d *= f < 0.05f ? 0.80f : 1f; d += (Nube(u, v, 14, 2, 15) - 0.5f) * 0.10f; break; }
                case Capas.Bloque:
                    {
                        float fv = v * 16f; int fila = (int)fv; float fu = u * 8f + (fila & 1) * 0.5f; float t = Azar2((int)Math.Floor(fu) % 8, fila, 35), j = Math.Min(Junta(fu) * 0.40f, Junta(fv) * 0.20f) * 100f; d = 0.51f + (t - 0.5f) * 0.09f + (n - 0.5f) * 0.10f + g * 0.03f; d *= j < 0.7f ? 0.78f : 1f; break;
                    }
                case Capas.Agua: { float w = Nube(u, v, 6, 3, 5), r = Math.Abs(w - 0.5f) * 2f; d = 0.44f + 0.12f * (Nube(u, v, 3, 2, 9) - 0.5f) + 0.20f * Escalon(0.14f, 0f, r) + 0.02f * g; break; }
                case Capas.Tierra: { d = 0.49f + (n - 0.5f) * 0.26f + g * 0.14f; tinte = (n - 0.5f) * 1.2f; if (Azar2(x / 3, y / 3, 6) > 0.965f) d += 0.14f; break; }
                case Capas.Hoja: { float c = Nube(u, v, 10, 3, 27); d = 0.48f + Escalon(0.40f, 0.62f, c) * 0.13f - Escalon(0.45f, 0.30f, c) * 0.16f + g * 0.05f; tinte = (c - 0.5f) * 1.4f; break; }
                case Capas.Baldosa:
                    {
                        float fu = u * 10f, fv = v * 10f; float t = Azar2((int)fu, (int)fv, 45), j = Math.Min(Junta(fu), Junta(fv)); d = 0.50f + (t - 0.5f) * 0.14f + (n - 0.5f) * 0.10f + g * 0.04f; if (j < 0.05f) d *= 0.72f; tinte = (t - 0.5f) * 0.6f; break;
                    }
                case Capas.Vidrio: { float r = Mate.Uno((u + v) - (float)Math.Floor(u + v)); d = 0.46f + 0.12f * Escalon(0.30f, 0.34f, r) * Escalon(0.52f, 0.48f, r) + 0.06f * Escalon(0.60f, 0.62f, r) * Escalon(0.68f, 0.66f, r) + (n - 0.5f) * 0.05f; break; }
                default: d = 0.50f + (n - 0.5f) * 0.05f + g * 0.03f; break;
            }
        }
    }
}
