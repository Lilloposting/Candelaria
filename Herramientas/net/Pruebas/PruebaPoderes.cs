using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    static class PruebaPoderes
    {
        // id|poder|radio|duración|recarga|rival, tal como están en los .md
        static readonly string[] Los24 = {
            "palacios|risa|9|2.5|40|risv", "abdo|skip_cutscene|90|1.2|55|pablo", "risv|maximini|12|10|60|palacios", "pablo|aceite|3.5|14|30|abdo", "prato|tackle|7|3|22|lillo", "maluk|malukear|35|8|35|risv",
            "beals|stealth_puke|0|6|38|palacios", "tala|escudo|2|6|40|risv", "jadre|speedrun|0|6|35|tfer", "tfer|cachipun|4|8|30|ian", "lillo|falta_1|999|3|120|pepo", "kevin|paquete_usa|3|20|50|abdo",
            "tuto|animo_mi_perro|10|0|45|palacios", "ian|queso_senuelo|12|8|30|tala", "valde|impreza|3|3|50|vicho", "vicho|yo_apano|25|4|35|valde", "facuse|tuf_en_la_nuca|2.5|6|20|prato", "ilabaca|segun_yo|9|7|35|beals",
            "pascal|lanzar_amigo|3|3|18|risv", "oriol|grito_espanol|10|1.5|25|palacios", "pepo|torta_vasca|12|10|45|abdo", "pedro|contacto|6|1|60|tala", "camilo|modo_maquina|0|8|45|pascal", "cleme|reposera|5|12|45|risv" };

        static Catalogo Cat()
        {
            Catalogo c = new Catalogo(); System.Globalization.CultureInfo inv = System.Globalization.CultureInfo.InvariantCulture;
            foreach (string l in Los24) { string[] p = l.Split('|'); c.Agregar(new FichaJugable { Id = p[0], Nombre = p[0], PoderId = p[1], PoderRadio = float.Parse(p[2], inv), PoderDuracion = float.Parse(p[3], inv), PoderRecarga = float.Parse(p[4], inv), Rivalidad = p[5], FrasesPoder = { "¡" + p[1] + "!" }, FrasesBotado = { "ay" } }); }
            c.Agregar(new FichaNpc { Id = "vieja_en_bata", Nombre = "Vieja", Clase = "enemiga", Vida = 100f, Velocidad = 2.6f }); c.Agregar(new FichaNpc { Id = "ninja_pudahuel", Nombre = "Ninja", Clase = "enemiga", Vida = 120f, Velocidad = 6f });
            c.Agregar(new FichaNpc { Id = "hartmann", Nombre = "La Hartmann", Clase = "jefa", Vida = 150f, Velocidad = 7.4f }); c.Agregar(new FichaNpc { Id = "quiltro", Nombre = "Quiltro", Clase = "ambiente", Vida = 60f, Velocidad = 7f }); c.Agregar(new FichaNpc { Id = "lomo_de_toro", Nombre = "Lomo", Clase = "broma", Vida = 160f, Velocidad = 0f }); return c;
        }

        /// <summary>IA mínima: camina hacia su objetivo (o el más cercano que vea) y pega.</summary>
        sealed class Pelea : Modulo
        {
            public bool Quietas;
            public override void Tick(float dt)
            {
                foreach (Npc n in S.Npcs)
                {
                    if (!n.Hostil) { if (n.Dueno == 0) S.MoverNpc(n, new V2(0, 0), 1f); continue; }
                    Monito m = S.Buscar(n.Objetivo) as Monito; if (m == null || !m.EnPie || m.Tiene("invisible")) m = S.MonitoCerca(n.Pos, 40f, x => !x.Tiene("invisible")); n.Objetivo = m != null ? m.Id : 0;
                    V2 d = m != null && !Quietas ? m.Pos.XZ - n.Pos.XZ : new V2(0, 0); S.MoverNpc(n, d.Largo > 1f ? d.Normal : new V2(0, 0), n.Ficha.Velocidad); n.Espera -= dt;
                    if (m != null && !Quietas && n.Mov.Estado == Estado.DePie && V3.Dist(m.Pos, n.Pos) < 1.4f && n.Espera <= 0f) { n.Espera = 1f; S.Danar(m, n, 9f, "chancletazo"); if (S.Azar.Prob(0.3f)) S.Flop(m, new V3(0, 2, 0), 1f); }
                }
            }
        }

        /// <summary>Suelo plano con una pandereta de 2,5 m de alto en z = 60, de este a oeste.</summary>
        sealed class MundoMuro : IMundo
        {
            readonly MundoPlano b = new MundoPlano(); const float Z = 60f, Alto = 2.5f;
            public IList<Lugar> Lugares { get { return b.Lugares; } } public IList<CasaAmigo> Casas { get { return b.Casas; } } public IList<V3> Bancas { get { return b.Bancas; } } public V2 Min { get { return b.Min; } } public V2 Max { get { return b.Max; } }
            public Lugar BuscarLugar(string id) { return b.BuscarLugar(id); } public CasaAmigo BuscarCasa(string a) { return b.BuscarCasa(a); } public float Suelo(float x, float z, float y) { return 0f; }
            public V3 Mover(V3 p, V3 d, float r, float h, out Choque c) { V3 q = b.Mover(p, d, r, h, out c); if (q.Y < Alto && (p.Z - Z) * (q.Z - Z) <= 0f || q.Y < Alto && Math.Abs(q.Z - Z) < r) { float s = p.Z < Z ? -1f : 1f; q.Z = Z + s * (r + 0.001f); c.Muro = true; c.Normal = new V2(0, s); c.Tope = Alto; c.Trepable = true; } return q; }
            public bool Libre(V3 p, float r, float h) { return Math.Abs(p.Z - Z) >= r; } public bool Ve(V3 a, V3 q) { return (a.Z - Z) * (q.Z - Z) > 0f || Math.Min(a.Y, q.Y) > Alto; }
            public bool Ruta(V2 de, V2 a, List<V2> p, ModoRuta m) { return b.Ruta(de, a, p, m); } public V2 Caminable(V2 p) { return p; } public V2 PuntoCalle(Azar az, V2 c, float min, float max) { return b.PuntoCalle(az, c, min, max); } public V2 PuntoAuto(V2 p, out float r) { return b.PuntoAuto(p, out r); } public bool RutaAuto(V2 de, V2 a, List<V2> p) { return b.RutaAuto(de, a, p); }
            public TipoSuelo Tipo(float x, float z) { return TipoSuelo.Asfalto; } public bool EnRio(float x, float z) { return false; } public bool SoloAuto(float x, float z) { return false; } public void AbrirReja(int c, bool a) { } public bool RejaAbierta(int c) { return false; } public void CortarPuente(int i, bool c) { } public int Puentes { get { return 0; } }
        }

        sealed class Mesa
        {
            public Sala S; public ModuloPoderes P; public Monito A, B, C; public readonly List<Evento> Vistos = new List<Evento>(); public V2 Mover; public float Rumbo = 0f; public Boton Botones;
            /// <summary>A en (0,50) mirando al norte; B y C a 1,5 m. Nadie curado. Las enemigas quietas salvo que se pida.</summary>
            public Mesa(string quien, bool pelean = false, IMundo mundo = null, int semilla = 5)
            {
                P = new ModuloPoderes(); S = new Sala(mundo ?? new MundoPlano(), Cat(), semilla).Con(P).Con(new Pelea { Quietas = !pelean });
                S.Entrar("a"); S.Entrar("b"); S.Entrar("c"); S.Asientos[0].Ficha = quien; S.Asientos[1].Ficha = quien == "tuto" ? "camilo" : "tuto"; S.Asientos[2].Ficha = quien == "facuse" ? "kevin" : "facuse"; S.Empezar(semilla); while (S.Fase == Fase.Intro) S.Avanzar();
                A = S.MonitoDe(0); B = S.MonitoDe(1); C = S.MonitoDe(2); S.Monitos.RemoveAll(m => m != A && m != B && m != C); foreach (Monito m in S.Monitos) { m.Curadera = 0f; m.Recarga = 0f; }
                S.Run.Caidos.Clear(); S.Run.CasaDestino = 0; Poner(A, 0, 50); Poner(B, 1.5f, 50); Poner(C, -1.5f, 50);
            }
            public void Poner(Monito m, float x, float z) { S.Mandar(m, new V2(x, z)); m.Mov.Rumbo = m.Rumbo = 0f; }
            public Npc Npc(string id, float x, float z) { Npc n = S.CrearNpc(id, new V2(x, z), Mate.PI); return n; }
            public Npc Vieja(float x, float z) { return Npc("vieja_en_bata", x, z); }
            public void Correr(float seg, Action cada = null)
            {
                int n = Math.Max(1, (int)Math.Round(seg * Reglas.Hz)); for (int i = 0; i < n && S.Fase == Fase.Run; i++) { S.Entrada(0, new Entrada { Mover = Mover, Rumbo = Rumbo, Botones = Botones }); S.Avanzar(); Vistos.AddRange(S.Eventos); if (cada != null) cada(); }
            }
            public void Usar(float despues = 0f) { Boton b = Botones; Correr(Reglas.Dt); Botones |= Boton.Poder; Correr(Reglas.Dt); Botones = b; if (despues > 0f) Correr(despues); }
            public int Cuenta(TipoEvento t, string txt = null) { int k = 0; foreach (Evento e in Vistos) if (e.Tipo == t && (txt == null || e.Txt == txt)) k++; return k; }
            public Objeto Objeto(TipoObjeto t) { return S.Objetos.Find(o => o.Tipo == t && !o.Borrar); }
        }
        static readonly string[] Nombres = Array.ConvertAll(Los24, l => l.Split('|')[0]);

        [Prueba] static void EstanLos24() { Ver.Si(ModuloPoderes.Ids.Length == 24 && new HashSet<string>(ModuloPoderes.Ids).Count == 24, "24 distintos"); foreach (string l in Los24) Ver.Si(Array.IndexOf(ModuloPoderes.Ids, l.Split('|')[1]) >= 0, l); }

        /// <summary>Con gente y enemigas cerca, cada uno sale, avisa con el evento y no se repite hasta que pasa la recarga de su ficha.</summary>
        [Prueba] static void TodosSalenYRespetanRecarga()
        {
            foreach (string l in Los24)
            {
                string[] p = l.Split('|'); Mesa t = new Mesa(p[0]); t.Npc("vieja_en_bata", 0.5f, 52.2f); t.B.Vida = 40f; t.B.Recarga = 30f; if (p[1] == "falta_1") t.S.Matar(t.C, null, "x"); if (p[1] == "yo_apano") t.S.Tumbar(t.B, null, "x");
                int avisos = 0; t.S.AlAviso += (k, q, x) => { if (k == "poder" && x == p[1]) avisos++; };
                t.Usar(); Ver.Si(t.Cuenta(TipoEvento.Poder, p[1]) == 1 && avisos == 1, p[1] + " sale y avisa"); float rec = float.Parse(p[4], System.Globalization.CultureInfo.InvariantCulture); Ver.Cerca(t.A.Recarga, rec, 0.01f, p[1] + " recarga");
                Ver.Si(t.Cuenta(TipoEvento.Efecto) + t.S.Objetos.Count > 0, p[1] + " se ve"); t.Correr(3f); t.Usar(0.2f); t.Usar(0.2f); Ver.Si(t.Cuenta(TipoEvento.Poder, p[1]) == 1, p[1] + " respeta la recarga");
            }
        }
        [Prueba] static void SinObjetivosNoFallan()
        {
            foreach (string q in Nombres)
            {
                Mesa t = new Mesa(q); t.S.Monitos.RemoveAll(m => m != t.A); t.Usar(25f); t.A.Recarga = 0f; t.Usar(25f); Ver.Si(t.P.EnCurso == 0, q + ": quedó algo andando"); Ver.Si(t.A.EnPie && t.A.Mov.Estado == Estado.DePie && !t.A.Tiene("quieto"), q + ": quedó en " + t.A.Mov.Estado);
                Ver.Si(t.S.Autos.Count == 0 && t.S.Npcs.Count == 0, q + ": quedó algo suelto");
            }
        }

        // ---------- uno por uno ----------
        [Prueba] static void Risa() { Mesa t = new Mesa("palacios"); Npc cerca = t.Vieja(0, 55), lejos = t.Vieja(0, 62), jefa = t.Npc("hartmann", 3, 50); t.B.Vida = 50f; t.Usar(0.1f); Ver.Si(cerca.Tiene("aturdido") && !lejos.Tiene("aturdido"), "aturde a 9 m"); Ver.Cerca(t.B.Vida, 55f, 0.01f, "cura 5"); t.Correr(1.4f); Ver.Si(cerca.Tiene("aturdido") && !jefa.Tiene("aturdido"), "a la jefa la mitad"); }
        [Prueba] static void RisaNoAtraviesaMurallas() { Mesa t = new Mesa("palacios", false, new MundoMuro()); t.Poner(t.A, 0, 57); Npc n = t.Vieja(0, 63); t.Usar(); Ver.Si(!n.Tiene("aturdido"), "la talla hay que escucharla"); }
        [Prueba] static void Skip()
        {
            int mejor = 0, total = 60; for (int i = 1; i <= total; i++)
            {
                Mesa t = new Mesa("abdo", false, null, i); V2 casa = t.S.Mundo.Casas[0].Reja, antes = new V2(0, 30); t.Poner(t.A, 0, 30); Npc n = t.Vieja(1, 31); n.Objetivo = t.A.Id; t.Usar(0.5f); Ver.Si(t.A.Tiene("invisible"), "a negro"); t.Correr(1f);
                float d = V2.Dist(antes, t.A.Pos.XZ); Ver.Si(d > 25f, "se movió " + d); if (d >= 44f && d <= 91f && V2.Dist(t.A.Pos.XZ, casa) < V2.Dist(antes, casa)) mejor++; Ver.Si(t.A.Mov.Estado == Estado.DePie && !t.A.Tiene("quieto"), "queda parado");
            }
            Ver.Si(mejor >= total * 0.7f && mejor < total, "85% cae más cerca de la casa: " + mejor + "/" + total);
        }
        [Prueba] static void SkipSeLlevaAlQueCarga() { Mesa t = new Mesa("abdo"); t.S.Tumbar(t.B, null, "x"); t.S.Cargar(t.A, t.B); t.Usar(1.5f); Ver.Si(V3.Dist(t.A.Pos, t.B.Pos) < 2f && t.A.Cargando == t.B.Id, "se va con él"); }
        [Prueba] static void Maximini()
        {
            Mesa t = new Mesa("risv", true); Npc v = t.Vieja(0, 56), w = t.Npc("ninja_pudahuel", 4, 58); float vida = t.A.Vida + t.B.Vida + t.C.Vida; t.Usar(0.2f); Npc s = t.S.Npcs.Find(n => n.Ficha.Id == "maximini"); Ver.Si(s != null && s.Dueno == t.A.Id && !s.Hostil, "aparece");
            Ver.Si(v.Tiene("encantada") && w.Tiene("encantada"), "se lleva la atención"); t.Correr(3f); Ver.Si(v.Vida < 100f || w.Vida < 120f, "pelea"); Ver.Si(V3.Dist(w.Pos, s.Pos) < 2f, "van donde él"); Ver.Cerca(t.A.Vida + t.B.Vida + t.C.Vida, vida, 0.5f, "nadie le pega a los amigos");
            t.Correr(12f); Ver.Si(!t.S.Npcs.Contains(s) && !v.Tiene("encantada"), "se va");
        }
        [Prueba] static void MaximiniAguantaTres() { Mesa t = new Mesa("risv", true); t.Vieja(0, 52.5f); t.Usar(); Npc s = t.S.Npcs.Find(n => n.Ficha.Id == "maximini"); int golpes = 0; t.Correr(9f, () => { foreach (Evento e in t.S.Eventos) if (e.Tipo == TipoEvento.Golpe && e.B == s.Id) golpes++; }); Ver.Si(golpes == 3 && !t.S.Npcs.Contains(s), "tres golpes y chao: " + golpes); }
        [Prueba] static void AceiteBotaEnemigasYDeslizaAmigos()
        {
            Mesa t = new Mesa("pablo", true); t.Usar(); Objeto o = t.Objeto(TipoObjeto.Aceite); Ver.Cerca(o.Radio, 3.5f, 0f, "radio"); Npc v = t.Vieja(0, 57); bool cayo = false; t.Correr(3f, () => cayo |= v.Mov.Estado == Estado.Flop); Ver.Si(cayo, "se resbala"); Ver.Si(!t.A.Tiene("resbala") && t.B.Tiene("resbala"), "Pablo camina normal");
            t = new Mesa("pablo"); t.Usar(0.1f); Ver.Cerca(t.B.Rapidez(), 1.4f, 0.01f, "amigo a ×1.4"); t.Correr(15f); Ver.Si(t.Objeto(TipoObjeto.Aceite) == null, "dura 14 s");
        }
        [Prueba] static void Tackle()
        {
            Mesa t = new Mesa("prato"); Npc v = t.Vieja(0, 55); t.Usar(1f); Ver.Si(v.Mov.Estado == Estado.Flop && v.Pos.Z > 56.5f && v.Vida < 100f, "la bota " + v.Mov.Estado + v.Pos); Ver.Si(t.A.Mov.Estado == Estado.DePie, "él sigue parado"); t.Correr(3.5f); Ver.Si(v.Mov.Estado == Estado.DePie, "se para a los 3 s");
            t = new Mesa("prato"); t.Usar(0.8f); Ver.Si(t.A.Mov.Estado == Estado.Flop && t.A.Pos.Z > 56.5f && t.A.Pos.Z < 60f, "sin nadie se come el piso " + t.A.Pos); t.Correr(2f); Ver.Si(t.A.Mov.Estado == Estado.DePie, "y se para");
            t = new Mesa("prato"); Npc j = t.Npc("hartmann", 0, 54); t.Usar(0.6f); Ver.Si(j.Mov.Estado != Estado.Flop && j.Vida == 150f && t.A.Mov.Estado == Estado.Flop && t.A.Pos.Z < 53.5f, "contra la jefa rebota él");
            t = new Mesa("prato"); Npc x = t.Vieja(0, 54), y = t.Vieja(0.4f, 55.8f); t.Usar(0.7f); Ver.Si(x.Mov.Estado == Estado.Flop && y.Mov.Estado == Estado.Flop, "try: caen dos");
        }
        [Prueba] static void Malukear()
        {
            Mesa t = new Mesa("maluk"); Npc n = t.Vieja(0, 60), m = t.Vieja(10, 80), l = t.Vieja(0, 90); n.Objetivo = t.A.Id; t.Poner(t.B, 0, 56); t.Poner(t.C, -2, 49); t.Usar(); Ver.Si(n.Tiene("marcada") && m.Tiene("marcada") && !l.Tiene("marcada"), "marca a 35 m"); Ver.Si(n.Objetivo == t.B.Id && t.B.Tiene("rapido_sapo"), "se la pasa al que mira"); t.Correr(0.1f); Ver.Si(n.Es(Marca.Marcada), "se ve");
        }
        [Prueba] static void StealthPuke()
        {
            Mesa t = new Mesa("beals", true); t.Poner(t.B, 60, 50); t.Poner(t.C, 60, 50); Npc n = t.Vieja(0, 58); n.Objetivo = t.A.Id; t.Usar(); t.Correr(2f); Ver.Si(t.A.Tiene("invisible") && t.A.Es(Marca.Invisible) && n.Objetivo != t.A.Id, "le pierden el rastro"); Ver.Si(t.Cuenta(TipoEvento.Sonido) == 0, "ni un ruido"); t.Correr(4.3f); Ver.Si(!t.A.Tiene("invisible"), "dura 6 s");
            t.A.Recarga = 0; t.Usar(0.2f); t.S.Dar(t.A, "agua"); t.Correr(0.1f); Ver.Si(!t.A.Tiene("invisible"), "se corta al agarrar un item");
            t = new Mesa("beals"); t.Vieja(0, 51.2f); t.Usar(0.2f); t.Botones = Boton.Golpe; t.Correr(0.2f); Ver.Si(!t.A.Tiene("invisible"), "se corta al empujar");
        }
        [Prueba] static void Escudo()
        {
            Mesa t = new Mesa("tala", true); Npc n = t.Vieja(0, 54); float min = 99f; t.Mover = new V2(1, 0); t.Usar(); t.Correr(5.7f, () => min = Math.Min(min, V3.Dist(n.Pos, t.A.Pos))); Ver.Si(min > 1.9f, "no la deja pasar: " + min); Ver.Si(V2.Dist(t.A.Pos.XZ, new V2(0, 50)) < 0.5f && t.A.Vida == t.A.VidaMax, "no se mueve ni le duele"); t.Correr(1f); Ver.Si(!t.A.Tiene("escudo") && t.A.Pos.X > 0.5f, "a los 6 s se corre");
        }
        [Prueba] static void Speedrun()
        {
            Mesa t = new Mesa("jadre"); t.Poner(t.A, 0, 0); t.Usar(3f); Ver.Si(t.A.Pos.Z > 28f, "vuela sin apretar nada: " + t.A.Pos); t.Correr(4f); Ver.Si(!t.A.Tiene("sin_frenos") && t.A.Vel.XZ.Largo < 0.1f, "6 s y para");
            t = new Mesa("jadre", false, new MundoMuro()); t.Poner(t.A, 0, 50); t.Usar(1.5f); Ver.Si(!t.A.Tiene("sin_frenos") && t.A.Mov.Estado == Estado.Aturdido, "contra la muralla ve estrellas: " + t.A.Mov.Estado);
            t = new Mesa("jadre"); Npc n = t.Vieja(0, 58); t.Usar(1.2f); Ver.Si(n.Pos.Z > 59f && !t.A.Tiene("sin_frenos"), "la empuja y se corta");
        }
        [Prueba] static void Cachipun()
        {
            int gana = 0, pierde = 0; for (int i = 1; i <= 90; i++)
            {
                Mesa t = new Mesa("tfer", true, null, i); t.Poner(t.B, 60, 0); t.Poner(t.C, 60, 0); Npc n = t.Vieja(0, 51.2f); n.Espera = 0.5f; t.Usar(); float v = t.A.Vida; t.Correr(1f); Ver.Si(t.A.Vida == v && n.Tiene("duelo"), "en el duelo no se pega"); t.Correr(0.7f); Ver.Si(t.Cuenta(TipoEvento.Efecto, "manos") == 2, "se ven las manos");
                if (n.Tiene("aturdido")) { gana++; Ver.Si(t.S.Objetos.Exists(o => o.Tipo == TipoObjeto.Item), "suelta algo"); t.Correr(6f); Ver.Si(n.Tiene("aturdido"), "plantada 8 s"); } else { pierde++; Ver.Si(t.A.Tiene("aturdido"), "castigo"); }
            }
            Ver.Si(gana > 48 && gana < 72, "gana 2 de 3: " + gana + "/90");
            Mesa q = new Mesa("tfer"); Npc x = q.Vieja(0, 52); x.Poner("encantada", 5f, 1f, q.B.Id); q.Usar(); Ver.Si(q.A.Recarga == 0f, "con la boca llena no hay duelo ni gasto");
        }
        [Prueba] static void Falta1()
        {
            Mesa t = new Mesa("lillo"); t.S.Matar(t.C, null, "x"); t.Correr(1f); t.S.Matar(t.B, null, "x"); t.Usar(); t.Correr(2f); Ver.Si(!t.C.Vivo, "todavía grita"); t.Correr(1.2f); Ver.Si(t.C.Vivo && !t.B.Vivo, "vuelve el que lleva más rato"); Ver.Cerca(t.C.Vida, t.C.VidaMax * 0.5f, 1f, "media vida"); Ver.Si(V3.Dist(t.C.Pos, t.A.Pos) < 3f && t.C.Recarga > 10f, "al lado y sin poder"); Ver.Si(t.A.Recarga > 110f, "120 s");
            t = new Mesa("lillo"); t.S.Matar(t.B, null, "x"); t.Usar(1f); t.S.Danar(t.A, null, 5f, "x"); t.Correr(0.2f); Ver.Si(!t.B.Vivo && t.A.Recarga < 30.1f && t.A.Recarga > 28f && !t.A.Tiene("quieto"), "si le pegan pierde solo 30 s: " + t.A.Recarga);
            t = new Mesa("lillo"); t.Usar(); Ver.Si(t.A.Recarga <= 1f && t.Cuenta(TipoEvento.Poder) == 0 && t.Cuenta(TipoEvento.Decir) == 1, "sin muertos dice cuántos son y no gasta"); t.S.Run.Caidos.Add("abdo|se quedó en la fila"); t.A.Recarga = 0; int antes = t.S.Monitos.Count; t.Usar(3.3f); Ver.Si(t.S.Monitos.Count == antes + 1 && t.S.Run.Caidos.Count == 0, "trae a uno que se quedó en la disco");
        }
        [Prueba] static void PaqueteUsa()
        {
            Mesa t = new Mesa("kevin"); t.Usar(1.5f); Objeto o = t.Objeto(TipoObjeto.Paquete); Ver.Si(o != null && o.Pos.Y < 0.1f && V3.Dist(o.Pos, t.A.Pos) <= 3f && o.Extra == 3, "cae la caja"); t.S.Mandar(t.A, o.Pos.XZ); t.Botones = Boton.Usar; t.Correr(1f); Ver.Si(t.Objeto(TipoObjeto.Paquete) == null, "se abre"); int n = t.S.Objetos.FindAll(x => x.Tipo == TipoObjeto.Item).Count; for (int i = 0; i < t.A.Items.Length; i++) if (!Cosas.Personal(t.A.Items[i])) n += t.A.Cantidad[i]; Ver.Si(n == 3, "tres items: " + n);
            t = new Mesa("kevin"); Npc v = t.Vieja(0, 52.5f); t.Usar(1f); Ver.Si(v.Tiene("aturdido"), "si le cae encima la aturde"); t.Correr(5f); Ver.Si(t.Objeto(TipoObjeto.Paquete).Extra < 3, "si la pisa se lleva uno"); t.S.Npcs.Clear(); t.Correr(16f); Ver.Si(t.Objeto(TipoObjeto.Paquete) == null && t.S.Interactuables.Count == 0, "la aduana");
        }
        [Prueba] static void Animo()
        {
            Mesa t = new Mesa("tuto"); t.B.Vida = 50f; t.C.Vida = 20f; t.Usar(); Ver.Cerca(t.C.Vida, 50f, 0.01f, "al más herido +30"); Ver.Cerca(t.B.Vida, 50f, 0.01f, "solo a uno");
            t = new Mesa("tuto"); t.Usar(); Ver.Si(t.A.Recarga <= 1f, "sin heridos no gasta"); t.S.Tumbar(t.B, null, "x"); t.A.Recarga = 0; t.Usar(); t.S.Revivir(t.B, t.C, 35f); Ver.Cerca(t.B.Vida, 65f, 0.01f, "al botado se le guarda");
        }
        [Prueba] static void QuesoSenuelo()
        {
            Mesa t = new Mesa("ian", true); Npc v = t.Vieja(4, 60), l = t.Vieja(0, 75), p = t.Npc("quiltro", -3, 60), j = t.Npc("hartmann", 3, 62); float vida = t.A.Vida + t.B.Vida + t.C.Vida; t.Usar(0.7f); Objeto o = t.Objeto(TipoObjeto.Queso); Ver.Cerca(o.Pos.Z, 58f, 0.2f, "a 8 m"); Ver.Si(v.Tiene("encantada") && p.Tiene("encantada") && !l.Tiene("encantada"), "huelen a 12 m, el quiltro también");
            t.Correr(3f); Ver.Si(V3.Dist(v.Pos, o.Pos) < 1.3f, "van a comer: " + v.Pos); Ver.Cerca(t.A.Vida + t.B.Vida + t.C.Vida, vida, 0.01f, "no le pegan a nadie"); t.Correr(1.5f); Ver.Si(!j.Tiene("encantada") && v.Tiene("encantada"), "a la jefa la mitad"); t.Correr(5f); Ver.Si(!v.Tiene("encantada") && t.Objeto(TipoObjeto.Queso) == null, "8 s");
            t = new Mesa("ian"); v = t.Vieja(0, 57); t.Usar(1f); t.S.Danar(v, t.B, 5f, "x"); t.Correr(0.5f); Ver.Si(!v.Tiene("encantada"), "si le pegan suelta el queso");
        }
        [Prueba] static void Impreza()
        {
            Mesa t = new Mesa("valde"); Npc a = t.Vieja(0.5f, 60), b = t.Vieja(-0.5f, 76), lado = t.Vieja(5, 65), atras = t.Vieja(0, 90), j = t.Npc("hartmann", 0, 70); t.Poner(t.B, 0.3f, 56); t.Usar(3.3f); Ver.Si(a.Vida < 100f && b.Vida < 100f && a.Mov.Estado == Estado.Flop, "barre la línea"); Ver.Si(lado.Vida == 100f && atras.Vida == 100f, "solo la línea"); Ver.Si(j.Vida == 150f && j.Pos.Z > 71f, "a la jefa la corre: " + j.Pos); Ver.Si(t.B.Vida == t.B.VidaMax && t.B.Mov.Estado == Estado.DePie, "al amigo solo lo despeina"); Ver.Si(t.S.Autos.Count == 0, "se pierde en la noche");
            t = new Mesa("valde", false, new MundoMuro()); t.Usar(3f); Ver.Si(t.S.Autos.Count == 0 && t.P.EnCurso == 0, "contra una muralla se acaba");
            t = new Mesa("valde"); Npc fin = t.Vieja(0, 78.5f); t.Npc("lomo_de_toro", 0, 60); t.Usar(3.3f); Ver.Si(fin.Vida == 100f, "el lomo de toro se come 5 m");
        }
        [Prueba] static void YoApano()
        {
            Mesa t = new Mesa("vicho", true); t.Poner(t.B, 20, 50); t.Poner(t.C, -10, 50); t.C.Vida = 30f; t.S.Tumbar(t.B, null, "x"); Npc n = t.Vieja(20, 51); t.Usar(1.2f); Ver.Si(V3.Dist(t.A.Pos, t.B.Pos) < 2f, "salta al botado: " + t.A.Pos); Ver.Si(t.A.Tiene("escudo") && t.B.Tiene("escudo"), "escudo para los dos"); Ver.Si(V3.Dist(n.Pos, t.A.Pos) > 2.2f, "la saca de encima");
            float s = 0f; t.S.Npcs.Clear(); t.Botones = Boton.Usar; while (t.B.Mov.Estado == Estado.Caido && s < 5f) { t.Correr(Reglas.Dt); s += Reglas.Dt; } Ver.Si(s < 2.4f, "levanta en la mitad: " + s); t.Correr(4f); Ver.Si(!t.A.Tiene("escudo") && !t.B.Tiene("escudo"), "4 s"); t.Botones = 0; t.B.Vida = t.C.Vida = 100f; t.A.Recarga = 0; t.Usar(); Ver.Si(t.A.Recarga <= 1f, "sin peligro no gasta");
        }
        [Prueba] static void Tuf()
        {
            int falla = 0; for (int i = 1; i <= 80; i++) { Mesa t = new Mesa("facuse", false, null, i); Npc n = t.Vieja(0, 52); t.Usar(); if (!n.Tiene("aturdido")) falla++; } Ver.Si(falla > 8 && falla < 34, "de frente falla 1 de 4: " + falla + "/80");
            for (int i = 1; i <= 30; i++) { Mesa t = new Mesa("facuse", false, null, i); Npc n = t.Vieja(0, 52); n.Mov.Rumbo = 0f; t.Usar(); Ver.Si(n.Tiene("aturdido"), "por la espalda nunca"); } Mesa u = new Mesa("facuse"); Npc a = u.Vieja(0, 54); u.Usar(); Ver.Si(!a.Tiene("aturdido") && u.A.Recarga == 0f, "2,5 m; sin nadie no gasta");
        }
        [Prueba] static void SegunYo()
        {
            Mesa t = new Mesa("ilabaca", true); Npc n = t.Vieja(0, 57), j = t.Npc("hartmann", 6, 50); t.Usar(0.2f); Ver.Cerca(n.Rapidez(), 0.4f, 0.01f, "60% más lenta"); Ver.Cerca(j.Rapidez(), 0.7f, 0.01f, "jefa 30%"); t.S.Npcs.Clear(); t.Mover = new V2(0, 1); t.Botones = Boton.Correr; t.Correr(2f); Ver.Si(t.A.Vel.XZ.Largo < 3.7f && t.A.Vel.XZ.Largo > 3f, "camina, no corre " + t.A.Vel.XZ.Largo); t.Correr(5f); Ver.Si(t.A.Vel.XZ.Largo < 0.5f, "se queda rematando"); t.A.Mov.Pila = 100f; t.Correr(3f); Ver.Si(t.A.Vel.XZ.Largo > 5.5f, "y sigue");
        }
        [Prueba] static void LanzarAmigo()
        {
            Mesa t = new Mesa("pascal"); t.Poner(t.C, 5, 50); Npc n = t.Vieja(0.3f, 66); t.Usar(); float max = 0f; t.Correr(1.4f, () => max = Math.Max(max, t.B.Pos.Y)); Ver.Cerca(t.B.Pos.Z, 66f, 1.5f, "16 m"); Ver.Si(max > 2.6f, "alto " + max); Ver.Si(n.Tiene("aturdido"), "le cae encima"); Ver.Si(t.B.Vida == t.B.VidaMax && t.B.Mov.Estado == Estado.DePie, "sin daño y parado");
            t = new Mesa("pascal", false, new MundoMuro()); t.S.Monitos.Remove(t.C); t.S.Tumbar(t.B, null, "x"); t.Poner(t.A, 0, 54); t.B.Poner(new V3(1, 0, 54)); t.Usar(1.5f); Ver.Si(t.B.Pos.Z > 62f && t.B.Mov.Estado == Estado.Caido, "pasa a un botado por arriba de la reja: " + t.B.Pos);
        }
        [Prueba] static void TalaEsBolaDeBoliche() { Mesa t = new Mesa("pascal"); t.S.Monitos.Remove(t.C); t.B.Poner("escudo", 5f); Npc n = t.Vieja(0, 66); t.Usar(1.3f); Ver.Si(n.Mov.Estado == Estado.Flop, "voltea lo que encuentre"); }
        [Prueba] static void Grito()
        {
            Mesa t = new Mesa("oriol"); Npc n = t.Vieja(0, 54), l = t.Vieja(0, 63), j = t.Npc("hartmann", -4, 50); t.B.Mov.Pila = 10f; t.Usar(); Ver.Si(t.B.Mov.Pila >= 35f, "ánimo"); t.Correr(1.8f); Ver.Cerca(n.Pos.Z, 62f, 1.5f, "8 m para atrás"); Ver.Si(n.Tiene("aturdido"), "tambalea"); Ver.Si(l.Pos.Z < 63.1f, "solo a 10 m"); Ver.Si(j.Pos.X < -5f, "la jefa también se corre: " + j.Pos); t.Correr(1.2f); Ver.Si(!n.Tiene("aturdido"), "y vuelve");
        }
        [Prueba] static void TortaVasca()
        {
            Mesa t = new Mesa("pepo", true); Npc n = t.Vieja(0, 56); float v = t.A.Vida + t.B.Vida + t.C.Vida; t.Usar(0.5f); Ver.Si(n.Tiene("encantada") && t.Cuenta(TipoEvento.Efecto, "torta") == 1, "encantada con su plato"); t.Mover = new V2(1, 0); t.Correr(8f); Ver.Si(V3.Dist(n.Pos, t.A.Pos) < 8f && n.Pos.X > 15f, "lo sigue " + n.Pos + t.A.Pos); Ver.Cerca(t.A.Vida + t.B.Vida + t.C.Vida, v, 0.01f, "no pega"); t.Correr(2f); Ver.Si(!n.Tiene("encantada"), "10 s");
            t = new Mesa("pepo"); n = t.Vieja(0, 53); t.Usar(0.3f); t.S.Danar(n, t.B, 5f, "x"); Ver.Si(!n.Tiene("encantada") && n.Objetivo == t.A.Id, "si le pegan se enoja con el Pepo");
        }
        [Prueba] static void Contacto()
        {
            Mesa t = new Mesa("pedro"); t.B.Peste = "ladillas"; t.B.Recarga = 80f; t.C.Recarga = 0f; t.Usar(1.2f); Ver.Si(t.B.Peste == "" && t.B.Recarga == 0f, "peste curada y poder listo"); Ver.Si(t.A.Recarga > 50f && t.Cuenta(TipoEvento.Peste) == 1, "el suyo no");
            t = new Mesa("pedro"); t.Usar(); Ver.Si(t.A.Recarga == 0f, "si nadie necesita, no gasta"); t.A.Peste = "ladillas"; t.S.Monitos.RemoveAll(m => m != t.A); t.Usar(1.2f); Ver.Si(t.A.Peste == "" && t.A.Recarga > 50f, "solo: se cura él");
        }
        [Prueba] static void ModoMaquina()
        {
            Mesa t = new Mesa("camilo"); t.S.Tumbar(t.B, null, "x"); t.Mover = new V2(0, 1); t.Botones = Boton.Correr; t.Usar(3f); Ver.Si(t.A.Cargando == t.B.Id && t.A.Vel.XZ.Largo > 5.4f, "carga y corre igual: " + t.A.Vel.XZ.Largo); Ver.Cerca(t.A.Mov.Pila, 100f, 1f, "pila infinita"); t.A.Poner("resbala", 3f); t.Correr(0.1f); Ver.Si(!t.A.Tiene("resbala"), "no resbala"); t.Correr(5.2f); Ver.Si(t.A.Rapidez() < 0.7f, "jadeo"); t.Correr(2.2f); Ver.Cerca(t.A.Rapidez(), 1f, 0.01f, "se le pasa");
        }
        [Prueba] static void Reposera()
        {
            Mesa t = new Mesa("cleme"); foreach (Monito m in t.S.Monitos) { m.Vida = 50f; m.Mov.Pila = 0f; } t.Poner(t.C, 20, 50); t.Usar(); t.Mover = new V2(1, 0); t.Correr(2f); Ver.Si(t.A.Mov.Estado == Estado.Sentado && t.A.Pos.X < 0.3f, "no se para"); Ver.Cerca(t.A.Vida, 54f, 0.4f, "cura 2 por segundo"); Ver.Cerca(t.B.Vida, 54f, 0.4f, "al amigo quieto también"); Ver.Si(t.C.Vida == 50f, "al de lejos no"); Ver.Si(t.B.Mov.Pila > t.C.Mov.Pila * 2.6f && t.C.Mov.Pila > 5f && t.C.Mov.Pila < 50f, "pila al triple: " + t.B.Mov.Pila + " contra " + t.C.Mov.Pila); t.Correr(10.5f); Ver.Si(t.A.Mov.Estado == Estado.DePie && t.Objeto(TipoObjeto.Reposera) == null, "12 s");
            t = new Mesa("cleme"); t.Usar(1f); t.S.Danar(t.A, null, 5f, "x"); t.Correr(0.1f); Ver.Si(t.Objeto(TipoObjeto.Reposera) == null && t.A.Mov.Estado == Estado.Flop, "si le pegan se cierra");
        }

        // ---------- combos ----------
        [Prueba] static void QuesoSobreAceite() { Mesa t = new Mesa("ian", true); Objeto ac = t.S.CrearObjeto(TipoObjeto.Aceite, new V3(0, 0, 58), 14f, 0); ac.Radio = 3.5f; Npc n = t.Vieja(0, 64); t.Usar(0.7f); bool cayo = false; t.Correr(4f, () => cayo |= n.Mov.Estado == Estado.Flop); Ver.Si(cayo && n.Tiene("encantada"), "resbala y sigue queriendo queso"); }
        [Prueba] static void GritoAlAceiteSigueDeLargo() { Mesa t = new Mesa("oriol"); Objeto ac = t.S.CrearObjeto(TipoObjeto.Aceite, new V3(0, 0, 58), 14f, 0); ac.Radio = 3.5f; Npc n = t.Vieja(0, 54); t.Usar(3f); Ver.Si(n.Pos.Z > 64f, "de largo por el aceite: " + n.Pos); }
        [Prueba] static void ElPoderEsElDeLaFichaDeAhora() { Mesa t = new Mesa("palacios"); FichaJugable de = t.S.Fichas.Jugable("pablo"); t.A.Ficha = new FichaJugable { Id = "palacios", PoderId = de.PoderId, PoderRadio = 5f, PoderDuracion = 3f, PoderRecarga = 11f }; t.Usar(0.1f); Ver.Cerca(t.Objeto(TipoObjeto.Aceite).Radio, 5f, 0f, "la bruja o la influencer cambian Monito.Ficha"); Ver.Cerca(t.A.Recarga, 11f, 0.2f, "y la recarga"); }
        [Prueba] static void EncantoDeOtroModuloNoSeToca() { Mesa t = new Mesa("ian", true); Npc n = t.Vieja(0, 60); n.Poner("encantada", 2f); t.Correr(1f); Ver.Si(n.Tiene("encantada"), "De = 0 es de otro"); }
        [Prueba] static void LaIAApuntaSola() { Mesa t = new Mesa("prato"); t.A.Jugador = -1; Npc n = t.Vieja(3, 47); t.A.Ent = new Entrada { Botones = Boton.Poder }; for (int i = 0; i < 20; i++) { t.S.Avanzar(); t.A.EntAntes = t.A.Ent; } Ver.Si(n.Mov.Estado == Estado.Flop, "el tackle sale hacia la enemiga"); }

        // ---------- IA y resistencia ----------
        [Prueba] static void ConvieneUsarTieneSentido()
        {
            foreach (string q in Nombres) { Mesa t = new Mesa(q); t.S.Monitos.RemoveAll(m => m != t.A); Ver.Si(!t.P.ConvieneUsar(t.A), q + ": solo y tranquilo no gasta"); }
            foreach (string q in Nombres)
            {
                Mesa t = new Mesa(q, true); t.S.Run.CasaDestino = 0; List<Npc> l = new List<Npc>(); for (int i = 0; i < 3; i++) { Npc n = t.Vieja(-1f + i, 52f); n.Objetivo = t.A.Id; l.Add(n); } if (q == "abdo") t.A.Vida = 20f; if (q == "tuto") t.B.Vida = 30f; if (q == "pedro") t.B.Peste = "ladillas"; if (q == "vicho" || q == "camilo" || q == "pascal") { t.S.Tumbar(t.B, null, "x"); t.Poner(t.C, 6, 50); }
                if (q == "lillo" || q == "kevin" || q == "cleme") { t.S.Npcs.Clear(); t.B.Vida = t.C.Vida = 30f; if (q == "lillo") t.S.Matar(t.B, null, "x"); }
                if (q == "kevin") { Ver.Si(!t.P.ConvieneUsar(t.A), "kevin: recién salidos de la disco el paquete espera"); t.Correr(Reglas.SalidaQuieta + 0.5f, () => { foreach (Monito x in t.S.Monitos) { x.Sueno = 0f; x.Quieto = 0f; } }); }
                Ver.Si(t.P.ConvieneUsar(t.A), q + ": este es el momento"); t.A.Recarga = 5f; Ver.Si(!t.P.ConvieneUsar(t.A), q + ": en recarga no"); Ver.Si(!float.IsNaN(t.P.RumboPoder(t.A)), "rumbo");
            }
        }
        [Prueba] static void DoscientosUsosEnPelea()
        {
            int usos = 0; string[] npc = { "vieja_en_bata", "ninja_pudahuel", "quiltro", "hartmann" };
            for (int ronda = 1; usos < 200; ronda++)
            {
                ModuloPoderes p = new ModuloPoderes(); Sala s = new Sala(ronda % 2 == 0 ? new MundoMuro() : (IMundo)new MundoPlano(), Cat(), ronda).Con(p).Con(new Pelea()); for (int i = 0; i < 8; i++) s.Entrar("J" + i); s.Empezar(ronda); while (s.Fase == Fase.Intro) s.Avanzar(); s.Run.CasaDestino = 0; Azar az = new Azar(ronda * 31);
                foreach (Monito m in s.Monitos) s.Mandar(m, az.EnCirculo(8f) + new V2(0, 50));
                for (int k = 0; k < 30 * Reglas.Hz && s.Fase == Fase.Run; k++)
                {
                    while (s.Npcs.Count < 9) s.CrearNpc(az.Uno(npc), az.EnCirculo(14f) + new V2(0, 50));
                    for (int i = 0; i < 8; i++)
                    {
                        Monito m = s.MonitoDe(i); if (m == null) continue; Boton b = Boton.Nada; if (az.Prob(0.05f)) { m.Recarga = 0f; m.Ficha = az.Uno(s.Fichas.Jugables); b = Boton.Poder; } if (az.Prob(0.3f)) b |= Boton.Correr; if (az.Prob(0.05f)) b |= Boton.Golpe; if (az.Prob(0.3f)) b |= Boton.Usar; if (az.Prob(0.05f)) b |= Boton.Saltar;
                        s.Entrada(i, new Entrada { Mover = az.EnCirculo(1f), Rumbo = az.Entre(-3f, 3f), Botones = b }); p.ConvieneUsar(m); p.RumboPoder(m);
                    }
                    s.Avanzar(); foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Poder) usos++;
                    foreach (Monito m in s.Monitos) Ver.Si(!float.IsNaN(m.Pos.X + m.Pos.Y + m.Pos.Z) && m.Pos.Y >= -0.01f && m.Pos.Y < 30f && m.Vida <= m.VidaMax + 0.01f && m.Vel.Largo < 60f, "monito sano " + m.Ficha.Id + m.Pos + m.Vel);
                    foreach (Npc n in s.Npcs) Ver.Si(!float.IsNaN(n.Pos.X + n.Pos.Y + n.Pos.Z) && n.Pos.Y < 10f, "npc sano " + n.Pos);
                }
                s.Npcs.Clear(); Armar.Correr(s, 40f, () => { for (int i = 0; i < 8; i++) s.Entrada(i, new Entrada()); }); if (s.Fase != Fase.Run) continue;
                Ver.Si(p.EnCurso == 0 && s.Autos.Count == 0 && s.Objetos.TrueForAll(o => o.Tipo == TipoObjeto.Item) && s.Interactuables.Count == 0, "no queda nada andando: " + p.EnCurso); foreach (Monito m in s.Monitos) if (m.EnPie) Ver.Si(m.Mov.Estado == Estado.DePie && !m.Tiene("quieto") && !m.Tiene("escudo"), "nadie queda pegado: " + m.Mov.Estado);
            }
            Ver.Si(usos >= 200, "usos " + usos);
        }
        [Prueba] static void NoAsignaPorTick()
        {
            Mesa t = new Mesa("ilabaca", true); for (int i = 0; i < 8; i++) t.Vieja(i, 58); t.S.CrearObjeto(TipoObjeto.Aceite, new V3(20, 0, 20), 60f).Radio = 3f; t.Correr(1f); foreach (Npc n in t.S.Npcs) n.Poner("encantada", 60f, 1f, t.B.Id); long a = GC.GetAllocatedBytesForCurrentThread(); for (int i = 0; i < 300; i++) { t.P.Tick(Reglas.Dt); t.P.Despues(Reglas.Dt); t.P.ConvieneUsar(t.A); } long d = GC.GetAllocatedBytesForCurrentThread() - a; Ver.Si(d < 4000, "bytes en 300 ticks: " + d);
        }
    }
}
