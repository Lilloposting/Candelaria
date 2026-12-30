using System;
using System.Collections.Generic;

namespace Cande.Ciudad
{
    /// <summary>Mapa de luz de la noche, visto desde arriba: cuánta luz de faroles, letreros y puertas llega a cada metro del suelo. El shader lo lee una vez por píxel: pozos de luz sin luces de verdad.</summary>
    public sealed class MapaLuz
    {
        /// <summary>La textura guarda raíz(luz / Maximo) para no perder los tonos oscuros.</summary>
        public const float Maximo = 6f; public readonly int Ancho, Alto; public readonly V2 Min; public readonly float Paso; public readonly byte[] Rgba; readonly float[] suma; readonly List<FocoC> focos;
        public MapaLuz(V2 min, V2 max, List<FocoC> f, float paso = 1f) { Min = min; Paso = paso; Ancho = (int)((max.X - min.X) / paso) + 1; Alto = (int)((max.Z - min.Z) / paso) + 1; Rgba = new byte[Ancho * Alto * 4]; suma = new float[Ancho * Alto * 3]; focos = f; }
        /// <summary>Vuelve a pintar todo. prendida[z] = la zona z tiene luz.</summary>
        public void Pintar(bool[] prendida)
        {
            Array.Clear(suma, 0, suma.Length); foreach (FocoC f in focos)
            {
                if (prendida != null && f.Zona >= 0 && f.Zona < prendida.Length && !prendida[f.Zona]) continue; float r = f.Radio, R = Lineal(Tinta.R(f.Color)) * f.Fuerza, G = Lineal(Tinta.G(f.Color)) * f.Fuerza, B = Lineal(Tinta.B(f.Color)) * f.Fuerza; int x0 = Math.Max(0, (int)((f.Pos.X - r - Min.X) / Paso)), x1 = Math.Min(Ancho - 1, (int)((f.Pos.X + r - Min.X) / Paso) + 1), z0 = Math.Max(0, (int)((f.Pos.Z - r - Min.Z) / Paso)), z1 = Math.Min(Alto - 1, (int)((f.Pos.Z + r - Min.Z) / Paso) + 1); float inv = 1f / (r * r);
                for (int z = z0; z <= z1; z++) for (int x = x0; x <= x1; x++) { float dx = Min.X + (x + 0.5f) * Paso - f.Pos.X, dz = Min.Z + (z + 0.5f) * Paso - f.Pos.Z, q = 1f - (dx * dx + dz * dz) * inv; if (q <= 0f) continue; q = q * q * (0.22f + 0.78f * q * q * q); int i = (z * Ancho + x) * 3; suma[i] += R * q; suma[i + 1] += G * q; suma[i + 2] += B * q; }
            }
            for (int i = 0, j = 0; i < suma.Length; i += 3, j += 4) { Rgba[j] = Cod(suma[i]); Rgba[j + 1] = Cod(suma[i + 1]); Rgba[j + 2] = Cod(suma[i + 2]); Rgba[j + 3] = 255; }
        }
        static byte Cod(float v) { return (byte)Mate.Limitar((int)(Math.Sqrt(Math.Min(v, Maximo) / Maximo) * 255f + 0.5f), 0, 255); }
        static float Lineal(float c) { return c <= 0.04045f ? c / 12.92f : (float)Math.Pow((c + 0.055f) / 1.055f, 2.4); }
        /// <summary>Luz lineal que llega a un punto del suelo.</summary>
        public void En(V2 p, out float r, out float g, out float b) { int x = Mate.Limitar((int)((p.X - Min.X) / Paso), 0, Ancho - 1), z = Mate.Limitar((int)((p.Z - Min.Z) / Paso), 0, Alto - 1), i = (z * Ancho + x) * 3; r = suma[i]; g = suma[i + 1]; b = suma[i + 2]; }
    }

