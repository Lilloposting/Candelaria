using System;

namespace Cande.Minijuegos
{
    /// <summary>Empinar la jarra sin que se te caiga en la polera. dato: segundos del rival;rival.</summary>
    public sealed class FondoBlanco : MiniJuego
    {
        public const float Sube = 0.9f, Baja = 1.0f; public float Inclina, Lleno = 1f, Tomado, Chorreado, SegRival, Margen, THipo = 9f, AvisoHipo; public string Rival = ""; readonly float[] hipos = new float[3]; int ih, nh; float signo = 1f, tn;
        /// <summary>Inclinación justa para lo que queda: hay que ir empinando a medida que se vacía.</summary>
        public float Ideal { get { return 0.25f + 0.70f * (1f - Lleno); } }
        /// <summary>-1 corto, 0 justo, 1 se chorrea.</summary>
        public int Zona { get { float d = Inclina - Ideal; return d < -Margen ? -1 : d > Margen ? 1 : 0; } }
        public float LlenoRival { get { return Mate.Uno(1f - T / SegRival); } }
        protected override void Partir() { SegRival = Mate.Limitar(Numero(0, 10f), 5f, 11.8f); Rival = Texto(1, "del_cobs"); Margen = M(0.131f, 0.112f); nh = Az.Prob(0.5f) ? 3 : 2; float t = Az.Entre(1.6f, 2.8f); for (int i = 0; i < 3; i++) { hipos[i] = t; t += Az.Entre(1.9f, 3.2f); } }
        public override float Dura { get { return SegRival; } }
        public override float Queda { get { return SegRival - T; } }
        float Nota_() { return 100f * Tomado - 60f * Chorreado - 15f * Math.Max(0f, T - SegRival); }
        public override float Marcador { get { return Mate.Limitar(100f - 160f * Chorreado - 15f * Math.Max(0f, T + Lleno / 0.14f * 1.05f - SegRival), 0f, 100f); } }
        protected override void Tick(in Mando m, float dt)
        {
            Inclina = Mate.Uno(Inclina + (m.Accion ? Sube : -Baja) * dt); THipo += dt; tn += dt; AvisoHipo = 0f;
            if (ih < nh) { float q = hipos[ih] - T; if (q <= 0f) { signo = Az.Prob(0.5f) ? 1f : -1f; Inclina = Mate.Uno(Inclina + 0.12f * signo); THipo = 0f; ih++; Anotar("hipo", 470f, 470f, signo); } else if (q < 0.3f) AvisoHipo = 1f - q / 0.3f; }
            int z = Zona; if (z >= 0) { float d = Math.Min(Lleno, 0.14f * dt); Lleno -= d; if (z == 0) Tomado += d; else Chorreado += d; if (tn > 0.34f) { tn = 0f; Anotar(z == 0 ? "trago" : "chorro", 560f, 330f); } }
            if (Lleno <= 0.0005f) { Anotar("seco"); Acabar(Nota_(), Chorreado > 0.2f ? "La mitad fue a la polera" : "¡Al seco!"); } else if (T >= SegRival + 2f || T >= R.Maximo - 0.02f) Acabar(Nota_(), "Te la ganaron");
        }
        public override void Reposar(float dt) { THipo += dt; }
        public override void Empujon() { Inclina = Mate.Uno(Inclina + 0.15f); }
    }
}
