namespace Cande
{
    /// <summary>La salida de la disco del lado de la sala: cuánto dura y cuándo la saltan entre todos. La animación es de la vista (SistemaSalida).</summary>
    public sealed class ModuloSalida : Modulo
    {
        public const float Duracion = 9.5f, Minimo = 0.8f;
        readonly bool[] apreto = new bool[Reglas.MaxJugadores];
        protected override void AlConectar() { S.DuracionIntro = Duracion; S.AlMensaje += Mensaje; }
        public override void IniciarRun()
        {
            S.DuracionIntro = Duracion; for (int i = 0; i < apreto.Length; i++) apreto[i] = false;
            for (int i = 0; i < S.Monitos.Count; i++) { Monito m = S.Monitos[i]; m.Extra = (byte)Mate.Limitar((int)m.Curadera, 0, 100); }        // la vista tambalea a cada uno desde el primer cuadro
        }
        void Mensaje(int slot, MensajeCliente m)
        {
            if (m.Tipo != "saltar" || S.Fase != Fase.Intro || S.Asientos[slot] == null || S.Asientos[slot].EsBot || apreto[slot]) return; apreto[slot] = true; int van = 0, son = 0;
            for (int i = 0; i < S.Asientos.Length; i++) { Asiento a = S.Asientos[i]; if (a == null || a.EsBot || !a.Conectado) continue; son++; if (apreto[i]) van++; }
            S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "salida|" + van + "|" + son, A = slot, Para = -1 }); if (van >= son) S.DuracionIntro = System.Math.Max(Minimo, S.TFase);
        }
    }
}
