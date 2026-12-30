namespace Cande.Vista
{
    /// <summary>Convierte una frase en sílabas de monito con su ritmo y entonación. Sin asignar memoria.</summary>
    public sealed class Balbuceo
    {
        public const int Max = 16;
        public readonly int[] Silaba = new int[Max]; public readonly float[] Cuando = new float[Max], Tono = new float[Max], Fuerza = new float[Max];
        public int N; public float Dura;
        /// <summary>apuro 1 = normal, 1.3 = más rápido.</summary>
        public void Partir(string txt, float apuro, int semilla)
        {
            N = 0; Dura = 0f; if (string.IsNullOrEmpty(txt)) return; RuidoSinte r = new RuidoSinte(semilla); float t = 0f; int entrada = 0, antes = -1; bool grita = txt.IndexOf('!') >= 0, pregunta = txt.IndexOf('?') >= 0;
            for (int i = 0; i < txt.Length && N < Max; i++)
            {
                char c = txt[i]; int v = BocaSinte.Vocal(c);
                if (v >= 0) { if (antes >= 0) { antes = v; continue; } Silaba[N] = entrada * BancoVoz.Vocales + v; Cuando[N] = t; Tono[N] = 1f + r.S() * 0.09f; Fuerza[N] = (grita ? 1f : 0.8f) * r.Entre(0.8f, 1f); N++; t += r.Entre(0.098f, 0.135f) / apuro; antes = v; entrada = 0; continue; }
                if (c == ' ') { antes = -1; t += 0.02f / apuro; } else if (c == ',' || c == '.' || c == ';' || c == '…') { antes = -1; t += 0.12f / apuro; } else if (char.IsLetter(c)) { antes = -1; entrada = BancoVoz.Entrada(c); }
            }
            for (int i = 0; i < N; i++) { float u = N > 1 ? i / (float)(N - 1) : 0f; Tono[i] *= 1.06f - 0.12f * u + (grita ? 0.10f : 0f); if (pregunta && u > 0.7f) Tono[i] *= 1f + (u - 0.7f) * 0.9f; }
            Dura = t + 0.12f;
        }
    }
}
