using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Estado de una entidad tal como viaja por la red. Genérico: la red no sabe de reglas.</summary>
    public struct EstadoEntidad
    {
        public int Id; public Clase Clase; public int Modelo; public V3 Pos; public float Rumbo; public Estado Pose; public Marca Marcas; public float Vida01; public byte Extra; public sbyte Slot;
    }

    /// <summary>Lo que solo le importa al jugador que maneja ese monito.</summary>
    public sealed class EstadoPropio
    {
        public int MonitoId; public EstadoMov Mov; public ParamMov Param; public ushort SeqConfirmada;
        public float Vida, VidaMax = 100f, Curadera, Bateria, Recarga, TCaido, Progreso, Sueno; public int Plata, Paradas; public byte Casilla;
        public readonly string[] Items = new string[Reglas.Casillas]; public readonly int[] Cantidad = new int[Reglas.Casillas];
        public string Peste = "", Aviso = "", Mini = "", Poder = ""; public bool ConLlaves, Muerto, Llego;
    }

    public sealed class JugadorRun { public int Slot, MonitoId, Ping; public string Nombre = "", Ficha = "", Recuerdo = "", Donde = ""; public bool Listo, Vivo, Llego, EsBot, Anfitrion; }

    /// <summary>Estado general, cambia poco. Se manda fiable cuando cambia.</summary>
    public sealed class EstadoRun
    {
        public Fase Fase; public float Hora, TFase; public int CasaDestino = -1, Vaca, Semilla, Numero, Vivos, Total; public Modificador Mods; public string Codigo = "", Titular = "";
        public readonly List<JugadorRun> Jugadores = new List<JugadorRun>(); public readonly List<string> Caidos = new List<string>(), Premios = new List<string>();
        /// <summary>Estado de cada reja: 0 cerrada, 1 abriendo, 2 abierta.</summary>
        public byte[] Rejas = new byte[0];
    }

    /// <summary>Entidad ya interpolada, lista para dibujar.</summary>
    public sealed class EntidadVista
    {
        public int Id, Modelo; public Clase Clase; public V3 Pos, Vel; public float Rumbo, Vida01; public Estado Pose; public float TPose; public Marca Marcas; public byte Extra; public int Slot = -1; public bool EsMia;
        /// <summary>Solo en este cuadro: apareció recién o se teletransportó. No hay que suavizar desde donde estaba.</summary>
        public bool Nueva;
        public bool Es(Marca m) { return (Marcas & m) != 0; }
    }

    /// <summary>Lo ÚNICO que ve la vista (3D, interfaz, audio). Da lo mismo si la partida es en solitario, como anfitrión o como invitado.</summary>
    public interface IPartida
    {
        bool Conectada { get; }
        string Error { get; }
        bool SoyAnfitrion { get; }
        int MiSlot { get; }
        float PingMs { get; }
        EstadoRun Run { get; }
        EstadoPropio Yo { get; }
        IMundo Mundo { get; }
        Catalogo Fichas { get; }
        /// <summary>Entidades cercanas e interpoladas. La propia viene con la posición predicha.</summary>
        IList<EntidadVista> Entidades { get; }
        EntidadVista Buscar(int id);
        EntidadVista Mia { get; }
        /// <summary>Avanza red y predicción. Llamar una vez por cuadro con el dt real y la entrada actual.</summary>
        void Actualizar(float dt, in Entrada entrada);
        /// <summary>Saca el próximo evento; false si no quedan.</summary>
        bool SacarEvento(out Evento e);
        void Mensaje(string tipo, int a = 0, float n = 0f, string txt = "");
        void Cerrar();
    }

    public enum AvisoRed : byte { Conecto, Datos, Desconecto }

    /// <summary>Tubería de bytes. Hay una en memoria (solo y pruebas, con latencia y pérdida simuladas) y otra sobre Unity Transport + Relay.</summary>
    public interface ITransporteServidor
    {
        void Actualizar();
        bool Recibir(out int conexion, out AvisoRed aviso, out byte[] datos, out int largo);
        void Enviar(int conexion, byte[] datos, int largo, bool fiable);
        void Echar(int conexion);
        void Cerrar();
        /// <summary>Se cortó del todo (por ejemplo, el relevo de Unity dio por muerta la sala): los invitados se cayeron y con ese código ya no entra nadie. "" = anda bien.</summary>
        string Error { get { return ""; } }
    }
    public interface ITransporteCliente
    {
        bool Conectado { get; }
        string Error { get; }
        void Actualizar();
        bool Recibir(out byte[] datos, out int largo);
        void Enviar(byte[] datos, int largo, bool fiable);
        void Cerrar();
    }
}
