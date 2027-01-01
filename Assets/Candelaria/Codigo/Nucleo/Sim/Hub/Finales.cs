using System.Collections.Generic;

namespace Cande
{
    public enum TipoFinal : byte { Malo = 0, Regular = 1, Bueno = 2, Especial = 3 }

    /// <summary>Una fila de la tabla de finales de FINALES.md.</summary>
    public sealed class FichaFinal
    {
        public int Indice; public string Id = "", Titulo = "", Recuerdo = "", Pista = ""; public TipoFinal Tipo; public int Puntos;
        /// <summary>Hay que llegar lejos o en Uber: vale 3 puntos y deja mejor recuerdo.</summary>
        public bool Dificil;
        public bool Bueno { get { return Tipo == TipoFinal.Bueno; } }
    }

    /// <summary>Un recuerdo: lo que te llevas la primera vez que consigues su final. Usos: 0 = siempre puesto; si no, cuántas veces sirve por noche. Boton = se usa a mano (mensaje "recuerdo" sin texto durante la noche).</summary>
    public sealed class FichaRecuerdo { public int Indice, Usos; public string Id = "", Nombre = "", Que = "", Final = ""; public bool Boton; }

    /// <summary>Todos los finales. La sala, el muro de fotos, el amanecer y el perfil usan esta misma tabla.</summary>
    public static class Finales
    {
        static FichaFinal F(string id, string titulo, TipoFinal t, string recuerdo, string pista, bool dificil = false)
        { return new FichaFinal { Id = id, Titulo = titulo, Tipo = t, Recuerdo = recuerdo, Pista = pista, Dificil = dificil, Puntos = t == TipoFinal.Bueno ? dificil ? 3 : 2 : t == TipoFinal.Regular ? 1 : 0 }; }
        public static readonly FichaFinal[] Todos =
        {
            F("mi_casa", "Me fui a mi casa", TipoFinal.Bueno, "crocs", "Tu cama. La tuya. Con tus llaves."),
            F("mi_casa_lejos", "Llegué en Uber", TipoFinal.Bueno, "cinco_estrellas", "Si vives donde el diablo perdió el poncho, alguien tiene que manejar.", true),
            F("casabdo", "Todos donde Abdo", TipoFinal.Bueno, "almohada", "Cordialmente invitados. Hay gente hasta en la tina."),
            F("playa_de_aro", "Todos en Playa de Aro", TipoFinal.Bueno, "pano_lillo", "Los zapatos en la entrada, porfa.", true),
            F("mayonesa", "La casa de la mayonesa", TipoFinal.Bueno, "mayonesa", "No abras el refri. Ábrelo.", true),
            F("donde_pepo", "Donde el Pepo", TipoFinal.Bueno, "torta_vasca", "En la encuesta va a votar Pepo. Anda igual."),
            F("donde_un_amigo", "Pijamada", TipoFinal.Bueno, "toalla", "La casa de cualquier otro también tiene sillón."),
            F("todos_juntos", "No quedó nadie afuera", TipoFinal.Bueno, "llave_repuesto", "Cuatro o más, un solo techo. Por una vez no falta 1."),
            F("donde_una_mina", "¿Dónde dormiste?", TipoFinal.Bueno, "cepillo", "Contesta el celular. Contesta bien. No mandes audio."),
            F("after", "Nos quedamos en el after", TipoFinal.Regular, "parlante", "Una más y nos vamos, dijeron. Pascal sigue ahí."),
            F("copec", "Amanecí en la Copec", TipoFinal.Malo, "completo_frio", "Hay luz, hay completos, hay una vereda tibia."),
            F("mcdo", "Cierren con él adentro", TipoFinal.Malo, "juguete", "La mesa del fondo es más cómoda de lo que parece."),
            F("banca", "Skip cutscene", TipoFinal.Malo, "banquita", "Cinco minutos sentado, dijo. Apretó skip cutscene."),
            F("calle", "En la vía pública", TipoFinal.Malo, "cono", "Cualquier parte es cama si uno se lo propone."),
            F("vieja", "Con desayuno y todo", TipoFinal.Malo, "sifilis", "Con mucho sueño, toca la puerta de la Tía Pocha."),
            F("preso", "En cana", TipoFinal.Malo, "donuts", "La caja tenía cámara."),
            F("noqueado", "Buenas noches", TipoFinal.Malo, "bistec", "No le digas eso a uno del COBS."),
            F("mapocho", "Se lo llevó el Mapocho", TipoFinal.Malo, "alitas", "El puente está a la derecha. A la derecha."),
            F("cana_mortal", "Caña mortal", TipoFinal.Malo, "lentes", "Los pajaritos ya están cantando."),
            F("mirando_el_cielo", "Mirando el cielo", TipoFinal.Regular, "foto_ovni", "Hay una plaza donde el cielo se pone verde. Pregúntale a Tala por qué."),
            F("desayuno_con_reto", "Desayuno con reto", TipoFinal.Bueno, "chancla_vieja", "Una señora en bata busca al Pepo. Camina, no corras, y llévale el pan."),
            F("auto_del_mods", "Dormí en el auto del Mods", TipoFinal.Regular, "pendrive", "Hay un auto con neón que no prende. Empújalo y no preguntes."),
            F("una_chela", "1 chela 1 km", TipoFinal.Especial, "bolsa", "Tres veces por el camino y llegar igual."),
            F("intocable", "Ni un rasguño", TipoFinal.Especial, "zapatillas", "Que nadie te bote. Nadie. Tampoco Pascal."),
            F("monje", "El viejo se va a enterar", TipoFinal.Especial, "llavero", "Su viejo tiene tres hijos iguales."),
            F("jefa", "La jefa se fue llorando", TipoFinal.Especial, "taco", "También se cae si le pegan entre todos."),
            F("tour", "Tour completo", TipoFinal.Especial, "tarjeta", "Ocho paradas y a la cama."),
            F("completo", "Los 24", TipoFinal.Especial, "corona", "Una noche buena con cada uno."),
            F("conos", "Desvío por obras", TipoFinal.Especial, "chaleco", "Uno de casco y uno en cada mano. Así, hasta la cama."),
        };
        static readonly Dictionary<string, FichaFinal> porId = Indexar();
        static Dictionary<string, FichaFinal> Indexar() { Dictionary<string, FichaFinal> d = new Dictionary<string, FichaFinal>(); for (int i = 0; i < Todos.Length; i++) { Todos[i].Indice = i; d[Todos[i].Id] = Todos[i]; } return d; }
        public static FichaFinal Buscar(string id) { FichaFinal f; return id != null && porId.TryGetValue(id, out f) ? f : null; }

