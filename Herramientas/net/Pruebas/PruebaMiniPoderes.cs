using System;
using System.Collections.Generic;
using System.Text;

namespace Cande.Pruebas
{
    /// <summary>Plano con lo que le falta a MundoPlano: una loma (sube hacia el norte desde z = 20, a Pendiente por metro, hasta z = 60), un muro trepable de 2,4 m en x = 100, una caseta en z = 100 (al norte, solo en auto) y una zanja como el canal entre z = 44 y 48.</summary>
    sealed class MundoLoma : IMundo
    {
        readonly MundoPlano p = new MundoPlano(); public bool Loma, Muro, Caseta, Zanja; public float Pendiente = 0.6f; public TipoSuelo Piso = TipoSuelo.Asfalto;
        public IList<Lugar> Lugares { get { return p.Lugares; } }
        public IList<CasaAmigo> Casas { get { return p.Casas; } }
        public IList<V3> Bancas { get { return p.Bancas; } }
        public V2 Min { get { return p.Min; } }
        public V2 Max { get { return p.Max; } }
        public Lugar BuscarLugar(string id) { return p.BuscarLugar(id); }
        public CasaAmigo BuscarCasa(string a) { return p.BuscarCasa(a); }
        public float Suelo(float x, float z, float y) { if (Muro && x > 100f && x < 100.3f && y > 1.9f) return 2.4f; if (Zanja && z < 48f && z > 44f) return -1.6f; return Loma ? Mate.Limitar(z - 20f, 0f, 40f) * Pendiente : 0f; }
        public V3 Mover(V3 a, V3 d, float r, float h, out Choque c)
        {
            V3 q = p.Mover(a, d, r, h, out c);
            if (Muro && q.Y < 2.35f && a.X < 100f && q.X > 100f - r) { q.X = 100f - r; c.Muro = c.Trepable = true; c.Normal = new V2(-1, 0); c.Tope = 2.4f; }
            if (Caseta && SoloAuto(a.X, a.Z) != SoloAuto(q.X, q.Z)) { q = a; c.Muro = true; c.Normal = new V2(0, SoloAuto(a.X, a.Z) ? 1 : -1); c.Tope = 9f; }
            return q;
        }
        public bool Libre(V3 a, float r, float h) { return true; }
        public bool Ve(V3 a, V3 b) { return true; }
        public bool Ruta(V2 de, V2 a, List<V2> l, ModoRuta m) { return p.Ruta(de, a, l, m); }
        public V2 Caminable(V2 a) { return a; }
        public V2 PuntoCalle(Azar az, V2 c, float min, float max) { return p.PuntoCalle(az, c, min, max); }
        public V2 PuntoAuto(V2 a, out float r) { return p.PuntoAuto(a, out r); }
        public bool RutaAuto(V2 de, V2 a, List<V2> l) { return p.RutaAuto(de, a, l); }
        public TipoSuelo Tipo(float x, float z) { return Piso; }
        public bool SoloAuto(float x, float z) { return Caseta && z > 100f; }
        public bool EnRio(float x, float z) { return false; }
        public void AbrirReja(int c, bool a) { p.AbrirReja(c, a); }
        public bool RejaAbierta(int c) { return p.RejaAbierta(c); }
        public void CortarPuente(int i, bool c) { }
        public int Puentes { get { return 0; } }
    }

