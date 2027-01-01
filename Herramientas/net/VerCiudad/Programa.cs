using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Cande.Ciudad
{
    /// <summary>dotnet run -- mapa.json carpeta_salida : arma el pueblo, revisa cada malla y la exporta en binario (Vert de 28 bytes + índices) con un índice JSON.</summary>
    static class Programa
    {
        static int Main(string[] a)
        {
            if (a[0] == "tiempo") { string js = File.ReadAllText(a[1]); for (int i = 0; i < 3; i++) { Stopwatch q = Stopwatch.StartNew(); MapaDatos dd = MapaDatos.Leer(js); long t1 = q.ElapsedMilliseconds; Cande.Ciudad.Poblado.Agregar(dd); long t2 = q.ElapsedMilliseconds; MapaDatos de = MapaDatos.Leer(js); q.Restart(); Relleno.Completar(de); long t3 = q.ElapsedMilliseconds; q.Restart(); new MapaPueblo(de); Console.WriteLine("leer " + t1 + " ms, poblado " + (t2 - t1) + " ms, relleno entero " + t3 + " ms, MapaPueblo " + q.ElapsedMilliseconds + " ms; " + Cande.Ciudad.Poblado.Ultima); } return 0; }
            Stopwatch w = Stopwatch.StartNew(); Plano p = Plano.Leer(File.ReadAllText(a[0])); long t0 = w.ElapsedMilliseconds; Constructor c = new Constructor(p); c.Todo(); Console.WriteLine("leer " + t0 + " ms, armar " + (w.ElapsedMilliseconds - t0) + " ms, celdas " + c.Celdas.Count);
            int mal = 0; long[] v = new long[CeldaC.Niveles + 1], t = new long[CeldaC.Niveles + 1]; int max = 0;
            foreach (CeldaC k in c.Celdas) for (int i = 0; i < CeldaC.Niveles; i++) { mal += Revisar(k.M[i], (Nivel)i + " " + k.Ix + "," + k.Iz); v[i] += k.M[i].NV; t[i] += k.M[i].Tris; max = Math.Max(max, k.M[i].NV); }
            mal += Revisar(c.Fondo, "fondo"); foreach (RejaC r in c.Rejas) { mal += Revisar(r.Izq, "reja"); mal += Revisar(r.Der, "reja"); }
            for (int i = 0; i < CeldaC.Niveles; i++) Console.WriteLine("  " + ((Nivel)i).ToString().PadRight(8) + " vértices " + v[i].ToString().PadLeft(8) + "  triángulos " + t[i].ToString().PadLeft(8)); Console.WriteLine("  fondo    vértices " + c.Fondo.NV + "  triángulos " + c.Fondo.Tris + "; celda más grande " + max + "; focos " + c.Focos.Count + "; rejas " + c.Rejas.Count);
            mal += Choques(File.ReadAllText(a[0])); mal += Alto(c); Atraviesan(c, File.ReadAllText(a[0])); if (a.Length > 1) { Exportar(c, a[1]); Nuevos(File.ReadAllText(a[0]), Path.Combine(a[1], "poblado.json")); } Console.WriteLine(mal == 0 ? "mallas bien" : mal + " mallas MAL"); return mal == 0 ? 0 : 1;
        }
        /// <summary>Lo que agrega Relleno también choca, no tapa ninguna ruta a pie y queda fuera de la pista por donde va el Uber.</summary>
        static int Choques(string json)
        {
            MapaDatos d = MapaDatos.Leer(json); int o0 = d.Objetos.Count, a0 = d.Autos.Count; MapaPueblo antes = new MapaPueblo(MapaDatos.Leer(json)); Relleno.Completar(d); int o1 = d.Objetos.Count, a1 = d.Autos.Count; Relleno.Completar(d); if (d.Objetos.Count != o1) { Console.WriteLine("Relleno se repite"); return 1; } MapaPueblo m = new MapaPueblo(d); Dictionary<string, int> n = new Dictionary<string, int>(); for (int i = o0; i < o1; i++) { int k; n.TryGetValue(d.Objetos[i].Tipo, out k); n[d.Objetos[i].Tipo] = k + 1; } StringBuilder t = new StringBuilder(); foreach (KeyValuePair<string, int> k in n) t.Append(k.Key + " " + k.Value + ", ");
            int suelto = 0; for (int i = a0; i < a1; i++) if (m.Libre(d.Autos[i].Pos.Con(0f), 0.3f, 1f)) suelto++; List<V2> r = new List<V2>(), r2 = new List<V2>(); V2 de = m.BuscarLugar("candelaria").Acceso; int rotas = 0, roza = 0, van = 0; float largo = 0f, largo2 = 0f;
            foreach (Lugar l in m.Lugares) { bool x = antes.Ruta(de, l.Acceso, r2, ModoRuta.Calle), y = m.Ruta(de, l.Acceso, r, ModoRuta.Calle); if (x && !y) { rotas++; Console.WriteLine("   sin ruta: " + l.Id); } largo += Largo(de, r2); largo2 += Largo(de, r); m.RutaAuto(de, l.Acceso, r); V2 p = m.PuntoAuto(de, out _); foreach (V2 q in r) { for (int i = a0; i < a1; i++) { float u; van++; if (Mate.DistSegmento(d.Autos[i].Pos, p, q, out u) < 1.85f) { if (roza++ < 4) Console.WriteLine("   en la pista: " + d.Autos[i].Id + " " + d.Autos[i].Pos.X + " " + d.Autos[i].Pos.Z); } } p = q; } }
            int rc = 0; foreach (CasaAmigo h in m.Casas) if (antes.Ruta(de, h.Acceso, r2, ModoRuta.Calle) && !m.Ruta(de, h.Acceso, r, ModoRuta.Calle)) { rc++; Console.WriteLine("   sin ruta: " + h.Id); }
            Console.WriteLine("  poblado: " + Cande.Ciudad.Poblado.Ultima); Console.WriteLine("  relleno: " + t + "autos " + (a1 - a0) + "; autos que no chocan " + suelto + ", rutas cortadas " + (rotas + rc) + ", rutas a pie " + (largo2 / Math.Max(1f, largo) * 100f).ToString("0.0") + "% del largo de antes, autos en la pista " + roza); return suelto + rotas + rc + roza > 0 ? 1 : 0;
        }
        /// <summary>Cosas dibujadas a la altura del cuerpo donde el mapa de choques deja pararse: se atraviesan y tapan la cámara. Las junta por sitio y las muestra de mayor a menor.</summary>
        static void Atraviesan(Constructor c, string json)
        {
            MapaDatos d = MapaDatos.Leer(json); Relleno.Completar(d); MapaPueblo m = new MapaPueblo(d); Dictionary<long, float[]> g = new Dictionary<long, float[]>();
            foreach (CeldaC k in c.Celdas) foreach (Nivel n in new[] { Nivel.Cuerpo, Nivel.Detalle })
                {
                    Malla q = k[n]; for (int i = 0; i < q.NI; i += 3)
                    {
                        Vert x = q.V[q.I[i]], y = q.V[q.I[i + 1]], z = q.V[q.I[i + 2]]; V3 o = new V3((x.X + y.X + z.X) / 3f, (x.Y + y.Y + z.Y) / 3f, (x.Z + y.Z + z.Z) / 3f), e1 = new V3(y.X - x.X, y.Y - x.Y, y.Z - x.Z), e2 = new V3(z.X - x.X, z.Y - x.Y, z.Z - x.Z); float area = Malla.Cruz(e1, e2).Largo * 0.5f; if (area < 0.12f) continue;
                        float piso = m.Suelo(o.X, o.Z, 1.5f); if (o.Y < piso + 0.45f || o.Y > piso + 1.7f || !m.Libre(new V3(o.X, piso + 0.05f, o.Z), Reglas.Radio * 0.8f, Reglas.Alto)) continue;
                        long l = ((long)Math.Floor(o.X / 2.5f) + 100000) * 1000000 + (long)Math.Floor(o.Z / 2.5f) + 100000; float[] f; if (!g.TryGetValue(l, out f)) g[l] = f = new float[6]; f[0] += area; f[1] += o.X * area; f[2] += o.Z * area; f[3] = Math.Max(f[3], o.Y - piso); f[4]++; f[5] = x.K * 32 / 32767;
                    }
                }
            string mira = Environment.GetEnvironmentVariable("MIRA"); if (mira != null) { string[] w = mira.Split(','); float mx = float.Parse(w[0], System.Globalization.CultureInfo.InvariantCulture), mz = float.Parse(w[1], System.Globalization.CultureInfo.InvariantCulture); foreach (CeldaC k in c.Celdas) foreach (Nivel n in new[] { Nivel.Cuerpo, Nivel.Detalle }) for (int i = 0; i < k[n].NI; i += 6) { Vert x = k[n].V[k[n].I[i]], y = k[n].V[k[n].I[i + 1]], z = k[n].V[k[n].I[i + 2]]; if (Math.Abs(x.X - mx) < 2f && Math.Abs(x.Z - mz) < 2f && x.Y < 3f && x.Y > 0.1f) Console.WriteLine("     " + n + " " + x.X.ToString("0.00") + "," + x.Y.ToString("0.00") + "," + x.Z.ToString("0.00") + " | " + y.X.ToString("0.00") + "," + y.Y.ToString("0.00") + "," + y.Z.ToString("0.00") + " | " + z.X.ToString("0.00") + "," + z.Y.ToString("0.00") + "," + z.Z.ToString("0.00") + " capa " + x.K * 32 / 32767 + " color " + x.C.ToString("x8")); } }
            List<float[]> r = new List<float[]>(g.Values); r.Sort((a, b) => b[0].CompareTo(a[0])); int serios = 0; foreach (float[] f in r) if (f[0] > 0.8f) serios++; Console.WriteLine("  se atraviesan: " + serios + " sitios"); if (Environment.GetEnvironmentVariable("DONDE") != null) for (int i = 0; i < r.Count && r[i][0] > 0.8f && i < (Environment.GetEnvironmentVariable("DONDE") == "todo" ? 100000 : 400); i++) { V2 w = new V2(r[i][1] / r[i][0], r[i][2] / r[i][0]); string cerca = ""; float md = 25f; foreach (Lugar l in m.Lugares) { float u = V2.Dist(l.Pos, w) - Math.Max(l.Tam.X, l.Tam.Z) * 0.5f; if (u < md) { md = u; cerca = l.Id; } } Console.WriteLine("   " + w.X.ToString("0.0") + " " + w.Z.ToString("0.0") + "  " + r[i][0].ToString("0.0") + " m2, " + r[i][4] + " caras, alto " + r[i][3].ToString("0.0") + ", capa " + r[i][5] + " " + cerca); }
        }
        /// <summary>Lo que agregó Poblado, en ejes de mapa.json (z al sur), para dibujarlo encima del plano.</summary>
        static void Nuevos(string json, string archivo)
        {
            MapaDatos d = MapaDatos.Leer(json); Relleno.Completar(d); StringBuilder b = new StringBuilder("{\"edificios\":["); bool c = false; Func<V2, string> P = p => "[" + N(p.X) + "," + N(-p.Z) + "]";
            foreach (EdificioMapa e in d.Edificios) if (e.Id.StartsWith(Cande.Ciudad.Poblado.Marca) || Cande.Ciudad.Poblado.EsTienda(e.Tipo)) { b.Append((c ? "," : "") + "{\"pos\":" + P(e.Pos) + ",\"tam\":[" + N(e.Tam.X) + "," + N(e.Tam.Z) + "],\"rot\":" + N(e.Rot * 180f / Mate.PI) + ",\"tipo\":\"" + e.Tipo + "\"}"); c = true; }
            b.Append("],\"arboles\":["); c = false; HashSet<long> antes = new HashSet<long>(); foreach (ArbolMapa x in MapaDatos.Leer(json).Arboles) antes.Add((long)Math.Round(x.Pos.X * 10f) * 1000000L + (long)Math.Round(x.Pos.Z * 10f));
            foreach (ArbolMapa x in d.Arboles) if (!antes.Contains((long)Math.Round(x.Pos.X * 10f) * 1000000L + (long)Math.Round(x.Pos.Z * 10f))) { b.Append((c ? "," : "") + "{\"pos\":" + P(x.Pos) + ",\"tipo\":\"" + x.Tipo + "\"}"); c = true; }
            b.Append("],\"autos\":["); c = false; foreach (AutoMapa a in d.Autos) if (a.Id.StartsWith(Relleno.Marca)) { b.Append((c ? "," : "") + "{\"pos\":" + P(a.Pos) + "}"); c = true; }
            b.Append("],\"objetos\":["); c = false; foreach (ObjetoMapa o in d.Objetos) if (o.Id.StartsWith(Relleno.Marca)) { b.Append((c ? "," : "") + "{\"pos\":" + P(o.Pos) + ",\"tipo\":\"" + o.Tipo + "\"}"); c = true; }
            File.WriteAllText(archivo, b.Append("]}").ToString());
        }
        static float Largo(V2 de, List<V2> r) { float s = 0f; foreach (V2 p in r) { s += V2.Dist(de, p); de = p; } return s; }
        /// <summary>El horizonte no puede tapar la salida del sol: grados sobre el ojo en cada rumbo, visto desde el centro.</summary>
        static int Alto(Constructor c)
        {
            V2 o = (c.Pl.Min + c.Pl.Max) * 0.5f; float[] g = new float[36]; for (int i = 0; i < c.Fondo.NV; i++) { Vert v = c.Fondo.V[i]; V2 d = new V2(v.X, v.Z) - o; int k = (int)((Mate.Rumbo(d) * 180f / Mate.PI + 360f) % 360f / 10f) % 36; g[k] = Math.Max(g[k], (float)Math.Atan2(v.Y - 1.7f, d.Largo) * 180f / Mate.PI); }
            float este = 0f, max = 0f; for (int i = 0; i < 36; i++) { max = Math.Max(max, g[i]); if (i >= 5 && i <= 11) este = Math.Max(este, g[i]); } Console.WriteLine("  horizonte: " + este.ToString("0.0") + " grados al oriente, " + max.ToString("0.0") + " en todo el giro"); return este > 6.5f ? 1 : 0;
        }
        static int avisos;
        static int Revisar(Malla m, string n)
        {
            for (int i = 0; i < m.NI; i++) if (m.I[i] < 0 || m.I[i] >= m.NV) { Console.WriteLine("índice fuera: " + n); return 1; } int nan = 0, nor = 0, inv = 0, uvs = 0;
            for (int i = 0; i < m.NV; i++) { Vert v = m.V[i]; V3 q = v.LaNormal; float s = v.X + v.Y + v.Z; if (Math.Abs((int)v.U) >= 32766 || Math.Abs((int)v.V) >= 32766) uvs++; if (float.IsNaN(s) || float.IsInfinity(s) || Math.Abs(s) > 1e7f) nan++; float l = q.Largo; if (l < 0.8f || l > 1.2f) { if (nor++ < 2 && Environment.GetEnvironmentVariable("DONDE") != null) Console.WriteLine("   normal rota en " + v.X.ToString("0.00") + " " + v.Y.ToString("0.00") + " " + v.Z.ToString("0.00") + " capa " + v.K * 32 / 32767 + " n " + q); } }
            for (int i = 0; i < m.NI; i += 3) { Vert a = m.V[m.I[i]], b = m.V[m.I[i + 1]], c = m.V[m.I[i + 2]]; V3 g = Malla.Cruz(new V3(b.X - a.X, b.Y - a.Y, b.Z - a.Z), new V3(c.X - a.X, c.Y - a.Y, c.Z - a.Z)); V3 no = a.LaNormal + b.LaNormal + c.LaNormal; if (g.Largo > 0.03f && g.X * no.X + g.Y * no.Y + g.Z * no.Z < -0.3f * g.Largo) { inv++; if (inv < 3 && Environment.GetEnvironmentVariable("DONDE") != null) Console.WriteLine("   al revés en " + a.X.ToString("0.0") + " " + a.Y.ToString("0.0") + " " + a.Z.ToString("0.0") + " capa " + a.K * 32 / 32767 + " n " + no + " g " + g); } }
            if (nan + nor + uvs > 0 || inv > 4) { if (++avisos < 14) Console.WriteLine("MAL " + n + ": nan " + nan + ", normales " + nor + ", uv fuera " + uvs + ", al revés " + inv + " de " + m.Tris); return 1; } return 0;
        }
        static void Exportar(Constructor c, string dir)
        {
            Directory.CreateDirectory(dir); StringBuilder j = new StringBuilder("{\"mallas\":["); long pos = 0; bool coma = false;
            using (FileStream f = File.Create(Path.Combine(dir, "mallas.bin")))
            {
                Action<Malla, string, string> una = (m, nivel, extra) => { if (m.NI == 0) return; if (coma) j.Append(","); coma = true; j.Append("{\"n\":\"" + nivel + "\",\"v\":" + pos + ",\"nv\":" + m.NV + ",\"i\":" + (pos + m.NV * 28L) + ",\"ni\":" + m.NI + extra + "}"); f.Write(MemoryMarshal.AsBytes(new ReadOnlySpan<Vert>(m.V, 0, m.NV))); f.Write(MemoryMarshal.AsBytes(new ReadOnlySpan<int>(m.I, 0, m.NI))); pos = f.Position; };
                foreach (CeldaC k in c.Celdas) for (int i = 0; i < CeldaC.Niveles; i++) una(k.M[i], ((Nivel)i).ToString(), ",\"x\":" + N(k.Min.X + 32) + ",\"z\":" + N(k.Min.Z + 32));
                una(c.Fondo, "Fondo", ""); foreach (RejaC r in c.Rejas) { una(r.Izq, "Reja", ",\"px\":" + N(r.Pos.X) + ",\"py\":" + N(r.Pos.Y) + ",\"pz\":" + N(r.Pos.Z) + ",\"r\":" + N(r.Rumbo)); una(r.Der, "Reja", ",\"px\":" + N(r.Pos.X) + ",\"py\":" + N(r.Pos.Y) + ",\"pz\":" + N(r.Pos.Z) + ",\"r\":" + N(r.Rumbo)); }
            }
            j.Append("],\"min\":[" + N(c.Pl.Min.X) + "," + N(c.Pl.Min.Z) + "],\"max\":[" + N(c.Pl.Max.X) + "," + N(c.Pl.Max.Z) + "],\"luz\":[" + c.Luz.Ancho + "," + c.Luz.Alto + "," + N(c.Luz.Min.X) + "," + N(c.Luz.Min.Z) + "," + N(c.Luz.Ancho * c.Luz.Paso) + "," + N(c.Luz.Alto * c.Luz.Paso) + "],\"capas\":" + Capas.Total + "}"); File.WriteAllText(Path.Combine(dir, "escena.json"), j.ToString());
            File.WriteAllBytes(Path.Combine(dir, "luz.bin"), c.Luz.Rgba);
            using (FileStream f = File.Create(Path.Combine(dir, "capas.bin"))) for (int i = 0; i < Capas.Total; i++) { byte[] b = Texturas.Capa(i); f.Write(b, 0, b.Length); }
        }
        static string N(float v) { return v.ToString("0.###", System.Globalization.CultureInfo.InvariantCulture); }
    }
}
