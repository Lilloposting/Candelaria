using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using Cande.Puro;

namespace Cande.Visor
{
    /// <summary>Uso: exportar &lt;carpeta con .md o personajes.json&gt; &lt;salida&gt; [pedido...]. Un pedido es "id", "id:Pose:marcas:extra:velocidad:segundos:curadera:frase", "auto:tipo", "item:clave" u "objeto:tipo:variante". "revisar" solo comprueba.</summary>
    public static class Exportar
    {
        static readonly CultureInfo inv = CultureInfo.InvariantCulture;
        public static int Main(string[] a)
        {
            Catalogo cat = Leer(a[0]); string sal = a[1]; if (sal == "revisar") return Revisar(cat); Directory.CreateDirectory(sal);
            File.WriteAllBytes(Path.Combine(sal, "atlas.bin"), Atlas.Pintar()); File.WriteAllBytes(Path.Combine(sal, "pelo.bin"), TexturaPelo.Pintar());
            StringBuilder sb = new StringBuilder("["); for (int i = 2; i < a.Length; i++) { if (i > 2) sb.Append(','); Grupo(cat, a[i], sb); } sb.Append(']'); File.WriteAllText(Path.Combine(sal, "escena.json"), sb.ToString()); return 0;
        }

        /// <summary>Acepta personajes.json o la carpeta Personajes con los .md (solo lee la cabecera).</summary>
        public static Catalogo Leer(string ruta)
        {
            if (File.Exists(ruta)) return Catalogo.Leer(File.ReadAllText(ruta)); Catalogo c = new Catalogo(); List<string> f = new List<string>(Directory.GetFiles(Path.Combine(ruta, "Jugables"), "*.md")); f.Sort(StringComparer.Ordinal);
            foreach (string x in f) { Dictionary<string, string> d = Cabecera(x); c.Agregar(new FichaJugable { Id = d["id"], Nombre = V(d, "nombre"), Titulo = V(d, "titulo"), ColorPelaje = V(d, "color_pelaje"), ColorSecundario = V(d, "color_secundario"), Pelo = V(d, "pelo"), Accesorio = V(d, "accesorio"), Silueta = V(d, "silueta"), ItemInicial = V(d, "item_inicial") }); }
            f = new List<string>(Directory.GetFiles(Path.Combine(ruta, "NPCs"), "*.md")); f.Sort(StringComparer.Ordinal); foreach (string x in f) { Dictionary<string, string> d = Cabecera(x); c.Agregar(new FichaNpc { Id = d["id"], Nombre = V(d, "nombre"), Clase = V(d, "clase"), Titulo = V(d, "titulo"), ColorPelaje = V(d, "color_pelaje"), ColorSecundario = V(d, "color_secundario"), Accesorio = V(d, "accesorio") }); }
            return c;
        }
        static string V(Dictionary<string, string> d, string k) { string s; return d.TryGetValue(k, out s) ? s : ""; }
        static Dictionary<string, string> Cabecera(string ruta) { Dictionary<string, string> d = new Dictionary<string, string>(); int n = 0; foreach (string l in File.ReadLines(ruta)) { if (l.StartsWith("---")) { if (++n == 2) break; continue; } int i = l.IndexOf(':'); if (i > 0 && l[0] != ' ') d[l.Substring(0, i)] = l.Substring(i + 1).Trim().Trim('"'); } return d; }

