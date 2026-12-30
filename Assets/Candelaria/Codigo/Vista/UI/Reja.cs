using System;

namespace Cande.Vista
{
    /// <summary>Cuentas del minijuego de la reja: las mismas de Cande.MiniReja (módulo reja), para que la aguja que se ve sea la que valida la sala.</summary>
    public static class CuentasReja
    {
        public static int Rondas(float dif) { return dif < 0.5f ? 3 : 5; }
        /// <summary>Ancho de la zona verde, en radianes.</summary>
        public static float Zona(float dif) { return Mate.Mezcla(1.55f, 0.42f, Mate.Uno(dif)); }
        public static float Giro(float dif, int ronda) { return Mate.Mezcla(2.5f, 4.8f, Mate.Uno(dif)) + ronda * 0.22f; }
        public static float Aguja(int semilla, int ronda, float dif, float t) { return Mate.Angulo(Suerte(semilla, ronda, 1) * Mate.DosPI + Giro(dif, ronda) * t * ((ronda & 1) == 0 ? 1f : -1f)); }
        public static float Centro(int semilla, int ronda, float dif, float t) { float f = Suerte(semilla, ronda, 2) * Mate.DosPI; return Mate.Angulo(f + Mate.Sen(t * 1.4f + f) * Mate.Uno(dif) * 0.9f); }
        public static bool Acierta(int semilla, int ronda, float dif, float t) { return Math.Abs(Mate.DifAngulo(Aguja(semilla, ronda, dif, t), Centro(semilla, ronda, dif, t))) <= Zona(dif) * 0.5f; }
        /// <summary>Rondas que faltan: van en los 3 bits bajos de la semilla del evento.</summary>
        public static int Faltan(int semilla) { return semilla & 7; }
        static float Suerte(int semilla, int ronda, int sal) { unchecked { uint h = (uint)(semilla >> 3) * 2654435761u + (uint)ronda * 2246822519u + (uint)sal * 3266489917u; h ^= h >> 15; h *= 2246822519u; h ^= h >> 13; return (h >> 8) * (1f / 16777216f); } }
    }

    /// <summary>Estado del minijuego de la aguja, sin dibujo. Sirve para la reja y, con otro título, para cualquier Mini que no tenga pantalla propia.</summary>
    public sealed class JuegoAguja
    {
        public enum Que { Nada, Acierto, Gano, Fallo }
        public string Tipo = ""; public int Semilla, Aciertos, Faltan, Hechas; public float Dif, T, Pausa; public bool Vivo;
        /// <summary>Ángulos ya listos para dibujar (se congelan durante la pausa de cada acierto).</summary>
        public float Aguja, Centro, Zona;

        public void Abrir(string tipo, int semilla, float dif)
        {
            bool sigue = Vivo && Tipo == tipo; int f = CuentasReja.Faltan(semilla), total = CuentasReja.Rondas(dif); if (f <= 0 || f > total) f = total;
            Tipo = tipo; Dif = dif; Faltan = f; Hechas = Math.Max(0, total - f); if (sigue && semilla >> 3 == Semilla >> 3) { Semilla = semilla; return; }      // la sala solo puso al día la dificultad
            Semilla = semilla; Aciertos = 0; T = 0f; Pausa = 0.35f; Vivo = true; Mirar();
        }
        void Mirar() { Aguja = CuentasReja.Aguja(Semilla, Aciertos, Dif, T); Centro = CuentasReja.Centro(Semilla, Aciertos, Dif, T); Zona = CuentasReja.Zona(Dif); }
        public void Avanzar(float dt) { if (!Vivo) return; if (Pausa > 0f) { Pausa -= dt; if (Pausa > 0f) return; Mirar(); return; } T += dt; Mirar(); }
        /// <summary>Apretó el botón.</summary>
        public Que Apretar()
        {
            if (!Vivo || Pausa > 0f) return Que.Nada;
            if (!CuentasReja.Acierta(Semilla, Aciertos, Dif, T)) { Vivo = false; return Que.Fallo; }
            Aciertos++; Hechas++; Faltan--; T = 0f; Pausa = 0.42f; if (Faltan <= 0) { Vivo = false; return Que.Gano; } return Que.Acierto;
        }
    }
}
