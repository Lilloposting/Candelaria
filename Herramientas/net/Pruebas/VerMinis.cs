using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Cande.Minijuegos;

namespace Cande.Pruebas
{
    /// <summary>
    /// Corre la obra completa (título, juego, resultado y cierre) con el jugador simulado y revisa cada dibujo.
    /// Con CANDE_CAPTURAS=carpeta deja además los cuadros en JSON; Herramientas/minis/ver.js los pinta en Chromium con los mismos triángulos que recibe Unity.
    /// CANDE_MINI elige uno, CANDE_N la dificultad, CANDE_SEMILLA la semilla, CANDE_PERSONA quién juega, CANDE_CUADROS los segundos separados por coma.
    /// </summary>
    static class VerMinis
    {
        static string Var(string k, string def) { string v = Environment.GetEnvironmentVariable(k); return string.IsNullOrEmpty(v) ? def : v; }
        static readonly CultureInfo inv = CultureInfo.InvariantCulture;
        [Prueba] static void TodasLasObras()
        {
            string dir = Var("CANDE_CAPTURAS", ""), uno = Var("CANDE_MINI", ""); float n = float.Parse(Var("CANDE_N", "0.35"), inv); int sem = int.Parse(Var("CANDE_SEMILLA", "5")), per = int.Parse(Var("CANDE_PERSONA", "4")); int maxV = 0; string quien = "";
            foreach (string t in PruebaMinis.Tipos)
            {
                if (uno != "" && uno != t) continue; MiniJuego j = MiniJuego.Leer(Var("CANDE_TXT", PruebaMinis.Texto(t, n)), n, sem); Obra o = new Obra(j, id => null, Var("CANDE_YO", "lillo")); int mandados = 0; o.AlTerminar = (p, r) => { mandados++; Ver.Si(p == j.Puntaje && r == j.Resultado, "manda lo que salió"); }; HashSet<string> sonidos = new HashSet<string>(); o.Sonar = k => sonidos.Add(k); o.Curadera = float.Parse(Var("CANDE_CURADERA", "50"), inv);
                Jugador q = Jugador.De(j, new Persona(per)); Pincel pin = new Pincel(); List<float> cuando = new List<float>(); foreach (string s in Var("CANDE_CUADROS", "0.4,2.2,3.7,5.3,7.4,9.6").Split(',')) cuando.Add(float.Parse(s, inv)); StringBuilder sal = new StringBuilder(); int ic = 0, fin = 0;
                for (int k = 0; k < 60 * 50 && o.Q != Obra.Acto.Cerrada; k++)
                {
                    Mando m = o.Jugando ? q.Cuadro(1f / 60f) : new Mando(); o.Cuadro(m, false, 1f / 60f); if (o.Q == Obra.Acto.Espera && o.TQ > 0.2f) o.Cerrar(j.Resultado, j.Resultado == 1f ? 4 : -2); if (dir == "" && k % 5 != 0) continue; o.Dibujar(pin); Ver.Si(pin.Pendientes == 0, t + ": quedó un Meter sin Sacar");
                    foreach (Capa c in pin.Capas) { if (c.Nv > maxV) { maxV = c.Nv; quien = t; } Ver.Si(c.Nv < Pincel.Tope, t + ": demasiados vértices"); for (int i = 0; i < c.Nv; i++) if (float.IsNaN(c.X[i]) || float.IsNaN(c.Y[i]) || Math.Abs(c.X[i]) > 40000f || Math.Abs(c.Y[i]) > 40000f) throw new Exception(t + ": vértice roto"); foreach (Letrero l in c.Textos) Ver.Si(l.S != null && l.Tam > 5f, t + ": texto raro"); }
                    if (dir == "") continue; bool foto = ic < cuando.Count && o.Reloj >= cuando[ic] && o.Q <= Obra.Acto.Juego; if (foto) ic++; if (o.Q == Obra.Acto.Salida && o.TQ > 0.3f && fin == 0 || o.Q == Obra.Acto.Despedida && o.TQ > 0.35f && fin == 1) { fin++; foto = true; } if (foto) { if (sal.Length > 0) sal.Append(','); Cuadro(sal, o, pin); }
                }
                Ver.Si(o.Q == Obra.Acto.Cerrada && mandados == 1, t + ": termina y manda una sola vez (" + mandados + ")"); List<string> so = new List<string>(sonidos); so.Sort(); Console.WriteLine("        " + t.PadRight(14) + j.Puntaje + " " + j.Como + "  sonidos: " + string.Join(" ", so));
                if (dir != "") { Directory.CreateDirectory(dir); File.WriteAllText(Path.Combine(dir, t + ".json"), "[" + sal + "]"); }
            }
            Console.WriteLine("        el nivel más cargado: " + maxV + " vértices (" + quien + ")");
        }
        static string F(float v) { return v.ToString("0.###", inv); }
        static void Cuadro(StringBuilder s, Obra o, Pincel p)
        {
            s.Append("{\"x\":" + F(o.CorreX) + ",\"y\":" + F(o.CorreY) + ",\"z\":" + F(o.Zoom) + ",\"g\":" + F(o.Gira) + ",\"v\":" + F(o.Velo) + ",\"c\":["); for (int q = 0; q < 3; q++)
            {
                Capa c = p.Capas[q]; if (q > 0) s.Append(','); byte[] b = new byte[c.Nv * 12]; for (int i = 0; i < c.Nv; i++) { BitConverter.GetBytes(c.X[i]).CopyTo(b, i * 12); BitConverter.GetBytes(c.Y[i]).CopyTo(b, i * 12 + 4); Tono t = c.C[i]; b[i * 12 + 8] = t.R; b[i * 12 + 9] = t.G; b[i * 12 + 10] = t.B; b[i * 12 + 11] = t.A; }
                byte[] d = new byte[c.Ni * 2]; Buffer.BlockCopy(c.I, 0, d, 0, d.Length); s.Append("{\"v\":\"" + Convert.ToBase64String(b) + "\",\"i\":\"" + Convert.ToBase64String(d) + "\",\"t\":["); for (int i = 0; i < c.Textos.Count; i++) { Letrero l = c.Textos[i]; if (i > 0) s.Append(','); s.Append("[\"" + l.S.Replace("\\", "\\\\").Replace("\"", "\\\"") + "\"," + F(l.X) + "," + F(l.Y) + "," + F(l.Tam) + "," + F(l.Esc) + "," + F(l.Giro) + "," + F(l.Alfa) + "," + l.Alinea + ",\"" + Col(l.C) + "\",\"" + Col(l.Filo) + "\"]"); } s.Append("]}");
            }
            s.Append("]}");
        }
        static string Col(Tono t) { return "rgba(" + t.R + "," + t.G + "," + t.B + "," + F(t.A / 255f) + ")"; }
    }
}
