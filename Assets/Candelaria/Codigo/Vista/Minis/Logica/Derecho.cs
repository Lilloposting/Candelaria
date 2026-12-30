using System;

namespace Cande.Minijuegos
{
    /// <summary>Caminar derecho con el cuerpo en contra. dato: segundos;salidas que te reprueban;quién mira;ancho.</summary>
    public sealed class Derecho : MiniJuego
    {
        public float Segundos, Limite, Incl, Vel, TFuera = 9f; public int Salidas, MaxSalidas; public string Mira = ""; float suma, ruido, metaRuido, tRuido, gravedad, fuerzaRuido;
        /// <summary>Lo que lleva pisado de la línea, 0..1.</summary>
        public float Camino { get { return Mate.Uno(T / Segundos); } }
        public bool Afuera { get { return TFuera < 0.6f; } }
        protected override void Partir() { Segundos = Mate.Limitar(Numero(0, 10f), 5f, 13.5f); MaxSalidas = Math.Max(1, (int)Numero(1, 3f)); Mira = Texto(2, "pacos"); Limite = Mate.Limitar(Numero(3, 1f), 0.5f, 2f); gravedad = M(3.0f, 3.8f); fuerzaRuido = M(3.9f, 4.7f); Incl = Az.Prob(0.5f) ? 0.12f : -0.12f; }
        public override float Dura { get { return Segundos; } }
        public override float Queda { get { return Segundos - T; } }
        public override float Marcador { get { return Mate.Limitar(100f * (1f - suma / Math.Max(0.5f, T) / Limite) - 15f * Salidas, 0f, 100f); } }
        protected override void Tick(in Mando m, float dt)
        {
            TFuera += dt; tRuido -= dt; if (tRuido <= 0f) { tRuido = 0.35f + 0.5f * Az.F(); metaRuido = (Az.F() * 2f - 1f) * fuerzaRuido; } ruido = Mate.Amort(ruido, metaRuido, 7f, dt);
            if (Afuera) { Incl = Mate.Amort(Incl, 0f, 6f, dt); Vel = 0f; suma += Math.Abs(Incl) * dt; }
            else
            {
                Vel += (gravedad * Incl + ruido + 2.4f * 1.7f * m.Lado) * dt; Vel *= 1f - 1.5f * dt; Incl += Vel * dt; suma += Math.Abs(Incl) * dt;
                if (Math.Abs(Incl) > Limite) { Salidas++; TFuera = 0f; Anotar("afuera", 600f + Math.Sign(Incl) * 120f, 520f, Math.Sign(Incl)); if (Salidas >= MaxSalidas) { Acabar(0f, "Reprobado"); return; } }
            }
            if (T >= Segundos) Acabar(Marcador, "Pase nomás");
        }
        public override void Reposar(float dt) { TFuera += dt; Incl = Mate.Amort(Incl, 0f, 3f, dt); }
        public override void Empujon() { if (!Afuera) Incl += Incl >= 0f ? 0.4f : -0.4f; }
    }
}
