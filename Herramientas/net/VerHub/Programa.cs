using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Cande.Previa
{
    /// <summary>dotnet run -- carpeta_salida : arma la disco, revisa cada malla y la exporta en binario con un índice JSON para visor.html.</summary>
    static class Programa
    {
        static int mal;
        static void Exige(bool si, string que) { if (!si) { mal++; Console.WriteLine("MAL " + que); } }
        static int Main(string[] a)
        {
            Stopwatch w = Stopwatch.StartNew(); DecoradoHub d = new DecoradoHub(); Console.WriteLine("disco " + w.ElapsedMilliseconds + " ms"); w.Restart(); byte[][] capas = new byte[CapaHub.Total][]; for (int i = 0; i < capas.Length; i++) capas[i] = TexturasHub.Capa(i); Console.WriteLine("texturas " + w.ElapsedMilliseconds + " ms"); w.Restart(); byte[] at = AtlasHub.Pintar(capas); Console.WriteLine("atlas " + w.ElapsedMilliseconds + " ms");
            Func<string, bool> tiene = id => (id.Length * 7 + id[0]) % 3 != 0; Dictionary<string, MallaHub> ms = new Dictionary<string, MallaHub> { { "Fijo", d.Fijo }, { "Bola", d.Bola }, { "Vinilo", d.Vinilo }, { "Cabezal", d.Cabezal }, { "Hoja", d.Hoja }, { "Saco", d.Saco }, { "Haz", d.Haz }, { "Codigo", DecoradoHub.Codigo("KDZ7QM") }, { "Fotos", DecoradoHub.Fotos(tiene) }, { "Corona", DecoradoHub.Corona() } };
            foreach (KeyValuePair<string, MallaHub> k in ms) { Revisar(k.Value, k.Key); Console.WriteLine("  " + k.Key.PadRight(8) + " vértices " + k.Value.Nv.ToString().PadLeft(7) + "  triángulos " + (k.Value.Ni / 3).ToString().PadLeft(7)); }
            Perfiles(); if (a.Length > 0) Exportar(ms, capas, at, a[0]); Console.WriteLine(mal == 0 ? "todo bien" : mal + " cosas MAL"); return mal == 0 ? 0 : 1;
        }
        /// <summary>El perfil aguanta versiones viejas, nuevas y texto roto, y no pierde nada al guardarse.</summary>
        static void Perfiles()
        {
            foreach (string t in new[] { null, "", "hola", "{", "[1,2]", "{\"finales\":7,\"huevos\":\"x\",\"bolsillos\":[\"llaves\"],\"noches\":-4,\"mejor\":99}" }) { PerfilDatos r = PerfilDatos.Leer(t); Exige(r.Finales.Count == 0 && r.Bolsillos[0] == "billetera" && r.Noches == 0 && r.MejorNoche <= 3, "perfil roto: " + t); }
            PerfilDatos v = PerfilDatos.Leer("{\"finales\":[\"mi_casa\",\"copec\"],\"ficha\":\"tala\"}"); Exige(v.Leida == 1 && v.Tiene("copec") && v.Finales["mi_casa"] == 1 && v.Ficha == "tala", "versión 1");
            PerfilDatos p = PerfilDatos.Leer("{\"v\":9,\"finales\":{\"mi_casa\":3,\"final_del_futuro\":2},\"recuerdo\":\"cono\",\"ficha\":\"pe\\\"po\",\"buenos\":[\"pepo\",\"pepo\"],\"huevos\":[\"patente\",\"nuevo\"],\"bolsillos\":[\"celular\",\"llaves\",\"billetera\"],\"sifilis\":true,\"noches\":12,\"mejor\":2,\"cosa\":{\"a\":[1]}}");
            Exige(!p.Final("mi_casa", true, "lillo") && p.Final("vieja", false, "abdo"), "nuevo o repetido"); Exige(p.Finales["mi_casa"] == 4 && p.Buenos.Count == 2 && p.Salidas.Contains("abdo") && p.Sifilis, "anota"); Exige(!p.Huevo("patente") && p.Huevo("helado") && p.Mascara(new[] { "patente", "abejas", "helado" }) == 5, "secretos"); Exige(!p.Ordenar(new[] { "celular", "celular", "llaves" }), "bolsillos repetidos");
            PerfilDatos q = PerfilDatos.Leer(p.Escribir()); Exige(q.Escribir() == p.Escribir() && q.Finales["final_del_futuro"] == 2 && q.Ficha == "pe\"po" && q.Bolsillos[2] == "billetera" && q.Huevos.Contains("nuevo") && q.Leida == PerfilDatos.Version, "ida y vuelta: " + p.Escribir()); Console.WriteLine("perfil revisado");
        }
        static void Revisar(MallaHub m, string n)
        {
            int nan = 0, nor = 0, inv = 0, fuera = 0; for (int i = 0; i < m.Ni; i++) if (m.I[i] < 0 || m.I[i] >= m.Nv) { Exige(false, "índice fuera en " + n); return; }
            Func<int, V3> P = i => new V3(m.V[i].X, m.V[i].Y, m.V[i].Z), N = i => { uint x = m.V[i].N; return new V3((sbyte)(x & 255), (sbyte)(x >> 8 & 255), (sbyte)(x >> 16 & 255)) * (1f / 127f); };
            for (int i = 0; i < m.Nv; i++) { V3 p = P(i); float s = p.X + p.Y + p.Z + m.V[i].U + m.V[i].V; if (float.IsNaN(s) || float.IsInfinity(s)) nan++; float l = N(i).Largo; if (l < 0.8f || l > 1.2f) nor++; if ((n == "Fijo" || n == "Fotos") && (Math.Abs(p.X) > 14.05f || Math.Abs(p.Z) > 9.05f || p.Y < -0.05f || p.Y > 5.25f)) { fuera++; Console.WriteLine("   fuera " + p); } }
            for (int i = 0; i < m.Ni; i += 3) { V3 a = P(m.I[i]), b = P(m.I[i + 1]), c = P(m.I[i + 2]), g = MallaHub.Cruz(b - a, c - a), no = N(m.I[i]) + N(m.I[i + 1]) + N(m.I[i + 2]); if (g.Largo > 1e-7f && g.X * no.X + g.Y * no.Y + g.Z * no.Z < -0.3f * g.Largo && ++inv <= 3) Console.WriteLine("   al revés cerca de " + a); }
            Exige(nan == 0, n + ": " + nan + " nan"); Exige(nor == 0, n + ": " + nor + " normales malas"); Exige(inv == 0, n + ": " + inv + " triángulos al revés de " + m.Ni / 3); Exige(fuera == 0, n + ": " + fuera + " vértices fuera de la sala");
        }
        static void Exportar(Dictionary<string, MallaHub> ms, byte[][] capas, byte[] atlas, string dir)
        {
            Directory.CreateDirectory(dir); StringBuilder j = new StringBuilder("{\"mallas\":{"); using (FileStream f = File.Create(Path.Combine(dir, "mallas.bin"))) { bool c = false; foreach (KeyValuePair<string, MallaHub> k in ms) { MallaHub m = k.Value; j.Append((c ? "," : "") + "\"" + k.Key + "\":{\"v\":" + f.Position + ",\"nv\":" + m.Nv + ",\"ni\":" + m.Ni + "}"); c = true; f.Write(MemoryMarshal.AsBytes(new ReadOnlySpan<VertHub>(m.V, 0, m.Nv))); f.Write(MemoryMarshal.AsBytes(new ReadOnlySpan<int>(m.I, 0, m.Ni))); } }
            using (FileStream f = File.Create(Path.Combine(dir, "capas.bin"))) foreach (byte[] b in capas) f.Write(b, 0, b.Length); File.WriteAllBytes(Path.Combine(dir, "atlas.bin"), atlas);
            j.Append("},\"tiempos\":["); LuzDisco[] l = new LuzDisco[LucesHub.Total]; for (int t = 0; t < 8; t++) { float s = 3.1f + t * 2.37f; LucesHub.Llenar(s, 0.6f, l); j.Append((t > 0 ? "," : "") + "{\"t\":" + F(s) + ",\"golpe\":" + F(LucesHub.Golpe(s)) + ",\"luces\":["); for (int i = 0; i < l.Length; i++) j.Append((i > 0 ? "," : "") + "[" + V(l[i].Pos) + "," + F(l[i].Alcance) + "," + V(l[i].Color) + "," + V(l[i].Dir) + "," + F(l[i].Abre) + "]"); j.Append("]}"); }
            j.Append("],\"vinilos\":[" + V(DecoradoHub.Vinilos[0]) + "," + V(DecoradoHub.Vinilos[1]) + "],\"saco\":[" + V(DecoradoHub.SacoPos) + "],\"bola\":[" + V(MedidasHub.Bola) + "],\"hojas\":[" + V(DecoradoHub.HojaO) + "," + V(DecoradoHub.HojaE) + "]}"); File.WriteAllText(Path.Combine(dir, "escena.json"), j.ToString());
        }
        static string F(float v) { return v.ToString("0.####", CultureInfo.InvariantCulture); }
        static string V(V3 v) { return F(v.X) + "," + F(v.Y) + "," + F(v.Z); }
    }
}
