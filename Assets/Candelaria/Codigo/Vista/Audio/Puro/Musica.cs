using System;

namespace Cande.Vista
{
    /// <summary>
    /// Música original del juego: secuenciador por pasos de semicorchea e instrumentos sintetizados. Todas las melodías se escribieron para esto.
    /// Cada tema es un bucle exacto (lo que se pasa del final vuelve al principio), estéreo intercalado. C# puro.
    /// </summary>
    public static class Musica
    {
        /// <summary>Capas: "menu", "persec_0", "persec_1", "persec_2" (se tocan juntas), "jefa", "final".</summary>
        public static readonly string[] Capas = { "menu", "persec_0", "persec_1", "persec_2", "jefa", "final" };
        public const int Canales = 2;
        public static float[] Crear(string capa)
        {
            switch (capa) { case "menu": return Menu(); case "persec_0": return Persecucion(0); case "persec_1": return Persecucion(1); case "persec_2": return Persecucion(2); case "jefa": return Jefa(); case "final": return Final(); }
            return null;
        }

        // ---------- mesa: buffer circular estéreo con envío a reverberación ----------
        sealed class Mesa
        {
            public readonly int N; public readonly float[] L, R, E; public readonly float Paso; readonly float swing;
            public Mesa(float bpm, int compases, float swing = 0f) { Paso = 60f / bpm / 4f; N = (int)Math.Round(Paso * 16 * compases * Sinte.Hz); L = new float[N]; R = new float[N]; E = new float[N]; this.swing = swing; }
            /// <summary>Muestra donde cae un paso. Los pasos impares se atrasan un poco para que tenga sabor.</summary>
            public int En(int compas, float paso) { float s = compas * 16 + paso; if (((int)paso & 1) == 1) s += swing; return (int)(s * Paso * Sinte.Hz); }
            /// <summary>Suma un sonido con volumen, paneo (-1..1) y envío a la sala.</summary>
            public void Poner(float[] x, int i0, float vol, float pan, float sala)
            {
                float l = vol * (float)Math.Cos((pan + 1f) * Math.PI / 4) * 1.414f, r = vol * (float)Math.Sin((pan + 1f) * Math.PI / 4) * 1.414f, e = vol * sala; int j = ((i0 % N) + N) % N;
                for (int i = 0; i < x.Length; i++) { L[j] += x[i] * l; R[j] += x[i] * r; E[j] += x[i] * e; if (++j == N) j = 0; }
            }
            public float[] Mezclar(float rms, float empuje, float graves = 0f)
            {
                // sala: cuatro peines por lado sobre el envío, dos vueltas para que la cola cierre el bucle
                int[] dl = { 947, 1103, 1277, 1429 }, dr = { 997, 1153, 1327, 1489 }; Sala(E, L, dl); Sala(E, R, dr);
                FiltroSinte hl = FiltroSinte.PasaAltos(34f, 0.7f), hr = hl, bl = FiltroSinte.Campana(85f, 0.8f, graves), br = bl, al = FiltroSinte.Campana(3200f, 0.7f, 1.5f), ar = al; float[] o = new float[N * 2];
                for (int v = 0; v < 2; v++) for (int i = 0; i < N; i++) { float a = al.Paso(bl.Paso(hl.Paso(L[i]))), b = ar.Paso(br.Paso(hr.Paso(R[i]))); if (v == 1) { o[i * 2] = a; o[i * 2 + 1] = b; } }
                // compresión de bus: baja los golpes y sube el cuerpo
                float env = 0f, nivel = Sinte.Rms(o); if (nivel < 1e-6f) return o; float k = 1f / nivel * 0.16f * empuje;
                for (int v = 0; v < 2; v++) for (int i = 0; i < N; i++) { float a = o[i * 2] * k, b = o[i * 2 + 1] * k, p = Math.Max(Math.Abs(a), Math.Abs(b)); env += (p - env) * (p > env ? 0.02f : 0.0004f); float g = 1f / (1f + Math.Max(0f, env - 0.35f) * 0.9f); if (v == 1) { o[i * 2] = Sinte.Satura(a * g * 1.05f); o[i * 2 + 1] = Sinte.Satura(b * g * 1.05f); } }
                float act = Sinte.Rms(o), pico = Sinte.Pico(o); Sinte.Escalar(o, Math.Min(rms / act, 0.94f / pico)); return o;
            }
            static void Sala(float[] e, float[] sale, int[] d)
            {
                int n = e.Length; foreach (int largo in d) { float[] l = new float[largo]; int p = 0; float lp = 0f; for (int v = 0; v < 2; v++) for (int i = 0; i < n; i++) { float s = l[p]; lp += (s - lp) * 0.35f; l[p] = e[i] + lp * 0.80f; if (++p == largo) p = 0; if (v == 1) sale[i] += s * 0.25f; } }
            }
        }

