using System;

namespace Cande
{
    public enum Fase : byte { Lobby = 0, Intro = 1, Run = 2, Final = 3 }

    /// <summary>Qué está haciendo un cuerpo. La vista lo usa para elegir animación.</summary>
    public enum Estado : byte
    {
        DePie = 0, Aire = 1, Trepando = 2,
        Flop = 3,       // lo botaron: resbala sin control y se para solo
        Caido = 4,      // sin vida: se arrastra y espera que lo revivan
        Muerto = 5,
        Sentado = 6, EnAuto = 7,
        Cargado = 8,    // otro lo lleva en brazos
        Adentro = 9,    // dentro de una casa o local: no se ve ni lo atacan
        Aturdido = 10, Bailando = 11, Durmiendo = 12
    }

    public enum Clase : byte { Monito = 0, Npc = 1, Objeto = 2, Auto = 3 }

    [Flags] public enum Boton : ushort { Nada = 0, Correr = 1, Saltar = 2, Agachar = 4, Usar = 8, Golpe = 16, Item = 32, Botar = 64, Poder = 128, Lanzar = 256, Linterna = 512 }

    [Flags]
    public enum Marca : ushort
    {
        Nada = 0, Linterna = 1, Invisible = 2, Escudo = 4, Peste = 8, ConLlaves = 16, Persiguiendo = 32, Marcada = 64, Turbo = 128,
        Encantada = 256, Agachado = 512, Hablando = 1024, Cargando = 2048, Fantasma = 4096, Mojado = 8192, Furiosa = 16384, Brillo = 32768
    }

    [Flags] public enum Modificador : ushort { Nada = 0, CorteDeLuz = 1, Lluvia = 2, Niebla = 4, PartidoCDA = 8, ControlPacos = 16, PuenteCortado = 32, NocheDeMinas = 64, UberCaro = 128, Quiltros = 256, Velaton = 512 }

    public enum TipoEvento : byte
    {
        Nada = 0,
        Sonido,         // Txt = clave, Pos, N = volumen
        Decir,          // A = entidad, Txt = frase
        Chat,           // A = slot, Txt
        Toast,          // Txt, N = 0 info, 1 bueno, 2 malo
        Dano,           // A = víctima, B = quién, N = cuánto
        Curar,          // A, N
        Golpe,          // A = quien pega, B = a quién, Pos
        Flop,           // A, N = segundos
        Caido, Revivido, Muerto,   // A, B = quién, Txt = causa
        Poder,          // A, Txt = poder_id, Pos, N = duración
        Efecto,         // Txt = clave visual, Pos, N = radio o duración, A opcional
        Item,           // A, Txt = item, N = 1 recogió, 2 usó, 3 botó, 0 se acabó
        Peste,          // A, Txt = peste, N = 1 empezó, 0 se curó
        Mini,           // para un jugador: abrir minijuego. Txt = tipo, A = id, N = dificultad, B = semilla
        MiniFin,        // Txt = tipo, N = 1 ganó
        Telefono,       // para un jugador: Txt = "app|título|texto"
        Tienda,         // para un jugador: abrir tienda. Txt = lugar id, A = interactuable
        Cine,           // Txt = clave (intro, noche, skip, final)
        Fase,           // N = fase nueva
        Reja,           // A = casa índice, N = 0 cerrada, 1 abriendo, 2 abierta
        Premio,         // A = slot, Txt = "título|detalle"
        Baile,          // A, N = cuál
        Jefa,           // A = npc, N = 1 aparece, 0 se va
        Dormido,        // A, Txt = dónde, N = 1 cabeceó (se le puede despertar), 2 terminó su noche
        Punto,          // marca en el mapa: A = slot (o -1 = el plan), B = 1 puesta / 0 borrada / 2 "voy" / 3 "paso", Pos, Txt = texto, N = segundos
        Votos,          // Txt = "slot=voto;slot=voto", N = segundos que quedan
        Final,          // un final conseguido: Txt = "id|título|recuerdo_id|estrellas", Para = slot o -1 (la noche del grupo). N = 0 por ahora, 1 definitivo
        Hub             // la disco por dentro: Txt = "clave|..." (tabla "La disco" en CONTRATO.md)
    }

    /// <summary>Algo que pasó una vez. Se manda fiable y en orden.</summary>
    public struct Evento
    {
        public TipoEvento Tipo; public int A, B; public float N; public V3 Pos; public string Txt;
        /// <summary>-1 = todos; si no, el slot del jugador.</summary>
        public int Para;
        /// <summary>Si es mayor que 0, solo se manda a quienes estén a menos de esta distancia.</summary>
        public float Radio;
    }

    /// <summary>Lo que aprieta un jugador en un tick. La IA de los amigos usa exactamente lo mismo.</summary>
    public struct Entrada
    {
        public ushort Seq;
        /// <summary>Dirección deseada en ejes del MUNDO (ya girada por la cámara), largo 0..1.</summary>
        public V2 Mover;
        /// <summary>Hacia dónde mira, radianes.</summary>
        public float Rumbo;
        public Boton Botones;
        /// <summary>Casilla de item elegida 0..2.</summary>
        public byte Casilla;
        public bool Tiene(Boton b) { return (Botones & b) != 0; }
    }

    /// <summary>Mensaje fiable de un cliente. Cada módulo se suscribe a su tipo en Sala.AlMensaje.</summary>
    public struct MensajeCliente { public string Tipo; public int A; public float N; public string Txt; }
}
