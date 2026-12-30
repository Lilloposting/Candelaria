namespace Cande
{
    /// <summary>Mensajes de WhatsApp y titulares. {l} lugar, {q} quien habla mal, {c} casa, {n} y {t} cuantos llegaron y cuantos eran.</summary>
    static class TextosReja
    {
        public const string Grupo = "Vuelta de Cande";

        public static readonly string[] Pista =
        {
            "cabros las llaves quedaron en {l}. Me acuerdo perfecto porque no me acuerdo de nada más",
            "wn las llaves. {l}. No pregunten",
            "según yo las dejamos en {l}, pero según yo también andábamos en uber",
            "me mandaron foto de unas llaves en {l}. Son las nuestras, tienen el destapador",
            "alguien dejó las llaves en {l} y no fui yo. Ya, fui yo",
            "factos: las llaves están en {l}. Fuente: me la inventé, pero están ahí",
            "vayan a {l}, quedaron al lado de la puerta. Creo. O sea sí",
            "banco que las llaves están en {l}, si no están les debo un completo",
            "se nos quedaron las llaves en {l} cuando dijimos \"una más y nos vamos\"",
            "PSA: llaves en {l}. El que las encuentre queda de anfitrión"
        };
        public static readonly string[] PistaMala =
        {
            "las llaves quedaron en {l}, 100% seguro",
            "tranqui, están en {l}, las dejé yo mismo",
            "llaves = {l}. Me la juego"
        };
        public static readonly string[] Correccion =
        {
            "no wn, {q} está puro hablando. Están en {l}",
            "{q} siabe. Acabo de ver mis fotos y salen en {l}",
            "nooo, eso fue el sábado pasado. Hoy quedaron en {l}"
        };
        public static readonly string[] Apuro =
        {
            "¿y las llaves? {l}. {l}. {l}. Ya chao, me queda 1%",
            "¿siguen sin llaves? Era en {l} po. Con amigos como estos...",
            "o van a {l} por las llaves o trepan el muro, ustedes ven"
        };
        public static readonly string[] LasTengo =
        {
            "yo ando con las llaves, no me pierdan",
            "llaves en mi poder. Repito: en mi poder. Creo que en este bolsillo",
            "tengo las llaves así que me esperan todos"
        };

        public static readonly string[] Todos = { "Milagro en {c}: llegaron los {t} y nadie se explica cómo", "Los {t} llegaron a {c}: vecinos piden que cierren la reja", "Noche 10/10: los {t} durmieron en {c}, uno en la tina" };
        public static readonly string[] Nadie = { "Amanece en La Dehesa y en {c} sigue sobrando pan", "Nadie llegó a {c}: la reja declara que ella siempre estuvo ahí", "{t} salieron de Candelaria, 0 llegaron. El grupo sigue \"en 5\"" };
        public static readonly string[] Uno = { "{q} llegó solo a {c} y ya mandó un \"falta 1\"", "Sobreviviente único: {q} se comió el bajón de {t} personas" };
        public static readonly string[] Varios = { "{n} de {t} llegaron a {c}; el resto dice que va en 5", "{n} adentro, el resto en proceso: así terminó la vuelta a {c}", "Cierran la reja de {c} con {n} de {t}. Quedó gente llamando al timbre" };
        public static readonly string[] Sol = { "Caña mortal: el sol pilló a {k} camino a {c}", "Salió el sol y {k} todavía iban en la rotonda" };
        public static readonly string[] SuCasa = { "{q} se fue a su propia casa y el grupo pide una explicación formal" };
        public static readonly string[] SinLlaves = { "Entraron a {c} sin llaves: nadie vio nada, menos el vecino" };
    }
}
