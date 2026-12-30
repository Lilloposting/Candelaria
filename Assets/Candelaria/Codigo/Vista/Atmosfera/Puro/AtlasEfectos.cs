using System;

namespace Cande.Vista
{
    /// <summary>
    /// Todas las figuras de los efectos en una sola textura de 8 x 8 casillas, dibujadas por fórmula. El color es la sombra (claro adentro, contorno oscuro tipo caricatura) y el alfa la forma.
    /// </summary>
    public static class AtlasEfectos
    {
        public const int Lado = 8, Pixeles = 64;
        public const int Halo = 0, Bola = 1, Humo = 2, Estrella = 3, Corazon = 4, Nota = 5, Nota2 = 6, Zeta = 7, Billete = 8, Destello = 9, Anillo = 10, Gota = 11, Papel = 12, Pelo = 13, Impacto = 14, Rayas = 15, Vena = 16, Exclama = 17, Burbuja = 18, Mancha = 19, Rayo = 20, Polilla = 21, Corona = 22, Raya = 23, Vidrio = 24, Mas = 25, Pregunta = 26, Hoja = 27, Humo2 = 28, Poza = 29, Cono = 30, Remolino = 31, Digito = 32, Menos = 42, Ja = 43, Piedra = 44, Palma = 45, Tijera = 46, Torta = 47, Flecha = 48, Ultima = 48;

        static float Dist(float x, float y) { return (float)Math.Sqrt(x * x + y * y); }
        static float Seg(float x, float y, float ax, float ay, float bx, float by) { float dx = bx - ax, dy = by - ay, l = dx * dx + dy * dy, t = l < 1e-6f ? 0f : Mate.Uno(((x - ax) * dx + (y - ay) * dy) / l); return Dist(x - ax - dx * t, y - ay - dy * t); }
        static float Linea(float x, float y, float[] p) { float d = 9f; for (int i = 0; i + 3 < p.Length; i += 2) d = Math.Min(d, Seg(x, y, p[i], p[i + 1], p[i + 2], p[i + 3])); return d; }
        static float Caja(float x, float y, float w, float h, float r) { float qx = Math.Abs(x) - w + r, qy = Math.Abs(y) - h + r; return Dist(Math.Max(qx, 0f), Math.Max(qy, 0f)) + Math.Min(Math.Max(qx, qy), 0f) - r; }
        /// <summary>Distancia con signo a un polígono cualquiera.</summary>
        static float Poli(float x, float y, float[] p)
        {
            float d = 99f; bool dentro = false; int n = p.Length / 2; for (int i = 0, j = n - 1; i < n; j = i++) { float ax = p[i * 2], ay = p[i * 2 + 1], bx = p[j * 2], by = p[j * 2 + 1]; d = Math.Min(d, Seg(x, y, ax, ay, bx, by)); if ((ay > y) != (by > y) && x < (bx - ax) * (y - ay) / (by - ay) + ax) dentro = !dentro; }
            return dentro ? -d : d;
        }
        static float[] Puntas(int n, float r1, float r2, float giro) { float[] p = new float[n * 4]; for (int i = 0; i < n * 2; i++) { float a = giro + i * Mate.PI / n, r = (i & 1) == 0 ? r1 : r2; p[i * 2] = Mate.Sen(a) * r; p[i * 2 + 1] = Mate.Cos(a) * r; } return p; }
        static float[] Elipse(float cx, float cy, float a, float b) { float[] p = new float[34]; for (int i = 0; i <= 16; i++) { float t = i * Mate.DosPI / 16f; p[i * 2] = cx + Mate.Cos(t) * a; p[i * 2 + 1] = cy + Mate.Sen(t) * b; } return p; }
        static readonly float[] ParCorazon = HacerCorazon();
        static float[] HacerCorazon() { float[] p = new float[64]; for (int i = 0; i < 32; i++) { double t = i * Math.PI / 16; p[i * 2] = (float)(16 * Math.Pow(Math.Sin(t), 3)) * 0.047f; p[i * 2 + 1] = (float)(13 * Math.Cos(t) - 5 * Math.Cos(2 * t) - 2 * Math.Cos(3 * t) - Math.Cos(4 * t)) * 0.047f + 0.08f; } return p; }
        static readonly float[][][] Digitos = {
            new[] { Elipse(0f, 0f, 0.38f, 0.66f) }, new[] { new[] { -0.26f, 0.42f, 0.06f, 0.70f, 0.06f, -0.68f } }, new[] { new[] { -0.38f, 0.38f, -0.28f, 0.60f, 0f, 0.70f, 0.28f, 0.60f, 0.38f, 0.34f, 0.28f, 0.04f, -0.40f, -0.66f, 0.42f, -0.66f } },
            new[] { new[] { -0.36f, 0.56f, -0.08f, 0.70f, 0.24f, 0.62f, 0.35f, 0.36f, 0.20f, 0.10f, -0.05f, 0.04f, 0.26f, -0.05f, 0.40f, -0.32f, 0.26f, -0.60f, -0.08f, -0.70f, -0.38f, -0.55f } }, new[] { new[] { 0.18f, -0.68f, 0.18f, 0.68f, -0.42f, -0.24f, 0.44f, -0.24f } },
            new[] { new[] { 0.34f, 0.67f, -0.27f, 0.67f, -0.33f, 0.10f, 0f, 0.17f, 0.30f, 0.05f, 0.40f, -0.26f, 0.28f, -0.57f, -0.02f, -0.70f, -0.37f, -0.57f } }, new[] { new[] { 0.26f, 0.68f, -0.10f, 0.48f, -0.34f, 0.08f, -0.38f, -0.28f }, Elipse(0.01f, -0.30f, 0.38f, 0.38f) }, new[] { new[] { -0.38f, 0.67f, 0.40f, 0.67f, -0.10f, -0.68f } },
            new[] { Elipse(0f, 0.35f, 0.31f, 0.33f), Elipse(0f, -0.33f, 0.38f, 0.36f) }, new[] { new[] { -0.26f, -0.68f, 0.10f, -0.48f, 0.34f, -0.08f, 0.38f, 0.28f }, Elipse(-0.01f, 0.30f, 0.38f, 0.38f) } };
        static float Trazos(float x, float y, float[][] t) { float d = 9f; foreach (float[] p in t) d = Math.Min(d, Linea(x, y, p)); return d; }
        static float Blob(float x, float y, int s, float r, float rugoso) { float a = (float)Math.Atan2(y, x), k = 0f; for (int i = 2; i < 7; i++) k += Mate.Sen(a * i + s * 1.7f * i) / i; return Dist(x, y) - r * (1f + rugoso * k); }