        // ---------- batería y percusión ----------
        static float[] bombo, bomboDuro, caja, dembow, guiraL, guiraC, congaA, congaG, congaS, timbalA, timbalG, campana, plato, hihat, palmas, maraca, tom;
        static readonly object llave = new object();
        static void Kit()
        {
            lock (llave)
            {
                if (tom != null) return; float[] b;
                b = Sinte.Nuevo(0.4f); Sinte.Pum(b, 0f, 150f, 50f, 0.03f, 0.10f, 1f); Sinte.Soplo(b, 0f, 0.0005f, 0.002f, 0.004f, 0, 3500f, 1500f, 0.8f, 0.5f, 1); bombo = Sinte.Terminar(b, 0.95f, 0.0005f);
                b = Sinte.Nuevo(0.45f); Sinte.Pum(b, 0f, 220f, 47f, 0.028f, 0.13f, 1.2f); Sinte.Soplo(b, 0f, 0.0005f, 0.002f, 0.006f, 0, 5000f, 1500f, 0.8f, 0.8f, 2); for (int i = 0; i < b.Length; i++) b[i] = Sinte.Satura(b[i] * 1.8f); bomboDuro = Sinte.Terminar(b, 0.95f, 0.0005f);
                b = Sinte.Nuevo(0.28f); Sinte.Pum(b, 0f, 250f, 185f, 0.01f, 0.04f, 0.7f); Sinte.Soplo(b, 0f, 0.0005f, 0.01f, 0.05f, 2, 2600f, 1900f, 0.6f, 1.2f, 3); caja = Sinte.Terminar(b, 0.9f, 0.0005f);
                b = Sinte.Nuevo(0.22f); Sinte.Modal(b, 0f, 0.8f, new[] { 335f, 512f, 790f }, new[] { 1f, 0.6f, 0.3f }, new[] { 0.045f, 0.03f, 0.02f }); Sinte.Soplo(b, 0f, 0.0005f, 0.006f, 0.032f, 2, 2100f, 1500f, 0.7f, 1f, 4); dembow = Sinte.Terminar(b, 0.9f, 0.0005f);
                b = Sinte.Nuevo(0.2f); Sinte.Soplo(b, 0f, 0.05f, 0.03f, 0.022f, 1, 4200f, 6500f, 0.9f, 1f, 5); for (int i = 0; i < b.Length; i++) b[i] *= 0.65f + 0.35f * Sinte.Sen(i * 95f / Sinte.Hz); guiraL = Sinte.Terminar(b, 0.9f);
                b = Sinte.Nuevo(0.08f); Sinte.Soplo(b, 0f, 0.004f, 0.012f, 0.010f, 1, 5200f, 6000f, 0.9f, 1f, 6); guiraC = Sinte.Terminar(b, 0.9f);
                b = Sinte.Nuevo(0.4f); Sinte.Pum(b, 0f, 240f, 220f, 0.02f, 0.10f, 1f); Sinte.Soplo(b, 0f, 0.0005f, 0.001f, 0.006f, 0, 2600f, 1500f, 0.8f, 0.5f, 7); congaA = Sinte.Terminar(b, 0.9f, 0.0005f);
                b = Sinte.Nuevo(0.45f); Sinte.Pum(b, 0f, 182f, 165f, 0.02f, 0.13f, 1f); Sinte.Soplo(b, 0f, 0.0005f, 0.001f, 0.006f, 0, 2200f, 1300f, 0.8f, 0.45f, 8); congaG = Sinte.Terminar(b, 0.9f, 0.0005f);
                b = Sinte.Nuevo(0.14f); Sinte.Pum(b, 0f, 330f, 290f, 0.01f, 0.018f, 0.7f); Sinte.Soplo(b, 0f, 0.0005f, 0.004f, 0.014f, 2, 1900f, 1400f, 0.8f, 1.4f, 9); congaS = Sinte.Terminar(b, 0.9f, 0.0005f);
                b = Sinte.Nuevo(0.35f); Sinte.Modal(b, 0f, 0.9f, new[] { 520f, 838f, 1245f, 1790f }, new[] { 1f, 0.55f, 0.35f, 0.2f }, new[] { 0.07f, 0.05f, 0.03f, 0.02f }); Sinte.Soplo(b, 0f, 0.0005f, 0.002f, 0.01f, 1, 3000f, 3000f, 0.7f, 0.4f, 10); timbalA = Sinte.Terminar(b, 0.9f, 0.0005f);
                b = Sinte.Nuevo(0.4f); Sinte.Modal(b, 0f, 0.9f, new[] { 365f, 590f, 880f, 1270f }, new[] { 1f, 0.55f, 0.35f, 0.2f }, new[] { 0.09f, 0.06f, 0.035f, 0.02f }); Sinte.Soplo(b, 0f, 0.0005f, 0.002f, 0.01f, 1, 2500f, 2500f, 0.7f, 0.4f, 11); timbalG = Sinte.Terminar(b, 0.9f, 0.0005f);
                b = Sinte.Nuevo(0.26f); Sinte.Tono(b, 0f, 0.004f, 587f, 587f, 2, 0.0005f, 0.2f, 0.5f); Sinte.Tono(b, 0f, 0.004f, 872f, 872f, 2, 0.0005f, 0.2f, 0.5f); { FiltroSinte f = FiltroSinte.PasaBanda(1500f, 0.9f); for (int i = 0; i < b.Length; i++) b[i] = f.Paso(b[i]) * Sinte.Exp(-i / (0.05f * Sinte.Hz)); } campana = Sinte.Terminar(b, 0.9f, 0.0005f);
                b = Sinte.Nuevo(1.6f); Sinte.Soplo(b, 0f, 0.001f, 0.02f, 0.38f, 1, 5200f, 4200f, 0.7f, 1f, 12); Sinte.Modal(b, 0f, 0.08f, new[] { 3170f, 4310f, 5230f, 6790f }, new[] { 1f, 1f, 0.8f, 0.6f }, new[] { 0.4f, 0.35f, 0.3f, 0.2f }); plato = Sinte.Terminar(b, 0.9f, 0.0005f, 0.2f);
                b = Sinte.Nuevo(0.07f); Sinte.Soplo(b, 0f, 0.0005f, 0.003f, 0.010f, 1, 7000f, 7500f, 0.9f, 1f, 13); hihat = Sinte.Terminar(b, 0.9f, 0.0005f);
                b = Sinte.Nuevo(0.3f); for (int i = 0; i < 4; i++) Sinte.Soplo(b, i * 0.011f, 0.0005f, 0.003f, i == 3 ? 0.05f : 0.005f, 2, 1500f, 1250f, 1f, 1f, 14 + i); palmas = Sinte.Terminar(b, 0.9f, 0.0005f);
                b = Sinte.Nuevo(0.09f); Sinte.Soplo(b, 0f, 0.018f, 0.006f, 0.010f, 1, 6000f, 7000f, 0.9f, 1f, 20); maraca = Sinte.Terminar(b, 0.9f);
                b = Sinte.Nuevo(0.5f); Sinte.Pum(b, 0f, 190f, 92f, 0.05f, 0.13f, 1f); Sinte.Soplo(b, 0f, 0.0005f, 0.004f, 0.02f, 0, 2000f, 700f, 0.8f, 0.5f, 21); tom = Sinte.Terminar(b, 0.95f, 0.0005f);
            }
        }
        /// <summary>Patrón de 16 letras: x fuerte, o suave, punto nada.</summary>
        static void Patron(Mesa m, int compas, string p, float[] s, float vol, float pan, float sala) { for (int i = 0; i < p.Length; i++) if (p[i] == 'x') m.Poner(s, m.En(compas, i), vol, pan, sala); else if (p[i] == 'o') m.Poner(s, m.En(compas, i), vol * 0.55f, pan, sala); }

