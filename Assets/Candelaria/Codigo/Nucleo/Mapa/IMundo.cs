using System.Collections.Generic;

namespace Cande
{
    public enum TipoSuelo : byte { Asfalto, Vereda, Pasto, Tierra, Agua, Techo, Adentro }

    /// <summary>Choque de un movimiento.</summary>
    public struct Choque
    {
        public bool Muro, Techo;
        /// <summary>Normal horizontal del muro (apunta hacia afuera).</summary>
        public V2 Normal;
        /// <summary>Altura absoluta del borde superior del muro chocado; sirve para trepar.</summary>
        public float Tope;
        /// <summary>Se puede trepar (muros, rejas, cierres); los edificios no.</summary>
        public bool Trepable;
    }

    public sealed class Lugar
    {
        public int Indice;
        public string Id = "", Nombre = "", Tipo = "", Calle = "", Funcion = "", Gag = "", Color = "#c0876d", Barrio = "", Antes = "";
        /// <summary>Acceso = punto de la vereda frente a la entrada.</summary>
        public V2 Pos, Tam, Entrada, Acceso; public float Rot, Alto = 5f;
        /// <summary>false = es un sitio abierto (cancha, plaza, cerro): se puede pasar por encima.</summary>
        public bool Construccion = true; public List<string> Locales = new List<string>();
        /// <summary>Rumbo mirando desde la entrada hacia la calle.</summary>
        public float RumboEntrada;
        public List<string> Funciones = new List<string>();
        public bool Hace(string f) { return Funcion == f || Funciones.Contains(f); }
    }

    /// <summary>Casa de un amigo. Siempre tiene reja en la entrada.</summary>
    public sealed class CasaAmigo
    {
        public int Indice;
        public string Id = "", Apodo = "", Calle = "", Color = "#e9d8b8", Barrio = "", Forma = "casa", Gag = "";
        /// <summary>Entrada = puerta de la casa (adentro del lote). Reja = medio del portón. Acceso = vereda frente al portón.</summary>
        public V2 Pos, Tam, Entrada, Reja, Acceso; public float Rot, Alto = 5f, RumboReja; public LoteMapa Lote;
        /// <summary>Queda lejos: la caseta solo deja pasar autos, se llega en Uber.</summary>
        public bool Lejos;
        /// <summary>Fuera del mapa (Chicureo, Escuela Militar): el Uber sale por una salida y ahí termina la noche.</summary>
        public bool Afuera;
        /// <summary>La calle verdadera todavía no se sabe.</summary>
        public bool PorConfirmar;
        /// <summary>Quienes viven ahí (casi siempre uno).</summary>
        public List<string> Amigos = new List<string>();
        /// <summary>Es la casa de ese amigo (id de ficha o apodo, sin importar mayúsculas).</summary>
        public bool EsDe(string ficha)
        {
            if (string.Equals(Apodo, ficha, System.StringComparison.OrdinalIgnoreCase)) return true;
            for (int i = 0; i < Amigos.Count; i++) if (string.Equals(Amigos[i], ficha, System.StringComparison.OrdinalIgnoreCase)) return true; return false;
        }
    }

    public enum ModoRuta : byte { Calle, Libre }

    /// <summary>El pueblo: choques, alturas, rutas y lugares. Es inmutable durante la run salvo por AbrirReja y CerrarPuente. No depende de Unity.</summary>
    public interface IMundo
    {
        IList<Lugar> Lugares { get; }
        IList<CasaAmigo> Casas { get; }
        /// <summary>Puntos con banca donde sentarse.</summary>
        IList<V3> Bancas { get; }
        V2 Min { get; }
        V2 Max { get; }
        Lugar BuscarLugar(string id);
        CasaAmigo BuscarCasa(string apodo);
        /// <summary>Altura de la superficie pisable más alta que esté a no más de y + Escalon. Puentes, veredas, techos bajos, fondo del canal, cerro.</summary>
        float Suelo(float x, float z, float y);
        /// <summary>Mueve un cilindro deslizando contra muros. Devuelve la posición final (la Y no la cambia por gravedad, solo valida techo).</summary>
        V3 Mover(V3 pos, V3 delta, float radio, float alto, out Choque choque);
        bool Libre(V3 p, float radio, float alto);
        /// <summary>Hay línea de vista entre dos puntos.</summary>
        bool Ve(V3 a, V3 b);
        /// <summary>Ruta caminable, sin el punto inicial. Devuelve false si no hay (por ejemplo, reja cerrada), y en ese caso los puntos llegan hasta donde se puede. Barata: se puede llamar decenas de veces por segundo.</summary>
        bool Ruta(V2 de, V2 a, List<V2> puntos, ModoRuta modo);
        /// <summary>Punto caminable más cercano.</summary>
        V2 Caminable(V2 p);
        /// <summary>Punto al azar en vereda o calle a una distancia entre min y max del centro.</summary>
        V2 PuntoCalle(Azar az, V2 centro, float min, float max);
        /// <summary>Punto sobre el eje de una calle de autos cerca de p, con el rumbo del pavimento.</summary>
        V2 PuntoAuto(V2 p, out float rumbo);
        bool RutaAuto(V2 de, V2 a, List<V2> puntos);
        TipoSuelo Tipo(float x, float z);
        bool EnRio(float x, float z);
        /// <summary>Sector donde a pata no se entra (casas lejos). Mover ya bloquea el borde a los cuerpos; los autos pasan.</summary>
        bool SoloAuto(float x, float z);
        /// <summary>Rejas de las casas: cerradas chocan, abiertas no.</summary>
        void AbrirReja(int casa, bool abierta);
        bool RejaAbierta(int casa);
        void CortarPuente(int indice, bool cortado);
        /// <summary>La red lo lee en el anfitrión para cortar los mismos puentes en cada invitado.</summary>
        bool PuenteCortado(int indice) { return false; }
        int Puentes { get; }
        /// <summary>Resumen de los datos con que se armó: dos juegos con otro mapa no pueden jugar juntos. Quien envuelve a otro mundo pasa el de adentro; 0 = no se sabe.</summary>
        int Huella { get { return 0; } }
    }

