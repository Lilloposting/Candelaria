using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using Cande.Amanecer;

namespace Cande.Ver
{
    /// <summary>dotnet run -- carpetaRecursos carpetaSalida [ids separados por coma o *] [k 0..1] [monitos extra] [corrimiento]. Deja un .bin por malla y un .json por maqueta. Con "validar" en vez de los ids solo revisa los datos.</summary>
    public static class Programa
    {
        static string N(float f) { return f.ToString("0.#####", CultureInfo.InvariantCulture); }
        static string L(IEnumerable<float> f) { StringBuilder s = new StringBuilder("["); foreach (float x in f) { if (s.Length > 1) s.Append(','); s.Append(N(x)); } return s.Append(']').ToString(); }
        static long bytes; static Stream sal;
        static string Malla(Barro b, Marco m, float ve = 1f)
        {
            long a = sal.Position; BinaryWriter w = new BinaryWriter(sal); for (int i = 0; i < b.Nv; i++) { VertAma v = b.V[i]; w.Write(v.X); w.Write(v.Y); w.Write(v.Z); w.Write(v.N); w.Write(v.C); w.Write(v.M); } for (int i = 0; i < b.Ni; i++) w.Write(b.I[i]); w.Flush();
            return "{\"a\":" + a + ",\"nv\":" + b.Nv + ",\"ni\":" + b.Ni + ",\"m\":" + L(new[] { m.X.X, m.X.Y, m.X.Z, 0, m.Y.X, m.Y.Y, m.Y.Z, 0, m.Z.X, m.Z.Y, m.Z.Z, 0, m.O.X, m.O.Y, m.O.Z, 1 }) + "}";
        }
        /// <summary>Cada amigo con su casa, cada final con su lugar, textos que caben y ningún objeto inventado.</summary>
        static int Validar(Dictionary<string, Maqueta> todas, Catalogo cat)
        {
            int malos = 0; Action<bool, string> pide = (b, s) => { if (!b) { malos++; Console.WriteLine("MAL " + s); } }; foreach (FichaJugable f in cat.Jugables) { pide(todas.ContainsKey(f.Id), "sin casa: " + f.Id); pide(Amaneceres.IdFicha(cat, f.Nombre.ToUpperInvariant()) == f.Id, "no se reconoce el nombre de " + f.Id); Maqueta m; if (todas.TryGetValue(f.Id, out m)) pide(m.TituloVisita != "" && m.BajadaVisita != "", "sin texto de visita: " + f.Id); }
            foreach (string id in new[] { "donde_una_mina", "after", "copec", "mcdo", "banca", "calle", "vieja", "preso", "noqueado", "mapocho", "cana_mortal" }) pide(todas.ContainsKey(id), "sin lugar: " + id); string[] v = { "mi_casa", "prato", "prato", "casabdo", "", "abdo", "playa_de_aro", "", "lillo", "mayonesa", "", "tala", "donde_pepo", "", "pepo", "todos_juntos", "ian", "ian", "copec", "tala", "copec", "mi_casa_lejos", "", "maluk" }; for (int i = 0; i < v.Length; i += 3) { Maqueta m = Amaneceres.Elegir(todas, v[i], v[i + 1], "maluk"); pide(m != null && m.Id == v[i + 2], v[i] + " fue a dar a " + (m != null ? m.Id : "nada")); }
            foreach (Maqueta m in todas.Values) { int n = 0; foreach (string l in m.Lineas) { string q = Arg.Leer(l).Que; if (!Objetos.Tabla.ContainsKey(q)) pide(false, m.Id + " pide un objeto que no existe: " + q); else n++; } pide(n >= 6, m.Id + " tiene pocos objetos: " + n); pide(m.Sitios.Count > 0, m.Id + " no tiene dónde dormir"); pide(m.Titulo != "" && m.Titulo.Length <= 34 && m.TituloVisita.Length <= 34, m.Id + " título de " + m.Titulo.Length + " y " + m.TituloVisita.Length); pide(m.Bajada != "" && m.Bajada.Length <= 100 && m.BajadaVisita.Length <= 100, m.Id + " bajada de " + m.Bajada.Length + " y " + m.BajadaVisita.Length); foreach (string l in m.Sitios) pide(Array.IndexOf(Dormilon.Poses, Arg.Leer(l).Que) >= 0, m.Id + " tiene una pose rara: " + l); }
            Console.WriteLine(todas.Count + " maquetas, " + Objetos.Tabla.Count + " objetos en el catálogo, " + malos + " problemas"); return malos == 0 ? 0 : 1;
        }
        public static int Main(string[] g)
        {
            Catalogo cat = Catalogo.Leer(File.ReadAllText(Path.Combine(g[0], "Datos/personajes.json"))); Dictionary<string, Maqueta> todas = Amaneceres.Cargar(File.ReadAllText(Path.Combine(g[0], "Datos/amaneceres.txt")), cat); string cual = g.Length > 2 ? g[2] : "*"; float k = g.Length > 3 ? Arg.Num(g[3]) : 0.5f; int extra = g.Length > 4 ? int.Parse(g[4]) : 0; float corre = g.Length > 5 ? Arg.Num(g[5]) : 0f;
            if (cual == "validar") return Validar(todas, cat); Directory.CreateDirectory(g[1]); int malos = 0; foreach (Maqueta m in todas.Values)
            {
                if (cual != "*" && Array.IndexOf(cual.Split(','), m.Id) < 0) continue; Stopwatch t = Stopwatch.StartNew(); List<int> quien = new List<int>(); int d = Amaneceres.Indice(cat, m.Id); quien.Add(d >= 0 ? d : (m.Id.Length * 7 + m.Id[0]) % cat.Jugables.Count); for (int i = 0; i < extra; i++) quien.Add((quien[0] + 5 + i * 3) % cat.Jugables.Count);
                Escena e = Amaneceres.Construir(m, cat, quien, false); long t1 = t.ElapsedMilliseconds; e.Cocer(); long t2 = t.ElapsedMilliseconds; e.Pelaje(7); float seg = k * 9f; V3 ojo, meta; float fov; e.Camara(k, corre, out ojo, out meta, out fov);
                sal = File.Create(Path.Combine(g[1], m.Id + ".bin")); StringBuilder s = new StringBuilder("{\"id\":\"" + m.Id + "\",\"titulo\":\"" + m.Titulo.Replace("\"", "\\\"") + "\",\"bajada\":\"" + m.Bajada.Replace("\"", "\\\"") + "\",\"hora\":\"" + m.Hora + "\",\"fondo\":" + Malla(e.Fondo, Marco.Suelto) + ",\"haz\":" + Malla(e.Haz, Marco.Suelto) + ",\"mallas\":[" + Malla(e.Fijo, Marco.Suelto)); int nv = e.Fijo.Nv; foreach (Pieza p in e.Fijo.Piezas) if (p.Visible(k)) { s.Append(',').Append(Malla(p.Malla, p.En(seg, e.Giro(k)))); nv += p.Malla.Nv; }
                LuzEscena z = e.Luz; s.Append("],\"ojo\":" + L(new[] { ojo.X, ojo.Y, ojo.Z }) + ",\"meta\":" + L(new[] { meta.X, meta.Y, meta.Z }) + ",\"fov\":" + N(fov) + ",\"u\":{\"_AmaSolDir\":" + L(z.SolDir) + ",\"_AmaSolCol\":" + L(z.SolCol) + ",\"_AmaVen\":" + L(z.Ven) + ",\"_AmaVenB\":" + L(z.VenB) + ",\"_AmaVenC\":" + L(z.VenC) + ",\"_AmaCielo\":" + L(z.Cielo) + ",\"_AmaPiso\":" + L(z.Piso)); for (int i = 0; i < 3; i++) s.Append(",\"_AmaLuz" + i + "\":" + L(z.Luz[i]) + ",\"_AmaLuzC" + i + "\":" + L(z.LuzC[i])); s.Append(",\"_AmaReloj\":" + L(new[] { seg, k, 1f, 0f }) + "}}"); sal.Close(); File.WriteAllText(Path.Combine(g[1], m.Id + ".json"), s.ToString());
                Console.WriteLine(m.Id.PadRight(14) + " armar " + t1 + " ms, hornear " + (t2 - t1) + " ms, " + nv + " vertices, " + e.Fijo.Piezas.Count + " piezas" + (e.Faltan.Count > 0 ? "  FALTAN: " + string.Join(" ", e.Faltan) : "")); malos += e.Faltan.Count;
            }
            return malos == 0 ? 0 : 1;
        }
    }
}