        // ---------- instrumentos con tono ----------
        static float[] Bajo(float nota, float dura, float filo)
        {
            float[] b = Sinte.Nuevo(dura + 0.07f); float f = Sinte.Nota(nota), dt = f / Sinte.Hz, a = 0f; FiltroSV l = new FiltroSV();
            for (int i = 0; i < b.Length; i++) { float t = i / (float)Sinte.Hz; a += dt; if (a >= 1f) a -= 1f; if ((i & 31) == 0) l.Fijar(170f + filo * (0.25f + Sinte.Exp(-t * 9f)), 1.1f); l.Paso(Sinte.Sierra(a, dt) * 0.55f); float e = Math.Min(1f, t / 0.006f) * (0.55f + 0.45f * Sinte.Exp(-t * 5f)); if (t > dura) e *= Math.Max(0f, 1f - (t - dura) / 0.07f); b[i] = Sinte.Satura((l.Bajo + 0.75f * Sinte.Sen(a)) * 1.2f) * e; }
            return b;
        }
        /// <summary>Acordeón: dos lengüetas apenas desafinadas más una octava, con fuelle.</summary>
        static float[] Acordeon(float nota, float dura, float brillo, float vib)
        {
            float[] b = Sinte.Nuevo(dura + 0.08f); float f = Sinte.Nota(nota), a = 0f, c = 0.3f, o = 0.6f; FiltroSinte p1 = FiltroSinte.Campana(1100f, 1.2f, 6f), p2 = FiltroSinte.Campana(2700f, 1.4f, 5f), lp = FiltroSinte.PasaBajos(brillo, 0.7f);
            for (int i = 0; i < b.Length; i++) { float t = i / (float)Sinte.Hz, v = 1f + vib * Sinte.Sen(t * 5.6f) * Math.Min(1f, Math.Max(0f, t - 0.12f) * 5f), d1 = f * 0.9965f * v / Sinte.Hz, d2 = f * 1.0038f * v / Sinte.Hz, d3 = f * 2.001f * v / Sinte.Hz; a += d1; c += d2; o += d3; a -= (int)a; c -= (int)c; o -= (int)o; float x = Sinte.Cuadrada(a, d1, 0.32f) * 0.4f + Sinte.Sierra(c, d2) * 0.45f + Sinte.Sierra(o, d3) * 0.18f; float e = Math.Min(1f, t / 0.018f) * (0.82f + 0.18f * Sinte.Exp(-t * 7f)); if (t > dura) e *= Math.Max(0f, 1f - (t - dura) / 0.08f); b[i] = lp.Paso(p2.Paso(p1.Paso(x))) * e * 0.42f; }
            return b;
        }
        static float[] Marimba(float nota, float cola) { float[] b = Sinte.Nuevo(cola * 5f); float f = Sinte.Nota(nota); Sinte.Modal(b, 0f, 0.8f, new[] { f, f * 3.93f, f * 9.6f }, new[] { 1f, 0.28f, 0.08f }, new[] { cola, cola * 0.32f, cola * 0.1f }); Sinte.Soplo(b, 0f, 0.0005f, 0.001f, 0.003f, 0, 2500f, 1500f, 0.8f, 0.25f, (int)nota); return b; }
        static float[] Tecla(float nota, float dura)
        {
            float[] b = Sinte.Nuevo(dura + 0.35f); float f = Sinte.Nota(nota), a = 0f, m = 0f; for (int i = 0; i < b.Length; i++) { float t = i / (float)Sinte.Hz; a += f / Sinte.Hz; m += f * 1.003f / Sinte.Hz; a -= (int)a; m -= (int)m; float e = Math.Min(1f, t / 0.004f) * Sinte.Exp(-t * 2.2f); if (t > dura) e *= Math.Max(0f, 1f - (t - dura) / 0.35f); b[i] = Sinte.Sen(a + 0.22f * Sinte.Exp(-t * 6f) * Sinte.Sen(m) + 0.03f * Sinte.Exp(-t * 22f) * Sinte.Sen(m * 14f)) * e * 0.55f; }
            return b;
        }
        /// <summary>Sierra doble con filtro que se cierra: sirve de punteo, de cuerda corta o de bronce.</summary>
        static float[] Sinteti(float nota, float dura, float ataque, float corte, float barrido, float caidaF, float q, float desaf, float vol)
        {
            float[] b = Sinte.Nuevo(dura + 0.1f); float f = Sinte.Nota(nota), a = 0f, c = 0.37f, g = 0.71f; FiltroSV l = new FiltroSV();
            for (int i = 0; i < b.Length; i++) { float t = i / (float)Sinte.Hz, d1 = f * (1f - desaf) / Sinte.Hz, d2 = f * (1f + desaf) / Sinte.Hz, d3 = f / Sinte.Hz; a += d1; c += d2; g += d3; a -= (int)a; c -= (int)c; g -= (int)g; if ((i & 31) == 0) l.Fijar(corte + barrido * Sinte.Exp(-t * caidaF), q); l.Paso((Sinte.Sierra(a, d1) + Sinte.Sierra(c, d2) + Sinte.Sierra(g, d3)) * 0.33f); float e = Math.Min(1f, t / ataque); if (t > dura) e *= Math.Max(0f, 1f - (t - dura) / 0.1f); b[i] = l.Bajo * e * vol; }
            return b;
        }
        /// <summary>Tropa gritando corto: varias voces a la vez.</summary>
        static float[] Grito(int vocal, float nota, float dura, int voces, int semilla) { float[] b = Sinte.Nuevo(dura + 0.25f); RuidoSinte r = new RuidoSinte(semilla); for (int i = 0; i < voces; i++) { float f = Sinte.Nota(nota) * r.Entre(0.94f, 1.07f) * (i % 3 == 2 ? 2f : 1f); BocaSinte.Cantar(b, r.U() * 0.025f, dura, f * 1.04f, f * 0.9f, vocal, vocal, 0.012f, 0.14f, 0.5f, 0.35f, 0.15f, r.Entre(1f, 1.2f), semilla * 7 + i); } return b; }
        static float[] Coro(float nota, float dura, int semilla) { float[] b = Sinte.Nuevo(dura + 0.3f); RuidoSinte r = new RuidoSinte(semilla); for (int i = 0; i < 4; i++) { float f = Sinte.Nota(nota + (i == 3 ? 12 : 0)) * (1f + (i - 1.5f) * 0.004f); BocaSinte.Cantar(b, 0f, dura, f, f, 3, 0, 0.12f, 0.28f, 0.4f, 0f, 0.12f, 1f, semilla * 5 + i); } return b; }

