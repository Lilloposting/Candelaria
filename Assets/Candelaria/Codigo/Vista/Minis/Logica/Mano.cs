using System;

namespace Cande.Minijuegos
{
    /// <summary>Estirar la mano cuando el segurito no mira y copiar el saludo. dato: quién vigila;sospechas que te pillan.</summary>
    public sealed class Mano : MiniJuego
    {
        public enum Ojo : byte { Fuera, Avisa, Mira }
        public Ojo O; public float TO, DuraO, Avance, Afuera, AfueraMirando, TSospecha = 9f, TSaludo, TGesto = 9f; public int Sospechas, MaxSospechas, Errores, Indice; public string Vigila = ""; public bool Saludando; bool contada, ultimoBien;
        /// <summary>El saludo: 0 A, 1 S, 2 W, 3 D.</summary>
        public readonly int[] Saludo = new int[3]; public const float DuraSaludo = 3f, Velocidad = 0.28f;
        public bool UltimoBien { get { return ultimoBien; } }
        protected override void Partir() { Vigila = Texto(0, "segurito"); MaxSospechas = Math.Max(1, (int)Numero(1, 3f)); for (int i = 0; i < 3; i++) Saludo[i] = Az.Entre(0, 4); O = Ojo.Fuera; DuraO = 1.5f; }
        public override float Marcador { get { return Mate.Limitar(100f - 25f * Sospechas - 10f * Errores, 0f, 100f); } }
        public override float Queda { get { return Saludando ? DuraSaludo - TSaludo : 20f - T; } }
        public override float Dura { get { return Saludando ? DuraSaludo : 20f; } }
        /// <summary>Con la mano estirada y él mirando: 0..1 cuánto falta para que sospeche.</summary>
        public float Calor { get { return Mate.Uno(AfueraMirando / 0.12f); } }
        protected override void Tick(in Mando m, float dt)
        {
            TSospecha += dt; TGesto += dt;
            if (Saludando)
            {
                TSaludo += dt; int k = m.ABaja ? 0 : m.SBaja ? 1 : m.WBaja ? 2 : m.DBaja ? 3 : -1; if (k >= 0) { ultimoBien = k == Saludo[Indice]; if (!ultimoBien) Errores++; Anotar(ultimoBien ? "saludo" : "malsaludo", 600f, 420f, Indice); Indice++; TGesto = 0f; }
                if (TSaludo >= DuraSaludo && Indice < 3) { Errores += 3 - Indice; Indice = 3; } if (Indice >= 3) Acabar(Marcador, Errores == 0 ? "Hecha la mano" : "Era con giro"); return;
            }
            TO += dt;
            if (TO >= DuraO)
            {
                TO = 0f; O = O == Ojo.Fuera ? Ojo.Avisa : O == Ojo.Avisa ? Ojo.Mira : Ojo.Fuera; float a = Az.F(); contada = false; AfueraMirando = 0f;
                DuraO = O == Ojo.Fuera ? M(1.8f, 1.0f) * Mate.Mezcla(0.62f, 1.3f, a) : O == Ojo.Avisa ? M(0.27f, 0.218f) : Mate.Mezcla(0.8f, 1.4f, a); Anotar(O == Ojo.Avisa ? "silba" : O == Ojo.Mira ? "mira" : "nomira", 600f, 170f);
            }
            bool fuera = m.Accion && !contada; Afuera = Mate.Hacia(Afuera, fuera ? 1f : 0f, dt * (fuera ? 14f : 10f)); if (fuera) Avance += Velocidad * dt;
            if (O == Ojo.Mira && Afuera > 0.02f && !contada) { AfueraMirando += dt; if (AfueraMirando > 0.12f) Sospecha(); } else if (O != Ojo.Mira) AfueraMirando = 0f;
            if (Termino) return;
            if (Avance >= 1f) { Saludando = true; TSaludo = 0f; Anotar("tomada", 600f, 420f); } else if (T >= 19.95f) Acabar(0f, "Se aburrió y se fue");
        }
        void Sospecha() { contada = true; Sospechas++; TSospecha = 0f; Anotar("sospecha", 600f, 170f, Sospechas); if (Sospechas >= MaxSospechas) Acabar(0f, "¡Te pilló!"); }
        public override void Reposar(float dt) { TSospecha += dt; TGesto += dt; }
        public override void Empujon() { if (!Saludando && O == Ojo.Mira && !contada) Sospecha(); }
    }
}
