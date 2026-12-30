using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Un item de la carta, con los textos y números finales de ENCUENTROS.md (parte 5).</summary>
    public sealed class ItemCarta
    {
        public string Id = "", Nombre = "", Descripcion = "", Icono = "", Matiz = "", Tipo = ""; public int Precio, Usos = 1;
        /// <summary>Solo en los nuevos: con qué forma de ItemInfo.Icono se dibuja en la mano y en el suelo.</summary>
        public string Forma = "";
        /// <summary>No estaba en el CatalogoItems de lugares: hay que agregarlo al final. Su efecto lo hace ModuloEncuentros.</summary>
        public bool Nuevo;
    }
    public struct LineaCarta { public ItemCarta Item; public int Precio; }

    /// <summary>
    /// Qué vende cada lugar y a cuánto. Función pura del lugar, la semilla y la hora: la sala y la pantalla calculan lo mismo.
    /// La sala pone Semilla y Hora en cada tick; el cliente tiene que ponerlas desde EstadoRun antes de abrir la tienda.
    /// </summary>
    public static class CartaLugares
    {
        public static int Semilla; public static float Hora = Reglas.HoraInicio;

        static ItemCarta I(string id, string nombre, int precio, string tipo, string icono, string matiz, string desc, int usos = 1, bool nuevo = false) { return new ItemCarta { Id = id, Nombre = nombre, Precio = precio, Tipo = tipo, Icono = icono, Matiz = matiz, Descripcion = desc, Usos = usos, Nuevo = nuevo }; }
        static ItemCarta N(string id, string nombre, int precio, string tipo, string icono, string matiz, string forma, string desc, int usos = 1) { ItemCarta i = I(id, nombre, precio, tipo, icono, matiz, desc, usos, true); i.Forma = forma; return i; }
        /// <summary>Los 36 de la carta más oregano y bolsa_llena. Los Nuevo van al final de CatalogoItems.Todos en este mismo orden.</summary>
        public static readonly ItemCarta[] Items =
        {
            // comida
            I("completo", "Completo", 4, "comida", "completo", "", "El bajón oficial. No lo dejes solo cerca de Beals"), I("hamburguesa", "Hamburguesa", 5, "comida", "hamburguesa", "", "Bigmac porfavor. Lo de siempre"), I("papas", "Papas", 2, "comida", "papas", "", "Se comparten. Es la ley"),
            I("turbo_tasty", "Turbo Tasty", 7, "comida", "hamburguesa", "salsa naranja", "Vegetales no, más salsa sí. Quedas turbo pesado"), N("vasito_cheddar", "Vasito de cheddar", 2, "comida", "cafe", "amarillo", "vaso", "No es la piscina. Nunca más va a ser la piscina"), I("piscina_cheddar", "Piscina de cheddar", 6, "lanzable", "caja", "dorada", "Ya no existe. Esta tampoco"),
            N("cajita_feliz", "Cajita feliz de bloques", 4, "comida", "caja", "roja", "caja", "Trae juguete. No es pa niños, es pa Beals"), N("empanada", "Empanada", 3, "comida", "empanada", "", "pan", "Cómprala antes de que la vea Bils"), N("siete_carnes", "Burga de 7 carnes y 5 tocinos", 11, "comida", "hamburguesa", "alta", "pan", "Solo es una hazaña. Con amigos es una comida"),
            N("balde_champions", "Balde Champions", 9, "comida", "caja", "a rayas", "vaso", "Comer KFC solo es lo más triste que hay", 8), N("picante", "La picante moderada", 4, "comida", "papas", "con llama", "papas", "Pica, pero no se va en volá. A veces sí"), N("combo_499", "Combo de las 4:99", 5, "comida", "hamburguesa", "con reloj", "pan", "Cierran a las cinco. Corre"),
            N("pizza", "Pizza de bordes quemados", 5, "comida", "torta", "roja", "caja", "Nadie cuida el horno. Suerte", 4), N("miguelayo", "Miguelayo", 6, "comida", "completo", "dorado", "pan", "¿Qué es un miguelayo?"), N("torta", "Torta topada", 8, "comida", "torta", "", "caja", "Hay que llevarla con cuidado. Y lejos de Valde", 4), N("trencito", "Trencito chico", 1, "comida", "barrita", "", "caja", "¿Qué es un trencito chico? Una barra de chocolate, wn"),
            // copete y para seguir
            I("chela", "Chela", 2, "trago", "chela", "", "1 chela, 1 km"), I("six_pack", "Six pack", 8, "trago", "chela", "caja", "Alcanza pa todos si no viene Tala"), I("piscola", "Piscola", 3, "trago", "piscola", "", "Setenta treinta. Setenta de pisco"), I("promo", "La promo con hielo y bebida", 7, "trago", "piscola", "botella", "¿Te alcanza pa la promo? Pa media sí"),
            I("tropical_gin", "Tropical Gin al tiempo", 3, "trago", "piscola", "rosada", "El trago oficial de Beals"), N("tequila", "Tequila (que puede o no ser de chocolate)", 6, "trago", "agua", "dorada", "botella", "No se sabe hasta que se abre"), N("pipeno", "Bidón de pipeño", 3, "trago", "agua", "blanca", "botella", "Con helado de piña es otra cosa. Es un temblor", 4), N("fanta", "Cantidad sideral de fanta", 2, "bebida", "bebida", "naranja", "botella", "Comprar una fanta PLS", 3),
            // para despertar y salvarse
            I("agua", "Agüita", 1, "bebida", "agua", "", "La opción triste. Y la inteligente"), I("cafe", "Café sin azúcar, con 2 de amargor", 2, "bebida", "cafe", "", "Despierta. No mejora el ánimo"), I("monster", "Monster", 3, "bebida", "monster", "", "Mango loco, como Ian llegando a Europa"), I("suero", "Suero pa la caña", 5, "salud", "antibiotico", "azul", "Manito de electrolitos, porfavor"),
            N("chicles", "Chicles para todo el año", 1, "util", "caja", "verde", "caja", "Revisa que no sean los que ya masticó Tala", 4), N("perfume", "Perfume pa la shorty", 3, "util", "antibiotico", "rosado", "frasco", "Lo andaba buscando el micrero", 3), N("bolsa_waja", "Bolsa pa la waja", 1, "util", "caja", "blanca", "papel", "Duerme afuera, pero con bolsa"),
            // para el camino
            I("hielo", "Bolsa de hielo", 2, "lanzable", "hielo", "", "Todos piden. Nadie lleva"), I("donuts", "Caja de donuts", 3, "lanzable", "donuts", "", "Esa caja ya estaba abierta"), I("aceite_oliva", "Aceite de oliva", 5, "lanzable", "agua", "verde", "Está pa arbitrar. Buy high, sell low"), N("velas", "Velas, no linternas", 3, "util", "vela", "", "frasco", "Más romántico. Y no gasta batería", 3), N("mota", "Mota", 1, "util", "mota", "verde, con humo", "papel", "Puede ser orégano"),
            N("oregano", "Orégano", 0, "util", "mota", "seco", "papel", "Pablo lo agradece"), N("bolsa_llena", "Bolsa llena", 0, "lanzable", "caja", "blanca, con manchas", "trapo", "No la abras. Tírala lejos")
        };
        /// <summary>Precio de los que se venden en alguna parte y no tienen ficha en la carta (siguen igual que en CatalogoItems).</summary>
        static readonly ItemCarta[] Otros = { I("bebida", "Bebida", 1, "bebida", "bebida", "", ""), I("ron", "Ron", 2, "trago", "piscola", "", ""), I("helado", "Helado", 1, "comida", "helado", "", ""), I("cargador", "Cargador", 2, "util", "cargador", "", ""), I("linterna_buena", "Linterna buena", 3, "util", "linterna_buena", "", ""), I("bocina", "Bocina", 2, "util", "bocina", "", ""), I("petardo", "Petardo", 1, "lanzable", "petardo", "", "", 2), I("cura_peste", "Tratamiento", 3, "servicio", "antibiotico", "", ""), I("curita", "Curita", 1, "salud", "curita", "", ""), I("antibiotico", "Antibiótico", 3, "salud", "antibiotico", "", ""), I("parlante", "Parlante", 4, "lanzable", "parlante", "", ""), I("pano", "Paño de cocina", 1, "util", "pano", "", "", 2), I("cono", "Cono", 2, "util", "cono", "", "") };
        static readonly Dictionary<string, ItemCarta> porId = Indexar();
        static Dictionary<string, ItemCarta> Indexar() { Dictionary<string, ItemCarta> d = new Dictionary<string, ItemCarta>(); foreach (ItemCarta i in Otros) d[i.Id] = i; foreach (ItemCarta i in Items) d[i.Id] = i; return d; }
        public static ItemCarta Buscar(string id) { ItemCarta i; return id != null && porId.TryGetValue(id, out i) ? i : null; }

        static readonly string[] Copete = { "chela", "six_pack", "piscola", "promo", "tropical_gin", "tequila", "pipeno", "fanta", "ron", "hielo" }, Super = { "trencito", "velas", "pipeno", "fanta", "hielo", "petardo", "parlante", "pano", "cargador" }, Cerrado = new string[0];
        /// <summary>Los que atienden las 24 horas menos el Burger King, que cierra a las 5.</summary>
        public const float CierraBurger = 5f, ComboGratis = 4f + 57f / 60f;
        static string[] Lista(string id)
        {
            switch (id)
            {
                case "liquidos": case "botilleria": return Copete;
                case "mcdonalds": return Mc; case "copec_trapenses": return Trapenses; case "copec_pronto": return Pronto; case "copec_dehesa": return Dehesa; case "la_petro": return Petro; case "shell_trapenses": return Shell; case "shell_pie_andino": return Upa;
                case "streat": return Streat; case "wendys": return Kfc; case "burger_king": return Hora >= CierraBurger ? Cerrado : Burger; case "brunapoli": return Brunapoli; case "uncle_fletch": return Fletch; case "flannerys": return Flannerys; case "farmacia": return Farmacia;
                case "jumbo_portal": case "lider": case "pie_andino_mall": return Super; case "portal": return Portal; case "vivo": return Vivo; case "paseo_trapenses": return Paseo; case "tia_completo": return Tia; case "heladero": return Heladero; case "teclados": case "borderio": return Cerrado;
            }
            return null;
        }
        static readonly string[] Mc = { "hamburguesa", "turbo_tasty", "papas", "vasito_cheddar", "cajita_feliz", "cafe", "agua", "helado" }, Trapenses = { "completo", "empanada", "aceite_oliva", "cafe", "monster", "chicles", "hielo", "cargador", "agua" }, Pronto = { "completo", "donuts", "cafe", "monster", "bolsa_waja", "aceite_oliva", "cargador", "agua" },
            Dehesa = { "completo", "empanada", "aceite_oliva", "cafe", "monster", "agua" }, Petro = { "hielo", "fanta", "monster", "bolsa_waja", "chicles", "aceite_oliva", "linterna_buena", "agua" }, Shell = { "cargador", "aceite_oliva", "monster", "linterna_buena", "bocina", "agua" }, Upa = { "donuts", "cargador", "aceite_oliva", "monster", "petardo", "agua" },
            Streat = { "siete_carnes", "hamburguesa", "papas", "chela", "bebida" }, Kfc = { "balde_champions", "picante", "papas", "bebida", "agua" }, Burger = { "combo_499", "hamburguesa", "papas", "bebida" }, Brunapoli = { "pizza", "chela", "bebida", "agua" }, Fletch = { "hamburguesa", "papas", "chela", "piscola", "agua" }, Flannerys = { "chela", "piscola", "tequila", "papas", "agua" },
            Farmacia = { "cura_peste", "suero", "perfume", "chicles", "curita", "antibiotico", "agua" }, Portal = { "trencito", "cono", "bocina", "cargador", "helado" }, Vivo = { "trencito", "perfume", "cargador", "bocina", "helado" }, Paseo = { "torta", "trencito", "cafe", "helado" }, Tia = { "completo", "miguelayo", "papas", "bebida", "cafe" }, Heladero = { "helado", "agua" };

        /// <summary>La carta de un lugar (o de un personaje que vende). null = no está en la tabla, usar la lista de siempre; vacía = cerrado.</summary>
        public static List<LineaCarta> Ofertas(string lugar, IMundo mundo)
        {
            string[] l = Lista(lugar); if (l == null) return null; List<LineaCarta> r = new List<LineaCarta>(l.Length); foreach (string s in l) { ItemCarta i = porId[s]; r.Add(new LineaCarta { Item = i, Precio = PrecioEn(lugar, i, mundo) }); } return r;
        }
        static int PrecioEn(string lugar, ItemCarta i, IMundo mundo)
        {
            if (i.Id == "aceite_oliva") { Lugar l = mundo != null ? mundo.BuscarLugar(lugar) : null; return PrecioAceite(Semilla, Hora, l != null ? l.Indice : 0); } if (i.Id == "combo_499" && Hora >= ComboGratis && Hora < CierraBurger) return 0; return i.Precio;
        }
        /// <summary>La pizarra del aceite: cambia cada 91 s reales, y a veces amanece con −32%.</summary>
        public static int PrecioAceite(int semilla, float hora, int lugar)
        { int tramo = (int)Math.Floor((hora - 4.1167f) / 0.4f); Azar a = new Azar(semilla ^ lugar * 7919 ^ tramo * 104729); int p = 3 + a.Entre(0, 6); return a.Prob(0.10f) ? Math.Max(2, (int)Math.Round(p * 0.68f)) : p; }
        public static readonly string[] Bencineras = { "copec_dehesa", "copec_trapenses", "copec_pronto", "la_petro", "shell_trapenses", "shell_pie_andino" };
    }

    /// <summary>El curado genérico de rondas, fiestas y carreras. No está en personajes.json: agregarlo al final del catálogo, igual en la sala y en el cliente (los índices viajan por la red).</summary>
    public static class FichasEncuentros
    {
        public static void Completar(Catalogo c)
        {
            if (c.Npc("colado") != null) return;
            c.Agregar(new FichaNpc { Id = "colado", Nombre = "El Colado", Clase = "ambiente", Titulo = "yo venía con otro grupo", ColorPelaje = "#a9886a", ColorSecundario = "#7fb3a6", Accesorio = "vaso plástico y una pulsera de otra fiesta", Vida = 60f, Velocidad = 3.6f, Vision = 12f, Dano = 0f, Probabilidad = 0f, Descripcion = "El que está en todas y no conoce a nadie.", Frases = new List<string> { "¿Tú conocí al dueño?", "Yo venía con otro grupo", "¿Queda hielo?", "¡Uuuuh!", "Esto en mi época era distinto" } });
        }
    }
}
