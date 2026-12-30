using System;
using System.Collections.Generic;
using System.Text;

namespace Cande
{
    /// <summary>Un item (o servicio de tienda) tal como lo ve el jugador.</summary>
    public sealed class ItemInfo
    {
        public int Indice, Precio; public string Id = "", Nombre = "", Descripcion = "";
        /// <summary>Forma para dibujarlo: pan, papas, botella, lata, vaso, cono_helado, caja, parche, frasco, llave, linterna, bocina, petardo, hielo, trapo, cono, celular, parlante, rosca, papel, pelota, libro, cable, audifono, computador, casco, moneda, aguja, billetera.</summary>
        public string Icono = "";
        /// <summary>comida, bebida, trago, salud, util, lanzable, clave, plata o servicio.</summary>
        public string Tipo = "";
        /// <summary>El item inicial de este amigo, o vacío si es de todos.</summary>
        public string DeQuien = "";
        /// <summary>Cuántos usos trae al comprarlo o recibirlo de entrada.</summary>
        public int Usos = 1;
    }

    /// <summary>Una línea de la lista de precios.</summary>
    public struct Oferta { public ItemInfo Item; public int Precio; }

    /// <summary>Tabla fija de items: la leen la sala y la interfaz. Los ids van sin tildes; Normal() perdona "paño", "café" y parecidos.</summary>
    public static class CatalogoItems
    {
        public static readonly ItemInfo[] Todos =
        {
            I("completo", "Completo", "+30 de vida y baja un poco la curadera", 2, "pan", "comida"),
            I("hamburguesa", "Hamburguesa", "+40 de vida", 3, "pan", "comida"),
            I("papas", "Papas", "+18 de vida para ti y el amigo de al lado", 1, "papas", "comida"),
            I("agua", "Agua", "−25 de curadera", 1, "botella", "bebida"),
            I("bebida", "Bebida", "+40 de pila", 1, "lata", "bebida"),
            I("cafe", "Café", "+60 de pila, −10 de curadera", 1, "vaso", "bebida"),
            I("piscola", "Piscola", "Valentía por 20 s, pero +25 de curadera", 2, "vaso", "trago"),
            I("chela", "Chela", "+10 de vida, +12 de curadera", 1, "botella", "trago"),
            I("monster", "Energética", "Corres sin cansarte 8 s. Después, fundido", 2, "lata", "bebida"),
            I("helado", "Helado", "+12 de vida. No corras con él en la mano", 1, "cono_helado", "comida"),
            I("pan_con_queso", "Pan con queso", "+15 de vida y +15 de pila", 1, "pan", "comida"),
            I("cargador", "Cargador", "+45 de batería", 2, "cable", "util"),
            I("curita", "Curita", "+25 de vida", 1, "parche", "salud"),
            I("antibiotico", "Antibiótico", "Cura la peste, sin parlante", 3, "frasco", "salud"),
            I("celular", "Celular", "Uber, mapa, WhatsApp y linterna", 0, "celular", "clave"),
            I("billetera", "Billetera", "Sin ella no puedes pagar", 0, "billetera", "clave"),
            I("llaves", "Llaves", "Abren la casa de su dueño", 0, "llave", "clave"),
            I("linterna_buena", "Linterna buena", "No gasta batería y encandila de frente", 3, "linterna", "util"),
            I("bocina", "Bocina", "Espanta a las que estén cerca. Se escucha lejos", 2, "bocina", "util", 2),
            I("petardo", "Petardo", "Se prende o se lanza: ruido y susto", 1, "petardo", "lanzable", 2),
            I("hielo", "Bolsa de hielo", "Deja el piso resbaloso", 1, "hielo", "lanzable"),
            I("pano", "Paño de cocina", "Limpia charcos y manchas, y despeja un poco", 1, "trapo", "util", 2),
            I("cono", "Cono", "De casco: aguanta un golpe", 2, "cono", "util"),
            I("celular_robado", "Celular robado", "Déjalo sonando: todas van para allá", 2, "celular", "lanzable"),
            I("parlante", "Parlante", "Atrae a todas y las pone a bailar", 4, "parlante", "lanzable"),
            I("donuts", "Caja de donuts", "Los pacos no pueden con esto", 2, "rosca", "lanzable"),

            // de la carta de cada local
            I("turbo_tasty", "Turbo tasty", "+60 de vida y quedas pesado un rato", 4, "pan", "comida"),
            I("piscina_cheddar", "Piscina de cheddar", "Charco pegajoso. Ya no existe, pero le queda una", 3, "caja", "lanzable"),
            I("aceite_oliva", "Aceite de oliva", "Se lanza: el que lo pise se cae. Pablo aprueba", 3, "botella", "lanzable"),
            I("suero", "Suero pa la caña", "+25 de vida, −40 de curadera", 2, "frasco", "salud"),
            I("ron", "Ron", "+32 de curadera. Uno solo", 2, "botella", "trago"),
            I("six_pack", "Six pack", "Una chela para cada amigo que esté al lado", 5, "caja", "trago"),
            I("promo", "Promo", "Dos piscolas, bebida y hielo", 4, "caja", "trago"),

            // el item inicial de cada amigo
            De("abdo", "aire_comprimido", "Tarrito de aire comprimido", "Empuja 4 m a una enemiga. Trae 2: Risv ya gastó uno", "botella", "util", 2),
            De("beals", "tropical_gin", "Tropical Gin al tiempo", "+40 de pila y te tambaleas", "lata", "trago"),
            De("camilo", "cabezal_usado", "Cabezal usado", "Aguanta solo el primer golpe y se rompe", "casco", "util"),
            De("cleme", "papas_mayo", "Papas mayo", "+35 de vida, 3 s comiendo quieto", "papas", "comida"),
            De("facuse", "link_reu", "Link de la reu", "Todos te ven y corren más rápido hacia ti", "celular", "util"),
            De("ian", "agua_litro_medio", "Agua de litro y medio", "Tres tragos de −25 de curadera", "botella", "bebida", 3),
            De("ilabaca", "chelas_comunitarias", "Chelas comunitarias", "+20 de pila, +8 de curadera, y saca una el de al lado", "caja", "trago", 6),
            De("jadre", "boleta", "Boleta del supermercado", "El guardia cree que es una entrada", "papel", "util"),
            De("kevin", "snack_gringo", "Snack gringo familiar", "+15 de vida para ti y el amigo más cerca", "caja", "comida"),
            De("maluk", "barrita_proteina", "Barrita de proteína", "+10 de vida y pila. Si es para un amigo, +15", "caja", "comida", 3),
            De("oriol", "pinganillo", "Pinganillo", "Te sopla dónde está la más cercana. A veces te vacila", "audifono", "util"),
            De("pablo", "mayo_casera", "Mayo casera", "+20 de vida. Una de cada cuatro da hipo", "frasco", "comida"),
            De("palacios", "plumon", "Plumón negro", "Papeles falsos para los pacos. Con lluvia se destiñe", "papel", "util"),
            De("pascal", "piscola_hora_media", "Piscola de hora y media", "+40 de pila y mareo. Con un amigo, mitad y mitad", "vaso", "trago"),
            De("pedro", "servilleta_dato", "Dato en una servilleta", "La próxima compra sale a mitad de precio", "papel", "util"),
            De("pepo", "excusas", "Enciclopedia de excusas", "La que te tenga agarrado se queda pensando 4 s", "libro", "util"),
            De("prato", "pelota_rugby", "Pelota de rugby", "Se lanza lejos y todas miran para allá", "pelota", "lanzable"),
            De("risv", "live_location", "Live location", "Muestra a todos los amigos 12 s", "celular", "util"),
            De("tala", "guion_abejas", "Guion de las abejas", "La más cercana se duerme 4 s", "libro", "util"),
            De("tfer", "calamar_frito", "Calamar frito", "+35 de vida para un solo amigo. El resto mira", "caja", "comida"),
            De("tuto", "audifonos", "Audífonos de hace 5 años", "Marca 20 s a la enemiga más cercana", "audifono", "util", 2),
            De("valde", "cables", "Cables para hacer puente", "−20 s a la recarga de un amigo", "cable", "util"),
            De("vicho", "notebook", "Notebook a punto de despegar", "Te empuja 12 m hacia adelante", "computador", "util"),

            I("lucas", "Lucas", "Plata suelta. Va a la billetera", 1, "moneda", "plata"),
            I("cura_peste", "Tratamiento", "Cura la peste. La doctora lo anuncia por parlante", 3, "aguja", "servicio"),
        };

