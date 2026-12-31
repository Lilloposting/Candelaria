using System;

namespace Cande.Minijuegos
{
    /// <summary>Aguantar el sueño: los párpados caen y hay que subirlos de a poquito. dato: segundos;codazos.</summary>
    public sealed class Banquita : MiniJuego
    {
        public const float Seco = 0.92f, Bajo = 0.25f;
        public float Segundos, Abre = 0.7f, Sequedad, TToque = 9f, TCodazo = 9f, TCabeza, TLatido = 9f; public bool Codazos;
        /// <summary>Hacia dónde se te va la cabeza: -1, 0, 1. Se corrige con la tecla contraria.</summary>
        public int Cabeza; float bien, proxCabeza, proxCodazo, proxPesado; public float Pesado;
        public override float Dura { get { return Segundos; } }
        public override float Queda { get { return Segundos - T; } }
        public override float Marcador { get { return Mate.Limitar(T < 0.4f ? 70f : 60f + 40f * bien / Math.Max(0.4f, T) - (Abre < Bajo ? (Bajo - Abre) * 160f : 0f), 0f, 100f); } }
        protected override void Partir() { Segundos = Mate.Limitar(Numero(0, 15f), 3f, 16.5f); Codazos = Numero(1, 0f) > 0.5f; proxCabeza = Az.Entre(2.6f, 4.2f); proxCodazo = 5f; proxPesado = Az.Entre(3.2f, 5f); }
        protected override void Tick(in Mando m, float dt)
        {
            TToque += dt; TCodazo += dt; TLatido += dt; Sequedad = Math.Max(0f, Sequedad - dt); Pesado = Math.Max(0f, Pesado - dt);
            float cae = M(0.235f, 0.272f) * (float)Math.Pow(1.04, T) * (Sequedad > 0f ? 2.7f : 1f) * (Pesado > 0f ? 1.8f : 1f); Abre -= cae * dt;
            if (m.AccionBaja && TToque >= 0.08f) { TToque = 0f; Abre += Sequedad > 0f ? 0.045f : 0.11f; Anotar("toque", 600f, 560f); }
            if (Abre > Seco && Sequedad <= 0f) { Sequedad = 1.5f; Anotar("seco", 600f, 300f); }
            Abre = Math.Min(Abre, 1f);
            // golpes de sueño: los párpados pesan el doble medio segundo
            if (T >= proxPesado) { Pesado = 0.55f; proxPesado = T + Az.Entre(2.6f, 4.4f); Anotar("pesado", 600f, 200f); }
            if (Cabeza == 0 && T >= proxCabeza) { Cabeza = Az.Prob(0.5f) ? 1 : -1; TCabeza = 0f; proxCabeza = T + Az.Entre(4f, 7f); Anotar("cabeza", 600f + Cabeza * 300f, 330f, Cabeza); }
            if ((m.ABaja || m.DBaja) && !(Cabeza > 0 && m.ABaja || Cabeza < 0 && m.DBaja)) { Abre -= 0.07f; Anotar("malacabeza", 600f + (m.DBaja ? 240f : -240f), 330f); }
            if (Cabeza != 0)
            {
                TCabeza += dt; if (Cabeza > 0 ? m.ABaja : m.DBaja) { Cabeza = 0; Anotar("enderezo", 600f, 330f); } else if (TCabeza > 0.9f) { Abre -= 0.25f; Cabeza = 0; Anotar("cabeceo", 600f, 400f); }
            }
            if (Codazos && T >= proxCodazo) { proxCodazo += 5f; Abre = Math.Min(0.91f, Abre + 0.3f); TCodazo = 0f; Anotar("codazo", 900f, 420f); }
            if (Abre >= Bajo && Abre <= Seco) bien += dt; else if (Abre < Bajo && TLatido > 0.5f) { TLatido = 0f; Anotar("latido", 600f, 330f); }
            if (Abre <= 0f) { Abre = 0f; Acabar(59f * T / Segundos, "Te quedaste dormido"); } else if (T >= Segundos) Acabar(60f + 40f * bien / Segundos, "Despierto");
        }
        public override void Reposar(float dt) { TToque += dt; TCodazo += dt; TLatido += dt; Pesado = Math.Max(0f, Pesado - dt); }
        public override void Empujon() { Abre = Math.Min(1f, Abre + 0.2f); }
    }
}
