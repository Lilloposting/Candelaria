using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Cande;
using Cande.Puro;
using Cande.Vista.Ola2;

namespace VerSalida
{
    /// <summary>VerSalida personajes.json mapa.json salida.json t1 t2 ...  exporta esos instantes.   VerSalida personajes.json mapa.json revisar  prueba muchos grupos.</summary>
    static class Programa
    {
        static readonly CultureInfo inv = CultureInfo.InvariantCulture; static IMundo mundo; static Catalogo cat;
        // el mismo grupo que Simulador/Programa.cs (Noche)
        static readonly string[] ids = { "pablo", "lillo", "abdo", "tuto", "tala", "pascal", "ian" }; static readonly int[] curado = { 72, 58, 91, 66, 48, 77, 35 };
        static int Main(string[] a)
        {
            cat = Catalogo.Leer(File.ReadAllText(a[0])); mundo = MapaPueblo.Leer(File.ReadAllText(a[1])); return a[2] == "revisar" ? Revisar() : a.Length > 3 && a[3] == "regador" ? Regador(a[2]) : Exportar(a);
        }
        static Coreografia Armar(string[] g, int[] cu, int semilla)
        {
            Lugar c = mundo.BuscarLugar("candelaria"); V2 ini = c.Entrada, d = Mate.Dir(c.RumboEntrada); List<QuienSale> l = new List<QuienSale>();
            for (int i = 0; i < g.Length; i++) { V2 p = ini + d * (2f + i / 4 * 1.4f) + d.Derecha * ((i % 4 - 1.5f) * 1.4f); FichaJugable f = cat.Jugable(g[i]); l.Add(new QuienSale { Id = i + 1, Curadera = cu[i], Meta = p.Con(mundo.Suelo(p.X, p.Z, 2f)), Frase = f.Frases[(semilla + i + 1) % f.Frases.Count] }); }
            return new Coreografia(l, ini, c.RumboEntrada, semilla, (x, z) => mundo.Suelo(x, z, 3f));
        }
        /// <summary>Nadie se teletransporta, todos salen, se cae uno, lo paran y al final cada uno queda donde lo dejo la sala.</summary>
        static int Revisar()
        {
            int malas = 0, casos = 0; Action<bool, string> si = (b, q) => { if (!b && ++malas < 20) Console.WriteLine("MAL " + q); }; for (int s = 1; s <= 60; s++)
            {
                Azar az = new Azar(s); int n = 1 + s % 8; string[] g = new string[n]; int[] cu = new int[n]; for (int i = 0; i < n; i++) { g[i] = cat.Jugables[(s * 5 + i * 3) % cat.Jugables.Count].Id; cu[i] = az.Entre(14, 100); } Coreografia k = Armar(g, cu, s); casos++; float juntos = 0f; V3 de, mira; float fov;
                foreach (QuienSale q in k.Gente)
                {
                    PasoSalida antes = k.Paso(q, 0f); si(!antes.Afuera, "parte adentro " + s); bool flop = false; float lejos = 0f, sube = 0f; for (float t = 0f; t <= Coreografia.Dura; t += 1f / 60f) { PasoSalida p = k.Paso(q, t); float v = V2.Dist(p.Pos.XZ, antes.Pos.XZ) * 60f; sube = Math.Max(sube, Math.Abs(p.Pos.Y - antes.Pos.Y)); si(!(v > 7.5f), "salto de " + v.ToString("0.0") + " m/s semilla " + s + " t " + t.ToString("0.00") + (q == k.Cae ? " cae" : q == k.Ayuda ? " ayuda" : "")); si(!float.IsNaN(p.Pos.X + p.Pos.Y + p.Pos.Z + p.Rumbo + p.Vel.X), "NaN"); flop |= p.Pose == Estado.Flop; lejos = Math.Max(lejos, V2.Dist(p.Pos.XZ, q.Meta.XZ)); antes = p; }
                    si(antes.Afuera && V3.Dist(antes.Pos, q.Meta) < 0.12f, "termina a " + V3.Dist(antes.Pos, q.Meta).ToString("0.00") + " m de su lugar, semilla " + s); si(flop == (q == k.Cae), "solo se cae uno"); si(antes.Pose == Estado.DePie, "termina de pie"); si(sube < 0.09f, "escalon de golpe " + sube); si(lejos < 9f, "se fue muy lejos " + lejos);
                }
                for (float t = 0f; t < Coreografia.Dura; t += 0.1f) { k.Camara(t, out de, out mira, out fov); si(de.Y > mundo.Suelo(de.X, de.Z, de.Y) + 0.3f && fov > 20f && fov < 80f, "camara bajo el piso"); if (k.Gente.Count > 1) for (int i = 0; i < k.Gente.Count; i++) for (int j = 0; j < i; j++) { PasoSalida x = k.Paso(k.Gente[i], t), y = k.Paso(k.Gente[j], t); if (x.Afuera && y.Afuera && V3.Dist(x.Pos, y.Pos) < 0.42f) juntos += 0.1f; } }
                if (juntos > 1.4f) Console.WriteLine("  aviso: semilla " + s + " con " + n + ": " + juntos.ToString("0.0") + " s unos encima de otros"); for (int i = 1; i < k.Momentos.Count; i++) si(k.Momentos[i].T >= k.Momentos[i - 1].T && k.Momentos[i].T < Coreografia.Dura, "libreto en orden");
            }
            Console.WriteLine(casos + " grupos, " + malas + " fallas"); return malas == 0 ? 0 : 1;
        }

