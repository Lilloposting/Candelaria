using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Cande.Interiores
{
    /// <summary>
    /// dotnet run -- ver carpeta [calidad 0..2] [ids]   : arma, cocina y exporta para el visor. Con CANDE_LUZ=carpeta usa los .bytes ya cocinados. ids: mcdo, liquidos, copec, farmacia, after, laminas, fachadas.
    /// dotnet run -- guardar Assets/Candelaria/Resources/Interiores [ids] : cocina con calidad 2 y deja los .bytes del juego.
    /// dotnet run -- sellos carpeta : los timbres de cada parada en RGBA crudo de 192 x 192.
    /// dotnet run -- revisar carpetaBytes : dice si la luz guardada calza con las medidas de ahora.
    /// </summary>
    static class Programa
    {
        static int Main(string[] a)
        {
            string modo = a.Length > 0 ? a[0] : "ver", dir = a.Length > 1 ? a[1] : "salida"; int cal = 1, k = 2; if (modo == "ver" && a.Length > 2 && int.TryParse(a[2], out cal)) k = 3; if (modo == "guardar") cal = 2; HashSet<string> ids = new HashSet<string>(); for (; k < a.Length; k++) foreach (string s in a[k].Split(',')) ids.Add(s); int mal = 0; Directory.CreateDirectory(dir);
            if (modo == "sellos") { string[] l = { "mcdo", "copec", "liquidos", "plaza", "farmacia", "pronto", "after", "cerro", "cda", "portal", "kfc", "streat", "pumptrack", "banquita" }; Bytes(Path.Combine(dir, "sellos.bin"), f => { foreach (string s in l) { PapelI p = new PapelI(192, 192); LaminasI.PintarSello(p, s, 192); f.Write(p.Px); } }); return 0; }
            if (modo == "ver") { Bytes(Path.Combine(dir, "capas.bin"), f => { for (int i = 0; i < CapaI.Total; i++) f.Write(CapaI.Hacer(i)); }); Stopwatch w0 = Stopwatch.StartNew(); byte[][] l = LaminasI.Pintar(); Console.WriteLine("laminas " + l.Length + " paginas " + w0.ElapsedMilliseconds + " ms"); Bytes(Path.Combine(dir, "laminas.bin"), f => { foreach (byte[] b in l) f.Write(b); }); File.WriteAllText(Path.Combine(dir, "comun.json"), "{\"capas\":" + CapaI.Total + ",\"laminas\":" + l.Length + "}"); if (ids.Contains("laminas")) return 0; }
            if (modo == "ver" && ids.Contains("fachadas")) { foreach (FachadaI f in FachadasI.Todas) Fachada(f, Path.Combine(dir, "f_" + f.Id)); Fachada(FachadasI.LiquidosCerrado, Path.Combine(dir, "f_" + FachadasI.LiquidosCerrado.Id)); return 0; }
            foreach (PlanoInterior p in MedidasInteriores.Todos)
            {
                if (ids.Count > 0 && !ids.Contains(p.Id)) continue; Stopwatch w = Stopwatch.StartNew(); DecoradoI d = DecoradoI.De(p); long t0 = w.ElapsedMilliseconds; mal += Revisar(d.M, p.Id); mal += Revisar(d.Aire, p.Id + " aire"); foreach (ParteI q in d.Partes) mal += Revisar(q.M, p.Id + " " + q.Id);
                if (modo == "revisar") { string r = Path.Combine(dir, p.Id + ".bytes"); LuzGuardada g = File.Exists(r) ? LuzGuardada.Leer(File.ReadAllBytes(r)) : null; bool ok = g != null && g.Firma == d.Firma() && g.Vertices.Length == d.M.Nv * 4; Console.WriteLine(p.Id + (ok ? " calza" : " NO calza")); if (!ok) mal++; continue; }
                HornoI h = new HornoI(d.M, d.Focos, d.Ambiente, new V3(-p.MedioX, 0f, -p.MedioZ), new V3(p.MedioX, p.Alto, p.MedioZ), cal); string lista = Environment.GetEnvironmentVariable("CANDE_LUZ"); LuzGuardada ya = modo == "ver" && lista != null ? LuzGuardada.Leer(File.ReadAllBytes(Path.Combine(lista, p.Id + ".bytes"))) : null; if (ya != null && ya.Firma == d.Firma()) { h.Mapa = ya.Mapa; h.Vertices = ya.Vertices; h.Sondas = ya.Sondas; } else h.Cocinar(); LuzGuardada lz = LuzGuardada.De(h, d.Firma()); byte[] b = lz.Escribir(); int tapa = 0; foreach (bool x in d.M.Tapa) if (x) tapa++;
                Console.WriteLine(p.Id.PadRight(9) + " verts " + d.M.Nv + " tris " + d.M.Ni / 3 + " tapan " + tapa + " paños " + d.M.Panos.Count + " mapa " + h.Ancho + "x" + h.Alto + " focos " + d.Focos.Count + " aire " + d.Aire.Nv + " partes " + d.Partes.Count + "; armar " + t0 + " ms, cocinar " + (w.ElapsedMilliseconds - t0) + " ms, guardado " + b.Length / 1024 + " KB");
                if (modo == "guardar") { File.WriteAllBytes(Path.Combine(dir, p.Id + ".bytes"), b); LuzGuardada c = LuzGuardada.Leer(b); if (c == null || c.Firma != lz.Firma || !new ReadOnlySpan<byte>(c.Mapa).SequenceEqual(lz.Mapa) || !new ReadOnlySpan<byte>(c.Sondas).SequenceEqual(lz.Sondas)) { Console.WriteLine("  MAL: no se lee igual"); mal++; } }
                else Exportar(d, h, Path.Combine(dir, p.Id));
            }
            Console.WriteLine(mal == 0 ? "todo bien" : mal + " cosas MAL"); return mal == 0 ? 0 : 1;
        }
        static void Bytes(string r, Action<FileStream> a) { using (FileStream f = File.Create(r)) a(f); }
        static int Revisar(MallaI m, string n)
        {
            int nan = 0, nor = 0, inv = 0, lam = 0; V3 donde = new V3(); for (int i = 0; i < m.Ni; i++) if (m.I[i] < 0 || m.I[i] >= m.Nv) { Console.WriteLine("índice fuera: " + n); return 1; } if (m.Tapa.Count * 3 != m.Ni) { Console.WriteLine("tapa no calza: " + n); return 1; }
            for (int i = 0; i < m.Nv; i++) { VertI v = m.V[i]; float s = v.X + v.Y + v.Z + v.U + v.V; if (float.IsNaN(s) || float.IsInfinity(s) || Math.Abs(s) > 1e5f) nan++; if (MallaI.Nor(v.N).Largo < 0.7f) { nor++; donde = new V3(v.X, v.Y, v.Z); } if (v.K >= CapaI.Lamina && (v.U < -0.001f || v.U > 1.001f || v.V < -0.001f || v.V > 1.001f)) lam++; }
            if (!n.Contains("aire")) for (int i = 0; i < m.Ni; i += 3) { VertI a = m.V[m.I[i]], b = m.V[m.I[i + 1]], c = m.V[m.I[i + 2]]; V3 g = MallaI.Cruz(new V3(b.X - a.X, b.Y - a.Y, b.Z - a.Z), new V3(c.X - a.X, c.Y - a.Y, c.Z - a.Z)), q = MallaI.Nor(a.N) + MallaI.Nor(b.N) + MallaI.Nor(c.N); if (g.Largo > 1e-5f && MallaI.Punto(g, q) < -0.2f * g.Largo) { inv++; if (inv < 3) Console.WriteLine("   al revés en " + new V3(a.X, a.Y, a.Z)); } }
            if (nan + nor + lam > 0 || inv > 3) { Console.WriteLine("MAL " + n + ": nan " + nan + ", normales " + nor + " " + donde + ", láminas fuera " + lam + ", al revés " + inv + " de " + m.Ni / 3); return 1; } return 0;
        }
        static string N(float v) { return v.ToString("0.#####", CultureInfo.InvariantCulture); }
        static string Col(uint c) { float r, g, b; FocoI.Lineal(c, out r, out g, out b); return "[" + N(r) + "," + N(g) + "," + N(b) + "]"; }
        static void Malla(FileStream f, MallaI m, StringBuilder j) { long v = f.Position; f.Write(MemoryMarshal.AsBytes(new ReadOnlySpan<VertI>(m.V, 0, m.Nv))); long i = f.Position; f.Write(MemoryMarshal.AsBytes(new ReadOnlySpan<int>(m.I, 0, m.Ni))); j.Append("\"v\":" + v + ",\"nv\":" + m.Nv + ",\"i\":" + i + ",\"ni\":" + m.Ni); }
        /// <summary>La fachada con un muro y una vereda de mentira, para juzgar letreros, humo y halos.</summary>
        static void Fachada(FachadaI f, string dir)
        {
            MallaI m = new MallaI(), a = new MallaI(); FachadasI.Armar(f, m, a); m.Pano(new V3(-12f, 0f, -4f), new V3(-12f, 0f, 9f), new V3(12f, 0f, -4f), 1f, new PintaI(0x8a8680, CapaI.Concreto, 0.5f)); if (f.Id != "plaza") { m.Caja(-9f, 0f, -6f, 9f, 4.6f, 0f, new PintaI(0x8a7a62, CapaI.Ladrillo, 0.7f), 59); m.Caja(-1.1f, 0f, 0f, 1.1f, 2.4f, 0.03f, new PintaI(0xffe2b0).Brilla(0.35f), 43); } m.Cerrar(); a.Cerrar(); for (int i = 0; i < m.Nv; i++) m.V[i].L = 0x00484040u;
            Directory.CreateDirectory(dir); StringBuilder j = new StringBuilder("{"); using (FileStream x = File.Create(Path.Combine(dir, "mallas.bin"))) { j.Append("\"fija\":{"); Malla(x, m, j); j.Append("},\"aire\":{"); Malla(x, a, j); j.Append("},\"partes\":["); } j.Append("],\"mapa\":[1,1],\"alto\":50,\"medio\":[9,9],\"expo\":1,\"brillo\":1,\"tinte\":[1,1,1],\"colorB\":[1,0.1,0.6],\"fuerzaB\":1,\"reflejos\":[],\"mojado\":null,\"sitios\":["); bool co = false; foreach (GenteA g in f.Gente) { if (co) j.Append(","); co = true; j.Append("[" + N(-g.X) + "," + N(g.Z) + "," + N(g.Rumbo) + "]"); } j.Append("]}"); File.WriteAllText(Path.Combine(dir, "escena.json"), j.ToString()); File.WriteAllBytes(Path.Combine(dir, "mapa.bin"), new byte[4]);
        }
        static void Exportar(DecoradoI d, HornoI h, string dir)
        {
            Directory.CreateDirectory(dir); HornoI.Poner(d.M, h.Vertices); StringBuilder j = new StringBuilder("{"); using (FileStream f = File.Create(Path.Combine(dir, "mallas.bin")))
            {
                j.Append("\"fija\":{"); Malla(f, d.M, j); j.Append("},\"aire\":{"); Malla(f, d.Aire, j); j.Append("},\"partes\":["); bool c = false; foreach (ParteI p in d.Partes) { for (int i = 0; i < p.M.Nv; i++) { VertI q = p.M.V[i]; float r, g, b, w; HornoI.Sonda(h.Sondas, h.Sx, h.Sy, h.Sz, h.Smin, new V3(q.X, q.Y, q.Z) + p.Pos, MallaI.Nor(q.N).Normal, out r, out g, out b, out w); Func<float, uint> co = x => (uint)Math.Min(255, Math.Sqrt(x / HornoI.Rango) * 255f); p.M.V[i].L = co(r) | co(g) << 8 | co(b) << 16 | co(w) << 24; } if (c) j.Append(","); c = true; j.Append("{\"id\":\"" + p.Id + "\",\"p\":[" + N(p.Pos.X) + "," + N(p.Pos.Y) + "," + N(p.Pos.Z) + "],\"r\":" + N(p.Rumbo) + ","); Malla(f, p.M, j); j.Append("}"); }
            }
            j.Append("],\"mapa\":[" + h.Ancho + "," + h.Alto + "],\"alto\":" + N(d.Pl.Alto) + ",\"medio\":[" + N(d.Pl.MedioX) + "," + N(d.Pl.MedioZ) + "],\"expo\":" + N(d.Exposicion) + ",\"brillo\":" + N(d.Brillo) + ",\"tinte\":" + Col(d.Tinte) + ",\"colorB\":" + Col(d.ColorB) + ",\"fuerzaB\":" + N(d.FuerzaB) + ",\"reflejos\":["); for (int i = 0; i < d.Reflejos.Count; i++) { if (i > 0) j.Append(","); j.Append("["); for (int k = 0; k < 7; k++) j.Append((k > 0 ? "," : "") + N(d.Reflejos[i][k])); j.Append("]"); } j.Append("]");
            ZonaInterior z; j.Append(",\"mojado\":" + (d.Pl.Zona("trapeado", out z) ? "[" + N(z.X0) + "," + N(z.Z0) + "," + N(z.X1) + "," + N(z.Z1) + "]" : "null")); j.Append(",\"sitios\":["); bool co2 = false; foreach (PuntoInterior p in d.Pl.Sitios) { if (co2) j.Append(","); co2 = true; j.Append("[" + N(p.Pos.X) + "," + N(p.Pos.Z) + "," + N(p.Rumbo) + "]"); } j.Append("]}"); File.WriteAllText(Path.Combine(dir, "escena.json"), j.ToString()); File.WriteAllBytes(Path.Combine(dir, "mapa.bin"), h.Mapa);
        }
    }
}
