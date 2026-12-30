using System;
using System.Collections.Generic;

namespace Cande.Vista.Ola2
{
    /// <summary>Un destino tal como lo muestra la pantalla. En los mensajes es "lugar:id" o "casa:apodo".</summary>
    public struct Destino
    {
        public string Clave, Nombre, Hacia, Pista, Icono; public V2 Pos; public bool Lejos, Casa; public FichaJugable Dueno;

        // id, nombre corto, "va ...", por qué ir
        static readonly string[] Sabidos = {
            "mcdonalds", "McDo", "al McDo", "El bajón: quita harto sueño", "copec_pronto", "Pronto Copec", "a la Pronto", "Completos, café y cornetes", "copec_dehesa", "Copec", "a la Copec", "Completos, café y cornetes", "copec_trapenses", "LA Copec", "a LA Copec", "Punto de encuentro histórico",
            "liquidos", "Líquidos", "a Líquidos", "Cierra en un minuto", "clinica", "La clínica", "a la clínica", "Te dejan como nuevo", "flannerys", "Flannery's", "al Flannery's", "Una y nos vamos", "uncle_fletch", "Uncle Fletch", "al Uncle Fletch", "Una y nos vamos", "padel", "El pádel", "al pádel", "Apostar un partido", "paseo_trapenses", "El Paseo", "al Paseo", "Un café y una torta", "vivo", "El Vivo", "al Vivo", "Vitrinear a las 5 AM", "pie_andino_mall", "Pie Andino", "al Pie Andino", "Vitrinear a las 5 AM", "la_petro", "La petro", "a la petro", "Hielo, fanta y monster", "shell_trapenses", "La Shell", "a la Shell", "Monster y cargador", "shell_pie_andino", "Shell Pie Andino", "a la Shell de Pie Andino", "Donuts para los pacos", "brunapoli", "Brunapoli", "al Brunapoli", "Pizza de bordes quemados", "minimarket_huinganal", "La Última", "a La Última", "El último minimarket abierto", "carrito_tia", "La tía", "donde la tía", "El completo de la tía", "farmacia_turno", "Farmacia", "a la farmacia", "Cura lo que te pegaron", "cancha_cda", "La cancha", "a la cancha del CDA", "Palos y tercer tiempo",
            "farmacia", "Farmacia", "a la farmacia", "Cura lo que te pegaron", "cerro", "El cerro", "al cerro", "Desde arriba se ve todo", "cda", "El CDA", "al CDA", "Palos y tercer tiempo", "wendys", "KFC", "al KFC", "Otro bajón", "streat", "Streat", "al Streat", "Hamburguesa y descanso", "burger_king", "Burger", "al Burger", "Hamburguesa y descanso",
            "portal", "El Portal", "al Portal", "Vitrinear a las 5 AM", "after", "El after", "al after", "Beerpong y baile", "pumptrack", "Pumptrack", "al pumptrack", "Mala idea, buena historia", "rotonda", "La rotonda", "a la rotonda", "Todos los caminos llevan ahí" };
        // las dos de siempre y el resto, que se turna. Con "|" se ofrece la más cercana
        static readonly string[] Fijas = { "mcdonalds|carrito_tia", "copec_pronto|copec_dehesa|copec_trapenses" }, Otras = { "liquidos", "cerro", "cda|cancha_cda", "portal", "farmacia|farmacia_turno", "streat|wendys|burger_king", "flannerys|uncle_fletch", "pumptrack|padel", "paseo_trapenses|vivo|pie_andino_mall", "clinica", "shell_trapenses|shell_pie_andino|la_petro", "brunapoli|minimarket_huinganal" };
        /// <summary>Lugares de esta noche que no están en el mapa y dónde quedan (el after). Los cuenta la sala: Punto con B = 5.</summary>
        public static readonly Dictionary<string, V3> DeEstaNoche = new Dictionary<string, V3>();
        const float YaEstoy = 40f, MuyLejos = 650f;

