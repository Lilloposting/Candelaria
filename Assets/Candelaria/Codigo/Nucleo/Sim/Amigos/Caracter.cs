using System;

namespace Cande
{
    /// <summary>Cómo es un amigo cuando lo maneja la máquina. Sale de NpcPrioridad, de sus atributos y de la sección "Cuando lo maneja la máquina" de su ficha .md. Distancias en metros, tiempos en segundos.</summary>
    public sealed class Caracter
    {
        /// <summary>A quién sigue: "cercano", "ultimo" (el que va más atrás), "primero", "monton" (donde haya más gente), "perdido" (el que se quedó lejos) o el id de un amigo.</summary>
        public string Sigue = "cercano";
        public float Cerca = 3.5f, Adelanto = -1f, Reaccion = 0.5f;   // Adelanto: + camina delante del grupo, − detrás
        public float Valentia = 0.5f, Miedo = 8f;                     // Miedo: a esta distancia de una enemiga arranca
        public float Rescate = 22f, Demora = 0.3f;                    // radio en que va a levantar a alguien y cuánto se demora en partir
        public float Comida = 8f, DemoraComer = 0.4f;                 // radio en que se desvía por comida
        public float Pajareo = 0.4f, Paseo = 12f, Banca = 0.15f;      // ganas de distraerse, hasta dónde, y de sentarse
        public float HablaCada = 16f, Mano = 0.8f, CansadoBajo;       // Mano: acierto en minijuegos. CansadoBajo: con menos vida que esto ya no corre
        public float SaleTarde;                                       // segundos que se demora en aparecer al partir
        public bool Directo, EntraUltimo, Vueltas, Explora;                    // no pasea; entra al final; trota en círculos si está aburrido
        public int Paradas = 5;                                       // cuántas quiere hacer antes de irse a dormir
        // frases de situación (de su ficha .md); las de siempre van en FichaJugable.Frases
        public string Voy = "", Lejos = "", Quieto = "", Cansado = "", Peligro = "", Reja = "", Pasea = "";

        public static Caracter De(FichaJugable f)
        {
            Caracter c = new Caracter();
            switch (f.NpcPrioridad)
            {
                case "explorar": c.Explora = true; c.Adelanto = 7f; c.Pajareo = 0.9f; c.Paseo = 28f; break;
                case "rescatar": c.Rescate = 34f; c.Valentia = 0.8f; c.Miedo = 6f; c.Adelanto = -2.5f; c.Pajareo = 0.25f; break;
                case "comer": c.Comida = 20f; c.DemoraComer = 1.2f; c.Pajareo = 0.5f; break;
                case "huir": c.Miedo = 13f; c.Valentia = 0.25f; c.Adelanto = 5f; c.Rescate = 14f; c.Pajareo = 0.15f; c.Directo = true; c.Paradas = 4; break;
            }
            c.Valentia = Mate.Limitar(c.Valentia + (f.Aguante - 3) * 0.07f, 0.1f, 1f);
            c.HablaCada = 25f - f.Labia * 3f; c.Mano = 0.8f + (f.Suerte - 3) * 0.03f; c.Reaccion = 0.65f - f.Velocidad * 0.07f;
            Mania(c, f.Id); return c;
        }

        /// <summary>Lo propio de cada uno, tal como sale en su .md.</summary>
        static void Mania(Caracter c, string id)
        {
            switch (id)
            {
                case "abdo": c.Rescate = 40f; c.Demora = 5f; c.Voy = "voy en 5"; c.Quieto = "falta 1"; c.Peligro = "no se peleen"; break;
                case "beals": c.Comida = 12f; c.DemoraComer = 2f; c.Reaccion = 1.2f; c.CansadoBajo = 30f; c.Cansado = "toy frito, ayuda"; c.Miedo = 10f; break;
                case "camilo": c.Rescate = 30f; c.Demora = 0.1f; c.Vueltas = true; c.Sigue = "ultimo"; c.Reja = "me abren plz"; break;
                case "cleme": c.Adelanto = -6f; c.Miedo = 7f; c.Banca = 0.5f; c.Reaccion = 1f; c.Reja = "caballeros, ¿quién abre?"; break;
                case "facuse": c.Sigue = "tfer"; c.Cerca = 3f; break;
                case "ian": c.Miedo = 12f; c.Pajareo = 0.05f; c.Quieto = "Falta 1 pal lol"; break;
                case "ilabaca": c.Comida = 20f; c.Demora = 1f; c.Voy = "Apañio, ya voy"; c.Pasea = "según yo es por acá"; break;
                case "jadre": c.Miedo = 12f; c.Adelanto = 8f; c.Demora = 1f; c.Pajareo = 0.05f; break;
                case "kevin": c.Cerca = 6f; c.Adelanto = -4f; c.Reaccion = 1f; c.Quieto = "¿citación?"; break;
                case "lillo": c.Sigue = "perdido"; c.EntraUltimo = true; c.Rescate = 45f; c.Quieto = "falta 1"; c.Lejos = "Espérenme que ando con crocs"; break;
                case "maluk": c.Sigue = "primero"; c.Adelanto = -4f; break;
                case "oriol": c.Adelanto = 11f; c.Paseo = 15f; c.Lejos = "¿Alguien para un face time?"; c.Pasea = "Chavales, voy dando updates"; break;
                case "pablo": c.Comida = 32f; c.DemoraComer = 2f; c.Rescate = 12f; c.Voy = "esta cuenta como repetición"; break;
                case "palacios": c.Cerca = 2f; c.HablaCada = 7.5f; c.Rescate = 18f; c.Demora = 1.5f; c.Voy = "JAJAJAJA ya, voy"; break;
                case "pascal": c.Cerca = 4f; c.Lejos = "dobde tan"; c.Reja = "abrir xfa"; break;
                case "pedro": c.Adelanto = -7f; c.Miedo = 12f; c.Directo = false; break;
                case "pepo": c.SaleTarde = 9f; c.Comida = 15f; c.Paseo = 30f; c.Pajareo = 0.8f; c.Voy = "llego en 5"; c.Pasea = "pta, vuelvo altiro"; break;
                case "prato": c.Adelanto = 13f; c.Miedo = 15f; c.Valentia = 0.5f; c.Rescate = 12f; c.Voy = "voy altoke, asegurado"; c.Reja = "Yo no logro alfinal"; break;
                case "risv": c.Paseo = 40f; c.Pasea = "cerro ahora?"; break;
                case "tala": c.Cerca = 5f; c.Valentia = 0.9f; c.Quieto = "ei kbros"; break;
                case "tfer": c.Comida = 20f; c.Miedo = 4f; c.Valentia = 0.75f; c.Demora = 1.5f; c.Voy = "Mentira, ya voy"; c.Pasea = "¿Cuánto sale eso?"; break;
                case "tuto": c.Sigue = "monton"; c.Reaccion = 1.5f; c.Lejos = "Dame brev"; c.Pajareo = 0.6f; break;
                case "valde": c.Comida = 15f; c.Lejos = "se me fue la señal"; break;
                case "vicho": c.Sigue = "ultimo"; c.Rescate = 40f; c.Demora = 0.1f; c.Voy = "Yo apaño"; break;
            }
        }
    }
}