        // ---------- acordes ----------
        static int[] Ac(int raiz, bool menor, bool septima = false) { return septima ? new[] { raiz, raiz + (menor ? 3 : 4), raiz + 7, raiz + 10 } : new[] { raiz, raiz + (menor ? 3 : 4), raiz + 7 }; }
        /// <summary>Melodía escrita como "paso:largo:nota ..." con notas MIDI, un texto por compás.</summary>
        static void Melodia(Mesa m, int compas, string linea, Func<float, float, float[]> toca, float vol, float pan, float sala, int transporte = 0)
        {
            if (string.IsNullOrEmpty(linea)) return;
            foreach (string x in linea.Split(' ')) { if (x.Length == 0) continue; string[] p = x.Split(':'); int paso = int.Parse(p[0]), largo = int.Parse(p[1]), nota = int.Parse(p[2]) + transporte; m.Poner(toca(nota, largo * m.Paso * 0.92f), m.En(compas, paso), vol, pan, sala); }
        }

        // ---------- MENÚ: cumbia de la vuelta, la menor, 98 ----------
        static float[] Menu()
        {
            Kit(); Mesa m = new Mesa(98f, 16, 0.10f); int[][] ac = { Ac(57, true), Ac(50, true), Ac(55, false), Ac(48, false), Ac(53, false), Ac(50, true), Ac(52, false, true), Ac(52, false, true), Ac(53, false), Ac(55, false), Ac(57, true), Ac(57, true), Ac(53, false), Ac(55, false), Ac(52, false, true), Ac(52, false, true) };
            string[] mel = {
                "2:2:76 4:2:81 6:1:81 7:1:79 8:3:76 12:2:72 14:2:74", "0:4:77 4:2:76 6:2:74 8:5:69", "2:2:74 4:2:79 6:1:79 7:1:77 8:3:74 12:2:71 14:2:72", "0:4:76 4:2:74 6:2:72 8:5:67",
                "0:2:69 2:2:72 4:3:77 8:2:76 10:2:74 12:2:72 14:2:69", "0:2:74 2:2:77 4:3:81 8:2:79 10:2:77 12:4:74", "0:2:76 2:2:80 4:2:83 6:2:80 8:2:76 10:2:74 12:2:72 14:2:71", "0:5:71 6:1:64 7:1:68 8:2:71 10:2:74 12:4:76",
                "0:3:84 3:3:81 6:2:77 8:3:81 11:3:79 14:2:77", "0:3:83 3:3:79 6:2:74 8:3:79 11:3:77 14:2:74", "0:3:84 3:3:83 6:2:81 8:7:76", "8:2:76 10:2:79 12:2:81 14:2:83",
                "0:3:84 3:3:81 6:2:77 8:3:81 11:3:79 14:2:77", "0:3:86 3:3:83 6:2:79 8:3:83 11:3:81 14:2:79", "0:2:80 2:2:83 4:2:86 6:2:83 8:2:80 10:2:76 12:2:74 14:2:71", "0:8:76" };
            float[] eh = Grito(1, 57, 0.13f, 6, 3), uh = Grito(4, 60, 0.3f, 6, 4);
            for (int c = 0; c < 16; c++)
            {
                bool b = c >= 8, corte = c == 15; int raiz = ac[c][0], r0 = raiz - 24 >= 28 ? raiz - 24 : raiz - 12;
                Patron(m, c, corte ? "x......." : "x.......x.......", bombo, 0.62f, 0f, 0f); if (!corte) Patron(m, c, "....o.......o...", caja, 0.20f, 0.05f, 0.15f);
                if (!corte) { Patron(m, c, "x...x...x...x...", guiraL, 0.30f, 0.38f, 0.05f); Patron(m, c, "..xo..xo..xo..xo", guiraC, 0.24f, 0.38f, 0.05f); }
                Patron(m, c, corte ? "x...x" : c % 2 == 0 ? "..o...xx..o...xx" : "..o...xx..o.x.xx", congaA, 0.26f, -0.34f, 0.12f); Patron(m, c, "....x.......x...", congaS, 0.22f, -0.34f, 0.12f); if (!corte) Patron(m, c, c % 2 == 0 ? "x.........x....." : "x.......x.o.....", congaG, 0.24f, -0.28f, 0.12f);
                if (b && !corte) Patron(m, c, "x...x...x...x...", campana, 0.17f, 0.5f, 0.1f);
                // bajo de cumbia: uno, tres y cuatro
                int quinta = r0 + 7; if (corte) m.Poner(Bajo(r0, m.Paso * 6f, 700f), m.En(c, 0), 0.50f, 0f, 0f); else { m.Poner(Bajo(r0, m.Paso * 6f, 700f), m.En(c, 0), 0.50f, 0f, 0f); m.Poner(Bajo(quinta, m.Paso * 3.4f, 700f), m.En(c, 8), 0.46f, 0f, 0f); m.Poner(Bajo(c % 2 == 1 ? r0 + 12 : r0 + 4 - (ac[c][1] - raiz == 3 ? 1 : 0), m.Paso * 3.4f, 700f), m.En(c, 12), 0.46f, 0f, 0f); }
                // teclado a contratiempo
                if (!corte) for (int k = 2; k < 16; k += 4) foreach (int n in ac[c]) m.Poner(Sinteti(n + 12, 0.075f, 0.003f, 900f, 2600f, 22f, 1.1f, 0.004f, 0.5f), m.En(c, k), 0.20f, -0.22f, 0.22f);
                // melodía: acordeón, con marimba en la segunda parte
                Melodia(m, c, mel[c], (n, d) => Acordeon(n, d, 5200f, 0.006f), b ? 0.30f : 0.34f, 0.12f, 0.26f); if (b) Melodia(m, c, mel[c], (n, d) => Marimba(n, 0.12f), 0.22f, -0.3f, 0.3f); if (b) Melodia(m, c, mel[c], (n, d) => Acordeon(n - (n % 12 == 0 || n % 12 == 2 || n % 12 == 5 || n % 12 == 7 ? 3 : 4), d, 3800f, 0.006f), 0.15f, 0.42f, 0.26f);
                if (c == 11) { m.Poner(eh, m.En(c, 0), 0.40f, -0.2f, 0.4f); m.Poner(eh, m.En(c, 4), 0.42f, 0.2f, 0.4f); Patron(m, c, "........x.xxx.xx", timbalA, 0.20f, 0.2f, 0.25f); }
                if (corte) { m.Poner(uh, m.En(c, 4), 0.36f, 0f, 0.5f); Patron(m, c, "....x.x.xx.xxxxx", timbalA, 0.22f, 0.25f, 0.25f); Patron(m, c, ".....x.x..x.....", timbalG, 0.22f, -0.1f, 0.25f); }
                if (c == 8 || c == 0) m.Poner(plato, m.En(c, 0), 0.11f, 0.2f, 0.2f);
            }
            return m.Mezclar(0.15f, 1f, 1.5f);
        }

