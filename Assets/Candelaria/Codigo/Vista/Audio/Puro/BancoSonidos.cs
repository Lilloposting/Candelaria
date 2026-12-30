using System;
using System.Collections.Generic;

namespace Cande.Vista
{
    /// <summary>Cómo se toca cada sonido: variantes, volumen, alcance en metros y cuánto varía el tono.</summary>
    public sealed class InfoSonido
    {
        public string Clave; public int Variantes = 1; public float Volumen = 0.7f, Alcance = 45f, Tono = 0.06f, Cerca = 3f; public int Maximo = 3; public float Espera = 0.05f;
    }

    /// <summary>Todas las recetas de efectos de sonido. C# puro; Crear se puede llamar desde cualquier hilo.</summary>
    public static class BancoSonidos
    {
        public static readonly List<InfoSonido> Lista = new List<InfoSonido>();
        static readonly Dictionary<string, InfoSonido> por = new Dictionary<string, InfoSonido>();
        static void S(string clave, int variantes, float vol, float alcance, float tono = 0.06f, int maximo = 3, float espera = 0.05f, float cerca = 3f) { InfoSonido i = new InfoSonido { Clave = clave, Variantes = variantes, Volumen = vol, Alcance = alcance, Tono = tono, Maximo = maximo, Espera = espera, Cerca = cerca }; Lista.Add(i); por[clave] = i; }
        public static InfoSonido Info(string clave) { InfoSonido i; return clave != null && por.TryGetValue(clave, out i) ? i : null; }

        static BancoSonidos()
        {
            // pasos por superficie ("paso" a secas usa el suelo donde cae)
            S("paso_asfalto", 4, 0.30f, 22f, 0.10f, 6, 0.02f, 2f); S("paso_pasto", 4, 0.26f, 18f, 0.10f, 6, 0.02f, 2f); S("paso_tierra", 4, 0.30f, 20f, 0.10f, 6, 0.02f, 2f); S("paso_agua", 3, 0.40f, 26f, 0.10f, 6, 0.02f, 2f); S("paso_techo", 3, 0.34f, 30f, 0.08f, 6, 0.02f, 2f); S("paso_adentro", 3, 0.32f, 18f, 0.08f, 6, 0.02f, 2f);
            // contrato
            S("tropiezo", 2, 0.75f, 35f); S("golpe", 3, 0.85f, 45f, 0.08f, 4); S("caida", 2, 0.75f, 40f); S("agua", 1, 0.9f, 60f); S("bocina", 2, 0.75f, 110f, 0.02f, 3, 0.15f, 6f); S("frenazo", 2, 0.65f, 80f); S("motor", 1, 0.55f, 55f, 0.02f, 3, 0.4f, 5f);
            S("reja_abre", 1, 0.9f, 60f); S("reja_falla", 1, 0.85f, 60f); S("reja_acierto", 1, 0.8f, 45f, 0.01f); S("compra", 1, 0.7f, 25f, 0.02f); S("plata", 2, 0.6f, 22f, 0.05f); S("comer", 2, 0.6f, 18f, 0.08f); S("tomar", 1, 0.6f, 18f, 0.08f); S("eructo", 2, 0.8f, 35f, 0.12f); S("vomito", 1, 0.75f, 35f, 0.08f);
            S("perro", 3, 0.8f, 75f, 0.10f, 4, 0.1f, 5f); S("grito", 3, 0.85f, 80f, 0.08f, 4, 0.1f, 5f); S("risa", 2, 0.75f, 45f, 0.10f, 3, 0.2f); S("chancleta", 2, 0.85f, 45f, 0.08f); S("celular", 1, 0.55f, 16f, 0f, 2, 0.5f); S("mensaje", 1, 0.5f, 14f, 0f, 2, 0.2f); S("sirena", 1, 0.6f, 190f, 0.01f, 2, 1f, 12f); S("silbato", 1, 0.7f, 80f, 0.03f, 2, 0.2f, 5f);
            S("trueno", 2, 0.95f, 900f, 0.08f, 2, 0.5f, 200f); S("magia", 1, 0.7f, 45f, 0.03f); S("poder", 1, 0.8f, 55f, 0.04f); S("jefa", 1, 0.95f, 160f, 0f, 1, 1f, 20f); S("victoria", 1, 0.8f, 200f, 0f, 1, 1f, 20f); S("muerte", 1, 0.8f, 90f, 0f, 2, 0.5f, 6f); S("cumbia", 1, 0.8f, 60f, 0f, 2, 1f, 5f); S("petardo", 2, 1f, 160f, 0.08f, 4, 0.03f, 8f); S("vidrio", 2, 0.8f, 55f, 0.06f); S("uber_llega", 1, 0.8f, 140f, 0f, 2, 0.5f, 8f);
            // propias de la vista
            S("salto", 2, 0.35f, 16f, 0.10f); S("aterriza", 2, 0.45f, 22f, 0.08f); S("manotazo", 2, 0.5f, 22f, 0.10f); S("item", 1, 0.5f, 14f, 0.03f); S("botar", 1, 0.45f, 14f, 0.08f); S("curar", 1, 0.5f, 16f, 0.02f); S("revivir", 1, 0.8f, 40f, 0f); S("dano", 2, 0.6f, 20f, 0.10f); S("alerta", 1, 0.6f, 40f, 0.03f, 2, 0.4f); S("trepar", 2, 0.4f, 18f, 0.10f);
            S("clic", 1, 0.40f, 10f, 0.02f, 2, 0.02f); S("mover", 1, 0.22f, 10f, 0.03f, 2, 0.03f); S("error", 1, 0.45f, 10f, 0f, 1, 0.15f); S("aviso", 1, 0.45f, 10f, 0f, 2, 0.1f); S("latido", 1, 0.7f, 10f, 0f, 1, 0.2f); S("cuenta", 1, 0.5f, 10f, 0f, 1, 0.1f); S("mareo", 1, 0.5f, 10f, 0f, 1, 0.5f);
            S("lejos_perro", 2, 0.5f, 300f, 0.10f, 2, 1f, 60f); S("lejos_moto", 1, 0.4f, 300f, 0.06f, 1, 1f, 60f); S("lejos_alarma", 1, 0.3f, 300f, 0f, 1, 1f, 60f); S("lejos_grito", 1, 0.35f, 300f, 0.10f, 1, 1f, 60f);
        }