        static readonly Dictionary<string, ItemInfo> porId = Indexar();
        static readonly Dictionary<string, string> alias = new Dictionary<string, string>
        {
            { "bigmac", "hamburguesa" }, { "italiano", "completo" }, { "queso_frio", "pan_con_queso" }, { "queso", "pan_con_queso" }, { "parche", "curita" }, { "pilas", "cargador" }, { "piscola_70_30", "piscola" },
            { "cerveza", "chela" }, { "pano_de_cocina", "pano" }, { "linterna", "linterna_buena" }, { "bolsa_de_hielo", "hielo" }, { "papas_chicas", "papas" }, { "pan", "pan_con_queso" }, { "dona", "donuts" }
        };

        static ItemInfo I(string id, string nombre, string desc, int precio, string icono, string tipo, int usos = 1) { return new ItemInfo { Id = id, Nombre = nombre, Descripcion = desc, Precio = precio, Icono = icono, Tipo = tipo, Usos = usos }; }
        static ItemInfo De(string quien, string id, string nombre, string desc, string icono, string tipo, int usos = 1) { ItemInfo i = I(id, nombre, desc, 3, icono, tipo, usos); i.DeQuien = quien; return i; }
        static Dictionary<string, ItemInfo> Indexar() { Dictionary<string, ItemInfo> d = new Dictionary<string, ItemInfo>(); for (int i = 0; i < Todos.Length; i++) { Todos[i].Indice = i; d[Todos[i].Id] = Todos[i]; } return d; }

