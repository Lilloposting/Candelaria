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
            "liquidos", "Líquidos", "a Líquidos", "Cierra en un minuto", "botilleria", "Líquidos", "a Líquidos", "Cierra en un minuto", "plaza_mano", "La plaza", "a la plaza", "Hacer mano, el Tuto conversa", "plaza", "La plaza", "a la plaza", "Hacer mano, el Tuto conversa",
            "farmacia", "Farmacia", "a la farmacia", "Cura lo que te pegaron", "cerro", "El cerro", "al cerro", "Desde arriba se ve todo", "cda", "El CDA", "al CDA", "Palos y tercer tiempo", "wendys", "KFC", "al KFC", "Otro bajón", "streat", "Streat", "al Streat", "Hamburguesa y descanso", "burger_king", "Burger", "al Burger", "Hamburguesa y descanso",
            "portal", "El Portal", "al Portal", "Vitrinear a las 5 AM", "after", "El after", "al after", "Beerpong y baile", "pumptrack", "Pumptrack", "al pumptrack", "Mala idea, buena historia", "rotonda", "La rotonda", "a la rotonda", "Todos los caminos llevan ahí" };
        static readonly string[] Paradas = { "mcdonalds", "copec_pronto|copec_dehesa|copec_trapenses", "liquidos|botilleria", "plaza_mano|plaza", "after", "farmacia", "cerro", "cda" };

        public static Destino De(string clave, IMundo w, Catalogo f)
        {
            Destino d = new Destino { Clave = clave ?? "", Nombre = "", Hacia = "", Pista = "", Icono = "pin" }; if (d.Clave == "") { d.Nombre = "Cada uno a la suya"; d.Hacia = "a la suya"; d.Icono = "equis"; return d; } int k = d.Clave.IndexOf(':'); string t = k < 0 ? "" : d.Clave.Substring(0, k), id = d.Clave.Substring(k + 1);
            if (t == "lugar")
            {
                Lugar l = w != null ? w.BuscarLugar(id) : null; d.Nombre = l != null ? l.Nombre : Kit.Primera(id.Replace('_', ' ')); d.Hacia = "a " + d.Nombre; d.Pista = "Una parada"; d.Icono = Dibujos.DeLugar(l); if (l != null) d.Pos = l.Entrada;
                for (int i = 0; i < Sabidos.Length; i += 4) if (Sabidos[i] == id) { d.Nombre = Sabidos[i + 1]; d.Hacia = Sabidos[i + 2]; d.Pista = Sabidos[i + 3]; break; } return d;
            }
            if (t == "casa")
            {
                CasaAmigo c = w != null ? w.BuscarCasa(id) : null; d.Casa = true; d.Icono = "casa"; d.Dueno = f != null ? f.Jugable(id.ToLowerInvariant()) : null; string n = d.Dueno != null ? d.Dueno.Nombre : Kit.Primera(id); d.Nombre = "Donde " + n; d.Hacia = "donde " + n;
                if (c != null) { d.Pos = c.Reja; d.Lejos = c.Lejos || c.Afuera; d.Pista = c.Calle; } return d;
            }
            d.Nombre = d.Clave; d.Hacia = d.Clave; return d;
        }
        /// <summary>Lo que se ofrece al votar: hasta 4 paradas y 4 casas (la mía primero, después las de los que juegan).</summary>
        public static List<Destino> Opciones(IMundo w, Catalogo f, EstadoRun run, FichaJugable mia, V2 yo)
        {
            List<Destino> r = new List<Destino>(); foreach (string grupo in Paradas) { if (r.Count >= 4) break; string mejor = null; float md = 1e9f; foreach (string id in grupo.Split('|')) { Lugar l = w.BuscarLugar(id); if (l == null) continue; float d = V2.Dist(l.Entrada, yo); if (d < md) { md = d; mejor = id; } } if (mejor != null) r.Add(De("lugar:" + mejor, w, f)); }
            int p = r.Count; List<string> casas = new List<string>(); if (mia != null) casas.Add(mia.Id); foreach (JugadorRun j in run.Jugadores) if (!j.EsBot && !casas.Contains(j.Ficha)) casas.Add(j.Ficha); foreach (string s in new[] { "abdo", "lillo", "pepo", "pablo", "tala", "prato" }) if (!casas.Contains(s)) casas.Add(s);
            foreach (string s in casas) { if (r.Count - p >= 4) break; if (w.BuscarCasa(s) == null) continue; Destino d = De("casa:" + s, w, f); if (mia != null && s == mia.Id) { d.Nombre = "A mi casa"; d.Hacia = "a su casa"; } r.Add(d); } return r;
        }
    }
}