        // ---------- piezas repetidas ----------
        static readonly float[] ParMetal = { 1f, 2.32f, 3.86f, 5.21f, 6.95f, 9.1f };
        static void Metal(float[] b, float t, float f, float cola, float vol) { int n = ParMetal.Length; float[] fr = new float[n], am = new float[n], ca = new float[n]; for (int i = 0; i < n; i++) { fr[i] = f * ParMetal[i]; am[i] = 1f / (1f + i * 0.6f); ca[i] = cola / (1f + i * 0.8f); } Sinte.Modal(b, t, vol, fr, am, ca); }
        static void Campanita(float[] b, float t, float nota, float cola, float vol) { float f = Sinte.Nota(nota); Sinte.Modal(b, t, vol, new[] { f, f * 2.01f, f * 3.98f, f * 6.2f }, new[] { 1f, 0.35f, 0.22f, 0.08f }, new[] { cola, cola * 0.6f, cola * 0.25f, cola * 0.12f }); }
        static void Madera(float[] b, float t, float f, float vol) { Sinte.Modal(b, t, vol, new[] { f, f * 2.6f, f * 4.9f }, new[] { 1f, 0.5f, 0.25f }, new[] { 0.05f, 0.025f, 0.012f }); }
        static void Granos(float[] b, float t, float dura, int cuantos, float fmin, float fmax, float vol, int semilla) { RuidoSinte r = new RuidoSinte(semilla); for (int i = 0; i < cuantos; i++) { float a = r.U(); Sinte.Soplo(b, t + dura * r.U(), 0.0005f, 0.001f, r.Entre(0.002f, 0.010f), 2, r.Entre(fmin, fmax), r.Entre(fmin, fmax), 2.5f, vol * (0.3f + 0.7f * a * a), semilla * 31 + i); } }
        static void Ladrido(float[] b, float t, float f, float dura, float vol, int s)
        {
            BocaSinte.Cantar(b, t, dura, f * 0.75f, f * 1.5f, 4, 0, 0.012f, dura * 0.9f, vol, 0.75f, 0.35f, 0.92f, s); Sinte.Tono(b, t, dura * 0.7f, f * 1.4f, f * 0.55f, 1, 0.004f, dura * 0.5f, vol * 0.12f); Sinte.Soplo(b, t, 0.004f, dura * 0.4f, dura * 0.35f, 2, 1500f, 700f, 1.2f, vol * 0.30f, s + 7);
        }
        static void Llanta(float[] b, float t, float dura, float vol, int s)
        {
            int i0 = (int)(t * Sinte.Hz), n = (int)(dura * Sinte.Hz); RuidoSinte r = new RuidoSinte(s); float f1 = 0f, f2 = 0f, j = 0f; FiltroSinte bp = FiltroSinte.PasaBanda(1650f, 1.1f);
            for (int i = 0; i < n && i0 + i < b.Length; i++) { float u = i / (float)n; if ((i & 63) == 0) j = j * 0.6f + r.S() * 0.4f; float f = 1080f - 330f * u * u + j * 75f; f1 += f / Sinte.Hz; f2 += f * 1.327f / Sinte.Hz; f1 -= (int)f1; f2 -= (int)f2; float e = Math.Min(1f, u * 14f) * (float)Math.Pow(1f - u, 0.6); b[i0 + i] += bp.Paso(Sinte.Sierra(f1, f / Sinte.Hz) + 0.7f * Sinte.Sierra(f2, f * 1.327f / Sinte.Hz) + r.S() * 0.8f) * e * vol; }
        }
        static void Claxon(float[] b, float t, float dura, float fa, float fb, float vol)
        {
            int i0 = (int)(t * Sinte.Hz), n = (int)((dura + 0.05f) * Sinte.Hz); float a = 0f, c = 0f; FiltroSinte bp = FiltroSinte.Campana(1500f, 1.2f, 9f), lp = FiltroSinte.PasaBajos(4200f, 0.7f);
            for (int i = 0; i < n && i0 + i < b.Length; i++) { float s = i / (float)Sinte.Hz; a += fa / Sinte.Hz; c += fb / Sinte.Hz; a -= (int)a; c -= (int)c; float e = Math.Min(1f, s / 0.012f); if (s > dura) e *= 1f - (s - dura) / 0.05f; b[i0 + i] += Sinte.Satura(lp.Paso(bp.Paso(Sinte.Sierra(a, fa / Sinte.Hz) + Sinte.Sierra(c, fb / Sinte.Hz))) * 0.8f) * e * vol; }
        }

