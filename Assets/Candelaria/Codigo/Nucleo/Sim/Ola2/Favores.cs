using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Qué hay que hacer para cumplir: dar una cosa, pagar, algo rápido con la E, quedarse un rato al lado o llevar un encargo.</summary>
    public enum ComoFavor : byte { Cosa, Lucas, Gesto, Rato, Encargo }

    /// <summary>Lo que pide un personaje y lo que da a cambio.</summary>
    public sealed class Favor
    {
        /// <summary>Ficha del personaje. Pide: ids de items separados por "|" (el primero es el que se dibuja) o el nombre del gesto. Frase: cómo lo pide. Tecla: lo que se lee en la E.</summary>
        public string Npc = "", Pide = "", Frase = "", Tecla = "", Gracias = "";
        /// <summary>Premios separados por "+": item:id, item:id*2, lucas:3, vida:30, sueno:20, poder, pila, pacos, dato, atajo, escolta, angel, cura.</summary>
        public string Da = "";
        public ComoFavor Como;
        /// <summary>Lucas que pide, o segundos (de E, de espera o para entregar).</summary>
        public float Cuanto;
        /// <summary>Anda por la calle: si no se ha visto a nadie, el módulo puede ponerlo en el camino. Los que atienden un local o persiguen, no.</summary>
        public bool Suelto;
        /// <summary>Lo que se dibuja en el globo: evento "antojo:clave".</summary>
        public string Clave { get { int i = Pide.IndexOf('|'); return i < 0 ? Pide : Pide.Substring(0, i); } }
        /// <summary>Sirve esa cosa. El chocolate de Dubái vale por cualquiera.</summary>
        public bool Sirve(string cosa)
        {
            if (string.IsNullOrEmpty(cosa) || Como != ComoFavor.Cosa) return false; string t = Cosas.Tipo(cosa); if (t == Favores.Comodin) return true;
            for (int i = 0; i < Pide.Length;) { int f = Pide.IndexOf('|', i); if (f < 0) f = Pide.Length; if (f - i == t.Length && string.CompareOrdinal(Pide, i, t, 0, t.Length) == 0) return true; i = f + 1; } return false;
        }
    }

    /// <summary>La tabla de favores, sacada de las fichas. Siempre dan más de lo que piden.</summary>
    public static class Favores
    {
        public const string Comodin = "chocolate_dubai";
        public static readonly Favor[] Todos =
        {
            // los que atienden
            C("guardia_candelaria", "cafe", "Llevo nueve horas parado. Un café y le debo una", "pacos+vida:20", "Usted sí está en la lista. Diga que va de parte mía", false),
            L("cajero_pronto", 1, "No tengo sencillo para dar vuelto. ¿Me pasa una luca en monedas?", "item:cafe+item:pan_con_queso", "Con boleta. Y un cafecito, por la paciencia", false),
            G("cajera_mcdo", "firma", 1.2f, "¿Me firma el libro de felicitaciones? Nadie lo ha usado", "Firmarle el libro de felicitaciones", "item:hamburguesa+vida:10", "Número cuarenta y siete: es suya", false),
            C("tia_completo", "hielo", "Se me calentaron las bebidas, mi amor. ¿Un hielito?", "item:completo*2", "Dos con todo. Hágase responsable", false),
            C("dependiente_liquidos", "papas|pan_con_queso|completo|empanada", "No he comido nada desde las ocho. Algo salado, lo que sea", "item:chela*3+vida:10", "Tres para el camino. Repártalas", false),
            C("bartender", "agua", "Todos me piden trago y a mí nadie me da agua", "item:piscola+poder", "Setenta treinta. Setenta de cariño", false),
            C("farmaceutica", "cargador|cables", "Se me apagó el micrófono. ¿Tiene un cargador?", "cura+item:suero+vida:30", "¡JOVEN! ¡QUEDÓ SANO! Ah, qué bien suena", false),
            G("heladero", "musica", 2f, "Ayúdeme a apagar la música, se lo pido", "Darle una cachetada a la corneta", "item:helado*2+pila", "Silencio. Qué lindo es el silencio", true),
            C("rive_mods", "donuts", "Compa, llevo tres horas al noventa y nueve. ¿Una donut?", "poder+pila+item:monster", "Te subí la RAM. No le digas a nadie", false),
            C("anfitrion_after", "pano|agua", "¡El sillón! ¿Alguien tiene un paño?", "vida:40+item:piscola", "Ni se nota. ¿Se nota? No se nota", false),

            // los que andan por ahí
            C("tia_pocha", "cafe|agua", "Se me acabó el té, mijito. ¿Un cafecito?", "angel+vida:20", "Si se me duerme por ahí, yo lo despierto. Tengo diploma", false),
            C("el_regador", "agua|bebida", "Se me secó la garganta de tanto contar. ¿Tenís agüita?", "dato+sueno:15", "¡Grande, compañero! Te cuento algo que sí sirve", false),
            G("el_monje", "dicho", 1f, "Dilo tú: ¿mi viejo es choro o no es choro?", "Decirle que su viejo es muy choro", "lucas:2+item:bebida", "¿Cachai? Toma, invita mi viejo", true),
            R("el_pegote", "escucha", 10f, "Te lo hago cortito. Escúchame diez segundos", "Escucharle el cuento", "dato+pila", "Eres el primero que llega al final", true),
            R("don_comedia", "escucha", 9f, "Tengo material nuevo. ¿Me lo escuchas entero?", "Reírse de su rutina", "sueno:25+vida:15", "¡Qué público! Son uno, pero qué público", true),
            G("acomodador", "hora", 0.8f, "¿Qué hora tiene, jefe? Mi reloj quedó en marzo", "Decirle la hora", "item:cono+pila", "Entonces me quedan tres horas. Lléveselo, de casco sirve", true),
            C("curao_bandejon", "agua|bebida|cafe", "¿Este es el AutoMac? Quiero un agua", "lucas:4", "Tenía esto para el parquímetro", true),
            R("vago_disco", "silla", 10f, "Cuídeme la silla un ratito, que está arrendada", "Cuidarle la silla", "lucas:3+vida:10", "Nadie se la había cuidado tan bien", false),
            C("velero", "petardo|velas", "Se me mojaron los fósforos. ¿Tiene fuego?", "angel+dato", "Esta vela es para ti. Por si acaso", true),
            C("micrero", "helado|chocolate|trencito|torta", "Voy donde la shorty con las manos vacías. ¿Algo dulce?", "atajo+vida:20", "¡Súbale, que lo adelanto!", true),
            C("quiltro", "completo|hamburguesa|papas|pan_con_queso|empanada", "Guau (traducción: ¿ese completo es para mí?)", "escolta+vida:20+pila", "GUAU (traducción: amigo)", true),
            C("del_cobs", "chela|six_pack", "¡Fondo blanco! Pero se nos acabaron las chelas", "escolta+vida:15", "¡A este no me lo toca nadie!", true),
            G("segurito", "firma", 1.2f, "Fírmeme el libro de rondas, que nadie me cree", "Firmarle el libro de rondas", "pacos+vida:10", "Dejo constancia de que usted es buena persona", true),
            C("pacos", "donuts", "Con respeto, joven: ¿eso es una caja de donuts?", "pacos+lucas:2+vida:20", "Pase. Y esto se le cayó", false),
            G("choma_hackeado", "bateria", 2f, "Hola amigo soy yo el real. ¿Me prestas 12 de batería?", "Prestarle batería", "poder+dato", "Gracias amigo. Te agregué a un grupo que sí sirve", true),
            G("meta_ai", "gracias", 0.8f, "¿Te ha sido útil esta respuesta?", "Decirle gracias", "dato+dato", "¡Nadie me lo había dicho! Aquí tienes dos datos reales", true),
            G("lomo_de_toro", "pintura", 3f, "Píntame las rayas. Despacito", "Pintarle las rayas", "pila+vida:30+sueno:10", "Ahora sí me van a ver. Gracias. Volveré", true),

            // las minas
            G("influencer", "foto", 2f, "¿Me sacas una? Pero no esa. Otra", "Sacarle la foto", "poder+item:linterna_buena", "Veinticuatro seguidores. Quédate con el aro", true),
            E("promotora", 60f, "Llévale este flyer a mi amiga, anda más allá", "Llevarle el flyer", "poder+lucas:2+pila", "Embajador del mes, felicitaciones", true),
            L("bruja_tarot", 1, "Una luca y te digo la verdad", "dato+poder+vida:20", "Veo una casa. Veo una reja. Te veo adentro", true),
            C("dj", "cargador|cables|parlante", "Se me murió el parlante a la mitad del tema", "sueno:35+poder+pila", "¡Una más y nos vamos! Esta es para ustedes", true),
            E("la_cobra", 60f, "Falta uno por pagar el hielo del 2023. Llévale la cuenta, anda más allá", "Llevarle la cuenta al que debe", "lucas:5", "Apareció el que debía. Toma tu parte", true),
            G("la_que_jotea", "dicho", 1f, "Dime un piropo peor que los míos. Te desafío", "Tirarle un piropo peor", "lucas:3", "Qué horror. Me encantó. Toma", true),
            G("la_ex", "bateria", 2f, "Tengo 4%. Préstame batería, si es para despedirme", "Prestarle batería", "poder+sueno:20", "Ya. Ahora sí que no te escribo más", true),
            C("la_del_after", "hielo|papas|chela", "Hay papas, pero faltan papas. ¿Traes algo?", "vida:50+angel", "Eres un amor. Si te duermes, te aviso", true),

            // los que te persiguen: además te dejan tranquilo toda la noche
            C("choro_copec", "completo", "Tengo hambre, no odio. ¿Me compras uno?", "lucas:4+vida:10", "Nadie me había comprado uno. Pasa, perro", false),
            C("vieja_en_bata", "chancla", "¡Me falta una chancla! ¡El que la tenga, que la traiga!", "vida:40+item:cafe", "Gracias, mijito. Dígale al Pepo que lo estoy esperando", false),
            R("funado_cobs", "escucha", 10f, "Escúchame diez segundos. Sin grabar", "Escuchar su versión", "lucas:3+vida:15", "Gracias. Nadie me había dejado terminar", false),
            R("viejo_120", "baston", 8f, "Sujétame el bastón, mocoso, que me voy a abrochar la boina", "Sujetarle el bastón", "pacos+vida:20", "Ponte la medalla. Con esto te abren en todas partes", false),
            C("ninja_pudahuel", "agua|bebida", "... (te muestra su botella vacía)", "pila+sueno:20+vida:10", "(te hace una reverencia y desaparece mal)", false)
        };

        /// <summary>Cadenas de la noche: lo que pide el primero lo tiene el segundo, y así. Máximo tres pasos. Los personajes de una cadena no piden otra cosa esa noche.</summary>
        public static readonly Favor[][] Cadenas =
        {
            new[]
            {
                C("guardia_candelaria", "cafe", "Llevo nueve horas parado. Un café y le debo una grande", "pacos+poder+lucas:3", "Usted sí está en la lista. Diga que va de parte mía", false),
                L("cajero_pronto", 1, "Café hay. Sencillo no. ¿Me pasa una luca en monedas?", "item:cafe+item:pan_con_queso", "Con boleta. Y su cafecito", false),
                G("el_monje", "dicho", 1f, "Dilo tú: ¿mi viejo es choro o no es choro?", "Decirle que su viejo es muy choro", "lucas:2+item:bebida", "¿Cachai? Toma, invita mi viejo", true)
            },
            new[]
            {
                C("dj", "cargador|cables", "Se me murió el parlante a la mitad del tema. ¡Un cargador!", "sueno:35+poder+pila", "¡Una más y nos vamos! Esta es para ustedes", true),
                C("heladero", "hielo", "Cargador tengo. Lo que no tengo es hielo, y se me derrite el negocio", "item:cargador+item:helado", "Me salvó la temporada. Que es ninguna", true),
                G("dependiente_liquidos", "firma", 1.2f, "¿Me firma que hoy no le vendí a ningún menor?", "Firmarle el papel", "item:hielo+item:agua", "Queda constancia. Lleve hielo, invita la casa", false)
            },
            new[]
            {
                C("micrero", "helado", "Voy donde la shorty con las manos vacías. A ella le gusta el helado", "atajo+vida:30+lucas:3", "¡Súbale, que lo adelanto!", true),
                C("heladero", "agua", "Con tanta corneta se me secó la boca. ¿Agüita?", "item:helado*2+pila", "Barquillo y vasito. No corra", true),
                G("meta_ai", "gracias", 0.8f, "¿Te ha sido útil esta respuesta?", "Decirle gracias", "item:agua+dato", "¡Nadie me lo había dicho! Aquí tienes un vaso de agua. O la imagen de uno. No, es real", true)
            },
            new[]
            {
                C("velero", "petardo", "Se me mojaron los fósforos y son como cien velas. ¿Un petardo?", "angel+dato+lucas:3", "Prendieron todas. Una es para ti, por si acaso", true),
                G("acomodador", "hora", 0.8f, "¿Qué hora tiene, jefe? Le cambio la hora por un petardo", "Decirle la hora", "item:petardo*2+pila", "Entonces me quedan tres horas. Con cuidado con eso", true)
            }
        };

        static Favor C(string npc, string pide, string frase, string da, string gracias, bool suelto) { return new Favor { Npc = npc, Pide = pide, Frase = frase, Da = da, Gracias = gracias, Como = ComoFavor.Cosa, Suelto = suelto }; }
        static Favor L(string npc, int lucas, string frase, string da, string gracias, bool suelto) { return new Favor { Npc = npc, Pide = Cosas.Lucas, Cuanto = lucas, Frase = frase, Da = da, Gracias = gracias, Como = ComoFavor.Lucas, Suelto = suelto }; }
        static Favor G(string npc, string pide, float seg, string frase, string tecla, string da, string gracias, bool suelto) { return new Favor { Npc = npc, Pide = pide, Cuanto = seg, Frase = frase, Tecla = tecla, Da = da, Gracias = gracias, Como = ComoFavor.Gesto, Suelto = suelto }; }
        static Favor R(string npc, string pide, float seg, string frase, string tecla, string da, string gracias, bool suelto) { return new Favor { Npc = npc, Pide = pide, Cuanto = seg, Frase = frase, Tecla = tecla, Da = da, Gracias = gracias, Como = ComoFavor.Rato, Suelto = suelto }; }
        static Favor E(string npc, float seg, string frase, string tecla, string da, string gracias, bool suelto) { return new Favor { Npc = npc, Pide = "encargo", Cuanto = seg, Frase = frase, Tecla = tecla, Da = da, Gracias = gracias, Como = ComoFavor.Encargo, Suelto = suelto }; }
    }
}