        /// <summary>Items de encuentros y de la ola 2 que no estan en CatalogoItems.</summary>
        static readonly string[] Nuevos = { "nueve_regla", "vote_kick", "pasador", "chaqueta_puerto", "paraguas", "paleta", "nerf_agua", "siete_canciones", "cartilla_mufa", "chocolate_dubai", "trombon", "tubo_carton", "malvavisco", "balde_champions", "bolsa_llena", "bolsa_waja", "cajita_feliz", "chicles", "combo_499", "empanada", "fanta", "miguelayo", "mota", "perfume", "picante", "pipeno", "pizza", "siete_carnes", "tequila", "torta", "trencito", "vasito_cheddar", "velas", "zapato" };
        static int Revisar(Catalogo cat)
        {
            int malas = 0, total = 0, tmax = 0; List<Rasgos> rs = new List<Rasgos>(); foreach (FichaJugable f in cat.Jugables) rs.Add(Rasgos.De(f)); foreach (FichaNpc f in cat.Npcs) rs.Add(Rasgos.De(f)); rs.Add(Rasgos.Cualquiera(3)); rs.Add(Rasgos.De(new FichaNpc { Id = "nuevo", Accesorio = "gorro, lentes y bufanda", Titulo = "alto y flaco" }));
            System.Diagnostics.Stopwatch reloj = System.Diagnostics.Stopwatch.StartNew();
            foreach (Rasgos r0 in rs) foreach (float det in new[] { 1f, 0.55f, 0.34f })
                {
                    Cuerpo3 c = Cuerpo3.Armar(r0, det); string p = c.M.Revisar(H.Total); total++; tmax = Math.Max(tmax, c.M.Vertices); if (det == 1f || p != null) Console.WriteLine((r0.Id + "                    ").Substring(0, 20) + " d" + det.ToString("0.00", inv) + " v " + c.M.Vertices + " liso " + c.M.Liso.Count / 3 + " pelo " + c.M.Pelo.Count / 3 + " alto " + r0.Alto.ToString("0.00", inv) + (p == null ? "" : "  MAL: " + p)); if (p != null) malas++;
                    if (det != 1f) continue; Animador an = new Animador(c);   // corre todos los estados y gestos buscando numeros invalidos
                    foreach (Estado es in Enum.GetValues(typeof(Estado))) for (int k = 0; k < 40; k++) { EntradaAnim e = new EntradaAnim { Pose = es, Vel = new V3(Mate.Sen(k * 0.3f) * 5f, k % 7 - 3, 4f), Rumbo = k * 0.2f, Curadera = k * 2.5f, Extra = (byte)(k % 4), Marcas = (Marca)(1 << (k % 16)), Baile = k }; if (k % 9 == 0) { an.Hacer((Gesto)(k / 9 + (int)es % 12)); an.Decir("¡Falta 1!"); } an.Paso(e, k % 11 == 0 ? 0.1f : 0.016f); for (int h = 0; h < H.Total; h++) { Q4 q = an.Rot[h]; float s = q.X + q.Y + q.Z + q.W + an.Pos[h].Largo + an.Esc[h].Largo; if (float.IsNaN(s) || float.IsInfinity(s) || an.Pos[h].Largo > 4f) { Console.WriteLine("  MAL animacion " + r0.Id + " " + es + " " + H.Nombre[h] + " " + an.Pos[h]); malas++; h = 99; k = 99; } } }
                }
            for (int t = 0; t < Coches.Tipos; t++) { Malla m = new Malla(); Coches.Carroceria(m, t, t * 3); Coches.Ruedas(m, t); string p = m.Revisar(1); if (p != null) { malas++; Console.WriteLine("auto " + t + " MAL " + p); } Malla v = new Malla(); Coches.Vidrios(v, t); p = v.Revisar(1); if (p != null) { malas++; Console.WriteLine("vidrio " + t + " MAL " + p); } Console.WriteLine("auto " + t + " v " + m.Vertices + " t " + m.Liso.Count / 3); }
            foreach (ItemInfo it in CatalogoItems.Todos) { string k = it.Id; Malla m = new Malla(); Utiles.Dibujar(m, Utiles.Clave(k)); if (Utiles.Clave(k) == "paquete") Console.WriteLine("item sin forma: " + k); string p = m.Revisar(1); if (p != null) { malas++; Console.WriteLine("item " + k + " MAL " + p); } } foreach (string k in Nuevos) if (Utiles.Clave(k) == "paquete") Console.WriteLine("item sin forma: " + k); for (int t = 0; t <= 18; t++) for (int va = 0; va < (t == Utiles.OUtileria ? 20 : 5); va++) { Malla m = Utiles.Objeto(t, va); string p = m.Revisar(1); if (p != null) { malas++; Console.WriteLine("objeto " + t + " MAL " + p); } }
            Velocimetro(rs); malas += Pisadas(rs);
            Console.WriteLine(total + " cuerpos, " + malas + " malos, maximo " + tmax + " vertices, " + reloj.ElapsedMilliseconds + " ms"); return malas == 0 ? 0 : 1;
        }

