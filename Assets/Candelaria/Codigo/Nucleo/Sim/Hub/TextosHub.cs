namespace Cande
{
    /// <summary>Una vuelta de conversación: qué dice ella, tres respuestas y cuánto le gustan (1, 0, -1).</summary>
    public sealed class PreguntaHub { public string Frase; public string[] R; public int[] P; public PreguntaHub(string f, string a, int pa, string b, int pb, string c, int pc) { Frase = f; R = new[] { a, b, c }; P = new[] { pa, pb, pc }; } }

    /// <summary>Una mina de la disco (ficticia, ficha de personajes.json) y cómo conversa.</summary>
    public sealed class MinaHub { public string Ficha, Usuario, Bien, Mal; public PreguntaHub[] Preguntas; }

    /// <summary>Todo lo que se dice adentro de Candelaria. Los personajes además usan las frases de su ficha.</summary>
    public static class TextosHub
    {
        public static readonly string[] Canciones = { "Cumbia del completo", "Perreo de micro", "Techno para la fila del baño", "La misma de recién, más fuerte", "Rock para abrazarse mal", "Lento de las cuatro", "Himno de la previa" };
        public static readonly string[] Manos = { "Piedra", "Papel", "Tijera" };
        public static readonly string[] Gana = { "Me ganaste. Setenta treinta, y yo no fui", "Ya, toma. Directo al hígado", "¿Quién te enseñó a jugar así?" };
        public static readonly string[] Pierde = { "Perdiste. Los vasos están ahí", "A lavar, maestro", "Papel gana. Papel siempre gana. Menos cuando no" };
        public static readonly string[] Basta = { "A ti ya no te vendo. Agua", "Tú ya vas en la de mañana", "Compadre, le estás hablando al dispensador de servilletas" };
        public static readonly string[] Guardia = { "¿Seguros? Afuera está helado", "Vayan saliendo. Derechitos, si se puede", "Yo a ustedes no los vi entrar" };
        public static readonly string[] Consejos = { "Si caminas, no te caes. Lo aprendí hoy", "Guarda las llaves en el bolsillo. En la mano se te van", "El agua también es un trago", "No te sientes. Yo me senté", "Lo del casino del celular es mentira. Los dólares no sirven para el Uber", "Si alguien dice llego en 5, pide otra", "Si hacen encuesta, la opción Pepo siempre gana" };
        public static readonly string[] Reta = { "¡NO TE ESCUCHO, ACÉRCATE!", "¡¿QUÉ?! ¡SÍ, OBVIO!", "¡ESO MISMO, PERRO!" };
        public static readonly string[] Ebrio = { "Ehh... eso. Lo otro", "Tú... tienes... dos caras", "¿Me repites la pregunta? No, no me la repitas" };

        public static readonly MinaHub[] Minas =
        {
            new MinaHub { Ficha = "la_que_jotea", Usuario = "@numero.falso", Bien = "Ya, me hiciste reír. Anota: es el de verdad. Creo", Mal = "Ese piropo venía usado. Chao",
                Preguntas = new[]
                {
                    new PreguntaHub("¿Tienes un mapa? Me perdí en esta conversación", "Tengo, pero está al revés y yo también", 1, "En el celular hay uno", 0, "¿Quieres que te explique cómo se lee?", -1),
                    new PreguntaHub("Adivina mi signo", "Ceda el paso", 1, "¿Tauro?", 0, "Yo no creo en esas cosas", -1),
                    new PreguntaHub("Si fueras completo, ¿cuál serías?", "Italiano, y se me cae la palta", 1, "Uno normal", 0, "No como completos", -1),
                    new PreguntaHub("Mi amiga dice que caminas raro", "Camino en cursiva", 1, "Es el piso", 0, "Tu amiga camina raro", -1),
                } },
            new MinaHub { Ficha = "influencer", Usuario = "@casi.veinticuatro", Bien = "Me sirves de contenido. Sígueme, soy la única con ese nombre", Mal = "Te corté del cuadro",
                Preguntas = new[]
                {
                    new PreguntaHub("¿Me sacas una foto? Que parezca que no sabía", "Te saqué ocho y en ninguna sabías", 1, "Ya, sonríe", 0, "¿Y tú me sacas una a mí primero?", -1),
                    new PreguntaHub("Somos veintitrés seguidores. ¿Cómo llego a veinticuatro?", "Me creo una cuenta ahora mismo", 1, "Sube más historias", 0, "Compra seguidores", -1),
                    new PreguntaHub("¿Cuál es mi mejor ángulo?", "El que tiene menos vaso", 1, "Todos", 0, "No se ve con esta luz", -1),
                    new PreguntaHub("Estoy en vivo. Di algo", "Hola tía, estoy tomando agua", 1, "Hola", 0, "Apaga eso", -1),
                } },
            new MinaHub { Ficha = "promotora", Usuario = "@lista.de.excepcion", Bien = "Calzas con el perfil. Te escribo personalmente. A ti de verdad", Mal = "Estás en lista. En otra lista",
                Preguntas = new[]
                {
                    new PreguntaHub("¿Cuántos amigos traes el viernes?", "Veinticuatro, y uno no va a llegar", 1, "Unos cuatro", 0, "Vengo solo, siempre", -1),
                    new PreguntaHub("La pulsera no se saca nunca. ¿Te sirve?", "Me combina con las otras seis", 1, "¿Y para bañarse?", 0, "Sácamela al tiro", -1),
                    new PreguntaHub("Me falta uno para cerrar la lista", "Falta uno siempre. Voy", 1, "Pregúntale a él", 0, "Las listas son una estafa", -1),
                    new PreguntaHub("Bar abierto de diez a diez y cinco. ¿Llegas?", "Llego a las nueve y hago la fila sentado", 1, "Depende del tráfico", 0, "¿Y por qué tan poco?", -1),
                } },
            new MinaHub { Ficha = "la_del_after", Usuario = "@hay.papas", Bien = "Me caíste bien. Si te quedas afuera, me escribes. Hay papas", Mal = "Qué fome. Más papas para mí",
                Preguntas = new[]
                {
                    new PreguntaHub("¿Y si seguimos en mi casa?", "¿Hay que llevar hielo o ya hay?", 1, "Otro día", 0, "Mejor en la mía, que queda lejos", -1),
                    new PreguntaHub("Son dos cuadras. Son nueve", "Nueve es un buen número para caerse", 1, "¿No hay Uber?", 0, "Ni cagando camino", -1),
                    new PreguntaHub("Tengo un sillón que se hunde", "Entonces lo conozco hace años", 1, "¿Es cómodo?", 0, "Bótalo", -1),
                    new PreguntaHub("Vemos una película. La primera media hora", "Pongo yo la media hora y tú el sueño", 1, "¿Cuál?", 0, "Yo elijo, tú tienes mal gusto", -1),
                } },
        };
    }
}
