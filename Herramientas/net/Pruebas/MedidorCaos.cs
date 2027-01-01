using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cande.Pruebas
{
    /// <summary>
    /// Cuánto le cae encima al que sale de la disco: gente a la vista, globos de texto, avisos y cosas pidiendo algo, por tramo de la noche.
    /// Cuenta desde que se juega (Fase.Run): la escena de la salida (Fase.Intro) no entra.
    ///   dotnet Cande.Pruebas.dll caos [noches] [jugadores] [d = detalle, - = sin] [semilla]
    /// </summary>
    public static class MedidorCaos
    {
        static readonly float[] Cortes = { 15f, 30f, 60f, 120f, 240f, 420f };
        public sealed class Tramo { public double Seg, Gente, GenteMax, Pidiendo, PidiendoMax, Dichos, Avisos; public int Max; public readonly Dictionary<string, double> Quien = new Dictionary<string, double>(), Que = new Dictionary<string, double>(); }
        public static Tramo[] Correr(int noches, int jugadores, int semilla, float hasta = 1e9f)
        {
            Tramo[] t = new Tramo[Cortes.Length]; for (int i = 0; i < t.Length; i++) t[i] = new Tramo(); List<string> ids = new List<string>(); foreach (FichaJugable f in EnHub.Fichas().Jugables) ids.Add(f.Id);
            Parallel.For(0, noches, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 1) }, n =>
            {
                Sala s = SimuladorBalance.Nueva(Simulador.Mundo(), semilla + n); List<string> g = new List<string>(ids); new Azar(semilla * 31 + n).Barajar(g);
                for (int i = 0; i < jugadores; i++) { s.Entrar(g[i], true); s.Asientos[i].Ficha = g[i]; } s.DuracionIntro = 0f; s.Empezar(semilla + n); int k = 0, m0 = s.Asientos[0].MonitoId; Tramo[] mio = new Tramo[t.Length]; for (int i = 0; i < mio.Length; i++) mio[i] = new Tramo();
                while (s.Fase != Fase.Final && k < Cortes.Length)
                {
                    s.Avanzar(); if (s.Fase != Fase.Run) continue; while (k < Cortes.Length && s.TFase > Cortes[k]) k++; if (k >= Cortes.Length || s.TFase > hasta) break; Monito m = s.Buscar(m0) as Monito; if (m == null || m.Llego) break; if (m0 == 0) { m0 = s.Asientos[0].MonitoId; continue; } Tramo x = mio[k]; x.Seg += Reglas.Dt;
                    foreach (Evento e in s.Eventos) { if (e.Para >= 0 && e.Para != 0) continue; if (e.Tipo == TipoEvento.Toast) { x.Avisos++; Sumar(x.Que, "aviso: " + e.Txt, 1); } else if (e.Tipo == TipoEvento.Decir) { Entidad q = s.Buscar(e.A); if (q != null && V3.Dist(q.Pos, m.Pos) < 25f) { x.Dichos++; Sumar(x.Que, "dice: " + (q is Monito ? "amigo" : q is Npc ? ((Npc)q).Ficha.Id : "otro"), 1); } } }
                    if (s.Tick % 15 != 0) continue; int hay = 0, pide = 0;
                    foreach (Npc q in s.Npcs) if (!q.Borrar && V3.Dist(q.Pos, m.Pos) < 30f) { hay++; Sumar(x.Quien, q.Ficha.Id, 0.5); }
                    HashSet<int> de = new HashSet<int>(); foreach (Interactuable q in s.Interactuables) if (!q.Borrar && q.Tipo != "salida" && q.Tipo != "reja" && q.Tipo != "timbre" && q.Tipo != "caja" && q.Tipo != "enchufe" && q.Tipo != "local" && q.Radio < 100f && V3.Dist(q.Pos, m.Pos) < 30f) { if (q.Sigue != 0 && !de.Add(q.Sigue)) continue; if (q.Texto != null && q.Texto(m) == null) continue; pide++; Sumar(x.Que, "tecla: " + q.Tipo, 0.5); }
                    x.Gente += hay * 0.5; x.Pidiendo += pide * 0.5; x.Max = Math.Max(x.Max, hay);
                }
                lock (t) for (int i = 0; i < t.Length; i++) { t[i].Seg += mio[i].Seg; t[i].Gente += mio[i].Gente; t[i].Pidiendo += mio[i].Pidiendo; t[i].Dichos += mio[i].Dichos; t[i].Avisos += mio[i].Avisos; t[i].GenteMax += mio[i].Max; foreach (KeyValuePair<string, double> y in mio[i].Quien) Sumar(t[i].Quien, y.Key, y.Value); foreach (KeyValuePair<string, double> y in mio[i].Que) Sumar(t[i].Que, y.Key, y.Value); }
            });
            return t;
        }
        static void Sumar(Dictionary<string, double> d, string k, double v) { double x; d.TryGetValue(k, out x); d[k] = x + v; }
        static string Mas(Dictionary<string, double> d, double por, int n, string f) { List<KeyValuePair<string, double>> l = new List<KeyValuePair<string, double>>(d); l.Sort((a, b) => b.Value.CompareTo(a.Value)); string r = ""; for (int i = 0; i < l.Count && i < n; i++) r += (i > 0 ? ", " : "") + l[i].Key + " " + (l[i].Value / por).ToString(f); return r; }
        public static void Mostrar(int noches, int jugadores, bool detalle, int semilla = 7000)
        {
            Tramo[] t = Correr(noches, jugadores, semilla); Console.WriteLine(noches + " noches, " + jugadores + " jugadores. Alrededor del primero (30 m):"); Console.WriteLine("  tramo        gente  peor  teclas  globos/min  avisos/min"); float de = 0f;
            for (int i = 0; i < t.Length; i++) { Tramo x = t[i]; double s = Math.Max(0.1, x.Seg); Console.WriteLine("  " + (de + "-" + Cortes[i] + " s").PadRight(11) + (x.Gente / s).ToString("0.0").PadLeft(6) + (x.GenteMax / noches).ToString("0.0").PadLeft(6) + (x.Pidiendo / s).ToString("0.0").PadLeft(8) + (x.Dichos / s * 60).ToString("0.0").PadLeft(12) + (x.Avisos / s * 60).ToString("0.0").PadLeft(12)); if (detalle) { Console.WriteLine("      quién: " + Mas(x.Quien, s, 14, "0.00")); Console.WriteLine("      qué: " + Mas(x.Que, i == 0 ? noches : s / 60, 12, "0.0")); } de = Cortes[i]; }
        }
    }
}
