using System;

namespace Cande
{
    /// <summary>
    /// Cuentas del minijuego de robarle a la gente que camina: una barra, una aguja que va y viene y un tramo verde. Se aprieta una vez.
    /// Las usan igual la sala (para revisar) y la interfaz (para dibujar). Dificultad 0..1: mas curado, tramo mas chico y aguja mas rapida.
    /// </summary>
    public static class MiniRobo
    {
        public const string Tipo = "robo";
        /// <summary>Segundos quieta antes de partir la aguja, para que se alcance a leer.</summary>
        public const float Previa = 0.45f;
        /// <summary>Antes de esto no se le cree a nadie; pasado el largo se dio cuenta solo.</summary>
        public const float MinT = 0.25f, Largo = 6f;

        public static float Dificultad(float curadera, int suerte, bool atento)
        { return Mate.Limitar(0.30f + 0.40f * Mate.Uno((curadera - 40f) / 60f) - (suerte - 3) * 0.04f + (atento ? 0.12f : 0f), 0.08f, 0.92f); }
        /// <summary>Ancho del tramo verde, en partes de la barra.</summary>
        public static float Zona(float dif) { return Mate.Mezcla(0.26f, 0.11f, Mate.Uno(dif)); }
        /// <summary>Barras por segundo.</summary>
        public static float Vel(float dif) { return Mate.Mezcla(0.85f, 1.75f, Mate.Uno(dif)); }
        /// <summary>Centro del tramo verde, lejos de las puntas.</summary>
        public static float Centro(int semilla) { return 0.18f + 0.64f * Suerte(semilla, 1); }
        /// <summary>Donde va la aguja (0..1) t segundos despues de partir: va y vuelve.</summary>
        public static float Aguja(int semilla, float dif, float t)
        {
            float u = Suerte(semilla, 2) * 2f + Math.Max(0f, t) * Vel(dif); u -= 2f * (float)Math.Floor(u * 0.5f); return u < 1f ? u : 2f - u;
        }
        public static bool Acierta(int semilla, float dif, float t) { return Math.Abs(Aguja(semilla, dif, t) - Centro(semilla)) <= Zona(dif) * 0.5f; }
        /// <summary>El primer momento (desde 0) en que la aguja esta en lo verde: lo usan las pruebas.</summary>
        public static float PrimerAcierto(int semilla, float dif) { for (float t = 0f; t < Largo; t += 0.01f) if (Acierta(semilla, dif, t) && Acierta(semilla, dif, t + 0.02f)) return t + 0.01f; return -1f; }

        static float Suerte(int semilla, int sal)
        {
            unchecked { uint h = (uint)semilla * 2654435761u + (uint)sal * 3266489917u; h ^= h >> 15; h *= 2246822519u; h ^= h >> 13; return (h >> 8) * (1f / 16777216f); }
        }
    }

    /// <summary>
    /// Plata chica: las monedas que se juntan robandole a la gente (100 pesos cada vez). Cada 1000 pesos suma una luca a la billetera.
    /// El jugador lo ve con el evento Efecto "pesos" (A = monito, N = pesos que lleva, B = cuanto sumo recien; solo para el).
    /// </summary>
    public static class Pesos
    {
        public const int Luca = 1000;
        public static void Dar(Sala s, Monito m, int pesos)
        {
            if (m == null || pesos <= 0) return; m.Pesos += pesos;
            while (m.Pesos >= Luca && s.DarPlata(m, 1)) { m.Pesos -= Luca; s.Toast(m, "Mil pesos en monedas: una luca. ¿Valió la pena?", 1); }
            Avisar(s, m, pesos);
        }
        /// <summary>Le recuerda a su jugador cuanto lleva (por si entro tarde o cambio de monito).</summary>
        public static void Avisar(Sala s, Monito m, int suma = 0)
        { if (m.Jugador >= 0) s.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "pesos", A = m.Id, B = suma, N = m.Pesos, Para = m.Jugador }); }
    }
}