        public static Destino De(string clave, IMundo w, Catalogo f)
        {
            Destino d = new Destino { Clave = clave ?? "", Nombre = "", Hacia = "", Pista = "", Icono = "pin" }; if (d.Clave == "") { d.Nombre = "Cada uno a la suya"; d.Hacia = "a la suya"; d.Icono = "equis"; return d; } int k = d.Clave.IndexOf(':'); string t = k < 0 ? "" : d.Clave.Substring(0, k), id = d.Clave.Substring(k + 1);
            if (t == "lugar")
            {
                Lugar l = w != null ? w.BuscarLugar(id) : null; d.Nombre = l != null ? l.Nombre : Kit.Primera(id.Replace('_', ' ')); d.Hacia = "a " + d.Nombre; d.Pista = "Una parada"; d.Icono = Dibujos.DeLugar(l); V3 esta; if (l != null) d.Pos = l.Entrada; else if (DeEstaNoche.TryGetValue(d.Clave, out esta)) { d.Pos = esta.XZ; d.Icono = "disco"; }
                for (int i = 0; i < Sabidos.Length; i += 4) if (Sabidos[i] == id) { d.Nombre = Sabidos[i + 1]; d.Hacia = Sabidos[i + 2]; d.Pista = Sabidos[i + 3]; break; } return d;
            }
            if (t == "casa")
            {
                CasaAmigo c = w != null ? w.BuscarCasa(id) : null; d.Casa = true; d.Icono = "casa"; d.Dueno = f != null ? f.Jugable(id.ToLowerInvariant()) : null; string n = d.Dueno != null ? d.Dueno.Nombre : Kit.Primera(id); d.Nombre = "Donde " + n; d.Hacia = "donde " + n;
                if (c != null) { d.Pos = c.Reja; d.Lejos = c.Lejos || c.Afuera; d.Pista = c.Calle; } return d;
            }
            d.Nombre = d.Clave; d.Hacia = d.Clave; return d;
        }
        static void Cercano(List<Destino> r, IMundo w, Catalogo f, string grupo, V2 yo, ICollection<string> fui, float tope)
        {
            string mejor = null; float md = tope; foreach (string id in grupo.Split('|')) { Lugar l = w.BuscarLugar(id); if (l == null || fui.Contains("lugar:" + id)) continue; float d = V2.Dist(l.Entrada, yo); if (d < YaEstoy) return; if (d < md) { md = d; mejor = "lugar:" + id; } }
            if (mejor == null) return; foreach (Destino x in r) if (x.Clave == mejor) return; r.Add(De(mejor, w, f));
        }
        /// <summary>
        /// Lo que se ofrece al votar: paradas (cuantas) y 4 casas (la mía primero, después las de los que juegan). Siempre van el McDo, la Copec más cercana y el after si se sabe dónde es; el resto cambia cada noche y en cada votación.
        /// No ofrece donde ya estoy parado ni donde ya pasé. A los que votan al mismo tiempo desde el mismo lugar les salen las mismas.
        /// </summary>
        public static List<Destino> Opciones(IMundo w, Catalogo f, EstadoRun run, FichaJugable mia, V2 yo, int cuantas, int vuelta, ICollection<string> fui)
        {
            List<Destino> r = new List<Destino>(); foreach (string g in Fijas) Cercano(r, w, f, g, yo, fui, 1e9f); foreach (string k in DeEstaNoche.Keys) if (r.Count < cuantas && V2.Dist(DeEstaNoche[k].XZ, yo) > YaEstoy && !fui.Contains(k)) r.Add(De(k, w, f));
            List<string> otras = new List<string>(Otras); new Azar(run.Semilla * 31 + vuelta).Barajar(otras); for (int v = 0; v < 2; v++) foreach (string g in otras) if (r.Count < cuantas) Cercano(r, w, f, g, yo, fui, v == 0 ? MuyLejos : 1e9f);
            int p = r.Count; List<string> casas = new List<string>(); if (mia != null) casas.Add(mia.Id); foreach (JugadorRun j in run.Jugadores) if (!j.EsBot && !casas.Contains(j.Ficha)) casas.Add(j.Ficha); foreach (string s in new[] { "abdo", "lillo", "pepo", "pablo", "tala", "prato" }) if (!casas.Contains(s)) casas.Add(s);
            foreach (string s in casas) { if (r.Count - p >= 4) break; if (w.BuscarCasa(s) == null) continue; Destino d = De("casa:" + s, w, f); if (mia != null && s == mia.Id) { d.Nombre = "A mi casa"; d.Hacia = "a su casa"; } r.Add(d); } return r;
        }
    }
}
