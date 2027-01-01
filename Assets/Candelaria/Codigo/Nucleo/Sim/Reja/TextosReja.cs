namespace Cande
{
    /// <summary>Titulares de la noche. {c} casa donde durmieron mas, {q} el unico que llego, {n} cuantos durmieron bien, {j} cuantos en la misma casa, {t} cuantos eran, {k} a cuantos los pillo el sol.</summary>
    static class TextosReja
    {
        public static readonly string[] Todos = { "Milagro en {c}: llegaron los {t} y nadie se explica cómo", "Los {t} durmieron en {c}: vecinos piden que cierren la reja", "Noche 10/10: los {t} en {c}, uno en la tina", "Los {t} en {c}: por primera vez en la historia del grupo no faltó 1" };
        public static readonly string[] CadaUno = { "Los {t} amanecieron en una cama. Nadie se acuerda de cómo", "{t} de {t}: la mejor noche en la historia del grupo", "Todos durmieron bajo techo. El grupo exige pruebas", "{t} de {t} en cama: hicieron encuesta y ni siquiera ganó la opción Pepo" };
        public static readonly string[] Nadie = { "Amanece en La Dehesa y no hay nadie en su cama", "{t} salieron de Candelaria, 0 llegaron. El grupo sigue \"en 5\"", "Nadie llegó a ninguna parte: las rejas declaran que ellas siempre estuvieron ahí", "Amanece en La Dehesa: {t} en la calle y todos van \"en 5\" desde las 4", "{t} afuera de su cama. Alguien ya preguntó qué se hace hd" };
        public static readonly string[] Uno = { "{q} fue el único que durmió en una cama y ya mandó un \"falta 1\"", "Sobreviviente único: {q} se comió el desayuno de {t} personas", "{q} durmió en cama y ya llamó a votar kick para los otros" };
        public static readonly string[] Varios = { "{n} de {t} durmieron en una cama; el resto dice que va en 5", "{n} con almohada, el resto en proceso", "Terminó la noche con {n} de {t} acostados. Quedó gente tocando el timbre", "{n} de {t} en cama. El resto mandó un audio largo explicando por qué no" };
        public static readonly string[] Juntos = { "{j} durmiendo en {c}: quedó uno en la tina y otro en la alfombra", "Pijamada en {c}: {j} personas y dos frazadas", "{j} en {c}: uno en el sillón, otro en la tina y otro preguntando por el lol" };
        public static readonly string[] Sol = { "Caña mortal: el sol pilló a {k} en la calle", "Salió el sol y {k} todavía iban en la rotonda", "Caña mortal: {k} preguntando cerro ahora a las 7 de la mañana" };
        public static readonly string[] SinLlaves = { "Entraron a {c} sin llaves: nadie vio nada, menos el vecino" };
    }
}
