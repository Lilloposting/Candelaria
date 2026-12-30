using System;

namespace Cande.Minijuegos
{
    /// <summary>Dos montones empujándose: pasos parejos y aguantar cuando el otro se infla. dato: fuerza;rival.</summary>
    public sealed class Scrum : MiniJuego
    {
        public const float Rapido = 0.16f, Lento = 0.40f, AvisoInfla = 0.5f, DuraInfla = 0.8f;
        public float Fuerza, Pos, TYa, TPaso = 9f, TInfla, TResbalon = 9f, TAguanto = 9f, UltimoLapso = 9f; public string Rival = "";
        /// <summary>0 tranquilo, 1 el rival se está inflando (avisa), 2 viene el empujón: Espacio.</summary>
        public int Infla; public int Pie; public bool Anticipado, Aguantando; float prox, aguantado, empuje;
        public bool Vale { get { return T >= TYa; } }
        protected override void Partir() { Fuerza = Mate.Limitar(Numero(0, 1f), 0.5f, 4f); Rival = Texto(1, "del_cobs"); TYa = 1.7f + Az.Entre(0f, 0.9f); prox = TYa + Az.Entre(2.4f, 3.4f); empuje = M(0.132f, 0.140f) * Fuerza; }
        public override float Marcador { get { return 50f + 50f * Pos; } }
        protected override void Tick(in Mando m, float dt)
        {
            TPaso += dt; TResbalon += dt; TAguanto += dt; Aguantando = m.Accion; int pie = m.ABaja ? -1 : m.DBaja ? 1 : 0;
            if (!Vale) { if (pie != 0 && !Anticipado) { Anticipado = true; Pos -= 0.15f; TResbalon = 0f; Anotar("anticipado", 480f, 420f); } if (T + dt >= TYa) Anotar("ya", 600f, 200f); else if (Cruza(0.35f, dt)) Anotar("agachense", 600f, 200f); else if (Cruza(1.05f, dt)) Anotar("toquen", 600f, 200f); return; }
            if (!(Aguantando && Infla == 2)) Pos -= empuje * dt;
            if (pie != 0 && pie != Pie && !Aguantando)
            {
                UltimoLapso = TPaso; if (Pie == 0) { Pos += 0.04f * Fuerza; Anotar("paso", 480f, 560f, pie); } else if (TPaso < Rapido) { TResbalon = 0f; Anotar("resbala", 470f, 560f, pie); } else { Pos += (TPaso <= Lento ? 0.04f : 0.02f) * Fuerza; Anotar(TPaso <= Lento ? "paso" : "pasolento", 480f, 560f, pie); }
                Pie = pie; TPaso = 0f;
            }
            TInfla += dt;
            if (Infla == 0) { if (T >= prox) { Infla = 1; TInfla = 0f; Anotar("infla", 760f, 300f); } }
            else if (Infla == 1) { if (TInfla >= AvisoInfla) { Infla = 2; TInfla = 0f; aguantado = 0f; } }
            else
            {
                if (Aguantando) aguantado += dt; if (TInfla >= DuraInfla) { if (aguantado >= DuraInfla * 0.72f) { TAguanto = 0f; Anotar("aguanto", 560f, 380f); } else { Pos -= 0.12f; Anotar("cedio", 560f, 380f); } Infla = 0; TInfla = 0f; prox = T + Az.Entre(2.4f, 3.4f); }
            }
            Pos = Mate.Limitar(Pos, -1f, 1f);
            if (Pos >= 1f) Acabar(100f, "¡Los corriste!"); else if (Pos <= -1f) Acabar(0f, "Te pasaron por encima"); else if (T >= R.Maximo - 0.02f) Acabar(Marcador, "Pito final");
        }
        bool Cruza(float t, float dt) { return T >= t && T - dt < t; }
        public override void Reposar(float dt) { TPaso += dt; TResbalon += dt; TAguanto += dt; Infla = 0; }
        public override void Empujon() { if (Vale) Pos = Math.Min(1f, Pos + 0.05f); }
    }
}