        sealed class Cuerpo { public string Id; public Cuerpo3 C; public Animador A; public QuienSale Q; public Estado Pose; public V3 Pos; public float Rumbo, Curadera; }
        static int Exportar(string[] a)
        {
            List<float> ts = new List<float>(); for (int i = 3; i < a.Length; i++) ts.Add(float.Parse(a[i], inv)); ts.Sort(); Coreografia k = Armar(ids, curado, 7); List<Cuerpo> cs = new List<Cuerpo>(); foreach (QuienSale q in k.Gente) cs.Add(Nuevo(ids[q.Id - 1], Rasgos.De(cat.Jugable(ids[q.Id - 1])), q)); Cuerpo g = Nuevo("guardia_candelaria", Rasgos.De(cat.Npc("guardia_candelaria")), null), w = Nuevo("el_wajeado", Rasgos.De(cat.Npc("el_wajeado")), null); g.Pos = k.PosGuardia; g.Rumbo = k.RumboGuardia; w.Pos = k.PosWajeado; w.Rumbo = k.RumboWajeado; w.Pose = Estado.Durmiendo; w.Curadera = 95f; cs.Add(g); cs.Add(w);
            StringBuilder s = new StringBuilder("{\"gente\":["); for (int i = 0; i < cs.Count; i++) { if (i > 0) s.Append(','); s.Append("{\"id\":\"" + cs[i].Id + "\",\"padre\":[" + string.Join(",", H.Padre) + "],\"abs\":["); for (int h = 0; h < H.Total; h++) { if (h > 0) s.Append(','); N(s, cs[i].C.Abs[h].X); N(s, cs[i].C.Abs[h].Y); N(s, cs[i].C.Abs[h].Z, true); } s.Append("],\"malla\":"); Escribe(cs[i].C.M, s); s.Append('}'); }
            Lugar c = mundo.BuscarLugar("candelaria"); s.Append("],\"puerta\":["); N(s, c.Entrada.X); N(s, mundo.Suelo(c.Entrada.X - 1f, c.Entrada.Z, 3f)); N(s, c.Entrada.Z); N(s, c.RumboEntrada, true); s.Append("],\"charco\":["); N(s, w.Pos.X); N(s, w.Pos.Y); N(s, w.Pos.Z, true); s.Append("],\"tomas\":["); int mo = 0, hechas = 0; const float dt = 1f / 60f; for (int i = 0; i < 40; i++) foreach (Cuerpo x in cs) Anima(k, x, 0f, dt);
            for (float t = 0f; hechas < ts.Count; t += dt)
            {
                while (mo < k.Momentos.Count && k.Momentos[mo].T <= t) { Momento m = k.Momentos[mo++]; Cuerpo x = m.Quien == Coreografia.Guardia ? g : m.Quien == Coreografia.Wajeado ? w : m.Quien > 0 ? cs[m.Quien - 1] : null; Gesto ge; if (x == null) continue; if (m.Que == "decir") x.A.Decir(m.Txt); else if (m.Que == "gesto" && Enum.TryParse(m.Txt, out ge)) x.A.Hacer(ge); } foreach (Cuerpo x in cs) Anima(k, x, t, dt); if (t + dt * 0.5f < ts[hechas]) continue;
                V3 de, mira; float fov; k.Camara(t, out de, out mira, out fov); if (hechas++ > 0) s.Append(','); s.Append("{\"t\":"); N(s, t); s.Append("\"cam\":["); N(s, de.X); N(s, de.Y); N(s, de.Z); N(s, mira.X); N(s, mira.Y); N(s, mira.Z); N(s, fov, true); s.Append("],\"cuerpos\":[");
                for (int i = 0; i < cs.Count; i++) { Cuerpo x = cs[i]; if (i > 0) s.Append(','); bool ve = x.Q == null || k.Paso(x.Q, t).Afuera; s.Append("{\"v\":" + (ve ? 1 : 0) + ",\"p\":["); N(s, x.Pos.X); N(s, x.Pos.Y); N(s, x.Pos.Z); N(s, x.Rumbo, true); s.Append("],\"h\":["); for (int h = 0; h < H.Total; h++) { if (h > 0) s.Append(','); Animador an = x.A; N(s, an.Pos[h].X); N(s, an.Pos[h].Y); N(s, an.Pos[h].Z); N(s, an.Rot[h].X); N(s, an.Rot[h].Y); N(s, an.Rot[h].Z); N(s, an.Rot[h].W); N(s, an.Esc[h].X); N(s, an.Esc[h].Y); N(s, an.Esc[h].Z, true); } s.Append("]}"); } s.Append("]}");
            }
            s.Append("]}"); File.WriteAllText(a[2], s.ToString()); string d = Path.GetDirectoryName(Path.GetFullPath(a[2])); File.WriteAllBytes(Path.Combine(d, "atlas.bin"), Atlas.Pintar()); File.WriteAllBytes(Path.Combine(d, "pelo.bin"), TexturaPelo.Pintar()); Console.WriteLine("listo " + a[2]); return 0;
        }
        /// <summary>El Regador hablandole en la cara a Lillo: para mirar la rociada (monitos3.js, tomaRegador) con los monitos de verdad.</summary>
        static int Regador(string salida)
        {
            Lugar c = mundo.BuscarLugar("candelaria"); float r = c.RumboEntrada; V2 d = Mate.Dir(r), p = c.Entrada + d * 4f; Cuerpo[] cs = { Nuevo("el_regador", Rasgos.De(cat.Npc("el_regador")), null), Nuevo("lillo", Rasgos.De(cat.Jugable("lillo")), null) }; for (int i = 0; i < 2; i++) { V2 q = p + d.Derecha * (i * 1.8f - 0.9f); cs[i].Pos = q.Con(mundo.Suelo(q.X, q.Z, 3f)); cs[i].Rumbo = Mate.Rumbo(d.Derecha * (i == 0 ? 1f : -1f)); cs[i].Curadera = i == 0 ? 30f : 60f; }
            cs[0].A.Decir("Es que si te cuento no me vai a creer, perro, en serio"); foreach (Cuerpo x in cs) for (int i = 0; i < 40; i++) x.A.Paso(new EntradaAnim { Pose = Estado.DePie, Rumbo = x.Rumbo, Curadera = x.Curadera, TPose = i / 60f }, 1f / 60f);
            StringBuilder s = new StringBuilder("{\"gente\":["); for (int i = 0; i < 2; i++) { if (i > 0) s.Append(','); s.Append("{\"id\":\"" + cs[i].Id + "\",\"padre\":[" + string.Join(",", H.Padre) + "],\"abs\":["); for (int h = 0; h < H.Total; h++) { if (h > 0) s.Append(','); N(s, cs[i].C.Abs[h].X); N(s, cs[i].C.Abs[h].Y); N(s, cs[i].C.Abs[h].Z, true); } s.Append("],\"malla\":"); Escribe(cs[i].C.M, s); s.Append('}'); }
            s.Append("],\"puerta\":["); N(s, c.Entrada.X); N(s, mundo.Suelo(c.Entrada.X - 1f, c.Entrada.Z, 3f)); N(s, c.Entrada.Z); N(s, r, true); V2 cam = p + d * 4.2f + d.Derecha * 0.5f; s.Append("],\"charco\":["); N(s, cs[0].Pos.X); N(s, cs[0].Pos.Y); N(s, cs[0].Pos.Z, true); s.Append("],\"tomas\":[{\"t\":3,\"cam\":["); N(s, cam.X); N(s, cs[0].Pos.Y + 1.7f); N(s, cam.Z); N(s, p.X); N(s, cs[0].Pos.Y + 0.85f); N(s, p.Z); N(s, 42f, true); s.Append("],\"cuerpos\":[");
            for (int i = 0; i < 2; i++) { Animador an = cs[i].A; if (i > 0) s.Append(','); s.Append("{\"v\":1,\"p\":["); N(s, cs[i].Pos.X); N(s, cs[i].Pos.Y); N(s, cs[i].Pos.Z); N(s, cs[i].Rumbo, true); s.Append("],\"h\":["); for (int h = 0; h < H.Total; h++) { if (h > 0) s.Append(','); N(s, an.Pos[h].X); N(s, an.Pos[h].Y); N(s, an.Pos[h].Z); N(s, an.Rot[h].X); N(s, an.Rot[h].Y); N(s, an.Rot[h].Z); N(s, an.Rot[h].W); N(s, an.Esc[h].X); N(s, an.Esc[h].Y); N(s, an.Esc[h].Z, true); } s.Append("]}"); }
            s.Append("]}]}"); File.WriteAllText(salida, s.ToString()); string dir = Path.GetDirectoryName(Path.GetFullPath(salida)); File.WriteAllBytes(Path.Combine(dir, "atlas.bin"), Atlas.Pintar()); File.WriteAllBytes(Path.Combine(dir, "pelo.bin"), TexturaPelo.Pintar()); Console.WriteLine("listo " + salida); return 0;
        }
        static Cuerpo Nuevo(string id, Rasgos r, QuienSale q) { Cuerpo3 c = Cuerpo3.Armar(r, 1f); return new Cuerpo { Id = id, C = c, A = new Animador(c), Q = q, Curadera = q != null ? q.Curadera : 25f }; }
        static void Anima(Coreografia k, Cuerpo x, float t, float dt) { EntradaAnim e = new EntradaAnim { Pose = x.Pose, Rumbo = x.Rumbo, Curadera = x.Curadera, TPose = t }; if (x.Q != null) { PasoSalida p = k.Paso(x.Q, t); x.Pos = p.Pos; x.Rumbo = p.Rumbo; e.Pose = p.Pose; e.Vel = p.Vel; e.Rumbo = p.Rumbo; e.TPose = p.TPose; } x.A.Paso(e, dt); }
        static void N(StringBuilder s, float v, bool fin = false) { s.Append(v.ToString("0.####", inv)); if (!fin) s.Append(','); }
        static void Escribe(Malla m, StringBuilder s)
        {
            int n = m.Vertices; s.Append("{\"p\":["); for (int i = 0; i < n; i++) { if (i > 0) s.Append(','); N(s, m.P[i].X); N(s, m.P[i].Y); N(s, m.P[i].Z, true); } s.Append("],\"n\":["); for (int i = 0; i < n; i++) { if (i > 0) s.Append(','); N(s, m.N[i].X); N(s, m.N[i].Y); N(s, m.N[i].Z, true); } s.Append("],\"t\":["); for (int i = 0; i < n; i++) { if (i > 0) s.Append(','); N(s, m.Tan[i].X); N(s, m.Tan[i].Y); N(s, m.Tan[i].Z, true); }
            s.Append("],\"c\":["); for (int i = 0; i < n; i++) { if (i > 0) s.Append(','); N(s, m.C[i].R); N(s, m.C[i].G); N(s, m.C[i].B); N(s, m.C[i].A, true); } s.Append("],\"u\":["); for (int i = 0; i < n; i++) { if (i > 0) s.Append(','); N(s, m.U[i].U); N(s, m.U[i].V); N(s, m.U[i].S); N(s, m.U[i].T, true); } s.Append("],\"bi\":["); for (int i = 0; i < n; i++) { if (i > 0) s.Append(','); s.Append(m.B0[i]).Append(',').Append(m.B1[i]).Append(',').Append(m.B2[i]).Append(",0"); }
            s.Append("],\"bw\":["); for (int i = 0; i < n; i++) { if (i > 0) s.Append(','); float c = m.W2[i], a = m.W[i] * (1f - c); N(s, a); N(s, 1f - c - a); N(s, c); s.Append('0'); } s.Append("],\"liso\":[").Append(string.Join(",", m.Liso)).Append("],\"pelo\":[").Append(string.Join(",", m.Pelo)).Append("]}");
        }
    }
}