        /// <summary>Genera el sonido. Misma clave y variante dan siempre lo mismo.</summary>
        public static float[] Crear(string clave, int v)
        {
            int s = v * 97 + 11; foreach (char ch in clave) s = s * 31 + ch; RuidoSinte r = new RuidoSinte(s); float[] b;
            switch (clave)
            {
                // ----- pasos: patitas blandas -----
                case "paso_asfalto": b = Sinte.Nuevo(0.16f); Sinte.Pum(b, 0f, 150f + 20f * v, 72f, 0.012f, 0.028f, 0.8f); Sinte.Soplo(b, 0.001f, 0.002f, 0.004f, 0.016f, 0, 1500f + 250f * v, 700f, 0.8f, 0.75f, s); Sinte.Soplo(b, 0.022f, 0.012f, 0.008f, 0.018f, 2, 2600f + 300f * v, 3300f, 1.2f, 0.16f, s + 1); return Sinte.Terminar(b, 0.8f);
                case "paso_pasto": b = Sinte.Nuevo(0.22f); Sinte.Pum(b, 0f, 110f, 62f, 0.012f, 0.028f, 0.45f); Sinte.Soplo(b, 0f, 0.018f, 0.02f, 0.032f, 2, 3000f + 400f * v, 4600f, 0.8f, 0.8f, s); Granos(b, 0.01f, 0.09f, 9, 2500f, 6500f, 0.5f, s); return Sinte.Terminar(b, 0.75f);
                case "paso_tierra": b = Sinte.Nuevo(0.2f); Sinte.Pum(b, 0f, 130f, 66f, 0.012f, 0.03f, 0.6f); Sinte.Soplo(b, 0f, 0.003f, 0.012f, 0.022f, 2, 1200f + 200f * v, 900f, 0.9f, 0.6f, s); Granos(b, 0.004f, 0.08f, 22, 1200f, 4800f, 0.75f, s); return Sinte.Terminar(b, 0.8f);
                case "paso_agua": b = Sinte.Nuevo(0.34f); Sinte.Soplo(b, 0f, 0.004f, 0.02f, 0.05f, 2, 900f, 2400f, 0.8f, 0.9f, s); for (int i = 0; i < 5; i++) { float f = r.Entre(500f, 1300f); Sinte.Tono(b, r.Entre(0.02f, 0.2f), 0.02f, f, f * 1.7f, 0, 0.002f, 0.03f, 0.22f); } return Sinte.Terminar(b, 0.8f);
                case "paso_techo": b = Sinte.Nuevo(0.4f); Metal(b, 0f, 205f + 24f * v, 0.07f, 0.4f); Sinte.Pum(b, 0f, 170f, 90f, 0.01f, 0.03f, 0.7f); Sinte.Soplo(b, 0f, 0.001f, 0.004f, 0.02f, 2, 1900f, 1300f, 1f, 0.4f, s); return Sinte.Terminar(b, 0.8f);
                case "paso_adentro": b = Sinte.Nuevo(0.18f); Madera(b, 0f, 190f + 22f * v, 0.7f); Sinte.Pum(b, 0f, 120f, 80f, 0.01f, 0.025f, 0.5f); Sinte.Soplo(b, 0f, 0.001f, 0.003f, 0.01f, 0, 2200f, 1200f, 0.8f, 0.4f, s); return Sinte.Terminar(b, 0.8f);

                // ----- cuerpo -----
                case "tropiezo": b = Sinte.Nuevo(0.62f); Sinte.Soplo(b, 0f, 0.02f, 0.07f, 0.03f, 2, 2100f, 1100f, 1.1f, 0.6f, s); Sinte.Tono(b, 0.02f, 0.16f, 330f - 40f * v, 150f, 3, 0.01f, 0.05f, 0.35f); Sinte.Pum(b, 0.2f, 190f, 62f, 0.02f, 0.07f, 0.95f); Sinte.Soplo(b, 0.2f, 0.001f, 0.01f, 0.03f, 0, 1700f, 500f, 0.8f, 0.7f, s + 2); Sinte.Pum(b, 0.33f, 150f, 60f, 0.02f, 0.05f, 0.5f); return Sinte.Terminar(b, 0.85f);
                case "golpe": b = Sinte.Nuevo(0.32f); Sinte.Pum(b, 0f, 260f + 35f * v, 70f, 0.018f, 0.06f, 0.95f); Sinte.Soplo(b, 0f, 0.0008f, 0.006f, 0.022f, 2, 1500f + 260f * v, 700f, 0.7f, 1.5f, s); Sinte.Soplo(b, 0.006f, 0.001f, 0.012f, 0.045f, 0, 900f, 300f, 0.8f, 0.7f, s + 3); for (int i = 0; i < b.Length; i++) b[i] = Sinte.Satura(b[i] * 1.5f); return Sinte.Terminar(b, 0.92f);
                case "caida": b = Sinte.Nuevo(0.75f); Sinte.Pum(b, 0f, 170f, 52f, 0.02f, 0.09f, 1f); Sinte.Soplo(b, 0f, 0.001f, 0.02f, 0.05f, 0, 1500f, 350f, 0.8f, 0.9f, s); Sinte.Pum(b, 0.13f + 0.02f * v, 140f, 55f, 0.02f, 0.06f, 0.55f); Sinte.Soplo(b, 0.12f, 0.02f, 0.08f, 0.07f, 2, 900f, 500f, 0.8f, 0.35f, s + 1); { int i0 = (int)(0.16f * Sinte.Hz); float f = 0f; for (int i = 0; i0 + i < b.Length; i++) { float t = i / (float)Sinte.Hz; f += (190f + 70f * Sinte.Sen(t * 13f) * Sinte.Exp(-t * 7f)) / Sinte.Hz; b[i0 + i] += Sinte.Sen(f) * 0.22f * Sinte.Exp(-t * 8f) * Math.Min(1f, i / 200f); } } return Sinte.Terminar(b, 0.9f);
                case "salto": b = Sinte.Nuevo(0.2f); Sinte.Tono(b, 0f, 0.09f, 230f + 30f * v, 430f, 3, 0.008f, 0.06f, 0.5f); Sinte.Soplo(b, 0f, 0.01f, 0.03f, 0.03f, 2, 900f, 2200f, 0.9f, 0.5f, s); return Sinte.Terminar(b, 0.7f);
                case "aterriza": b = Sinte.Nuevo(0.26f); Sinte.Pum(b, 0f, 170f + 15f * v, 58f, 0.016f, 0.05f, 1f); Sinte.Soplo(b, 0f, 0.001f, 0.012f, 0.03f, 0, 1700f, 500f, 0.8f, 0.8f, s); return Sinte.Terminar(b, 0.85f);
                case "manotazo": b = Sinte.Nuevo(0.24f); Sinte.Soplo(b, 0f, 0.05f, 0.02f, 0.03f, 2, 500f + 80f * v, 2600f, 1.4f, 1f, s); return Sinte.Terminar(b, 0.7f);
                case "trepar": b = Sinte.Nuevo(0.26f); Sinte.Soplo(b, 0f, 0.03f, 0.05f, 0.04f, 2, 1400f + 200f * v, 2300f, 1f, 0.8f, s); Granos(b, 0f, 0.15f, 12, 900f, 3000f, 0.5f, s); Sinte.Pum(b, 0.09f, 140f, 80f, 0.01f, 0.03f, 0.5f); return Sinte.Terminar(b, 0.75f);
                case "dano": b = Sinte.Nuevo(0.3f); BocaSinte.Cantar(b, 0f, 0.09f, 330f + 40f * v, 215f, 3, 4, 0.004f, 0.1f, 0.9f, 0.35f, 0.15f, 1.2f, s); return Sinte.Terminar(b, 0.8f);
                case "grito":
                    b = Sinte.Nuevo(1.15f); if (v == 0) BocaSinte.Cantar(b, 0f, 0.75f, 390f, 560f, 0, 0, 0.02f, 0.25f, 1f, 0.35f, 0.12f, 1.18f, s); else if (v == 1) { BocaSinte.Cantar(b, 0f, 0.18f, 330f, 520f, 0, 0, 0.02f, 0.05f, 0.9f, 0.3f, 0.1f, 1.18f, s); BocaSinte.Cantar(b, 0.2f, 0.6f, 560f, 300f, 0, 3, 0.02f, 0.2f, 1f, 0.45f, 0.12f, 1.18f, s + 1); } else BocaSinte.Cantar(b, 0f, 0.8f, 610f, 250f, 1, 0, 0.015f, 0.25f, 1f, 0.5f, 0.15f, 1.18f, s);
                    for (int i = 0; i < b.Length; i++) b[i] = Sinte.Satura(b[i] * 1.6f); Sinte.Eco(b, 0.25f, 1.6f); return Sinte.Terminar(b, 0.88f, 0.002f, 0.1f);
                case "risa": b = Sinte.Nuevo(1.15f); for (int i = 0; i < 6; i++) { float t = i * (0.135f + 0.02f * v), f = (v == 0 ? 330f : 265f) * (1f - 0.055f * i); Sinte.Soplo(b, t, 0.02f, 0.01f, 0.02f, 2, 1500f, 1800f, 0.8f, 0.18f, s + i); BocaSinte.Cantar(b, t + 0.025f, 0.05f, f * 1.12f, f * 0.92f, v == 0 ? 0 : 1, v == 0 ? 0 : 1, 0.008f, 0.05f, 0.95f - 0.09f * i, 0.15f, 0.12f, 1.2f, s + i); } return Sinte.Terminar(b, 0.85f, 0.002f, 0.05f);
                case "eructo": b = Sinte.Nuevo(0.95f + 0.3f * v); BocaSinte.Cantar(b, 0f, 0.55f + 0.3f * v, 92f, 74f, 3, 0, 0.03f, 0.22f, 1f, 1f, 0.35f, 0.95f, s); Sinte.Soplo(b, 0f, 0.05f, 0.4f, 0.1f, 2, 420f, 300f, 1.2f, 0.35f, s); for (int i = 0; i < b.Length; i++) { float t = i / (float)Sinte.Hz; b[i] = Sinte.Satura(b[i] * 1.8f * (0.65f + 0.35f * Sinte.Sen(t * (19f - 5f * t)))); } return Sinte.Terminar(b, 0.88f, 0.003f, 0.06f);
                case "vomito": b = Sinte.Nuevo(1.3f); BocaSinte.Cantar(b, 0f, 0.3f, 180f, 120f, 1, 0, 0.03f, 0.1f, 0.9f, 0.9f, 0.4f, 1.05f, s); Sinte.Soplo(b, 0.32f, 0.03f, 0.22f, 0.12f, 2, 600f, 1400f, 0.8f, 0.8f, s); for (int i = 0; i < 12; i++) { float f = r.Entre(260f, 900f); Sinte.Tono(b, r.Entre(0.35f, 0.95f), 0.02f, f, f * 1.8f, 0, 0.002f, 0.035f, 0.3f); } return Sinte.Terminar(b, 0.85f, 0.003f, 0.05f);
                case "comer": b = Sinte.Nuevo(0.75f); for (int i = 0; i < 3; i++) { float t = i * 0.21f + 0.02f * v; Granos(b, t, 0.06f, 16, 900f + 200f * i, 4200f, 0.8f, s + i * 5); Sinte.Soplo(b, t, 0.004f, 0.02f, 0.02f, 2, 1300f, 700f, 1f, 0.5f, s + i); Sinte.Pum(b, t, 240f, 130f, 0.01f, 0.02f, 0.3f); } return Sinte.Terminar(b, 0.8f);
                case "tomar": b = Sinte.Nuevo(1f); for (int i = 0; i < 4; i++) { float t = i * 0.17f; Sinte.Tono(b, t, 0.05f, 210f + 18f * i, 480f + 30f * i, 0, 0.008f, 0.04f, 0.8f); Sinte.Pum(b, t, 170f, 95f, 0.01f, 0.03f, 0.4f); } BocaSinte.Cantar(b, 0.72f, 0.1f, 200f, 160f, 0, 0, 0.03f, 0.12f, 0.25f, 0.2f, 0.9f, 1.15f, s); return Sinte.Terminar(b, 0.8f, 0.002f, 0.05f);

                // ----- calle -----
                case "agua": b = Sinte.Nuevo(1.5f); Sinte.Pum(b, 0f, 130f, 45f, 0.03f, 0.1f, 0.8f); Sinte.Soplo(b, 0f, 0.008f, 0.08f, 0.22f, 2, 700f, 2300f, 0.6f, 1.2f, s); Sinte.Soplo(b, 0.08f, 0.1f, 0.1f, 0.3f, 1, 2500f, 3800f, 0.7f, 0.35f, s + 1); for (int i = 0; i < 22; i++) { float f = r.Entre(280f, 1200f); Sinte.Tono(b, r.Entre(0.15f, 1.2f), 0.02f, f, f * 1.8f, 0, 0.002f, 0.04f, 0.26f * r.U()); } return Sinte.Terminar(b, 0.92f, 0.001f, 0.1f);
                case "bocina": b = Sinte.Nuevo(v == 0 ? 0.75f : 0.62f); if (v == 0) Claxon(b, 0f, 0.6f, 415f, 523f, 0.9f); else { Claxon(b, 0f, 0.13f, 415f, 523f, 0.9f); Claxon(b, 0.22f, 0.25f, 415f, 523f, 0.9f); } Sinte.Eco(b, 0.2f, 1.8f); return Sinte.Terminar(b, 0.8f, 0.002f, 0.03f);
                case "uber_llega": b = Sinte.Nuevo(1.5f); Claxon(b, 0f, 0.1f, 466f, 587f, 0.85f); Claxon(b, 0.2f, 0.12f, 466f, 587f, 0.85f); Campanita(b, 0.55f, 76, 0.25f, 0.5f); Campanita(b, 0.70f, 81, 0.4f, 0.55f); return Sinte.Terminar(b, 0.82f, 0.002f, 0.1f);
                case "frenazo": b = Sinte.Nuevo(1.15f - 0.25f * v); Llanta(b, 0f, 1.1f - 0.25f * v, 1f, s); return Sinte.Terminar(b, 0.75f, 0.004f, 0.05f);
                case "motor": b = Motor(1.2f, 27f, s); return Sinte.Terminar(b, 0.75f, 0.05f, 0.25f);
                case "sirena": { b = Sinte.Nuevo(3.6f); float f = 0f; FiltroSinte bp = FiltroSinte.Campana(1300f, 1f, 8f); for (int i = 0; i < b.Length; i++) { float t = i / (float)Sinte.Hz, w = 0.5f - 0.5f * Sinte.Sen(t / 1.8f + 0.25f), fr = 620f + 720f * w; f += fr / Sinte.Hz; f -= (int)f; b[i] = bp.Paso(Sinte.Cuadrada(f, fr / Sinte.Hz) * 0.5f + 0.4f * Sinte.Sen(f)) * Math.Min(1f, Math.Min(t / 0.25f, (3.6f - t) / 0.5f)); } Sinte.Eco(b, 0.35f, 2.4f); return Sinte.Terminar(b, 0.6f); }
                case "silbato": { b = Sinte.Nuevo(0.85f); float f = 0f; for (int i = 0; i < b.Length; i++) { float t = i / (float)Sinte.Hz, tr = Sinte.Sen(t * 38f), fr = 2650f + 130f * tr; f += fr / Sinte.Hz; f -= (int)f; float e = t < 0.18f ? 1f : t < 0.24f ? 0f : 1f; if (t > 0.66f) e *= Math.Max(0f, 1f - (t - 0.66f) / 0.12f); b[i] = (Sinte.Sen(f) * 0.8f + 0.15f * Sinte.Sen(f * 2f) + r.S() * 0.16f) * (0.62f + 0.38f * tr) * e; } Sinte.Eco(b, 0.2f, 1.7f); return Sinte.Terminar(b, 0.65f, 0.004f, 0.04f); }
                case "trueno": { b = Sinte.Nuevo(4.2f); float cafe = 0f; FiltroSinte l1 = FiltroSinte.PasaBajos(170f, 0.7f), l2 = FiltroSinte.PasaBajos(900f, 0.7f), m1 = FiltroSinte.PasaBanda(360f, 0.5f); float env = 0f, meta = 1f; for (int i = 0; i < b.Length; i++) { float t = i / (float)Sinte.Hz; if (i % 2400 == 0) meta = r.Entre(0.25f, 1f); env += (meta - env) * 0.0006f; float w = r.S(); cafe = cafe * 0.985f + w * 0.15f; float e = Math.Min(1f, t / 0.03f) * Sinte.Exp(-t * 0.95f); b[i] = l1.Paso(cafe * 1.5f) * e * (0.4f + env) + m1.Paso(w) * e * env * env * 1.7f + l2.Paso(w) * Sinte.Exp(-t * (v == 0 ? 6f : 14f)) * 0.55f * Math.Min(1f, t / 0.004f); } for (int i = 0; i < b.Length; i++) b[i] = Sinte.Satura(b[i] * 1.7f); return Sinte.Terminar(b, 0.92f, 0.001f, 0.6f); }
                case "petardo": b = Sinte.Nuevo(1.6f); Sinte.Pum(b, 0f, 320f, 48f, 0.012f, 0.07f, 1f); Sinte.Soplo(b, 0f, 0.0004f, 0.012f, 0.035f, 0, 9000f, 1200f, 0.7f, 1.7f, s); Sinte.Soplo(b, 0.01f, 0.002f, 0.05f, 0.16f, 0, 1100f, 260f, 0.7f, 0.7f, s + 1); if (v == 1) for (int i = 0; i < 14; i++) Sinte.Soplo(b, 0.12f + r.U() * 0.7f, 0.0005f, 0.002f, 0.007f, 2, r.Entre(1500f, 4500f), 1500f, 0.8f, r.Entre(0.2f, 0.7f), s + 9 + i); for (int i = 0; i < b.Length; i++) b[i] = Sinte.Satura(b[i] * 1.6f); Sinte.Eco(b, 0.45f, 2.4f); return Sinte.Terminar(b, 0.95f, 0.0005f, 0.1f);
                case "vidrio": b = Sinte.Nuevo(1.1f); Sinte.Soplo(b, 0f, 0.0005f, 0.01f, 0.05f, 1, 3500f, 4500f, 0.8f, 0.8f, s); for (int i = 0; i < 26; i++) { float t = i < 9 ? r.U() * 0.02f : r.Entre(0.05f, 0.6f), f = r.Entre(1700f, 7200f); Sinte.Modal(b, t, r.Entre(0.08f, 0.32f), new[] { f, f * 1.47f }, new[] { 1f, 0.5f }, new[] { r.Entre(0.02f, 0.11f), 0.03f }); } return Sinte.Terminar(b, 0.82f, 0.0005f, 0.08f);
                case "chancleta": b = Sinte.Nuevo(0.5f); Sinte.Soplo(b, 0f, 0.13f, 0.01f, 0.02f, 2, 420f, 2000f + 200f * v, 1.6f, 0.45f, s); Sinte.Soplo(b, 0.17f, 0.0006f, 0.006f, 0.018f, 2, 1250f + 200f * v, 900f, 0.8f, 2.2f, s + 1); Sinte.Pum(b, 0.17f, 420f, 170f, 0.01f, 0.035f, 0.9f); Madera(b, 0.17f, 640f, 0.35f); for (int i = 0; i < b.Length; i++) b[i] = Sinte.Satura(b[i] * 1.9f); return Sinte.Terminar(b, 0.9f);
                case "perro": b = Sinte.Nuevo(v == 2 ? 0.75f : 0.55f); if (v == 0) Ladrido(b, 0f, 300f, 0.10f, 1f, s); else if (v == 1) { Ladrido(b, 0f, 340f, 0.07f, 0.85f, s); Ladrido(b, 0.23f, 320f, 0.09f, 1f, s + 1); } else { BocaSinte.Cantar(b, 0f, 0.5f, 118f, 96f, 4, 3, 0.05f, 0.15f, 1f, 1f, 0.5f, 0.85f, s); } for (int i = 0; i < b.Length; i++) b[i] = Sinte.Satura(b[i] * 1.8f); return Sinte.Terminar(b, 0.88f, 0.002f, 0.05f);

                // ----- reja -----
                case "reja_abre": { b = Sinte.Nuevo(1.7f); float f = 0f; RuidoSinte q = new RuidoSinte(s); FiltroSV sv = new FiltroSV(); float j = 0f; int n = (int)(1.05f * Sinte.Hz); for (int i = 0; i < n; i++) { float t = i / (float)Sinte.Hz, u = i / (float)n; if ((i & 63) == 0) { j = j * 0.8f + q.S() * 0.2f; sv.Fijar(1500f + 900f * u + 300f * j, 5f); } float fr = 330f + 260f * u + 90f * Sinte.Sen(t * 2.2f) + 60f * j; f += fr / Sinte.Hz; f -= (int)f; sv.Paso(Sinte.Sierra(f, fr / Sinte.Hz)); b[i] += sv.Banda * 1.9f * Math.Min(1f, u * 10f) * Math.Min(1f, (1f - u) * 8f) * (0.6f + 0.4f * Sinte.Sen(t * 23f)); } Metal(b, 0f, 480f, 0.05f, 0.4f); Metal(b, 1.08f, 208f, 0.16f, 0.5f); Sinte.Pum(b, 1.08f, 170f, 75f, 0.02f, 0.06f, 0.55f); Sinte.Soplo(b, 1.08f, 0.0008f, 0.008f, 0.03f, 2, 1700f, 900f, 0.8f, 0.6f, s); Sinte.Eco(b, 0.25f, 1.4f); return Sinte.Terminar(b, 0.88f, 0.002f, 0.1f); }
                case "reja_falla": b = Sinte.Nuevo(0.9f); Metal(b, 0f, 132f, 0.14f, 0.9f); Metal(b, 0.075f, 121f, 0.18f, 0.7f); Sinte.Soplo(b, 0f, 0.001f, 0.01f, 0.03f, 2, 1500f, 800f, 0.8f, 0.7f, s); Sinte.Tono(b, 0.05f, 0.22f, 165f, 118f, 2, 0.005f, 0.08f, 0.24f); Sinte.Eco(b, 0.3f, 1.4f); return Sinte.Terminar(b, 0.88f, 0.001f, 0.06f);
                case "reja_acierto": b = Sinte.Nuevo(0.8f); Metal(b, 0f, 880f, 0.03f, 0.5f); Sinte.Pum(b, 0f, 300f, 140f, 0.01f, 0.03f, 0.5f); Campanita(b, 0.05f, 79, 0.16f, 0.6f); Campanita(b, 0.13f, 86, 0.22f, 0.6f); return Sinte.Terminar(b, 0.8f, 0.001f, 0.05f);

                // ----- plata, celular, interfaz -----
                case "compra": b = Sinte.Nuevo(0.95f); Sinte.Soplo(b, 0f, 0.001f, 0.012f, 0.02f, 2, 2300f, 1500f, 1f, 0.8f, s); Madera(b, 0.0f, 420f, 0.4f); Sinte.Soplo(b, 0.09f, 0.001f, 0.012f, 0.02f, 2, 2700f, 1700f, 1f, 0.7f, s + 1); Campanita(b, 0.16f, 93, 0.3f, 0.7f); Campanita(b, 0.165f, 98, 0.24f, 0.4f); Granos(b, 0.2f, 0.3f, 10, 4000f, 8000f, 0.25f, s); return Sinte.Terminar(b, 0.8f, 0.001f, 0.06f);
                case "plata": b = Sinte.Nuevo(0.55f); for (int i = 0; i < 3 + v; i++) { float f = r.Entre(3100f, 4300f); Sinte.Modal(b, i * 0.055f + 0.01f * r.U(), 0.7f, new[] { f, f * 1.52f, f * 2.1f }, new[] { 1f, 0.6f, 0.2f }, new[] { 0.06f, 0.045f, 0.02f }); } return Sinte.Terminar(b, 0.7f, 0.001f, 0.04f);
                case "celular": { b = Sinte.Nuevo(1.9f); int[] no = { 76, 81, 83, 88, 85, 83, 76, 78 }; for (int k = 0; k < 2; k++) for (int i = 0; i < no.Length; i++) { float t = k * 0.95f + i * 0.095f; Campanita(b, t, no[i], 0.09f, 0.55f); Sinte.Tono(b, t, 0.05f, Sinte.Nota(no[i]), Sinte.Nota(no[i]), 3, 0.003f, 0.03f, 0.2f); } return Sinte.Terminar(b, 0.7f, 0.001f, 0.1f); }
                case "mensaje": b = Sinte.Nuevo(0.5f); Sinte.Tono(b, 0f, 0.035f, 620f, 940f, 0, 0.004f, 0.04f, 0.7f); Campanita(b, 0.09f, 88, 0.14f, 0.7f); return Sinte.Terminar(b, 0.7f, 0.001f, 0.04f);
                case "clic": b = Sinte.Nuevo(0.09f); Madera(b, 0f, 720f, 0.8f); Sinte.Soplo(b, 0f, 0.0005f, 0.002f, 0.004f, 2, 3000f, 2000f, 1f, 0.4f, s); return Sinte.Terminar(b, 0.7f);
                case "mover": b = Sinte.Nuevo(0.06f); Madera(b, 0f, 980f, 0.8f); return Sinte.Terminar(b, 0.6f);
                case "error": b = Sinte.Nuevo(0.36f); Sinte.Tono(b, 0f, 0.09f, 233f, 220f, 2, 0.004f, 0.02f, 0.5f); Sinte.Tono(b, 0.13f, 0.14f, 175f, 160f, 2, 0.004f, 0.05f, 0.5f); { FiltroSinte l = FiltroSinte.PasaBajos(1700f, 0.7f); for (int i = 0; i < b.Length; i++) b[i] = l.Paso(b[i]); } return Sinte.Terminar(b, 0.65f);
                case "aviso": b = Sinte.Nuevo(0.5f); Campanita(b, 0f, 81, 0.12f, 0.7f); Campanita(b, 0.08f, 85, 0.16f, 0.6f); return Sinte.Terminar(b, 0.65f, 0.001f, 0.04f);
                case "cuenta": b = Sinte.Nuevo(0.28f); Campanita(b, 0f, 69, 0.08f, 0.8f); Madera(b, 0f, 440f, 0.5f); return Sinte.Terminar(b, 0.7f);
                case "item": b = Sinte.Nuevo(0.32f); Sinte.Tono(b, 0f, 0.05f, 440f, 760f, 3, 0.004f, 0.03f, 0.6f); Sinte.Tono(b, 0.06f, 0.06f, 760f, 1150f, 3, 0.004f, 0.06f, 0.5f); return Sinte.Terminar(b, 0.7f);
                case "botar": b = Sinte.Nuevo(0.32f); Sinte.Tono(b, 0f, 0.08f, 620f, 300f, 3, 0.004f, 0.04f, 0.5f); Sinte.Pum(b, 0.12f, 180f, 90f, 0.01f, 0.04f, 0.7f); return Sinte.Terminar(b, 0.7f);
                case "alerta": b = Sinte.Nuevo(0.6f); Sinte.Tono(b, 0f, 0.07f, 587f, 587f, 1, 0.004f, 0.03f, 0.4f); Sinte.Tono(b, 0.09f, 0.22f, 880f, 932f, 1, 0.004f, 0.14f, 0.5f, 0.02f, 9f); { FiltroSinte l = FiltroSinte.PasaBajos(3200f, 0.9f); for (int i = 0; i < b.Length; i++) b[i] = l.Paso(b[i]); } Sinte.Eco(b, 0.25f, 1.2f); return Sinte.Terminar(b, 0.75f, 0.001f, 0.05f);
                case "latido": b = Sinte.Nuevo(0.6f); Sinte.Pum(b, 0f, 120f, 52f, 0.03f, 0.09f, 1f); Sinte.Pum(b, 0.19f, 105f, 48f, 0.03f, 0.08f, 0.7f); for (int i = 0; i < b.Length; i++) b[i] = Sinte.Satura(b[i] * 2.2f); return Sinte.Terminar(b, 0.85f);
                case "mareo": { b = Sinte.Nuevo(1.4f); float f = 0f; for (int i = 0; i < b.Length; i++) { float t = i / (float)Sinte.Hz, fr = 290f + 120f * Sinte.Sen(t * 1.6f) - 60f * t; f += fr / Sinte.Hz; f -= (int)f; b[i] = (Sinte.Sen(f) + 0.4f * Sinte.Sen(f * 1.5f)) * 0.5f * Math.Min(1f, Math.Min(t / 0.2f, (1.4f - t) / 0.6f)); } Sinte.Eco(b, 0.7f, 2f); return Sinte.Terminar(b, 0.6f); }

                // ----- fantasía -----
                case "magia": b = Sinte.Nuevo(1.4f); { int[] no = { 74, 78, 81, 85, 86, 90, 93 }; for (int i = 0; i < no.Length; i++) Campanita(b, i * 0.055f, no[i], 0.3f, 0.45f); } Sinte.Soplo(b, 0f, 0.3f, 0.05f, 0.15f, 1, 5000f, 8000f, 0.8f, 0.12f, s); Sinte.Eco(b, 0.5f, 1.7f); return Sinte.Terminar(b, 0.78f, 0.001f, 0.15f);
                case "curar": b = Sinte.Nuevo(0.7f); { int[] no = { 72, 76, 79 }; for (int i = 0; i < 3; i++) Campanita(b, i * 0.07f, no[i], 0.2f, 0.6f); } return Sinte.Terminar(b, 0.7f, 0.001f, 0.06f);
                case "revivir": b = Sinte.Nuevo(1.5f); { int[] no = { 62, 66, 69, 74, 78 }; for (int i = 0; i < no.Length; i++) { Campanita(b, i * 0.09f, no[i] + 12, 0.35f, 0.4f); Sinte.Tono(b, i * 0.09f, 0.12f, Sinte.Nota(no[i]), Sinte.Nota(no[i]), 3, 0.01f, 0.3f, 0.25f); } } Sinte.Eco(b, 0.4f, 1.6f); return Sinte.Terminar(b, 0.8f, 0.001f, 0.15f);
                case "poder": b = Sinte.Nuevo(1.3f); Sinte.Soplo(b, 0f, 0.26f, 0.02f, 0.1f, 2, 260f, 4200f, 2.2f, 1f, s); Sinte.Tono(b, 0f, 0.28f, 110f, 440f, 1, 0.05f, 0.05f, 0.25f); { int[] no = { 57, 64, 69, 73 }; foreach (int k in no) Sinte.Tono(b, 0.29f, 0.18f, Sinte.Nota(k), Sinte.Nota(k), 1, 0.003f, 0.45f, 0.2f, 0.006f, 5f); } Sinte.Pum(b, 0.29f, 190f, 50f, 0.03f, 0.12f, 0.9f); { FiltroSV l = new FiltroSV(); for (int i = 0; i < b.Length; i++) { float t = i / (float)Sinte.Hz; if ((i & 31) == 0) l.Fijar(t < 0.29f ? 9000f : 900f + 5200f * Sinte.Exp(-(t - 0.29f) * 5f), 0.8f); l.Paso(b[i]); b[i] = Sinte.Satura(l.Bajo * 1.3f); } } Sinte.Eco(b, 0.35f, 1.5f); return Sinte.Terminar(b, 0.86f, 0.002f, 0.12f);
                case "jefa": b = Sinte.Nuevo(3.0f); { float[] tt = { 0f, 0.42f, 0.84f }; int[] raiz = { 38, 38, 39 }; for (int k = 0; k < 3; k++) { float du = k == 2 ? 1.25f : 0.22f; int[] ac = { 0, 7, 12, 15, 18 }; foreach (int a in ac) Sinte.Tono(b, tt[k], du, Sinte.Nota(raiz[k] + a) * 0.985f, Sinte.Nota(raiz[k] + a), 1, 0.02f, 0.35f, 0.17f, k == 2 ? 0.012f : 0f, 5.5f); Sinte.Pum(b, tt[k], 120f, 38f, 0.05f, k == 2 ? 0.5f : 0.16f, 1.1f); Sinte.Soplo(b, tt[k], 0.001f, 0.02f, k == 2 ? 0.45f : 0.08f, 1, 4500f, 3000f, 0.7f, 0.16f, s + k); } } { FiltroSV l = new FiltroSV(); for (int i = 0; i < b.Length; i++) { if ((i & 31) == 0) { float t = i / (float)Sinte.Hz; l.Fijar(900f + 2600f * Math.Min(1f, t / 1.4f), 0.8f); } l.Paso(b[i]); b[i] = Sinte.Satura(l.Bajo * 1.4f); } } Sinte.Eco(b, 0.45f, 2.4f); return Sinte.Terminar(b, 0.92f, 0.001f, 0.4f);
                case "victoria": b = Sinte.Nuevo(3.0f); { int[] no = { 67, 67, 72, 76, 74, 76, 79 }; float[] tt = { 0f, 0.15f, 0.3f, 0.6f, 0.9f, 1.05f, 1.2f }, du = { 0.1f, 0.1f, 0.22f, 0.22f, 0.1f, 0.1f, 0.85f }; for (int i = 0; i < no.Length; i++) { float f = Sinte.Nota(no[i]); Sinte.Tono(b, tt[i], du[i], f, f, 1, 0.012f, 0.1f, 0.3f, 0.008f, 6f); Sinte.Tono(b, tt[i], du[i], f * 0.7493f, f * 0.7493f, 1, 0.012f, 0.1f, 0.2f); Sinte.Tono(b, tt[i], du[i], f * 0.5f, f * 0.5f, 2, 0.012f, 0.1f, 0.14f); } } for (int i = 0; i < 9; i++) Sinte.Pum(b, i * 0.15f, 180f, 60f, 0.02f, 0.06f, i % 2 == 0 ? 0.7f : 0.3f); Sinte.Soplo(b, 1.2f, 0.001f, 0.05f, 0.4f, 1, 5000f, 4000f, 0.7f, 0.3f, s); { FiltroSinte l = FiltroSinte.PasaBajos(4300f, 0.8f); for (int i = 0; i < b.Length; i++) b[i] = Sinte.Satura(l.Paso(b[i]) * 1.2f); } Sinte.Eco(b, 0.35f, 1.8f); return Sinte.Terminar(b, 0.86f, 0.002f, 0.3f);
                case "muerte": { b = Sinte.Nuevo(2.7f); float[] fr = { 233f, 220f, 208f, 185f }, tt = { 0f, 0.42f, 0.84f, 1.26f }; FiltroSV l = new FiltroSV(); for (int k = 0; k < 4; k++) { float du = k == 3 ? 0.95f : 0.33f; Sinte.Tono(b, tt[k], du, fr[k] * 1.02f, fr[k] * (k == 3 ? 0.9f : 0.985f), 1, 0.03f, k == 3 ? 0.3f : 0.06f, 0.6f, k == 3 ? 0.03f : 0.004f, 5.2f); } for (int i = 0; i < b.Length; i++) { float t = i / (float)Sinte.Hz; if ((i & 31) == 0) { float g = t < 1.26f ? (t % 0.42f) / 0.42f : (float)Math.Abs(Sinte.Sen((t - 1.26f) * 1.3f)); l.Fijar(520f + 1500f * (float)Math.Sin(Math.PI * Math.Min(1f, g * 1.15f)), 1.6f); } l.Paso(b[i]); b[i] = l.Bajo; } Sinte.Eco(b, 0.3f, 1.8f); return Sinte.Terminar(b, 0.82f, 0.003f, 0.15f); }
                case "cumbia": return Musica.Parlante();

                // ----- lo que se oye de lejos -----
                case "lejos_perro": b = Sinte.Nuevo(1.8f); for (int i = 0; i < 2 + v; i++) Ladrido(b, i * 0.31f, 290f + 40f * v, 0.09f, 1f, s + i); return Lejano(b, 1300f, 0.7f);
                case "lejos_moto": { b = Sinte.Nuevo(4.5f); float f = 0f, g = 0f; for (int i = 0; i < b.Length; i++) { float t = i / (float)Sinte.Hz, m = t < 1.4f ? t / 1.4f : t < 1.6f ? 0.35f : Math.Min(1f, 0.35f + (t - 1.6f) / 2.2f), fr = 62f + 95f * m; f += fr / Sinte.Hz; f -= (int)f; g += fr * 0.5f / Sinte.Hz; g -= (int)g; b[i] = Sinte.Satura((Sinte.Sierra(f, fr / Sinte.Hz) + 0.6f * Sinte.Cuadrada(g, fr * 0.5f / Sinte.Hz) + r.S() * 0.2f) * 1.4f) * Math.Min(1f, Math.Min(t / 1.2f, (4.5f - t) / 1.8f)); } return Lejano(b, 800f, 0.6f); }
                case "lejos_alarma": b = Sinte.Nuevo(4.6f); for (int i = 0; i < 8; i++) Sinte.Tono(b, i * 0.5f, 0.42f, i % 4 < 2 ? 900f : 1250f, i % 4 < 2 ? 1500f : 1250f, 2, 0.01f, 0.03f, 0.5f); return Lejano(b, 1500f, 0.5f);
                case "lejos_grito": b = Sinte.Nuevo(2f); BocaSinte.Cantar(b, 0f, 0.25f, 260f, 330f, 1, 1, 0.03f, 0.05f, 0.9f, 0.4f, 0.1f, 1.05f, s); BocaSinte.Cantar(b, 0.33f, 0.6f, 340f, 250f, 0, 3, 0.03f, 0.2f, 1f, 0.4f, 0.1f, 1.05f, s + 1); return Lejano(b, 1200f, 0.7f);
            }
            return null;
        }
        static float[] Lejano(float[] b, float corte, float pico) { FiltroSinte l = FiltroSinte.PasaBajos(corte, 0.7f), h = FiltroSinte.PasaAltos(140f, 0.7f); for (int i = 0; i < b.Length; i++) b[i] = h.Paso(l.Paso(b[i])); Sinte.Eco(b, 1.3f, 3.2f); return Sinte.Terminar(b, pico, 0.01f, 0.4f); }

