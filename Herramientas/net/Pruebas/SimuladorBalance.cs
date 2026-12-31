using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Cande.Pruebas
{
    /// <summary>
    /// Juega noches completas solo con la máquina y cuenta en qué termina cada amigo, solo o en grupo de 4. Usa todas las reglas del juego (FabricaSala) en el pueblo de verdad.
    ///   CANDE_NOCHES=200 dotnet run --project Pruebas.csproj -v q -- balance        (200 noches solo por amigo, y las mismas en grupos de 4)
    /// Meta de FINALES.md: el porcentaje de finales buenos de cada amigo a menos de 8 puntos del promedio.
    /// </summary>
    public static class SimuladorBalance
    {
        public const float Meta = 8f, MaxMinutos = 25f;
        public sealed class Resultado
        {
            public string Ficha = ""; public int Noches, Buenos, Regulares, Malos, Puntos; public double Minutos; public readonly Dictionary<string, int> Finales = new Dictionary<string, int>();
            public float Bueno { get { return Noches > 0 ? 100f * Buenos / Noches : 0f; } }
            /// <summary>Margen de error (95%) de ese porcentaje, en puntos.</summary>
            public float Margen { get { float n = Noches + 4f, p = (Buenos + 2f) / n; return 196f * (float)Math.Sqrt(p * (1f - p) / n); } }
        }
        public sealed class Informe { public readonly List<Resultado> Amigos = new List<Resultado>(); public float Promedio; public Resultado Peor; public float Diferencia; public string Titulo = "", Tabla = ""; }

        public static IMundo Mundo() { return Simulador.Mundo(); }
        public static Sala Nueva(IMundo mundo, int semilla) { return FabricaSala.Nueva(mundo, EnHub.Fichas(), semilla); }
        /// <summary>Una noche de ese grupo, sin nadie más. Devuelve el final de cada uno, en el mismo orden ("" si se pasó de la hora).</summary>
        public static string[] Noche(IMundo mundo, string[] grupo, int semilla, out float minutos, out int[] puntos, Action<Sala> alTerminar = null)
        {
            Sala s = Nueva(mundo, semilla); for (int i = 0; i < grupo.Length; i++) { s.Entrar(grupo[i], true); s.Asientos[i].Ficha = grupo[i]; } s.Run.Opciones["amigos"] = 0f; s.DuracionIntro = 0f; s.Empezar(semilla);
            int max = (int)(MaxMinutos * 60f * Reglas.Hz), n = 0; while (s.Fase != Fase.Final && n < max) { s.Avanzar(); n++; }
            string[] r = new string[grupo.Length]; puntos = new int[grupo.Length]; minutos = n * Reglas.Dt / 60f; for (int i = 0; i < grupo.Length; i++) { Monito m = s.Buscar(s.Asientos[i].MonitoId) as Monito; r[i] = m != null && m.Llego ? m.Final : ""; if (r[i] != "") puntos[i] = Finales.Puntos(Finales.Buscar(r[i]), m.Donde, mundo); }
            if (alTerminar != null) alTerminar(s); return r;
        }
        /// <summary>Muchas noches en paralelo. cuantos = 1 (solo) o más (grupos al azar en que cada amigo sale parecido número de veces).</summary>
        public static Informe Correr(int cuantos, int noches, int semilla = 1000, IList<string> quienes = null)
        {
            List<string> ids = new List<string>(); foreach (FichaJugable f in EnHub.Fichas().Jugables) if (quienes == null || quienes.Contains(f.Id)) ids.Add(f.Id);
            List<string[]> grupos = new List<string[]>(); Azar az = new Azar(semilla); for (int v = 0; v < noches; v++) { if (cuantos == 1) { foreach (string i in ids) grupos.Add(new[] { i }); continue; } List<string> l = new List<string>(ids); az.Barajar(l); for (int i = 0; i + cuantos <= l.Count; i += cuantos) grupos.Add(l.GetRange(i, cuantos).ToArray()); }
            Dictionary<string, Resultado> d = new Dictionary<string, Resultado>(); foreach (string i in ids) d[i] = new Resultado { Ficha = i };
            using (ThreadLocal<IMundo> w = new ThreadLocal<IMundo>(Mundo)) Parallel.For(0, grupos.Count, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 1) }, k =>
            {
                float min; int[] p; string[] r = Noche(w.Value, grupos[k], semilla + 1 + k, out min, out p); lock (d) for (int i = 0; i < r.Length; i++)
                    { Resultado x = d[grupos[k][i]]; x.Noches++; x.Minutos += min; x.Puntos += p[i]; FichaFinal f = Finales.Buscar(r[i]); if (f != null && f.Bueno) x.Buenos++; else if (f != null && f.Tipo == TipoFinal.Regular) x.Regulares++; else x.Malos++; string q = f != null ? f.Id : "sin final"; int n; x.Finales.TryGetValue(q, out n); x.Finales[q] = n + 1; }
            });
            Informe o = new Informe { Titulo = cuantos == 1 ? "Solo" : "En grupo de " + cuantos }; int b = 0, t = 0; foreach (string i in ids) { o.Amigos.Add(d[i]); b += d[i].Buenos; t += d[i].Noches; } o.Promedio = t > 0 ? 100f * b / t : 0f; foreach (Resultado x in o.Amigos) { float q = Math.Abs(x.Bueno - o.Promedio); if (o.Peor == null || q > o.Diferencia) { o.Peor = x; o.Diferencia = q; } }
            o.Tabla = Escribir(o); return o;
        }
        static string Escribir(Informe o)
        {
            StringBuilder b = new StringBuilder(); Dictionary<string, int> todos = new Dictionary<string, int>(); int t = 0, re = 0, ma = 0; double min = 0; List<Resultado> l = new List<Resultado>(o.Amigos); l.Sort((x, y) => y.Bueno.CompareTo(x.Bueno)); foreach (Resultado r in l) { t += r.Noches; re += r.Regulares; ma += r.Malos; min += r.Minutos; foreach (KeyValuePair<string, int> k in r.Finales) { int n; todos.TryGetValue(k.Key, out n); todos[k.Key] = n + k.Value; } }
            b.AppendLine(o.Titulo + ": " + o.Promedio.ToString("0.0") + "% buenos, " + (100f * re / Math.Max(1, t)).ToString("0.0") + "% regulares, " + (100f * ma / Math.Max(1, t)).ToString("0.0") + "% malos, " + (min / Math.Max(1, t)).ToString("0.0") + " min por noche");
            foreach (Resultado r in l) b.AppendLine("  " + r.Ficha.PadRight(10) + r.Bueno.ToString("0.0").PadLeft(6) + "%  " + (r.Bueno - o.Promedio).ToString("+0.0;-0.0").PadLeft(6) + "  (±" + r.Margen.ToString("0") + ")  puntos " + (r.Puntos / (float)Math.Max(1, r.Noches)).ToString("0.00") + "  " + Mejores(r.Finales, r.Noches));
            b.AppendLine("  todos: " + Mejores(todos, t, 30)); return b.ToString();
        }
        static string Mejores(Dictionary<string, int> d, int total, int max = 5) { List<KeyValuePair<string, int>> l = new List<KeyValuePair<string, int>>(d); l.Sort((x, y) => y.Value.CompareTo(x.Value)); string s = ""; for (int i = 0; i < l.Count && i < max; i++) s += (i > 0 ? ", " : "") + l[i].Key + " " + (100f * l[i].Value / Math.Max(1, total)).ToString("0") + "%"; return s; }
    }

    static class PruebaBalance
    {
        /// <summary>Con CANDE_NOCHES grande revisa la meta de balance; en la corrida normal solo que el simulador ande.</summary>
        [Prueba] static void FinalesParejos()
        {
            string v = Environment.GetEnvironmentVariable("CANDE_NOCHES"); int noches; if (!int.TryParse(v, out noches) || noches < 1) noches = 0; string uno = Environment.GetEnvironmentVariable("CANDE_AMIGOS"); string[] quienes = string.IsNullOrEmpty(uno) ? null : uno.Split(',');
            if (noches == 0) { SimuladorBalance.Informe i = SimuladorBalance.Correr(1, 1, 77, new[] { "ian", "abdo" }), g = SimuladorBalance.Correr(4, 1, 78, new[] { "ian", "abdo", "pablo", "prato" }); Ver.Si(i.Amigos.Count == 2 && g.Amigos.Count == 4 && g.Amigos.TrueForAll(x => x.Noches == 1), "juega las noches"); foreach (SimuladorBalance.Informe x in new[] { i, g }) foreach (SimuladorBalance.Resultado r in x.Amigos) Ver.Si(!r.Finales.ContainsKey("sin final"), "todos terminan: " + r.Ficha); return; }
            string tabla = Environment.GetEnvironmentVariable("CANDE_SUENO"); if (!string.IsNullOrEmpty(tabla)) { Balance.Ensayo = new Dictionary<string, float>(); foreach (string p in tabla.Split(',')) { string[] q = p.Split(':'); Balance.Ensayo[q[0]] = float.Parse(q[1], System.Globalization.CultureInfo.InvariantCulture); } }          // para probar a mano: ian:1.1,tala:0.8
            int vueltas; if (int.TryParse(Environment.GetEnvironmentVariable("CANDE_CALIBRAR"), out vueltas) && vueltas > 0) { Calibrar(vueltas, noches); return; }
            List<string> mal = new List<string>(); string cual = Environment.GetEnvironmentVariable("CANDE_GRUPO"); foreach (int n in string.IsNullOrEmpty(cual) ? new[] { 1, 4 } : new[] { int.Parse(cual) }) { SimuladorBalance.Informe i = SimuladorBalance.Correr(n, noches, 1000, quienes); Console.WriteLine(i.Tabla); foreach (SimuladorBalance.Resultado r in i.Amigos) if (Math.Abs(r.Bueno - i.Promedio) - r.Margen > SimuladorBalance.Meta) mal.Add(i.Titulo + " " + r.Ficha + " " + (r.Bueno - i.Promedio).ToString("+0;-0")); }
            Ver.Si(mal.Count == 0, "fuera de la meta de " + SimuladorBalance.Meta + " puntos: " + string.Join(", ", mal));
        }
        /// <summary>Busca la tabla de Balance.Sueno: en cada vuelta juega solo y en grupo, y al que le va mal le da menos sueño. Imprime la tabla lista para pegar.</summary>
        static void Calibrar(int vueltas, int noches)
        {
            Dictionary<string, float> t = new Dictionary<string, float>(); foreach (FichaJugable f in EnHub.Fichas().Jugables) t[f.Id] = Balance.Sueno(f.Id);
            for (int v = 0; v < vueltas; v++)
            {
                Balance.Ensayo = new Dictionary<string, float>(t); SimuladorBalance.Informe a = SimuladorBalance.Correr(4, noches, 5000 + v * 10000), b = SimuladorBalance.Correr(1, Math.Max(1, noches / 2), 9000 + v * 10000); float peor = 0f; string que = "";
                foreach (SimuladorBalance.Resultado r in a.Amigos) { SimuladorBalance.Resultado q = b.Amigos.Find(x => x.Ficha == r.Ficha); float d = ((r.Bueno - a.Promedio) * 2f + (q.Bueno - b.Promedio)) / 3f; if (Math.Abs(d) > peor) { peor = Math.Abs(d); que = r.Ficha; } t[r.Ficha] = Mate.Limitar(t[r.Ficha] * (1f + d * 0.007f / (1f + v * 0.35f)), 0.55f, 1.4f); }
                Console.WriteLine("vuelta " + (v + 1) + ": promedio " + a.Promedio.ToString("0.0") + " en grupo, " + b.Promedio.ToString("0.0") + " solo; el más lejos es " + que + " con " + peor.ToString("0.0")); string s = "            "; foreach (KeyValuePair<string, float> k in t) s += "{ \"" + k.Key + "\", " + k.Value.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture) + "f }, "; Console.WriteLine(s);
            }
            Balance.Ensayo = null;
        }
    }
}
