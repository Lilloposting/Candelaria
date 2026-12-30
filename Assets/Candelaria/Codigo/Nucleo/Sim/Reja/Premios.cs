using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Lo que hizo un monito en la run, ademas de lo que ya lleva Monito. Solo lo escribe ModuloReja.</summary>
    public sealed class Cuenta
    {
        public Monito M;
        /// <summary>Ultimo jugador que lo manejo; -1 si siempre fue de la IA.</summary>
        public int Slot = -1;
        public int Abrio, Forzo, Fallos, Muros, DejoAfuera, Llaves, Ruidos, Ubers, Siestas, Poderes, Mensajes, Sustos, Chapuzones, Orden, OrdenMuerte, SuCasa, Sol;
        public float TCargando;
        /// <summary>Llego cuando la run ya habia partido: no compite por premios.</summary>
        public bool Tarde;
        public string CausaMuerte = "";
        // trepar
        internal bool Trepando, EnElAire;
    }

    /// <summary>Premios tontos del final. Cada uno se lo lleva quien de verdad tiene el numero mas alto.</summary>
    public static class Premios
    {
        public sealed class Premio
        {
            public string Titulo; public float Minimo, Gracia; public Func<Cuenta, float> Valor;
            /// <summary>{n} nombre, {v} valor redondeado, {r} valor como rato, {c} de que murio.</summary>
            public string Detalle;
            public Premio(string titulo, float minimo, float gracia, Func<Cuenta, float> valor, string detalle) { Titulo = titulo; Minimo = minimo; Gracia = gracia; Valor = valor; Detalle = detalle; }
        }

        public static readonly Premio[] Lista =
        {
            new Premio("Me fui a mi casa", 1, 1.6f, c => c.SuCasa, "{n} se fue a su casa y no le avisó a nadie"),
            new Premio("Tour completo", 5, 2f, c => c.M.Paradas.Count, "{n} pasó por {v} partes antes de acostarse"),
            new Premio("Caña mortal", 1, 3f, c => c.Sol, "A {n} lo pilló el sol durmiendo en la calle"),
            new Premio("El de las llaves", 1, 2.4f, c => c.Llaves, "{n} abrió una casa ajena con las llaves del dueño"),
            new Premio("Cerrajero", 1, 2.6f, c => c.Forzo, "{n} abrió una reja sin llaves y sin preguntar"),
            new Premio("Portero", 1, 1.4f, c => c.Abrio, "{n} abrió la reja con la jefa respirándole en la nuca"),
            new Premio("Cierro la reja 9:89", 1, 2.6f, c => c.DejoAfuera, "{n} cerró la reja con {v} afuera"),
            new Premio("Gato techero", 1, 2f, c => c.Muros, "{n} saltó {v} muros. La reja es una sugerencia"),
            new Premio("Manos de mantequilla", 2, 2f, c => c.Fallos, "{n} falló la chapa {v} veces y culpó a la chapa"),
            new Premio("Nadie queda botado", 1, 2.2f, c => c.M.Rescates, "{n} levantó a {v} del suelo"),
            new Premio("Uber humano", 8, 2f, c => c.TCargando, "{n} cargó amigos por {r}. Cinco estrellas"),
            new Premio("Skip cutscene", 2, 2f, c => c.Siestas, "{n} cabeceó {v} veces y no se acuerda de ninguna"),
            new Premio("Se tiró un piquero", 1, 2f, c => c.Chapuzones, "{n} probó el agua del Mapocho {v} veces"),
            new Premio("Rey de la waja", 1, 2f, c => c.M.Wajas, "{n} se fue de waja {v} veces y siguió como si nada"),
            new Premio("Una más y nos vamos", 3, 1.6f, c => c.M.Tragos, "{n} se tomó {v} tragos en el camino"),
            new Premio("El más curado", 60, 1.6f, c => c.M.TiempoCurado, "{n} anduvo curado {r} y dice que venía bien"),
            new Premio("Amigo del piso", 3, 1.6f, c => c.M.Botadas, "{n} se fue al suelo {v} veces"),
            new Premio("El que gastó la vaca", 2, 1.7f, c => c.M.Compras, "{n} hizo {v} compras y después no tenía para el Uber"),
            new Premio("El sapo", 5, 1.5f, c => c.Ruidos, "{n} metió ruido {v} veces. Lo escuchó hasta la jefa"),
            new Premio("Manito larga", 4, 1.5f, c => c.M.Golpes, "{n} repartió {v} empujones"),
            new Premio("Sigo vivo", 1, 2.2f, c => ModuloReja.Bien(c.M) ? c.M.Muertes : 0, "{n} cayó noqueado {v} veces y llegó igual"),
            new Premio("Murió en el proceso", 1, 1.5f, c => c.OrdenMuerte == 1 ? 1 : 0, "{n} fue el primero en caer: {c}"),
            new Premio("Saco de papas", 80, 1.4f, c => c.M.DanoRecibido, "{n} se comió {v} de daño y dice que está bien"),
            new Premio("Poder abusado", 3, 1.4f, c => c.Poderes, "{n} usó su poder {v} veces, casi siempre de más"),
            new Premio("Pasajero frecuente", 1, 1.4f, c => c.Ubers, "{n} se subió a {v} Uber y ninguno lo dejó donde era"),
            new Premio("Yapper oficial", 5, 1.4f, c => c.Mensajes, "{n} habló {v} veces. Nadie leyó todo"),
            new Premio("Penando", 2, 1.4f, c => c.Sustos, "{n} asustó {v} veces después de dormirse"),
            new Premio("Primero en la ducha", 1, 1.3f, c => c.Orden == 1 ? 1 : 0, "{n} llegó antes que todos y se comió el queso"),
            new Premio("Ni un rasguño", 1, 1.3f, c => ModuloReja.Bien(c.M) && c.M.DanoRecibido < 1f ? 1 : 0, "{n} llegó impecable. Sospechoso"),
            new Premio("Agüita nomás", 1, 1.2f, c => ModuloReja.Bien(c.M) && c.M.TiempoCurado < 10f ? 1 : 0, "{n} hizo la vuelta sobrio y se acuerda de todo"),
            new Premio("Suela gastada", 700, 1.2f, c => c.M.Metros, "{n} caminó {v} metros y mañana no se para")
        };
        static readonly string[] ConsueloTitulo = { "Estuvo presente", "Extra de la película", "Participación destacada", "Diploma de asistencia" };
        static readonly string[] ConsueloDetalle = { "{n} caminó {v} metros y es todo lo que se sabe", "{n} salió en el fondo de {v} metros de grabación", "{n} hizo {v} metros con mucho entusiasmo", "{n} vino, caminó {v} metros y firmó la lista" };

        struct Ganado { public int Premio; public Cuenta Quien; public float Valor, Fuerza; }

        /// <summary>Reparte: primero uno por jugador, despues los mejores que sobren. Siempre al menos 3. Agrega "slot|titulo|detalle" a la lista.</summary>
        public static void Repartir(List<Cuenta> cuentas, Azar az, List<string> salida)
        {
            List<Ganado> g = new List<Ganado>(); List<Cuenta> gente = new List<Cuenta>(); int jugadores = 0;
            foreach (Cuenta c in cuentas) if (!c.Tarde || c.M.Llego) gente.Add(c);
            for (int i = 0; i < Lista.Length; i++)
            {
                Cuenta mejor = null; float mv = 0f;
                foreach (Cuenta c in gente) { float v = Lista[i].Valor(c); if (v >= Lista[i].Minimo && v > mv) { mv = v; mejor = c; } }
                if (mejor != null) g.Add(new Ganado { Premio = i, Quien = mejor, Valor = mv, Fuerza = Lista[i].Gracia * Math.Min(mv / Lista[i].Minimo, 3f) * az.Entre(0.75f, 1.25f) });
            }
            g.Sort((a, b) => b.Fuerza.CompareTo(a.Fuerza));
            bool[] listo = new bool[Reglas.MaxJugadores]; int consuelo = 0;
            foreach (Cuenta c in gente)
            {
                if (c.Slot < 0 || listo[c.Slot]) continue; listo[c.Slot] = true; jugadores++;
                int k = g.FindIndex(x => x.Quien.Slot == c.Slot);
                if (k >= 0) { salida.Add(Linea(g[k])); g.RemoveAt(k); } else { salida.Add(Consolar(c, consuelo++)); }
            }
            int tope = Math.Max(3, Math.Min(jugadores + 3, 9));
            for (int i = 0; i < g.Count && salida.Count < tope; i++) salida.Add(Linea(g[i]));
            for (int i = 0; salida.Count < 3 && gente.Count > 0; i++) salida.Add(Consolar(gente[gente.Count - 1 - i % gente.Count], consuelo++));
        }
        static string Linea(Ganado x) { return x.Quien.Slot + "|" + Lista[x.Premio].Titulo + "|" + Llenar(Lista[x.Premio].Detalle, x.Quien, x.Valor); }
        static string Consolar(Cuenta c, int i) { i %= ConsueloTitulo.Length; return c.Slot + "|" + ConsueloTitulo[i] + "|" + Llenar(ConsueloDetalle[i], c, c.M.Metros); }
        static string Llenar(string t, Cuenta c, float v)
        {
            int n = (int)Math.Round(v); string r = n < 60 ? n + " s" : n / 60 + " min " + n % 60 + " s";
            if (n == 1) t = t.Replace("{v} muros", "un muro").Replace("{v} veces", "una vez").Replace("{v} Uber y ninguno", "un Uber y no").Replace("de ninguna", "de nada");
            return t.Replace("{n}", c.M.Ficha.Nombre).Replace("{v}", n.ToString()).Replace("{r}", r).Replace("{c}", c.CausaMuerte).Replace('|', '/');
        }
    }
}
