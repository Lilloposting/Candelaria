using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Más cosas en el camino: un lance cada tanto (Lance, 16 distintos, archivos Lances*.cs), El Regador (ModuloExtras.Regador.cs) y los items nuevos (ItemsOla2, ModuloExtras.Items.cs).
    /// Los lances salen cerca del grupo, de a uno, nunca con la jefa encima ni con alguien en un minijuego. Avisa "lance" (txt = id) al partir.
    /// </summary>
    public sealed partial class ModuloExtras : Modulo
    {
        public const float Primero = 45f, Entre1 = 50f, Entre2 = 80f, JefaCerca = 40f, ApuradoCerca = 11f, TrasEncuentro = 20f;
        public const int LancesPorRun = 6;

        Lance actual; readonly List<Lance> mazo = new List<Lance>(); float tLance; int hechos, turno; Encuesta encuesta;
        /// <summary>El lance que está corriendo, o vacío.</summary>
        public string LanceActual { get { return actual != null ? actual.Id : ""; } }
        public int LancesHechos { get { return hechos; } }
        internal Sala Sala { get { return S; } }

        protected override void AlConectar() { S.AlMensaje += AlMensaje; S.AlGolpear += AlGolpear; S.AlAviso += AlAviso; }
        public override void IniciarRun() { Limpiar(); Barajar(); tLance = Primero + S.Azar.Entre(0f, 15f); PonerItems(); PonerRegador(); }
        public override void TerminarRun() { Limpiar(); }
        void Limpiar() { actual = null; encuesta = null; mazo.Clear(); hechos = turno = 0; tLance = 1e9f; LimpiarRegador(); LimpiarItems(); }

        // ---------- lances ----------
        static readonly Func<Lance>[] Todos =
        {
            () => new LanceTemblor(), () => new LanceVentolera(), () => new LanceTengoLuz(), () => new LanceKick(), () => new LanceTodosAbdo(), () => new LanceMedusa(), () => new LanceBus(), () => new LancePiscoleando(),
            () => new LanceRemate(), () => new LanceMaxAmmo(), () => new LanceFogon(), () => new LanceEspadas(), () => new LanceFuegos(), () => new LanceCerro(), () => new LanceHoyoEnUno(), () => new LanceLimosina()
        };
        public static string[] Ids() { string[] r = new string[Todos.Length]; for (int i = 0; i < r.Length; i++) r[i] = Todos[i]().Id; return r; }
        /// <summary>Orden de la noche: al azar según el peso de cada uno. Los que no se pueden todavía quedan para después.</summary>
        void Barajar()
        {
            List<float> pesos = new List<float>(); List<Lance> todos = new List<Lance>(); foreach (Func<Lance> f in Todos) { Lance l = f(); l.Conectar(this); float p = l.Peso(); if (p <= 0f) continue; todos.Add(l); pesos.Add(p); }
            while (todos.Count > 0) { int i = S.Azar.Peso(pesos); mazo.Add(todos[i]); todos.RemoveAt(i); pesos.RemoveAt(i); }
        }
        void TickLances(float dt)
        {
            if (actual != null) { actual.T += dt; actual.Quietos(); actual.Tick(dt); if (!actual.Fin) return; actual.Limpiar(); actual = null; tLance = S.Azar.Entre(Entre1, Entre2); return; }
            tLance -= dt; if (tLance > 0f || S.Tick % 15 != 0 || hechos >= LancesPorRun) return; Monito f = Foco(); if (f == null || Apurado(f)) { tLance = 4f; return; }
            bool raja = false; foreach (Monito m in S.Monitos) raja |= AyudaOla2.Raja(m) && m.Mov.Pos.Y > -20f && m.Mov.Estado == Estado.Durmiendo || m.Mov.Estado == Estado.Muerto && !m.Fantasma;
            if (raja && turno == 0) for (int i = 0; i < mazo.Count; i++) if (mazo[i].Id == "fuegos" && Partir(mazo[i], f)) return;          // el Tuto llega cuando hay alguien a quien despertar
            // buscar lugar cuesta rutas: dos lances por intento y el resto queda para la próxima
            for (int k = 0; k < 2 && turno < mazo.Count; k++) if (Partir(mazo[turno], f)) { turno = 0; return; } else turno++; if (turno >= mazo.Count) { turno = 0; tLance = 6f; }
        }
        bool Partir(Lance l, Monito f)
        {
            l.Foco = f; l.P = f.Pos.XZ; if (!l.Puede()) return false; mazo.Remove(l); hechos++; actual = l; l.T = 0f; l.Fin = false; S.Aviso("lance", f, l.Id); S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "lance:" + l.Id, N = 1f, Pos = AyudaOla2.Suelo(S, l.P), Para = -1 }); l.Partir(); return true;
        }
        /// <summary>Lo parte ahora mismo, si se puede. Para pruebas y para que otro módulo lo provoque.</summary>
        public bool Forzar(string id, Monito foco = null)
        {
            if (actual != null) { actual.Limpiar(); actual = null; } encuesta = null; if (foco == null) foco = Foco(); if (foco == null) return false; Lance l = mazo.Find(x => x.Id == id); if (l == null) { foreach (Func<Lance> f in Todos) { Lance x = f(); if (x.Id == id) l = x; } if (l == null) return false; l.Conectar(this); mazo.Add(l); } return Partir(l, foco);
        }
        /// <summary>Un jugador al azar que ande a pie por el pueblo; sin jugadores, cualquiera.</summary>
        Monito Foco()
        {
            Monito r = null; int n = 0; for (int v = 0; v < 2 && r == null; v++) foreach (Monito m in S.Monitos) if ((v == 1 || m.Jugador >= 0) && AyudaOla2.Afuera(m) && m.Mini == "" && S.Azar.Prob(1f / ++n)) r = m; return r;
        }
        bool Apurado(Monito f)
        {
            foreach (Monito m in S.Monitos) if (m.Mini != "" && m.Jugador >= 0) return true;
            foreach (Npc n in S.Npcs) if (!n.Borrar && n.Hostil && V3.Dist(n.Pos, f.Pos) < (n.Ficha.Clase == "jefa" ? JefaCerca : n.Es(Marca.Persiguiendo) ? ApuradoCerca : 0f)) return true; return false;
        }

        // ---------- encuestas con la E ----------
        /// <summary>Pregunta rápida a todo el grupo: E = sí, no apretar = no. Una a la vez.</summary>
        internal sealed class Encuesta { public string Txt; public float Queda, ProbMaquina; public readonly HashSet<int> Si = new HashSet<int>(); public Func<Monito, bool> Vota; public Action<int, int> Al; public Interactuable I; public readonly List<int> Dudan = new List<int>(); public Monito Doble; }
        internal bool Preguntar(string txt, string tecla, float dura, float probMaquina, Func<Monito, bool> vota, Action<int, int> al, Monito doble = null)
        {
            if (encuesta != null) return false; Encuesta e = new Encuesta { Txt = txt, Queda = dura, ProbMaquina = probMaquina, Vota = vota, Al = al, Doble = doble }; encuesta = e;
            e.I = S.Interactua("encuesta", new V3(0, 0, 0), 1e6f, 0f, m => encuesta == e && m.Mini == "" && Cuenta(e, m) && !e.Si.Contains(m.Id) ? tecla + " (" + (int)Math.Ceiling(e.Queda) + ")" : null, m => { if (encuesta == e && Cuenta(e, m) && e.Si.Add(m.Id)) { S.Sonido("mensaje", m.Pos, 0.6f, 15f); Contar(e); } }); e.I.Prioridad = -1000;          // cualquier otra cosa que haya al lado gana
            foreach (Monito m in S.Monitos) if (!AyudaOla2.EsJugador(m) && Cuenta(e, m)) e.Dudan.Add(m.Id); S.Toast(-1, txt, 0); S.Sonido("celular", new V3(0, 0, 0), 0.6f, 0f); return true;
        }
        static bool Cuenta(Encuesta e, Monito m) { return m.EnPie && !m.Fantasma && (e.Vota == null || e.Vota(m)); }
        void Contar(Encuesta e) { int son = 0; foreach (Monito m in S.Monitos) if (Cuenta(e, m)) son++; S.Toast(-1, e.Txt + " (" + e.Si.Count + "/" + (son / 2 + 1) + ")", 0); if (e.Si.Count >= son) e.Queda = Math.Min(e.Queda, 0.6f); }
        void TickEncuesta(float dt)
        {
            Encuesta e = encuesta; if (e == null) return; e.Queda -= dt; if (S.Tick % 18 == 0 && e.Dudan.Count > 0 && e.Queda > 0.5f) { int id = e.Dudan[e.Dudan.Count - 1]; e.Dudan.RemoveAt(e.Dudan.Count - 1); Monito m = S.Buscar(id) as Monito; if (m != null && Cuenta(e, m) && S.Azar.Prob(e.ProbMaquina)) { e.Si.Add(id); Contar(e); } }
            if (e.Queda > 0f) return; e.I.Borrar = true; encuesta = null; int si = 0, son = 0; foreach (Monito m in S.Monitos) if (Cuenta(e, m)) { int vale = m == e.Doble ? 2 : 1; son += vale; if (e.Si.Contains(m.Id)) si += vale; } e.Al(si, son);
        }

        // ---------- cada tick ----------
        public override void Tick(float dt) { TickEncuesta(dt); TickLances(dt); TickRegador(dt); TickItems(dt); }
        public override void Despues(float dt)
        {
            for (int i = 0; i < S.Monitos.Count; i++) S.Monitos[i].Marcar(Marca.Mojado, S.Monitos[i].Tiene("mojado"));
            if (actual != null && !actual.Fin) actual.Despues(dt);
        }
        void AlMensaje(int slot, MensajeCliente x)
        {
            if (S.Fase != Fase.Run || x.Tipo != "chat" && x.Tipo != "frase") return; Monito m = S.MonitoDe(slot); if (m == null || m.Fantasma || !m.EnPie) return; Hablo(m); ReglaHablo(m);
        }
        void AlGolpear(Monito m, Cuerpo c) { if (actual != null && !actual.Fin) actual.AlGolpear(m, c); GolpeConItem(m, c); }
        void AlAviso(string clave, Entidad quien, string txt)
        {
            if (S.Fase != Fase.Run) return; if (clave == "encuentro" || clave == "favor") tLance = Math.Max(tLance, TrasEncuentro); AvisoItems(clave, quien, txt);          // recién les pasó algo: que respiren
        }
        /// <summary>A los personajes de un lance y al Regador no se les hace daño.</summary>
        public override float AlDanar(Cuerpo victima, Entidad quien, float dano, string causa)
        {
            Npc n = victima as Npc; if (n != null) return n.Mente is Lance || n.Mente is Regador ? 0f : dano; Monito m = victima as Monito; if (m == null) return dano;
            if (actual != null && !actual.Fin) dano = actual.AlDanar(m, quien, dano); return dano > 0f ? DanoConItem(m, quien, dano) : 0f;
        }
    }

    /// <summary>
    /// Algo que pasa una vez en la calle: Puede (busca dónde ponerse), Partir, Tick y Limpiar. Lo que se crea con Traer, Tecla y Cosa se limpia solo.
    /// </summary>
    abstract class Lance
    {
        public readonly string Id; protected ModuloExtras X; protected Sala S; public Monito Foco; public V2 P; public float T; public bool Fin;
        readonly List<Npc> gente = new List<Npc>(); readonly List<Interactuable> teclas = new List<Interactuable>(); readonly List<Objeto> cosas = new List<Objeto>();
        protected Lance(string id) { Id = id; }
        public void Conectar(ModuloExtras x) { X = x; S = x.Sala; }
        /// <summary>Qué tan seguido sale respecto de los demás (0 = esta noche no).</summary>
        public virtual float Peso() { return 1f; }
        public virtual bool Puede() { return true; }
        public abstract void Partir();
        public abstract void Tick(float dt);
        public virtual void Despues(float dt) { }
        public virtual void AlGolpear(Monito m, Cuerpo c) { }
        public virtual float AlDanar(Monito m, Entidad quien, float dano) { return dano; }
        protected virtual void AlLimpiar() { }
        public void Limpiar()
        {
            AlLimpiar(); Fin = true; foreach (Interactuable i in teclas) i.Borrar = true; foreach (Objeto o in cosas) o.Borrar = true; foreach (Npc n in gente) if (!n.Borrar) n.Caduca = 8f; teclas.Clear(); cosas.Clear(); gente.Clear();
            S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "lance:" + Id, N = 0f, Pos = P.Con(0f), Para = -1 });
        }
        /// <summary>Los que nadie está moviendo igual pisan el suelo y se frenan.</summary>
        public void Quietos() { for (int i = 0; i < gente.Count; i++) if (!gente[i].Borrar && !andando.Contains(gente[i])) S.MoverNpc(gente[i], new V2(0, 0), 0f); andando.Clear(); }
        readonly HashSet<Npc> andando = new HashSet<Npc>();
        protected void Andar(Npc n, V2 a, float vel) { andando.Add(n); V2 d = a - n.Mov.Pos.XZ; S.MoverNpc(n, d.Largo > 0.3f ? d.Normal : new V2(0, 0), d.Largo > 0.3f ? vel : 0f); }

        static readonly string[] Relleno = { "colado", "vago_disco", "curao_bandejon", "velero", "el_pegote" };
        /// <summary>Un personaje del lance; si esa ficha no está, un curado cualquiera. Null si no hay ninguno (los lances funcionan igual).</summary>
        protected Npc Traer(string id, V2 p, float rumbo = 0f)
        {
            Npc n = S.Fichas.Npc(id) != null ? S.CrearNpc(id, p, rumbo) : null; for (int i = 0; n == null && i < Relleno.Length; i++) if (S.Fichas.Npc(Relleno[i]) != null) n = S.CrearNpc(Relleno[i], p, rumbo); if (n == null) return null; n.Mente = this; n.Dueno = -1; n.Hostil = false; gente.Add(n); return n;
        }
        protected Interactuable Tecla(V3 p, float radio, float seg, Func<Monito, string> texto, Action<Monito> hacer, int prioridad = 1)
        { Interactuable i = S.Interactua("lance", p, radio, seg, m => !Fin && AyudaOla2.Libre(m) ? texto(m) : null, m => { if (!Fin) hacer(m); }); i.Prioridad = prioridad; teclas.Add(i); return i; }
        protected Objeto Cosa(TipoObjeto t, V3 p, string item, float radio = 0.5f) { Objeto o = S.CrearObjeto(t, p, -1f, 0, item); o.Radio = radio; cosas.Add(o); return o; }
        protected V3 Piso(V2 p) { return AyudaOla2.Suelo(S, p); }
        protected float D(Monito m) { return AyudaOla2.Dist(m, P); }
        protected Monito Maquina(float radio, Func<Monito, bool> si = null) { Monito r = null; float md = radio; foreach (Monito m in S.Monitos) if (!AyudaOla2.EsJugador(m) && AyudaOla2.Libre(m) && AyudaOla2.Afuera(m) && (si == null || si(m)) && D(m) < md) { md = D(m); r = m; } return r; }
        protected bool Hay(string ficha) { foreach (Monito m in S.Monitos) if (m.Ficha.Id == ficha && m.EnPie && !m.Fantasma) return true; return false; }
        protected bool AlgunoCerca(float radio) { foreach (Monito m in S.Monitos) if (m.EnPie && !m.Fantasma && D(m) < radio) return true; return false; }
        /// <summary>Un punto de la calle hacia donde va el foco, entre min y max metros. False si no hay uno alcanzable.</summary>
        protected bool Adelante(float min, float max)
        {
            CasaAmigo c = S.Mundo.BuscarCasa(Foco.Ficha.Id); V2 yo = Foco.Pos.XZ, dir = Foco.Vel.XZ.Largo > 1f ? Foco.Vel.XZ.Normal : c != null ? (c.Reja - yo).Normal : Mate.Dir(Foco.Rumbo);
            for (int i = 0; i < 8; i++) { V2 q = S.Mundo.Caminable(S.Mundo.PuntoCalle(S.Azar, i < 6 ? yo + dir * ((min + max) * 0.5f) : yo, i < 6 ? 0f : min, i < 6 ? (max - min) * 0.5f : max)); float d = V2.Dist(q, yo); if (d < min * 0.7f || d > max * 1.4f || S.Mundo.SoloAuto(q.X, q.Z) || S.Mundo.EnRio(q.X, q.Z) || !S.Mundo.Ruta(yo, q, ruta, ModoRuta.Libre)) continue; P = q; return true; }
            return false;
        }
        protected static readonly List<V2> ruta = new List<V2>();
        protected void Aviso(string txt, float radio = 45f) { foreach (Monito m in S.Monitos) if (m.Jugador >= 0 && !m.Fantasma && D(m) < radio) S.Toast(m, txt, 0); }
        protected static bool Comun(Npc n) { return !n.Borrar && n.Hostil && n.Ficha.Clase != "jefa" && n.Vida > 0f; }
        protected static bool Jefa(Npc n) { return !n.Borrar && n.Ficha.Clase == "jefa"; }
        protected void Ruido(Entidad e, int radio) { if (e != null) S.Aviso("ruido", e, radio.ToString()); }
    }
}