        /// <summary>El parlante del bajón: dos compases de la misma cumbia, mono y con parlante chico.</summary>
        public static float[] Parlante()
        {
            Kit(); Mesa m = new Mesa(98f, 4, 0.10f); string[] mel = { "0:3:84 3:3:81 6:2:77 8:3:81 11:3:79 14:2:77", "0:3:83 3:3:79 6:2:74 8:3:79 11:3:77 14:2:74", "0:3:84 3:3:83 6:2:81 8:7:76", "2:2:76 4:2:81 6:1:81 7:1:79 8:6:81" }; int[] raices = { 29, 31, 33, 33 };
            for (int c = 0; c < 4; c++) { Patron(m, c, "x.......x.......", bombo, 0.6f, 0f, 0f); Patron(m, c, "x...x...x...x...", guiraL, 0.30f, 0f, 0f); Patron(m, c, "..xo..xo..xo..xo", guiraC, 0.24f, 0f, 0f); Patron(m, c, "..o...xx..o...xx", congaA, 0.26f, 0f, 0f); Patron(m, c, "x...x...x...x...", campana, 0.18f, 0f, 0f); m.Poner(Bajo(raices[c], m.Paso * 6f, 900f), m.En(c, 0), 0.5f, 0f, 0f); m.Poner(Bajo(raices[c] + 7, m.Paso * 3.4f, 900f), m.En(c, 8), 0.45f, 0f, 0f); m.Poner(Bajo(raices[c] + 12, m.Paso * 3.4f, 900f), m.En(c, 12), 0.45f, 0f, 0f); Melodia(m, c, mel[c], (n, d) => Acordeon(n, d, 5200f, 0.006f), 0.36f, 0f, 0.1f); }
            float[] o = m.Mezclar(0.16f, 1.2f), b = new float[m.N]; FiltroSinte h = FiltroSinte.PasaAltos(190f, 0.8f), l = FiltroSinte.PasaBajos(5200f, 0.8f); for (int i = 0; i < b.Length; i++) b[i] = Sinte.Satura(l.Paso(h.Paso((o[i * 2] + o[i * 2 + 1]) * 0.5f)) * 2.2f);
            return Sinte.Terminar(b, 0.85f, 0.004f, 0.35f);
        }

