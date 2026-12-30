using System;

namespace Cande.Vista
{
    /// <summary>Caja de herramientas de síntesis. C# puro: se puede usar desde otro hilo y probar sin Unity.</summary>
    public static class Sinte
    {
        /// <summary>Muestras por segundo de todo lo que se genera.</summary>
        public const int Hz = 32000;
        const int NTabla = 4096; static readonly float[] tabla = HacerTabla();
        static float[] HacerTabla() { float[] t = new float[NTabla + 1]; for (int i = 0; i <= NTabla; i++) t[i] = (float)Math.Sin(i * 2.0 * Math.PI / NTabla); return t; }

        /// <summary>Seno con la fase en vueltas (0..1), por tabla.</summary>
        public static float Sen(float vueltas) { float x = (vueltas - (float)Math.Floor(vueltas)) * NTabla; int i = (int)x; if (i >= NTabla) i = NTabla - 1; float f = x - i; return tabla[i] + (tabla[i + 1] - tabla[i]) * f; }
        public static float Nota(float midi) { return 440f * (float)Math.Pow(2.0, (midi - 69.0) / 12.0); }
        public static float Exp(float x) { return (float)Math.Exp(x); }
        /// <summary>Saturación suave.</summary>
        public static float Satura(float x) { if (x > 3f) return 1f; if (x < -3f) return -1f; float q = x * x; return x * (27f + q) / (27f + 9f * q); }
        public static float[] Nuevo(float segundos) { return new float[Math.Max(16, (int)(segundos * Hz))]; }

        // corrección de los saltos de sierra y cuadrada, para que no chillen
        static float Blep(float f, float dt)
        {
            if (f < dt) { f /= dt; return f + f - f * f - 1f; }
            if (f > 1f - dt) { f = (f - 1f) / dt; return f * f + f + f + 1f; }
            return 0f;
        }
        public static float Sierra(float f, float dt) { return 2f * f - 1f - Blep(f, dt); }
        public static float Cuadrada(float f, float dt, float ancho = 0.5f) { float g = f + 1f - ancho; if (g >= 1f) g -= 1f; return (f < ancho ? 1f : -1f) + Blep(f, dt) - Blep(g, dt); }

        /// <summary>Golpe grave: seno que cae de tono y de volumen.</summary>
        public static void Pum(float[] b, float t, float f0, float f1, float caidaTono, float caida, float vol)
        {
            int i0 = (int)(t * Hz); float fase = 0f, a = vol, k = Exp(-1f / (caida * Hz)), p = f0 - f1, kp = Exp(-1f / (caidaTono * Hz));
            for (int i = i0, n = 0; i < b.Length; i++, n++) { fase += (f1 + p) / Hz; if (fase >= 1f) fase -= 1f; b[i] += Sen(fase) * a * Math.Min(1f, n / 40f); a *= k; p *= kp; if (a < 1e-4f) break; }
        }
        /// <summary>Ruido filtrado con barrido de f0 a f1. modo: 0 graves, 1 agudos, 2 banda.</summary>
        public static void Soplo(float[] b, float t, float ataque, float dura, float caida, int modo, float f0, float f1, float q, float vol, int semilla)
        {
            int i0 = (int)(t * Hz), na = Math.Max(1, (int)(ataque * Hz)), nd = (int)(dura * Hz), n = na + nd + (int)(caida * 6f * Hz); RuidoSinte r = new RuidoSinte(semilla); FiltroSV f = new FiltroSV(); float k = Exp(-1f / (Math.Max(0.001f, caida) * Hz)), a = 1f;
            for (int i = 0; i < n && i0 + i < b.Length; i++)
            {
                if ((i & 15) == 0) f.Fijar(f0 * (float)Math.Pow(f1 / f0, i / (float)Math.Max(1, na + nd + caida * 2.5f * Hz)), q);
                float e = i < na ? i / (float)na : a; if (i > na + nd) a *= k; f.Paso(r.S()); if (i0 + i >= 0) b[i0 + i] += (modo == 0 ? f.Bajo : modo == 1 ? f.Alto : f.Banda) * e * vol;
            }
        }
        /// <summary>Suma de parciales que se apagan solos: metal, madera, vidrio, campanas.</summary>
        public static void Modal(float[] b, float t, float vol, float[] frec, float[] amp, float[] caida)
        {
            int i0 = (int)(t * Hz);
            for (int m = 0; m < frec.Length; m++)
            {
                float fase = 0f, dt = frec[m] / Hz, a = vol * amp[m], k = Exp(-1f / (caida[m] * Hz)); if (dt > 0.48f) continue;
                for (int i = i0, n = 0; i < b.Length; i++, n++) { fase += dt; if (fase >= 1f) fase -= 1f; b[i] += Sen(fase) * a * Math.Min(1f, n / 12f); a *= k; if (a < 1e-4f) break; }
            }
        }
        /// <summary>Oscilador con ataque, sostén y caída. onda: 0 seno, 1 sierra, 2 cuadrada, 3 triángulo.</summary>
        public static void Tono(float[] b, float t, float dura, float f0, float f1, int onda, float ataque, float suelta, float vol, float vibrato = 0f, float vibHz = 6f)
        {
            int i0 = (int)(t * Hz), n = (int)((dura + suelta) * Hz); float fase = 0f;
            for (int i = 0; i < n && i0 + i < b.Length; i++)
            {
                float s = i / (float)Hz, u = Math.Min(1f, s / Math.Max(0.001f, dura)), f = f0 * (float)Math.Pow(f1 / f0, u) * (1f + vibrato * Sen(s * vibHz)), dt = f / Hz; fase += dt; if (fase >= 1f) fase -= 1f;
                float e = Math.Min(1f, s / Math.Max(0.0005f, ataque)); if (s > dura) e *= 1f - (s - dura) / suelta;
                float o = onda == 0 ? Sen(fase) : onda == 1 ? Sierra(fase, dt) : onda == 2 ? Cuadrada(fase, dt) : 4f * Math.Abs(fase - 0.5f) - 1f; b[i0 + i] += o * e * vol;
            }
        }

