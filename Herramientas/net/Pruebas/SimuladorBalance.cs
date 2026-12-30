using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Cande.Pruebas
{
    /// <summary>
    /// Juega noches completas solo con la máquina y cuenta en qué termina cada amigo, solo o en grupo de 4. Usa todas las reglas que haya en el Nucleo (FabricaSala, MapaPueblo y ModuloAmigos si ya están unidos);
    /// si falta la IA de los amigos, los mueve un caminante sencillo que solo sirve para probar el simulador.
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

        static readonly Assembly Nucleo = typeof(Sala).Assembly;
        public static bool ConIA { get { return Nucleo.GetType("Cande.ModuloAmigos") != null; } }
        /// <summary>El pueblo de verdad si ya está unido; si no, uno plano con casa para cada amigo.</summary>
        public static IMundo Mundo()
        {
            Type t = Nucleo.GetType("Cande.MapaPueblo"); string j = t != null ? EnHub.Archivo("Assets/Candelaria/Resources/Datos/mapa.json") : null; if (j != null) return (IMundo)t.GetMethod("Leer", new[] { typeof(string) }).Invoke(null, new object[] { j });
            MundoPlano w = new MundoPlano(); w.Casas.Clear(); int n = 0; foreach (FichaJugable f in EnHub.Fichas().Jugables) { V2 p = Mate.Dir(n * 0.262f) * (130f + n % 5 * 12f); w.Casas.Add(new CasaAmigo { Indice = n, Id = "casa_" + f.Id, Apodo = f.Id, Pos = p, Entrada = p, Reja = p, Tam = new V2(12, 10), Lejos = n % 6 == 5 }); n++; } return w;
        }
        public static Sala Nueva(IMundo mundo, int semilla)
        {
            Type t = Nucleo.GetType("Cande.FabricaSala"); MethodInfo f = t != null ? t.GetMethod("Nueva", new[] { typeof(IMundo), typeof(Catalogo), typeof(int) }) : null; Sala s = f != null ? (Sala)f.Invoke(null, new object[] { mundo, EnHub.Fichas(), semilla }) : new Sala(mundo, EnHub.Fichas(), semilla);
            if (!ConIA) s.Con(new Caminante()); if (s.Mod<ModuloFinales>() == null) s.Con(new ModuloFinales()); return s;
        }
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
            b.AppendLine(o.Titulo + ": " + o.Promedio.ToString("0.0") + "% buenos, " + (100f * re / Math.Max(1, t)).ToString("0.0") + "% regulares, " + (100f * ma / Math.Max(1, t)).ToString("0.0") + "% malos, " + (min / Math.Max(1, t)).ToString("0.0") + " min por noche" + (ConIA ? "" : " (con el caminante de prueba, no con la IA)"));
            foreach (Resultado r in l) b.AppendLine("  " + r.Ficha.PadRight(10) + r.Bueno.ToString("0.0").PadLeft(6) + "%  " + (r.Bueno - o.Promedio).ToString("+0.0;-0.0").PadLeft(6) + "  (±" + r.Margen.ToString("0") + ")  puntos " + (r.Puntos / (float)Math.Max(1, r.Noches)).ToString("0.00") + "  " + Mejores(r.Finales, r.Noches));
            b.AppendLine("  todos: " + Mejores(todos, t, 30)); return b.ToString();
        }
        static string Mejores(Dictionary<string, int> d, int total, int max = 5) { List<KeyValuePair<string, int>> l = new List<KeyValuePair<string, int>>(d); l.Sort((x, y) => y.Value.CompareTo(x.Value)); string s = ""; for (int i = 0; i < l.Count && i < max; i++) s += (i > 0 ? ", " : "") + l[i].Key + " " + (100f * l[i].Value / Math.Max(1, total)).ToString("0") + "%"; return s; }

        /// <summary>IA mínima para cuando no está ModuloAmigos: hace un par de paradas y se va a su casa, o a la de un amigo si la suya queda lejos.</summary>
        sealed class Caminante : Modulo
        {
            sealed class Idea { public readonly List<V2> Metas = new List<V2>(), Ruta = new List<V2>(); public readonly List<string> Que = new List<string>(); public int I, R; }
            public override void Tick(float dt)
            {
                foreach (Monito m in S.Monitos)
                {
                    if (m.Jugador >= 0 || !m.EnPie) continue; Idea d = m.Mente as Idea; if (d == null) m.Mente = d = Pensar(m); if (d.I >= d.Metas.Count) { m.Ent = new Entrada(); continue; } V2 p = m.Mov.Pos.XZ, meta = d.Metas[d.I];
                    if (V2.Dist(p, meta) < 3f) { string q = d.Que[d.I]; if (Cosas.Tipo(q) == "casa") { if (S.PuedeDormir(m)) S.Llegar(m, q); else S.Parada(m, "vuelta" + m.Paradas.Count); } else { S.Parada(m, q); S.Despabilar(m, 35f); if (S.Azar.Prob(0.04f)) S.Tumbar(m, null, "le buscaron pelea"); d.I++; } d.Ruta.Clear(); d.R = 0; continue; }
                    if (d.R >= d.Ruta.Count) { d.R = 0; if (!S.Mundo.Ruta(p, meta, d.Ruta, ModoRuta.Calle)) { d.Ruta.Clear(); d.Ruta.Add(meta); } } V2 v = d.Ruta[Math.Min(d.R, d.Ruta.Count - 1)] - p; if (v.Largo < 1.5f) { d.R++; continue; } m.Ent = new Entrada { Seq = (ushort)S.Tick, Mover = v.Normal, Rumbo = Mate.Rumbo(v), Botones = m.Mov.Pila > 40f ? Boton.Correr : Boton.Nada };
                }
            }
            Idea Pensar(Monito m)
            {
                Idea d = new Idea(); for (int i = 0, n = S.Azar.Entre(1, 4); i < n; i++) { Lugar l = S.Azar.Uno(S.Mundo.Lugares); if (l.Id == "candelaria" || d.Que.Contains(l.Id)) continue; d.Metas.Add(l.Entrada); d.Que.Add(l.Id); }
                CasaAmigo c = S.Mundo.BuscarCasa(m.Ficha.Id); if (c == null || c.Lejos || c.Afuera) { CasaAmigo mejor = null; float md = 1e9f; foreach (CasaAmigo x in S.Mundo.Casas) if (!x.Lejos && !x.Afuera && V2.Dist(x.Reja, m.Mov.Pos.XZ) < md) { md = V2.Dist(x.Reja, m.Mov.Pos.XZ); mejor = x; } c = mejor; } if (c != null) { d.Metas.Add(c.Reja); d.Que.Add("casa:" + c.Apodo); } return d;
            }
        }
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
