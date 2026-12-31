using System;

namespace Cande.Vista
{
    /// <summary>Estado del minijuego de la reja, sin dibujo. Las cuentas son las de MiniReja, las mismas con que valida la sala.</summary>
    public sealed class JuegoAguja
    {
        public enum Que { Nada, Acierto, Gano, Fallo }
        public int Semilla, Aciertos, Faltan, Hechas; public float Dif, T, Pausa; public bool Vivo;
        /// <summary>Ángulos ya listos para dibujar (se congelan durante la pausa de cada acierto).</summary>
        public float Aguja, Centro, Zona;

        public void Abrir(int semilla, float dif)
        {
            bool sigue = Vivo; int f = MiniReja.Faltan(semilla), total = MiniReja.Rondas(dif); if (f <= 0 || f > total) f = total;
            Dif = dif; Faltan = f; Hechas = Math.Max(0, total - f); if (sigue && semilla >> 3 == Semilla >> 3) { Semilla = semilla; return; }      // la sala solo puso al día la dificultad
            Semilla = semilla; Aciertos = 0; T = 0f; Pausa = 0.35f; Vivo = true; Mirar();
        }
        void Mirar() { Aguja = MiniReja.Aguja(Semilla, Aciertos, Dif, T); Centro = MiniReja.Centro(Semilla, Aciertos, Dif, T); Zona = MiniReja.Zona(Dif); }
        public void Avanzar(float dt) { if (!Vivo) return; if (Pausa > 0f) { Pausa -= dt; if (Pausa > 0f) return; Mirar(); return; } T += dt; Mirar(); }
        /// <summary>Apretó el botón.</summary>
        public Que Apretar()
        {
            if (!Vivo || Pausa > 0f) return Que.Nada;
            if (!MiniReja.Acierta(Semilla, Aciertos, Dif, T)) { Vivo = false; return Que.Fallo; }
            Aciertos++; Hechas++; Faltan--; T = 0f; Pausa = 0.42f; if (Faltan <= 0) { Vivo = false; return Que.Gano; } return Que.Acierto;
        }
    }
}
