using System;
using System.Collections.Generic;
using System.Text;

namespace Cande
{
    /// <summary>Un item (o servicio de tienda) tal como lo ve el jugador.</summary>
    public sealed class ItemInfo
    {
        public int Indice, Precio; public string Id = "", Nombre = "";
        /// <summary>Qué hace, corto y con números. Es lo que se lee en la tienda y al sacarlo.</summary>
        public string Efecto = "";
        /// <summary>La talla de la carta. Vacía si no tiene.</summary>
        public string Descripcion = "";
        /// <summary>Cuánto sueño quita: la interfaz lo marca cuando andas muerto de sueño.</summary>
        public int Sueno;
        /// <summary>Puede aparecer botado en el camino.</summary>
        public bool Botado;
        /// <summary>Forma para dibujarlo: pan, papas, botella, lata, vaso, cono_helado, caja, parche, frasco, llave, linterna, bocina, petardo, hielo, trapo, cono, celular, parlante, rosca, papel, pelota, libro, cable, audifono, computador, casco, moneda, aguja, billetera.</summary>
        public string Icono = "";
        /// <summary>comida, bebida, trago, salud, util, lanzable, clave (no se compra), plata o servicio.</summary>
        public string Tipo = "";
        /// <summary>El item inicial de este amigo, o vacío si es de todos.</summary>
        public string DeQuien = "";
        /// <summary>Cuántos usos trae al comprarlo o recibirlo de entrada.</summary>
        public int Usos = 1;
    }

    /// <summary>Una línea de la lista de precios.</summary>
    public struct Oferta { public ItemInfo Item; public int Precio; }