        /// <summary>Ficha del item, o null si no existe.</summary>
        public static ItemInfo Buscar(string id) { ItemInfo i; if (string.IsNullOrEmpty(id)) return null; return porId.TryGetValue(id, out i) || porId.TryGetValue(Normal(id), out i) ? i : null; }
        /// <summary>Nombre para mostrar. Con las fichas a mano, las cosas dicen de quién son: "Llaves de Pepo".</summary>
        public static string Nombre(string id, Catalogo fichas = null) { ItemInfo i = Buscar(id); FichaJugable f = fichas != null ? fichas.Jugable(Cosas.De(id)) : null; return i == null ? id ?? "" : f != null ? i.Nombre + " de " + f.Nombre : i.Nombre; }
        /// <summary>Lo que se paga con esa curadera encima: a los entonados les hacen descuento por simpáticos.</summary>
        public static int PrecioPara(int precio, float curadera) { return precio <= 0 ? 0 : Math.Max(1, (int)Math.Round(precio * Copete.Descuento(curadera))); }
        /// <summary>Id del catálogo a partir de algo escrito con tildes, mayúsculas o espacios, o de una cosa con dueño ("llaves:pepo" → "llaves").</summary>
        public static string Normal(string id)
        {
            if (string.IsNullOrEmpty(id) || porId.ContainsKey(id)) return id ?? "";
            StringBuilder s = new StringBuilder(id.Length);
            foreach (char c in id.Trim().ToLowerInvariant()) { int k = "áéíóúüñ -".IndexOf(c); s.Append(k >= 0 ? "aeiouun__"[k] : c); }
            string r = s.ToString(), a; int d = r.IndexOf(':'); if (d >= 0) r = r.Substring(0, d); return alias.TryGetValue(r, out a) ? a : r;
        }
        /// <summary>Byte para Objeto.Extra: 0 = nada, si no el índice + 1. Así la vista sabe qué dibujar en el suelo o volando.</summary>
        public static byte Variante(string id) { ItemInfo i = Buscar(id); return i != null ? (byte)(i.Indice + 1) : (byte)0; }
        /// <summary>Lo contrario de Variante.</summary>
        public static ItemInfo DeVariante(byte extra) { int k = extra - 1; return k >= 0 && k < Todos.Length ? Todos[k] : null; }
        /// <summary>Con qué parte la noche este amigo; null si su ficha no está en la tabla.</summary>
        public static ItemInfo Inicial(string ficha) { if (ficha == "lillo") return Buscar("pano"); foreach (ItemInfo i in Todos) if (i.DeQuien != "" && i.DeQuien == ficha) return i; return null; }