        // ---------- PERSECUCIÓN: dembow apurado en mi, 122, tres capas que se suman ----------
        static float[] Persecucion(int capa)
        {
            Kit(); Mesa m = new Mesa(122f, 8, 0.04f); int[] raiz = { 40, 40, 41, 40, 40, 43, 41, 47 }; bool[] menor = { true, true, false, true, true, false, false, false };
            for (int c = 0; c < 8; c++)
            {
                int r = raiz[c]; bool fin = c == 7;
                if (capa == 0)
                {
                    Patron(m, c, fin ? "x...x...x.x.x.xx" : "x...x...x...x...", bomboDuro, 0.62f, 0f, 0f); Patron(m, c, fin ? "...x..x....x.xxx" : "...x..x....x..x.", dembow, 0.42f, 0.04f, 0.12f); Patron(m, c, "x.o.x.o.x.o.x.oo", hihat, 0.16f, 0.35f, 0.02f); Patron(m, c, ".o.o.o.o.o.o.o.o", maraca, 0.15f, -0.4f, 0.02f);
                    int[] pasos = { 0, 3, 6, 8, 11, 14 }; for (int k = 0; k < 6; k++) m.Poner(Bajo(r - 12 + (k == 5 ? 12 : k == 4 ? 7 : 0), m.Paso * 2.2f, 1100f), m.En(c, pasos[k]), 0.52f, 0f, 0f);
                }
                else if (capa == 1)
                {
                    int t = menor[c] ? 3 : 4; int[] arp = { 0, 7, 12, 12 + t, 12, 7, t, 7, 0, 7, 12, 12 + t, 19, 12 + t, 12, 7 };
                    for (int k = 0; k < 16; k++) m.Poner(Sinteti(r + 24 + arp[k], m.Paso * 0.55f, 0.003f, 420f + 90f * c, 2600f, 26f, 1.8f, 0.006f, 0.8f), m.En(c, k), k % 4 == 0 ? 0.30f : 0.20f, k % 2 == 0 ? -0.35f : 0.35f, 0.25f);
                    foreach (int n in Ac(r + 12, menor[c])) m.Poner(Sinteti(n, m.Paso * 15f, 0.09f, 700f, 500f, 1.5f, 0.8f, 0.007f, 0.7f), m.En(c, 0), 0.13f, 0f, 0.35f);
                    if (c % 2 == 1) { Patron(m, c, "............x.x.", tom, 0.34f, -0.2f, 0.25f); Patron(m, c, ".............x.x", tom, 0.26f, 0.25f, 0.25f); }
                    Patron(m, c, "....o.......o...", palmas, 0.26f, 0f, 0.3f);
                }
                else
                {
                    string[] mel = { "0:3:88 3:3:88 6:2:86 8:3:83 11:2:79 13:3:83", "0:3:88 3:3:88 6:2:91 8:6:86", "0:3:89 3:3:88 6:2:86 8:3:84 11:2:81 13:3:84", "0:3:83 3:3:79 6:2:76 8:6:76", "0:3:88 3:3:88 6:2:86 8:3:83 11:2:79 13:3:83", "0:3:91 3:3:88 6:2:86 8:6:83", "0:2:89 2:2:88 4:2:86 6:2:84 8:2:89 10:2:88 12:2:86 14:2:84", "0:2:87 2:2:90 4:2:87 6:2:83 8:1:87 9:1:90 10:1:87 11:1:83 12:4:95" };
                    Melodia(m, c, mel[c], (n, d) => Sinteti(n, d, 0.004f, 1500f, 3200f, 7f, 1.3f, 0.009f, 0.8f), 0.27f, 0.08f, 0.3f);
                    foreach (int k in new[] { 0, 3, 6 }) foreach (int n in Ac(r + 24, menor[c])) m.Poner(Sinteti(n, m.Paso * 1.3f, 0.008f, 700f, 2600f, 12f, 0.9f, 0.008f, 0.9f), m.En(c, k), 0.17f, -0.3f, 0.25f);
                    Patron(m, c, "x...x...x...x...", campana, 0.20f, 0.5f, 0.08f); Patron(m, c, "xxxxxxxxxxxxxxxx", hihat, 0.12f, -0.5f, 0.02f); if (c % 4 == 0) m.Poner(plato, m.En(c, 0), 0.20f, 0f, 0.2f); if (c % 4 == 3) Patron(m, c, "........x.xx.xxx", timbalA, 0.24f, 0.3f, 0.25f);
                    if (c % 2 == 1) m.Poner(Grito(1, 62, 0.09f, 6, 30 + c), m.En(c, 12), 0.30f, 0.2f, 0.35f);
                }
            }
            return m.Mezclar(capa == 0 ? 0.15f : capa == 1 ? 0.09f : 0.10f, 1f, capa == 0 ? 2f : 0f);
        }