    /// <summary>Enemigas de prueba: buscan, corren, avisan, pegan y descansan, con los mismos pasos que ModuloGente (dano, caída, espera).</summary>
    sealed class Matonas : Modulo
    {
        public int Cuantas = 6; public bool Jefa = true; public int Golpes, Dados;
        protected override void AlConectar() { S.AlGolpear += (m, c) => { Npc n = c as Npc; if (n == null || !n.Hostil) return; S.Danar(n, m, 12f, "empujon"); if (n.EstadoIA == "avisa") Pasar(n, "patrulla"); if (n.Ficha.Clase != "jefa") S.Aturdir(n, 0.45f); }; }
        public override void Tick(float dt)
        {
            int comunes = 0, jefas = 0; foreach (Npc n in S.Npcs) if (n.Ficha.Clase == "jefa") jefas++; else comunes++;
            V2 c = Centro(); if (comunes < Cuantas && S.Tick % 15 == 0) S.CrearNpc("vieja_en_bata", c + Mate.Dir(S.Azar.Entre(0f, 6.28f)) * S.Azar.Entre(12f, 25f)); if (Jefa && jefas == 0) S.CrearNpc("hartmann", c + new V2(30, 0));
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc n = S.Npcs[i]; if (n.Borrar) continue; n.TEstado += dt; bool jefa = n.Ficha.Clase == "jefa"; V2 dir = new V2(0, 0); float vel = 0f;
                if (n.Mov.Estado != Estado.Flop && !n.Tiene("aturdido"))
                {
                    if (n.Tiene("confuso")) { dir = Mate.Dir(n.TEstado * 2.3f); vel = 1.6f; }
                    else
                    {
                        Monito o = S.Buscar(n.Objetivo) as Monito; if (o == null || !o.EnPie || V3.Dist(o.Pos, n.Pos) > 22f * o.Visible) { o = null; float md = 1e9f; foreach (Monito m in S.Monitos) { float d = V3.Dist(m.Pos, n.Pos); if (m.EnPie && d < 16f * m.Visible && d < md) { md = d; o = m; } } n.Objetivo = o != null ? o.Id : 0; }
                        if (n.EstadoIA == "cansada") { if (n.TEstado > 1.8f) Pasar(n, "patrulla"); }
                        else if (n.EstadoIA == "avisa") { if (n.TEstado > 0.6f) { if (o != null && V2.Dist(o.Pos.XZ, n.Pos.XZ) < 1.9f + o.Radio) Pegar(n, o, jefa); Pasar(n, "cansada"); } }
                        else if (o != null) { V2 d = o.Pos.XZ - n.Pos.XZ; if (d.Largo < 1.5f + o.Radio) Pasar(n, "avisa"); else { dir = d.Normal; vel = jefa ? 6f : 5f; } }
                        else { V2 d = c - n.Pos.XZ; if (d.Largo > 8f) { dir = d.Normal; vel = 3f; } }
                    }
                }
                S.MoverNpc(n, dir, vel);
            }
        }
        void Pasar(Npc n, string e) { n.EstadoIA = e; n.TEstado = 0f; }
        public V2 Centro() { V2 c = new V2(0, 0); int k = 0; foreach (Monito m in S.Monitos) if (m.Vivo) { c = c + m.Pos.XZ; k++; } return k > 0 ? c * (1f / k) : c; }
        public void Pegar(Npc n, Monito m, bool jefa = false, float dano = 12f)
        {
            if (m.SinDano > 0f) return; Golpes++; V2 d = (m.Pos.XZ - n.Pos.XZ).Normal; float v = m.Vida; S.Danar(m, n, jefa ? dano * 1.5f : dano, "prueba"); if (m.Vida < v) Dados++;
            S.Flop(m, (d * (jefa ? 8f : 5f)).Con(2.4f), 1f); if (m.EnPie) m.SinDano = Math.Max(m.SinDano, 0.9f);
        }
    }

    /// <summary>Amigos de prueba: van de un punto a otro, arrancan si los siguen, empujan lo que tengan a mano, reviven y se toman algo a veces.</summary>
    sealed class Curados : Modulo
    {
        public V2 Meta; public float Copete = 25f;
        public override void Tick(float dt)
        {
            if (S.Tick % 240 == 1) Meta = S.Azar.EnCirculo(80f);
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.Vivo) continue; Entrada e = new Entrada { Seq = (ushort)S.Tick, Rumbo = m.Mov.Rumbo }; V2 dir = Meta + Mate.Dir(i * 0.8f) * 2.5f - m.Pos.XZ;
                if (dir.Largo > 1f) e.Mover = dir.Normal; if (dir.Largo > 7f || (S.Tick / 90 + i) % 3 == 0) e.Botones |= Boton.Correr;
                Monito caido = null; foreach (Monito o in S.Monitos) if (o.Mov.Estado == Estado.Caido && V3.Dist(o.Pos, m.Pos) < 30f) { caido = o; break; }
                Npc n = S.NpcCerca(m.Pos, 7f, x => x.Hostil);
                if (caido != null && (caido.Id + i) % 2 == 0) { V2 d = caido.Pos.XZ - m.Pos.XZ; e.Mover = d.Largo > 1.2f ? d.Normal : new V2(0, 0); e.Botones |= d.Largo > 1.2f ? Boton.Correr : Boton.Usar; }
                else if (n != null) { V2 d = n.Pos.XZ - m.Pos.XZ; e.Rumbo = Mate.Rumbo(d); bool pega = (S.Tick / 60 + i) % 2 == 0; e.Mover = d.Normal * (pega ? 1f : -1f); e.Botones |= Boton.Correr; if (d.Largo < 1.9f && S.Tick % 4 == 0) e.Botones |= Boton.Golpe; }
                if (S.Azar.Prob(0.004f)) e.Botones |= Boton.Saltar;
                m.EntAntes = m.Ent; m.Ent = e; if (Copete > 0f && S.Azar.Prob(dt / Copete)) S.Tomar(m, 14f, "chela");
            }
        }
    }

    static class PruebaMiniPoderes
    {
        static readonly string[] Ids = { "prato", "pablo", "tala", "ian", "abdo", "lillo", "valde", "palacios", "risv", "maluk", "beals", "jadre", "tfer", "kevin", "tuto", "facuse", "ilabaca", "vicho", "pascal", "oriol", "pepo", "pedro", "camilo", "cleme" };
        static Catalogo Fichas()
        {
            Catalogo c = new Catalogo(); foreach (string i in Ids) c.Agregar(new FichaJugable { Id = i, Nombre = i, Frases = new List<string> { "ei" } }); for (int i = 0; i < 8; i++) c.Agregar(new FichaJugable { Id = "nadie" + i, Nombre = "nadie" + i });
            c.Agregar(new FichaNpc { Id = "vieja_en_bata", Nombre = "Vieja", Clase = "enemiga" }); c.Agregar(new FichaNpc { Id = "el_monje", Nombre = "Monje", Clase = "ambiente" }); c.Agregar(new FichaNpc { Id = "hartmann", Nombre = "Hartmann", Clase = "jefa", Vida = 300f }); return c;
        }

        /// <summary>Una partida chica: el primero es A, el segundo B... Sin copete, parados en z = 0 cada 60 m, y sin amigos de relleno.</summary>
        sealed class Mesa
        {
            public readonly Sala S; public readonly ModuloMiniPoderes Mini = new ModuloMiniPoderes(); public readonly Matonas Malas = new Matonas { Cuantas = 0, Jefa = false }; public readonly MundoLoma Mundo = new MundoLoma(); public readonly List<Evento> Vistos = new List<Evento>();
            public readonly Entrada[] Ent = new Entrada[8]; ushort seq;
            public Mesa(params string[] quienes)
            {
                S = new Sala(Mundo, Fichas(), 7).Con(Mini).Con(Malas); for (int i = 0; i < quienes.Length; i++) { S.Entrar(quienes[i]); S.Mensaje(i, new MensajeCliente { Tipo = "elegir", Txt = quienes[i] }); }
                S.Empezar(7); while (S.Fase == Fase.Intro) S.Avanzar(); foreach (Monito m in S.Monitos) if (m.Jugador < 0) S.Matar(m, null, "x");
                for (int i = 0; i < quienes.Length; i++) { Ver.Si(this[i].Ficha.Id == quienes[i], "le tocó " + this[i].Ficha.Id); this[i].Curadera = 0f; this[i].Bateria = 80f; S.Mandar(this[i], new V2(-180 + i * 60, 0)); }
                Vistos.Clear();
            }
            public Monito this[int i] { get { return S.MonitoDe(i); } }
            public Monito A { get { return this[0]; } }
            public Monito B { get { return this[1]; } }
            public Npc Vieja(V2 p, string id = "vieja_en_bata") { Npc n = S.CrearNpc(id, p); n.Vida = n.VidaMax = 1000f; return n; }
            public void Anda(int i, V2 mover, Boton b = Boton.Nada) { Ent[i] = new Entrada { Mover = mover, Rumbo = mover.Largo2 > 0f ? Mate.Rumbo(mover) : Ent[i].Rumbo, Botones = b }; }
            public void Correr(float seg, Action cada = null)
            { int n = Math.Max(1, (int)Math.Round(seg * Reglas.Hz)); for (int i = 0; i < n; i++) { seq++; for (int j = 0; j < 8; j++) if (S.Asientos[j] != null) { Entrada e = Ent[j]; e.Seq = seq; S.Entrada(j, e); } S.Avanzar(); foreach (Evento v in S.Eventos) Vistos.Add(v); if (cada != null) cada(); } }
            public void Empuja(int i, float rumbo) { Ent[i] = new Entrada { Rumbo = rumbo }; Correr(0.04f); Ent[i].Botones = Boton.Golpe; Correr(0.04f); Ent[i].Botones = Boton.Nada; }
            public bool Vio(string clave, int a = 0) { return Vistos.Exists(v => v.Txt == clave && (a == 0 || v.A == a)); }
            public void Pega(Npc n, Monito m) { m.SinDano = 0f; Malas.Pegar(n, m, n.Ficha.Clase == "jefa"); }
            public float Rapidez(int i, V2 d, Boton b, float seg = 2f) { Anda(i, d, b); this[i].Mov.Pila = 100f; Correr(1f); V3 p = this[i].Pos; Correr(seg); return V2.Dist(p.XZ, this[i].Pos.XZ) / seg; }
        }
        static readonly V2 Norte = new V2(0, 1), Este = new V2(1, 0); const Boton Corre = Boton.Correr;

        [Prueba] static void TablaCompleta()
        {
            HashSet<string> nombres = new HashSet<string>(); HashSet<Mini> cuales = new HashSet<Mini>(); Ver.Si(MiniPoderes.Todos.Count == 24, "son 24: " + MiniPoderes.Todos.Count);
            foreach (string id in Ids) { MiniPoder p = MiniPoderes.De(id); Ver.Si(p.Id == id && nombres.Add(p.Nombre) && cuales.Add(p.Cual), "distinto: " + id); Ver.Si(p.Descripcion.Length > 20 && p.Descripcion.Length <= 150, id + " largo del texto " + p.Descripcion.Length); Ver.Si(p.EscalaAlto >= 0.85f && p.EscalaAlto <= 1.3f && p.EscalaAncho >= 0.85f && p.EscalaAncho <= 1.4f && p.Radio >= 0.3f && p.Radio <= 0.55f, id + " porte"); }
            MiniPoder n = MiniPoderes.De("no_existe"); Ver.Si(n != null && n.EscalaAlto == 1f && n.Cual == Mini.Ninguno, "neutro"); Ver.Cerca(MiniPoderes.De("prato").EscalaAlto, 1.25f, 0.001f, "Prato 25% más grande");
        }

        // ---------- los 7 del dueño ----------
        [Prueba] static void PratoEnorme()
        {
            Mesa t = new Mesa("prato", "nadie0", "nadie1"); t.S.Mandar(t.B, new V2(0, -1.3f)); t.S.Mandar(t.A, new V2(0, 0)); t.Empuja(1, 0f); Ver.Si(t.A.Mov.Estado != Estado.Flop && t.B.Golpes == 1, "un empujón no lo bota"); t.Correr(1f);
            t.S.Mandar(t.A, new V2(50, 0)); t.S.Mandar(t.B, new V2(0, -1.3f)); t.S.Mandar(t[2], new V2(0, 0)); t.Empuja(1, 0f); Ver.Si(t[2].Mov.Estado == Estado.Flop, "a uno normal sí");
            Npc v = t.Vieja(new V2(50, 6)); t.S.Mandar(t.A, new V2(50, 0)); bool cayo = false; t.Anda(0, Norte, Corre); t.Correr(2f, () => cayo |= v.Mov.Estado == Estado.Flop); Ver.Si(cayo && v.Vida < 1000f && t.A.Pos.Z > 8f, "corriendo pasa por encima"); Ver.Cerca(t.A.Visible, 1.35f, 0.01f, "se ve de lejos");
            // tapa al que va detrás
            t.Anda(0, new V2(0, 0)); t.S.Mandar(t.A, new V2(80, 0)); t.S.Mandar(t.B, new V2(80, -1.6f)); Npc w = t.Vieja(new V2(80, 1.6f)); float antes = t.B.Vida; t.S.Danar(t.B, w, 20f, "x"); Ver.Cerca(antes - t.B.Vida, 10f, 0.1f, "tapa la mitad");
            Npc j = t.Vieja(new V2(80, 1.5f), "hartmann"); t.Pega(j, t.A); Ver.Si(t.A.Mov.Estado == Estado.Flop, "una jefa sí lo bota");
        }
        [Prueba] static void PabloMusculoso()
        {
            float[] lejos = new float[2]; for (int k = 0; k < 2; k++) { Mesa t = new Mesa(k == 0 ? "nadie0" : "pablo"); t.S.Mandar(t.A, new V2(0, 0)); Npc v = t.Vieja(new V2(0, 1.4f), "hartmann"); t.Empuja(0, 0f); t.Correr(1f); lejos[k] = v.Pos.Z - 1.4f; } Ver.Si(lejos[1] > lejos[0] * 1.5f, "empuja más fuerte: " + lejos[0] + " y " + lejos[1]);
            Mesa c = new Mesa("pablo", "nadie0"); float solo = c.Rapidez(0, Norte, Corre); c.S.Mandar(c.A, new V2(0, 0)); c.S.Mandar(c.B, new V2(0, 1)); c.S.Danar(c.B, null, 500f, "x"); Ver.Si(c.S.Cargar(c.A, c.B), "lo toma"); float con = c.Rapidez(0, Norte, Corre); Ver.Cerca(con, solo, 0.1f, "lo lleva solo y sin ir más lento"); Ver.Si(c.B.CargadoPor == c.A.Id, "lo sigue llevando");
            Mesa d = new Mesa("pablo", "nadie0", "nadie1"); for (int i = 0; i < 3; i++) d.S.Mandar(d[i], new V2(i - 1, 0)); d.S.Danar(d.B, null, 500f, "x"); d.S.Cargar(d.A, d.B); d.S.Cargar(d[2], d.B); d.Anda(0, Norte, Corre); d.Anda(2, Norte, Corre); d.Correr(4f); Ver.Si(d.S.Cargadores(d.B) == 2 && d.B.Pos.Z > 20f, "con otro, van a la par: " + d.S.Cargadores(d.B) + " a " + d.B.Pos.Z);
            float[] sube = new float[2]; for (int k = 0; k < 2; k++) { Mesa t = new Mesa(k == 0 ? "nadie0" : "pablo"); t.Mundo.Muro = true; t.S.Mandar(t.A, new V2(99, 0)); t.Anda(0, Este, Boton.Saltar); while (sube[k] < 4f && t.A.Pos.X < 100.2f) { t.Correr(0.04f); sube[k] += Reglas.Dt; } } Ver.Si(sube[1] < sube[0] * 0.85f && sube[0] < 3f, "trepa más rápido: " + sube[0] + " y " + sube[1]);
        }
        [Prueba] static void TalaObesoYHablador()
        {
            Mesa t = new Mesa("tala", "nadie0"); Ver.Cerca(t.A.VidaMax, t.B.VidaMax * 1.3f, 0.5f, "30% más de vida"); t.S.Mandar(t.A, new V2(0, 0)); Npc v = t.Vieja(new V2(0, 1.4f)); t.Pega(v, t.A); Ver.Si(t.A.Mov.Estado != Estado.Flop && v.Mov.Estado == Estado.Flop, "rebota: " + t.A.Mov.Estado + " " + v.Mov.Estado);
            t.Correr(3f); Ver.Cerca(v.Rapidez(), MiniPoderes.LataLento, 0.01f, "la aburre"); Npc lejos = t.Vieja(new V2(0, 9)); t.Correr(1f); Ver.Cerca(lejos.Rapidez(), 1f, 0.01f, "a 9 m no"); Ver.Si(t.Vio("mini_lata"), "se nota");
            Mesa a = new Mesa("tala", "nadie0"); a.Anda(0, Norte, Corre); a.Anda(1, Norte, Corre); a.Correr(0.3f); Ver.Si(a.A.Vel.XZ.Largo < a.B.Vel.XZ.Largo * 0.7f, "parte lento"); a.Correr(2f); a.Anda(0, new V2(0, 0)); a.Anda(1, new V2(0, 0)); float za = a.A.Pos.Z, zb = a.B.Pos.Z; a.Correr(2f); Ver.Si(a.A.Pos.Z - za > (a.B.Pos.Z - zb) * 1.8f, "cuesta pararlo");
        }
        [Prueba] static void IanSinAmigos()
        {
            Mesa t = new Mesa("ian", "nadie0"); float solo = t.Rapidez(0, Norte, Corre); Ver.Cerca(t.A.Visible, MiniPoderes.SoloVisible, 0.01f, "solo se ve menos"); t.S.Mandar(t.B, t.A.Pos.XZ + new V2(4, 6)); t.Anda(1, Norte, Corre); float con = t.Rapidez(0, Norte, Corre); Ver.Cerca(solo / con, 1.12f, 0.03f, "12% más rápido solo");
            t.S.Mandar(t.B, new V2(-100, -100)); t.Anda(0, new V2(0, 0)); t.Anda(1, new V2(0, 0)); Npc v = t.Vieja(t.A.Pos.XZ + new V2(0, 12)); v.Objetivo = t.A.Id; v.Poner("quieto", 60f); t.Correr(1.5f, () => { if (v.Objetivo != 0) v.EstadoIA = "avisa"; v.TEstado = 0f; }); Ver.Si(v.Objetivo != t.A.Id || V3.Dist(v.Pos, t.A.Pos) < MiniPoderes.SoloOlvido, "lo olvidan");
            v.Borrar = true; t.Correr(21f); Ver.Si(t.Vio("mini_cono", t.A.Id), "llega el cono"); Npc w = t.Vieja(t.A.Pos.XZ + new V2(0, -1.3f)); float vida = t.A.Vida; t.Pega(w, t.A); Ver.Si(t.A.Vida == vida && t.A.Mov.Estado != Estado.Flop, "el cono aguanta uno"); t.Pega(w, t.A); Ver.Si(t.A.Vida < vida, "y nada más"); Ver.Si(MiniPoderes.De("ian").NoLoSiguen, "no lo siguen");
        }
        [Prueba] static void AbdoLloroso()
        {
            Mesa t = new Mesa("abdo", "nadie0"); t.S.Mandar(t.A, new V2(0, 0)); Npc v = t.Vieja(new V2(0, 1.4f)); t.Pega(v, t.A); Ver.Si(v.Tiene("quieto"), "a la enemiga le da pena"); t.Correr(5f); int n = 0; foreach (Objeto o in t.S.Objetos) if (o.Tipo == TipoObjeto.Charco && o.Item == "lagrimas") n++; Ver.Si(n >= 2 && n <= 4, "charcos " + n); Ver.Si(!v.Tiene("quieto"), "se le pasa");
            Mesa c = new Mesa("abdo", "nadie0"); c.S.Mandar(c.A, new V2(0, 0)); Npc w = c.Vieja(new V2(0, 1.4f)); c.Pega(w, c.A); w.Borrar = true; float vida = c.A.Vida; c.S.Mandar(c.B, new V2(30, 0)); c.Correr(2f); c.S.Mandar(c.B, c.A.Pos.XZ + new V2(1.2f, 0)); c.Correr(1.5f); Ver.Cerca(c.A.Vida, vida + MiniPoderes.ConsueloVida, 0.5f, "un abrazo lo calma");
            Mesa d = new Mesa("abdo", "nadie0"); d.S.Mandar(d.B, d.A.Pos.XZ + new V2(10, 0)); d.S.Danar(d.B, null, 500f, "x"); Ver.Si(d.S.Eventos.Exists(e => e.Txt == "mini_llanto") || d.Vio("mini_llanto"), "llora si cae un amigo");
        }
        [Prueba] static void LilloImparable()
        {
            Mesa t = new Mesa("lillo", "nadie0"); t.S.Mandar(t.A, new V2(0, 0)); Npc v = t.Vieja(new V2(0, 1.4f)); v.Poner("quieto", 99f); int golpes = 0; float normal = t.S.Param(t.A).Velocidad; while (!t.A.Es(Marca.Turbo) && t.S.Param(t.A).Velocidad < normal * 1.1f && golpes < 9) { t.A.Vida = 100f; t.Pega(v, t.A); golpes++; t.Correr(0.4f); }
            Ver.Si(golpes >= 3 && golpes <= 4, "se enoja a los " + golpes + " golpes"); t.Pega(v, t.A); Ver.Si(t.A.Mov.Estado != Estado.Flop, "nada lo bota"); Ver.Cerca(t.S.Param(t.A).Velocidad / normal, MiniPoderes.RabiaVel, 0.01f, "más rápido");
            t.S.Mandar(t.A, new V2(0, 0)); v.Poner(new V3(0, 0, 1.4f)); float vv = v.Vida; t.Empuja(0, 0f); Ver.Si(vv - v.Vida >= MiniPoderes.RabiaExtra, "pega más"); bool cayo = false; t.Correr(9f, () => cayo |= t.A.Mov.Estado == Estado.Flop); Ver.Si(cayo, "al final le gana el piso");
        }
        [Prueba] static void LilloWaja()
        {
            Mesa t = new Mesa("lillo", "nadie0"); t.S.Mandar(t.A, new V2(0, 0)); Npc[] ronda = new Npc[5]; for (int i = 0; i < 5; i++) { ronda[i] = t.Vieja(Mate.Dir(i * 1.25f) * 2.4f); ronda[i].Poner("quieto", 60f); } t.A.Curadera = 90f; t.S.IrseDeWaja(t.A); Ver.Si(t.A.Mov.Estado == Estado.DePie, "no se cae: gira"); bool[] cayo = new bool[5]; t.Correr(2f, () => { for (int i = 0; i < 5; i++) cayo[i] |= ronda[i].Mov.Estado == Estado.Flop; }); foreach (bool c in cayo) Ver.Si(c, "bota a todas en redondo"); int n = 0; foreach (Objeto o in t.S.Objetos) if (o.Tipo == TipoObjeto.Vomito) n++; Ver.Si(n >= 6, "anillo de " + n);
            Mesa p = new Mesa("lillo", "nadie0"); p.S.Mandar(p.A, new V2(0, 0)); Npc v = p.Vieja(new V2(0, 4.2f)), lado = p.Vieja(new V2(4, 0)); v.Poner("quieto", 60f); lado.Poner("quieto", 60f); p.A.Curadera = 60f; p.Empuja(0, 0f); Ver.Si(v.Vida == 1000f, "sin copete no hay chorro"); p.Correr(1.5f); p.A.Curadera = 80f; p.Empuja(0, 0f); Ver.Si(v.Vida < 1000f && v.Mov.Estado == Estado.Flop && lado.Vida == 1000f, "chorro a 4 m"); Ver.Si(p.A.Curadera < 74f, "se le va pasando"); int k = 0; p.A.Curadera = 85f; while (p.A.Curadera >= 70f && k < 20) { p.Correr(1.4f); p.Empuja(0, 0f); k++; } Ver.Si(k >= 2 && k <= 4, "se le acaba a los " + k);
        }
        [Prueba] static void ValdeRueda()
        {
            const Boton bola = Boton.Correr | Boton.Agachar; Mesa t = new Mesa("valde", "nadie0"); float corre = t.Rapidez(0, Norte, Corre), rueda = t.Rapidez(0, Norte, bola); Ver.Si(rueda > corre * 1.05f && rueda < corre * 1.35f, "en llano: corre " + corre + ", rueda " + rueda); Ver.Si(t.Vio("mini_bola", t.A.Id) && MiniPoderes.Rodando("valde", t.A.Marcas, t.A.Pose, rueda), "la vista lo sabe"); float gasto = t.A.Mov.Pila; Ver.Si(gasto < 75f, "cansa: " + gasto);
            t.Mundo.Loma = true; t.S.Mandar(t.A, new V2(50, 59)); t.A.Mov.Pila = 100f; float max = 0f; t.Anda(0, new V2(0, -1), bola); t.Correr(5f, () => max = Math.Max(max, t.A.Vel.XZ.Largo)); Ver.Si(max > 10f && max <= Reglas.RodarMax + 0.01f, "vuela en bajada: " + max);
            Mesa g = new Mesa("valde", "nadie0"); g.Anda(0, Norte, bola); g.Anda(1, Norte, Corre); g.Correr(2f); g.Anda(0, Este, bola); g.Anda(1, Este, Corre); g.Correr(0.4f); Ver.Si(Math.Abs(Mate.Rumbo(g.A.Vel.XZ)) < 0.9f && Mate.Rumbo(g.B.Vel.XZ) > 1.2f, "le cuesta doblar: " + Mate.Rumbo(g.A.Vel.XZ));
            Mesa c = new Mesa("valde", "nadie0"); c.S.Mandar(c.A, new V2(0, 0)); Npc[] v = new Npc[3]; for (int i = 0; i < 3; i++) { v[i] = c.Vieja(new V2(0, 9 + i * 5)); v[i].Poner("quieto", 60f); } c.S.Mandar(c.B, new V2(15, 10)); c.B.Mov.Pila = 20f; c.B.Mov.EsperaPila = 99f; bool[] cayo = new bool[3]; c.Anda(0, Norte, bola); c.Correr(3.5f, () => { for (int i = 0; i < 3; i++) cayo[i] |= v[i].Mov.Estado == Estado.Flop; }); Ver.Si(cayo[0] && cayo[1] && cayo[2], "bota como bolos"); c.Anda(0, new V2(0, 0)); c.Correr(0.5f); Ver.Cerca(c.B.Mov.Pila, 35f, 1f, "chuza: pila para el que mira");
        }

        // ---------- los 17 del chat ----------
        [Prueba] static void PalaciosStickers() { Mesa t = new Mesa("palacios", "nadie0"); t.S.Mandar(t.A, new V2(0, 0)); Npc v = t.Vieja(new V2(0, 1.4f)); t.Pega(v, t.A); Ver.Si(v.Tiene("confuso") && v.Rapidez() < 0.6f, "queda a ciegas"); t.Correr(3f); Ver.Si(!v.Tiene("confuso"), "2,5 s"); t.Pega(v, t.A); Ver.Si(!v.Tiene("confuso"), "cada 15 s"); }
        [Prueba] static void RisvCerro()
        {
            Mesa t = new Mesa("risv", "nadie0", "nadie1"); t.Mundo.Loma = true; for (int i = 0; i < 3; i++) t.S.Mandar(t[i], new V2(i == 1 ? 150 : i * 2, 22)); t.Anda(0, Norte, Corre); t.Anda(1, Norte, Corre); t.Anda(2, Norte, Corre); t.Correr(3f); float a = t.A.Pos.Z - 22, b = t.B.Pos.Z - 22, c = t[2].Pos.Z - 22; Ver.Cerca(a / b, 1.25f, 0.05f, "sube 25% más rápido"); Ver.Si(t.A.Mov.Pila > 98f && t.B.Mov.Pila < 70f, "sin cansarse"); Ver.Si(c > b * 1.1f, "contagia al que va con él");
            Mesa p = new Mesa("risv", "nadie0"); Ver.Cerca(p.Rapidez(0, Norte, Corre), p.Rapidez(1, Norte, Corre), 0.05f, "en plano es normal");
        }
        [Prueba] static void MalukTouch()
        {
            Mesa t = new Mesa("maluk", "nadie0"); t.S.Mandar(t.A, new V2(0, 0)); Npc v = t.Vieja(new V2(0, -1.4f)); t.Anda(0, Norte, Corre); t.Correr(0.1f); t.Pega(v, t.A); v.Borrar = true; Ver.Si(t.A.Mov.Estado != Estado.Flop, "no se cae altiro"); t.Correr(1.8f); Ver.Si(t.A.Mov.Estado == Estado.DePie && t.A.Pos.Z > 9f, "sigue corriendo"); t.Correr(0.4f); Ver.Si(t.A.Mov.Estado == Estado.Flop, "le llega tarde");
            t.Correr(10f); v = t.Vieja(t.A.Pos.XZ + new V2(0, -1.4f)); t.Pega(v, t.A); v.Borrar = true; t.Correr(0.5f); t.A.Mov.Estado = Estado.Sentado; t.Correr(2.5f); Ver.Si(t.A.Mov.Estado == Estado.Sentado, "sentado se salva");
        }
        [Prueba] static void BealsCaminando()
        {
            Mesa t = new Mesa("beals", "nadie0"); Ver.Cerca(t.Rapidez(0, Norte, Boton.Nada) / t.Rapidez(1, Norte, Boton.Nada), 1.3f, 0.02f, "camina 30% más rápido"); Ver.Cerca(t.Rapidez(0, Norte, Corre), t.Rapidez(1, Norte, Corre), 0.05f, "corriendo es uno más");
            float[] lado = new float[2]; Mesa c = new Mesa("beals", "nadie0"); float x0 = c.A.Pos.X, x1 = c.B.Pos.X; c.Anda(0, Norte); c.Anda(1, Norte); c.Correr(6f, () => { c.A.Curadera = c.B.Curadera = 84f; lado[0] = Math.Max(lado[0], Math.Abs(c.A.Pos.X - x0)); lado[1] = Math.Max(lado[1], Math.Abs(c.B.Pos.X - x1)); }); Ver.Si(lado[0] < lado[1] * 0.85f && lado[0] > 0.05f, "más derecho, pero igual se tambalea: " + lado[0] + " y " + lado[1]);
        }
        [Prueba] static void JadreFoto() { Mesa t = new Mesa("jadre", "nadie0"); t.S.Mandar(t.A, new V2(0, 0)); t.S.Mandar(t.B, new V2(4, 0)); Npc v = t.Vieja(new V2(0, 5)), lejos = t.Vieja(new V2(0, 30)); t.S.Flop(t.B, new V3(0, 2, 0), 1f); Ver.Si(v.Tiene("aturdido") && !lejos.Tiene("aturdido"), "flash a las de al lado"); t.Correr(2f); Ver.Si(t.Vio("mini_foto") || !v.Tiene("aturdido"), "1,5 s"); t.S.Flop(t.B, new V3(0, 2, 0), 1f); Ver.Si(!v.Tiene("aturdido"), "cada 12 s"); }
        [Prueba] static void TferEmpanizado()
        {
            Mesa t = new Mesa("tfer", "nadie0"); t.S.Mandar(t.A, new V2(0, 0)); Npc v = t.Vieja(new V2(0, 1.4f)); v.Poner("quieto", 60f); t.Pega(v, t.A); Ver.Si(t.A.Mov.Estado == Estado.Flop, "el primero lo bota"); t.Correr(2.5f); float a = t.A.Vida; t.S.Mandar(t.A, new V2(0, 0)); t.Pega(v, t.A); Ver.Cerca(a - t.A.Vida, 6f, 0.1f, "con costra duele la mitad"); Ver.Si(t.A.Mov.Estado != Estado.Flop, "y no lo bota"); t.Correr(1f); t.Pega(v, t.A); Ver.Si(t.A.Mov.Estado == Estado.Flop, "la costra se quebró");
        }
        [Prueba] static void KevinMullet() { Mesa t = new Mesa("kevin", "nadie0"); t.S.Mandar(t.A, new V2(0, 0)); Npc v = t.Vieja(new V2(0, 3)); v.Poner("quieto", 60f); t.Anda(0, Norte, Corre); bool cayo = false; float z = 0; t.Correr(1.5f, () => { if (!cayo && v.Mov.Estado == Estado.Flop) { cayo = true; z = t.A.Pos.Z; } }); Ver.Si(cayo && z > 3f, "latigazo cuando queda atrás, en z " + z); }
        [Prueba] static void TutoMarcaElPaso()
        {
            Mesa t = new Mesa("tuto", "nadie0", "nadie1"); t.S.Mandar(t.A, new V2(0, 0)); t.S.Mandar(t.B, new V2(3, 0)); for (int i = 0; i < 3; i++) t.Anda(i, Norte); t.Correr(1f); ParamMov b = t.S.Param(t.B), c = t.S.Param(t[2]); Ver.Cerca(b.Velocidad / c.Velocidad, 1.08f, 0.01f, "8% más rápido"); Ver.Si((b.Modo & ModoMov.Firme) != 0 && (c.Modo & ModoMov.Firme) == 0, "y derechito");
            t.S.Flop(t.A, new V3(0, 2, 0), 1f); Ver.Si(t.S.Param(t.B).Velocidad < c.Velocidad, "si se cae, se enredan"); Ver.Si(t.Vio("bombo"), "suena el bombo");
        }
        [Prueba] static void FacuseNel()
        {
            Mesa t = new Mesa("facuse", "nadie0"); t.S.Mandar(t.A, new V2(0, 0)); t.A.Mov.Rumbo = 0f; Npc v = t.Vieja(new V2(0, 1.4f)); float a = t.A.Vida; t.Pega(v, t.A); Ver.Si(t.A.Vida == a && t.A.Mov.Estado == Estado.DePie && v.Mov.Estado == Estado.Flop, "Nel"); t.Pega(v, t.A); Ver.Si(t.A.Vida < a, "se recarga en 20 s"); t.Correr(21f); a = t.A.Vida; t.S.Mandar(t.A, new V2(100, 0)); t.A.Mov.Rumbo = 0f; Npc w = t.Vieja(new V2(100, -1.4f)); t.Pega(w, t.A); Ver.Si(t.A.Vida < a, "por la espalda no");
        }
        [Prueba] static void IlabacaA50()
        {
            Mesa t = new Mesa("ilabaca", "nadie0"); t.S.Mandar(t.A, new V2(0, 0)); Npc v = t.Vieja(new V2(0, 5)); t.S.Flop(t.A, new V3(0, 2, 0), 1f); Ver.Si(v.Tiene("aturdido") && v.Vida < 1000f, "le llega el celular"); v.Borrar = true; for (int i = 0; i < 9; i++) { t.S.Flop(t.A, new V3(0, 2, 0), 1f); t.Correr(2.6f); Ver.Si(t.A.TieneCelular, "el A50 vuelve solo"); } t.A.Bateria = t.B.Bateria = 50f; t.A.Linterna = t.B.Linterna = true; t.Correr(0.1f); float a = t.A.Bateria, b = t.B.Bateria; t.Correr(30f); Ver.Cerca((a - t.A.Bateria) / (b - t.B.Bateria), 0.5f, 0.05f, "la batería dura el doble");
        }
        [Prueba] static void VichoTeLleva()
        {
            Mesa t = new Mesa("vicho", "nadie0", "nadie1", "nadie2"); t.S.Mandar(t.A, new V2(0, 0)); t.S.Mandar(t.B, new V2(0, -2)); t.S.Mandar(t[2], new V2(0, -4)); t.S.Mandar(t[3], new V2(40, 0)); for (int i = 0; i < 4; i++) t.Anda(i, Norte, Corre); t.Correr(1f); ParamMov b = t.S.Param(t.B), c = t.S.Param(t[2]), d = t.S.Param(t[3]); Ver.Cerca(b.Velocidad / d.Velocidad, 1.12f, 0.01f, "12% más rápido"); Ver.Cerca(c.Velocidad / d.Velocidad, 1.12f, 0.01f, "y el que va colgado de él"); Ver.Cerca(b.Aguante / d.Aguante, 0.5f, 0.01f, "media pila"); Ver.Cerca(t.S.Param(t.A).Velocidad / d.Velocidad, 1.12f, 0.01f, "Vicho también, si lleva a alguien");
            t.S.Flop(t.A, new V3(0, 2, 0), 1f); Ver.Si(t.B.Mov.Estado == Estado.Flop && t[2].Mov.Estado != Estado.Flop, "se cae el primero de la fila");
        }
        [Prueba] static void PascalPiscola()
        {
            Mesa t = new Mesa("pascal", "nadie0"); float[] suelo = new float[2]; for (int i = 0; i < 12; i++) { t.S.Flop(t.A, new V3(0, 1, 0), 1f); t.A.Mov.Estado = Estado.DePie; } Ver.Si(t.A.TieneCelular && t.A.Items[Reglas.ManoIzq] != null, "no suelta lo de las manos"); t.S.Flop(t.A, new V3(0, 1, 0), 2f); t.S.Flop(t.B, new V3(0, 1, 0), 2f); t.Correr(3f, () => { for (int i = 0; i < 2; i++) if (t[i].Mov.Estado == Estado.Flop) suelo[i] += Reglas.Dt; }); Ver.Cerca(suelo[0] / suelo[1], 0.6f, 0.05f, "se para 40% antes");
            t.S.Tomar(t.A, 12f, "piscola"); t.S.Tomar(t.B, 12f, "piscola"); int ca = 0, cb = 0; t.Correr(25f, () => { if (t.A.Tiene("copete")) ca++; if (t.B.Tiene("copete")) cb++; }); Ver.Cerca(ca / (float)cb, 1.5f, 0.03f, "el trago le dura más");
        }
        [Prueba] static void OriolUltimaHora()
        {
            Mesa t = new Mesa("oriol", "nadie0", "nadie1"); t.S.Mandar(t.A, new V2(0, 0)); t.S.Mandar(t.B, new V2(0, 30)); t.S.Mandar(t[2], new V2(100, 0)); float v = t.S.Param(t.A).Velocidad; t.S.Danar(t.B, null, 500f, "x"); t.Anda(0, Norte, Corre); t.Correr(0.5f); Ver.Cerca(t.S.Param(t.A).Velocidad / v, 1.2f, 0.01f, "corre a cubrir la noticia"); t.Anda(0, -Norte, Corre); t.Correr(0.3f); Ver.Cerca(t.S.Param(t.A).Velocidad, v, 0.01f, "para el otro lado, no");
            float[] tarda = new float[2]; for (int k = 0; k < 2; k++) { Mesa r = new Mesa(k == 0 ? "nadie0" : "oriol", "nadie1"); r.S.Mandar(r.A, new V2(0, 0)); r.S.Mandar(r.B, new V2(0, 1)); r.S.Danar(r.B, null, 500f, "x"); r.Anda(0, new V2(0, 0), Boton.Usar); while (r.B.Mov.Estado == Estado.Caido && tarda[k] < 9f) { r.Correr(0.04f); tarda[k] += Reglas.Dt; } } Ver.Si(tarda[1] < tarda[0] * 0.8f && tarda[1] > 2f, "lo levanta antes: " + tarda[0] + " y " + tarda[1]);
        }
        [Prueba] static void PepoLlegoEn5()
        {
            Mesa t = new Mesa("pepo", "nadie0"); t.S.Mandar(t.A, new V2(-100, 0)); t.S.Mandar(t.B, new V2(100, 0)); t.Anda(0, Norte); t.Correr(7f); Ver.Si(V3.Dist(t.A.Pos, t.B.Pos) > 100f, "un jugador andando no salta"); t.Anda(0, new V2(0, 0), Boton.Agachar); t.Correr(5.6f); float d = V3.Dist(t.A.Pos, t.B.Pos); Ver.Si(d < 45f, "aparece al lado, a " + d); t.S.Mandar(t.A, new V2(-100, 0)); t.Correr(8f); Ver.Si(V3.Dist(t.A.Pos, t.B.Pos) > 100f, "cada 60 s"); Ver.Si(t.Vio("mini_punteado"), "se borra de a poco");
        }
        [Prueba] static void PedroElPezAvisa() { Mesa t = new Mesa("pedro", "nadie0"); t.S.Mandar(t.A, new V2(0, 0)); float v = t.S.Param(t.A).Velocidad; Npc lejos = t.Vieja(new V2(0, 20)); lejos.Poner("quieto", 60f); t.Correr(1f); Ver.Cerca(t.S.Param(t.A).Velocidad, v, 0.001f, "a 20 m nada"); Npc n = t.Vieja(new V2(0, -9)); n.Poner("quieto", 60f); t.Correr(0.3f); Ver.Si(n.Tiene("marcada") && !lejos.Tiene("marcada"), "la marca"); Ver.Cerca(t.S.Param(t.A).Velocidad / v, 1.15f, 0.01f, "aprieta el paso"); t.Correr(4f); Ver.Cerca(t.S.Param(t.A).Velocidad, v, 0.001f, "3 s"); }
        [Prueba] static void CamiloGuantes()
        {
            Mesa t = new Mesa("camilo", "nadie0"); t.S.Mandar(t.A, new V2(0, 0)); Npc v = t.Vieja(new V2(0, 1.4f)); v.Poner("quieto", 60f); for (int i = 0; i < 3; i++) { Ver.Si(v.Mov.Estado != Estado.Flop, "golpe " + i); t.S.Mandar(v, new V2(0, 1.4f)); t.Empuja(0, 0f); if (i < 2) t.Correr(1f); } Ver.Si(v.Mov.Estado == Estado.Flop && v.Vida <= 980f, "al tercero, gancho"); t.Correr(1f); Ver.Si(v.Pos.Z > 4f, "sale volando a " + v.Pos.Z);
            Mesa f = new Mesa("camilo", "nadie0"); f.S.Mandar(f.A, new V2(0, 0)); Npc w = f.Vieja(new V2(0, 1.4f)); w.Poner("quieto", 60f); for (int i = 0; i < 4; i++) { f.S.Mandar(w, new V2(0, i == 1 ? 30f : 1.4f)); f.Empuja(0, 0f); if (i < 3) f.Correr(0.95f); } Ver.Si(w.Mov.Estado != Estado.Flop, "si falla uno, parte de cero");
        }
        [Prueba] static void ClemeLineaDe8()
        {
            Mesa t = new Mesa("cleme", "nadie0", "nadie1", "nadie2"); for (int i = 0; i < 4; i++) { t.S.Mandar(t[i], new V2(i == 3 ? 50f : i * 1.2f, 0)); t.Anda(i, Norte); } t.Correr(1f); Ver.Cerca(t.S.Param(t.B).Velocidad / t.S.Param(t[3]).Velocidad, 0.85f, 0.01f, "van más lento"); Npc v = t.Vieja(t.B.Pos.XZ + new V2(0, 1.4f)); t.Pega(v, t.B); Ver.Si(t.B.Mov.Estado != Estado.Flop && v.Mov.Estado == Estado.Flop, "la que choca rebota"); t.Correr(0.1f);
            Npc j = t.Vieja(t.B.Pos.XZ + new V2(0, 1.4f), "hartmann"); t.Pega(j, t.B); Ver.Si(t.B.Mov.Estado != Estado.Flop, "la jefa rebota una vez"); t.Correr(0.2f); t.Pega(j, t.B); Ver.Si(t.B.Mov.Estado == Estado.Flop, "a la segunda pasa"); t.Correr(3f); t.Anda(0, Norte, Corre); t.Correr(1f); Ver.Cerca(t.S.Param(t.B).Velocidad, t.S.Param(t[3]).Velocidad, 0.01f, "si Cleme corre se corta");
        }

        // ---------- lo que encontró la revisión ----------
        [Prueba] static void PepoNoSeSaltaLaCaseta()
        {   // a los sectores con caseta se entra solo en Uber, y nadie queda encerrado adentro
            for (int k = 0; k < 60; k++)
            {
                Mesa t = new Mesa("pepo", "nadie0", "nadie1"); t.Mundo.Caseta = true; t.S.Azar = new Azar(k + 1); int caso = k % 4; t.S.Mandar(t[2], new V2(0, caso == 3 ? -190 : 0)); t.S.Mandar(t.A, new V2(0, caso == 2 ? 110 : 0)); t.S.Mandar(t.B, new V2(caso == 2 ? 150 : 0, caso == 1 ? 96 : caso == 2 ? 180 : 150)); if (caso != 3) t.S.Matar(t[2], null, "x");
                V3 antes = t.A.Pos; t.Anda(0, new V2(0, 0), Boton.Agachar); t.Correr(6f); bool salto = V3.Dist(antes, t.A.Pos) > 1f;
                if (caso == 0) Ver.Si(!salto, "el amigo pasó la caseta: no lo sigue"); else if (caso == 1) Ver.Si(salto && t.A.Pos.Z <= 100f, "el amigo está a 4 m de la caseta: aparece de este lado, en z " + t.A.Pos.Z); else if (caso == 2) Ver.Si(!salto, "desde adentro tampoco"); else Ver.Si(salto && t.A.Pos.Z < -100f, "va con el que sí se puede, en z " + t.A.Pos.Z);
            }
        }
        [Prueba] static void PepoEsperaTranquilo()
        {   // el Uber demora 15 a 40 s: parado esperándolo, o agachado escondiéndose, no se va a ninguna parte
            Mesa t = new Mesa("pepo", "nadie0"); t.S.Mandar(t.A, new V2(-100, 0)); t.S.Mandar(t.B, new V2(100, 0)); t.Anda(0, new V2(0, 0)); Action despierto = () => t.A.Sueno = t.B.Sueno = 0f; t.Correr(20f, despierto); Ver.Cerca(t.A.Pos.X, -100f, 0.01f, "parado no salta"); Ver.Si(t.Vistos.Exists(e => e.Tipo == TipoEvento.Toast && e.Para == 0 && e.Txt.Contains("Agáchate")), "le cuentan cómo se hace");
            t.A.Poner("espera_uber", 40f); t.Anda(0, new V2(0, 0), Boton.Agachar); t.Correr(20f, despierto); Ver.Cerca(t.A.Pos.X, -100f, 0.01f, "con un Uber en camino, tampoco agachado"); t.Correr(26f, despierto); Ver.Si(t.A.Pos.X > 50f, "se fue el Uber: ahí sí");
            // la máquina no se agacha: a ella le sale sola
            Mesa m = new Mesa("nadie0", "pepo"); m.S.Mandar(m.A, new V2(-100, 0)); m.S.Mandar(m.B, new V2(100, 0)); Monito pepo = m.B; m.S.Salir(1); m.Correr(6f); Ver.Si(V3.Dist(pepo.Pos, m.A.Pos) < 45f, "al de la máquina sí");
        }
        [Prueba] static void LilloCuradoLePegaAlMonje()
        {
            foreach (float cur in new[] { 60f, 75f, 95f }) foreach (bool enemiga in new[] { false, true })
                {
                    Mesa t = new Mesa("lillo", "nadie0"); int golpes = 0; Npc n = t.S.CrearNpc(enemiga ? "vieja_en_bata" : "el_monje", new V2(0, 1.3f)); n.Vida = n.VidaMax = 1000f; n.Poner("quieto", 60f); t.S.AlGolpear += (m, c) => { if (c == n) golpes++; }; t.S.Mandar(t.A, new V2(0, 0)); t.A.Curadera = cur; float x = n.Pos.Z; t.Empuja(0, 0f);
                    Ver.Si(golpes == 1, (enemiga ? "a la vieja" : "al Monje") + " con " + cur + ": avisó " + golpes); if (!enemiga) { t.Correr(0.3f); Ver.Si(n.Pos.Z > x + 0.4f && n.Mov.Estado != Estado.Flop && !t.Vio("mini_chorro"), "lo empuja con las manos"); } else { Ver.Si(t.Vio("mini_chorro") == cur > MiniPoderes.ChorroCuradera, "chorro con " + cur); Ver.Cerca(1000f - n.Vida, 12f, 0.1f, "pega como un empujón"); }
                }
            Mesa a = new Mesa("lillo", "nadie0"); int amigo = 0; a.S.AlGolpear += (m, c) => { if (c == a.B) amigo++; }; a.S.Mandar(a.A, new V2(0, 0)); a.S.Mandar(a.B, new V2(0, 3)); a.A.Curadera = 80f; a.Empuja(0, 0f); Ver.Si(amigo == 1 && a.B.Mov.Estado == Estado.Flop, "al amigo también le cuenta");
        }
        [Prueba] static void IlabacaPagaElCaballito()
        {   // para llevar a alguien se usan las dos manos: el celular queda en el suelo y no vuelve
            Mesa t = new Mesa("ilabaca", "nadie0"); t.S.Mandar(t.A, new V2(0, 0)); t.S.Mandar(t.B, new V2(0, 1)); t.S.Danar(t.B, null, 500f, "x"); Ver.Si(t.S.Cargar(t.A, t.B) && !t.A.TieneCelular, "lo suelta para cargar"); t.Anda(0, Norte, Corre); t.Correr(4f); Ver.Si(t.A.Cargando != 0 && !t.A.TieneCelular, "y ahí se queda"); t.S.Soltar(t.A); t.Correr(2f); Ver.Si(!t.A.TieneCelular, "aunque suelte al amigo");
            Mesa g = new Mesa("ilabaca", "nadie0"); g.S.AlSuelo(g.A, Reglas.ManoIzq); g.Correr(2f); Ver.Si(!g.A.TieneCelular, "el que deja a propósito se lo puede llevar otro");
            Mesa c = new Mesa("ilabaca", "nadie0"); int k = 0; while (c.A.TieneCelular && k++ < 40) { c.S.Flop(c.A, new V3(0, 2, 0), 0.9f, 1f); c.A.Mov.Estado = Estado.DePie; } c.S.Mandar(c.B, c.A.Pos.XZ + new V2(0, 1)); c.S.Danar(c.B, null, 500f, "x"); c.S.Cargar(c.A, c.B); c.Correr(3f); Ver.Si(!c.A.TieneCelular, "si se lo botaron y carga a alguien, espera"); c.S.Soltar(c.A); c.Correr(1.5f); Ver.Si(c.A.TieneCelular, "y vuelve cuando lo suelta");
        }
        [Prueba] static void ValdeSinPilaCamina()
        {
            const Boton bola = Boton.Correr | Boton.Agachar; Mesa t = new Mesa("valde", "nadie0"); t.Anda(0, Norte, bola); t.Anda(1, Norte); float min = 99f, z0 = t.A.Pos.Z, z1 = t.B.Pos.Z; int bolas = 0, mal = 0; bool antes = false; t.Correr(1f);
            t.Correr(24f, () => { float v = t.A.Vel.XZ.Largo; min = Math.Min(min, v); bool ve = MiniPoderes.Rodando("valde", t.A.Marcas, t.A.Pose, v), va = Movimiento.Rueda(t.A.Mov, t.A.Ent, t.S.Param(t.A)); if (ve && !va && v < Reglas.Caminar * 1.05f) mal++; if (va && !antes) bolas++; antes = va; });
            Mesa f = new Mesa("valde", "nadie0"); for (int i = 0; i < 2; i++) { f.Anda(i, Norte, bola); f[i].Poner("sin_frenos", 9f, 1.9f); } f.Correr(3f); Ver.Cerca(f.A.Vel.XZ.Largo, f.B.Vel.XZ.Largo, 0.1f, "con el Speedrun prestado corre como cualquiera"); Ver.Si(f.A.Vel.XZ.Largo > Reglas.Correr * 1.7f, "a fondo: " + f.A.Vel.XZ.Largo);
            Ver.Si(min > Reglas.Caminar * 0.85f, "nunca gatea: " + min); Ver.Si(bolas >= 2, "junta pila y vuelve a rodar: " + bolas); Ver.Si(mal == 0, "caminando no se dibuja bolita"); Ver.Si(t.A.Pos.Z - z0 > (t.B.Pos.Z - z1) * 1.3f, "le gana al que camina: " + (t.A.Pos.Z - z0) + " y " + (t.B.Pos.Z - z1)); Ver.Cerca(MiniPoderes.BolaVisible * 0.55f, 1f, 0.02f, "la bolita se ve igual que uno de pie");
        }
        [Prueba] static void ValdeEnElPuente()
        {   // en el mapa las bajadas son las de los puentes, de 0,05 a 0,1: con eso ya tiene que volar
            Mesa t = new Mesa("valde", "nadie0"); t.Mundo.Loma = true; t.Mundo.Pendiente = 0.07f; t.S.Mandar(t.A, new V2(0, 64)); t.A.Mov.Pila = 60f; float max = 0f, pila0 = 0f, pila1 = 0f; t.Anda(0, new V2(0, -1), Boton.Correr | Boton.Agachar); t.Correr(5f, () => { max = Math.Max(max, t.A.Vel.XZ.Largo); if (t.A.Pos.Z > 54f) pila0 = t.A.Mov.Pila; if (t.A.Pos.Z > 26f) pila1 = t.A.Mov.Pila; }); Ver.Si(max > 9f, "toma vuelo: " + max); Ver.Cerca(pila1, pila0, 0.01f, "y no gasta pila");
            foreach (string que in new[] { "plano", "puente", "zanja" })
            {   // a la máquina le sale sola en la bajada; en plano sin nadie cerca, o derecho al canal, no
                Mesa a = new Mesa("nadie0", "valde"); Monito v = a.B; a.S.Salir(1); a.Mundo.Loma = que == "puente"; a.Mundo.Pendiente = 0.07f; a.Mundo.Zanja = que == "zanja"; a.S.Mandar(v, new V2(0, 58)); v.Mov.Pila = 100f; bool rodo = false; a.Correr(3f, () => { v.Ent = new Entrada { Mover = new V2(0, -1), Rumbo = Mate.PI, Botones = Boton.Correr }; rodo |= Movimiento.Rueda(v.Mov, v.Ent, a.S.Param(v)); }); Ver.Si(rodo == (que == "puente"), "la máquina en " + que + ": rueda " + rodo);
            }
        }
        [Prueba] static void ValdeNoRuedaConUnAmigo()
        {
            const Boton bola = Boton.Correr | Boton.Agachar; Mesa t = new Mesa("valde", "nadie0"); t.Mundo.Loma = true; t.S.Mandar(t.A, new V2(50, 59)); t.S.Mandar(t.B, new V2(50, 58)); t.S.Danar(t.B, null, 500f, "x"); t.S.Cargar(t.A, t.B); float max = 0f; t.Anda(0, new V2(0, -1), bola); t.Correr(3f, () => max = Math.Max(max, t.A.Vel.XZ.Largo)); Ver.Si(max < 3f && t.B.CargadoPor == t.A.Id, "con un amigo en brazos no rueda: " + max);
            Mesa l = new Mesa("valde", "nadie0"); l.Mundo.Loma = true; l.S.Mandar(l.A, new V2(50, 59)); l.A.Poner("lento", 99f, 0.55f); max = 0f; l.Anda(0, new V2(0, -1), bola); l.Correr(4f, () => max = Math.Max(max, l.A.Vel.XZ.Largo)); Ver.Si(max <= Reglas.RodarMax * 0.56f && max > 5f, "lo que lo frena, lo frena en bajada: " + max);
        }
        [Prueba] static void RisvEnElPasto()
        {   // en los caminos a casa no hay cerros, pero sí harto pasto
            Mesa t = new Mesa("risv", "nadie0", "nadie1"); t.Mundo.Piso = TipoSuelo.Pasto; for (int i = 0; i < 3; i++) t.S.Mandar(t[i], new V2(i == 1 ? 150 : i * 2, 0)); for (int i = 0; i < 3; i++) t.Anda(i, Norte, Corre); t.Correr(4f); Ver.Cerca(t.A.Pos.Z / t.B.Pos.Z, Reglas.CampoVel, 0.02f, "más rápido en el pasto"); Ver.Cerca((100f - t.A.Mov.Pila) / (100f - t.B.Mov.Pila), Reglas.CampoPila, 0.05f, "con media pila"); Ver.Si(t[2].Pos.Z > t.B.Pos.Z * 1.08f, "y contagia"); int dijo = 0; t.Correr(10f); foreach (Evento e in t.Vistos) if (e.Tipo == TipoEvento.Decir && e.A == t.A.Id) dijo++; Ver.Si(dijo == 1, "sin repetirlo a cada rato: " + dijo);
        }
        [Prueba] static void ClemeParadosNoHayLinea()
        {
            Mesa t = new Mesa("cleme", "nadie0", "nadie1"); for (int i = 0; i < 3; i++) { t.S.Mandar(t[i], new V2(i * 1.2f, 0)); t.Anda(i, Norte); } t.Correr(1f); Ver.Si(t.Vio("mini_linea"), "caminando, sí"); for (int i = 0; i < 3; i++) t.Anda(i, new V2(0, 0)); t.Correr(1f); Npc v = t.Vieja(t.B.Pos.XZ + new V2(0, 1.4f)); t.Pega(v, t.B); Ver.Si(t.B.Mov.Estado == Estado.Flop, "parados en la reja se caen como todos"); Ver.Cerca(t.S.Param(t[2]).Velocidad, t.S.Param(t.A).Velocidad, 0.001f, "sin freno");
        }
        [Prueba] static void VichoNoPierdeElTren()
        {   // corriendo derecho 20 s, cada uno a su velocidad: el trencito tiene que durar
            foreach (int suya in new[] { 2, 3, 5 })
            {
                Mesa t = new Mesa("vicho", "nadie0", "nadie1", "nadie2"); t.A.Ficha.Velocidad = 4; t.B.Ficha.Velocidad = suya; t[2].Ficha.Velocidad = 7 - suya; for (int i = 0; i < 4; i++) { t.S.Mandar(t[i], new V2(0, -150 - 1.8f * i)); t.Anda(i, Norte, Corre); }
                int[] con = new int[4]; int corre = 0; float cerca = 99f; t.Correr(1f); t.Correr(19f, () => { if (t.A.Vel.XZ.Largo < 4.5f) return; corre++; cerca = Math.Min(cerca, t.A.Pos.Z - t.B.Pos.Z); for (int i = 1; i < 4; i++) if (t.S.Param(t[i]).Aguante < 0.6f) con[i]++; });
                Ver.Si(corre > 10 * Reglas.Hz, "dura " + corre / 30f + " s"); for (int i = 1; i < 4; i++) Ver.Si(con[i] > corre * 0.85f, "con velocidad " + suya + ", el " + i + " fue en el tren " + con[i] * 100 / corre + "%"); Ver.Si(cerca > 0.5f, "nadie le pasa por encima: " + cerca);
            }
            // al que tiene apuro propio no lo frena
            Mesa p = new Mesa("vicho", "nadie0"); p.S.Mandar(p.A, new V2(0, 0)); p.S.Mandar(p.B, new V2(0, -1)); p.Anda(0, Norte, Corre); p.Anda(1, Norte, Corre); p.B.Poner("rapido", 9f, 1.5f); p.Correr(1.5f); Ver.Si(p.B.Pos.Z > p.A.Pos.Z, "el que va con apuro lo pasa");
        }
        [Prueba] static void LilloWajaSentadoYEnAuto()
        {
            foreach (Estado st in new[] { Estado.Sentado, Estado.EnAuto })
            {
                Mesa t = new Mesa("lillo", "nadie0"); t.S.Mandar(t.A, new V2(0, 0)); t.S.Mandar(t.B, new V2(2, 0)); t.A.Mov.Estado = st; t.A.Curadera = 90f; t.S.IrseDeWaja(t.A); bool boto = false; t.Correr(2.5f, () => boto |= t.B.Mov.Estado == Estado.Flop); int charcos = 0; foreach (Objeto o in t.S.Objetos) if (o.Item == "regador") charcos++;
                Ver.Si(!boto && charcos == 0 && !t.Vio("mini_regador"), st + ": wajea como cualquiera"); Ver.Si(t.A.Wajas == 1 && (st == Estado.EnAuto ? t.A.Mov.Estado == st : t.A.Mov.Estado == Estado.DePie), st + " queda " + t.A.Mov.Estado);
            }
            // si se sube a un auto girando, deja de girar
            Mesa g = new Mesa("lillo", "nadie0"); g.A.Curadera = 90f; g.S.IrseDeWaja(g.A); g.Correr(0.5f); g.A.Mov.Estado = Estado.EnAuto; int n = g.S.Objetos.Count; g.Correr(1.5f); Ver.Si(g.S.Objetos.Count == n && g.S.Param(g.A).Modo == ModoMov.Nada, "se corta");
        }
        [Prueba] static void LilloGiraParejo()
        {   // el cliente predice el giro con lo mismo que manda la sala: Param y Movimiento.Paso
            Mesa t = new Mesa("lillo", "nadie0"); t.A.Curadera = 90f; t.S.IrseDeWaja(t.A); float vueltas = 0f, ant = t.A.Mov.Rumbo; int raros = 0; float antCli = ant; EstadoMov cli = t.A.Mov; ParamMov p = t.S.Param(t.A);
            t.Correr(2.2f, () => { float d = Mate.DifAngulo(ant, t.A.Mov.Rumbo); vueltas += d; ant = t.A.Mov.Rumbo; if (Math.Abs(d) > 0.001f && Math.Abs(Math.Abs(d) - Reglas.GiroVel * Reglas.Dt) > 0.002f) raros++; Movimiento.Paso(ref cli, t.A.Ent, p, t.Mundo); if (Math.Abs(Mate.DifAngulo(antCli, cli.Rumbo) - d) > 0.002f) raros++; antCli = cli.Rumbo; p = t.S.Param(t.A); });
            Ver.Cerca(Math.Abs(vueltas) / Mate.DosPI, 2f, 0.06f, "dos vueltas"); Ver.Si(raros <= 2, "sin saltos y calza con la predicción: " + raros); Ver.Cerca(MiniPoderes.RegadorDura, 1.8f, 0.001f, "en 1,8 s"); Ver.Si((byte)ModoMov.Gira == 128, "cabe en el byte");
        }
        [Prueba] static void AbdoWebeadoNoCura()
        {   // un amigo lo empuja y lo abraza, una y otra vez: se calma, pero nadie gana vida
            Mesa t = new Mesa("abdo", "nadie0"); t.A.Vida = t.B.Vida = 40f; t.S.Mandar(t.A, new V2(0, 0)); for (int k = 0; k < 4; k++) { t.S.Mandar(t.B, t.A.Pos.XZ + new V2(0, -1.2f)); t.Empuja(1, 0f); for (int j = 0; j < 5; j++) { t.Correr(1f); if (V3.Dist(t.A.Pos, t.B.Pos) > 1.3f) t.S.Mandar(t.B, t.A.Pos.XZ + new V2(0, -1.2f)); } t.Correr(10f); } Ver.Si(t.Vio("mini_llanto", t.A.Id) && t.Vio("corazones"), "llora y lo calman"); Ver.Cerca(t.A.Vida, 40f, 0.01f, "sin vida gratis"); Ver.Cerca(t.B.Vida, 40f, 0.01f, "para ninguno");
        }
        [Prueba] static void ElGolpeParadoNoAturde()
        {   // el chancletazo a distancia hace daño, empuja y aturde en el mismo tick
            Mesa t = new Mesa("facuse", "tfer", "ian", "nadie0"); for (int i = 0; i < 4; i++) { t.S.Mandar(t[i], new V2(i * 40, 0)); t[i].Mov.Rumbo = 0f; } t.Correr(22f); t.S.Flop(t.B, new V3(0, 1, 0), 0.9f); t.Correr(2f); foreach (Monito m in new[] { t.A, t.B, t[2], t[3] }) { m.Mov.Rumbo = 0f; Npc v = t.Vieja(m.Pos.XZ + new V2(0, 9)); float antes = m.Vida; t.S.Danar(m, v, 10f, "un chancletazo"); t.S.Empujar(m, new V3(0, 1.5f, -4f)); t.S.Aturdir(m, 0.6f); v.Borrar = true; bool normal = m == t[3]; Ver.Si(m.Tiene("aturdido") == normal, m.Ficha.Id + (normal ? " sí" : " no") + " queda viendo estrellas"); if (m == t.A || m == t[2]) Ver.Cerca(m.Vida, antes, 0.01f, m.Ficha.Id + " sin daño"); }
            Mesa l = new Mesa("lillo", "nadie0"); l.A.Curadera = 90f; l.S.IrseDeWaja(l.A); l.S.Aturdir(l.A, 1f); Ver.Si(!l.A.Tiene("aturdido"), "ni a Lillo regando");
        }
        [Prueba] static void MalukSeDuerme()
        {
            Mesa t = new Mesa("maluk", "nadie0"); t.S.Mandar(t.A, new V2(0, 0)); Npc v = t.Vieja(new V2(0, -1.4f)); t.Pega(v, t.A); v.Borrar = true; t.Correr(0.3f); t.S.Cabecear(t.A); t.Vistos.Clear(); t.Correr(3f); Ver.Si(!t.Vistos.Exists(e => e.Tipo == TipoEvento.Toast), "quedarse dormido no es salvarse"); Ver.Si(t.Vio("mini_touch", t.A.Id) && t.A.Mov.Estado == Estado.Durmiendo, "se apaga el relojito y sigue durmiendo");
        }

        // ---------- cómo se llevan entre ellos ----------
        [Prueba] static void ElPisoLesGanaATodos() { foreach (string id in Ids) { Mesa t = new Mesa(id, "nadie0"); bool ok = t.S.Flop(t.A, new V3(0, 2, 0), 1f, causa: "caida"); Ver.Si(ok && t.A.Mov.Estado == Estado.Flop, id + " se cae solo"); t.Correr(3f); Ver.Si(t.A.Mov.Estado == Estado.DePie, id + " se para: " + t.A.Mov.Estado); } }
        [Prueba] static void DosQueRebotanNoSeCuelgan() { Mesa t = new Mesa("tala", "prato", "cleme", "facuse"); for (int i = 0; i < 4; i++) t.S.Mandar(t[i], new V2(0, i * 1.2f)); for (int k = 0; k < 40; k++) { for (int i = 0; i < 4; i++) { t.Ent[i] = new Entrada { Rumbo = i % 2 == 0 ? 0f : Mate.PI, Botones = k % 2 == 0 ? Boton.Golpe : Boton.Nada }; } t.Correr(0.5f); } }
        [Prueba] static void TopeDeVelocidad()
        {   // Vicho adelante, Tuto marcando, Pedro asustado: igual no se pasa del tope
            Mesa t = new Mesa("pedro", "vicho", "tuto", "nadie0"); t.S.Mandar(t.B, new V2(0, 0)); t.S.Mandar(t.A, new V2(0, -2)); t.S.Mandar(t[2], new V2(2, -1)); t.S.Mandar(t[3], new V2(60, 0)); for (int i = 0; i < 4; i++) t.Anda(i, Norte, Corre); t.Vieja(new V2(0, 14)).Poner("quieto", 60f); float max = 0f; t.Correr(3f, () => max = Math.Max(max, t.S.Param(t.A).Velocidad / t.S.Param(t[3]).Velocidad)); Ver.Si(max > 1.25f && max <= MiniPoderes.VelMax + 0.001f, "junta " + max);
        }
        [Prueba] static void ParamNoCambiaElEstado()
        {   // la red llama a Param varias veces por tick: con y sin llamadas extra tiene que salir la misma partida
            string[] r = new string[2]; for (int k = 0; k < 2; k++) { Sala s = Pelea(new[] { "lillo", "valde", "ian", "risv", "tuto", "vicho", "oriol", "pedro" }, 3); for (int i = 0; i < 600; i++) { s.Avanzar(); if (k == 1) foreach (Monito m in s.Monitos) for (int j = 0; j < 3; j++) s.Param(m); } StringBuilder b = new StringBuilder(); foreach (Monito m in s.Monitos) b.Append(m.Pos.X).Append(',').Append(m.Pos.Z).Append(',').Append(m.Vida).Append(' '); r[k] = b.ToString(); }
            Ver.Si(r[0] == r[1], "Param es una lectura pura");
        }
        [Prueba] static void NuevaRunParteLimpia() { Mesa t = new Mesa("tala", "ian"); float v = t.A.VidaMax; for (int i = 0; i < 3; i++) { t.S.Terminar(); t.S.Mensaje(0, new MensajeCliente { Tipo = "empezar", A = 5 + i }); while (t.S.Fase == Fase.Intro) t.S.Avanzar(); Ver.Cerca(t.A.VidaMax, v, 0.01f, "la vida no se acumula"); } }

        // ---------- pelea larga ----------
        static Sala Pelea(string[] quienes, int semilla, bool mini = true, int malas = 6, bool jefa = true, bool loma = false, bool maquina = true)
        {
            Sala s = new Sala(new MundoLoma { Loma = loma, Muro = loma }, Fichas(), semilla); if (mini) s.Con(new ModuloMiniPoderes()); s.Con(new Matonas { Cuantas = malas, Jefa = jefa }).Con(new Curados()); s.Termino = () => false;
            for (int i = 0; i < quienes.Length; i++) { s.Entrar(quienes[i], maquina); s.Mensaje(i, new MensajeCliente { Tipo = "elegir", Txt = quienes[i] }); } s.Empezar(semilla); while (s.Fase == Fase.Intro) s.Avanzar(); return s;
        }
        static bool Bien(float f) { return !float.IsNaN(f) && !float.IsInfinity(f); }

        /// <summary>Lo que tiene que verse solo en una pelea cualquiera (faltan las que piden perderse o quedarse solo).</summary>
        static readonly string[] Senales = { "mini_rebote", "mini_lata", "mini_llanto", "mini_pena", "mini_rabia", "mini_regador", "mini_chorro", "mini_bola", "mini_palos", "mini_stickers", "mini_cerro", "mini_touch", "mini_foto", "mini_costra", "mini_mullet", "mini_compas", "mini_nel", "mini_a50", "mini_tren", "mini_vaso", "mini_ultima_hora", "mini_pez", "mini_gancho", "mini_linea" };

        [Prueba] static void OchoALaVezCincoMinutos()
        {
            // los 24 repartidos en tres, los más brutos juntos en una loma con muro, y uno revuelto manejado por jugadores
            string[][] grupos = { new string[8], new string[8], new string[8], new[] { "prato", "tala", "valde", "lillo", "risv", "cleme", "kevin", "camilo" }, new[] { "abdo", "tuto", "vicho", "valde", "lillo", "facuse", "maluk", "pepo" } }; for (int g = 0; g < 3; g++) Array.Copy(Ids, g * 8, grupos[g], 0, 8);
            HashSet<string> claves = new HashSet<string>();
            for (int g = 0; g < grupos.Length; g++)
            {
                Sala s = Pelea(grupos[g], 11 + g, true, 9, true, g == 3, g != 4); int maxObj = 0, maxEv = 0; long ev = 0, mini = 0; float vmax = 0f; System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew();
                for (int i = 0; i < 300 * Reglas.Hz; i++)
                {
                    s.Avanzar(); maxObj = Math.Max(maxObj, s.Objetos.Count); maxEv = Math.Max(maxEv, s.Eventos.Count); ev += s.Eventos.Count; foreach (Evento e in s.Eventos) if (e.Txt != null && e.Txt.StartsWith("mini_")) { mini++; claves.Add(e.Txt); }
                    for (int j = 0; j < s.Monitos.Count; j++)
                    {
                        Monito m = s.Monitos[j]; if (m.Fantasma) continue; m.Sueno = 0f; if (!m.Vivo || m.Llego) { s.Revivir(m, null, 60f); break; } ParamMov p = s.Param(m);
                        Ver.Si(Bien(m.Pos.X) && Bien(m.Pos.Y) && Bien(m.Pos.Z) && Bien(m.Vel.X) && Bien(m.Vida) && Bien(m.Mov.Pila) && m.Vida <= m.VidaMax + 0.01f && m.Mov.Pila >= 0f && m.Mov.Pila <= 100f, m.Ficha.Id + " sano en " + i); Ver.Si(p.Velocidad > 0.15f && p.Velocidad < 2.2f, m.Ficha.Id + " velocidad " + p.Velocidad); vmax = Math.Max(vmax, m.Vel.XZ.Largo);
                    }
                }
                Console.WriteLine("       grupo " + g + ": " + w.ElapsedMilliseconds + " ms, máx " + maxObj + " objetos, " + maxEv + " eventos en un tick (" + (ev / 300f).ToString("0.0") + "/s, mini " + (mini / 300f).ToString("0.0") + "/s), rapidez máx " + vmax.ToString("0.0"));
                Ver.Si(w.ElapsedMilliseconds < 6000, "rápido: " + w.ElapsedMilliseconds); Ver.Si(maxObj < 80, "objetos " + maxObj); Ver.Si(maxEv < 90, "eventos en un tick " + maxEv); Ver.Si(vmax < 24f, "rapidez " + vmax);
            }
            foreach (string c in Senales) Ver.Si(claves.Contains(c), "en cinco peleas nunca salió " + c);
        }

        /// <summary>Uno con mini poder y tres sin, en las mismas peleas que cuatro sin: metros recorridos, daño y tiempo en el suelo. 20 noches de un minuto, porque con menos manda la suerte (el error queda en ±15% en daño).</summary>
        [Prueba] static void ImpactoRazonable()
        {
            float[] b = Medir("nadie3"); StringBuilder t = new StringBuilder(); List<string> mal = new List<string>();
            foreach (string id in Ids)
            {
                float[] r = Medir(id); float metros = r[0] / b[0], dano = r[1] / b[1], botado = r[2] / b[2]; t.Append("       ").Append(id.PadRight(9)).Append(" metros x").Append(metros.ToString("0.00")).Append("  daño x").Append(dano.ToString("0.00")).Append("  en el suelo x").Append(botado.ToString("0.00")).Append("\n");
                if (metros < 0.75f || metros > 1.4f || dano < 0.3f || dano > (botado < 0.3f ? 2f : 1.5f)) mal.Add(id);      // al que no botan le siguen pegando: paga en vida lo que se ahorra en el suelo
            }
            Console.WriteLine("       sin mini poder, por minuto: " + b[0].ToString("0") + " m, " + b[1].ToString("0") + " de daño, " + b[2].ToString("0.0") + " s en el suelo"); Console.Write(t); Ver.Si(mal.Count == 0, "fuera de rango: " + string.Join(", ", mal));
        }
        /// <summary>Promedio por minuto de ese amigo; para "nadie3", de los cuatro.</summary>
        static float[] Medir(string id)
        {
            const int noches = 20; float[] r = new float[3]; bool todos = id == "nadie3"; int n = 0;
            for (int k = 0; k < noches; k++)
            {
                Sala s = Pelea(new[] { id, "nadie0", "nadie1", "nadie2" }, 21 + k, true, 8, false); List<Monito> l = new List<Monito>(); foreach (Monito x in s.Monitos) { if (x.Ficha.Id == id || todos && x.Ficha.Id.StartsWith("nadie") && x.Ficha.Id[5] < '4') l.Add(x); else if (!x.Ficha.Id.StartsWith("nadie")) s.Matar(x, null, "x"); }
                foreach (Monito m in l) { r[0] -= m.Metros; r[1] -= m.DanoRecibido; n++; }
                for (int i = 0; i < 60 * Reglas.Hz; i++) { s.Avanzar(); foreach (Monito x in s.Monitos) { x.Sueno = 0f; if (x.Mov.Estado == Estado.Caido || x.Mov.Estado == Estado.Muerto && x.Ficha.Id.StartsWith("nadie") || l.Contains(x) && !x.Vivo) { s.Revivir(x, null, 100f); break; } } foreach (Monito m in l) if (m.Mov.Estado == Estado.Flop) r[2] += Reglas.Dt; }
                foreach (Monito m in l) { r[0] += m.Metros; r[1] += m.DanoRecibido; }
            }
            for (int i = 0; i < 3; i++) r[i] /= n; return r;
        }
    }
}
