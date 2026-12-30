using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>Pueblo plano del porte del mapa real, con sus lugares y casas. Las rutas van por una cuadrícula de calles.</summary>
    sealed class MundoEncuentros : IMundo
    {
        const string Sitios = "candelaria,disco,15,-65,270; wendys,comida,-14,153,90; liquidos,botilleria,14,-39,270; mcdonalds,comida,34,197,270; uncle_fletch,bar,-23,353,84; farmacia,salud,-13,183,90; zoco,mall,-17,80,90; portal,mall,64,85,270; jumbo_portal,supermercado,99,-12,178; la_petro,bencinera,13,6,270; copec_dehesa,bencinera,-13,35,90; copec_pronto,bencinera,-16,285,84; burger_king,comida,-84,256,176; flannerys,bar,-20,323,84; mampato,diversiones,-16,-143,90; medialuna,deporte,374,-171,350; cda,deporte,-146,264,90; cancha_cda,deporte,-144,339,93; clinica,salud,-180,211,344; pumptrack,deporte,-259,220,158; selvatik,disco,-371,131,340; streat,comida,-411,118,350; vivo,mall,-451,109,351; brunapoli,comida,-494,-1,265; copec_trapenses,bencinera,-431,191,84; teclados,bar,-436,232,84; shell_trapenses,bencinera,-410,283,270; paseo_trapenses,mall,-408,355,269; cerro,parque,-265,366,180; rotonda,hito,-435,656,180; domos,disco,-60,766,85; shell_pie_andino,bencinera,-29,741,265; pie_andino_mall,mall,67,674,196; lider,supermercado,-13,-421,90; salvaje,disco,252,-432,348; teatro_alicia,disco,488,-180,24; terraza_arrayan,disco,506,-427,351; one,disco,-593,-487,157; quincho_estero,parque,-298,-195,267";
        const string Hogares = "Lillo,-589,-229,11; Pepo,-71,550,176; Abdo,-318,573,196; Ian,453,339,266; Tala,107,-729,1; Pablo,302,649,183; Prato,12,39,270; Maluk,-494,-272,165; Oriol,-452,-618,348; Valde,-558,449,91; Palacios,-487,390,270; Risv,-281,634,27; Tuto,316,445,189; Jadre,-392,487,351; Pedro,303,332,320; Pascal,76,549,258; Beals,-356,727,249; Facuse,-58,430,3; Ilabaca,-423,-140,54; Kevin,-523,328,3; Cleme,-238,525,10; Vicho,-634,777,0; Tfer,-634,-715,0";
        const string LejosDe = "Lillo Maluk Tala Oriol Vicho Tfer"; const float Cuadra = 60f;
        readonly List<Lugar> lug = new List<Lugar>(); readonly List<CasaAmigo> cas = new List<CasaAmigo>(); readonly List<V3> ban = new List<V3>(); readonly bool[] reja;
        /// <summary>Lugares que se hace como que no existen.</summary>
        public MundoEncuentros(params string[] sin)
        {
            foreach (string t in Sitios.Split(';')) { string[] p = t.Trim().Split(','); if (Array.IndexOf(sin, p[0]) >= 0 || sin.Length == 1 && sin[0] == "*" && p[0] != "candelaria") continue; float r = int.Parse(p[4]) * Mate.PI / 180f; V2 e = new V2(int.Parse(p[2]), int.Parse(p[3])); lug.Add(new Lugar { Indice = lug.Count, Id = p[0], Nombre = p[0], Tipo = p[1], Entrada = e, RumboEntrada = r, Pos = e - Mate.Dir(r) * 9f, Tam = new V2(16, 12) }); }
            foreach (string t in Hogares.Split(';')) { string[] p = t.Trim().Split(','); float r = int.Parse(p[3]) * Mate.PI / 180f; V2 e = new V2(int.Parse(p[1]), int.Parse(p[2])), d = Mate.Dir(r); cas.Add(new CasaAmigo { Indice = cas.Count, Id = "casa_" + p[0].ToLowerInvariant(), Apodo = p[0], Reja = e, RumboReja = r, Entrada = e - d * 7f, Pos = e - d * 12f, Tam = new V2(14, 10), Lejos = LejosDe.Contains(p[0]), Afuera = p[0] == "Vicho" || p[0] == "Tfer" }); }
            foreach (string t in "241,452; -254,-703; -257,379; -384,182; -520,390; 522,-379; -247,-195; 78,-60".Split(';')) { string[] p = t.Trim().Split(','); ban.Add(new V3(int.Parse(p[0]), 0, int.Parse(p[1]))); } reja = new bool[cas.Count];
        }
        public IList<Lugar> Lugares { get { return lug; } } public IList<CasaAmigo> Casas { get { return cas; } } public IList<V3> Bancas { get { return ban; } }
        public V2 Min { get { return new V2(-700, -800); } } public V2 Max { get { return new V2(700, 800); } }
        public Lugar BuscarLugar(string id) { foreach (Lugar l in lug) if (l.Id == id) return l; return null; }
        public CasaAmigo BuscarCasa(string a) { foreach (CasaAmigo c in cas) if (string.Equals(c.Apodo, a, StringComparison.OrdinalIgnoreCase)) return c; return null; }
        public float Suelo(float x, float z, float y) { return 0f; }
        public V3 Mover(V3 p, V3 d, float r, float h, out Choque c) { c = new Choque(); V3 q = p + d; q.X = Mate.Limitar(q.X, -700, 700); q.Z = Mate.Limitar(q.Z, -800, 800); return q; }
        public bool Libre(V3 p, float r, float h) { return true; } public bool Ve(V3 a, V3 b) { return true; }
        static float A(float v) { return (float)Math.Round(v / Cuadra) * Cuadra; }
        public bool Ruta(V2 de, V2 a, List<V2> p, ModoRuta m) { p.Clear(); V2 x = new V2(A(de.X), A(de.Z)), y = new V2(A(a.X), A(a.Z)); p.Add(x); bool primeroX = Math.Abs(de.X - a.X) > Math.Abs(de.Z - a.Z); p.Add(primeroX ? new V2(y.X, x.Z) : new V2(x.X, y.Z)); p.Add(y); p.Add(a); return true; }
        public V2 Caminable(V2 p) { return new V2(Mate.Limitar(p.X, -699, 699), Mate.Limitar(p.Z, -799, 799)); }
        public V2 PuntoCalle(Azar az, V2 c, float min, float max) { return Caminable(c + Mate.Dir(az.Entre(0f, Mate.DosPI)) * az.Entre(min, max)); }
        public V2 PuntoAuto(V2 p, out float r) { bool enX = Math.Abs(p.X - A(p.X)) < Math.Abs(p.Z - A(p.Z)); r = enX ? 0f : Mate.PI * 0.5f; return enX ? new V2(A(p.X), p.Z) : new V2(p.X, A(p.Z)); }
        public bool RutaAuto(V2 de, V2 a, List<V2> p) { return Ruta(de, a, p, ModoRuta.Calle); }
        public TipoSuelo Tipo(float x, float z) { return TipoSuelo.Asfalto; } public bool EnRio(float x, float z) { return false; } public bool SoloAuto(float x, float z) { return false; }
        public void AbrirReja(int c, bool a) { reja[c] = a; } public bool RejaAbierta(int c) { return reja[c]; } public void CortarPuente(int i, bool c) { } public int Puentes { get { return 0; } }
    }

    static class PruebaEncuentros
    {
        const string Amigos = "lillo abdo risv pablo prato maluk beals tala jadre tfer palacios kevin tuto ian valde vicho facuse ilabaca pascal oriol pepo pedro camilo cleme";
        const string Gente = "anfitrion_after:ambiente choro_copec:enemiga curao_bandejon:ambiente del_cobs:ambiente el_monje:ambiente el_pegote:ambiente funado_cobs:enemiga guardia_candelaria:autoridad hartmann:jefa la_que_jotea:mina pacos:autoridad quiltro:ambiente rive_mods:tienda segurito:autoridad tia_completo:tienda vago_disco:ambiente vende_mota:tienda vieja_en_bata:enemiga viejo_120:enemiga";
        static Catalogo Fichas()
        {
            Catalogo c = new Catalogo(); foreach (string i in Amigos.Split(' ')) c.Agregar(new FichaJugable { Id = i, Nombre = i, PoderId = i, ItemInicial = "agua" });
            foreach (string g in Gente.Split(' ')) { string[] p = g.Split(':'); c.Agregar(new FichaNpc { Id = p[0], Nombre = p[0], Clase = p[1], Frases = new List<string> { "hola" } }); } FichasEncuentros.Completar(c); return c;
        }
        // ---------- armar y manejar ----------
        /// <summary>Una run ya en la calle, sin nada repartido (se fuerza el que se prueba) y sin sucesos.</summary>
        static Sala Calle(string fichas, out ModuloEncuentros m, int semilla = 7, bool limpia = true, IMundo mundo = null, Catalogo cat = null, params Modulo[] otros)
        {
            Sala s = new Sala(mundo ?? new MundoEncuentros(), cat ?? Fichas(), semilla); m = new ModuloEncuentros(); s.Con(m); foreach (Modulo o in otros) s.Con(o); string[] f = fichas.Split(' ');
            for (int i = 0; i < f.Length; i++) { s.Entrar("J" + i); s.Mensaje(i, new MensajeCliente { Tipo = "elegir", Txt = f[i] }); } s.Empezar(semilla); while (s.Fase == Fase.Intro) s.Avanzar();
            if (limpia) { m.Noche.Clear(); while (m.Cola.Count > 0) m.Cola.RemoveAt(0); foreach (Monito x in s.Monitos) if (x.Jugador < 0) s.Mandar(x, new V2(650, 700)); } foreach (Monito x in s.Monitos) { x.Curadera = 30f; x.Sueno = 0f; } return s;
        }
        static void Correr(Sala s, float seg, Action antes = null) { int n = Math.Max(1, (int)(seg * Reglas.Hz)); for (int i = 0; i < n && s.Fase == Fase.Run; i++) { if (antes != null) antes(); Mirar(s); s.Avanzar(); Mirar(s); } }
        /// <summary>También los que salen entre ticks, igual que la red.</summary>
        static void Mirar(Sala s) { foreach (Evento e in s.Eventos) { if (e.Tipo == TipoEvento.Mini) ultimoMini[e.Para] = e; if (e.Tipo == TipoEvento.MiniFin) ultimoFin[e.Para] = e; } }
        static readonly Dictionary<int, Evento> ultimoMini = new Dictionary<int, Evento>(), ultimoFin = new Dictionary<int, Evento>();
        static Entrada E(Boton b = Boton.Nada, V2 mover = default(V2)) { return new Entrada { Mover = mover, Rumbo = mover.Largo2 > 0f ? Mate.Rumbo(mover) : 0f, Botones = b, Casilla = Reglas.ManoDer }; }
        static Encuentro Poner(Sala s, ModuloEncuentros m, string id, params int[] slots)
        {
            V2 p = new V2(0f, 240f); Encuentro e = m.Forzar(id, p); V2 d = Mate.Dir(e.Rumbo); foreach (int i in slots) s.Mandar(s.MonitoDe(i), p + d * 5f + d.Derecha * (0.6f * i)); Correr(s, 0.7f, () => { foreach (int i in slots) s.Entrada(i, E()); }); Ver.Si(e.Paso == Paso.ALaVista, id + " aparece al acercarse: " + e.Paso); return e;
        }
        static Interactuable Tecla(Sala s, string tipo, Monito m = null) { Interactuable r = null; foreach (Interactuable i in s.Interactuables) if (i.Tipo == tipo && !i.Borrar && (m == null || i.Texto(m) != null)) { if (r == null) r = i; } return r; }
        /// <summary>Lo lleva hasta esa tecla y aprieta E lo que haga falta. Devuelve el texto que vio.</summary>
        static string Usar(Sala s, int slot, string tipo, bool quieto = true, string dice = null)
        {
            Monito m = s.MonitoDe(slot); Interactuable i = Tecla(s, tipo, m) ?? Tecla(s, tipo); if (dice != null) foreach (Interactuable k in s.Interactuables) if (k.Tipo == tipo && !k.Borrar && (k.Texto(m) ?? "").Contains(dice)) i = k; Ver.Si(i != null, "hay algo que hacer: " + tipo); V3 p = i.Pos; if (i.Sigue != 0 && s.Buscar(i.Sigue) != null) p = s.Buscar(i.Sigue).Pos; if (quieto) m.Poner(new V3(p.X + 0.05f, 0f, p.Z)); Correr(s, 0.07f, () => s.Entrada(slot, E()));
            Ver.Si(m.Aviso != "", "ve el texto de " + tipo + " (vio \"" + m.Aviso + "\", id " + m.AvisoId + "/" + i.Id + ")"); string txt = m.Aviso; int n = 0, tope = (int)(i.Segundos * Reglas.Hz) + 12; bool hecho = false; Action<Monito> antes = i.Hacer; i.Hacer = x => { hecho = true; antes(x); };
            while (!hecho && n++ < tope) { s.Entrada(slot, E(Boton.Usar)); Correr(s, 0.03f); } i.Hacer = antes; Ver.Si(hecho, "se pudo usar " + tipo + ", vio \"" + txt + "\" id " + m.AvisoId + "/" + i.Id + " " + m.Mov.Estado + " " + m.Mini + " usando " + m.Usando); Correr(s, 0.07f, () => s.Entrada(slot, E())); return txt;
        }
        static Sesion Abierta(Sala s, ModuloEncuentros m, int slot, float espera = 9f) { Sesion x = null; Correr(s, 0.03f); for (int i = 0; i < espera * Reglas.Hz && x == null; i++) { x = m.SesionDe(s.MonitoDe(slot)); if (x == null) Correr(s, 0.03f); } return x; }
        /// <summary>Espera que se abra la pantalla, juega el tiempo que corresponde y contesta con ese puntaje.</summary>
        static Sesion Jugar(Sala s, ModuloEncuentros m, int slot, int puntaje, float seg = -1f)
        {
            Sesion x = Abierta(s, m, slot); Ver.Si(x != null, "se abrió un minijuego"); Ver.Si(ultimoMini[slot].Txt.StartsWith(x.J.Tipo + "|") && ultimoMini[slot].Txt.Split('|').Length == 4, "formato: " + ultimoMini[slot].Txt); Minis.Regla r = Minis.Buscar(x.J.Tipo); float t = seg >= 0f ? seg : Math.Max(x.J.Largo, Math.Max(r.Min, 8f)) + 1.9f;
            while (x.T < t && !x.Cerrada) Correr(s, 0.03f); Responder(s, slot, x.J.Tipo, puntaje); Correr(s, 0.1f); return x;
        }
        static void Responder(Sala s, int slot, string tipo, int puntaje) { s.Mensaje(slot, new MensajeCliente { Tipo = "mini", Txt = tipo, A = puntaje, N = 1f }); }
        /// <summary>Nadie queda pegado: sin pantalla, de pie, sin nada en las manos del encuentro y puede caminar.</summary>
        static void Suelto(Sala s, ModuloEncuentros m, int slot, string que)
        {
            Monito x = s.MonitoDe(slot); for (int i = 0; i < 16 * Reglas.Hz && (x.Mov.Estado != Estado.DePie || x.Mini != "" || x.Tiene("quieto") || x.Tiene("manos")); i++) { s.Entrada(slot, E()); Correr(s, 0.03f); }
            Ver.Si(x.Mini == "" && m.SesionDe(x) == null, que + ": sin pantalla pegada (" + x.Mini + ")"); Ver.Si(x.Mov.Estado == Estado.DePie && !x.Tiene("quieto") && !x.Tiene("manos"), que + ": de pie y libre, quedó " + x.Mov.Estado); foreach (string k in new[] { "lento", "resbala", "sin_frenos" }) x.Sacar(k);
            V3 p = x.Pos; float lejos = 0f; for (int k = 0; k < 4 && lejos < 1.5f; k++) { V2 d = Mate.Dir(2.4f + k * Mate.PI * 0.5f); Correr(s, 2f, () => { s.Entrada(slot, E(Boton.Nada, d)); lejos = Math.Max(lejos, V3.Dist(p, x.Pos)); }); } s.Entrada(slot, E()); Ver.Si(lejos > 1.5f, que + ": puede caminar (" + lejos + " m, " + x.Mov.Estado + " en " + x.Pos + " libre " + s.Mundo.Libre(x.Pos + new V3(0, 0.05f, 0), 0.3f, 1.6f) + ")");
        }
        static void Lucas(Monito m, int n) { m.Items[0] = "billetera:" + m.Ficha.Id; m.Cantidad[0] = n + 1; }
        static void Manos(Monito m) { m.Items[2] = m.Items[3] = null; m.Cantidad[2] = m.Cantidad[3] = 0; }
        static Npc Enemiga(Sala s, V2 p, string id = "vieja_en_bata") { Npc n = s.CrearNpc(id, p); n.Hostil = true; return n; }

        // ---------- reparto ----------
        [Prueba] static void TrescientosRepartos()
        {
            HashSet<string> combos = new HashSet<string>(); Dictionary<string, int> veces = new Dictionary<string, int>(); int total = 0, min = 99, max = 0; string[] f = Amigos.Split(' ');
            for (int k = 0; k < 60; k++)
            {
                ModuloEncuentros m; Sala s = Calle(string.Join(" ", new ArraySegment<string>(f, k % 17, 1 + k % 5)), out m, 1000 + k, false); List<string> antes = null;
                for (int run = 0; run < 5; run++)
                {
                    if (run > 0) { s.Run.CasaDestino = run == 4 ? k % s.Mundo.Casas.Count : -1; s.Terminar(); s.Empezar(5000 + k * 31 + run); while (s.Fase == Fase.Intro) s.Avanzar(); }
                    HashSet<string> ids = new HashSet<string>(); foreach (Encuentro e in m.Noche) ids.Add(e.Id); total++; min = Math.Min(min, ids.Count); max = Math.Max(max, ids.Count); List<string> l = new List<string>(ids); l.Sort(); combos.Add(string.Join(",", l)); foreach (string i in ids) { int n; veces.TryGetValue(i, out n); veces[i] = n + 1; }
                    string que = "semilla " + s.Run.Semilla + " (" + string.Join(" ", l) + ")"; Ver.Si(ids.Count >= 5 && ids.Count <= 8, "entre 5 y 8: " + ids.Count + " " + que); Ver.Si(ids.Contains("cornetes_copec") && ids.Contains("vago_esquina"), "siempre cornetes y vago, " + que);
                    if (run == 0) Ver.Si(ids.Contains("mods_mcdo") && ids.Contains("after"), "la primera noche van el mods y el after, " + que); foreach (string d in new[] { "mods_mcdo", "after", "banquita", "cobs", "mano" }) if (antes != null && !antes.Contains(d)) Ver.Si(ids.Contains(d), d + " no puede faltar dos veces seguidas, " + que);
                    foreach (Encuentro e in m.Noche) { Ver.Si(m.T.Dist(e.Pos) < (e.Num == 1 || e.Num == 15 ? 260f : 205f), e.Id + " lejos de la ruta: " + m.T.Dist(e.Pos)); foreach (int c in m.T.Casas) if (c >= 0) Ver.Si(V2.Dist(s.Mundo.Casas[c].Reja, e.Pos) > 20f, e.Id + " pegado a la casa"); } antes = l;
                }
            }
            Ver.Si(total == 300 && combos.Count > 150, "variedad: " + combos.Count + " combinaciones en " + total); foreach (string id in ModuloEncuentros.Ids) Ver.Si(veces.ContainsKey(id), "sale alguna vez " + id); Console.WriteLine("       " + combos.Count + " combinaciones, de " + min + " a " + max + " por noche; " + string.Join(" ", new List<string>(Contar(veces, total))));
        }
        static IEnumerable<string> Contar(Dictionary<string, int> d, int total) { foreach (string id in ModuloEncuentros.Ids) yield return id + " " + d[id] * 100 / total + "%"; }
        [Prueba] static void MapaSinLugaresNoBotaNada()
        {
            foreach (string sin in new[] { "*", "copec_dehesa" }) for (int i = 1; i <= 12; i++) { ModuloEncuentros m; Sala s = Calle("abdo pepo", out m, i, false, new MundoEncuentros(sin)); Ver.Si(m.Noche.Count >= 5, "igual hay encuentros: " + m.Noche.Count); foreach (Encuentro e in m.Noche.ToArray()) { s.Mandar(s.MonitoDe(0), e.Pos); Correr(s, 1f); } }
            ModuloEncuentros p; Sala t = Calle("abdo", out p, 3, false, new MundoPlano(), Armar.Fichas()); Correr(t, 20f); Ver.Si(p.Noche.Count >= 2, "en el mundo plano: " + p.Noche.Count);
        }
        [Prueba] static void CatalogoCortoUsaLoQueHaya()
        {
            ModuloEncuentros m; Sala s = Calle("abdo risv", out m, 5, true, null, Armar.Fichas()); foreach (string id in ModuloEncuentros.Ids) { Encuentro e = m.Forzar(id, new V2(0, 240)); s.Mandar(s.MonitoDe(0), new V2(0, 246)); s.Mandar(s.MonitoDe(1), new V2(1, 246)); Correr(s, 3f); Ver.Si(e.Paso != Paso.Guardado, id + " aparece con el catálogo corto"); e.Cerrar(); m.Noche.Remove(e); foreach (Npc n in s.Npcs) n.Borrar = true; Suelto(s, m, 0, id); }
            foreach (string id in ModuloEncuentros.IdsSucesos) { s.Dar(s.MonitoDe(0), "completo"); s.Mandar(s.MonitoDe(0), new V2(0, 246)); Suceso x = m.Soltar(id, s.MonitoDe(0)); Correr(s, 4f); if (x != null) x.Cerrar(); }
        }
        [Prueba] static void SeGuardaYVuelve()
        {
            ModuloEncuentros m; Sala s = Calle("abdo", out m); foreach (string id in ModuloEncuentros.Ids)
            {
                Encuentro e = Poner(s, m, id, 0); int npcs = s.Npcs.Count; s.Mandar(s.MonitoDe(0), new V2(-600, -600)); foreach (Monito x in s.Monitos) if (x.Jugador < 0) s.Mandar(x, new V2(650, 700)); Correr(s, id == "furgon" || id == "himno" ? 52f : 14f, () => s.MonitoDe(0).Sueno = 0f); Ver.Si(e.Paso != Paso.ALaVista, id + " se guarda cuando se van: " + e.Paso + " ocupado " + e.Ocupado); Correr(s, 22f); s.MonitoDe(0).Sueno = 0f;
                foreach (Npc n in s.Npcs) Ver.Si(!(n.Mente is Encuentro), id + " dejó gente: " + n.Ficha.Id + " " + n.Caduca + " " + n.Pos + " de " + ((Encuentro)n.Mente).Id + " " + e.Paso); if (e.Paso == Paso.Guardado) { s.Mandar(s.MonitoDe(0), e.Pos + new V2(0, 6)); Correr(s, 1.5f); Ver.Si(e.Paso == Paso.ALaVista, id + " vuelve a aparecer"); e.Cerrar(); } m.Noche.Remove(e); foreach (Npc n in s.Npcs) n.Borrar = true; Correr(s, 0.1f);
            }
        }
        [Prueba] static void SiNoPasaNadaSeLesAdelanta()
        {
            ModuloEncuentros m; Sala s = Calle("abdo", out m); Encuentro e = m.Forzar("himno", new V2(-600, 700)); Monito a = s.MonitoDe(0); s.Mandar(a, new V2(0, 100)); a.Sueno = 0f; float antes = V2.Dist(e.Pos, a.Pos.XZ); Correr(s, 95f, () => a.Sueno = 0f); float d = V2.Dist(e.Pos, a.Pos.XZ); Ver.Si(antes > 300f && d < 75f && d > 20f, "a los 90 s sin nada le ponen uno adelante: " + d);
        }

        // ---------- minijuegos en general ----------
        [Prueba] static void CadaPuntajeCaeDondeDiceLaTabla()
        {
            string[] t = { "cornetes 56 45", "mods 60 40", "banquita 60 36", "baile 65 45", "scrum 58 43", "fondo_blanco 80 55", "mano 60 25", "derecho 50 30", "timbre 80 50", "preguntas 70 50", "empanadas 60 30" };
            foreach (string x in t) { string[] p = x.Split(' '); int g = int.Parse(p[1]), a = int.Parse(p[2]); Ver.Si(Minis.Resultado(p[0], g) == 1f && Minis.Resultado(p[0], g - 1) == 0.5f && Minis.Resultado(p[0], a) == 0.5f && Minis.Resultado(p[0], a - 1) == 0f, "cortes de " + p[0]); }
            Ver.Cerca(Minis.Dificultad("cornetes", 100f, false, 0f), 0.65f, 0.001f, "curado cuesta más"); Ver.Cerca(Minis.Dificultad("cornetes", 30f, true, 0f), 0.20f, 0.001f, "solo cuesta menos"); Ver.Cerca(Minis.Dificultad("scrum", 100f, false, 2f), 0.95f, 0.001f, "tope");
            Azar az = new Azar(4); foreach (Minis.Regla r in Minis.Todos)
            {
                JuegoMini j = Minis.DePractica(r.Tipo, az); Ver.Si(j != null && j.Tipo == r.Tipo && j.Txt.Split('|').Length == 4, "formato de " + r.Tipo + ": " + (j != null ? j.Txt : "null")); Ver.Si(Minis.Aceptar(j, 100, r.Min + 0.5f) == 0, r.Tipo + ": antes del mínimo vale 0"); Ver.Si(Minis.Aceptar(j, 100, r.Max + 6f) == 0, r.Tipo + ": pasada la hora vale 0");
                float bien = Math.Max(Math.Max(r.Min, j.Largo), 8f) + 1.8f; Ver.Si(Minis.Aceptar(j, 100, bien) == 100, r.Tipo + ": 100 en " + bien + " s se acepta: " + Minis.Aceptar(j, 100, bien)); Ver.Si(Minis.Aceptar(j, 999, bien) == 100 && Minis.Aceptar(j, -50, bien) == 0, r.Tipo + ": se recorta a 0..100");
            }
            Ver.Si(Minis.Aceptar(Minis.Banquita(false), 100, 6f) < 36, "nadie aguanta la banquita en 5 segundos"); Ver.Si(Minis.Aceptar(Minis.Timbre(15, false, "Lillo"), 100, 8f) < 50, "ni contestan antes"); Ver.Si(Minis.Aceptar(Minis.FondoBlanco(0.5f, "x"), 100, 6.1f) < 80, "ni se toma una jarra en 5"); Ver.Si(Minis.Aceptar(Minis.Beerpong(-1, "x"), 60, 20f) == 50, "los vasos son enteros"); Ver.Si(Minis.Aceptar(BancoPreguntas.Erminio(az), 74, 15f) == 75, "las preguntas también");
        }
        [Prueba] static void LasPreguntasVienenBienArmadas()
        {
            HashSet<string> orden = new HashSet<string>(); for (int k = 0; k < 60; k++) foreach (JuegoMini j in new[] { BancoPreguntas.Erminio(new Azar(k)), BancoPreguntas.Lista(new Azar(k), 2.5f) })
                {
                    string[] b = j.Dato.Split('/'); if (j.Titulo == "La lista") { string[] l = b[0].Split(';')[2].Split(','); int tachados = 0; foreach (string x in l) if (x.Trim().StartsWith("-")) { tachados++; Ver.Si(b[1].Contains(";" + x.Trim().Substring(1)), "el tachado es una de las respuestas malas: " + b[1]); } Ver.Si(l.Length == 6 && tachados == 1 && !b[0].Contains("(") && l[5].Trim() == "+1 de Risv", "cinco apodos, uno con el guion de tachado: " + b[0]); }
                    Ver.Si(b.Length == j.Partes + 1 && b[0].Split(';').Length == 3, "primer bloque: " + b[0]); for (int i = 1; i < b.Length; i++) { string[] p = b[i].Split(';'); Ver.Si(p.Length == 5, "bloque: " + b[i]); string ok = p[1]; orden.Add(p[0] + ok); if (ok == "*" || ok == "=1") continue; foreach (string n in ok.Split(',')) { int q = int.Parse(n); Ver.Si(q >= 1 && q <= 3, "correcta: " + ok); if (p[0] == "¿Y la rodilla?") Ver.Si(p[1 + q] == "Ahí, con el frío", "la correcta es la que dice: " + b[i]); if (p[0] == "¿Con quién vienes?") Ver.Si(p[1 + q] == "Con el 3", "la correcta es la que dice: " + b[i]); } if (p[0] == "¿Qué número eres?") Ver.Si(ok.Length == 3, "van dos correctas"); }
                } Ver.Si(orden.Count > 20, "las respuestas vienen revueltas: " + orden.Count);
        }
        /// <summary>Contestado, muy rápido, vencido, arrancado, golpeado, empujado, dormido, desconectado y con la jefa encima: todo minijuego abierto se cierra.</summary>
        [Prueba] static void TodoMinijuegoAbiertoSeCierra()
        {
            foreach (string caso in new[] { "contesta", "rapido", "otro tipo", "vence", "arranca", "golpe", "empujon", "caido", "sale", "jefa", "waja" })
            {
                ModuloEncuentros m; Sala s = Calle("abdo risv", out m); Poner(s, m, "cornetes_copec", 0, 1); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); Lucas(a, 9); Usar(s, 0, "cornetes"); Ver.Si(a.Plata == 7, "apostó 2"); Sesion x = Abierta(s, m, 0); Ver.Si(x != null && a.Mini == "cornetes", caso + ": se abrió"); ultimoFin.Clear(); bool devuelve = false; float n = 0f;
                switch (caso)
                {
                    case "contesta": Correr(s, 9f); Responder(s, 0, "cornetes", 100); n = 1f; break;
                    case "rapido": Correr(s, 1f); Responder(s, 0, "cornetes", 100); break;
                    case "otro tipo": Correr(s, 6f); Responder(s, 0, "mods", 100); Correr(s, 0.1f); Ver.Si(a.Mini == "cornetes", "un tipo que no es no cierra nada"); Responder(s, 1, "cornetes", 100); Correr(s, 0.1f); Ver.Si(a.Mini == "cornetes", "otro jugador no contesta por él"); Correr(s, 3f); Responder(s, 0, "cornetes", 100); n = 1f; break;
                    case "vence": Correr(s, 42f, () => a.Sueno = b.Sueno = 0f); break;
                    case "arranca": Correr(s, 0.5f); Correr(s, 1.5f, () => s.Entrada(0, E(Boton.Usar))); s.Entrada(0, E()); break;
                    case "golpe": Correr(s, 2f); s.Danar(a, Enemiga(s, a.Pos.XZ), 5f, "x"); devuelve = true; n = -1f; break;
                    case "empujon": Correr(s, 2f); { V2 d = new V2(0, 1); s.Mandar(b, a.Pos.XZ - d * 1.1f); s.Entrada(1, new Entrada { Botones = Boton.Golpe }); Correr(s, 0.2f); s.Entrada(1, E()); Ver.Si(b.Golpes == 1, "lo empujó"); Ver.Si(a.Mini == "cornetes" && a.Mov.Estado == Estado.DePie, "empujar no lo saca: " + a.Mov.Estado); Correr(s, 7f); Responder(s, 0, "cornetes", 100); n = 1f; } break;
                    case "caido": s.Tumbar(a, null, "x"); devuelve = true; n = -1f; break;
                    case "sale": s.Salir(0); devuelve = true; n = -1f; break;
                    case "jefa": Correr(s, 2f); Enemiga(s, a.Pos.XZ + new V2(3, 0), "hartmann"); devuelve = true; n = -1f; break;
                    case "waja": Correr(s, 1f); s.IrseDeWaja(a); devuelve = true; n = -1f; break;
                }
                Correr(s, 0.4f); Ver.Si(m.SesionDe(a) == null && a.Mini == "", caso + ": cerrado"); Ver.Si(ultimoFin.ContainsKey(0) && ultimoFin[0].Txt == "cornetes" && ultimoFin[0].N == n, caso + ": MiniFin " + (ultimoFin.ContainsKey(0) ? ultimoFin[0].N : 99f)); if (devuelve) Ver.Si(a.Plata == 9 || caso == "waja" && a.Plata == 9, caso + ": devuelve la apuesta entera, quedó " + a.Plata); if (caso == "sale" || caso == "caido") continue; foreach (Npc e in s.Npcs) if (!(e.Mente is Encuentro)) e.Borrar = true; Suelto(s, m, 0, caso);
            }
        }
        [Prueba] static void PracticarEnLaBarra()
        {
            Sala s = new Sala(new MundoEncuentros(), Fichas(), 3); ModuloEncuentros m = new ModuloEncuentros(); s.Con(m); s.Entrar("J0"); Monito a = new Monito { Ficha = s.Fichas.Jugable("abdo"), Jugador = 0 }; s.Monitos.Add(a); List<Evento> ev = new List<Evento>(); Action tic = () => { s.Avanzar(); ev.AddRange(s.Eventos); };
            foreach (Minis.Regla r in Minis.Todos) { ev.Clear(); s.Aviso("practicar", a, r.Tipo); ev.AddRange(s.Eventos); Evento x = ev.Find(e => e.Tipo == TipoEvento.Mini); Ver.Si(x.Txt != null && x.A == 0 && x.Para == 0 && Math.Abs(x.N - 0.3f) < 0.001f, "abre " + r.Tipo + " en el lobby"); for (int i = 0; i < 27 * Reglas.Hz; i++) tic(); if (r.Max < 27f) { Responder(s, 0, r.Tipo, 100); ev.AddRange(s.Eventos); Ver.Si(ev.Exists(e => e.Tipo == TipoEvento.MiniFin && e.Txt == r.Tipo), "y lo cierra: " + r.Tipo); } }
            Ver.Si(a.Plata == 0 && a.Mini == "", "sin premio y sin tocar al monito");
        }

        // ---------- uno por uno: ganar, a medias, perder, abandonar ----------
        [Prueba] static void Cornetes()
        {
            ModuloEncuentros m; Sala s = Calle("abdo risv", out m); EncCornetes e = (EncCornetes)Poner(s, m, "cornetes_copec", 0, 1); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); Lucas(a, 5); Lucas(b, 3); Manos(a);
            Ver.Si(Usar(s, 0, "cornetes").Contains("2 lucas"), "avisa la apuesta"); Usar(s, 1, "apuesta_ronda"); Ver.Si(b.Plata == 2, "apostó 1: " + b.Plata); Sesion x = Jugar(s, m, 0, 100); Ver.Si(x.Gano && a.Plata == 3 + 2 + 4 && b.Plata == 4 && a.TieneItem("completo") && a.Tiene("respeto_copec"), "gana 2 más el doble: " + a.Plata + " y " + b.Plata); Ver.Si(ultimoMini[0].Txt == "cornetes|¡CORNETES!|A y D esquivan, S se agacha, Espacio pega|choro_copec;6;1" && ultimoMini[0].A == 1, ultimoMini[0].Txt); Suelto(s, m, 0, "ganó");
            Manos(a); a.Curadera = 65f; float vida = a.Vida; int plata = a.Plata; Ver.Si(Usar(s, 0, "cornetes").Contains("primo"), "viene el primo"); x = Jugar(s, m, 0, 0, 5f); Ver.Si(!x.Gano && x.J.Dato == "choro_copec;7;2" && a.Plata == plata - 2 && a.Vida < vida && a.Vida >= 10f && a.Mov.Estado == Estado.Flop, "pierde la apuesta y vida: " + a.Plata + " de " + plata + " " + a.Mov.Estado); Suelto(s, m, 0, "perdió");
            a.Vida = 12f; Lucas(a, 0); s.Entrada(0, E()); Ver.Si(Usar(s, 0, "cornetes").Contains("tío"), "y el tío"); Correr(s, 0.5f); x = Jugar(s, m, 0, 0, 5f); Ver.Si(a.Vida >= 10f, "no baja de 10: " + a.Vida); Correr(s, 8f); Ver.Si(e.Paso == Paso.Cerrado && e.Peleas == 3, "tres peleas y llegan los pacos: " + e.Paso); a.Vida = 80f; Suelto(s, m, 0, "cerrado");
            // mano a mano: iguales = doble KO, distintos = campeón
            Sala t = Calle("abdo risv", out m); Poner(t, m, "cornetes_copec", 0, 1); a = t.MonitoDe(0); b = t.MonitoDe(1); t.Mandar(b, a.Pos.XZ + new V2(1, 0)); Interactuable i = null; foreach (Interactuable k in t.Interactuables) if (k.Tipo == "mano_a_mano" && k.Sigue == b.Id) i = k; i.Hacer(a); foreach (Interactuable k in t.Interactuables) if (k.Tipo == "mano_a_mano" && k.Sigue == a.Id) { Ver.Si(k.Texto(b).StartsWith("Aceptar"), "le ofrece aceptar"); k.Hacer(b); }
            Ver.Si(a.Mini == "cornetes" && b.Mini == "cornetes", "pelean los dos"); Correr(t, 9f); Ver.Si(ultimoMini[0].B == ultimoMini[1].B, "misma semilla"); Responder(t, 0, "cornetes", 90); Correr(t, 0.2f); Ver.Si(a.Mini == "cornetes", "espera al otro"); Responder(t, 1, "cornetes", 60); Correr(t, 0.6f); Ver.Si(a.Tiene("campeon") && a.Es(Marca.Brillo) && b.Mov.Estado == Estado.Flop && ultimoFin[0].N == 1f && ultimoFin[1].N == 0f, "hay campeón"); Suelto(t, m, 0, "campeón"); Suelto(t, m, 1, "perdió el duelo");
            // la compra bajo el techo a veces trae al choro
            int retos = 0; for (int k = 0; k < 60; k++) { Sala u = Calle("abdo", out m, 100 + k); Poner(u, m, "cornetes_copec", 0); u.Aviso("compro", u.MonitoDe(0), "completo"); Correr(u, 0.1f); Interactuable c = Tecla(u, "cornetes", u.MonitoDe(0)); if (c.Texto(u.MonitoDe(0)) == "Dale") { retos++; Correr(u, 5.5f); Ver.Si(u.MonitoDe(0).Botadas == 1, "si no contesta lo bota"); Suelto(u, m, 0, "lo botó el choro"); } } Ver.Si(retos > 10 && retos < 34, "35% de las compras: " + retos + " de 60");
        }
        [Prueba] static void Mods()
        {
            string[] ids = { "full_vanilla", "ojitos", "pata_de_fibra", "cachitos", "ram_europea" }; foreach (string id in ids) foreach (int p in new[] { 100, 50, 0 })
                {
                    ModuloEncuentros m; Sala s = Calle("abdo", out m); EncMods e = (EncMods)Poner(s, m, "mods_mcdo", 0); Monito a = s.MonitoDe(0); Lucas(a, 10); for (int i = 0; i < 3; i++) e.PonerMod(i, id); Npc v = Enemiga(s, new V2(0, 275)); a.Recarga = 30f; string t = Usar(s, 0, "mod"); Ver.Si(t.StartsWith("Instalar") && (id == "full_vanilla" ? a.Plata == 10 : a.Plata < 10), t); Sesion x = Jugar(s, m, 0, p); Correr(s, 5.2f); bool gana = p == 100, medias = p == 50; string que = id + " con " + p;
                    switch (id)
                    {
                        case "ojitos": Ver.Si(v.Tiene("marcada") == (gana || medias) && a.Tiene("marcada") == (p == 0), que); break; case "pata_de_fibra": Ver.Si(gana ? a.Fuerza("rapido", 1f) == 1.5f : medias ? a.Fuerza("rapido", 1f) == 1.25f : !a.Tiene("rapido"), que + " " + a.Fuerza("rapido", 1f)); break;
                        case "cachitos": Ver.Si(gana ? a.Tiene("invisible") : medias || !a.Tiene("invisible"), que); break; case "ram_europea": Ver.Si(gana ? a.Recarga == 0f && a.Tiene("ram") : medias ? a.Tiene("ram") : a.Recarga > 30f, que + " " + a.Recarga); if (gana) { a.Recarga = 40f; Correr(s, 0.1f); Ver.Cerca(a.Recarga, 20f, 0.5f, "la próxima recarga a la mitad"); } break;
                    }
                    Suelto(s, m, 0, que);
                }
            ModuloEncuentros n; Sala r = Calle("abdo beals", out n); EncMods q = (EncMods)Poner(r, n, "mods_mcdo", 0, 1); Monito y = r.MonitoDe(0), z = r.MonitoDe(1); Lucas(y, 2); q.PonerMod(0, "ram_europea"); q.PonerMod(1, "ram_europea"); q.PonerMod(2, "ram_europea"); Usar(r, 0, "mod"); Ver.Si(y.Plata == 2 && y.Mini == "", "sin plata no hay key"); Lucas(y, 9); Usar(r, 0, "mod"); int pagado = 9 - y.Plata; Ver.Si(pagado == 6, "cobra 6: " + pagado); r.Danar(y, Enemiga(r, y.Pos.XZ), 3f, "x"); Correr(r, 0.2f); Ver.Si(y.Plata == 9, "si lo interrumpen, devuelve"); foreach (Npc e in r.Npcs) if (e.Ficha.Id == "vieja_en_bata") e.Borrar = true;
            r.Mandar(y, new V2(5, 252)); Correr(r, 2f); Usar(r, 1, "donuts"); Ver.Si(z.Botadas == 1 && Tecla(r, "mod", y) == null, "a Beals lo pillan siempre y quedan baneados"); Suelto(r, n, 1, "el portazo"); Suelto(r, n, 0, "mods");
            // late compa: trae de vuelta a un noqueado
            Sala u = Calle("abdo risv", out n); r = u; q = (EncMods)Poner(u, n, "mods_mcdo", 0); Monito c = u.MonitoDe(1); u.Matar(c, null, "x"); Correr(u, 2.2f); Ver.Si(q.ModDe(0) == "late_compa", "aparece late compa si cayó alguien: " + q.ModDe(0)); Lucas(u.MonitoDe(0), 9); Interactuable late = Tecla(u, "mod", u.MonitoDe(0)); late.Hacer(u.MonitoDe(0)); Jugar(u, n, 0, 100); Ver.Si(c.EnPie && c.Jugador == 1 && c.Vida > 30f, "volvió el compa"); Suelto(u, n, 1, "late compa");
        }
        [Prueba] static void Banquita()
        {
            ModuloEncuentros m; foreach (int p in new[] { 100, 50, 0 })
            {
                Sala s = Calle("pepo", out m); Poner(s, m, "banquita", 0); Monito a = s.MonitoDe(0); a.Curadera = 60f; a.Vida = 40f; a.Recarga = 20f; Usar(s, 0, "banquita"); Correr(s, 0.1f); Ver.Si(a.Mov.Estado == Estado.Sentado && a.Mini == "banquita", "sentado y jugando: " + a.Mov.Estado + " " + a.Mini); V3 antes = a.Pos; float hora = s.Run.Hora; Jugar(s, m, 0, p); if (p == 100) Ver.Si(a.Vida > 75f && a.Recarga == 0f && a.Curadera < 40f, "despierto: " + a.Vida); if (p == 50) Ver.Si(a.Vida > 55f && a.Vida < 70f, "a medias " + a.Vida);
                if (p == 0) { Ver.Si(a.Mov.Estado == Estado.Sentado, "duerme"); Correr(s, 3.3f); Ver.Si(V3.Dist(a.Pos, antes) > 50f && s.Run.Hora > hora + 0.19f, "skip cutscene: " + V3.Dist(a.Pos, antes) + " m"); } Suelto(s, m, 0, "banquita " + p); s.Mandar(a, new V2(0, 240)); Correr(s, 0.2f); Ver.Si(Tecla(s, "banquita", a) == null, "una vez por persona");
            }
            Sala t = Calle("pepo abdo", out m); Poner(t, m, "banquita", 0, 1); Usar(t, 0, "banquita"); Jugar(t, m, 0, 0); Usar(t, 1, "despertar"); Monito d = t.MonitoDe(0); Ver.Si(d.Mov.Estado == Estado.DePie && V2.Dist(d.Pos.XZ, new V2(0, 240)) < 8f, "un amigo lo despierta y no se va a ninguna parte"); Suelto(t, m, 0, "despertado");
            Sala u = Calle("pepo", out m); Encuentro e = Poner(u, m, "banquita", 0); Usar(u, 0, "banquita"); Correr(u, 1f); e.Cerrar(); Suelto(u, m, 0, "se cierra a la mitad"); int cerca = 0, lejos = 0; for (int k = 0; k < 40; k++) { u = Calle("pepo", out m, 300 + k); Poner(u, m, "banquita", 0); V2 casa = u.Mundo.BuscarCasa("Pepo").Reja; float x = V2.Dist(new V2(0, 240), casa); Usar(u, 0, "banquita"); Jugar(u, m, 0, 0); Correr(u, 3.3f); float y = V2.Dist(u.MonitoDe(0).Pos.XZ, casa); if (y < x - 40f) cerca++; else if (y > x + 40f) lejos++; } Ver.Si(cerca > 8 && lejos > 1 && cerca > lejos, "a veces acerca (" + cerca + ") y a veces aleja (" + lejos + ")");
        }
        [Prueba] static void After()
        {
            ModuloEncuentros m; Sala s = Calle("abdo risv", out m); foreach (Monito k in s.Monitos) if (k.Jugador < 0) s.Matar(k, null, "x"); EncAfter e = (EncAfter)m.Forzar("after", new V2(0, 240)); Ver.Si(e.ElegirLugar() && e.Casa >= 0, "elige una casa ajena"); foreach (Monito q in s.Monitos) Ver.Si(!string.Equals(s.Mundo.Casas[e.Casa].Apodo, q.Ficha.Id, StringComparison.OrdinalIgnoreCase), "su dueño no vino"); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); s.Mandar(a, e.Entrada + new V2(0, 1)); s.Mandar(b, e.Entrada); Lucas(a, 3); Correr(s, 0.8f); Ver.Si(e.Paso == Paso.ALaVista && !s.Mundo.RejaAbierta(e.Casa), "cerrada hasta que alguien pague");
            Usar(s, 0, "after"); Ver.Si(a.Plata == 1 && s.Mundo.RejaAbierta(e.Casa) && e.Etapa == "Prendida", "paga y abre: " + a.Plata); Manos(a); Usar(s, 0, "cooler"); Ver.Si(a.TieneItem("chela") && Tecla(s, "cooler", a) == null, "una chela por persona"); float hora = s.Run.Hora; Correr(s, 2f); Ver.Si(s.Run.Hora - hora > Reglas.HorasPorSegundo * 3.8f && a.Tiene("en_after"), "adentro la hora corre al doble");
            Usar(s, 0, "beerpong"); Sesion x = Jugar(s, m, 0, 100); Ver.Si(x.J.Tipo == "beerpong" && ultimoMini[0].A == 4 && (x.Gano ? a.Plata >= 6 : x.Etiqueta == 4), "4 vasos contra " + x.Etiqueta + ": " + a.Plata); Suelto(s, m, 0, "beerpong"); Usar(s, 0, "sillon"); Correr(s, 0.3f); Ver.Si(a.Mov.Estado == Estado.Sentado, "sentado"); Correr(s, 1f); Correr(s, 0.3f, () => s.Entrada(0, E(Boton.Nada, new V2(1, 0)))); Ver.Si(a.Mov.Estado == Estado.DePie, "se para caminando");
            Usar(s, 0, "baile"); Usar(s, 1, "baile"); Correr(s, 4.3f); Ver.Si(a.Mini == "baile" && b.Mini == "baile" && ultimoMini[0].B == ultimoMini[1].B, "bailan los dos con la misma canción"); Correr(s, 26f, () => a.Sueno = b.Sueno = 0f); a.Recarga = b.Recarga = 9f; Responder(s, 0, "baile", 90); Responder(s, 1, "baile", 30); Correr(s, 0.2f); Ver.Si(a.Recarga == 0f && b.Recarga > 5f && a.Mini == "" && b.Mini == "", "gana uno y el otro no");
            Correr(s, 40f, () => { a.Sueno = b.Sueno = 0f; if (e.Etapa != "Pacos") { s.Entrada(0, E()); } else if (a.Mov.Estado == Estado.DePie) Usar(s, 0, "closet"); }); Ver.Si(e.Etapa == "Sigue" && e.Paso == Paso.ALaVista && a.Mov.Estado == Estado.DePie && b.Botadas > 0, "se escondió uno y el otro voló: " + e.Etapa + " " + a.Mov.Estado + " " + b.Botadas); a.Sueno = 60f; Usar(s, 0, "sillon"); Ver.Si(a.Llego && a.Donde == "after", "se queda a dormir en el after: " + a.Donde); Suelto(s, m, 1, "la redada"); s.Mandar(b, new V2(-600, -600)); Correr(s, 32f, () => b.Sueno = 0f); Ver.Si(!s.Mundo.RejaAbierta(e.Casa), "y la reja se cierra cuando no queda nadie");
            // sin nadie escondido: se acaba
            s = Calle("abdo", out m); e = (EncAfter)Poner(s, m, "after", 0); a = s.MonitoDe(0); Ver.Si(Usar(s, 0, "after").Contains("lo que tengas"), "sin plata igual entra"); Usar(s, 0, "beerpong"); Correr(s, 75f, () => { a.Sueno = 0f; }); Ver.Si(a.Mini == "" && e.Etapa == "Pacos", "sin nada abierto llegan a la hora: " + e.Etapa); Correr(s, 9f); Ver.Si(e.Paso == Paso.Cerrado, "se acabó: " + e.Etapa); Suelto(s, m, 0, "after cerrado");
        }
        [Prueba] static void MesaHastaElAfter()
        {
            ModuloEncuentros m; Sala s = Calle("abdo risv", out m); EncMesa e = (EncMesa)Poner(s, m, "mesa", 0, 1); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); Usar(s, 0, "mesa"); Ver.Si(e.Lleva(a), "toma una punta"); Correr(s, 0.5f, () => s.Entrada(0, E(Boton.Nada, new V2(0, 1)))); Ver.Si(a.Fuerza("lento", 1f) == 0.5f, "solo la arrastra a la mitad"); Usar(s, 1, "mesa", true, "otra"); Ver.Si(e.Lleva(b), "y el otro la otra"); s.Mandar(b, a.Pos.XZ + new V2(1.8f, 0)); Correr(s, 0.3f); Ver.Si(a.Fuerza("lento", 1f) == 0.75f && e.Patas == 4, "entre dos, a 75%: " + a.Fuerza("lento", 1f) + " " + e.Patas + " " + V3.Dist(a.Pos, b.Pos) + " " + e.Lleva(a) + e.Lleva(b));
            Correr(s, 2f, () => s.Entrada(1, E(Boton.Nada, new V2(1, 0)))); s.Entrada(1, E()); Ver.Si(e.Patas == 3 && !e.Lleva(a) && !e.Lleva(b), "si se separan se cae y pierde una pata: " + e.Patas); Usar(s, 0, "mesa"); Usar(s, 1, "mesa", true, "otra"); V2 d = e.Destino; for (int i = 0; i < 60 && e.Paso == Paso.ALaVista; i++) { s.Mandar(a, V2.Mezcla(a.Pos.XZ, d, 0.12f)); s.Mandar(b, a.Pos.XZ + new V2(1.8f, 0)); Correr(s, 0.1f); } Ver.Si(e.Paso == Paso.Cerrado && a.Plata + b.Plata >= 7, "la entregan: 4 + 3 patas, " + a.Plata + " y " + b.Plata); Suelto(s, m, 0, "mesa"); Suelto(s, m, 1, "mesa");
            s = Calle("abdo", out m); e = (EncMesa)Poner(s, m, "mesa", 0); a = s.MonitoDe(0); Usar(s, 0, "mesa"); s.Flop(a, new V3(0, 2, 0), 1f); Correr(s, 0.2f); Ver.Si(!e.Lleva(a) && e.Patas == 3, "si lo botan, se cae"); Suelto(s, m, 0, "lo botaron con la mesa"); Usar(s, 0, "mesa"); Usar(s, 0, "soltar_mesa", false); Ver.Si(!e.Lleva(a), "la suelta con E"); Suelto(s, m, 0, "soltó la mesa");
            // con un after esa noche: entrada gratis
            s = Calle("abdo", out m); EncAfter f = (EncAfter)m.Forzar("after", new V2(0, 240)); e = (EncMesa)m.Forzar("mesa", new V2(0, 120)); Ver.Si(e.ElegirLugar(), "se pone cerca del after"); a = s.MonitoDe(0); s.Mandar(a, e.Pos); Correr(s, 1f); Ver.Si(V2.Dist(e.Destino, f.Entrada) < 0.1f, "y va para allá"); Usar(s, 0, "mesa"); s.Mandar(a, f.Entrada); Correr(s, 0.2f); Correr(s, 1f); Ver.Si(Usar(s, 0, "after").Contains("gratis") && f.HayMesa, "entra gratis y hay mesa");
        }
        [Prueba] static void Cobs()
        {
            ModuloEncuentros m; foreach (int p in new[] { 100, 45, 0 })
            {
                Sala s = Calle("abdo risv", out m); EncCobs e = (EncCobs)Poner(s, m, "cobs", 0, 1); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); Lucas(a, 5); Lucas(b, 5); a.Vida = b.Vida = 60f; Usar(s, 0, "scrum"); Usar(s, 1, "scrum"); Sesion x = Abierta(s, m, 0); Ver.Si(x != null && b.Mini == "scrum" && x.J.Dato == "1.25;del_cobs", "los dos empujan: " + (x != null ? x.J.Dato : "")); Correr(s, 9f); Responder(s, 0, "scrum", p); Responder(s, 1, "scrum", p); Correr(s, 0.2f); Ver.Si(ultimoFin[0].N == (p == 100 ? 1f : p == 45 ? 0.5f : 0f), "resultado del grupo " + ultimoFin[0].N);
                if (p == 100) { Ver.Si(a.Plata + b.Plata >= 17, "6 más 1 por el otro: " + (a.Plata + b.Plata)); Npc v = Enemiga(s, a.Pos.XZ + new V2(4, 0)); Correr(s, 1f); Ver.Si(v.Tiene("aturdido") || v.Mov.Estado == Estado.Flop, "la escolta bota a la enemiga"); Correr(s, 46f, () => a.Sueno = b.Sueno = 0f); Ver.Si(e.Paso == Paso.Cerrado, "y a los 45 s se van"); } else if (p == 0) Ver.Si(a.Plata == 3 && a.Vida < 60f, "2 lucas para el asado: " + a.Plata); Suelto(s, m, 0, "scrum " + p); Suelto(s, m, 1, "scrum " + p);
            }
            foreach (int p in new[] { 100, 60, 0 }) { Sala s = Calle("abdo", out m); Encuentro e = Poner(s, m, "cobs", 0); Monito a = s.MonitoDe(0); Lucas(a, 5); a.Curadera = 20f; Usar(s, 0, "fondo_blanco"); Sesion x = Jugar(s, m, 0, p, 11f); Ver.Si(a.Tragos == 1 && (p != 100 || a.Tiene("pila_infinita") && a.Plata >= 9), "se toma la jarra " + a.Plata); Correr(s, 0.3f); Ver.Si(e.Paso == Paso.Cerrado, "y se van"); Suelto(s, m, 0, "fondo blanco " + p); }
            { Sala s = Calle("abdo", out m); EncCobs e = (EncCobs)Poner(s, m, "cobs", 0); Monito a = s.MonitoDe(0); bool volo = false; Correr(s, 40f, () => { a.Sueno = 0f; volo |= a.Mov.Estado == Estado.Flop; }); Ver.Si(volo && e.Paso == Paso.Cerrado, "si los ignora, dos embestidas y se aburren: " + e.Paso + " " + e.Etapa); Suelto(s, m, 0, "embestida"); }
            { Sala s = Calle("abdo", out m); Encuentro e = Poner(s, m, "cobs", 0); Monito a = s.MonitoDe(0); Usar(s, 0, "scrum"); Correr(s, 0.5f); s.Mandar(a, new V2(80, 240)); Correr(s, 6f); Ver.Si(a.Mini == "", "si se va en la junta no se abre nada"); Suelto(s, m, 0, "se fue"); int fun = 0; for (int k = 0; k < 40; k++) { s = Calle("abdo", out m, 50 + k); e = Poner(s, m, "cobs", 0); Npc f = s.Npcs.Find(n => n.Ficha.Id == "funado_cobs"); if (f == null) continue; fun++; if (fun > 1) continue; a = s.MonitoDe(0); s.Mandar(f, a.Pos.XZ + new V2(0, 2)); Correr(s, 1f); Ver.Si(e.Paso == Paso.Cerrado, "llega el Funado y se cambian de vereda"); } Ver.Si(fun > 5 && fun < 25, "35% trae al Funado: " + fun); }
        }
        [Prueba] static void VagoYMano()
        {
            ModuloEncuentros m; Sala s = Calle("abdo", out m); Poner(s, m, "vago_esquina", 0); m.Forzar("himno", new V2(-200, 300)); Monito a = s.MonitoDe(0); Lucas(a, 5); int mota = 0; for (int i = 0; i < 3; i++) { Manos(a); a.Items[1] = null; a.Cantidad[1] = 0; Usar(s, 0, "vago_compra"); if (a.TieneItem("mota")) mota++; else Ver.Si(a.TieneItem("oregano"), "mota u orégano"); } Ver.Si(a.Plata == 2 && Tecla(s, "vago_compra", a) == null, "tres por run"); bool dato = false; Interactuable c = Tecla(s, "vago_cuento", a); c.Hacer(a); foreach (Evento e in s.Eventos) dato |= e.Tipo == TipoEvento.Telefono; Ver.Si(dato, "manda el dato al celular"); Manos(a); s.Dar(a, "completo"); a.Casilla = 3; Tecla(s, "vago_convida", a).Hacer(a); Ver.Si(a.Plata == 5 && !a.TieneItem("completo"), "presta 3 lucas: " + a.Plata); Suelto(s, m, 0, "vago");
            foreach (int p in new[] { 100, 40, 0 })
            {
                s = Calle("abdo", out m, 9); s.Run.Caidos.Add("tuto|x"); foreach (Monito q in s.Monitos.ToArray()) if (q.Ficha.Id == "tuto" || q.Jugador < 0 && s.Monitos.Count > 5) s.Monitos.Remove(q); EncMano e = (EncMano)Poner(s, m, "mano", 0); a = s.MonitoDe(0); Ver.Si(e.Tuto != null && !s.Run.Caidos.Contains("tuto|x"), "Tuto estaba acá"); Manos(a); Lucas(a, 9); Usar(s, 0, "mano"); Monito t = e.Tuto; Sesion x = Jugar(s, m, 0, p); int n = 0; for (int i = 0; i < 4; i++) if (a.Items[i] == "mota") n += a.Cantidad[i]; Ver.Si(a.Plata == 5 && n == (p == 100 ? 2 : p == 40 ? 1 : 0), "mota: " + n + " con " + p); Correr(s, 1f); Ver.Si(!t.Tiene("quieto"), "Tuto se suma al grupo"); Correr(s, 13f); Suelto(s, m, 0, "mano " + p);
            }
        }
        [Prueba] static void Alcotest()
        {
            ModuloEncuentros m; foreach (int p in new[] { 100, 40, 0 }) foreach (bool plata in new[] { true, false })
                {
                    Sala s = Calle("abdo", out m); Encuentro e = m.Forzar("alcotest", new V2(0, 240)); Monito a = s.MonitoDe(0); a.Curadera = 20f; if (plata) Lucas(a, 6); s.Mandar(a, new V2(0, 246)); Manos(a); Correr(s, 1f); int patrulla = 0; s.AlAviso += (c, q, t) => { if (c == "patrulla") patrulla++; }; Usar(s, 0, "alcotest"); Sesion x = Jugar(s, m, 0, p); Ver.Si(x.J.Dato == "10;3;pacos;1", x.J.Dato); if (p == 100) Ver.Si(a.Tiene("pase") && a.TieneItem("agua"), "pase y agua"); if (p == 40) Ver.Si(a.Tiene("pase"), "pase para él"); if (p == 0) Ver.Si(plata ? a.Plata == 2 && patrulla == 0 : patrulla == 1 && a.Tiene("quieto"), "parte: " + a.Plata + " " + patrulla); Suelto(s, m, 0, "alcotest " + p);
                }
            { Sala s = Calle("abdo", out m); m.Forzar("alcotest", new V2(0, 240)); Monito a = s.MonitoDe(0); a.Curadera = 60f; s.Mandar(a, new V2(0, 246)); Sesion x = Abierta(s, m, 0); Ver.Si(x != null, "al que va con cara de curado lo eligen ellos"); s.Dar(a, "mota"); Jugar(s, m, 0, 0); Ver.Si(a.Llego && a.Donde == "preso", "con mota y chueco: en cana, " + a.Donde); }
            { Sala s = Calle("abdo", out m); m.Forzar("alcotest", new V2(0, 240)); Monito a = s.MonitoDe(0); a.Curadera = 60f; s.Mandar(a, new V2(3.6f, 243.6f)); Encuentro e = m.Buscar("alcotest"); Correr(s, 0.1f); V2 cono = new V2(0, 0); Correr(s, 0.6f, () => s.Entrada(0, E(Boton.Agachar))); foreach (Objeto o in e.Objetos) if (o.Extra == (byte)Utileria.Cono) cono = o.Pos.XZ; s.Mandar(a, cono); Correr(s, 4f, () => s.Entrada(0, E(Boton.Agachar))); Ver.Si(a.Mini == "" && a.Tiene("pase"), "agachado al lado de un cono no lo ven"); }
            { Sala s = Calle("abdo", out m); Monito a = s.MonitoDe(0); string lista = null; s.AlAviso += (c, q, t) => { if (c == "prueba_lista") lista = t; }; s.Aviso("prueba_paco", a); Correr(s, 0.1f); Ver.Si(a.Mini == "derecho", "cualquier paco puede pedir la prueba"); Jugar(s, m, 0, 100); Ver.Si(lista == "1", "y recibe el resultado: " + lista); Suelto(s, m, 0, "prueba de paco"); }
        }
        [Prueba] static void Timbre()
        {
            ModuloEncuentros m; foreach (int p in new[] { 100, 60, 0 }) foreach (bool ayuda in new[] { false, true })
                {
                    Sala s = Calle("abdo risv", out m); foreach (Monito k in s.Monitos) if (k.Jugador < 0) s.Matar(k, null, "x"); EncTimbre e = (EncTimbre)m.Forzar("timbre", new V2(0, 240)); Ver.Si(e.ElegirLugar() && e.Casa >= 0, "elige casa"); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); s.Mandar(a, e.Pos); s.Mandar(b, e.Pos + new V2(1, 1)); a.Vida = b.Vida = 50f; Manos(a); a.Items[2] = "celular:abdo"; a.Cantidad[2] = 1; a.Bateria = 60f; Correr(s, 0.7f); V2 antes = a.Pos.XZ;
                    Ver.Si(Usar(s, 0, "timbre").StartsWith("Llamar"), "llama"); if (ayuda) Ver.Si(Usar(s, 1, "timbre") == "Sujetarle el brazo", "lo sujetan"); Sesion x = Jugar(s, m, 0, p); Ver.Si(x.J.Dato.Split(';')[1] == (ayuda ? "1" : "0"), x.J.Dato); if (p == 100) { Ver.Si(a.Mov.Estado == Estado.Adentro && b.Mov.Estado == Estado.Adentro && a.TieneItem("agua"), "pasan los dos y le regalan algo: " + a.Mov.Estado + " " + b.Mov.Estado + " " + string.Join(",", a.Items)); Correr(s, 8.5f); Ver.Si(V2.Dist(a.Pos.XZ, antes) > 45f && a.Vida > 70f, "salen por atrás: " + V2.Dist(a.Pos.XZ, antes)); } if (p == 0) Ver.Si(s.Npcs.Exists(n => n.Ficha.Id == "vieja_en_bata" || n.Ficha.Id == "quiltro"), "sale alguien"); Correr(s, 0.5f); Ver.Si(e.Paso == Paso.Cerrado, "queda cerrada"); foreach (Npc n in s.Npcs) n.Borrar = true; Suelto(s, m, 0, "timbre " + p); Suelto(s, m, 1, "timbre " + p);
                }
            { Sala s = Calle("abdo", out m); Poner(s, m, "timbre", 0); Monito a = s.MonitoDe(0); a.Bateria = 0f; Ver.Si(Usar(s, 0, "timbre").StartsWith("Tocar"), "sin batería solo queda tocar"); Correr(s, 9f); Suelto(s, m, 0, "sin batería"); }
        }
        [Prueba] static void Erminio()
        {
            ModuloEncuentros m; foreach (int p in new[] { 100, 75, 50, 0 })
            {
                Sala s = Calle("pablo risv", out m); foreach (Monito k in s.Monitos) if (k.Jugador < 0) s.Matar(k, null, "x"); EncErminio e = (EncErminio)Poner(s, m, "erminio", 0, 1); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); Lucas(b, 2); Usar(s, 1, "propina"); Usar(s, 0, "erminio"); Usar(s, 1, "erminio"); Correr(s, 4.2f); Ver.Si(a.Mov.Estado == Estado.EnAuto && b.Mov.Estado == Estado.EnAuto && a.Mini == "preguntas", "van arriba los dos: " + a.Mov.Estado); V2 antes = a.Pos.XZ; Correr(s, 15f); Responder(s, 0, "preguntas", p); Responder(s, 1, "preguntas", p); Correr(s, 0.3f); Ver.Si(a.Mini == "" && ultimoFin[0].N == (p >= 75 ? 1f : p == 50 ? 0.5f : 0f), "resultado " + ultimoFin[0].N); Correr(s, 40f, () => a.Sueno = b.Sueno = 0f); float d = V2.Dist(a.Pos.XZ, antes), lento = 3.5f * 15f; Ver.Si(p == 0 ? d < lento + 25f : d > 60f, p + ": viaja " + d); Ver.Si(e.Arriba.Count == 0, "se bajaron"); Suelto(s, m, 0, "erminio " + p); Suelto(s, m, 1, "erminio " + p);
            }
            { Sala s = Calle("pablo risv abdo lillo pepo", out m); Poner(s, m, "erminio", 0, 1, 2, 3, 4); for (int i = 0; i < 4; i++) { s.MonitoDe(i).Sueno = 0f; Interactuable k = Tecla(s, "erminio"); s.Mandar(s.MonitoDe(i), k.Pos.XZ); k.Hacer(s.MonitoDe(i)); } s.Mandar(s.MonitoDe(4), Tecla(s, "erminio").Pos.XZ); Correr(s, 0.1f); Ver.Si(s.MonitoDe(4).Mov.Estado == Estado.DePie && s.MonitoDe(3).Mov.Estado == Estado.EnAuto, "caben cuatro: el quinto queda abajo"); Encuentro e = m.Buscar("erminio"); e.Cerrar(); for (int i = 0; i < 5; i++) Suelto(s, m, i, "se cierra con " + i + " arriba"); }
            { Sala s = Calle("pablo", out m); Poner(s, m, "erminio", 0); Usar(s, 0, "erminio"); Correr(s, 5f); s.Salir(0); Correr(s, 20f); foreach (Monito k in s.Monitos) Ver.Si(k.Mov.Estado != Estado.EnAuto && k.Mini == "", "si se desconecta no queda nadie arriba"); }
        }
        [Prueba] static void Karting()
        {
            ModuloEncuentros m; for (int k = 0; k < 6; k++)
            {
                Sala s = Calle("abdo risv", out m, 20 + k); EncKarting e = (EncKarting)Poner(s, m, "karting", 0, 1); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); Usar(s, 0, "karting"); Usar(s, 1, "carrito"); Ver.Si(b.Mov.Estado == Estado.Sentado, "va sentado"); Correr(s, 8.5f); Ver.Si(e.Etapa == "Carrera", "partió: " + e.Etapa); int c = 0; ushort q = 0; bool volcado = false;
                Correr(s, 62f, () => { a.Sueno = b.Sueno = 0f; a.Curadera = 0f; if (V2.Dist(a.Pos.XZ, e.Conos[c % 5]) < 3.5f) c++; V2 d = (e.Conos[c % 5] - a.Pos.XZ).Normal; Entrada x = E(Boton.Correr, d); x.Seq = q++; s.Entrada(0, x); s.Entrada(1, E(Boton.Nada, d)); volcado |= a.Mov.Estado == Estado.Flop; }); Ver.Si(e.Paso == Paso.Cerrado, "terminó: " + e.Etapa + " van " + c); Ver.Si(c >= 9 || volcado, "dio las vueltas: " + c); foreach (Objeto o in s.Objetos) if (o.Tipo == TipoObjeto.Carrito && o.Queda < 0f) Ver.Si(o.Borrar, "no queda carrito suelto"); s.Entrada(0, E()); Suelto(s, m, 0, "karting"); Suelto(s, m, 1, "karting copiloto");
            }
            { Sala s = Calle("abdo", out m); EncKarting e = (EncKarting)Poner(s, m, "karting", 0); Usar(s, 0, "karting"); Correr(s, 9f); s.Mandar(s.MonitoDe(0), new V2(300, 240)); Correr(s, 3f); Ver.Si(!s.MonitoDe(0).Tiene("sin_frenos"), "si se arranca de la pista queda fuera"); Suelto(s, m, 0, "abandonó"); }
        }
        [Prueba] static void Himno()
        {
            ModuloEncuentros m; Sala s = Calle("abdo risv pepo", out m); EncHimno e = (EncHimno)Poner(s, m, "himno", 0, 1, 2); Monito a = s.MonitoDe(0), b = s.MonitoDe(1), c = s.MonitoDe(2); Npc v = Enemiga(s, new V2(8, 240)); Correr(s, 0.5f); Ver.Si(e.Suena && v.Tiene("quieto"), "suena y todos tiesos"); float t = 0f; int fa = 0, fb = 0; ushort q = 0;
            while (e.Paso == Paso.ALaVista && t < 60f) { t += 0.1f; q++; V2 baila = new V2(Mate.Sen(t * 3f), Mate.Cos(t * 3f)); s.Entrada(1, E(Boton.Nada, baila)); s.Entrada(0, E()); s.Entrada(2, E(Boton.Nada, t < 1.5f || !e.Suena ? new V2(0, 0) : new V2(0, 0))); Correr(s, 0.1f); fa = Math.Max(fa, e.Faltas(a)); fb = Math.Max(fb, e.Faltas(b)); } Ver.Si(t > 15f && t < 45f, "dura unos 32 s: " + t); Ver.Si(fa == 0 && a.Plata >= 3 && fb >= 2 && b.Plata == 0 && c.Plata >= 3, "quieto cobra y el que baila no: " + fa + "/" + fb + " " + a.Plata + "/" + b.Plata); v.Borrar = true; Suelto(s, m, 0, "himno"); Suelto(s, m, 1, "himno");
            s = Calle("abdo risv", out m); e = (EncHimno)Poner(s, m, "himno", 0, 1); a = s.MonitoDe(0); b = s.MonitoDe(1); s.Mandar(b, a.Pos.XZ + new V2(0, 1)); Correr(s, 0.9f); while (!e.Suena) Correr(s, 0.1f); s.Entrada(0, new Entrada { Botones = Boton.Golpe }); Correr(s, 0.2f); Ver.Si(e.Faltas(a) == 1 && e.Faltas(b) == 0, "empujar con himno: falta del que empuja"); Correr(s, 5f); s.Mandar(a, new V2(0, 400)); s.Mandar(b, new V2(5, 400)); Correr(s, 0.5f); Ver.Si(e.Paso == Paso.Cerrado, "si se van después de la primera vuelta, se acaba: " + e.Paso); Suelto(s, m, 0, "se fue del himno");
        }
        [Prueba] static void Hielo()
        {
            foreach (int caso in new[] { 0, 1, 2, 3 })
            {
                ModuloEncuentros m; Sala s = Calle("abdo risv", out m, 3 + caso); EncHielo e = (EncHielo)Poner(s, m, "hielo", 0, 1); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); Lucas(a, 3); Manos(a); Usar(s, 0, "hielo"); Ver.Si(e.Lleva == a && a.Plata == 1, "la lleva: " + a.Plata); Correr(s, 5f); Ver.Cerca(e.Queda, 100f - 1.1f * 5.1f, 1f, "se derrite"); Ver.Si(Tecla(s, "hielo", a) == null, "con las manos llenas no hace otra cosa");
                if (caso == 0) { s.Mandar(a, e.Previa); Correr(s, 0.2f); Ver.Si(e.Paso == Paso.Cerrado && a.Plata >= 3, "llegó con hielo: " + a.Plata); }
                if (caso == 1) { s.Mandar(b, a.Pos.XZ + new V2(0, 6)); Entrada t = E(Boton.Lanzar); t.Rumbo = 0f; s.Entrada(0, t); Correr(s, 0.1f); s.Entrada(0, E()); Correr(s, 1.2f); Ver.Si(e.Lleva == b, "se la tira al amigo"); s.Mandar(b, e.Previa); Correr(s, 0.2f); Ver.Si(b.Plata >= 2, "y él la entrega"); }
                if (caso == 2) { Correr(s, 100f, () => a.Sueno = b.Sueno = 0f); Ver.Si(e.Lleva == null && a.TieneItem("agua"), "se derritió entera: agua"); Usar(s, 0, "hielo"); Ver.Si(e.Lleva == a, "queda otra bolsa"); s.Flop(a, new V3(0, 2, 0), 1f); Correr(s, 0.2f); Ver.Si(e.Lleva == null, "si lo botan se le cae"); Suelto(s, m, 0, "sin la bolsa"); Usar(s, 0, "tomar_hielo"); Ver.Si(e.Lleva == a, "la recoge"); e.Cerrar(); }
                if (caso == 3) { s.Entrada(0, E(Boton.Botar)); Correr(s, 0.1f); Ver.Si(e.Lleva == null, "la deja en el suelo con G"); s.Entrada(0, E()); }
                Suelto(s, m, 0, "hielo " + caso); Suelto(s, m, 1, "hielo " + caso);
            }
        }
        [Prueba] static void Empanadas()
        {
            ModuloEncuentros m; foreach (int p in new[] { 80, 40, 10 }) { Sala s = Calle("abdo", out m); foreach (Monito k in s.Monitos) if (k.Jugador < 0) s.Matar(k, null, "x"); Encuentro e = Poner(s, m, "empanadas", 0); Monito a = s.MonitoDe(0); Manos(a); Lucas(a, 5); Usar(s, 0, "empanadas"); Sesion x = Jugar(s, m, 0, p, 25f); int c = a.CasillaDe("empanada"), n = c < 0 ? 0 : a.Cantidad[c]; Ver.Si(n == (p == 80 ? 3 : p == 40 ? 2 : 0) && a.Plata == (p == 80 ? 8 : p == 40 ? 5 : 2), p + ": " + n + " empanadas y " + a.Plata + " lucas"); Ver.Si(e.Paso == Paso.Cerrado, "una vez por run"); Suelto(s, m, 0, "empanadas " + p); }
            { Sala s = Calle("abdo beals", out m); Poner(s, m, "empanadas", 0, 1); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); a.Curadera = b.Curadera = 20f; b.Vida = 50f; Usar(s, 0, "empanadas"); Correr(s, 4.5f); Ver.Si(a.Mini == "empanadas" && b.Mini == "" && a != b, "cuida uno"); for (int i = 0; i < 4; i++) { Usar(s, 1, "empanadas"); Correr(s, 1.6f); } Ver.Si(b.Vida > 75f && Tecla(s, "empanadas", b) == null, "Beals roba hasta 4: " + b.Vida); Correr(s, 16f); Responder(s, 0, "empanadas", 100); Correr(s, 0.2f); Ver.Si(ultimoFin[0].N == 1f && !b.TieneItem("x"), "10 - 4 = 6: alcanza justo, " + ultimoFin[0].N + " " + a.Mini + " " + a.Mov.Estado + ultimoFin[0].Txt); }
            { Sala s = Calle("abdo risv", out m); Poner(s, m, "empanadas", 0, 1); Usar(s, 0, "empanadas"); Usar(s, 1, "empanadas"); Correr(s, 26f, () => { s.MonitoDe(0).Sueno = s.MonitoDe(1).Sueno = 0f; }); Responder(s, 0, "empanadas", 10); Responder(s, 1, "empanadas", 90); Correr(s, 0.2f); Ver.Si(ultimoFin[0].N == 1f && ultimoFin[1].N == 1f, "vale el mejor de los dos"); }
        }
        [Prueba] static void Lista()
        {
            ModuloEncuentros m; foreach (int p in new[] { 100, 67, 0 }) { Sala s = Calle("abdo pepo", out m); EncLista e = (EncLista)Poner(s, m, "lista", 0, 1); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); a.Vida = b.Vida = 50f; Manos(a); a.Recarga = 9f; Usar(s, 0, "lista"); s.Mandar(b, a.Pos.XZ + new V2(1, 1)); Sesion x = Jugar(s, m, 0, p, 14f); Ver.Si(x.J.Partes == 3, "tres preguntas"); if (p == 100) Ver.Si(a.Vida > 75f && b.Vida > 75f && a.TieneItem("piscola") && a.Plata >= 3 && a.Recarga == 0f, "pasan todos"); if (p == 67) Ver.Si(a.Vida > 75f && b.Vida < 60f && !a.TieneItem("piscola"), "pasa solo él"); if (p == 0) Ver.Si(a.Botadas == 1, "vuela"); Suelto(s, m, 0, "lista " + p); if (p == 100) { Usar(s, 0, "sillon_vip"); Correr(s, 0.2f); Ver.Si(a.Mov.Estado == Estado.Sentado, "al sillón"); Correr(s, 16f); Suelto(s, m, 0, "sillón VIP"); } }
            { int cuela = 0, pilla = 0; for (int k = 0; k < 24; k++) { Sala s = Calle("abdo", out m, 60 + k); EncLista e = (EncLista)Poner(s, m, "lista", 0); Monito a = s.MonitoDe(0); a.Vida = 50f; V2 lado = e.Sillon + Mate.Dir(e.Rumbo).Derecha * 9f; s.Mandar(a, lado); s.Entrada(0, E()); Correr(s, 0.3f); for (int i = 0; i < 12 * Reglas.Hz && a.Vida < 70f && a.Botadas == 0; i++) { s.Entrada(0, E(Boton.Agachar, (e.Sillon - a.Pos.XZ).Normal)); Correr(s, 0.03f); } if (a.Vida > 70f) cuela++; else if (a.Botadas > 0) pilla++; } Ver.Si(cuela > 3 && pilla > 1, "a veces se cuela (" + cuela + ") y a veces lo pillan (" + pilla + ")"); }
        }
        [Prueba] static void Tarima()
        {
            ModuloEncuentros m; Sala s = Calle("abdo risv", out m); foreach (Monito k in s.Monitos) if (k.Jugador < 0) s.Matar(k, null, "x"); EncTarima e = (EncTarima)Poner(s, m, "tarima", 0, 1); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); Usar(s, 0, "tarima"); V2 c = e.Pos; Correr(s, 6f, () => { V2 d = c - a.Pos.XZ; s.Entrada(0, E(Boton.Nada, d.Largo > 0.15f ? d.Normal : new V2(0, 0))); }); Ver.Si(e.Pozo > 5f, "junta " + e.Pozo); s.Entrada(0, E(Boton.Saltar)); Correr(s, 0.1f); s.Entrada(0, E()); Ver.Si(a.Plata >= 5 && !a.Tiene("pose_t"), "cobra al bajarse: " + a.Plata); Suelto(s, m, 0, "se bajó");
            Usar(s, 1, "tarima"); float t = 0f; Correr(s, 25f, () => { if (!b.Tiene("pose_t")) return; t += Reglas.Dt; V2 d = c - b.Pos.XZ; s.Entrada(1, E(Boton.Nada, d.Largo > 0.15f ? d.Normal : new V2(0, 0))); }); Ver.Si(t > 9f && t < 15f && b.Plata == 0 && b.Botadas == 1, "a los 12 s lo agarra el guardia: " + t + " " + b.Plata); s.Entrada(1, E()); Correr(s, 0.2f); Ver.Si(e.Paso == Paso.Cerrado, "ya subieron todos"); Suelto(s, m, 1, "lo agarraron"); s = Calle("abdo", out m); e = (EncTarima)Poner(s, m, "tarima", 0); a = s.MonitoDe(0); Usar(s, 0, "tarima"); Correr(s, 4f, () => s.Entrada(0, E(Boton.Nada, new V2(1, 0)))); s.Entrada(0, E()); Ver.Si(!a.Tiene("pose_t") && a.Botadas == 1, "si se sale, se cae"); Suelto(s, m, 0, "se cayó");
        }
        [Prueba] static void Furgon()
        {
            ModuloEncuentros m; foreach (bool todos in new[] { true, false }) { Sala s = Calle("pablo risv", out m); EncFurgon e = (EncFurgon)Poner(s, m, "furgon", 0, 1); Monito a = s.MonitoDe(0), b = s.MonitoDe(1); Lucas(a, 2); if (todos) { Usar(s, 1, "falta_uno"); Correr(s, 30f, () => a.Sueno = b.Sueno = 0f); Ver.Si(e.Completo, "llega el que falta"); } Usar(s, 0, "furgon"); Ver.Si(a.Mov.Estado == Estado.EnAuto && a.Plata == 1, "arriba"); Usar(s, 1, "vamonos"); Correr(s, 3.3f); a.Vida = 50f; float hora = s.Run.Hora; Correr(s, 8.5f); Ver.Si(V2.Dist(a.Pos.XZ, e.Destino.Entrada) < 15f && s.Run.Hora > hora + 0.08f, "llega a la bencinera: " + a.Pos); Ver.Si(todos == a.Vida > 60f, "completo devuelve vida"); Suelto(s, m, 0, "furgón"); Suelto(s, m, 1, "se quedó abajo"); }
            { Sala s = Calle("pablo", out m); Encuentro e = Poner(s, m, "furgon", 0); Monito a = s.MonitoDe(0); Lucas(a, 2); Usar(s, 0, "furgon"); Correr(s, 1.5f); Correr(s, 0.3f, () => s.Entrada(0, E(Boton.Nada, new V2(1, 0)))); Ver.Si(a.Mov.Estado == Estado.DePie && a.Plata == 2, "se baja caminando y le devuelven la luca: " + a.Plata); Suelto(s, m, 0, "se bajó"); Correr(s, 50f, () => a.Sueno = 0f); Ver.Si(e.Paso == Paso.Cerrado, "se va igual"); }
        }

        // ---------- carta e items ----------
        [Prueba] static void Carta()
        {
            MundoEncuentros w = new MundoEncuentros(); CartaLugares.Semilla = 9; CartaLugares.Hora = 4.2f; int nuevos = 0; HashSet<string> ids = new HashSet<string>(), seVenden = new HashSet<string>(); foreach (ItemCarta i in CartaLugares.Items) { Ver.Si(ids.Add(i.Id) && i.Nombre != "" && i.Descripcion != "" && i.Icono != "" && i.Usos > 0 && (i.Forma != "") == i.Nuevo, "ficha de " + i.Id); if (i.Nuevo) nuevos++; } Ver.Si(ids.Count == 38 && nuevos == 21, "36 de la carta más 2, 21 nuevos: " + ids.Count + "/" + nuevos);
            foreach (string l in "liquidos botilleria mcdonalds copec_trapenses copec_pronto copec_dehesa la_petro shell_trapenses shell_pie_andino streat wendys burger_king brunapoli uncle_fletch flannerys farmacia jumbo_portal lider pie_andino_mall portal vivo paseo_trapenses tia_completo heladero".Split(' ')) { List<LineaCarta> o = CartaLugares.Ofertas(l, w); Ver.Si(o != null && o.Count >= 2, "vende " + l); foreach (LineaCarta x in o) { Ver.Si(x.Item != null && x.Precio >= 1, l + " " + x.Item.Id); seVenden.Add(x.Item.Id); } }
            foreach (ItemCarta i in CartaLugares.Items) if (i.Id != "piscina_cheddar" && i.Id != "mota" && i.Id != "oregano" && i.Id != "bolsa_llena") Ver.Si(seVenden.Contains(i.Id), "se vende en alguna parte " + i.Id); Ver.Si(CartaLugares.Ofertas("xx", w) == null && CartaLugares.Ofertas("teclados", w).Count == 0, "desconocido = null, cerrado = vacía");
            CartaLugares.Hora = 4.96f; Ver.Si(CartaLugares.Ofertas("burger_king", w).Find(x => x.Item.Id == "combo_499").Precio == 0, "gratis entre 4:57 y las 5"); CartaLugares.Hora = 5.01f; Ver.Si(CartaLugares.Ofertas("burger_king", w).Count == 0, "a las 5 cierra"); HashSet<int> p = new HashSet<int>(); for (int k = 0; k < 300; k++) { float h = 4.12f + k * 0.0096f; int a = CartaLugares.PrecioAceite(k / 7, h, k % 40); p.Add(a); Ver.Si(a >= 2 && a <= 8 && a == CartaLugares.PrecioAceite(k / 7, h, k % 40), "aceite entre 2 y 8, siempre igual: " + a); } Ver.Si(p.Count >= 6, "la pizarra se mueve"); CartaLugares.Hora = Reglas.HoraInicio;
        }
        /// <summary>Lo pone en la mano derecha y lo usa.</summary>
        static void Comerse(Sala s, int slot, string item, int cuantos = 1) { Monito m = s.MonitoDe(slot); if (m.Items[3] != item) { m.Items[3] = item; m.Cantidad[3] = cuantos; } Correr(s, 0.07f, () => s.Entrada(slot, E())); s.Entrada(slot, E(Boton.Item)); Correr(s, 0.1f); s.Entrada(slot, E()); Correr(s, 0.07f); }
        [Prueba] static void CadaItemHaceLoSuyo()
        {
            ModuloEncuentros m; Sala s = Calle("abdo tfer valde", out m, 11); Monito a = s.MonitoDe(0), b = s.MonitoDe(1), v = s.MonitoDe(2); V2 c = new V2(-300, -300); Action limpio = () => { s.Mandar(a, c); s.Mandar(b, c + new V2(0, 60)); s.Mandar(v, c + new V2(0, 90)); foreach (Monito x in new[] { a, b, v }) { x.Efectos.Clear(); x.Vida = 20f; x.Curadera = 40f; x.Sueno = 0f; x.Mov.Pila = 20f; Manos(x); x.Items[0] = "billetera:x"; x.Cantidad[0] = 1; x.Items[1] = null; x.Cantidad[1] = 0; } foreach (Npc n in s.Npcs) n.Borrar = true; Correr(s, 0.1f); }; Action juntos = () => s.Mandar(b, a.Pos.XZ + new V2(0, 1.5f)); Func<Monito, string, int> tiene = (x, i) => { int k = x.CasillaDe(i); return k < 0 ? 0 : x.Cantidad[k]; };
            limpio(); Comerse(s, 0, "vasito_cheddar"); Ver.Cerca(a.Fuerza("bajon", 1f), 1.4f, 0.01f, "vasito"); Comerse(s, 0, "empanada"); Ver.Cerca(a.Vida, 48f, 1f, "empanada con vasito: 20 x 1.4"); Ver.Si(!a.Tiene("bajon") && a.Items[3] == null, "el vasito dura una comida"); Comerse(s, 0, "empanada"); Ver.Cerca(a.Vida, 68f, 1f, "empanada sola");
            limpio(); int[] ju = new int[3]; for (int i = 0; i < 60; i++) { limpio(); Comerse(s, 0, "cajita_feliz"); for (int k = 0; k < 3; k++) if (a.TieneItem(new[] { "bocina", "linterna_buena", "cono" }[k])) ju[k]++; } Ver.Si(ju[0] + ju[1] + ju[2] == 60 && ju[0] > 10 && ju[1] > 8 && ju[2] > 8, "cajita con juguete: " + string.Join(",", ju));
            limpio(); Comerse(s, 0, "siete_carnes"); Ver.Si(a.Vida > 98f && a.Fuerza("lento", 1f) == 0.7f, "siete carnes solo: " + a.Vida); limpio(); juntos(); Comerse(s, 0, "siete_carnes"); Ver.Cerca(a.Vida, 50f, 1f, "siete carnes con amigos"); Ver.Cerca(b.Vida, 50f, 1f, "y al amigo");
            limpio(); Comerse(s, 0, "balde_champions", 8); Ver.Cerca(a.Vida, 24f, 1f, "balde solo"); Ver.Si(tiene(a, "balde_champions") == 7, "le quedan 7"); s.Mandar(b, a.Pos.XZ + new V2(0, 6)); Comerse(s, 0, "balde_champions"); Ver.Cerca(a.Vida, 32f, 1f, "acompañado"); for (int i = 0; i < 6; i++) Comerse(s, 0, "balde_champions"); Ver.Si(a.TieneItem("cono") && !a.TieneItem("balde_champions"), "y queda de casco");
            limpio(); Comerse(s, 0, "picante"); Ver.Si(a.Fuerza("rapido", 1f) == 1.3f, "picante corre"); Npc e = Enemiga(s, a.Pos.XZ + new V2(2, 0)); Correr(s, 0.4f); Ver.Si(e.Tiene("aturdido"), "y ahuyenta"); e.Borrar = true; Correr(s, 12.5f); Ver.Cerca(a.Vida, 25f, 1.5f, "sin tomar nada: -10"); limpio(); Comerse(s, 0, "picante"); s.Tomar(a, 5f, "chela"); Correr(s, 12.5f); Ver.Cerca(a.Vida, 35f, 1.5f, "tomó algo: no pasa nada"); limpio(); Comerse(s, 0, "picante"); Comerse(s, 0, "agua"); Correr(s, 12.5f); Ver.Cerca(a.Vida, 35f, 1.5f, "el agua también sirve");
            limpio(); Comerse(s, 0, "combo_499"); Ver.Si(a.Vida > 54f && a.Mov.Pila >= 38f, "combo"); limpio(); Comerse(s, 0, "pizza", 4); Ver.Si(tiene(a, "pizza") == 3 && a.Vida >= 23.5f && a.Curadera < 33f, "pizza " + a.Vida); limpio(); HashSet<string> mg = new HashSet<string>(); for (int i = 0; i < 80; i++) { limpio(); Comerse(s, 0, "miguelayo"); mg.Add(a.Plata == 9 ? "oro" : a.Vida > 65f ? "bueno" : a.Tiene("marcada") ? "mayo" : a.Vida > 43f && a.Vida < 47f ? "burga" : "nada"); } Ver.Si(mg.Count == 4 && !mg.Contains("nada"), "miguelayo: " + string.Join(",", mg));
            limpio(); juntos(); Comerse(s, 0, "torta", 4); Ver.Si(b.Vida > 31f && a.Vida > 31f && tiene(a, "torta") == 3, "torta para todos"); s.Mandar(v, a.Pos.XZ + new V2(1, 0)); Comerse(s, 0, "torta"); Ver.Si(tiene(a, "torta") == 1, "con Valde cada corte gasta dos: " + tiene(a, "torta")); limpio(); Comerse(s, 0, "trencito"); Correr(s, 8f); Ver.Cerca(a.Vida, 32f, 1.5f, "trencito cura 12 de a poco");
            limpio(); int bueno = 0; for (int i = 0; i < 40; i++) { limpio(); Comerse(s, 0, "tequila"); if (a.Curadera < 55f && a.Vida > 33f) bueno++; else Ver.Si(a.Curadera > 65f, "tequila tequila: " + a.Curadera); } Ver.Si(bueno > 10 && bueno < 30, "mitad y mitad: " + bueno); limpio(); Comerse(s, 0, "pipeno", 4); Ver.Si(tiene(a, "pipeno") == 3 && a.Curadera > 53f, "pipeño"); e = Enemiga(s, a.Pos.XZ + new V2(3, 0)); a.Items[2] = "helado"; a.Cantidad[2] = 1; Comerse(s, 0, "pipeno"); Ver.Si(e.Mov.Estado == Estado.Flop && !a.TieneItem("helado") && a.Curadera > 85f, "terremoto");
            limpio(); Comerse(s, 0, "fanta", 3); Ver.Si(a.Mov.Pila > 58f && tiene(a, "fanta") == 2, "fanta"); a.Items[2] = "chela"; a.Cantidad[2] = 1; Comerse(s, 0, "fanta"); Ver.Si(!a.TieneItem("chela") && a.Vida > 34f && a.Tragos > 0, "fanschop"); limpio(); Comerse(s, 0, "chicles", 4); Ver.Si(a.Tiene("aliento") && tiene(a, "chicles") == 3, "chicles"); limpio(); Npc mina = s.CrearNpc("la_que_jotea", a.Pos.XZ + new V2(2, 0)); Comerse(s, 0, "perfume", 3); Ver.Si(mina.Tiene("encantada") && a.Tiene("aliento"), "perfume");
            limpio(); Comerse(s, 0, "bolsa_waja"); Ver.Si(a.TieneItem("bolsa_waja"), "la bolsa se usa sola"); s.IrseDeWaja(a); Correr(s, 0.1f); Ver.Si(a.Mov.Estado == Estado.DePie && a.TieneItem("bolsa_llena") && !a.TieneItem("bolsa_waja") && !s.Objetos.Exists(o => o.Tipo == TipoObjeto.Vomito && !o.Borrar && o.Dueno == a.Id), "waja sin caerse ni charco: " + a.Mov.Estado); e = Enemiga(s, a.Pos.XZ + new V2(0, 9)); s.Entrada(0, E(Boton.Lanzar)); Correr(s, 0.1f); s.Entrada(0, E()); Correr(s, 1f); Ver.Si(!a.TieneItem("bolsa_llena") && e.Pos.Z > a.Pos.Z + 9f || e.Tiene("encantada"), "la bolsa llena espanta");
            limpio(); Comerse(s, 0, "velas", 3); Ver.Si(s.Objetos.Exists(o => o.Tipo == TipoObjeto.Vela && o.Radio == 4f) && tiene(a, "velas") == 2, "vela"); limpio(); Comerse(s, 0, "mota"); Ver.Si(a.Tiene("volado") && a.Fuerza("bajon", 1f) == 1.6f && !a.Tiene("palida"), "volado"); Comerse(s, 0, "empanada"); Ver.Cerca(a.Vida, 52f, 1f, "volado, la comida cura 60% más"); Ver.Si(a.Tiene("bajon"), "y sigue con hambre"); limpio(); a.Curadera = 80f; Comerse(s, 0, "mota"); Ver.Si(a.Tiene("palida"), "la pálida"); limpio(); Comerse(s, 0, "oregano"); Comerse(s, 0, "empanada"); Ver.Cerca(a.Vida, 48f, 1f, "orégano: +8 a la próxima");
            limpio(); juntos(); Comerse(s, 0, "piscina_cheddar"); Ver.Si(a.Vida > 44f && b.Vida > 44f, "untan todos"); limpio(); Npc q = s.CrearNpc("quiltro", a.Pos.XZ + new V2(0, 6)); a.Items[3] = "empanada"; a.Cantidad[3] = 1; s.Entrada(0, E(Boton.Lanzar)); Correr(s, 0.1f); s.Entrada(0, E()); Correr(s, 1f); s.Mandar(a, a.Pos.XZ + new V2(15, 0)); Correr(s, 4f); Ver.Si(V3.Dist(q.Pos, a.Pos) < 5f && q.Dueno == a.Id, "el quiltro lo sigue: " + V3.Dist(q.Pos, a.Pos));
        }
        /// <summary>El que anda dentro de un local (bajo tierra, mismo x/z) no cuenta para lo que pasa en la calle; y la casa del after se avisa una vez.</summary>
        [Prueba] static void LosDeAdentroNoCuentan()
        {
            ModuloEncuentros m; Sala s = Calle("abdo", out m); Encuentro e = m.Forzar("cobs", new V2(0, 240)); Monito a = s.MonitoDe(0); a.Mov.Estado = Estado.Adentro; a.Poner(new V3(0, -60f, 244)); Correr(s, 2f, () => { a.Sueno = 0f; a.Mov.Pos = a.Pos = new V3(0, -60f, 244); }); Ver.Si(e.Paso == Paso.Guardado && !m.Libre(a), "abajo no lo ve nadie"); a.Mov.Estado = Estado.DePie; s.Mandar(a, new V2(0, 246)); Correr(s, 1f); Ver.Si(e.Paso == Paso.ALaVista, "arriba sí");
            string casa = null; int veces = 0; s = new Sala(new MundoEncuentros(), Fichas(), 3); m = new ModuloEncuentros(); s.Con(m); s.AlAviso += (c, q, t) => { if (c == "after_en") { casa = t; veces++; } }; s.Entrar("J0"); s.Empezar(3); while (s.Fase == Fase.Intro) s.Avanzar(); Correr(s, 3f); EncAfter f = m.Buscar("after") as EncAfter; Ver.Si(f != null && (f.Casa < 0 || veces == 1 && casa == f.Casa.ToString()), "avisa dónde es el after: " + casa);
        }
        [Prueba] static void PiscinaYAceite()
        {
            ModuloEncuentros m; Sala s = Calle("abdo", out m); Monito a = s.MonitoDe(0); Lucas(a, 9); int veces = 0; while (!a.TieneItem("piscina_cheddar") && veces < 60) { Manos(a); Usar(s, 0, "piscina_cheddar"); veces++; Correr(s, 4.1f, () => a.Sueno = 0f); } Ver.Si(veces >= 3 && a.TieneItem("piscina_cheddar") && a.Plata == 3, "a la " + veces + " queda una"); Ver.Si(Tecla(s, "piscina_cheddar", a) == null, "una por run");
            int gana = 0; for (int i = 0; i < 4; i++) { a.Items[3] = "aceite_oliva"; a.Cantidad[3] = 1; int antes = a.Plata; Usar(s, 0, "vender_aceite"); gana += a.Plata - antes; Ver.Si(a.Plata > antes && !a.TieneItem("aceite_oliva"), "vende"); } a.Items[3] = "aceite_oliva"; a.Cantidad[3] = 1; Ver.Si(Tecla(s, "vender_aceite", a) == null, "cuatro ventas por run");
        }

        // ---------- sucesos ----------
        static Suceso Pasa(Sala s, ModuloEncuentros m, string id, int slot = 0) { Suceso x = null; for (int i = 0; i < 5 && x == null; i++) x = m.Soltar(id, s.MonitoDe(slot)); Ver.Si(x != null && x.Paso == Paso.ALaVista, "pasa " + id); Correr(s, 0.1f); return x; }
        [Prueba] static void Sucesos()
        {
            HashSet<string> vistos = new HashSet<string>(); foreach (string id in ModuloEncuentros.IdsSucesos) for (int k = 0; k < 3; k++)
                {
                    ModuloEncuentros m; Sala s = Calle("abdo risv", out m, 40 + k); Monito a = s.MonitoDe(0), b = s.MonitoDe(1), ia = s.Monitos.Find(x => x.Jugador < 0 && Papeles.De(x.Ficha.Id) != Papel.Pasa); if (ia == null) { ia = s.Monitos.Find(x => x.Jugador < 0); if (id == "carrera") continue; } s.Mandar(a, new V2(100, 300)); s.Mandar(b, new V2(130, 300)); s.Mandar(ia, new V2(103, 300)); Lucas(a, 5); Manos(a); if (id == "quiltro_ladron") s.Dar(a, "completo"); a.Vida = 60f; int plata = a.Plata; Suceso x = Pasa(s, m, id); vistos.Add(id); ushort q = 0;
                    switch (k)
                    {
                        case 0: Correr(s, 95f, () => { a.Sueno = b.Sueno = 0f; s.Entrada(0, E()); }); Ver.Si(x.Paso != Paso.ALaVista, id + " se va solo: " + x.Paso); break;             // nadie lo pesca
                        case 1:                                                                  // lo sigue
                            switch (id)
                            {
                                case "choque_bandejon": Usar(s, 0, "empujar_auto"); Ver.Si(a.Plata >= plata + 3, "le empuja el auto"); break; case "jotea": s.Mandar(a, x.Gente[0].Pos.XZ); Usar(s, 0, "jotea", false); break; case "confundido": s.Mandar(a, x.Gente[0].Pos.XZ); Usar(s, 0, "marcelo", false); Ver.Si(a.Plata != plata, "Marcelo"); break;
                                case "pegote": case "el_monje": s.Mandar(a, x.Gente[0].Pos.XZ + new V2(1, 0)); Correr(s, 3f); Ver.Si(a.Tiene("lento"), id + " se pega"); if (id == "el_monje") { Ver.Si(a.Tiene("monje"), "efecto monje"); Usar(s, 0, "monje"); Correr(s, 0.7f); Ver.Si(!a.Tiene("monje"), "queda pensando"); } else { s.Mandar(b, x.Gente[0].Pos.XZ + new V2(0.5f, 1f)); Correr(s, 1f); Ver.Si(b.Tiene("lento"), "se le pasa al otro"); } break;
                                case "funado_cobs": s.Mandar(a, x.Gente[0].Pos.XZ + new V2(1, 0)); Correr(s, 13f); Ver.Si(a.Tiene("funado"), "funado por asociación"); a.Linterna = true; a.Bateria = 80f; Correr(s, 4f, () => { Entrada l = E(); l.Rumbo = Mate.Rumbo(x.Gente.Count > 0 ? x.Gente[0].Pos.XZ - a.Pos.XZ : new V2(0, 1)); s.Entrada(0, l); }); Ver.Si(x.Paso == Paso.Cerrado, "con la linterna se va"); break;
                                case "quiltro_ladron": Correr(s, 8f, () => { Npc n = x.Gente.Count > 0 ? x.Gente[0] : null; V2 d = n != null ? n.Pos.XZ - a.Pos.XZ : new V2(0, 0); s.Entrada(0, a.TieneItem("completo") ? E() : E(Boton.Correr, d.Largo2 > 0.01f ? d.Normal : d)); }); Ver.Si(a.TieneItem("completo") || x.Edad > 5f, "lo persigue"); break;
                                case "foto": Usar(s, 0, "foto"); Correr(s, 3.3f); Ver.Si(a.Plata >= plata + 2, "salió la foto: " + a.Plata); break; case "regadores": a.Curadera = 50f; s.Mandar(a, x.Pos); Correr(s, 0.3f); Ver.Si(a.Curadera < 42f && a.Tiene("resbala"), "mojado"); break;
                                case "alarma": { V2 p = Tecla(s, "alarma").Pos.XZ; s.Mandar(a, p); s.Entrada(0, new Entrada { Botones = Boton.Golpe, Rumbo = 0f }); s.Mandar(b, p + new V2(0, 1)); Correr(s, 0.2f); s.Entrada(0, E()); Correr(s, 0.2f); Usar(s, 0, "alarma"); break; }
                                case "scooter": Usar(s, 0, "scooter"); a.Curadera = 20f; V3 p0 = a.Pos; Correr(s, 6f, () => { Entrada z = E(Boton.Nada, new V2(1, 0)); z.Seq = q++; s.Entrada(0, z); }); Ver.Si(V3.Dist(p0, a.Pos) > 35f, "corre " + V3.Dist(p0, a.Pos)); Usar(s, 0, "bajar_scooter", false); Ver.Si(!a.Tiene("sin_frenos") || a.Mov.Vel.XZ.Largo < 12f, "se baja"); break;
                                case "cumpleanera": s.Mandar(b, x.Pos + new V2(0, 1)); Usar(s, 0, "cantar"); Ver.Si(a.Vida > 65f && b.Vida > 90f || a.TieneItem("torta"), "canta y hay torta"); break; case "karaoke": Usar(s, 0, "aplaudir"); Ver.Si(a.Plata > plata || a.Vida < 60f, "propina o zapato"); break;
                                case "lata": { a.Curadera = 0f; V2 arco = new V2(0, 0); int n = 0; foreach (Objeto o in x.Objetos) if (o.Extra == (byte)Utileria.Cono) { arco = arco + o.Pos.XZ; n++; } arco = arco * (1f / n); Objeto l = null; foreach (Objeto o in x.Objetos) if (o.Extra == (byte)Utileria.Lata) l = o; Correr(s, 30f, () => { a.Sueno = 0f; V2 d = (arco - l.Pos.XZ).Normal, atras = l.Pos.XZ - d * 0.7f, v = atras - a.Pos.XZ; bool lado = V2.Punto(a.Pos.XZ - l.Pos.XZ, d) > -0.4f; if (lado) v = atras - d * 1.5f + d.Derecha * (V2.Punto(a.Pos.XZ - l.Pos.XZ, d.Derecha) > 0f ? 1.2f : -1.2f) - a.Pos.XZ; else if (v.Largo < 0.35f) v = d; s.Entrada(0, E(Boton.Nada, v.Largo2 > 0.01f ? v.Normal : v)); }); Ver.Si(a.Plata > plata, "gol de lata: " + a.Plata); break; }
                                case "carrera": { V2 poste = x.Objetos[0].Pos.XZ; s.Mandar(a, ia.Pos.XZ); Usar(s, 0, "carrera", false); s.Mandar(a, poste); Correr(s, 0.2f); Ver.Si(a.Plata >= plata + 3, "gana la carrera"); break; } case "prestame": Usar(s, 0, "prestado"); Ver.Si(a.Tiene("manos") && a.Fuerza("lento", 1f) == 0.7f, "pesa"); s.Mandar(a, x.Pos); Correr(s, 0.2f); Ver.Si(a.Plata >= plata + 5, "lo entrega"); break;
                                case "soy_pepo": s.Entrada(0, E(Boton.Usar)); s.Entrada(1, E(Boton.Usar)); Correr(s, 0.2f); s.Entrada(0, E()); s.Entrada(1, E()); Correr(s, 8.2f); Ver.Si(a.Fuerza("rapido", 1f) == 1.15f && b.Fuerza("rapido", 1f) == 1.15f, "van todos"); break;
                            }
                            break;
                        case 2: Correr(s, 3f, () => s.Entrada(0, E(s.Tick % 9 < 4 ? Boton.Usar : Boton.Nada))); s.Entrada(0, E()); x.Cerrar(); break;                                    // se corta a la mitad
                    }
                    if (x.Paso == Paso.ALaVista) x.Cerrar(); foreach (Npc n in s.Npcs) if (n.Hostil) n.Borrar = true; Correr(s, 0.3f); a.Curadera = 30f; Suelto(s, m, 0, id + " " + k); Suelto(s, m, 1, id + " " + k);
                }
            Ver.Si(vistos.Count == 17, "los 17");
        }
        [Prueba] static void SucesosDeUnaNoche()
        {
            HashSet<string> todos = new HashSet<string>(); int total = 0, noches = 12; for (int k = 0; k < noches; k++)
            {
                ModuloEncuentros m; Sala s = Calle("abdo risv", out m, 80 + k, false); m.Noche.Clear(); HashSet<string> ids = new HashSet<string>(); int dueno = 0; List<string> cola = new List<string>(m.Cola); for (int i = 0; i < 3; i++) if (Array.IndexOf(ModuloEncuentros.IdsSucesos, cola[i]) < 5) dueno++; Ver.Si(dueno >= 2, "dos de los que pidió el dueño van primero: " + dueno); foreach (Monito x in s.Monitos) if (x.Jugador >= 0) s.Dar(x, "completo");
                Correr(s, 480f, () => { foreach (Monito x in s.Monitos) { x.Sueno = 0f; x.Vida = x.VidaMax; } foreach (Suceso x in m.Sucesos) ids.Add(x.Id); }); total += ids.Count; todos.UnionWith(ids); Ver.Si(ids.Count >= 2 && ids.Count <= 6, "entre 3 y 6 por run: " + ids.Count);
            } Ver.Si(todos.Count >= 10 && total >= noches * 3, "variados: " + todos.Count + ", promedio " + total / (float)noches);
        }

        // ---------- lo que salió en la revisión ----------
        [Prueba] static void ElSillonVipPagaUnaVez()
        {
            foreach (bool lista in new[] { false, true })
            {
                ModuloEncuentros m; Sala s = Calle("kevin", out m, 5); EncLista e = (EncLista)Poner(s, m, "lista", 0); Monito a = s.MonitoDe(0); a.Vida = 20f; a.Recarga = 50f; if (lista) { Usar(s, 0, "lista"); Jugar(s, m, 0, 100, 14f); }
                s.Mandar(a, e.Sillon); int cargas = lista && a.Recarga == 0f ? 1 : 0, curas = lista && a.Vida > 45f ? 1 : 0, k = 0, sentadas = 0; Estado antes = Estado.DePie; a.Recarga = 50f; a.Vida = 20f;
                Correr(s, 60f, () => { k++; a.Sueno = 0f; if (a.Recarga <= 0f) cargas++; a.Recarga = 50f; if (a.Vida > 45f) curas++; a.Vida = 20f; if (a.Mov.Estado == Estado.Sentado && antes != Estado.Sentado) sentadas++; antes = a.Mov.Estado; s.Entrada(0, E(k % 4 < 2 ? Boton.Usar : Boton.Nada, a.Mov.Estado == Estado.Sentado ? new V2(0, 0.6f) : new V2(0, 0))); });
                Ver.Si(cargas == 1 && curas == 1, (lista ? "por lista" : "colado") + ": un premio por noche, salieron " + cargas + " poderes y " + curas + " curas"); Ver.Si(sentadas == 1, "y un rato de sillón: " + sentadas); s.Entrada(0, E()); Suelto(s, m, 0, "vereda VIP");
            }
        }
        [Prueba] static void LoQueEsDeUnaCasaNoSeMuda()
        {
            foreach (string id in new[] { "after", "timbre" })
            {
                ModuloEncuentros m; Sala s = Calle("abdo", out m, 11); Monito a = s.MonitoDe(0); Encuentro e = m.Forzar(id, new V2(0, 240)); Ver.Si(e.Movil && e.ElegirLugar() && !e.Movil, id + ": con casa ya no se mueve"); V2 p = e.Pos; Encuentro h = m.Forzar("himno", new V2(600, -700)); V2 lejos = p + (p.X > 0 ? new V2(-260, 0) : new V2(260, 0)); s.Mandar(a, lejos); Correr(s, 95f, () => a.Sueno = 0f);
                Ver.Si(V2.Dist(e.Pos, p) < 0.1f && e.LugarId != "", id + " sigue en su casa: " + e.Pos + " de " + p); Ver.Si(V2.Dist(h.Pos, a.Pos.XZ) < 90f, "se adelantó otro: " + V2.Dist(h.Pos, a.Pos.XZ));
                List<string> av = new List<string>(); s.Mandar(a, p + Mate.Dir(e.Rumbo) * 4f); Correr(s, 2f, () => { foreach (Evento v in s.Eventos) if (v.Tipo == TipoEvento.Toast) av.Add(v.Txt); }); Ver.Si(e.Paso == Paso.ALaVista && Tecla(s, id, a) != null && V2.Dist(Tecla(s, id, a).Pos.XZ, a.Pos.XZ) < 8f && av.Count > 0, id + ": donde lo anuncian está la entrada (" + string.Join(" / ", av) + ")");
            }
        }
        [Prueba] static void ElAmigoLlevaLaOtraPunta()
        {
            // va donde quiera su cabeza: aquí tironea para cualquier lado, como si ModuloAmigos lo mandara a otra parte
            ModuloEncuentros m; Sala s = Calle("abdo", out m); EncMesa e = (EncMesa)Poner(s, m, "mesa", 0); Monito a = s.MonitoDe(0), t = null; foreach (Monito x in s.Monitos) if (x.Jugador < 0) { t = x; break; } t.Ficha = s.Fichas.Jugable("prato"); a.Curadera = 0f; s.Mandar(t, a.Pos.XZ + new V2(6, 0)); Usar(s, 0, "mesa"); float total = 0, junto = 0; V2 d = (e.Destino - a.Pos.XZ).Normal; int patas = e.Patas; ushort q = 0;
            Correr(s, 40f, () => { a.Sueno = 0f; t.Ent = e.Lleva(t) ? E(Boton.Correr, new V2(1, 0)) : E(); Entrada n = E(Boton.Nada, d); n.Seq = q++; s.Entrada(0, n); if (e.Paso != Paso.ALaVista) return; if (!e.Lleva(a)) { Tecla(s, "mesa", a).Hacer(a); return; } total++; if (e.Lleva(t) && V2.Dist(a.Pos.XZ, t.Pos.XZ) <= 2.8f) junto++; });
            Ver.Si(total > 300 && junto / total > 0.85f, "va tomado de la otra punta casi siempre: " + junto + " de " + total + " ticks"); s.Entrada(0, E());
            // pegado lejos: la suelta a los 3 s
            s = Calle("abdo", out m); e = (EncMesa)Poner(s, m, "mesa", 0); a = s.MonitoDe(0); t = null; foreach (Monito x in s.Monitos) if (x.Jugador < 0) { t = x; break; } t.Ficha = s.Fichas.Jugable("prato"); s.Mandar(t, a.Pos.XZ + new V2(6, 0)); Usar(s, 0, "mesa"); Correr(s, 1.5f); Ver.Si(e.Lleva(t), "Prato apaña"); Correr(s, 2.5f, () => s.Mandar(t, a.Pos.XZ + new V2(12, 0))); Ver.Si(e.Lleva(t), "todavía"); Correr(s, 0.8f, () => s.Mandar(t, a.Pos.XZ + new V2(12, 0))); Ver.Si(!e.Lleva(t) && e.Lleva(a) && e.Patas == 4, "a los 3 s la suelta sin romperla"); Correr(s, 0.5f); Ver.Si(!t.Tiene("quieto") && !t.Tiene("manos"), "y queda libre");
        }
        [Prueba] static void UnaVictoriaNoPagaElUber()
        {
            SortedDictionary<int, int> l = new SortedDictionary<int, int>(); for (int k = 0; k < 40; k++)
            {
                ModuloEncuentros m; Sala s = Calle("abdo", out m, 70 + k); EncCornetes e = (EncCornetes)Poner(s, m, "cornetes_copec", 0); Monito a = s.MonitoDe(0); int q = 0; foreach (Monito b in s.Monitos) if (b.Jugador < 0 && q < 4) s.Mandar(b, a.Pos.XZ + new V2(1 + 0.5f * q++, 1)); Lucas(a, 0); Usar(s, 0, "cornetes"); Jugar(s, m, 0, 100); Ver.Si(ultimoFin[0].N == 1f, "ganó"); int n; l.TryGetValue(a.Plata, out n); l[a.Plata] = n + 1;
            }
            foreach (KeyValuePair<int, int> x in l) Ver.Si(x.Key >= 2 && x.Key <= 3, "el primer triunfo deja 2 o 3 lucas, no " + x.Key);
        }
        static Interactuable Reto(Sala s, Monito con) { foreach (Interactuable k in s.Interactuables) if (k.Tipo == "mano_a_mano" && k.Sigue == con.Id && !k.Borrar) return k; return null; }
        [Prueba] static void ElManoAManoDescansa()
        {
            ModuloEncuentros m; Sala s = Calle("kevin", out m, 5); Monito a = s.MonitoDe(0), t = null; foreach (Monito x in s.Monitos) if (x.Jugador < 0) { t = x; break; } t.Ficha = s.Fichas.Jugable("tfer"); Encuentro e = Poner(s, m, "cornetes_copec", 0); s.Mandar(a, e.Pos + new V2(4, 6)); s.Mandar(t, e.Pos + new V2(4, 5)); Correr(s, 0.5f); a.Recarga = 50f; int cargas = 0, k = 0, peleas = 0; Action pegado = () => { k++; a.Sueno = 0f; if (a.Recarga <= 0f) cargas++; a.Recarga = 50f; if (a.Mov.Estado == Estado.DePie && t.Mov.Estado == Estado.DePie) { s.Mandar(t, e.Pos + new V2(4, 5)); s.Mandar(a, e.Pos + new V2(4, 6)); } s.Entrada(0, E(k % 4 < 2 ? Boton.Usar : Boton.Nada)); };
            s.AlHerir += (c, q, d, por) => { if (por.StartsWith("perdió los cornetes")) peleas++; }; Correr(s, 85f, pegado); Ver.Si(peleas == 1 && cargas <= 1, "en 85 s un solo cachipún con Tfer: " + peleas + " y " + cargas + " cargas"); Correr(s, 12f, pegado); Ver.Si(peleas == 2, "después de 90 s, otro: " + peleas);
            s = Calle("abdo risv pepo", out m); e = Poner(s, m, "cornetes_copec", 0, 1, 2); a = s.MonitoDe(0); Monito b = s.MonitoDe(1), c3 = s.MonitoDe(2); s.Flop(b, new V3(0, 2, 0), 2f); Correr(s, 0.1f); Ver.Si(Reto(s, b).Texto(a) == null, "al que está en el suelo no se le desafía"); Correr(s, 3f);
            foreach (Monito r in new[] { b, c3 }) { a.Recarga = 30f; Reto(s, r).Hacer(a); Reto(s, a).Hacer(r); Correr(s, 9f); Responder(s, 0, "cornetes", 90); Responder(s, r.Jugador, "cornetes", 40); Correr(s, 4f); Ver.Si(a.Tiene("campeon"), "campeón"); Ver.Si(r == b ? a.Recarga == 0f : a.Recarga > 5f, "el poder se carga al ganar el título, no al defenderlo: " + a.Recarga); Ver.Si(Reto(s, r).Texto(a) == null && Reto(s, a).Texto(r) == null, "y esos dos descansan"); }
        }
        [Prueba] static void TutoNoSeDuermeEsperando()
        {
            ModuloEncuentros m; Sala s = Calle("abdo", out m, 5); foreach (Monito x in s.Monitos.ToArray()) if (x.Ficha.Id == "tuto") s.Monitos.Remove(x); EncMano e = (EncMano)Poner(s, m, "mano", 0); Monito a = s.MonitoDe(0), t = e.Tuto; Ver.Si(t != null, "está el Tuto"); s.Mandar(a, e.Pos + new V2(20, 0));
            Correr(s, 80f, () => a.Sueno = 0f); Ver.Si(e.Tuto == t && t.Mov.Estado == Estado.DePie && t.Sueno <= 31f, "a los 80 s sigue ahí, despierto: " + t.Mov.Estado + " " + t.Sueno); Correr(s, 12f, () => a.Sueno = 0f); Ver.Si(e.Tuto == null && !t.Tiene("quieto") && t.EnPie, "a los 90 s se aburre y sigue con el grupo");
        }
        [Prueba] static void SinPlataIgualSeJuega()
        {
            for (int k = 0; k < 12; k++)
            {
                ModuloEncuentros m; Sala s = Calle("abdo risv", out m, 40 + k); EncMods e = (EncMods)Poner(s, m, "mods_mcdo", 0, 1); Monito a = s.MonitoDe(0); Lucas(a, 0); int van = 0; for (int i = 0; i < 3; i++) if (e.ModDe(i) == "full_vanilla") van++; Ver.Si(van == 1, "siempre hay un full vanilla: " + van);
                foreach (Interactuable i in s.Interactuables) if (i.Tipo == "mod") { s.Mandar(a, i.Pos.XZ); s.Entrada(0, E()); Correr(s, 0.1f); Ver.Si(a.Aviso.Contains("vanilla"), "sin plata, desde cualquier pendrive le ofrecen el gratis: " + a.Aviso); }
                foreach (int slot in new[] { 0, 1 }) { string t = Usar(s, slot, "mod", true, "vanilla"); Ver.Si(t == "Instalar Full vanilla: no hace nada (gratis)", t); Sesion x = Jugar(s, m, slot, 50); Ver.Si(x.J.Tipo == "mods" && s.MonitoDe(slot).Plata == 0, "gratis para cada uno"); }
                foreach (Interactuable i in s.Interactuables) if (i.Tipo == "mod") { string t = i.Texto(a); Ver.Si(t == null || t.Contains(": ") && t.Contains("no te alcanza"), "el vanilla es uno por persona, y los demás dicen qué hacen: " + t); } if (k > 0) continue;
                Lucas(a, 9); Usar(s, 0, "mod", true, "Instalar"); Ver.Si(a.Plata < 9 && a.Mini == "mods", "y queda para comprar otro"); s.Danar(a, Enemiga(s, a.Pos.XZ), 3f, "x"); Correr(s, 0.2f); int hay = 0; foreach (Objeto o in e.Objetos) if (o.Extra == (byte)Utileria.Pendrive && !o.Borrar) hay++; Ver.Si(a.Plata == 9 && hay == 3, "si lo interrumpen vuelve la plata y el pendrive: " + a.Plata + " " + hay);
            }
            foreach (int plata in new[] { 0, 3 }) foreach (int p in new[] { 100, 0 })
                {
                    ModuloEncuentros m; Sala s = Calle("abdo", out m, 9); Poner(s, m, "mano", 0); Monito a = s.MonitoDe(0); Manos(a); Lucas(a, plata); string t = Usar(s, 0, "mano"); Ver.Si(t.Contains("lo que tengas") && a.Plata == 0, t); Sesion x = Jugar(s, m, 0, p); int n = 0; for (int i = 0; i < 4; i++) if (a.Items[i] == "mota") n += a.Cantidad[i]; Ver.Si(n == (p == 100 ? 1 : 0) && x.Lucas == -plata, "con " + plata + " lucas sale una: " + n); Correr(s, 13f); Suelto(s, m, 0, "mano con " + plata);
                    s = Calle("abdo", out m, 9); Poner(s, m, "mano", 0); a = s.MonitoDe(0); Lucas(a, 4); Usar(s, 0, "mano"); Ver.Cerca(x.N - Abierta(s, m, 0).N, 0.1f, 0.21f, "y un poco más difícil"); if (plata == 3) { s.Mandar(a, new V2(0, 240)); }
                }
        }
        [Prueba] static void LosPacosEsperanElBaile()
        {
            foreach (float cuando in new[] { 5f, 34f, 45f, 57f })
            {
                ModuloEncuentros m; Sala s = Calle("abdo", out m, 5); EncAfter e = (EncAfter)Poner(s, m, "after", 0); Monito a = s.MonitoDe(0); Lucas(a, 5); Usar(s, 0, "after"); Correr(s, cuando, () => { a.Sueno = 0f; s.Entrada(0, E()); }); Usar(s, 0, "baile"); Sesion x = Abierta(s, m, 0); Ver.Si(x != null, "sale a la pista a los " + cuando); while (x.T < 26.5f && !x.Cerrada) { a.Sueno = 0f; Correr(s, 0.03f); }
                Ver.Si(!x.Cerrada && e.Etapa == "Prendida", "a los " + cuando + " s nadie le corta la canción: " + e.Etapa); if (cuando > 40f) Ver.Si(Tecla(s, "beerpong").Texto(a) == null, "pero ya no parte otro"); Responder(s, 0, "baile", 100); Correr(s, 0.2f); Ver.Si(ultimoFin[0].N == 1f, "y cobra"); if (cuando > 40f) { Correr(s, 0.5f); Ver.Si(e.Etapa == "Pacos", "recién ahí llegan: " + e.Etapa); }
            }
            { ModuloEncuentros m; Sala s = Calle("abdo", out m, 5); EncAfter e = (EncAfter)Poner(s, m, "after", 0); Monito a = s.MonitoDe(0); Lucas(a, 5); Usar(s, 0, "after"); Correr(s, 58f, () => { a.Sueno = 0f; s.Entrada(0, E()); }); Usar(s, 0, "baile"); Correr(s, 46f, () => a.Sueno = 0f); Ver.Si(e.Etapa != "Prendida", "si no contesta nunca, igual llegan: " + e.Etapa); }
            { ModuloEncuentros m; Sala s = Calle("abdo risv", out m, 5); EncAfter e = (EncAfter)Poner(s, m, "after", 0, 1); Monito a = s.MonitoDe(0); Lucas(a, 5); Usar(s, 0, "after"); for (int i = 0; i < 3; i++) { Usar(s, 0, "baile"); Ver.Si(Abierta(s, m, 0) != null, "baile " + i); s.Danar(a, Enemiga(s, a.Pos.XZ), 1f, "x"); Correr(s, 0.3f); foreach (Npc n in s.Npcs) if (n.Hostil) n.Borrar = true; } Ver.Si(Tecla(s, "baile").Texto(a) == "Salir a la pista", "si lo cortan no gasta el turno"); for (int i = 0; i < 3; i++) { Usar(s, 0, "beerpong"); Usar(s, 1, "beerpong"); Ver.Si(Abierta(s, m, 0) != null && s.MonitoDe(1).Mini == "beerpong", "partido " + i); s.Danar(a, Enemiga(s, a.Pos.XZ), 1f, "x"); Correr(s, 0.3f); foreach (Npc n in s.Npcs) if (n.Hostil) n.Borrar = true; Correr(s, 5f); Responder(s, 1, "beerpong", 50); Correr(s, 0.3f); Ver.Si(ultimoFin[1].N == -1f, "sin rival no hay ganador"); } }
        }
        [Prueba] static void ElControlNoRepiteElAviso()
        {
            foreach (string quien in new[] { "vieja_en_bata", "hartmann" })
            {
                ModuloEncuentros m; Sala s = Calle("abdo", out m, 5); Encuentro e = Poner(s, m, "alcotest", 0); Monito a = s.MonitoDe(0); s.Mandar(a, e.Pos + new V2(5, 0)); Npc v = Enemiga(s, a.Pos.XZ + new V2(3.5f, 0), quien); int avisos = 0, minis = 0;
                Correr(s, 6f, () => { a.Curadera = 60f; v.Objetivo = a.Id; v.Marcar(Marca.Persiguiendo, true); s.Mandar(a, e.Pos + new V2(5, 0)); foreach (Evento x in s.Eventos) { if (x.Tipo == TipoEvento.Toast && x.Txt.StartsWith("Ahora no")) avisos++; if (x.Tipo == TipoEvento.Mini) minis++; } }); Ver.Si(avisos == 0 && minis == 0, quien + " detrás: " + avisos + " avisos y " + minis + " pantallas");
                v.Borrar = true; Correr(s, 4f, () => { a.Curadera = 60f; if (a.Mini == "") s.Mandar(a, e.Pos + new V2(5, 0)); }); Ver.Si(a.Mini == "derecho", "cuando se va, lo controlan: " + a.Mini);
            }
        }
        [Prueba] static void ElHimnoNoParteDesdeUnAuto()
        {
            ModuloEncuentros m; Sala s = Calle("abdo", out m, 5); Encuentro e = m.Forzar("himno", new V2(0, 240)); Monito a = s.MonitoDe(0); int antes = a.Paradas.Count; Auto u = s.CrearAuto(TipoAuto.Uber, new V2(0, 100), 0f); float z = 100f; Correr(s, 24f, () => { z += 12f * Reglas.Dt; u.Pos = new V3(3, 0, z); a.Mov.Estado = Estado.EnAuto; a.Mov.Pos = a.Pos = u.Pos; a.Quieto = 0f; }); Ver.Si(e.Paso != Paso.Cerrado && !e.Jugado && a.Paradas.Count == antes, "pasar en auto no cuenta: " + e.Paso + " " + a.Paradas.Count);
            a.Mov.Estado = Estado.DePie; s.Mandar(a, e.Pos + new V2(0, 6)); Correr(s, 1f); Ver.Si(((EncHimno)e).Suena && a.Paradas.Count == antes, "a pie sí parte"); s.Mandar(a, e.Pos + new V2(0, 60)); Correr(s, 0.5f); Ver.Si(e.Paso == Paso.ALaVista && !e.Ocupado, "si se va al tiro, queda para después"); s.Mandar(a, e.Pos + new V2(0, 6)); Correr(s, 6f); Ver.Si(a.Paradas.Count == antes + 1 && e.Jugado, "con una vuelta completa ya es parada");
        }
        [Prueba] static void LaViejaSaleSoloDondeElPepo()
        {
            foreach (string dueno in new[] { "Pepo", "Valde", "Palacios" }) foreach (bool afuera in new[] { false, true })
                {
                    int viejas = 0, vecinos = 0, perros = 0; for (int k = 0; k < 14; k++)
                    {
                        ModuloEncuentros m; Sala s = Calle("abdo", out m, 200 + k); foreach (Monito x in s.Monitos.ToArray()) if (x.Jugador < 0) s.Monitos.Remove(x); EncTimbre e = null; for (int i = 0; i < 400; i++) { e = (EncTimbre)m.Forzar("timbre", new V2(0, 240)); if (e.ElegirLugar() && e.Casa >= 0 && s.Mundo.Casas[e.Casa].Apodo == dueno) break; e = null; } if (e == null) { m.T.Agregar(new List<V2> { s.Mundo.BuscarCasa(dueno).Reja + new V2(90, 0), s.Mundo.BuscarCasa(dueno).Reja + new V2(95, 0) }, -1); for (int i = 0; i < 400; i++) { e = (EncTimbre)m.Forzar("timbre", new V2(0, 240)); if (e.ElegirLugar() && e.Casa >= 0 && s.Mundo.Casas[e.Casa].Apodo == dueno) break; e = null; } } Ver.Si(e != null, "timbre donde " + dueno);
                        Npc ya = afuera ? s.CrearNpc("vieja_en_bata", e.Pos + new V2(40, 0)) : null; Monito a = s.MonitoDe(0); s.Mandar(a, e.Pos); a.Bateria = 60f; Correr(s, 0.7f); e.AlTerminarMini(new Sesion { E = e, M = a, Resultado = 0f }); foreach (Npc n in s.Npcs) { if (n == ya) continue; if (n.Ficha.Id == "vieja_en_bata") viejas++; else if (n.Ficha.Id == "quiltro") perros++; else if (n.Ficha.Id == "colado") vecinos++; }
                    }
                    if (dueno == "Pepo" && !afuera) Ver.Si(viejas == 14, "donde el Pepo sale su vieja: " + viejas); else Ver.Si(viejas == 0 && perros + vecinos == 14 && perros > 1 && vecinos > 1, "donde " + dueno + (afuera ? " con la vieja en su esquina" : "") + " sale el quiltro o un vecino: " + viejas + "/" + perros + "/" + vecinos);
                }
        }
        [Prueba] static void ElAvisoDelModsDiceDondeEsta()
        {
            foreach (bool risv in new[] { true, false }) foreach (bool mc in new[] { true, false })
                {
                    ModuloEncuentros m; Sala s = Calle(risv ? "risv" : "abdo", out m, 5); foreach (Monito x in s.Monitos.ToArray()) if (x.Jugador < 0) s.Monitos.Remove(x); EncMods e = (EncMods)m.Forzar("mods_mcdo", new V2(0, 240)); if (mc) e.LugarId = "mcdonalds"; List<string> av = new List<string>(); s.Mandar(s.MonitoDe(0), new V2(0, 246)); Correr(s, 2f, () => { foreach (Evento v in s.Eventos) if (v.Tipo == TipoEvento.Toast) av.Add(v.Txt); }); string dice = (risv ? "El Risv Mods" : "El Mods") + (mc ? " está en el McDo" : " anda por aquí"); Ver.Si(av.Contains(dice), dice + ", dijo " + string.Join(" / ", av));
                }
        }
        [Prueba] static void LaPracticaDeBeerpongCuentaVasos()
        {
            JuegoMini j = Minis.DePractica("beerpong", new Azar(3)); Ver.Si(j.Dato == "6;4;2;anfitrion_after", j.Dato); Ver.Si(Minis.Resultado(j, 75) == 1f && Minis.Resultado(j, 50) == 0.5f && Minis.Resultado(j, 25) == 0f, "3 a 2 gana, 2 a 2 empata, 1 a 2 pierde"); Ver.Si(Minis.Resultado(Minis.DePractica("mods", new Azar(3)), 60) == 1f, "los demás, por la tabla");
        }

        // ---------- todo junto ----------
        /// <summary>Cuatro jugadores apretando cualquier cosa cerca de los encuentros, con enemigas, empujones y desconexiones. No se cae nada, nadie queda pegado y no se inventa plata al vuelo.</summary>
        [Prueba] static void ChimpancesAlTeclado()
        {
            int abiertos = 0, cerrados = 0; for (int k = 0; k < 14; k++)
            {
                ModuloEncuentros m; Sala s = Calle("abdo risv pepo prato", out m, 700 + k, false); Azar az = new Azar(k); Entrada[] e = new Entrada[4]; int turno = 0;
                Correr(s, 150f, () =>
                {
                    if (s.Tick % 450 == 1) { Encuentro x = m.Noche[turno++ % m.Noche.Count]; for (int i = 0; i < 4; i++) { Monito y = s.MonitoDe(i); if (y != null && y.EnPie && y.Mov.Estado == Estado.DePie && y.Mini == "") s.Mandar(y, x.Pos + az.EnCirculo(4f)); } }
                    for (int i = 0; i < 4; i++)
                    {
                        Monito y = s.MonitoDe(i); if (y == null) continue; y.Sueno = 0f; y.Vida = Math.Max(y.Vida, 40f); if (s.Tick % 7 == i) { Boton b = Boton.Nada; float r = az.F(); if (r < 0.45f) b = Boton.Usar; else if (r < 0.52f) b = Boton.Golpe; else if (r < 0.58f) b = Boton.Saltar; else if (r < 0.62f) b = Boton.Lanzar; else if (r < 0.66f) b = Boton.Item; else if (r < 0.68f) b = Boton.Botar; else if (r < 0.75f) b = Boton.Agachar; V2 d = az.Prob(0.5f) ? new V2(0, 0) : Mate.Dir(az.Entre(0f, 6.28f)); e[i] = E(b, d); }
                        if (s.Tick % 5 != 0 || y.Mini == "") e[i].Seq++; s.Entrada(i, e[i]); if (y.Mini != "" && az.Prob(0.004f)) Responder(s, i, y.Mini, az.Entre(0, 101)); if (y.Plata < 2 && az.Prob(0.002f)) s.DarPlata(y, 3);
                    }
                    if (az.Prob(0.002f)) { Npc n = Enemiga(s, s.Monitos[az.Entre(0, s.Monitos.Count)].Pos.XZ); n.Caduca = 5f; Monito y = s.MonitoDe(az.Entre(0, 4)); if (y != null) s.Danar(y, n, 6f, "x"); } if (s.Tick % 1500 == 0) { s.Salir(3); s.Entrar("nuevo"); }
                    foreach (Evento v in s.Eventos) if (v.Tipo == TipoEvento.Mini) abiertos++; else if (v.Tipo == TipoEvento.MiniFin) cerrados++; Ver.Si(m.GenteViva <= 20, "gente: " + m.GenteViva);
                });
                foreach (Encuentro x in m.Noche) x.Cerrar(); foreach (Suceso x in m.Sucesos) x.Cerrar(); while (m.Cola.Count > 0) m.Cola.RemoveAt(0); foreach (Npc n in s.Npcs) if (!(n.Mente is Encuentro)) n.Borrar = true; Correr(s, 0.2f); for (int i = 0; i < 4; i++) if (s.MonitoDe(i) != null && s.MonitoDe(i).EnPie) { s.MonitoDe(i).Curadera = 30f; Suelto(s, m, i, "semilla " + (700 + k)); } Correr(s, 25f, () => { foreach (Monito y in s.Monitos) y.Sueno = 0f; }); Ver.Si(m.GenteViva == 0, "no queda gente de encuentros: " + m.GenteViva); s.Terminar(); s.Empezar(3); Ver.Si(m.Sesiones.Count == 0 && m.Noche.Count >= 5, "y la siguiente run parte limpia");
            } Ver.Si(abiertos > 60, "se abrieron hartos: " + abiertos + " y se cerraron " + cerrados); Console.WriteLine("       " + abiertos + " minijuegos abiertos en 14 noches de 150 s");
        }
        [Prueba] static void RapidoYSinBasura()
        {
            double[] ms = new double[2]; long[] bytes = new long[2]; for (int v = 0; v < 2; v++)
            {
                ModuloEncuentros m; Sala s = Calle("abdo risv pepo prato lillo tala pablo beals", out m, 5, false); for (int i = 0; i < 8; i++) s.Mandar(s.MonitoDe(i), m.Noche[i % m.Noche.Count].Pos + new V2(6, 0)); Correr(s, 2f); if (v == 0) { foreach (Encuentro e in m.Noche) e.Desarmar(); m.Noche.Clear(); } foreach (Monito x in s.Monitos) x.Sueno = 0f; for (int i = 0; i < 60; i++) s.Avanzar();
                long antes = GC.GetAllocatedBytesForCurrentThread(); System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew(); int n = 900; for (int i = 0; i < n; i++) s.Avanzar(); ms[v] = w.Elapsed.TotalMilliseconds / n; bytes[v] = (GC.GetAllocatedBytesForCurrentThread() - antes) / n;
            }
            Console.WriteLine("       por tick con 8 jugadores en los encuentros: " + (ms[1] - ms[0]).ToString("0.000") + " ms y " + (bytes[1] - bytes[0]) + " bytes sobre la base (" + bytes[0] + ")"); Ver.Si(ms[1] < 0.6 && bytes[1] - bytes[0] < 400, "liviano");
        }
    }
}
