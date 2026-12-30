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
            Stopwatch w = Stopwatch.StartNew(); Plano p = Plano.Leer(File.ReadAllText(a[0])); long t0 = w.ElapsedMilliseconds; Constructor c = new Constructor(p); c.Todo(); Console.WriteLine("leer " + t0 + " ms, armar " + (w.ElapsedMilliseconds - t0) + " ms, celdas " + c.Celdas.Count);
            int mal = 0; long[] v = new long[CeldaC.Niveles + 1], t = new long[CeldaC.Niveles + 1]; int max = 0;
            foreach (CeldaC k in c.Celdas) for (int i = 0; i < CeldaC.Niveles; i++) { mal += Revisar(k.M[i], (Nivel)i + " " + k.Ix + "," + k.Iz); v[i] += k.M[i].NV; t[i] += k.M[i].Tris; max = Math.Max(max, k.M[i].NV); }
            mal += Revisar(c.Fondo, "fondo"); foreach (RejaC r in c.Rejas) { mal += Revisar(r.Izq, "reja"); mal += Revisar(r.Der, "reja"); }
            for (int i = 0; i < CeldaC.Niveles; i++) Console.WriteLine("  " + ((Nivel)i).ToString().PadRight(8) + " vértices " + v[i].ToString().PadLeft(8) + "  triángulos " + t[i].ToString().PadLeft(8)); Console.WriteLine("  fondo    vértices " + c.Fondo.NV + "  triángulos " + c.Fondo.Tris + "; celda más grande " + max + "; focos " + c.Focos.Count + "; rejas " + c.Rejas.Count);
            if (a.Length > 1) Exportar(c, a[1]); Console.WriteLine(mal == 0 ? "mallas bien" : mal + " mallas MAL"); return mal == 0 ? 0 : 1;
        }
        static int avisos;
        static int Revisar(Malla m, string n)
        {
            for (int i = 0; i < m.NI; i++) if (m.I[i] < 0 || m.I[i] >= m.NV) { Console.WriteLine("índice fuera: " + n); return 1; } int nan = 0, nor = 0, inv = 0, uvs = 0;
            for (int i = 0; i < m.NV; i++) { Vert v = m.V[i]; V3 q = v.LaNormal; float s = v.X + v.Y + v.Z; if (Math.Abs((int)v.U) >= 32766 || Math.Abs((int)v.V) >= 32766) uvs++; if (float.IsNaN(s) || float.IsInfinity(s) || Math.Abs(s) > 1e7f) nan++; float l = q.Largo; if (l < 0.8f || l > 1.2f) nor++; }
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