    /// <summary>Tabla fija de items, la única del juego: nombre, precio, dibujo y efecto. La leen la sala y la interfaz; quién vende qué está en CartaLugares. Los nuevos van al final, porque el índice viaja por la red y lo dibuja la vista. Los ids van sin tildes; Normal() perdona "paño", "café" y parecidos.</summary>
    public static class CatalogoItems
    {
        public static readonly ItemInfo[] Todos =
        {
            // de siempre. Los precios, nombres y tallas de los que salen en la carta son los de ENCUENTROS.md (parte 5)
            I("completo", "Completo", "+30 de vida, −12 de curadera, −8 de sueño", "El bajón oficial. No lo dejes solo cerca de Beals", 4, "pan", "comida", 1, 8),
            I("hamburguesa", "Hamburguesa", "+40 de vida, −10 de sueño", "Bigmac porfavor. Lo de siempre", 5, "pan", "comida", 1, 10),
            I("papas", "Papas", "+18 de vida para ti y el amigo de al lado", "Se comparten. Es la ley", 2, "papas", "comida"),
            I("agua", "Agüita", "−25 de curadera", "La opción triste. Y la inteligente", 1, "botella", "bebida"),
            I("bebida", "Bebida", "+40 de pila, −8 de sueño", "", 1, "lata", "bebida", 1, 8),
            I("cafe", "Café sin azúcar, con 2 de amargor", "−30 de sueño, +60 de pila, −10 de curadera", "Despierta. No mejora el ánimo", 2, "vaso", "bebida", 1, 30),
            I("piscola", "Piscola", "Valentía por 20 s, pero +25 de curadera", "Setenta treinta. Setenta de pisco", 3, "vaso", "trago"),
            I("chela", "Chela", "+10 de vida, +12 de curadera. Despierta a un dormido", "1 chela, 1 km", 2, "botella", "trago"),
            I("monster", "Energética", "−35 de sueño y corres sin cansarte 8 s. Después, fundido", "Mango loco, como Ian llegando a Europa", 3, "lata", "bebida", 1, 35),
            I("helado", "Helado", "+12 de vida. No corras con él en la mano", "", 1, "cono_helado", "comida"),
            I("pan_con_queso", "Pan con queso", "+15 de vida y +15 de pila", "", 1, "pan", "comida"),
            I("cargador", "Cargador", "+45 de batería", "", 2, "cable", "util"),
            I("curita", "Curita", "+25 de vida", "", 1, "parche", "salud"),
            I("antibiotico", "Antibiótico", "Cura la peste, sin parlante", "", 3, "frasco", "salud"),
            I("celular", "Celular", "Uber, mapa, WhatsApp y linterna", "", 0, "celular", "clave"),
            I("billetera", "Billetera", "Sin ella no puedes pagar", "", 0, "billetera", "clave"),
            I("llaves", "Llaves", "Abren la casa de su dueño", "", 0, "llave", "clave"),
            I("linterna_buena", "Linterna buena", "No gasta batería y encandila de frente", "", 3, "linterna", "util"),
            I("bocina", "Bocina", "Espanta a las que estén cerca. Se escucha lejos", "", 2, "bocina", "util", 2),
            I("petardo", "Petardo", "Se prende o se lanza: ruido y susto", "", 1, "petardo", "lanzable", 2),
            I("hielo", "Bolsa de hielo", "Lanzada, deja el piso resbaloso. Con piscola, despierta", "Todos piden. Nadie lleva", 2, "hielo", "lanzable"),
            I("pano", "Paño de cocina", "Limpia charcos y manchas, y despeja un poco", "", 1, "trapo", "util", 2),
            I("cono", "Cono", "Casco que aguanta un golpe, o megáfono si hay alguien dormido. Con G lo plantas en la calle", "Propiedad municipal. Por ahora", 2, "cono", "util"),
            I("celular_robado", "Celular robado", "Déjalo sonando: todas van para allá", "", 2, "celular", "lanzable"),
            I("parlante", "Parlante", "Atrae a todas y las pone a bailar", "", 4, "parlante", "lanzable"),
            I("donuts", "Caja de donuts", "Los pacos no pueden con esto", "Esa caja ya estaba abierta", 3, "rosca", "lanzable"),

            // de la carta de cada local
            I("turbo_tasty", "Turbo Tasty", "+60 de vida, −15 de sueño y quedas pesado 5 s", "Vegetales no, más salsa sí. Quedas turbo pesado", 7, "pan", "comida", 1, 15),
            I("piscina_cheddar", "Piscina de cheddar", "Untan todos: +25 de vida. Lanzada, charco pegajoso", "Ya no existe. Esta tampoco", 6, "caja", "lanzable"),
            I("aceite_oliva", "Aceite de oliva", "Se lanza y el que lo pise se cae, o se vende en otra bencinera", "Está pa arbitrar. Buy high, sell low", 5, "botella", "lanzable"),
            I("suero", "Suero pa la caña", "+25 de vida, −40 de curadera", "Manito de electrolitos, porfavor", 5, "frasco", "salud"),
            I("ron", "Ron", "+32 de curadera. Uno solo", "", 2, "botella", "trago"),
            I("six_pack", "Six pack", "Una chela para cada amigo que esté al lado", "Alcanza pa todos si no viene Tala", 8, "caja", "trago"),
            I("promo", "La promo con hielo y bebida", "Dos piscolas, bebida y hielo", "¿Te alcanza pa la promo? Pa media sí", 7, "caja", "trago"),

            // con lo que parte cada amigo
            De("abdo", "aire_comprimido", "Tarrito de aire comprimido", "Empuja 4 m a una enemiga", "Traía 2: Risv ya gastó uno", "botella", "util", 2),
            De("beals", "tropical_gin", "Tropical Gin al tiempo", "+40 de pila, +10 de curadera", "El trago oficial de Beals", "lata", "trago"),
            De("camilo", "cabezal_usado", "Cabezal usado", "Aguanta solo el primer golpe y se rompe", "", "casco", "util"),
            De("cleme", "papas_mayo", "Papas mayo", "+35 de vida, 3 s comiendo quieto", "", "papas", "comida"),
            De("facuse", "link_reu", "Link de la reu", "Todos te ven y corren más rápido hacia ti", "", "celular", "util"),
            De("ian", "agua_litro_medio", "Agua de litro y medio", "Tres tragos de −25 de curadera", "", "botella", "bebida", 3),
            De("ilabaca", "chelas_comunitarias", "Chelas comunitarias", "+20 de pila, +8 de curadera, y saca una el de al lado", "", "caja", "trago", 6),
            De("jadre", "boleta", "Boleta del supermercado", "El guardia cree que es una entrada", "", "papel", "util"),
            De("kevin", "snack_gringo", "Snack gringo familiar", "+15 de vida para ti y el amigo más cerca", "", "caja", "comida"),
            De("maluk", "barrita_proteina", "Barrita de proteína", "+10 de vida y pila. Si es para un amigo, +15", "", "caja", "comida", 3),
            De("oriol", "pinganillo", "Pinganillo", "Te sopla dónde está la más cercana. A veces te vacila", "", "audifono", "util"),
            De("pablo", "mayo_casera", "Mayo casera", "+20 de vida. Una de cada cuatro da hipo", "", "frasco", "comida"),
            De("palacios", "plumon", "Plumón negro", "Papeles falsos para los pacos. Con lluvia se destiñe", "", "papel", "util"),
            De("pascal", "piscola_hora_media", "Piscola de hora y media", "+40 de pila y mareo. Con un amigo, mitad y mitad", "", "vaso", "trago"),
            De("pedro", "servilleta_dato", "Dato en una servilleta", "La próxima compra sale a mitad de precio", "", "papel", "util"),
            De("pepo", "excusas", "Enciclopedia de excusas", "La que te tenga agarrado se queda pensando 4 s", "", "libro", "util"),
            De("prato", "pelota_rugby", "Pelota de rugby", "Se lanza lejos y todas miran para allá", "", "pelota", "lanzable"),
            De("risv", "live_location", "Live location", "Muestra a todos los amigos 12 s", "", "celular", "util"),
            De("tala", "guion_abejas", "Guion de las abejas", "La más cercana se duerme 4 s", "", "libro", "util"),
            De("tfer", "calamar_frito", "Calamar frito", "+35 de vida para un solo amigo. El resto mira", "", "caja", "comida", 1, 9),
            De("tuto", "audifonos", "Audífonos de hace 5 años", "Marca 20 s a la enemiga más cercana", "", "audifono", "util", 2),
            De("valde", "cables", "Cables para hacer puente", "−20 s a la recarga de un amigo", "", "cable", "util"),
            De("vicho", "notebook", "Notebook a punto de despegar", "Te empuja 12 m hacia adelante", "", "computador", "util"),
            I("lucas", "Lucas", "Plata suelta. Va a la billetera", "", 1, "moneda", "plata"),
            I("cura_peste", "Tratamiento", "Cura la peste. La doctora lo anuncia por parlante", "", 3, "aguja", "servicio"),

            // de los encuentros
            I("vasito_cheddar", "Vasito de cheddar", "La próxima comida cura 40% más", "No es la piscina. Nunca más va a ser la piscina", 2, "vaso", "comida"),
            I("cajita_feliz", "Cajita feliz de bloques", "+10 de vida y trae un juguete", "No es pa niños, es pa Beals", 4, "caja", "comida"),
            I("empanada", "Empanada", "+20 de vida. Si se la tiras a un quiltro, es tuyo 40 s", "Cómprala antes de que la vea Bils", 3, "pan", "comida"),
            I("siete_carnes", "Burga de 7 carnes y 5 tocinos", "+80 de vida y no puedes ni caminar. Con amigos, +30 a cada uno", "Solo es una hazaña. Con amigos es una comida", 11, "pan", "comida"),
            I("balde_champions", "Balde Champions", "+8 de vida por presa con un amigo al lado. Solo, +4", "Comer KFC solo es lo más triste que hay", 9, "vaso", "comida", 8),
            I("picante", "La picante moderada", "+15 de vida y corres 8 s. Toma algo antes de 12 s", "Pica, pero no se va en volá. A veces sí", 4, "papas", "comida"),
            I("combo_499", "Combo de las 4:99", "+35 de vida, +20 de pila. Gratis entre 4:57 y 5:00", "Cierran a las cinco. Corre", 5, "pan", "comida"),
            I("pizza", "Pizza de bordes quemados", "+10 de vida, −8 de curadera por pedazo. Alguno sale quemado", "Nadie cuida el horno. Suerte", 5, "caja", "comida", 4),
            I("miguelayo", "Miguelayo", "Mucha vida, mayo en la cara, otra burga u oro. Al azar", "¿Qué es un miguelayo?", 6, "pan", "comida"),
            I("torta", "Torta topada", "+12 de vida por corte para todos los que estén al lado", "Hay que llevarla con cuidado. Y lejos de Valde", 8, "caja", "comida", 4),
            I("trencito", "Trencito chico", "+12 de vida de a poco, para ti y el de al lado", "¿Qué es un trencito chico? Una barra de chocolate, wn", 1, "caja", "comida"),
            I("tequila", "Tequila (que puede o no ser de chocolate)", "+30 de curadera y un grito que aturde. O era de chocolate", "No se sabe hasta que se abre", 6, "botella", "trago"),
            I("pipeno", "Bidón de pipeño", "+15 de curadera por trago. Con un helado encima, ¡terremoto!", "Con helado de piña es otra cosa. Es un temblor", 3, "botella", "trago", 4),
            I("fanta", "Cantidad sideral de fanta", "+40 de pila. Con una chela encima, fanschop", "Comprar una fanta PLS", 2, "lata", "bebida", 3),
            I("chicles", "Chicles para todo el año", "60 s sin olor: ni la mota ni el alcotest te pillan tan fácil", "Revisa que no sean los que ya masticó Tala", 1, "caja", "util", 4),
            I("perfume", "Perfume pa la shorty", "Encanta 5 s a la mina de al lado y te quita el olor", "Lo andaba buscando el micrero", 3, "frasco", "util", 3),
            I("bolsa_waja", "Bolsa pa la waja", "Se usa sola: te vas de waja y no te caes", "Duerme afuera, pero con bolsa", 1, "papel", "util"),
            I("velas", "Velas, no linternas", "25 s de luz donde las comunes no entran", "Más romántico. Y no gasta batería", 3, "frasco", "util", 3),
            I("mota", "Mota", "40 s volado: te ven menos y la comida cura 60% más. Los pacos la huelen", "Puede ser orégano", 4, "papel", "util"),
            I("oregano", "Orégano", "La próxima comida cura +8", "Pablo lo agradece", 0, "papel", "util"),
            I("bolsa_llena", "Bolsa llena", "Se lanza: todas arrancan", "No la abras. Tírala lejos", 0, "trapo", "lanzable"),

            // de la ola 2 (los hace ModuloExtras; el trombón, ModuloDespertar)
            I("nueve_regla", "El nueve: pon una regla", "Pone una regla a 15 m por 20 s. El que la rompe, toma", "Regla es regla. Tú también", 2, "papel", "util", 1, 0, true),
            I("vote_kick", "Botón de vote kick", "Apunta a una y que vote el grupo: si gana el sí, se va lejos", "Si pierdes, el expulsado eres tú", 4, "papel", "util", 1, 0, true),
            I("pasador", "Pasador de diapositivas", "Corta el ataque de la que apuntes", "Siguiente. No, la otra. Siguiente", 3, "bocina", "util", 3, 0, true),
            I("chaqueta_puerto", "Chaqueta de operador portuario", "90 s: los pacos te dejan pasar y paras a las comunes. Brillas entero", "Todos creen que estás trabajando", 3, "trapo", "util", 1, 0, true),
            I("paraguas", "Paraguas del enlace estelar", "Abierto en la mano no te mojan, caes suave y aguanta un golpe", "No es para la lluvia, es para el internet. Y para El Regador", 3, "cono", "util", 1, 0, true),
            I("caja_polera", "Caja con polera al azar", "Una polera con ventaja para toda la noche", "Te toca la que te toca", 3, "caja", "util"),
            I("paleta", "Paleta de pádel", "En la mano, tu empujón llega más lejos y devuelves lo que tiren", "Resulta que se jugaba con esto", 3, "cono", "util", 6, 0, true),
            I("nerf_agua", "La nerf de agua de Abdo", "Moja y pone lenta. Cárgala con agua, chela o piscola de la otra mano", "Con chela despierta dormidos", 3, "linterna", "util", 5, 0, true),
            I("siete_canciones", "Las 7 canciones de Prato", "Pila llena y −4 de sueño a todos los de al lado", "Siete buenas y ni una más", 2, "cable", "util", 7, 4, true),
            I("cartilla_mufa", "Cartilla mufada", "La que apuntes falla sus próximos ataques", "Dile que esta no falla nunca", 2, "papel", "util", 2, 0, true),
            I("chocolate_dubai", "Chocolate de Dubái (sin buscarlo)", "+25 de vida, o vale por cualquier favor", "Nadie sabe qué es, pero todos dicen que sí", 4, "caja", "comida"),
            I("trombon", "El trombón de Pepo en octavo", "Mantén y suelta a tiempo: despierta a los que estén a 8 m", "Despierta a medio barrio", 4, "bocina", "util", 3, 0, true),
            I("tubo_carton", "Tubo de cartón fosforescente", "En la mano, tu empujón aturde", "Unlimited power. Por cinco golpes", 1, "linterna", "util", 5),
            I("malvavisco", "Malvavisco dorado", "+15 de vida, −8 de curadera", "En su punto", 1, "pan", "comida"),

            // de una misión o un encargo: se llevan, no se usan
            I("encargo", "Encargo", "No es tuyo. Llévalo antes de que se cansen de esperar", "", 0, "caja", "clave"),
            I("chancla", "Una chancla", "Se lanza: 12 m, 15 de daño, y vuelve sola", "Es de La Vieja del Pepo. Si la anda buscando, devuélvesela", 0, "trapo", "lanzable"),
            I("zapato", "Un zapato", "Es de El Wajeado. Está tirado cerca de la pista", "", 0, "trapo", "clave"),
            I("bandeja", "La bandeja", "Llévala a la mesa sin que se caiga", "", 0, "caja", "clave"),
            I("pisco", "El pisco de la promo", "A la caja antes de que baje la cortina", "", 0, "botella", "clave"),
            I("vasos", "Los vasos de la promo", "A la caja antes de que baje la cortina", "", 0, "vaso", "clave"),

            // de las quests (ModuloQuests): van en el bolsillo de la quest; si alguien los recoge a mano, igual cuentan
            I("tulita", "La Tulita de Tala", "Para la quest: se prende con fuego y la pipa de Pedro", "Mucho más poderosa. Según el de la mano", 0, "papel", "clave"),
            I("encendedor", "Encendedor", "Para la quest de la Tulita: es el fuego", "Es del cuñado de alguien", 0, "petardo", "clave"),
            I("pipa", "La pipa de Pedro", "Para la quest de la Tulita. No pregunten", "Tengo un contacto", 0, "cable", "clave"),
        };