        /// <summary>Una misma casa: compara por el mundo, porque "casa:x" puede traer el id de la ficha, el apodo o el id de la casa.</summary>
        static bool Es(IMundo w, CasaAmigo c, string ficha) { CasaAmigo o = w.BuscarCasa(ficha); return o != null ? o == c : string.Equals(c.Apodo, ficha, System.StringComparison.OrdinalIgnoreCase); }

        /// <summary>
        /// El final que corresponde a un Monito.Donde. Función pura: la usan la sala y la vista (amanecer, "dónde amaneció cada uno").
        /// ficha = id de quien durmió. Para "" o algo desconocido contesta calle: la posición la resuelve antes ModuloFinales.Ubicar.
        /// </summary>
        public static FichaFinal De(string donde, string ficha, IMundo w)
        {
            string t = Cosas.Tipo(donde), x = Cosas.De(donde);
            switch (t)
            {
                case "casa":
                    CasaAmigo c = w.BuscarCasa(x); if (c == null) return Buscar(x == ficha ? "mi_casa" : "donde_un_amigo");
                    if (Es(w, c, ficha)) return Buscar(c.Lejos || c.Afuera ? "mi_casa_lejos" : "mi_casa");
                    return Buscar(Es(w, c, "abdo") ? "casabdo" : Es(w, c, "lillo") ? "playa_de_aro" : Es(w, c, "tala") ? "mayonesa" : Es(w, c, "pepo") ? "donde_pepo" : "donde_un_amigo");
                case "mina": return Buscar("donde_una_mina");
                case "cielo": return Buscar("mirando_el_cielo");
                case "desayuno": return Buscar("desayuno_con_reto");
                case "auto_mods": return Buscar("auto_del_mods");
                case "after": case "vieja": case "preso": case "noqueado": case "mapocho": case "banca": return Buscar(t);
                case "lugar":
                    Lugar l = w.BuscarLugar(x); string q = l != null ? l.Tipo : x;
                    return Buscar(q == "after" || x == "after" ? "after" : q == "bencinera" ? "copec" : q == "comida" ? "mcdo" : "calle");
                default: return Buscar("calle");
            }
        }
        /// <summary>Puntos para el grupo: los de la tabla, y 3 en cualquier casa que quede lejos.</summary>
        public static int Puntos(FichaFinal f, string donde, IMundo w)
        {
            if (f == null) return 0; if (!f.Bueno || Cosas.Tipo(donde) != "casa") return f.Puntos; CasaAmigo c = w.BuscarCasa(Cosas.De(donde)); return c != null && (c.Lejos || c.Afuera) ? 3 : f.Puntos;
        }
        /// <summary>Estrellas de la noche según el promedio de puntos por persona.</summary>
        public static int Estrellas(float promedio) { return promedio >= 2.3f - 1e-4f ? 3 : promedio >= 1.7f - 1e-4f ? 2 : promedio >= 1f - 1e-4f ? 1 : 0; }
    }

