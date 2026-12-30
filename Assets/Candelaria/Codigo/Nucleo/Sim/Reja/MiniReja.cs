using System;

namespace Cande
{
    /// <summary>
    /// Cuentas del minijuego de la reja. Las usan igual la sala (para validar) y la interfaz (para dibujar la aguja y la zona verde).
    /// Dificultad 0..1: bajo 0.5 hay llaves (3 rondas), desde 0.5 no hay (5 rondas).
    /// </summary>
    public static class MiniReja
    {
        public const string Tipo = "reja";
        /// <summary>Segundos minimos por ronda: nadie acierta mas rapido.</summary>
        public const float MinRonda = 0.35f;
        /// <summary>Sin aciertos ni fallos por este rato, se suelta sola.</summary>
        public const float MaxEspera = 25f;

        public static int Rondas(float dif) { return dif < 0.5f ? 3 : 5; }
        public static float Dificultad(bool llaves, float curadera, int suerte, int sostienen, bool jefaCerca, bool lluvia, bool yaCedio)
        {
            float d = (llaves ? 0.1f : 0.62f) + curadera * 0.0028f - (suerte - 3) * 0.025f - Math.Min(sostienen, 2) * 0.14f;
            if (jefaCerca) d += 0.12f; if (lluvia) d += 0.05f; if (yaCedio) d -= 0.15f;
            return llaves ? Mate.Limitar(d, 0f, 0.49f) : Mate.Limitar(d, 0.5f, 1f);
        }
        /// <summary>Ancho de la zona verde, en radianes.</summary>
        public static float Zona(float dif) { return Mate.Mezcla(1.55f, 0.42f, Mate.Uno(dif)); }
        /// <summary>Rapidez de la aguja, radianes por segundo.</summary>
        public static float Giro(float dif, int ronda) { return Mate.Mezcla(2.5f, 4.8f, Mate.Uno(dif)) + ronda * 0.22f; }
        /// <summary>Angulo de la aguja t segundos despues de partir la ronda (ronda = aciertos de este intento). Cambia de sentido en cada una.</summary>
        public static float Aguja(int semilla, int ronda, float dif, float t) { return Mate.Angulo(Suerte(semilla, ronda, 1) * Mate.DosPI + Giro(dif, ronda) * t * ((ronda & 1) == 0 ? 1f : -1f)); }
        /// <summary>Centro de la zona verde: mientras mas dificil, mas se mueve.</summary>
        public static float Centro(int semilla, int ronda, float dif, float t)
        {
            float f = Suerte(semilla, ronda, 2) * Mate.DosPI;
            return Mate.Angulo(f + Mate.Sen(t * 1.4f + f) * Mate.Uno(dif) * 0.9f);
        }
        public static bool Acierta(int semilla, int ronda, float dif, float t) { return Math.Abs(Mate.DifAngulo(Aguja(semilla, ronda, dif, t), Centro(semilla, ronda, dif, t))) <= Zona(dif) * 0.5f; }

        /// <summary>La semilla del evento Mini trae en los 3 bits bajos cuantas rondas faltan.</summary>
        public static int Empacar(int azar, int faltan) { return azar << 3 | faltan & 7; }
        public static int Faltan(int semilla) { return semilla & 7; }

        /// <summary>Probabilidad de que un amigo de la IA acierte una ronda.</summary>
        public static float ProbIA(float dif) { return Mate.Mezcla(0.93f, 0.5f, Mate.Uno(dif)); }

        static float Suerte(int semilla, int ronda, int sal)
        {
            unchecked { uint h = (uint)(semilla >> 3) * 2654435761u + (uint)ronda * 2246822519u + (uint)sal * 3266489917u; h ^= h >> 15; h *= 2246822519u; h ^= h >> 13; return (h >> 8) * (1f / 16777216f); }
        }
    }
}