    /// <summary>Lo que se ve más allá del límite: lomas bajas con pinos que tapan el borde del mapa. La cordillera (nieve, casas encendidas) la pinta el cielo de SistemaAtmosfera: acá no puede pasar de unos 6 grados o tapa la salida del sol.</summary>
    public static class Horizonte
    {
        static float Ruido(float a, float t, int s) { return Suelo.Mancha(a * t + s * 17.3f, s * 9.1f, 1f); }
        public static void Hacer(Malla m, V2 a, V2 b)
        {
            m.M = Marco.Mundo; V2 c = (a + b) * 0.5f, t = (b - a) * 0.5f; const int n = 120; float[] sale = { -6f, 26f, 70f, 130f, 210f, 320f, 460f, 640f, 860f, 1120f }; V3[,] g = new V3[sale.Length, n + 1]; uint[,] col = new uint[sale.Length, n + 1]; Azar az = new Azar(77);
            for (int i = 0; i <= n; i++)
            {
                int ii = i % n; float ang = ii * Mate.DosPI / n; V2 d = Mate.Dir(ang); float k = Math.Min(t.X / Math.Max(1e-4f, Math.Abs(d.X)), t.Z / Math.Max(1e-4f, Math.Abs(d.Z))); V2 borde = c + d * k; float este = Mate.Uno(d.X * 0.9f + d.Z * 0.35f), oeste = Mate.Uno(-d.X); float amp = 55f + este * 45f + Mate.Uno(d.Z) * 20f + oeste * 20f; float p = Suelo.Mancha(ii * 0.5f, 3f, 1f) * 0.45f + Suelo.Mancha(ii * 0.21f + 40f, 9f, 1f) * 0.55f;
                for (int j = 0; j < sale.Length; j++)
                {
                    float s = sale[j], u = s <= 0 ? 0 : s / 1120f, sube = Mate.Suave(Mate.Uno((s - 10f) / 760f)), rug = (Suelo.Mancha(borde.X * 0.02f + j * 3.1f, borde.Z * 0.02f + j * 1.7f, 1f) - 0.5f); float h = s <= 0f ? -0.3f : 3f + amp * sube * (0.50f + 0.85f * p) + rug * (8f + amp * 0.16f * u * 4f); if (j == sale.Length - 1) h *= 0.72f; V2 q = borde + d * s; g[j, i] = q.Con(s <= 0f ? -0.3f : Math.Max(0.5f, h));
                    uint v = Tinta.Mezcla(Tinta.H(0x7c8a50), Tinta.H(0x6a6f58), Mate.Uno(u * 1.6f)); v = Tinta.Mezcla(v, Tinta.H(0x7f7a78), Mate.Uno((h - 60f) / 110f)); col[j, i] = v;
                }
            }
            for (int j = 0; j < sale.Length - 1; j++) for (int i = 0; i < n; i++) { V3 p0 = g[j, i], p1 = g[j, i + 1], q0 = g[j + 1, i], q1 = g[j + 1, i + 1]; int capa = j < 4 ? Capas.Liso : Capas.Liso; if (((i + j) & 1) == 0) { Uno(m, p0, q0, q1, col[j, i], col[j + 1, i], capa); Uno(m, p0, q1, p1, col[j, i], col[j + 1, i + 1], capa); } else { Uno(m, p0, q0, p1, col[j, i], col[j + 1, i], capa); Uno(m, p1, q0, q1, col[j, i + 1], col[j + 1, i + 1], capa); } }
            for (int k = 0; k < 1500; k++) { int i = az.Entre(0, n), j = az.Entre(1, 6); V3 p = V3.Mezcla(V3.Mezcla(g[j, i], g[j, i + 1], 0.5f), V3.Mezcla(g[j + 1, i], g[j + 1, i + 1], 0.5f), 0.5f); float u = az.F(), v = az.F(); p = V3.Mezcla(V3.Mezcla(g[j, i], g[j, i + 1], u), V3.Mezcla(g[j + 1, i], g[j + 1, i + 1], u), v); if (p.Y > 150f) continue; float h = az.Entre(9f, 17f) * (1f + j * 0.12f); m.Cilindro(p.X, p.Y - 1.5f, p.Z, h * 0.27f, 0f, h, 4, Pinta.De(Tinta.Vario(Tinta.H(0x3a6b48), az, 0.16f), 0, 0.04f), false); }
        }
        static void Uno(Malla m, V3 a, V3 b, V3 c, uint ca, uint cb, int capa) { V3 n = Malla.Cruz(b - a, c - a); if (n.Y < 0) { V3 t = b; b = c; c = t; } m.Tri(a, b, c, Pinta.De(Tinta.Mezcla(ca, cb, 0.5f), capa, 0.04f)); }
    }
}