    /// <summary>Lo que se guarda en el perfil y se puede llevar a otra noche, uno por persona. Los efectos están en ModuloFinales.</summary>
    public static class Recuerdos
    {
        static FichaRecuerdo R(string id, string nombre, string que, int usos = 0, bool boton = false) { return new FichaRecuerdo { Id = id, Nombre = nombre, Que = que, Usos = usos, Boton = boton }; }
        public static readonly FichaRecuerdo[] Todos =
        {
            R("crocs", "Crocs de repuesto", "No te resbalas en nada"),
            R("cinco_estrellas", "Cinco estrellas", "Un Uber gratis que llega seguro", 1),
            R("almohada", "Almohada de la Casabdo", "Partes más descansado y te cuesta más dormirte"),
            R("pano_lillo", "Paño de cocina de Lillo", "Limpia todo alrededor y te quita la curadera", 1, true),
            R("mayonesa", "Tarro de mayonesa", "Te la comes (+20 de vida) o la tiras y resbala hasta la jefa", 3, true),
            R("torta_vasca", "Pedazo de torta vasca", "Encanta 8 segundos a la enemiga más cercana", 1, true),
            R("toalla", "Toalla prestada", "Seca: ni el río ni la lluvia te afectan"),
            R("llave_repuesto", "Llave de repuesto", "La reja pide un acierto menos"),
            R("cepillo", "Cepillo de dientes", "Inmune a la primera peste", 1),
            R("parlante", "Parlante", "Pone a bailar a todos 5 segundos", 1, true),
            R("completo_frio", "Completo frío", "Partes con un completo en la mano"),
            R("juguete", "Juguete de la cajita", "Distrae a los que te vienen siguiendo", 1, true),
            R("banquita", "Banquita plegable", "Una banca portátil: descansas donde quieras", 1, true),
            R("cono", "Cono", "Aguanta los dos primeros golpes", 2),
            R("sifilis", "Sífilis", "Se te pega sola hasta que la cures en la farmacia"),
            R("donuts", "Donuts del turno", "Los pacos te dejan pasar una vez", 1),
            R("bistec", "Bistec para el ojo", "La primera vez que caes te paras solo", 1),
            R("alitas", "Alitas", "El río no te hace daño"),
            R("lentes", "Lentes de sol", "El amanecer te da sueño normal"),
            R("foto_ovni", "Foto borrosa del ovni", "Se la muestras a las de al lado y se quedan mirando el cielo 5 segundos", 1, true),
            R("chancla_vieja", "La chancla de la Vieja", "La tiras y vuelve sola: la enemiga más cercana queda viendo estrellas", 2, true),
            R("pendrive", "Pendrive sin etiqueta", "Un mod al azar: casi siempre bueno, a veces fake", 1, true),
            R("bolsa", "Bolsa de mareo", "La primera waja no te bota", 1),
            R("zapatillas", "Zapatillas nuevas", "6% más rápido hasta que te botan"),
            R("llavero", "Llavero del monje", "Partes con 2 lucas"),
            R("taco", "Taco de la jefa", "Tus tres primeros empujones pegan doble", 3),
            R("tarjeta", "Tarjeta de cliente frecuente", "Un item gratis por tienda, una vez cada una"),
            R("corona", "Corona de Candelaria", "Solo se ve linda"),
            R("chaleco", "Chaleco reflectante", "Pareces de la obra: nadie te persigue por un cono"),
        };
        static readonly Dictionary<string, FichaRecuerdo> porId = Indexar();
        static Dictionary<string, FichaRecuerdo> Indexar()
        {
            Dictionary<string, FichaRecuerdo> d = new Dictionary<string, FichaRecuerdo>(); for (int i = 0; i < Todos.Length; i++) { Todos[i].Indice = i; d[Todos[i].Id] = Todos[i]; }
            foreach (FichaFinal f in Finales.Todos) if (d.ContainsKey(f.Recuerdo)) d[f.Recuerdo].Final = f.Id; return d;
        }
        public static FichaRecuerdo Buscar(string id) { FichaRecuerdo r; return id != null && porId.TryGetValue(id, out r) ? r : null; }
    }
}