        // ---------- terminación ----------
        public static float Pico(float[] b) { float p = 0f; for (int i = 0; i < b.Length; i++) { float a = Math.Abs(b[i]); if (a > p) p = a; } return p; }
        public static float Rms(float[] b) { double s = 0; for (int i = 0; i < b.Length; i++) s += b[i] * b[i]; return (float)Math.Sqrt(s / Math.Max(1, b.Length)); }
        public static void Escalar(float[] b, float k) { for (int i = 0; i < b.Length; i++) b[i] *= k; }
        /// <summary>Saca la componente continua, redondea las puntas y deja el pico en el nivel pedido.</summary>
        public static float[] Terminar(float[] b, float pico, float entrada = 0.0015f, float salida = 0.012f)
        {
            FiltroSinte hp = FiltroSinte.PasaAltos(28f, 0.7f); for (int i = 0; i < b.Length; i++) b[i] = hp.Paso(b[i]);
            int ne = Math.Min(b.Length / 2, (int)(entrada * Hz)), ns = Math.Min(b.Length / 2, (int)(salida * Hz));
            for (int i = 0; i < ne; i++) b[i] *= i / (float)ne; for (int i = 0; i < ns; i++) b[b.Length - 1 - i] *= i / (float)ns;
            float p = Pico(b); if (p > 1e-6f) Escalar(b, pico / p); return b;
        }
        /// <summary>Convierte un ruido largo en un bucle sin costura mezclando la cola con el inicio. Devuelve menos muestras.</summary>
        public static float[] Bucle(float[] b, float cruce)
        {
            int c = (int)(cruce * Hz), n = b.Length - c; float[] r = new float[n]; Array.Copy(b, r, n);
            for (int i = 0; i < c; i++) { float u = i / (float)c; r[i] = b[i] * (float)Math.Sqrt(u) + b[n + i] * (float)Math.Sqrt(1f - u); }
            return r;
        }
        /// <summary>Eco corto de calle: varias repeticiones oscuras. No alarga el arreglo.</summary>
        public static void Eco(float[] b, float cuanto, float tamano)
        {
            int[] d = { (int)(0.0297f * tamano * Hz), (int)(0.0371f * tamano * Hz), (int)(0.0411f * tamano * Hz), (int)(0.0533f * tamano * Hz) }; float[] m = new float[b.Length];
            for (int k = 0; k < 4; k++) { float[] l = new float[d[k]]; int p = 0; float lp = 0f; for (int i = 0; i < b.Length; i++) { float s = l[p]; lp += (s - lp) * 0.45f; l[p] = b[i] + lp * 0.74f; if (++p == l.Length) p = 0; m[i] += s * 0.25f; } }
            for (int i = 0; i < b.Length; i++) b[i] += m[i] * cuanto;
        }
    }

    /// <summary>Ruido blanco rápido y repetible.</summary>
    public struct RuidoSinte
    {
        uint s; public RuidoSinte(int semilla) { s = (uint)semilla * 2654435761u + 0x9E3779B9u; if (s == 0) s = 1; }
        public float S() { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return (int)s * (1f / 2147483648f); }
        public float U() { return S() * 0.5f + 0.5f; }
        public float Entre(float a, float b) { return a + (b - a) * U(); }
    }