        /// <summary>Al caminar el pie mas bajo tiene que ir cerca del suelo: ni enterrado ni flotando.</summary>
        static int Pisadas(List<Rasgos> rs)
        {
            int malas = 0; float peor = 0f; string quien = ""; foreach (Rasgos r in rs)
            {
                if (r.Molde != Molde.Monito) continue; Cuerpo3 c = Cuerpo3.Armar(r, 0.34f); foreach (float v in new[] { 0f, 1.5f, 3.2f })
                {
                    Animador a = new Animador(c); EntradaAnim e = new EntradaAnim { Pose = Estado.DePie, Vel = new V3(0f, 0f, v), Curadera = 20f }; float suma = 0f, abajo = 9f; for (int k = 0; k < 240; k++) { a.Paso(e, 1f / 60f); if (k < 120) continue; float y = Math.Min(Alto(a, H.PieI), Alto(a, H.PieD)) - 0.07f * r.Escala; suma += y; abajo = Math.Min(abajo, y); }
                    float m = suma / 120f; if (Math.Abs(m) > Math.Abs(peor)) { peor = m; quien = r.Id + " a " + v; } if (m > 0.05f || abajo < -0.07f) { malas++; Console.WriteLine("  MAL pisada " + r.Id + " a " + v.ToString(inv) + " m/s: media " + m.ToString("0.000", inv) + " minimo " + abajo.ToString("0.000", inv)); }
                }
            }
            Console.WriteLine("pisada mas lejos del suelo: " + peor.ToString("0.000", inv) + " m, " + quien); return malas;
        }
        static float Alto(Animador a, int h) { V3 p = new V3(0f, 0f, 0f); while (h >= 0) { V3 q = new V3(p.X * a.Esc[h].X, p.Y * a.Esc[h].Y, p.Z * a.Esc[h].Z); p = a.Pos[h] + a.Rot[h].Rotar(q); h = H.Padre[h]; } return p.Y; }

        /// <summary>Cuanto cuesta animar 40 cuerpos por cuadro y cuanta basura deja (tiene que ser cero).</summary>
        static void Velocimetro(List<Rasgos> rs)
        {
            Animador[] an = new Animador[40]; for (int i = 0; i < 40; i++) an[i] = new Animador(Cuerpo3.Armar(rs[i % rs.Count], 0.34f)); EntradaAnim e = new EntradaAnim { Pose = Estado.DePie, Vel = new V3(0f, 0f, 3.2f), Curadera = 60f }; for (int k = 0; k < 120; k++) foreach (Animador a in an) a.Paso(e, 0.0166f);
            long b = GC.GetAllocatedBytesForCurrentThread(); System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew(); for (int k = 0; k < 600; k++) for (int i = 0; i < 40; i++) an[i].Paso(e, 0.0166f); Console.WriteLine("animar 40 cuerpos: " + (w.Elapsed.TotalMilliseconds / 600.0).ToString("0.000", inv) + " ms por cuadro, basura " + (GC.GetAllocatedBytesForCurrentThread() - b) + " bytes");
        }