    /// <summary>Mundo vacío para probar módulos sin el mapa real: suelo plano de 400x400, una casa y un par de lugares.</summary>
    public sealed class MundoPlano : IMundo
    {
        readonly List<Lugar> lug = new List<Lugar>(); readonly List<CasaAmigo> cas = new List<CasaAmigo>(); readonly List<V3> ban = new List<V3>(); bool reja;
        public MundoPlano()
        {
            lug.Add(new Lugar { Indice = 0, Id = "candelaria", Nombre = "Candelaria", Tipo = "disco", Pos = new V2(0, 0), Tam = new V2(20, 16), Entrada = new V2(0, 10), Funcion = "inicio" });
            lug.Add(new Lugar { Indice = 1, Id = "copec_pronto", Nombre = "Pronto Copec", Tipo = "bencinera", Pos = new V2(60, 20), Tam = new V2(18, 12), Entrada = new V2(60, 28), Funcion = "compra" });
            lug.Add(new Lugar { Indice = 2, Id = "farmacia", Nombre = "Farmacia", Tipo = "salud", Pos = new V2(-50, 20), Tam = new V2(12, 10), Entrada = new V2(-50, 27), Funcion = "farmacia" });
            cas.Add(new CasaAmigo { Indice = 0, Id = "casa_lillo", Apodo = "lillo", Calle = "Playa de Aro", Pos = new V2(0, 150), Tam = new V2(12, 10), Entrada = new V2(0, 143), Reja = new V2(0, 136), RumboReja = Mate.PI });
            ban.Add(new V3(20, 0, 60)); foreach (Lugar l in lug) l.Acceso = l.Entrada; foreach (CasaAmigo c in cas) c.Acceso = c.Reja;
        }
        public IList<Lugar> Lugares { get { return lug; } }
        public IList<CasaAmigo> Casas { get { return cas; } }
        public IList<V3> Bancas { get { return ban; } }
        public V2 Min { get { return new V2(-200, -200); } }
        public V2 Max { get { return new V2(200, 200); } }
        public Lugar BuscarLugar(string id) { return lug.Find(l => l.Id == id); }
        public CasaAmigo BuscarCasa(string a) { return cas.Find(c => c.Apodo == a); }
        public float Suelo(float x, float z, float y) { return 0f; }
        public V3 Mover(V3 p, V3 d, float r, float h, out Choque c) { c = new Choque(); V3 q = p + d; q.X = Mate.Limitar(q.X, -200, 200); q.Z = Mate.Limitar(q.Z, -200, 200); return q; }
        public bool Libre(V3 p, float r, float h) { return true; }
        public bool Ve(V3 a, V3 b) { return true; }
        public bool Ruta(V2 de, V2 a, List<V2> p, ModoRuta m) { p.Clear(); p.Add(a); return true; }
        public V2 Caminable(V2 p) { return p; }
        public V2 PuntoCalle(Azar az, V2 c, float min, float max) { V2 q = c + Mate.Dir(az.Entre(0f, Mate.DosPI)) * az.Entre(min, max); return new V2(Mate.Limitar(q.X, -190, 190), Mate.Limitar(q.Z, -190, 190)); }
        public V2 PuntoAuto(V2 p, out float r) { r = 0f; return p; }
        public bool RutaAuto(V2 de, V2 a, List<V2> p) { p.Clear(); p.Add(a); return true; }
        public TipoSuelo Tipo(float x, float z) { return TipoSuelo.Asfalto; }
        public bool EnRio(float x, float z) { return false; }
        public bool SoloAuto(float x, float z) { return false; }
        public void AbrirReja(int c, bool a) { reja = a; }
        public bool RejaAbierta(int c) { return reja; }
        public void CortarPuente(int i, bool c) { }
        public int Puentes { get { return 0; } }
    }
}