        /// <summary>Textura RGBA completa. La fila 0 es la de abajo, como la espera Unity.</summary>
        public static byte[] Crear()
        {
            int n = Lado * Pixeles; byte[] o = new byte[n * n * 4]; float px = 2f / Pixeles;
            for (int c = 0; c < Lado * Lado; c++) for (int j = 0; j < Pixeles; j++) for (int i = 0; i < Pixeles; i++)
                    {
                        float x = (i + 0.5f) * px - 1f, y = (j + 0.5f) * px - 1f, som, alf; Figura(c, x * 1.06f, y * 1.06f, out som, out alf); if (i == 0 || j == 0 || i == Pixeles - 1 || j == Pixeles - 1) alf = 0f;
                        int k = (((c / Lado) * Pixeles + j) * n + (c % Lado) * Pixeles + i) * 4; byte b = (byte)(Mate.Uno(som) * 255f); o[k] = o[k + 1] = o[k + 2] = b; o[k + 3] = (byte)(Mate.Uno(alf) * 255f + 0.5f);
                    }
            return o;
        }
        /// <summary>Relleno claro con contorno oscuro, a partir de una distancia con signo.</summary>
        static void Dibujo(float d, float borde, out float som, out float alf) { alf = Mate.Uno(0.5f - d / 0.05f); som = 0.10f + 0.90f * Mate.Uno((-d - borde) / 0.05f + 0.5f); }

