namespace Cande
{
    /// <summary>Todos los números que se ajustan para que el juego se sienta bien. Un solo lugar.</summary>
    public static class Reglas
    {
        public const int Hz = 30;                 // ticks por segundo de la sala
        public const float Dt = 1f / Hz;
        public const int TicksPorFoto = 2;        // fotos a 15 Hz
        public const int MaxJugadores = 8, MaxGrupo = 8;
        /// <summary>0 y 1 = bolsillos, 2 = mano izquierda, 3 = mano derecha.</summary>
        public const int Casillas = 4, Bolsillos = 2, ManoIzq = 2, ManoDer = 3;

        // cuerpo
        public const float Radio = 0.38f, Alto = 1.75f, Escalon = 0.55f, Gravedad = 18f, Salto = 6.6f;
        public const float Caminar = 3.2f, Correr = 5.9f, Agachado = 1.8f, Acel = 26f, AcelAire = 7f, Freno = 20f, FrenoFlop = 5.5f;
        public const float TreparMax = 2.6f, TreparVel = 2.2f;

        // vida y estado
        public const float VidaMax = 100f, TiempoCaido = 35f, TiempoRevivir = 4f, VidaAlRevivir = 35f, FlopMin = 0.9f;
        public const float PilaMax = 100f, PilaCorrer = 24f, PilaSalto = 7f, PilaTrepar = 18f, PilaSube = 10f, PilaEspera = 1.5f, PilaMinCorrer = 30f;      // la pila dura ~4 s corriendo y tarda ~10 en volver; vacía, hay que juntar 30 antes de correr de nuevo
        public const float CuraderaBajaPorMin = 3.5f, CuraderaTambalea = 55f, CuraderaTropieza = 78f;
        // copete: nadie anda sobrio del todo, todos se tambalean siempre y más mientras más copeteados
        public const float CuraderaPiso = 14f, CuraderaRica = 68f, CuraderaWaja = 86f;
        public const float CopeteEmpuje = 1.24f, CopeteDura = 13f;     // cada trago: +24% de velocidad por 13 s
        public const float WajaAguante = 9f, WajaBaja = 38f;           // segundos sobre CuraderaWaja antes de irse de waja; cuánto se le pasa
        public const float BateriaLinterna = 0.30f, BateriaBase = 0.03f;

        // sueño: donde se duerme cada uno es su final
        public const float SuenoPorSeg = 100f / (7f * 60f), SuenoAviso = 80f, SuenoMinimo = 35f, TiempoDespertar = 14f, SegundosDespertar = 2.5f, SuenoAlDespertar = 68f, SuenoAlEntrar = 45f;
        public const float ParadaDespierta = 9f;                       // cada lugar nuevo de la noche quita ese sueño
        public const int ParadasMinimas = 2, DespertadasMax = 2;
        public const float QuietoUno = 12f, QuietoDos = 25f;           // segundos sin moverse: el sueño sube x4 y x10
        public const float PuntoDura = 90f, VidaConChela = 40f;
        // cosas en la mano que se caen
        public const float SueltaFlop = 0.55f, SueltaWaja = 0.35f, SueltaTropiezo = 0.25f;
        public const int UberLucas = 7, UberLucasCaro = 10;
        // a caballito: entre dos se lleva bien; uno solo apenas lo arrastra
        public const float CargarDos = 0.8f, CargarSolo = 0.38f, CargarDistancia = 2.6f, CargarSegundos = 1f;

        // golpe (empujón)
        public const float EmpujonAlcance = 1.7f, EmpujonFuerza = 6.5f, EmpujonRecarga = 0.9f, EmpujonPila = 9f;

        // gracias de movimiento de los mini poderes (ModoMov). El resto de sus números está en MiniPoderes
        public const float RodarLlano = 7f, RodarMax = 13f, RodarAcel = 5f, RodarRoce = 0.35f, RodarGiro = 11f, RodarFreno = 9f;   // bolita: m/s en llano y a tope, m/s2; el giro es rad*m/s2 (a 8 m/s dobla 1,4 rad/s)
        public const float RodarSube = 0.6f, RodarBaja = 1.8f, BajadaMin = 0.04f, RodarPila = 35f;     // cuánto pesa la gravedad: la bajada de un puente (0,07) ya se siente; desde BajadaMin no gasta pila; RodarPila = la que pide para partir
        public const float SubidaMin = 0.2f, CerroVel = 1.25f, CampoVel = 1.12f, CampoPila = 0.5f;        // pendiente desde la que cuenta como subida (las soleras no) y cuánto más rápido; en pasto y tierra, la mitad
        public const float GiroVel = 4f * Mate.PI / 1.8f;             // waja en círculo: dos vueltas en 1,8 s
        public const float TrepadorVel = 1.6f, TrepadorPila = 0.5f, CaminanteVel = 1.3f, PesadoAcel = 0.4f, FirmeTambaleo = 0.3f, CaminanteTambaleo = 0.5f;

        // reloj: la run parte a las 4:07 y a las 7:00 sale el sol
        public const float HoraInicio = 4f + 7f / 60f, HoraSol = 7f, MinutosReales = 13f;
        public const float HorasPorSegundo = (HoraSol - HoraInicio) / (MinutosReales * 60f);

        // la salida de la disco: los primeros segundos tranquilos y lo que se encuentra, lejos de la puerta
        public const float SalidaCalma = 30f, SalidaQuieta = 60f;          // s con los amigos de la máquina más callados y sin "pasarle" entre amigos; s sin pegas ni visitas al lado de la disco ni regalos
        public const float PuertaRadio = 40f, SalidaRadio = 80f, SalidaCosas = 120f;      // m desde la puerta: ahí solo el guardia y uno más; sin puestos de gente; donde empiezan las cosas botadas

        public const float RangoRelevante = 95f;  // lo que se le manda a cada jugador
        public const float RangoVoz = 28f;
    }
}
