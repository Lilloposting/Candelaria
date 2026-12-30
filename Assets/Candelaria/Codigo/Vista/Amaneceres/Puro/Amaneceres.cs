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
        /// <summary>Finales que pasan en la casa de alguien fijo.</summary>
        static readonly string[] Fijas = { "casabdo", "abdo", "playa_de_aro", "lillo", "mayonesa", "tala", "donde_pepo", "pepo" };
        /// <summary>La maqueta de un final: la suya si es un lugar, si no la de la casa, si no la del que durmió. null si no hay ninguna.</summary>
        public static Maqueta Elegir(Dictionary<string, Maqueta> todas, string final, string casa, string quien)
        {
            Maqueta m; final = final ?? ""; if (final != "" && todas.TryGetValue(final, out m)) return m; if (!string.IsNullOrEmpty(casa) && todas.TryGetValue(casa, out m)) return m; int i = Array.IndexOf(Fijas, final); if (i >= 0 && todas.TryGetValue(Fijas[i | 1], out m)) return m; if (!string.IsNullOrEmpty(quien) && todas.TryGetValue(quien, out m)) return m; return todas.TryGetValue("calle", out m) ? m : null;
        }
        static string Pelado(string s) { System.Text.StringBuilder b = new System.Text.StringBuilder(); foreach (char c in (s ?? "").Trim().ToLowerInvariant().Normalize(System.Text.NormalizationForm.FormD)) if (System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c) != System.Globalization.UnicodeCategory.NonSpacingMark) b.Append(c == ' ' ? '_' : c); return b.ToString(); }
        /// <summary>Id de ficha a partir de un id, nombre o apodo. "" si no es de nadie.</summary>
        public static string IdFicha(Catalogo c, string quien) { if (c == null || string.IsNullOrEmpty(quien)) return ""; if (c.Jugable(quien) != null) return quien; string q = Pelado(quien); foreach (FichaJugable f in c.Jugables) if (f.Id == q || Pelado(f.Nombre) == q) return f.Id; foreach (FichaJugable f in c.Jugables) foreach (string a in f.Apodos) if (Pelado(a) == q) return f.Id; return ""; }
        public static int Indice(Catalogo c, string id) { FichaJugable f = c != null ? c.Jugable(id) : null; return f != null ? f.Indice : -1; }
        /// <summary>monitos: índices del catálogo, en orden de importancia: el primero se queda con la mejor cama. fuera: los que se sabe que durmieron en otra parte, para no ponerlos de relleno.</summary>
        public static Escena Construir(Maqueta m, Catalogo cat, IList<int> monitos, bool hornear = true, ICollection<int> fuera = null)
        {
            List<Rasgos> q = new List<Rasgos>(), resto = new List<Rasgos>(); if (monitos != null) foreach (int i in monitos) if (i >= 0 && i < cat.Jugables.Count && q.Count < 8) q.Add(De(cat.Jugables[i])); int sal = m.Id.Length * 3; for (int i = 0; i < cat.Jugables.Count; i++) { FichaJugable f = cat.Jugables[(i * 5 + sal) % cat.Jugables.Count]; Rasgos r = De(f); if (f.Id != m.Id && (fuera == null || !fuera.Contains(f.Indice)) && !q.Contains(r) && !resto.Contains(r)) resto.Add(r); }
            return Escena.Hacer(m, q, resto, hornear);
        }
    }
}