        static void Figura(int c, float x, float y, out float som, out float alf)
        {
            som = 1f; alf = 0f; float r = Dist(x, y), a = (float)Math.Atan2(y, x);
            switch (c)
            {
                case Halo: { float k = Mate.Uno(1f - r); alf = k * k * (0.45f + 0.55f * k * k); break; }
                case Bola: alf = Mate.Uno((0.92f - r) / 0.12f); som = 0.78f + 0.22f * Mate.Uno(0.5f + (y - x) * 0.6f); break;
                case Humo: case Humo2: { float d = 9f; int q = c == Humo ? 0 : 3; for (int i = 0; i < 6; i++) { float t = i * 1.047f + q, rr = 0.36f + 0.08f * Mate.Sen(i * 2.3f + q); d = Math.Min(d, Dist(x - Mate.Cos(t) * 0.40f, y - Mate.Sen(t) * 0.36f) - rr); } d = Math.Min(d, r - 0.45f); alf = Mate.Uno(-d / 0.16f + 0.05f); som = 0.80f + 0.20f * Mate.Uno(0.5f + y * 0.8f - x * 0.25f); break; }
                case Estrella: Dibujo(Poli(x, y, Puntas(5, 0.84f, 0.40f, 0f)) - 0.07f, 0.12f, out som, out alf); break;
                case Corazon: Dibujo(Poli(x, y, ParCorazon) - 0.05f, 0.12f, out som, out alf); if (Dist(x + 0.34f, y - 0.36f) < 0.13f) som = 1f; else som *= 0.90f; break;
                case Nota: case Nota2:
                    {
                        float d; if (c == Nota) { d = Dist((x + 0.22f) * 0.85f, (y + 0.55f) * 1.15f) - 0.24f; d = Math.Min(d, Seg(x, y, 0.02f, -0.5f, 0.02f, 0.70f) - 0.07f); d = Math.Min(d, Linea(x, y, new[] { 0.02f, 0.70f, 0.20f, 0.42f, 0.45f, 0.30f, 0.42f, 0.02f }) - 0.08f); }
                        else { d = Math.Min(Dist((x + 0.48f) * 0.85f, (y + 0.55f) * 1.15f), Dist((x - 0.36f) * 0.85f, (y + 0.42f) * 1.15f)) - 0.21f; d = Math.Min(d, Seg(x, y, -0.28f, -0.5f, -0.28f, 0.52f) - 0.06f); d = Math.Min(d, Seg(x, y, 0.56f, -0.38f, 0.56f, 0.66f) - 0.06f); d = Math.Min(d, Seg(x, y, -0.28f, 0.52f, 0.56f, 0.66f) - 0.11f); }
                        Dibujo(d - 0.07f, 0.07f, out som, out alf); break;
                    }
                case Zeta: Dibujo(Linea(x, y, new[] { -0.45f, 0.55f, 0.45f, 0.55f, -0.45f, -0.55f, 0.45f, -0.55f }) - 0.24f, 0.11f, out som, out alf); break;
                case Billete: { float d = Caja(x, y, 0.90f, 0.48f, 0.08f); Dibujo(d, 0.07f, out som, out alf); if (d < -0.10f) { float m = Math.Min(Math.Abs(Dist(x, y) - 0.22f), Math.Abs(Caja(x, y, 0.72f, 0.32f, 0.05f))); if (m < 0.035f) som = 0.62f; } break; }
                case Destello: { float d = (float)(Math.Pow(Math.Abs(x), 0.55) + Math.Pow(Math.Abs(y), 0.55)); alf = Mate.Uno((0.98f - d) / 0.22f); alf = Math.Max(alf, Mate.Uno(1f - r * 1.6f) * 0.7f); break; }
                case Anillo: { float d = Math.Abs(r - 0.80f); alf = Mate.Uno(1f - d / 0.15f); alf *= alf; alf = Math.Max(alf, r < 0.8f ? 0.18f * r * r : 0f); break; }
                case Gota: { float d = y > -0.2f ? Poli(x, y, new[] { 0f, 0.85f, 0.42f, -0.16f, -0.42f, -0.16f }) : 9f; d = Math.Min(d, Dist(x, y + 0.32f) - 0.44f); alf = Mate.Uno(0.5f - d / 0.08f); som = Dist(x + 0.14f, y + 0.22f) < 0.12f ? 1f : 0.86f; break; }
                case Papel: alf = Mate.Uno(0.5f - Caja(x, y, 0.55f, 0.85f, 0.08f) / 0.06f); som = 0.85f + 0.15f * y; break;
                case Pelo: { float k = 0.22f * Mate.Sen(y * 2.2f), w = 0.13f * Mate.Uno(1.05f - Math.Abs(y)); alf = Mate.Uno(0.5f - (Math.Abs(x - k) - w) / 0.07f) * (Math.Abs(y) < 0.95f ? 1f : 0f); som = 0.85f; break; }
                case Impacto: { float d = Poli(x, y, Puntas(9, 0.92f, 0.52f, 0.2f)); Dibujo(d - 0.02f, 0.11f, out som, out alf); break; }
                case Rayas: { float m = Math.Abs(((a / 0.42f) % 1f + 1f) % 1f - 0.5f); bool lado = Math.Abs(a) < 1.0f; alf = lado && r > 0.35f && r < 0.95f ? Mate.Uno((0.24f - m) / 0.08f) * Mate.Uno((0.95f - r) / 0.1f) : 0f; break; }
                case Vena: { float ax = Math.Abs(x), ay = Math.Abs(y), d = Math.Abs(Dist(ax - 0.78f, ay - 0.78f) - 0.55f); if (ax > 0.80f || ay > 0.80f) d = 9f; Dibujo(d - 0.13f, 0.045f, out som, out alf); break; }
                case Exclama: { float d = Poli(x, y, new[] { -0.17f, 0.80f, 0.17f, 0.80f, 0.09f, -0.22f, -0.09f, -0.22f }) - 0.07f; d = Math.Min(d, Dist(x, y + 0.62f) - 0.20f); Dibujo(d, 0.08f, out som, out alf); break; }
                case Pregunta: { float d = Linea(x, y, new[] { -0.36f, 0.42f, -0.22f, 0.68f, 0.06f, 0.74f, 0.32f, 0.58f, 0.32f, 0.28f, 0.06f, 0.06f, 0f, -0.18f }) - 0.17f; d = Math.Min(d, Dist(x, y + 0.62f) - 0.20f); Dibujo(d, 0.08f, out som, out alf); break; }
                case Burbuja: { float b = Mate.Uno(1f - Math.Abs(r - 0.78f) / 0.10f); alf = Math.Max(b * 0.9f, r < 0.8f ? 0.14f : 0f); alf = Math.Max(alf, Mate.Uno((0.16f - Dist(x + 0.32f, y - 0.36f)) / 0.06f)); break; }
                case Mancha: { float d = Blob(x, y, 3, 0.66f, 0.30f); d = Math.Min(d, Dist(x - 0.72f, y - 0.52f) - 0.13f); d = Math.Min(d, Dist(x + 0.66f, y + 0.62f) - 0.16f); alf = Mate.Uno(0.5f - d / 0.07f); som = Dist(x + 0.2f, (y - 0.28f) * 1.8f) < 0.24f ? 1f : 0.55f; break; }
                case Rayo: Dibujo(Poli(x, y, new[] { 0.10f, 0.90f, -0.46f, -0.10f, -0.06f, -0.10f, -0.22f, -0.90f, 0.46f, 0.18f, 0.06f, 0.18f, 0.34f, 0.90f }), 0.08f, out som, out alf); break;
                case Polilla: { float ax = Math.Abs(x), d = Dist((ax - 0.42f) * 0.9f, (y - 0.16f) * 1.2f) - 0.36f; d = Math.Min(d, Dist((ax - 0.30f) * 1.1f, (y + 0.30f) * 1.1f) - 0.24f); d = Math.Min(d, Seg(x, y, 0f, 0.35f, 0f, -0.4f) - 0.08f); alf = Mate.Uno(0.5f - d / 0.08f); som = ax < 0.08f ? 0.45f : 0.95f; break; }
                case Corona: { float alto = 0.35f + 0.45f * Math.Abs(Mate.Sen(x * 9f)), ab = -0.80f + x * x * 0.25f, k = Mate.Uno((y - ab) / 0.12f) * Mate.Uno((ab + alto * (1f - x * x * 0.7f) - y) / 0.2f + 0.3f); alf = Math.Abs(x) < 0.92f ? k * 0.85f : 0f; break; }
                case Raya: alf = Mate.Uno(1f - Math.Abs(x)) * Mate.Uno((1f - Math.Abs(y)) * 1.6f); alf *= alf; break;
                case Vidrio: { float d = Poli(x, y, new[] { -0.5f, -0.7f, 0.65f, -0.35f, 0.05f, 0.85f }); alf = Mate.Uno(0.5f - d / 0.05f) * 0.9f; som = 0.7f + 0.3f * Mate.Uno(x * 2f + y); break; }
                case Mas: Dibujo(Math.Min(Caja(x, y, 0.72f, 0.24f, 0.06f), Caja(x, y, 0.24f, 0.72f, 0.06f)), 0.09f, out som, out alf); break;
                case Hoja: { float w = 0.42f * Mate.Sen(Mate.Uno((y + 0.9f) / 1.8f) * Mate.PI); alf = Mate.Uno(0.5f - (Math.Abs(x) - w) / 0.06f); som = Math.Abs(x) < 0.05f ? 0.6f : 0.95f; break; }
                case Poza: { float k = Mate.Uno(1f - r); alf = k * k * (3f - 2f * k); break; }
                case Cono: { float t = Mate.Uno((1f - y) * 0.5f), w = 0.10f + 0.85f * t, k = Mate.Uno(1f - Math.Abs(x) / w); alf = k * k * (3f - 2f * k) * (1f - t) * (1f - t) * Mate.Uno((1f - y) * 8f); break; }
                case Remolino: { float g = (((a / Mate.DosPI + r * 1.6f) * 2f) % 1f + 1f) % 1f, k = Mate.Uno((0.30f - Math.Abs(g - 0.5f)) / 0.12f); alf = k * Mate.Uno((0.92f - r) / 0.12f) * Mate.Uno(r / 0.12f); break; }
                case Menos: Dibujo(Caja(x, y, 0.42f, 0.17f, 0.08f), 0.09f, out som, out alf); break;
                case Ja: { float d = Linea(x, y, new[] { -0.20f, 0.56f, -0.20f, -0.24f, -0.32f, -0.50f, -0.54f, -0.52f, -0.70f, -0.28f }); d = Math.Min(d, Linea(x, y, new[] { 0.06f, -0.54f, 0.38f, 0.56f, 0.70f, -0.54f })); d = Math.Min(d, Seg(x, y, 0.20f, -0.20f, 0.56f, -0.20f)); Dibujo(d - 0.20f, 0.09f, out som, out alf); break; }
                case Piedra:
                    {
                        float d = Caja(x, y + 0.14f, 0.58f, 0.44f, 0.22f); for (int i = 0; i < 4; i++) d = Math.Min(d, Dist(x + 0.42f - i * 0.28f, y - 0.26f) - 0.20f); Dibujo(d, 0.10f, out som, out alf);
                        for (int i = 0; i < 3; i++) if (Seg(x, y, -0.28f + i * 0.28f, 0.34f, -0.28f + i * 0.28f, 0.04f) < 0.030f) som = 0.25f; if (Math.Abs(Seg(x, y, -0.50f, -0.10f, 0.14f, -0.14f) - 0.13f) < 0.032f && y < 0.02f) som = 0.25f; break;
                    }
                case Palma:
                    { float d = Dist(x, (y + 0.34f) * 0.95f) - 0.40f; for (int i = 0; i < 4; i++) { float q = i - 1.5f; d = Math.Min(d, Seg(x, y, q * 0.20f, -0.12f, q * 0.33f, 0.70f - 0.10f * q * q) - 0.150f); } d = Math.Min(d, Seg(x, y, 0.24f, -0.40f, 0.70f, -0.02f) - 0.155f); Dibujo(d, 0.075f, out som, out alf); break; }
                case Tijera:
                    {
                        float d = Caja(x, y + 0.40f, 0.42f, 0.38f, 0.22f); d = Math.Min(d, Seg(x, y, -0.16f, -0.10f, -0.40f, 0.70f) - 0.175f); d = Math.Min(d, Seg(x, y, 0.16f, -0.10f, 0.40f, 0.70f) - 0.175f); Dibujo(d, 0.09f, out som, out alf); if (Math.Abs(Seg(x, y, -0.34f, -0.36f, 0.16f, -0.40f) - 0.12f) < 0.032f && y < -0.24f) som = 0.25f; break;
                    }
                case Torta:   // redonda, tostada por arriba, en su plato
                    {
                        float arriba = Dist(x / 0.62f, (y - 0.22f) / 0.24f) - 1f, abajo = Dist(x / 0.62f, (y + 0.36f) / 0.22f) - 1f, plato = (Dist(x / 0.92f, (y + 0.46f) / 0.30f) - 1f) * 0.34f, d = Math.Min(Math.Min(arriba, abajo) * 0.30f, Caja(x, y + 0.07f, 0.62f, 0.29f, 0.01f));
                        Dibujo(Math.Min(d, plato), 0.07f, out som, out alf); if (d < -0.06f) som = arriba < 0f ? 0.42f : 1f; else if (d < 0.02f) som = 0.12f; break;
                    }
                case Flecha: Dibujo(Poli(x, y, new[] { 0f, 0.84f, 0.66f, 0.10f, 0.26f, 0.10f, 0.26f, -0.74f, -0.26f, -0.74f, -0.26f, 0.10f, -0.66f, 0.10f }) - 0.05f, 0.11f, out som, out alf); break;
                default: if (c >= Digito && c < Digito + 10) Dibujo(Trazos(x, y, Digitos[c - Digito]) - 0.27f, 0.12f, out som, out alf); break;
            }
        }
    }
}