        /// <summary>"auto:0:0:lillo,tuto*" sienta pasajeros (con * va dormido); "carga:prato:kevin" pone a kevin en los brazos de prato.</summary>
        static void Grupo(Catalogo cat, string pedido, StringBuilder sb)
        {
            string[] p = pedido.Split(':'); if (p[0] == "auto" && p.Length > 3) { Uno(cat, pedido, sb); int t = int.Parse(p[1]); string[] q = p[3].Split(','); for (int i = 0; i < q.Length; i++) { sb.Append(','); Uno(cat, q[i].TrimEnd('*') + (q[i].EndsWith("*") ? ":EnAuto+duerme:::0:1:50" : ":EnAuto:::0:1:50"), sb); V3 a = Coches.Asiento(t, i); Junto(sb, a); } return; }
            if (p[0] == "dos")   // dos:prato:tuto:beals = beals dormido entre prato y tuto
            {
                Uno(cat, p[1] + ":DePie+der:Cargando::1.5:1.1", sb); sb.Append(','); Uno(cat, p[2] + ":DePie+izq:Cargando::1.5:1.3", sb); Junto(sb, new V3(1.7f, 0f, 0f)); sb.Append(','); Uno(cat, p[3] + ":Durmiendo+dos:::1.5:1.2", sb); Junto(sb, new V3(0.85f, 0.92f, 0f), Mate.PI * 0.5f); return;
            }
            if (p[0] == "arrastra") { Uno(cat, p[1] + ":DePie+atras:Cargando::1.3:1.1", sb); sb.Append(','); Uno(cat, p[2] + ":Muerto+uno:::1.3:1.2", sb); Junto(sb, new V3(0f, 0.1f, -0.8f)); return; }
            if (p[0] == "carga") { Uno(cat, p[1] + "::Cargando::1.5:1.1", sb); sb.Append(','); Uno(cat, p[2] + ":Cargado:::0:1.2:80", sb); Rasgos r = Rasgos.De(cat.Jugable(p[1])); Junto(sb, new V3(0.02f, (r.YCadera + r.TorsoAlto * 0.62f) * r.Escala, 0.40f * r.Escala)); return; } Uno(cat, pedido, sb);
        }
        static void Junto(StringBuilder sb, V3 a, float giro = 0f) { sb.Length--; sb.Append(",\"junto\":["); N(sb, a.X); N(sb, a.Y); N(sb, a.Z); N(sb, giro, true); sb.Append("]}"); }
        static void Uno(Catalogo cat, string pedido, StringBuilder sb)
        {
            string[] p = pedido.Split(':'); sb.Append("{\"id\":\"").Append(p[0]).Append('"');
            if (p[0] == "auto" || p[0] == "item" || p[0] == "objeto")
            {
                Malla m = new Malla(); if (p[0] == "auto") { int t = int.Parse(p[1]); Coches.Carroceria(m, t, p.Length > 2 ? int.Parse(p[2]) : 0); Coches.Ruedas(m, t); Malla v = new Malla(); Coches.Vidrios(v, t); sb.Append(",\"vidrio\":"); Escribe(v, sb); } else if (p[0] == "item") Utiles.Dibujar(m, p[1]); else m = Utiles.Objeto(int.Parse(p[1]), p.Length > 2 ? int.Parse(p[2]) : 0); sb.Append(",\"malla\":"); Escribe(m, sb); sb.Append('}'); return;
            }
            Rasgos r = cat.Jugable(p[0]) != null ? Rasgos.De(cat.Jugable(p[0])) : cat.Npc(p[0]) != null ? Rasgos.De(cat.Npc(p[0])) : Rasgos.Cualquiera(5); float det = 1f; if (p[p.Length - 1] == "lejos") det = 0.55f; if (p[p.Length - 1] == "lejisimos") det = 0.34f; Cuerpo3 c = Cuerpo3.Armar(r, det); Animador an = new Animador(c);
            string[] mas = p.Length > 1 ? p[1].Split('+') : new[] { "" }; Estado es = mas[0] != "" ? (Estado)Enum.Parse(typeof(Estado), mas[0]) : Estado.DePie; string extra = mas.Length > 1 ? mas[1] : ""; Marca ma = p.Length > 2 && p[2] != "" ? (Marca)Enum.Parse(typeof(Marca), p[2]) : Marca.Nada; byte ex = p.Length > 3 && p[3] != "" ? byte.Parse(p[3]) : (byte)0; float vel = p.Length > 4 && p[4] != "" ? float.Parse(p[4], inv) : 0f, seg = p.Length > 5 && p[5] != "" ? float.Parse(p[5], inv) : 1.5f, cur = p.Length > 6 && p[6] != "" ? float.Parse(p[6], inv) : 55f; string fr = p.Length > 7 ? p[7] : "";
            float dt = 1f / 60f; int n = (int)(seg * 60f); EntradaAnim e = new EntradaAnim { Pose = Estado.DePie, Vel = new V3(0f, 0f, 0f), Curadera = cur, Extra = ex, Marcas = ma, Baile = ex, EnBanca = extra == "banca", Llevado = extra == "uno" ? 1 : extra == "dos" ? 2 : 0, LadoCarga = extra == "izq" ? -1 : extra == "der" ? 1 : extra == "atras" ? 2 : 0, ConItemD = extra == "item", Dormido = extra == "duerme" }; sb.Append(",\"cuadros\":["); List<string> cs = new List<string>(); int ult = Math.Max(1, n);
            for (int i = 0; i < 30; i++) an.Paso(e, dt); e.Pose = es; if (fr != "" && fr[0] != '*') an.Decir(fr);
            for (int i = 0; i < ult; i++) { e.TPose = i * dt; float v = es == Estado.Flop ? vel * (float)Math.Exp(-i * dt * 1.5f) : vel; e.Vel = new V3(0f, es == Estado.Aire ? 4f - i * dt * 9f : 0f, v); if (fr != "" && fr[0] == '*' && i == 4) an.Hacer((Gesto)Enum.Parse(typeof(Gesto), fr.Substring(1))); an.Paso(e, dt); if (i == ult - 1 || i % 4 == 0) { StringBuilder s = new StringBuilder("["); for (int h = 0; h < H.Total; h++) { if (h > 0) s.Append(','); N(s, an.Pos[h].X); N(s, an.Pos[h].Y); N(s, an.Pos[h].Z); N(s, an.Rot[h].X); N(s, an.Rot[h].Y); N(s, an.Rot[h].Z); N(s, an.Rot[h].W); N(s, an.Esc[h].X); N(s, an.Esc[h].Y); N(s, an.Esc[h].Z, true); } s.Append(']'); cs.Add(s.ToString()); } }
            sb.Append(string.Join(",", cs)).Append("],\"padre\":[").Append(string.Join(",", H.Padre)).Append("],\"abs\":["); for (int h = 0; h < H.Total; h++) { if (h > 0) sb.Append(','); N(sb, c.Abs[h].X); N(sb, c.Abs[h].Y); N(sb, c.Abs[h].Z, true); } sb.Append("],\"malla\":"); Escribe(c.M, sb); sb.Append('}');
        }
        static void N(StringBuilder s, float v, bool fin = false) { s.Append(v.ToString("0.#####", inv)); if (!fin) s.Append(','); }
        static void Escribe(Malla m, StringBuilder s)
        {
            int n = m.Vertices; s.Append("{\"p\":["); for (int i = 0; i < n; i++) { if (i > 0) s.Append(','); N(s, m.P[i].X); N(s, m.P[i].Y); N(s, m.P[i].Z, true); } s.Append("],\"n\":["); for (int i = 0; i < n; i++) { if (i > 0) s.Append(','); N(s, m.N[i].X); N(s, m.N[i].Y); N(s, m.N[i].Z, true); }
            s.Append("],\"t\":["); for (int i = 0; i < n; i++) { if (i > 0) s.Append(','); N(s, m.Tan[i].X); N(s, m.Tan[i].Y); N(s, m.Tan[i].Z, true); } s.Append("],\"c\":["); for (int i = 0; i < n; i++) { if (i > 0) s.Append(','); N(s, m.C[i].R); N(s, m.C[i].G); N(s, m.C[i].B); N(s, m.C[i].A, true); }
            s.Append("],\"u\":["); for (int i = 0; i < n; i++) { if (i > 0) s.Append(','); N(s, m.U[i].U); N(s, m.U[i].V); N(s, m.U[i].S); N(s, m.U[i].T, true); } s.Append("],\"bi\":["); for (int i = 0; i < n; i++) { if (i > 0) s.Append(','); s.Append(m.B0[i]).Append(',').Append(m.B1[i]).Append(',').Append(m.B2[i]).Append(",0"); }
            s.Append("],\"bw\":["); for (int i = 0; i < n; i++) { if (i > 0) s.Append(','); float c = m.W2[i], a = m.W[i] * (1f - c); N(s, a); N(s, 1f - c - a); N(s, c); s.Append('0'); } s.Append("],\"liso\":[").Append(string.Join(",", m.Liso)).Append("],\"pelo\":[").Append(string.Join(",", m.Pelo)).Append("]}");
        }
    }
}
