using System;
using System.Collections.Generic;

namespace Cande.Amanecer
{
    /// <summary>Qué maqueta le toca a cada final y cómo se arma. Sin Unity.</summary>
    public static class Amaneceres
    {
        /// <summary>Peinados y cosas de cada amigo, de la sección [amigos].</summary>
        static readonly Dictionary<string, Rasgos> rasgos = new Dictionary<string, Rasgos>();
        public static Dictionary<string, Maqueta> Cargar(string texto, Catalogo cat)
        {
            List<Rasgos> l = new List<Rasgos>(); Dictionary<string, Maqueta> r = Maqueta.Leer(texto, l); lock (rasgos) { rasgos.Clear(); foreach (Rasgos x in l) { FichaJugable f = cat != null ? cat.Jugable(x.Id) : null; if (f != null) { x.Piel = Rasgos.Hex(f.ColorPelaje, x.Piel); x.Sec = Rasgos.Hex(f.ColorSecundario, x.Sec); } rasgos[x.Id] = x; } } return r;
        }
        public static Rasgos De(FichaJugable f) { lock (rasgos) { Rasgos r; if (rasgos.TryGetValue(f.Id, out r)) return r; return new Rasgos { Id = f.Id, Piel = Rasgos.Hex(f.ColorPelaje, 0xC98F5A), Sec = Rasgos.Hex(f.ColorSecundario, 0xE8D2B0) }; } }
        public static int Indice(Catalogo c, string id) { FichaJugable f = c != null ? c.Jugable(id) : null; return f != null ? f.Indice : -1; }
        /// <summary>monitos: índices del catálogo, en orden de importancia: el primero se queda con la mejor cama.</summary>
        public static Escena Construir(Maqueta m, Catalogo cat, IList<int> monitos, bool hornear = true)
        {
            List<Rasgos> q = new List<Rasgos>(), resto = new List<Rasgos>(); if (monitos != null) foreach (int i in monitos) if (i >= 0 && i < cat.Jugables.Count && q.Count < 8) q.Add(De(cat.Jugables[i])); int sal = m.Id.Length * 3; for (int i = 0; i < cat.Jugables.Count; i++) { FichaJugable f = cat.Jugables[(i * 5 + sal) % cat.Jugables.Count]; Rasgos r = De(f); if (f.Id != m.Id && !q.Contains(r) && !resto.Contains(r)) resto.Add(r); }
            return Escena.Hacer(m, q, resto, hornear);
        }
    }
}