        static readonly Dictionary<string, ItemInfo> porId = Indexar();
        static readonly Dictionary<string, string> alias = new Dictionary<string, string>
        {
            { "bigmac", "hamburguesa" }, { "italiano", "completo" }, { "queso_frio", "pan_con_queso" }, { "queso", "pan_con_queso" }, { "parche", "curita" }, { "pilas", "cargador" }, { "piscola_70_30", "piscola" },
            { "cerveza", "chela" }, { "pano_de_cocina", "pano" }, { "linterna", "linterna_buena" }, { "bolsa_de_hielo", "hielo" }, { "papas_chicas", "papas" }, { "pan", "pan_con_queso" }, { "dona", "donuts" }
        };

        static ItemInfo I(string id, string nombre, string efecto, string talla, int precio, string icono, string tipo, int usos = 1, int sueno = 0, bool botado = false) { return new ItemInfo { Id = id, Nombre = nombre, Efecto = efecto, Descripcion = talla, Precio = precio, Icono = icono, Tipo = tipo, Usos = usos, Sueno = sueno, Botado = botado }; }
        static ItemInfo De(string quien, string id, string nombre, string efecto, string talla, string icono, string tipo, int usos = 1, int sueno = 0) { ItemInfo i = I(id, nombre, efecto, talla, 3, icono, tipo, usos, sueno); i.DeQuien = quien; return i; }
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
        internal static bool Algo(string q, params string[] partes) { foreach (string p in partes) if (q.Contains(p)) return true; return false; }
    }
}