        /// <summary>Motor en ralentí: cuatro explosiones por vuelta con algo de cojera. Es un bucle exacto si dura vueltas enteras.</summary>
        static float[] Motor(float segundos, float vueltas, int s)
        {
            int n = (int)(segundos * Sinte.Hz); float[] b = new float[n]; RuidoSinte r = new RuidoSinte(s); float f = 0f; FiltroSV l = new FiltroSV(), r1 = new FiltroSV(); l.Fijar(420f, 0.9f); r1.Fijar(105f, 3f); float[] fuerza = { 1f, 0.72f, 0.9f, 0.62f };
            for (int i = 0; i < n * 2; i++) { f += vueltas / Sinte.Hz; if (f >= 1f) f -= 1f; float g = f * 4f; int c = (int)g; g -= c; float e = Sinte.Exp(-g * 5f) * fuerza[c & 3]; float x = e * (0.7f + 0.5f * r.S()) - 0.25f; l.Paso(x); r1.Paso(x); if (i >= n) b[i - n] = Sinte.Satura((l.Bajo * 1.1f + r1.Banda * 0.9f) * 1.6f); }
            return b;
        }

        // ---------- bucles de ambiente ----------
        public static readonly string[] Ambientes = { "grillos", "viento", "autos", "lluvia", "agua_corre", "pajaros", "motor_bucle", "disco" };
        public static float[] CrearAmbiente(string clave)
        {
            int s = 77; foreach (char ch in clave) s = s * 31 + ch; RuidoSinte r = new RuidoSinte(s); float[] b;
            switch (clave)
            {
                case "grillos":
                    {
                        b = Sinte.Nuevo(9f); RuidoSinte q = new RuidoSinte(5);
                        for (int g = 0; g < 5; g++)
                        {
                            float fr = q.Entre(3900f, 5200f), cada = q.Entre(0.55f, 1.25f), vol = q.Entre(0.12f, 0.5f), t = q.U() * cada; int pulsos = 3 + (int)(q.U() * 3f);
                            while (t < 9f) { for (int p = 0; p < pulsos; p++) { int i0 = (int)((t + p * 0.034f) * Sinte.Hz), n = (int)(0.02f * Sinte.Hz); for (int i = 0; i < n && i0 + i < b.Length; i++) { float u = i / (float)n; b[i0 + i] += Sinte.Sen(i * (fr + 160f * u) / Sinte.Hz) * (float)Math.Sin(Math.PI * u) * vol; } } t += cada * q.Entre(0.92f, 1.12f); }
                        }
                        FiltroSinte h = FiltroSinte.PasaBanda(4500f, 0.5f); for (int i = 0; i < b.Length; i++) b[i] += h.Paso(r.S()) * 0.035f; b = Sinte.Bucle(b, 1f); return Nivelar(b, 0.075f);
                    }
                case "viento":
                    { b = Sinte.Nuevo(13f); FiltroSV f = new FiltroSV(), g = new FiltroSV(); for (int i = 0; i < b.Length; i++) { float t = i / (float)Sinte.Hz, a = 0.5f + 0.28f * Sinte.Sen(t * 0.11f) + 0.22f * Sinte.Sen(t * 0.27f + 0.3f); if ((i & 63) == 0) { f.Fijar(240f + 330f * a, 1.5f); g.Fijar(700f + 500f * a, 4f); } float w = r.S(); f.Paso(w); g.Paso(w); b[i] = f.Banda * (0.35f + a) + g.Banda * a * a * 0.25f; } b = Sinte.Bucle(b, 2f); return Nivelar(b, 0.09f); }
                case "autos":
                    { b = Sinte.Nuevo(14f); FiltroSV f = new FiltroSV(); float cafe = 0f; for (int i = 0; i < b.Length; i++) { float t = i / (float)Sinte.Hz, a = 0.45f + 0.35f * (float)Math.Pow(0.5f + 0.5f * Sinte.Sen(t * 0.16f), 3) + 0.4f * (float)Math.Pow(0.5f + 0.5f * Sinte.Sen(t * 0.23f + 0.4f), 5); if ((i & 63) == 0) f.Fijar(150f + 330f * a, 0.8f); float w = r.S(); cafe = cafe * 0.97f + w * 0.2f; f.Paso(cafe); b[i] = f.Bajo * a; } b = Sinte.Bucle(b, 2f); return Nivelar(b, 0.08f); }
                case "lluvia":
                    { b = Sinte.Nuevo(9f); FiltroSinte h = FiltroSinte.PasaAltos(900f, 0.6f), l = FiltroSinte.PasaBajos(7500f, 0.6f), m = FiltroSinte.PasaBanda(420f, 0.7f); for (int i = 0; i < b.Length; i++) { float w = r.S(); b[i] = l.Paso(h.Paso(w)) * 0.30f + m.Paso(w) * 0.22f; } for (int i = 0; i < 900; i++) { float t = r.U() * 8.9f, f = r.Entre(1300f, 5200f); Sinte.Soplo(b, t, 0.0005f, 0.001f, r.Entre(0.002f, 0.007f), 2, f, f * 0.7f, 2f, r.U() * r.U() * 0.9f, i); } b = Sinte.Bucle(b, 1f); return Nivelar(b, 0.11f); }
                case "agua_corre":
                    { b = Sinte.Nuevo(9f); FiltroSinte m = FiltroSinte.PasaBanda(620f, 0.6f), h = FiltroSinte.PasaBanda(2300f, 0.7f); for (int i = 0; i < b.Length; i++) { float w = r.S(), t = i / (float)Sinte.Hz; b[i] = m.Paso(w) * (0.5f + 0.1f * Sinte.Sen(t * 0.7f)) + h.Paso(w) * 0.16f; } for (int i = 0; i < 260; i++) { float f = r.Entre(300f, 950f); Sinte.Tono(b, r.U() * 8.9f, 0.018f, f, f * r.Entre(1.3f, 1.9f), 0, 0.003f, 0.04f, 0.18f * r.U()); } b = Sinte.Bucle(b, 1f); return Nivelar(b, 0.10f); }
                case "pajaros":
                    {
                        b = Sinte.Nuevo(12f);
                        for (int a = 0; a < 5; a++)
                        {
                            float fb = r.Entre(2300f, 4200f), t = r.U() * 1.5f, vol = r.Entre(0.25f, 0.8f); int tipo = a % 3;
                            while (t < 11.4f) { int n = 2 + (int)(r.U() * 5f); for (int k = 0; k < n; k++) { float f = fb * r.Entre(0.92f, 1.1f); if (tipo == 0) Sinte.Tono(b, t + k * 0.11f, 0.05f, f * 0.8f, f * 1.25f, 0, 0.01f, 0.02f, vol); else if (tipo == 1) Sinte.Tono(b, t + k * 0.075f, 0.03f, f * 1.3f, f, 0, 0.006f, 0.02f, vol); else Sinte.Tono(b, t + k * 0.2f, 0.13f, f, f * 0.93f, 0, 0.02f, 0.03f, vol, 0.03f, 28f); } t += r.Entre(1.1f, 3.4f); }
                        }
                        Sinte.Eco(b, 0.5f, 2f); b = Sinte.Bucle(b, 1f); return Nivelar(b, 0.055f);
                    }
                case "motor_bucle": b = Motor(1f, 30f, 9); return Nivelar(b, 0.17f);
                case "disco": return Musica.Disco();
            }
            return null;
        }
        /// <summary>Deja el RMS en el nivel pedido sin pasarse de 0.9 de pico.</summary>
        public static float[] Nivelar(float[] b, float rms) { double m = 0; for (int i = 0; i < b.Length; i++) m += b[i]; float c = (float)(m / b.Length); for (int i = 0; i < b.Length; i++) b[i] -= c; float a = Sinte.Rms(b), p = Sinte.Pico(b); if (a > 1e-6f) Sinte.Escalar(b, Math.Min(rms / a, 0.9f / p)); return b; }
    }
}
