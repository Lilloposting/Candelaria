using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Lo que pasa en el camino. Cada noche reparte 7 u 8 encuentros cerca de las rutas a las casas (ModuloEncuentros.Reparto), los hace aparecer cuando alguien se acerca,
    /// abre y revisa los minijuegos (aquí), suelta sucesos chicos entremedio (Sucesos.cs) y hace funcionar los items nuevos (ModuloEncuentros.Items).
    /// Entre runs recuerda qué quedó afuera: eso no se borra.
    /// </summary>
    public sealed partial class ModuloEncuentros : Modulo
    {
        public const int MaxGente = 12;
        /// <summary>Multiplica las lucas que se ganan en los encuentros (redondea para abajo, mínimo 1). 1 = los números de ENCUENTROS.md.</summary>
        public static float FactorLucas = 1f;

        /// <summary>Los encuentros de esta noche, en el orden en que se eligieron.</summary>
        public readonly List<Encuentro> Noche = new List<Encuentro>();
        public readonly List<Sesion> Sesiones = new List<Sesion>();
        readonly List<Partida> partidas = new List<Partida>(); readonly List<Auto> restos = new List<Auto>();
        sealed class Practica { public JuegoMini J; public int Desde; }
        readonly Dictionary<int, Practica> practicas = new Dictionary<int, Practica>();
        float sinNada; bool unJugador;
        /// <summary>Segundos desde que a alguien le pasó algo.</summary>
        public float SinNada { get { return sinNada; } }

        protected override void AlConectar()
        {
            S.AlMensaje += AlMensaje; S.AlAviso += AlAviso; S.AlGolpear += AlGolpear;
            S.AlHerir += (c, quien, dano, causa) => { if (quien == null) return; for (int i = Sesiones.Count - 1; i >= 0; i--) if (Sesiones[i].M == c) Interrumpir(Sesiones[i]); };
        }
        public override void IniciarRun() { sinNada = 0f; CartaLugares.Semilla = S.Run.Semilla; CartaLugares.Hora = S.Run.Hora; RepartirNoche(); PartirSucesos(); PartirItems(); contarAfter = true; }
        bool contarAfter;
        /// <summary>En el primer tick, cuando ya partieron todos los módulos: les cuenta a las paradas en qué casa es el after (aviso "after_en", txt = índice).</summary>
        void ContarAfter() { contarAfter = false; EncAfter a = Buscar("after") as EncAfter; if (a != null && a.Casa >= 0) S.Aviso("after_en", null, a.Casa.ToString()); }
        public override void TerminarRun()
        {
            for (int i = Sesiones.Count - 1; i >= 0; i--) if (i < Sesiones.Count) Interrumpir(Sesiones[i]); foreach (KeyValuePair<int, Practica> p in practicas) FinPractica(p.Key, p.Value.J.Tipo, 0f); practicas.Clear();
            foreach (Encuentro e in Noche) if (e.Paso == Paso.ALaVista) e.Desarmar(); LimpiarSucesos(); Noche.Clear(); Sesiones.Clear(); partidas.Clear(); restos.Clear(); rejas.Clear(); encargos.Clear(); LimpiarItems();
        }

        public override void Tick(float dt)
        {
            CartaLugares.Semilla = S.Run.Semilla; CartaLugares.Hora = S.Run.Hora; if (S.Tick % 30 == 1) unJugador = Jugadores() <= 1;
            if (contarAfter) ContarAfter(); AtajarEmpujones(); TickMinis(dt); TickEncargos(dt);
            for (int i = 0; i < Noche.Count; i++) Noche[i].Vivir(dt);
            sinNada += dt; if (Sesiones.Count > 0) sinNada = 0f; TickSucesos(dt); if (sinNada > 90f) Adelantar();
            TickItems(dt); if (S.Tick % 30 == 7) TickRejas();
            for (int i = restos.Count - 1; i >= 0; i--) if (restos[i].Borrar || (S.Tick + i) % 30 == 0 && JugadorCerca(restos[i].Pos.XZ, 60f) == null) { restos[i].Borrar = true; restos.RemoveAt(i); }
        }

        // ---------- ayudas para los encuentros ----------
        internal void Actividad() { sinNada = 0f; }
        internal void Olvidar(Auto a) { restos.Add(a); }
        public int GenteViva { get { int n = 0; for (int i = 0; i < S.Npcs.Count; i++) if (S.Npcs[i].Mente is Encuentro && !S.Npcs[i].Borrar) n++; return n; } }
        internal bool HayCupo(Encuentro e) { return GenteViva + Math.Min(e.Personajes, 3) <= MaxGente || JugadorCerca(e.Pos, 40f) != null; }
        int Jugadores() { int n = 0; foreach (Asiento a in S.Asientos) if (a != null && !a.EsBot) n++; return n; }
        /// <summary>Hay una sola persona jugando.</summary>
        public bool Solo { get { return unJugador; } }
        /// <summary>Anda en un interior (la disco, un local por dentro): viven bajo tierra en el mismo x/z de su lugar, así que para lo que pasa en la calle no está.</summary>
        public static bool Abajo(Monito m) { return m.Mov.Pos.Y < -30f; }
        /// <summary>El jugador más cercano que ande a pie y sin nada abierto. Los que van pasando en auto no parten nada.</summary>
        public Monito JugadorAPie(V2 p, float radio) { Monito r = null; float md = radio * radio; foreach (Monito m in S.Monitos) if (m.Jugador >= 0 && APie(m) && m.Mini == "") { float d = V2.Dist2(m.Mov.Pos.XZ, p); if (d < md) { md = d; r = m; } } return r; }
        /// <summary>En la calle y parado sobre sus dos pies: ni sentado, ni en un auto, ni en el suelo.</summary>
        public static bool APie(Monito m) { return m.EnPie && !m.Fantasma && !Abajo(m) && (m.Mov.Estado == Estado.DePie || m.Mov.Estado == Estado.Aire); }
        public Monito JugadorCerca(V2 p, float radio) { Monito r = null; float md = radio * radio; foreach (Monito m in S.Monitos) if (m.Jugador >= 0 && m.EnPie && !Abajo(m)) { float d = V2.Dist2(m.Mov.Pos.XZ, p); if (d < md) { md = d; r = m; } } return r; }
        /// <summary>De pie, con las manos libres y sin nada abierto.</summary>
        public bool Libre(Monito m) { return m.Jugador >= 0 && Disponible(m); }
        /// <summary>Lo mismo que Libre, pero también sirve para los de la máquina.</summary>
        public static bool Disponible(Monito m) { return APie(m) && m.Mini == "" && m.CargadoPor == 0 && m.Cargando == 0 && !m.Tiene("manos"); }
        /// <summary>Viene una enemiga detrás de él: ahora no se puede jugar. Le avisa, salvo que se pregunte callado (los que revisan solos, sin que nadie apriete E).</summary>
        public bool Perseguido(Monito m, bool callado = false)
        {
            foreach (Npc n in S.Npcs) if (n.Hostil && !n.Borrar && !(n.Mente is Encuentro) && n.Objetivo == m.Id && n.Es(Marca.Persiguiendo) && V3.Dist(n.Pos, m.Pos) < 12f) { if (!callado) S.Toast(m, "Ahora no, te vienen siguiendo", 2); return true; }
            return false;
        }
        /// <summary>La ficha pedida o, si el catálogo no la trae, la que más se le parezca.</summary>
        internal FichaNpc FichaDe(string id)
        {
            FichaNpc f = S.Fichas.Npc(id); if (f != null) return f; FichaNpc otra = null;
            foreach (FichaNpc x in S.Fichas.Npcs) { if (x.Clase == "jefa") continue; if (x.Id == "colado") return x; if (otra == null || otra.Hostil && !x.Hostil) otra = x; } return otra;
        }
        /// <summary>El amigo de la máquina que cumpla y esté más cerca.</summary>
        internal Monito Amigo(V2 p, float radio, Func<Monito, bool> si = null)
        { Monito r = null; float md = radio; foreach (Monito m in S.Monitos) if (m.Jugador < 0 && m.EnPie && !m.Fantasma && !Abajo(m) && (m.Mov.Estado == Estado.DePie || m.Mov.Estado == Estado.Aire) && m.Cargando == 0 && (si == null || si(m))) { float d = V2.Dist(m.Mov.Pos.XZ, p); if (d < md) { md = d; r = m; } } return r; }
        internal Monito AmigoLlamado(string ficha, V2 p, float radio) { foreach (Monito m in S.Monitos) if (m.Jugador < 0 && m.Ficha.Id == ficha && m.EnPie && !m.Fantasma && !Abajo(m) && V2.Dist(m.Mov.Pos.XZ, p) < radio) return m; return null; }
        /// <summary>Alguien del grupo (jugador o máquina) con esa ficha, en pie.</summary>
        internal Monito DelGrupo(string ficha) { foreach (Monito m in S.Monitos) if (m.Ficha.Id == ficha && !m.Fantasma && m.EnPie) return m; return null; }
        /// <summary>Premio con la barra (10% por amigo a 5 m, hasta 30%). Redondea para abajo: con premios chicos la barra no puede regalar una luca entera.</summary>
        internal int ConBarra(Monito m, int lucas)
        {
            int n = 0; foreach (Monito a in S.Monitos) if (a != m && a.EnPie && !a.Fantasma && V3.Dist(a.Pos, m.Pos) < 5f) { if (a.Jugador >= 0 || Papeles.De(a.Ficha.Id) != Papel.Pasa && Papeles.De(a.Ficha.Id) != Papel.Estorba) n++; }
            int propina = 0; foreach (Monito a in S.Monitos) if (a.Jugador < 0 && a.EnPie && !a.Fantasma && Papeles.De(a.Ficha.Id) == Papel.Graba && V3.Dist(a.Pos, m.Pos) < 10f) propina = 1;           // el video subió al tiro
            return Math.Max(1, (int)(lucas * FactorLucas * (1f + 0.1f * Math.Min(3, n)) + 0.001f)) + propina;
        }
        internal void DarOBotar(Monito m, string item, int cuantos = 1)
        {
            if (cuantos <= 0 || S.Dar(m, item, cuantos)) return;
            Objeto o = S.CrearObjeto(TipoObjeto.Item, m.Pos + new V3(0, 0.1f, 0), 180f, m.Id, item); o.Cantidad = cuantos; S.Toast(m, "No te cabe: quedó en el suelo", 0);
        }
        internal void Telefono(Monito m, string app, string titulo, string texto) { if (m.Jugador >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Telefono, Txt = app + "|" + titulo + "|" + texto, A = m.Id, Para = m.Jugador }); }
        internal void Cine(Monito m, string clave, float segundos) { if (m.Jugador >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Cine, Txt = clave, A = m.Id, N = segundos, Pos = m.Pos, Para = m.Jugador }); }
        /// <summary>Les pide a los amigos de la máquina que se queden en un radio de esa entidad (lo cumple ModuloAmigos con el efecto "puesto").</summary>
        internal void Llamar(Monito a, float segundos, float radio, Entidad junto) { if (a.Jugador < 0) a.Poner("puesto", segundos, radio, junto != null ? junto.Id : 0); }

        readonly List<int> rejas = new List<int>();
        internal void MoverReja(int casa, bool abierta) { S.Mundo.AbrirReja(casa, abierta); S.Emitir(new Evento { Tipo = TipoEvento.Reja, A = casa, N = abierta ? 2f : 0f, Pos = S.Mundo.Casas[casa].Reja.Con(0f), Para = -1 }); }
        /// <summary>Cierra la reja cuando ya no quede nadie adentro ni en la pasada: nadie se queda encerrado.</summary>
        internal void CerrarReja(int casa) { if (!rejas.Contains(casa)) rejas.Add(casa); }
        internal void DejarAbierta(int casa) { rejas.Remove(casa); }
        void TickRejas()
        {
            for (int i = rejas.Count - 1; i >= 0; i--) { CasaAmigo c = S.Mundo.Casas[rejas[i]]; bool hay = false; foreach (Monito m in S.Monitos) hay |= !m.Fantasma && !m.Llego && (V2.Dist(m.Pos.XZ, c.Reja) < 3f || V2.Dist(m.Pos.XZ, c.Pos) < 16f); if (hay) continue; MoverReja(rejas[i], false); rejas.RemoveAt(i); }
        }
        /// <summary>Casa a la que se le puede hacer una fiesta o tocar el timbre: su dueño no anda en el grupo, nadie va para allá y se llega caminando.</summary>
        internal bool CasaAjena(int i)
        {
            CasaAmigo c = S.Mundo.Casas[i]; if (c.Lejos || c.Afuera || T.Casas.Contains(i) || i == S.Run.CasaDestino) return false; foreach (Monito m in S.Monitos) if (EsDe(c, m.Ficha.Id)) return false; return true;
        }
        /// <summary>Casa del último after (casa distinta cada noche); se acuerda entre runs.</summary>
        internal int UltimoAfter = -1;

        /// <summary>Algo que pasa dentro de un rato, atado a su encuentro. Si se cierra antes, no pasa.</summary>
        struct Encargo { public float T; public Encuentro E; public Action Que; }
        readonly List<Encargo> encargos = new List<Encargo>();
        internal void En(float segundos, Encuentro e, Action que) { encargos.Add(new Encargo { T = segundos, E = e, Que = que }); }
        void TickEncargos(float dt) { for (int i = encargos.Count - 1; i >= 0; i--) { if (i >= encargos.Count) continue; Encargo x = encargos[i]; x.T -= dt; if (x.T > 0f) { encargos[i] = x; continue; } encargos.RemoveAt(i); if (x.E == null || x.E.Paso == Paso.ALaVista) x.Que(); } }

        void AlAviso(string clave, Entidad quien, string txt)
        {
            Monito m = quien as Monito; if (clave == "practicar") { Practicar(m, txt); return; } if (S.Fase != Fase.Run || m == null) return;
            for (int i = 0; i < Noche.Count; i++) if (Noche[i].Paso == Paso.ALaVista) Noche[i].AlAviso(clave, m, txt);
            if (clave == "prueba_paco") control.PedidaPorPaco(m); else if (clave == "waja") AlWajear(m); else if (clave == "tomo") AlTomarAlgo(m);
        }
        void AlGolpear(Monito quien, Cuerpo a) { for (int i = 0; i < Noche.Count; i++) if (Noche[i].Paso == Paso.ALaVista) Noche[i].AlGolpear(quien, a); for (int i = 0; i < sucesos.Count; i++) if (sucesos[i].Paso == Paso.ALaVista) sucesos[i].AlGolpear(quien, a); }
        public override float AlDanar(Cuerpo victima, Entidad quien, float dano, string causa) { Npc n = victima as Npc; return n != null && n.Mente is Encuentro ? 0f : dano; }      // la gente de los encuentros se cae y reclama, pero no se muere
    }
}