        // ---------- tiendas ----------
        /// <summary>Enchufe para otra carta (por ejemplo CartaLugares). Tiene que dar lo mismo en todas las máquinas; null = usa la de aquí.</summary>
        public static Func<string, IMundo, List<Oferta>> Carta;
        static readonly string[] Bajon = { "hamburguesa", "papas", "bebida", "cafe", "helado", "agua" }, Mc = { "hamburguesa", "turbo_tasty", "papas", "piscina_cheddar", "helado", "bebida", "cafe" }, Bencinera = { "completo", "cafe", "bebida", "agua", "pan_con_queso", "monster", "cargador", "hielo", "donuts", "aceite_oliva", "linterna_buena" },
            Farmacia = { "cura_peste", "antibiotico", "curita", "suero", "agua" }, Bar = { "piscola", "chela", "agua", "hielo", "papas" }, Super = { "agua", "chela", "monster", "helado", "donuts", "pano", "petardo", "bocina", "cargador", "linterna_buena", "parlante" },
            Comida = { "completo", "papas", "bebida", "agua", "helado" }, Botilleria = { "chela", "six_pack", "piscola", "promo", "tropical_gin", "ron", "hielo", "bebida", "papas" }, Deporte = { "agua", "bebida", "monster", "curita", "pan_con_queso" }, Nada = new string[0];

        /// <summary>Qué vende un lugar del mapa (Evento.Tienda trae el id en Txt). Lista vacía si no vende. Si Carta está puesta, manda ella.</summary>
        public static List<Oferta> Ofertas(string id, IMundo mundo)
        {
            List<Oferta> r = Carta != null ? Carta(id, mundo) : null; if (r != null) return r;
            r = new List<Oferta>(); foreach (string s in Lista(mundo != null ? mundo.BuscarLugar(id) : null)) { ItemInfo i = porId[s]; r.Add(new Oferta { Item = i, Precio = i.Precio }); } return r;
        }
        static string[] Lista(Lugar l)
        {
            if (l == null) return Nada; string q = Normal(l.Id + " " + l.Tipo + " " + l.Nombre);
            if (l.Hace("farmacia") || l.Tipo == "salud") return Farmacia;
            if (Algo(q, "copec", "bencin", "shell", "petro", "pronto")) return Bencinera;
            if (Algo(q, "mcdo")) return Mc; if (Algo(q, "burger", "wendy", "kfc", "streat")) return Bajon;
            if (l.Tipo == "bar" || l.Tipo == "disco") return Bar; if (l.Tipo == "deporte") return Deporte; if (Algo(q, "botill", "liquidos")) return Botilleria;
            if (Algo(q, "jumbo", "lider", "super", "mall", "portal", "vivo", "zoco", "costanera", "apumanque", "condes")) return Super;
            return Comida;
        }
        internal static bool Algo(string q, params string[] partes) { foreach (string p in partes) if (q.Contains(p)) return true; return false; }
    }
}
