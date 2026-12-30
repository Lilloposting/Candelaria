namespace Cande
{
    /// <summary>Ficha de un item de la ola 2. Tiene los mismos campos que ItemInfo del catálogo de lugares, para copiarla tal cual.</summary>
    public sealed class ItemOla2
    {
        public string Id = "", Nombre = "", Descripcion = "", Icono = "", Tipo = "", Donde = ""; public int Precio, Usos = 1;
        /// <summary>Cabe en un bolsillo (va en Cosas.Chicas).</summary>
        public bool Chico;
        /// <summary>Puede aparecer botado en el camino.</summary>
        public bool Botado;
    }

    /// <summary>Los items nuevos. Donde = ids de lugares que los venden, separados por coma. Icono: forma que ya sabe dibujar la interfaz.</summary>
    public static class ItemsOla2
    {
        public static readonly ItemOla2[] Todos =
        {
            I("nueve_regla", "El nueve: pon una regla", "Regla es regla. Tú también", 2, "papel", "util", 1, true, true, "flannerys,liquidos,botilleria"),
            I("vote_kick", "Botón de vote kick", "Apunta a una y que vote el grupo. Si pierdes, el expulsado eres tú", 4, "papel", "util", 1, true, true, "shell_pie_andino,vivo"),
            I("pasador", "Pasador de diapositivas", "Siguiente. No, la otra. Siguiente", 3, "bocina", "util", 3, true, true, "portal,vivo"),
            I("chaqueta_puerto", "Chaqueta de operador portuario", "Todos creen que estás trabajando. Brillas entero", 3, "trapo", "util", 1, false, true, "jumbo_portal,lider"),
            I("paraguas", "Paraguas del enlace estelar", "No es para la lluvia, es para el internet. Y para El Regador", 3, "cono", "util", 1, false, true, "jumbo_portal,lider,paseo_trapenses"),
            I("caja_polera", "Caja con polera al azar", "Te toca la que te toca", 3, "caja", "util", 1, false, false, "portal,vivo,jumbo_portal"),
            I("paleta", "Paleta de pádel", "Resulta que se jugaba con esto. Seis golpes", 3, "cono", "util", 6, false, true, "portal,sportlife,padel"),
            I("nerf_agua", "La nerf de agua de Abdo", "Se carga con lo que tengas en la otra mano: agua, chela o piscola", 3, "linterna", "util", 5, false, true, "pie_andino_mall,lider"),
            I("siete_canciones", "Las 7 canciones de Prato", "Siete buenas y ni una más", 2, "cable", "util", 7, true, true, "la_petro,shell_trapenses"),
            I("cartilla_mufa", "Cartilla mufada", "Dile a alguien que esta no falla nunca", 2, "papel", "util", 2, true, true, "liquidos,botilleria,flannerys"),
            I("chocolate_dubai", "Chocolate de Dubái (sin buscarlo)", "Nadie sabe qué es, pero todos dicen que sí. Vale por cualquier favor", 4, "caja", "comida", 1, true, false, "vivo,paseo_trapenses,jumbo_portal"),
            I("trombon", "El trombón de Pepo en octavo", "Mantén y suelta a tiempo: despierta a medio barrio", 4, "bocina", "util", 3, false, true, ""),
            I("tubo_carton", "Tubo de cartón fosforescente", "Unlimited power. Por cinco golpes", 1, "linterna", "util", 5, false, false, ""),
            I("malvavisco", "Malvavisco dorado", "+15 de vida y −8 de curadera", 1, "pan", "comida", 1, true, false, ""),
            I("encargo", "Encargo", "No es tuyo. Llévalo antes de que se cansen de esperar", 0, "caja", "util", 1, false, false, "")
        };
        static ItemOla2 I(string id, string nombre, string desc, int precio, string icono, string tipo, int usos, bool chico, bool botado, string donde) { return new ItemOla2 { Id = id, Nombre = nombre, Descripcion = desc, Precio = precio, Icono = icono, Tipo = tipo, Usos = usos, Chico = chico, Botado = botado, Donde = donde }; }
        public static ItemOla2 Buscar(string id) { foreach (ItemOla2 i in Todos) if (i.Id == id) return i; return null; }
    }
}
