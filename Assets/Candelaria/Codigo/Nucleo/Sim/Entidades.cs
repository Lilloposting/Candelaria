using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Todo lo que existe en la run y se manda por red.</summary>
    public abstract class Entidad
    {
        public int Id;                       // 1..65535, único en la run
        public abstract Clase Clase { get; }
        /// <summary>Índice en el catálogo (Monito, Npc) o tipo (Objeto, Auto).</summary>
        public abstract int Modelo { get; }
        public V3 Pos, Vel; public float Rumbo;
        public Marca Marcas; public byte Extra;
        public bool Borrar;                  // la sala la saca al final del tick
        public virtual float Vida01 { get { return 1f; } }
        public virtual Estado Pose { get { return Estado.DePie; } }
        public void Marcar(Marca m, bool si) { if (si) Marcas |= m; else Marcas &= ~m; }
        public bool Es(Marca m) { return (Marcas & m) != 0; }
    }

    /// <summary>Efecto con tiempo. Claves usadas: lento, rapido, invisible, escudo, encantada, marcada, aturdido, sin_frenos, pila_infinita, regenera, veneno, confuso, resbala, quieto, copete, volado, palida; de los poderes: maquina (no tropieza), harto (ya picó en el queso), aceitada, duelo. "encantada" con De = id de lo que sigue (monito, soldadito o queso): no persigue ni pega. Toda clave que parta con "lento" o "rapido" multiplica la velocidad (Rapidez).</summary>
    public struct Efecto { public string Clave; public float Queda, Fuerza; public int De; }

    public abstract class Cuerpo : Entidad
    {
        public EstadoMov Mov; public float Vida = Reglas.VidaMax, VidaMax = Reglas.VidaMax;
        public readonly List<Efecto> Efectos = new List<Efecto>();
        public float Radio = Reglas.Radio;
        public override float Vida01 { get { return Mate.Uno(Vida / Math.Max(1f, VidaMax)); } }
        public override Estado Pose { get { return Mov.Estado; } }
        public bool Tiene(string clave) { for (int i = 0; i < Efectos.Count; i++) if (Efectos[i].Clave == clave) return true; return false; }
        public float Fuerza(string clave, float def) { for (int i = 0; i < Efectos.Count; i++) if (Efectos[i].Clave == clave) return Efectos[i].Fuerza; return def; }
        /// <summary>Producto de todos los efectos "lento..." y "rapido...": así un poder no pisa el efecto de otro.</summary>
        public float Rapidez()
        {
            float k = 1f; for (int i = 0; i < Efectos.Count; i++) { string c = Efectos[i].Clave; if (c.StartsWith("lento", StringComparison.Ordinal) || c.StartsWith("rapido", StringComparison.Ordinal)) k *= Efectos[i].Fuerza; }
            return k;
        }
        /// <summary>Pone o renueva un efecto (se queda con el que dure más).</summary>
        public void Poner(string clave, float segundos, float fuerza = 1f, int de = 0)
        {
            for (int i = 0; i < Efectos.Count; i++) if (Efectos[i].Clave == clave) { Efecto e = Efectos[i]; e.Queda = Math.Max(e.Queda, segundos); e.Fuerza = fuerza; e.De = de; Efectos[i] = e; return; }
            Efectos.Add(new Efecto { Clave = clave, Queda = segundos, Fuerza = fuerza, De = de });
        }
        public void Sacar(string clave) { for (int i = Efectos.Count - 1; i >= 0; i--) if (Efectos[i].Clave == clave) Efectos.RemoveAt(i); }
        public void SincPos() { Pos = Mov.Pos; Vel = Mov.Vel; Rumbo = Mov.Rumbo; }
        public void Poner(V3 p) { Mov.Pos = p; Mov.Vel = new V3(0, 0, 0); Pos = p; Vel = Mov.Vel; }
    }

    /// <summary>Un amigo: lo maneja un jugador (Jugador >= 0) o la IA (Jugador = -1). Ambos lo mueven escribiendo Ent.</summary>
    public sealed class Monito : Cuerpo
    {
        public FichaJugable Ficha; public int Jugador = -1;
        public override Clase Clase { get { return Clase.Monito; } }
        public override int Modelo { get { return Ficha.Indice; } }
        public Entrada Ent, EntAntes;
        public float Curadera = 60f, Bateria = 80f, Recarga;       // Recarga: segundos que faltan para el poder
        public readonly string[] Items = new string[Reglas.Casillas]; public readonly int[] Cantidad = new int[Reglas.Casillas]; public int Casilla;
        public string Peste = ""; public float PesteT;
        public bool Llego, Linterna;                                // Llego: su noche ya terminó (bien o mal)
        public float Sueno; public string Donde = "";              // Donde: dónde se quedó dormido (ver Sala.Dormirse)
        public readonly List<string> Paradas = new List<string>();
        public float Quieto; public int Despertadas, Dolares;      // Quieto: segundos sin moverse. Dolares: solo sirven en el casino del celular
        public int SlotDueno = -1;                                 // jugador dueño de este cuerpo aunque ande de fantasma
        public string Causa = "";                                  // de qué murió
        public string Final = "";                                  // id de la tabla Finales; lo pone ModuloFinales cuando termina su noche
        public readonly List<string> Contactos = new List<string>(); // ids de las minas que le dieron su Instagram en la disco
        public float TCaido, Reviviendo;                           // segundos que le quedan caído; progreso de quien lo revive
        public int Cargando, CargadoPor, CargadoPor2;               // ids de monito (0 = nadie). Dormidos y noqueados se llevan entre dos
        public int Usando; public float TUsando;                   // interactuable que mantiene apretado y cuánto lleva
        public string Aviso = ""; public int AvisoId;              // texto que ve en pantalla
        public float EsperaGolpe, EsperaGesto, SinDano;                         // segundos de invulnerabilidad
        public string Mini = "";                                   // minijuego abierto
        public int Pesos;                                          // monedas sueltas (0..999): cada 1000 se vuelven una luca, ver Pesos.Dar
        /// <summary>Qué tanto lo ven las enemigas: multiplica la distancia a la que lo notan y a la que lo pierden. La sala lo deja en 1 al partir el tick y cada módulo lo multiplica en su Tick.</summary>
        public float Visible = 1f;
        public object Mente;                                       // estado privado de la IA
        // estadísticas para los premios
        public float Waja;                                         // 0..1: al llegar a 1 se va de waja
        public int Rescates, Botadas, Golpes, Compras, Muertes, Tragos, Wajas; public float Metros, TiempoCurado, DanoRecibido;
        public bool Vivo { get { return Mov.Estado != Estado.Muerto; } }
        public bool EnPie { get { return Mov.Estado != Estado.Muerto && Mov.Estado != Estado.Caido && Mov.Estado != Estado.Durmiendo && !Llego; } }
        public bool Apreto(Boton b) { return Ent.Tiene(b) && !EntAntes.Tiene(b); }
        public string ItemActual { get { return Items[Casilla] ?? ""; } }
        /// <summary>Tiene esa cosa exacta ("llaves:pepo") o cualquiera de ese tipo ("celular").</summary>
        public bool TieneItem(string id) { return CasillaDe(id) >= 0; }
        public int CasillaDe(string id) { for (int i = 0; i < Items.Length; i++) if (Cantidad[i] > 0 && Items[i] != null && (Items[i] == id || Cosas.Tipo(Items[i]) == id)) return i; return -1; }
        public bool TieneCelular { get { return CasillaDe(Cosas.Celular) >= 0; } }
        public bool TieneBilletera { get { return CasillaDe(Cosas.Billetera) >= 0; } }
        public bool ConLlaves { get { return CasillaDe(Cosas.Llaves + ":" + Ficha.Id) >= 0; } }
        /// <summary>Lucas que puede gastar: las de las billeteras que lleva más las sueltas.</summary>
        public int Plata { get { int n = 0; for (int i = 0; i < Items.Length; i++) { string t = Cosas.Tipo(Items[i]); if (t == Cosas.Billetera) n += Cantidad[i] - 1; else if (t == Cosas.Lucas) n += Cantidad[i]; } return n; } }
        public bool Fantasma { get { return Es(Marca.Fantasma); } }
    }

    /// <summary>Personaje del pueblo: enemigas, tiendas, pacos, choferes, aliados invocados.</summary>
    public sealed class Npc : Cuerpo
    {
        public FichaNpc Ficha;
        public override Clase Clase { get { return Clase.Npc; } }
        public override int Modelo { get { return Ficha.Indice; } }
        public string EstadoIA = "patrulla"; public float TEstado, Espera, TFrase, Caduca = -1f;   // Caduca: segundos de vida (-1 = no se va)
        public int Objetivo; public V2 Casa, Meta; public readonly List<V2> Ruta = new List<V2>(); public int IRuta;
        public int Dueno;                                          // monito que lo invocó (0 = nadie)
        public object Mente;
        public bool Hostil;
        public override float Vida01 { get { return Mate.Uno(Vida / Math.Max(1f, Ficha.Vida)); } }
    }

    public enum TipoObjeto : byte { Item = 0, Aceite = 1, Queso = 2, Torta = 3, Reposera = 4, Paquete = 5, Llaves = 6, Helado = 7, Vomito = 8, Vela = 9, Proyectil = 10, Charco = 11, Impreza = 12, Donuts = 13, Celular = 14, Mesa = 15, Carrito = 16, Utileria = 17 }

    public sealed class Objeto : Entidad
    {
        public TipoObjeto Tipo; public string Item = ""; public int Cantidad = 1, Dueno; public float Radio = 0.5f, Queda = -1f, T;
        public override Clase Clase { get { return Clase.Objeto; } }
        public override int Modelo { get { return (int)Tipo; } }
    }

    public enum TipoAuto : byte { Uber = 0, Impreza = 1, Paco = 2, RiveMods = 3, Transito = 4, Furgon = 5 }

    public sealed class Auto : Entidad
    {
        public TipoAuto Tipo; public float Rapidez, T; public readonly List<V2> Ruta = new List<V2>(); public int IRuta; public readonly int[] Asientos = new int[4]; public string EstadoAuto = ""; public object Mente;
        public override Clase Clase { get { return Clase.Auto; } }
        public override int Modelo { get { return (int)Tipo; } }
    }

    /// <summary>Algo que se usa con la tecla E. La sala elige el más cercano a cada monito y le muestra su texto.</summary>
    public sealed class Interactuable
    {
        public int Id; public string Tipo = ""; public V3 Pos; public float Radio = 1.8f;
        /// <summary>Segundos manteniendo apretado; 0 = al tiro.</summary>
        public float Segundos;
        public int Prioridad;
        /// <summary>Texto para ese monito, o null si ahora no puede usarlo.</summary>
        public Func<Monito, string> Texto;
        public Action<Monito> Hacer;
        /// <summary>Si sigue a una entidad, su id.</summary>
        public int Sigue; public bool Borrar; public string LugarId = "";
    }
}
