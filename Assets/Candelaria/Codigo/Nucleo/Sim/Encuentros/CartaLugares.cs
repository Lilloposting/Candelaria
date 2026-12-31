using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Qué vende cada lugar (o personaje) y a cuánto. Función pura del lugar, la semilla de la noche y la hora: la sala y la pantalla calculan lo mismo.
    /// Cómo es cada item está en CatalogoItems. La tienda muestra 12 como mucho.
    /// </summary>
    public static class CartaLugares
    {
        static readonly string[] Cerrado = new string[0], Copete = { "chela", "six_pack", "piscola", "promo", "tropical_gin", "tequila", "pipeno", "fanta", "ron", "hielo", "nueve_regla", "cartilla_mufa" },
            Mc = { "hamburguesa", "turbo_tasty", "papas", "vasito_cheddar", "cajita_feliz", "cafe", "agua", "helado" }, Trapenses = { "completo", "empanada", "aceite_oliva", "cafe", "monster", "chicles", "hielo", "cargador", "agua" }, Pronto = { "completo", "donuts", "cafe", "monster", "bolsa_waja", "aceite_oliva", "cargador", "agua" },
            Dehesa = { "completo", "empanada", "aceite_oliva", "cafe", "monster", "agua" }, Petro = { "hielo", "fanta", "monster", "bolsa_waja", "chicles", "aceite_oliva", "linterna_buena", "siete_canciones", "agua" }, Shell = { "cargador", "aceite_oliva", "monster", "linterna_buena", "bocina", "siete_canciones", "agua" }, Upa = { "donuts", "cargador", "aceite_oliva", "monster", "petardo", "vote_kick", "agua" },
            Streat = { "siete_carnes", "hamburguesa", "papas", "chela", "bebida" }, Kfc = { "balde_champions", "picante", "papas", "bebida", "agua" }, Burger = { "combo_499", "hamburguesa", "papas", "bebida" }, Brunapoli = { "pizza", "chela", "bebida", "agua" }, Fletch = { "hamburguesa", "papas", "chela", "piscola", "agua" }, Flannerys = { "chela", "piscola", "tequila", "papas", "nueve_regla", "cartilla_mufa", "agua" },
            Farmacia = { "cura_peste", "suero", "perfume", "chicles", "curita", "antibiotico", "agua" }, Portal = { "trencito", "cono", "bocina", "cargador", "helado", "paleta", "pasador", "caja_polera" }, Vivo = { "trencito", "perfume", "cargador", "bocina", "helado", "vote_kick", "pasador", "caja_polera", "chocolate_dubai" }, Paseo = { "torta", "trencito", "cafe", "helado", "paraguas", "chocolate_dubai" },
            Jumbo = { "trencito", "velas", "pipeno", "fanta", "hielo", "petardo", "parlante", "pano", "cargador", "chaqueta_puerto", "paraguas", "chocolate_dubai" }, Lider = { "trencito", "velas", "pipeno", "fanta", "hielo", "petardo", "parlante", "pano", "cargador", "chaqueta_puerto", "paraguas", "nerf_agua" }, PieAndino = { "trencito", "velas", "pipeno", "fanta", "hielo", "petardo", "parlante", "pano", "cargador", "nerf_agua" },
            Tia = { "completo", "miguelayo", "papas", "bebida", "cafe" }, Heladero = { "helado", "agua" },
            // los que no tienen carta propia, según qué son
            Bar = { "piscola", "chela", "agua", "hielo", "papas" }, Deporte = { "agua", "bebida", "monster", "curita", "pan_con_queso", "paleta" }, Almacen = { "agua", "chela", "monster", "helado", "donuts", "pano", "petardo", "bocina", "cargador", "linterna_buena", "parlante" }, Comida = { "completo", "papas", "bebida", "agua", "helado" };

        /// <summary>El Burger King es el único que cierra: a las 5. Tres minutos antes regala el combo.</summary>
        public const float CierraBurger = 5f, ComboGratis = 4f + 57f / 60f;
        public static readonly string[] Bencineras = { "copec_dehesa", "copec_trapenses", "copec_pronto", "la_petro", "shell_trapenses", "shell_pie_andino" };

        static string[] Lista(string id, IMundo mundo, float hora)
        {
            switch (id)
            {
                case "liquidos": case "botilleria": return Copete; case "mcdonalds": case "mcdo": return Mc;
                case "copec_trapenses": return Trapenses; case "copec_pronto": return Pronto; case "copec_dehesa": return Dehesa; case "la_petro": return Petro; case "shell_trapenses": return Shell; case "shell_pie_andino": return Upa;
                case "streat": return Streat; case "wendys": return Kfc; case "burger_king": return hora >= CierraBurger ? Cerrado : Burger; case "brunapoli": return Brunapoli; case "uncle_fletch": return Fletch; case "flannerys": return Flannerys;
                case "jumbo_portal": return Jumbo; case "lider": return Lider; case "pie_andino_mall": return PieAndino; case "portal": return Portal; case "vivo": return Vivo; case "paseo_trapenses": return Paseo;
                case "tia_completo": case "carrito_tia": return Tia; case "heladero": return Heladero; case "teclados": case "borderio": return Cerrado;
            }
            Lugar l = mundo != null ? mundo.BuscarLugar(id) : null; if (l == null) return Cerrado;
            if (l.Hace("farmacia") || l.Tipo == "salud") return Farmacia; if (l.Tipo == "bencinera") return Dehesa; if (l.Tipo == "bar" || l.Tipo == "disco") return Bar; if (l.Tipo == "deporte") return Deporte; if (l.Tipo == "tienda" || l.Tipo == "mall") return Almacen; return Comida;
        }
        /// <summary>La carta de un lugar del mapa o de un personaje que vende (Evento.Tienda trae el id en Txt). Vacía si está cerrado o no vende.</summary>
        public static List<Oferta> Ofertas(string lugar, IMundo mundo, int semilla, float hora)
        {
            string[] l = Lista(lugar, mundo, hora); List<Oferta> r = new List<Oferta>(l.Length); foreach (string s in l) { ItemInfo i = CatalogoItems.Buscar(s); r.Add(new Oferta { Item = i, Precio = Precio(lugar, i, mundo, semilla, hora) }); } return r;
        }
        static int Precio(string lugar, ItemInfo i, IMundo mundo, int semilla, float hora)
        {
            if (i.Id == "aceite_oliva") { Lugar l = mundo != null ? mundo.BuscarLugar(lugar) : null; return PrecioAceite(semilla, hora, l != null ? l.Indice : 0); } return i.Id == "combo_499" && hora >= ComboGratis && hora < CierraBurger ? 0 : i.Precio;
        }
        /// <summary>La pizarra del aceite: cambia cada 91 s reales, y a veces amanece con −32%.</summary>
        public static int PrecioAceite(int semilla, float hora, int lugar)
        { int tramo = (int)Math.Floor((hora - 4.1167f) / 0.4f); Azar a = new Azar(semilla ^ lugar * 7919 ^ tramo * 104729); int p = 3 + a.Entre(0, 6); return a.Prob(0.10f) ? Math.Max(2, (int)Math.Round(p * 0.68f)) : p; }
    }
}
