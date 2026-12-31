using System;

namespace Cande.Minijuegos
{
    /// <summary>Cornetes: leer el hombro, sacar la cara y aprovechar que el otro quedó abierto. dato: rival;aguante;fuerza.</summary>
    public sealed class Cornetes : MiniJuego
    {
        public enum Paso_ : byte { Respira, Avisa, Amaga, Abierto }
        public const float DuraQuite = 0.40f; public const int MaxRecibidos = 4;
        public Paso_ F; public float TF, Aviso, Abierto; public string Rival = ""; public int Aguante, Dano, Recibidos, Seguidos;
        /// <summary>Lado de la pantalla por el que viene: -1 izquierda, 1 derecha, 0 recto.</summary>
        public int Viene; public bool EsAmague;
        /// <summary>-1 se fue a la izquierda, 1 a la derecha, 2 abajo, 0 en guardia.</summary>
        public int Quite; public float TQuite = 9f, Trabado, TPegue = 9f, TGolpe = 9f, TChoque = 9f; public int Mano = 1;
        int fuerza, combo, veces; float respiro; bool seMovio;

        protected override void Partir() { Rival = Texto(0, "choro_copec"); Aguante = Math.Max(1, (int)Numero(1, 6f)); fuerza = Math.Max(1, (int)Numero(2, 1f)); Aviso = M(0.525f, 0.462f); Abierto = M(0.52f, 0.42f); respiro = 0.9f; }
        public override float Marcador { get { return Mate.Limitar(50f + 50f * Math.Min(Dano, Aguante) / Aguante - 12.5f * Recibidos, 0f, 100f); } }
        public int VidasMias { get { return MaxRecibidos - Recibidos; } }
        void Ir(Paso_ p) { F = p; TF = 0f; }
        void Siguiente()
        {
            // siempre los mismos dos sorteos por golpe: la lista no depende de cómo juegas
            float a = Az.F(), b = Az.F(); int v = a < 0.36f ? -1 : a < 0.72f ? 1 : 0; if (v == Viene) { if (++veces > 2) { v = v == 0 ? -1 : -v; veces = 1; } } else veces = 1;
            Viene = v; EsAmague = b < M(0.10f, 0.30f); seMovio = false; Ir(Paso_.Avisa); Anotar("aviso", 600f + Viene * 160f, 230f, Viene);
        }
        protected override void Tick(in Mando m, float dt)
        {
            TF += dt; TQuite += dt; TPegue += dt; TGolpe += dt; TChoque += dt; Trabado = Math.Max(0f, Trabado - dt); if (Quite != 0 && TQuite > DuraQuite) Quite = 0;
            int q = m.ABaja ? -1 : m.DBaja ? 1 : m.SBaja ? 2 : 0;
            if (q != 0 && Trabado <= 0f && Quite == 0) { Quite = q; TQuite = 0f; if (F == Paso_.Avisa || F == Paso_.Amaga) seMovio = true; Anotar("quite", 600f + (q == 2 ? 0 : q) * 120f, 560f, q); }
            else if (m.AccionBaja && Trabado <= 0f)
            {
                if (F == Paso_.Abierto) { if (combo < 2 && TPegue > 0.15f) Pegar(); }
                else if (Quite == 0 && !(F == Paso_.Respira && TF < 0.16f)) { Trabado = 0.30f; TChoque = 0f; Mano = -Mano; Anotar("choca", 600f, 300f); }
            }
            switch (F)
            {
                case Paso_.Respira: if (TF >= respiro) Siguiente(); break;
                case Paso_.Avisa:
                    if (EsAmague && TF >= Aviso * 0.5f) { Ir(Paso_.Amaga); Anotar("amague", 600f + Viene * 140f, 260f, Viene); break; }
                    if (TF < Aviso) break;
                    bool bien = Quite != 0 && TQuite <= DuraQuite && Quite == (Viene == 0 ? 2 : -Viene);
                    if (bien) { combo = 0; Seguidos++; Ir(Paso_.Abierto); Anotar("esquivo", 600f - Viene * 60f, 330f, Seguidos); } else MePega();
                    break;
                case Paso_.Amaga:
                    if (seMovio) { Trabado = 0.35f; seMovio = false; respiro = 0.05f; Ir(Paso_.Respira); Anotar("vendido", 600f, 480f); } else if (TF > 0.24f) { respiro = 0.30f; Ir(Paso_.Respira); }
                    break;
                case Paso_.Abierto: if (TF >= Abierto || combo >= 2 && TPegue > 0.2f) { respiro = 0.60f; Ir(Paso_.Respira); } break;
            }
            if (!Termino && T >= R.Maximo - 0.02f) Acabar(Marcador, "Campana");
        }
        void Pegar()
        {
            combo++; Dano += fuerza; TPegue = 0f; Mano = -Mano; Quite = 0; Anotar("pego", 600f + Mano * 46f, 235f, combo);
            if (Dano >= Aguante) { Anotar("ko", 600f, 230f); Acabar(Math.Max(60f, Marcador), "¡KO!"); }
        }
        void MePega()
        {
            Recibidos++; Seguidos = 0; TGolpe = 0f; Trabado = 0.30f; Quite = 0; respiro = 0.70f; Ir(Paso_.Respira); Anotar("mepegan", 600f + Viene * 90f, 430f, Viene);
            if (Recibidos >= MaxRecibidos) Acabar(Math.Min(40f, Marcador), "Te apagaron la luz");
        }
        public override void Reposar(float dt) { TGolpe += dt; TPegue += dt; TChoque += dt; TQuite += dt; TF += dt; Trabado = Math.Max(0f, Trabado - dt); }
        public override void Empujon() { Quite = 0; TQuite = 9f; Trabado = Math.Max(Trabado, 0.2f); }
    }
}