        // ---------- JEFA: re oscuro, 142, güira desbocada y bronces ----------
        static float[] Jefa()
        {
            Kit(); Mesa m = new Mesa(142f, 16, 0.03f); int[] raiz = { 38, 38, 39, 38, 38, 38, 36, 37, 43, 43, 39, 38, 43, 39, 37, 37 };
            string[] riff = { "0:2:50 3:1:50 4:2:51 6:2:50 8:2:54 10:2:51 12:4:50", "0:2:50 3:1:50 4:2:51 6:2:50 8:2:57 10:2:55 12:4:54", "0:2:51 3:1:51 4:2:55 6:2:51 8:2:58 10:2:55 12:4:51", "0:2:50 3:1:50 4:2:51 6:2:50 8:1:54 9:1:55 10:1:54 11:1:51 12:4:50" };
            string[] solo = { "0:3:79 3:1:78 4:4:79 8:2:82 10:2:81 12:4:79", "0:3:74 3:1:73 4:4:74 8:2:79 10:2:78 12:4:74", "0:2:75 2:2:79 4:2:82 6:2:87 8:3:86 11:1:84 12:4:82", "0:6:81 6:2:78 8:2:74 10:2:78 12:4:81", "0:3:79 3:1:78 4:4:79 8:2:86 10:2:84 12:4:82", "0:2:82 2:2:79 4:2:75 6:2:79 8:4:82 12:4:87", "0:1:85 1:1:81 2:1:78 3:1:81 4:1:85 5:1:81 6:1:78 7:1:81 8:1:87 9:1:84 10:1:81 11:1:84 12:4:90", "0:8:85 8:8:81" };
            for (int c = 0; c < 16; c++)
            {
                bool b = c >= 8; int r = raiz[c];
                Patron(m, c, "x...x...x...x...", bomboDuro, 0.55f, 0f, 0f); Patron(m, c, "....x.......x...", caja, 0.36f, 0.05f, 0.2f); Patron(m, c, "x.xxx.xxx.xxx.xx", guiraC, 0.22f, 0.4f, 0.03f); Patron(m, c, b ? "x...x...x...x..." : "x.......x.......", campana, 0.16f, 0.5f, 0.08f);
                if (c % 4 == 3) { Patron(m, c, "........x..x..x.", tom, 0.42f, -0.3f, 0.25f); Patron(m, c, ".........x..x..x", tom, 0.36f, 0.3f, 0.25f); }
                if (c % 8 == 0) m.Poner(plato, m.En(c, 0), 0.24f, 0f, 0.25f);
                for (int k = 0; k < 16; k++) if (k % 4 != 1) m.Poner(Bajo(r - 12 + (k == 14 ? 12 : 0), m.Paso * 0.8f, 1700f), m.En(c, k), k % 4 == 0 ? 0.44f : 0.33f, 0f, 0f);
                if (!b) { Melodia(m, c, riff[c % 4], (n, d) => Sinteti(n, d, 0.014f, 480f, 1900f, 6f, 1.0f, 0.008f, 1f), 0.40f, -0.15f, 0.25f, r - (c % 4 == 2 ? 39 : 38)); Melodia(m, c, riff[c % 4], (n, d) => Sinteti(n + 12, d, 0.014f, 600f, 1700f, 6f, 1.0f, 0.01f, 1f), 0.24f, 0.25f, 0.25f, r - (c % 4 == 2 ? 39 : 38)); }
                else { Melodia(m, c, solo[c - 8], (n, d) => Acordeon(n, d, 5600f, 0.01f), 0.34f, 0.1f, 0.3f); foreach (int k in new[] { 0, 6, 12 }) { m.Poner(Sinteti(r + 12, m.Paso * 2f, 0.012f, 500f, 1900f, 8f, 1f, 0.008f, 1f), m.En(c, k), 0.26f, -0.25f, 0.2f); m.Poner(Sinteti(r + 19, m.Paso * 2f, 0.012f, 500f, 1900f, 8f, 1f, 0.008f, 1f), m.En(c, k), 0.2f, 0.25f, 0.2f); } }
                if (c % 2 == 0) { m.Poner(Coro(r + 12, m.Paso * 28f, 50 + c), m.En(c, 0), b ? 0.16f : 0.20f, -0.1f, 0.5f); m.Poner(Coro(r + 19, m.Paso * 28f, 90 + c), m.En(c, 0), b ? 0.11f : 0.14f, 0.2f, 0.5f); }
                if (c == 7 || c == 15) m.Poner(Grito(0, 55, 0.3f, 7, 70 + c), m.En(c, 8), 0.34f, 0f, 0.4f);
            }
            return m.Mezclar(0.16f, 1.15f, 1.5f);
        }

        // ---------- FINAL: amanecer en sol, 90, cumbia mansa ----------
        static float[] Final()
        {
            Kit(); Mesa m = new Mesa(90f, 8, 0.12f); int[] raiz = { 43, 40, 48, 50, 43, 40, 48, 50 }; bool[] menor = { false, true, false, false, false, true, false, false };
            string[] mel = { "0:3:71 3:3:74 6:4:79 12:2:78 14:2:76", "0:6:74 8:2:71 10:2:67 12:4:71", "0:3:72 3:3:76 6:4:79 12:2:76 14:2:74", "0:6:78 8:2:74 10:2:72 12:4:69", "0:3:71 3:3:74 6:4:79 12:2:83 14:2:81", "0:4:79 4:4:76 8:2:74 10:2:71 12:4:67", "0:2:72 2:2:76 4:2:79 6:2:84 8:3:83 11:3:79 14:2:76", "0:4:78 4:2:81 6:2:78 8:6:74" };
            for (int c = 0; c < 8; c++)
            {
                int r = raiz[c]; int[] a = Ac(r + (r > 45 ? 0 : 12), menor[c]);
                Patron(m, c, "x.......x.......", bombo, 0.45f, 0f, 0f); Patron(m, c, "x...x...x...x...", guiraL, 0.17f, 0.35f, 0.05f); Patron(m, c, "..xo..xo..xo..xo", guiraC, 0.14f, 0.35f, 0.05f); Patron(m, c, "..o...xx..o...xo", congaA, 0.20f, -0.32f, 0.15f); Patron(m, c, "x.........x.....", congaG, 0.18f, -0.26f, 0.15f);
                int r0 = r - 12 < 28 ? r : r - 12; m.Poner(Bajo(r0, m.Paso * 6f, 450f), m.En(c, 0), 0.42f, 0f, 0f); m.Poner(Bajo(r0 + 7, m.Paso * 3.2f, 450f), m.En(c, 8), 0.36f, 0f, 0f); m.Poner(Bajo(r0 + 12, m.Paso * 3.2f, 450f), m.En(c, 12), 0.34f, 0f, 0f);
                foreach (int n in a) { m.Poner(Tecla(n, m.Paso * 5f), m.En(c, 0), 0.20f, -0.15f, 0.35f); m.Poner(Tecla(n + (n == a[0] ? 12 : 0), m.Paso * 5f), m.En(c, 6), 0.16f, 0.15f, 0.35f); m.Poner(Tecla(n, m.Paso * 3f), m.En(c, 12), 0.13f, -0.1f, 0.35f); }
                Melodia(m, c, mel[c], (n, d) => Marimba(n, 0.2f), 0.34f, 0.1f, 0.4f); Melodia(m, c, mel[c], (n, d) => Acordeon(n - 12, d, 2600f, 0.007f), 0.13f, -0.25f, 0.35f);
                Patron(m, c, "............o...", campana, 0.07f, 0.5f, 0.3f);
            }
            return m.Mezclar(0.13f, 0.9f, 1f);
        }