    /// <summary>Filtro de segundo orden con coeficientes fijos.</summary>
    public struct FiltroSinte
    {
        float b0, b1, b2, a1, a2, z1, z2;
        static FiltroSinte Armar(double b0, double b1, double b2, double a0, double a1, double a2) { FiltroSinte f = new FiltroSinte(); f.b0 = (float)(b0 / a0); f.b1 = (float)(b1 / a0); f.b2 = (float)(b2 / a0); f.a1 = (float)(a1 / a0); f.a2 = (float)(a2 / a0); return f; }
        static double W(float f) { return 2.0 * Math.PI * Math.Min(f, Sinte.Hz * 0.47f) / Sinte.Hz; }
        public static FiltroSinte PasaBajos(float f, float q) { double w = W(f), c = Math.Cos(w), a = Math.Sin(w) / (2.0 * q); return Armar((1 - c) / 2, 1 - c, (1 - c) / 2, 1 + a, -2 * c, 1 - a); }
        public static FiltroSinte PasaAltos(float f, float q) { double w = W(f), c = Math.Cos(w), a = Math.Sin(w) / (2.0 * q); return Armar((1 + c) / 2, -(1 + c), (1 + c) / 2, 1 + a, -2 * c, 1 - a); }
        public static FiltroSinte PasaBanda(float f, float q) { double w = W(f), c = Math.Cos(w), a = Math.Sin(w) / (2.0 * q); return Armar(a, 0, -a, 1 + a, -2 * c, 1 - a); }
        public static FiltroSinte Campana(float f, float q, float db) { double w = W(f), c = Math.Cos(w), a = Math.Sin(w) / (2.0 * q), g = Math.Pow(10, db / 40.0); return Armar(1 + a * g, -2 * c, 1 - a * g, 1 + a / g, -2 * c, 1 - a / g); }
        public float Paso(float x) { float y = b0 * x + z1; z1 = b1 * x - a1 * y + z2; z2 = b2 * x - a2 * y; return y; }
    }

    /// <summary>Filtro de estado variable: se le puede mover la frecuencia mientras suena.</summary>
    public struct FiltroSV
    {
        float g, k, a1, a2, a3, s1, s2; public float Bajo, Banda, Alto;
        public void Fijar(float f, float q) { if (f > Sinte.Hz * 0.45f) f = Sinte.Hz * 0.45f; if (f < 10f) f = 10f; g = (float)Math.Tan(Math.PI * f / Sinte.Hz); k = 1f / q; a1 = 1f / (1f + g * (g + k)); a2 = g * a1; a3 = g * a2; }
        public void Paso(float x) { float v3 = x - s2, v1 = a1 * s1 + a2 * v3, v2 = s2 + a2 * s1 + a3 * v3; s1 = 2f * v1 - s1; s2 = 2f * v2 - s2; Bajo = v2; Banda = v1 * k; Alto = x - k * v1 - v2; }
    }

    /// <summary>Voz de monito: una cuerda vocal de sierra y tres resonancias de boca. No dice palabras, balbucea.</summary>
    public static class BocaSinte
    {
        // resonancias de A E I O U
        static readonly float[] F1 = { 820f, 500f, 320f, 500f, 350f }, F2 = { 1250f, 1950f, 2400f, 900f, 760f }, F3 = { 2700f, 2700f, 3100f, 2600f, 2500f };
        public static int Vocal(char c)
        {
            switch (char.ToLowerInvariant(c)) { case 'a': case 'á': return 0; case 'e': case 'é': return 1; case 'i': case 'í': case 'y': return 2; case 'o': case 'ó': return 3; case 'u': case 'ú': case 'ü': return 4; default: return -1; }
        }
        /// <summary>Una vocal que se desliza de va a vb y de tono fa a fb. ronca 0..1 agrega gravilla; aire 0..1 agrega soplido.</summary>
        public static void Cantar(float[] b, float t, float dura, float fa, float fb, int va, int vb, float ataque, float suelta, float vol, float ronca, float aire, float cabeza, int semilla)
        {
            int i0 = (int)(t * Sinte.Hz), n = (int)((dura + suelta) * Sinte.Hz); float fase = 0f, jit = 0f; RuidoSinte r = new RuidoSinte(semilla); FiltroSV f1 = new FiltroSV(), f2 = new FiltroSV(), f3 = new FiltroSV(); float lp = 0f;
            for (int i = 0; i < n && i0 + i < b.Length; i++)
            {
                float s = i / (float)Sinte.Hz, u = Math.Min(1f, s / dura);
                if ((i & 31) == 0)
                {
                    float w = u * u * (3f - 2f * u); jit = jit * 0.7f + r.S() * 0.3f;
                    f1.Fijar((F1[va] + (F1[vb] - F1[va]) * w) * cabeza, 6f); f2.Fijar((F2[va] + (F2[vb] - F2[va]) * w) * cabeza, 9f); f3.Fijar((F3[va] + (F3[vb] - F3[va]) * w) * cabeza, 10f);
                }
                float f = fa * (float)Math.Pow(fb / fa, u) * (1f + 0.012f * Sinte.Sen(s * 5.5f) + jit * (0.01f + 0.05f * ronca)), dt = f / Sinte.Hz; fase += dt; if (fase >= 1f) fase -= 1f;
                float g = Sinte.Sierra(fase, dt); if (ronca > 0f) g *= 1f - ronca * 0.7f * (0.5f + 0.5f * Sinte.Sen(s * 27f + jit)); g += r.S() * aire; lp += (g - lp) * 0.55f;
                f1.Paso(lp); f2.Paso(lp); f3.Paso(lp); float o = f1.Banda * 1.0f + f2.Banda * 0.75f + f3.Banda * 0.35f + lp * 0.08f;
                float e = Math.Min(1f, s / Math.Max(0.001f, ataque)); if (s > dura) e *= 1f - (s - dura) / suelta; b[i0 + i] += o * e * vol;
            }
        }
    }
}
