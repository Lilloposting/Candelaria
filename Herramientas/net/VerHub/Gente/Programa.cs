using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Cande;
using Cande.Puro;

namespace VerHubGente
{
    /// <summary>dotnet run -- personajes.json carpeta_salida : deja gente.bin y gente.json con grupos de monitos ya posados (metros locales de la disco).</summary>
    static class Programa
    {
        sealed class Uno { public string Id; public Estado Pose = Estado.DePie; public V3 Pos; public float Rumbo, Curadera = 40f; public int Baile; public string Gesto = ""; }
        static Uno U(string id, float x, float y, float z, float rumbo, int baile = -1, float cu = 40f, Estado p = Estado.DePie, string gesto = "") { return new Uno { Id = id, Pos = new V3(x, y, z), Rumbo = rumbo, Baile = Math.Max(0, baile), Curadera = cu, Pose = baile >= 0 ? Estado.Bailando : p, Gesto = gesto }; }
        static Uno U(string id, V3 p, float rumbo, int baile = -1, Estado e = Estado.DePie) { return U(id, p.X, p.Y, p.Z, rumbo, baile, 45f, e); }
        static int Main(string[] a)
        {
            Catalogo cat = Catalogo.Leer(File.ReadAllText(a[0])); const float PI = Mate.PI; Dictionary<string, Uno[]> g = new Dictionary<string, Uno[]>
            {
                { "elegir", new[] { U("lillo", 0f, 0.012f, -2.35f, PI + 0.12f, -1, 40f, Estado.DePie, "saludar"), U("tala", -0.55f, 0f, -0.15f, PI, 2), U("ian", 1.2f, 0f, -0.25f, PI - 0.1f, 3) } },
                { "elegir2", new[] { U("tala", 0f, 0.012f, -2.35f, PI - 0.1f, 2) } },
                { "noche", new[] { U("bartender", MedidasHub.Bartender, PI * 0.5f), U("dj", MedidasHub.Dj, PI, 0), U("guardia_candelaria", MedidasHub.Guardia, 0f), U("el_wajeado", MedidasHub.Wajeado, PI * 0.75f, -1, Estado.Durmiendo), U("el_regador", MedidasHub.Regador, -1.2f), U("la_que_jotea", MedidasHub.Minas[0], MedidasHub.MinasRumbo[0]), U("influencer", MedidasHub.Minas[1], MedidasHub.MinasRumbo[1], 1), U("promotora", MedidasHub.Minas[2], MedidasHub.MinasRumbo[2]), U("la_del_after", MedidasHub.Minas[3], MedidasHub.MinasRumbo[3], 3), U("pablo", -1.6f, 0f, 1.4f, 2.6f, 0), U("lillo", 0.4f, 0f, -0.6f, 3.0f, 4), U("abdo", -0.7f, 0f, 2.6f, 2.2f, 5), U("valde", 2.4f, 0f, 0.4f, -2.6f, 2), U("tuto", -2.6f, 0f, -0.9f, 1.9f, 3), U("pepo", -10.2f, 0f, 2.6f, -1.4f), U("kevin", -10.2f, 0f, 4.5f, -1.9f), U("prato", 9.4f, 0f, 7.2f, 0.2f), U("camilo", 11.9f, 0f, 0.6f, 1.4f) } }
            };
            MemoryStream b = new MemoryStream(); BinaryWriter w = new BinaryWriter(b); StringBuilder j = new StringBuilder("{"); bool c1 = false; foreach (KeyValuePair<string, Uno[]> k in g) { if (c1) j.Append(','); c1 = true; j.Append("\"" + k.Key + "\":["); bool c2 = false; foreach (Uno u in k.Value) { FichaJugable f = cat.Jugable(u.Id); FichaNpc n = cat.Npc(u.Id); if (f == null && n == null) { Console.WriteLine("no existe " + u.Id); continue; } if (c2) j.Append(','); c2 = true; j.Append(Escribir(w, u, f != null ? Rasgos.De(f) : Rasgos.De(n))); } j.Append(']'); }
            j.Append('}'); File.WriteAllBytes(Path.Combine(a[1], "gente.bin"), b.ToArray()); File.WriteAllText(Path.Combine(a[1], "gente.json"), j.ToString()); File.WriteAllBytes(Path.Combine(a[1], "gente_atlas.bin"), Atlas.Pintar()); File.WriteAllBytes(Path.Combine(a[1], "gente_pelo.bin"), TexturaPelo.Pintar()); Console.WriteLine("gente " + b.Length / 1048576 + " MB"); return 0;
        }
        static string Escribir(BinaryWriter w, Uno u, Rasgos r)
        {
            Cuerpo3 c = Cuerpo3.Armar(r, 1f); Animador an = new Animador(c); int pasos = 150; for (int i = 0; i < pasos; i++) { if (i == pasos - 28 && u.Gesto != "") { Gesto q; if (Enum.TryParse(u.Gesto, true, out q)) an.Hacer(q); } an.Paso(new EntradaAnim { Pose = u.Pose, Rumbo = u.Rumbo, Curadera = u.Curadera, TPose = i / 60f, Baile = u.Baile }, 1f / 60f); }
            Malla m = c.M; long v = w.BaseStream.Position; for (int i = 0; i < m.Vertices; i++)
            {
                float w2 = m.W2[i], w0 = m.W[i] * (1f - w2), w1 = 1f - w2 - w0; V3 p = Lleva(c, an, m.B0[i], V(m.P[i]), true) * w0 + Lleva(c, an, m.B1[i], V(m.P[i]), true) * w1 + Lleva(c, an, m.B2[i], V(m.P[i]), true) * w2, n = (Lleva(c, an, m.B0[i], V(m.N[i]), false) * w0 + Lleva(c, an, m.B1[i], V(m.N[i]), false) * w1 + Lleva(c, an, m.B2[i], V(m.N[i]), false) * w2).Normal, t = Lleva(c, an, m.B0[i], V(m.Tan[i]), false);
                p = Gira(p, u.Rumbo) + u.Pos; n = Gira(n, u.Rumbo); t = Gira(t, u.Rumbo); foreach (V3 q in new[] { p, n, t }) { w.Write(q.X); w.Write(q.Y); w.Write(q.Z); } w.Write(m.C[i].R); w.Write(m.C[i].G); w.Write(m.C[i].B); w.Write(m.C[i].A); w.Write(m.U[i].U); w.Write(m.U[i].V); w.Write(m.U[i].S); w.Write(m.U[i].T);
            }
            long l = w.BaseStream.Position; int nl = 0, np = 0; foreach (int i in m.Liso) { w.Write(i); nl++; } long pe = w.BaseStream.Position; foreach (int i in m.Pelo) { w.Write(i); np++; } return "{\"v\":" + v + ",\"nv\":" + m.Vertices + ",\"l\":" + l + ",\"nl\":" + nl + ",\"p\":" + pe + ",\"np\":" + np + ",\"en\":[" + F(u.Pos.X) + "," + F(u.Pos.Y) + "," + F(u.Pos.Z) + "," + (u.Pose == Estado.Durmiendo ? "0.72" : "0.45") + "]}";
        }
        static string F(float v) { return v.ToString("0.###", CultureInfo.InvariantCulture); }
        static V3 V(V3 p) { return p; }
        static V3 Gira(V3 p, float r) { float c = Mate.Cos(r), s = Mate.Sen(r); return new V3(p.X * c + p.Z * s, p.Y, -p.X * s + p.Z * c); }
        static V3 Lleva(Cuerpo3 c, Animador a, int h, V3 p, bool punto)
        {
            if (punto) p = p - V(c.Abs[h]); while (h >= 0) { V3 e = V(a.Esc[h]); p = new V3(p.X * e.X, p.Y * e.Y, p.Z * e.Z); var q = a.Rot[h]; V3 x = new V3((float)q.X, (float)q.Y, (float)q.Z), t = Cruz(x, p) * 2f; p = p + t * (float)q.W + Cruz(x, t); if (punto) p = p + V(a.Pos[h]); h = H.Padre[h]; } return p;
        }
        static V3 Cruz(V3 a, V3 b) { return new V3(a.Y * b.Z - a.Z * b.Y, a.Z * b.X - a.X * b.Z, a.X * b.Y - a.Y * b.X); }
    }
}