        /// <summary>La disco desde afuera: bombo y bajo a través de la muralla. Mono, bucle exacto.</summary>
        public static float[] Disco()
        {
            Kit(); Mesa m = new Mesa(104f, 4, 0.05f); int[] raiz = { 33, 33, 29, 31 };
            for (int c = 0; c < 4; c++) { int r = raiz[c]; Patron(m, c, "x...x...x...x...", bomboDuro, 0.8f, 0f, 0f); Patron(m, c, "...x..x....x..x.", dembow, 0.35f, 0f, 0f); foreach (int k in new[] { 0, 3, 6, 10, 12, 14 }) m.Poner(Bajo(r + (k == 14 ? 12 : k == 10 ? 7 : 0), m.Paso * 2f, 900f), m.En(c, k), 0.55f, 0f, 0f); foreach (int n in Ac(r + 24, c < 2)) for (int k = 2; k < 16; k += 4) m.Poner(Sinteti(n, 0.1f, 0.004f, 900f, 2000f, 15f, 1f, 0.006f, 0.6f), m.En(c, k), 0.2f, 0f, 0.3f); }
            float[] o = m.Mezclar(0.15f, 1f, 2f), b = new float[m.N]; FiltroSinte l1 = FiltroSinte.PasaBajos(185f, 0.8f), l2 = FiltroSinte.PasaBajos(330f, 0.6f), h = FiltroSinte.PasaBanda(700f, 0.8f); for (int v = 0; v < 2; v++) for (int i = 0; i < b.Length; i++) { float x = (o[i * 2] + o[i * 2 + 1]) * 0.5f, y = l2.Paso(l1.Paso(x)) + h.Paso(x) * 0.035f; if (v == 1) b[i] = y; }
            return BancoSonidos.Nivelar(b, 0.17f);
        }
    }

    /// <summary>Sílabas sueltas para el balbuceo: consonante de entrada y vocal. La vista las toca en fila con el tono de cada ficha.</summary>
    public static class BancoVoz
    {
        /// <summary>5 vocales por 5 entradas (nada, m, p, ch, l).</summary>
        public const int Vocales = 5, Entradas = 5, Total = Vocales * Entradas;
        public const float TonoBase = 235f;
        public static int Entrada(char c)
        {
            switch (char.ToLowerInvariant(c)) { case 'm': case 'n': case 'ñ': return 1; case 'p': case 'b': case 't': case 'd': case 'c': case 'k': case 'q': case 'g': case 'v': return 2; case 's': case 'z': case 'f': case 'j': case 'h': case 'x': return 3; case 'l': case 'r': case 'w': return 4; default: return 0; }
        }
        public static float[] Crear(int cual)
        {
            int v = cual % Vocales, e = cual / Vocales, s = 900 + cual * 13; float[] b = Sinte.Nuevo(0.2f); const float cab = 1.22f, f = TonoBase; RuidoSinte r = new RuidoSinte(s); float t0 = 0f, slide = r.Entre(0.92f, 1.10f);
            if (e == 1) { BocaSinte.Cantar(b, 0f, 0.035f, f, f, 4, 4, 0.008f, 0.02f, 0.45f, 0f, 0.02f, 0.75f, s); t0 = 0.03f; }
            else if (e == 2) { Sinte.Soplo(b, 0f, 0.0006f, 0.003f, 0.007f, 2, 1500f + 300f * v, 900f, 1f, 0.55f, s); Sinte.Pum(b, 0f, 260f, 150f, 0.01f, 0.012f, 0.4f); t0 = 0.012f; }
            else if (e == 3) { Sinte.Soplo(b, 0f, 0.012f, 0.018f, 0.012f, 2, 3600f, 2800f, 1.1f, 0.4f, s); t0 = 0.03f; }
            else if (e == 4) { BocaSinte.Cantar(b, 0f, 0.03f, f * 0.95f, f, 2, v, 0.008f, 0.02f, 0.5f, 0f, 0.02f, 1f, s); t0 = 0.022f; }
            BocaSinte.Cantar(b, t0, 0.078f, f * slide, f * (2f - slide), v, v, 0.008f, 0.055f, 0.95f, 0.12f, 0.06f, cab, s + 1);
            float[] o = Sinte.Terminar(b, 1f, 0.001f, 0.02f); float rms = Sinte.Rms(o); Sinte.Escalar(o, Math.Min(0.17f / rms, 0.9f)); return o;
        }
    }
}
