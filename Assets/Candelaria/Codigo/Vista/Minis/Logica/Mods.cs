using System;

namespace Cande.Minijuegos
{
    /// <summary>La instalación se pega en 99%: clavar la aguja en el 100%. dato: mod;clavadas;fallos.</summary>
    public sealed class Mods : MiniJuego
    {
        public const float Carga = 1.6f;
        public string Mod = ""; public int Faltan, Clavadas, Fallos, MaxFallos; public float Aguja, Zona = 0.5f, AnchoZona, Bloqueo, TAcierto = 9f, TFallo = 9f, TSalto, ProximoSalto; public string Error = "";
        float fase, periodo; readonly string[] errores = { "Falta donut.dll", "¿Reiniciar ahora? Sí o sí", "No es un bug", "Buscando key europea", "Error 404: donut no encontrada" };
        public bool Cargando { get { return T < Carga; } }
        /// <summary>La zona está por cambiar de lugar.</summary>
        public bool Titila { get { return !Cargando && ProximoSalto - T < 0.25f; } }
        public override float Dura { get { return 22f; } }
        public override float Queda { get { return 22f - T; } }
        public override float Marcador { get { return Mate.Limitar((100f - 22f * Fallos - Math.Max(0f, T - 10f)) * (0.55f + 0.45f * Clavadas / Math.Max(1, Clavadas + Faltan)), 0f, 100f); } }

        protected override void Partir()
        {
            Mod = Texto(0, "full_vanilla"); Faltan = Math.Max(1, (int)Numero(1, 3f)); MaxFallos = Math.Max(1, (int)Numero(2, 3f)); periodo = M(2.3f, 1.55f); AnchoZona = M(0.158f, 0.133f); fase = Az.F() * 0.3f; Mover(); ProximoSalto = Carga + Az.Entre(1.2f, 2.5f);
        }
        void Mover() { float v = Zona; for (int i = 0; i < 6 && Math.Abs(v - Zona) < 0.18f; i++) v = Az.Entre(0.14f, 0.86f); Zona = v; TSalto = 0f; }
        public float Velocidad { get { return 2f / periodo; } }
        protected override void Tick(in Mando m, float dt)
        {
            TAcierto += dt; TFallo += dt; TSalto += dt; Bloqueo = Math.Max(0f, Bloqueo - dt); if (Cargando) return;
            fase += dt / periodo; fase -= (float)Math.Floor(fase); Aguja = fase < 0.5f ? fase * 2f : 2f - fase * 2f;
            if (T >= ProximoSalto) { Mover(); ProximoSalto = T + Az.Entre(1.2f, 2.5f); Anotar("salto", X(Zona), 330f); }
            if (m.AccionBaja && Bloqueo <= 0f)
            {
                if (Math.Abs(Aguja - Zona) <= AnchoZona * 0.5f)
                {
                    Clavadas++; Faltan--; TAcierto = 0f; AnchoZona *= 0.88f; periodo /= 1.08f; Anotar("clavada", X(Aguja), 330f, Clavadas);
                    if (Faltan <= 0) Acabar(100f - 22f * Fallos - Math.Max(0f, T - 10f), "Instalado");
                }
                else
                {
                    Fallos++; TFallo = 0f; Bloqueo = 1f; Error = errores[(Fallos + (Semilla & 7)) % errores.Length]; Anotar("fallo", X(Aguja), 330f, 1f, Error); if (Fallos >= MaxFallos) Acabar(Math.Min(39f, 100f - 22f * Fallos), "Se cayó la instalación");
                }
            }
            if (!Termino && T >= 21.95f) Acabar(Math.Min(39f, 100f - 22f * Fallos), "Se colgó en 99%");
        }
        /// <summary>Dónde cae una posición de la barra en el lienzo.</summary>
        public static float X(float u) { return 270f + 660f * u; }
        public override void Reposar(float dt) { TAcierto += dt; TFallo += dt; TSalto += dt; }
        public override void Empujon() { fase += 0.1f; }
    }
}
