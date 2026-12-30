using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using Cande.Amanecer;

namespace Cande.Ver
{
    /// <summary>dotnet run -- carpetaRecursos carpetaSalida [ids separados por coma o *] [k 0..1] [monitos extra] [corrimiento]. Deja un .bin por malla y un .json por maqueta.</summary>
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
        public static int Main(string[] g)
        {
            Catalogo cat = Catalogo.Leer(File.ReadAllText(Path.Combine(g[0], "Datos/personajes.json"))); Dictionary<string, Maqueta> todas = Amaneceres.Cargar(File.ReadAllText(Path.Combine(g[0], "Datos/amaneceres.txt")), cat); string cual = g.Length > 2 ? g[2] : "*"; float k = g.Length > 3 ? Arg.Num(g[3]) : 0.5f; int extra = g.Length > 4 ? int.Parse(g[4]) : 0; float corre = g.Length > 5 ? Arg.Num(g[5]) : 0f;
            Directory.CreateDirectory(g[1]); int malos = 0; foreach (Maqueta m in todas.Values)
            {
                if (cual != "*" && Array.IndexOf(cual.Split(','), m.Id) < 0) continue; Stopwatch t = Stopwatch.StartNew(); List<int> quien = new List<int>(); int d = Amaneceres.Indice(cat, m.Id); quien.Add(d >= 0 ? d : (m.Id.Length * 7 + m.Id[0]) % cat.Jugables.Count); for (int i = 0; i < extra; i++) quien.Add((quien[0] + 5 + i * 3) % cat.Jugables.Count);
                Escena e = Amaneceres.Construir(m, cat, quien, false); long t1 = t.ElapsedMilliseconds; e.Cocer(); long t2 = t.ElapsedMilliseconds; foreach (Pieza p in e.Fijo.Piezas) p.Malla.Pelaje(7); e.Fijo.Pelaje(7); float seg = k * 9f; V3 ojo, meta; float fov; e.Camara(k, corre, out ojo, out meta, out fov);
                sal = File.Create(Path.Combine(g[1], m.Id + ".bin")); StringBuilder s = new StringBuilder("{\"id\":\"" + m.Id + "\",\"titulo\":\"" + m.Titulo.Replace("\"", "\\\"") + "\",\"bajada\":\"" + m.Bajada.Replace("\"", "\\\"") + "\",\"fondo\":" + Malla(e.Fondo, Marco.Suelto) + ",\"haz\":" + Malla(e.Haz, Marco.Suelto) + ",\"mallas\":[" + Malla(e.Fijo, Marco.Suelto)); int nv = e.Fijo.Nv; foreach (Pieza p in e.Fijo.Piezas) if (p.Visible(k)) { s.Append(',').Append(Malla(p.Malla, p.En(seg, e.Giro(k)))); nv += p.Malla.Nv; }
                LuzEscena z = e.Luz; s.Append("],\"ojo\":" + L(new[] { ojo.X, ojo.Y, ojo.Z }) + ",\"meta\":" + L(new[] { meta.X, meta.Y, meta.Z }) + ",\"fov\":" + N(fov) + ",\"u\":{\"_AmaSolDir\":" + L(z.SolDir) + ",\"_AmaSolCol\":" + L(z.SolCol) + ",\"_AmaVen\":" + L(z.Ven) + ",\"_AmaVenB\":" + L(z.VenB) + ",\"_AmaVenC\":" + L(z.VenC) + ",\"_AmaCielo\":" + L(z.Cielo) + ",\"_AmaPiso\":" + L(z.Piso)); for (int i = 0; i < 3; i++) s.Append(",\"_AmaLuz" + i + "\":" + L(z.Luz[i]) + ",\"_AmaLuzC" + i + "\":" + L(z.LuzC[i])); s.Append(",\"_AmaReloj\":" + L(new[] { seg, k, 1f, 0f }) + "}}"); sal.Close(); File.WriteAllText(Path.Combine(g[1], m.Id + ".json"), s.ToString());
                Console.WriteLine(m.Id.PadRight(14) + " armar " + t1 + " ms, hornear " + (t2 - t1) + " ms, " + nv + " vertices, " + e.Fijo.Piezas.Count + " piezas" + (e.Faltan.Count > 0 ? "  FALTAN: " + string.Join(" ", e.Faltan) : "")); malos += e.Faltan.Count;
            }
            return malos == 0 ? 0 : 1;
        }
    }
}
