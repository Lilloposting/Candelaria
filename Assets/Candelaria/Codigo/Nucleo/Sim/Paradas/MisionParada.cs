using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Una parada con misión. El ciclo es siempre el mismo: Empezar → Jugar (cada tick) → Ganar, Perder o, si no queda nadie, Abandonar.
    /// Quien aprieta algo de la misión queda en Gente: esos son los que cobran. Adentro de un local (L) o al aire libre (L = null, Centro y Radio).
    /// </summary>
    public abstract class MisionParada
    {
        protected ModuloParadas P; protected Sala S;
        /// <summary>Id de la parada: mcdo, copec, liquidos, plaza, after, cerro…</summary>
        public readonly string Id, Nombre; public string LugarId = "";
        public LocalInterior L; public V3 Centro; public float Radio = 14f;
        public bool Jugando { get; private set; }
        /// <summary>Cerrada: esta noche ya no se puede. Enfria: segundos para volver a intentarlo.</summary>
        public bool Cerrada; public float T, Queda, Enfria; public int Intentos; public EstadoMision Ultima = EstadoMision.Abandonada;
        public readonly List<Monito> Gente = new List<Monito>();
        protected bool Limpia;                                    // sin errores: si llega así al final, sale perfecta
        protected readonly List<Tarea> Tareas = new List<Tarea>();
        /// <summary>Algo que también sabe hacer la máquina. Cede: segundos que espera a que lo haga un jugador, si hay alguno en la misión.</summary>
        protected sealed class Tarea { public Interactuable I; public bool Varios; public float Cede, Desde; public int Visto = -99; }
        string que = ""; int hecho, total; float tAviso, tSolos, tLetrero;

        protected MisionParada(string id, string nombre) { Id = id; Nombre = nombre; }
        internal void Conectar(ModuloParadas p, Sala s) { P = p; S = s; Preparar(); }

        // ---------- lo que pone cada parada ----------
        /// <summary>Una vez por run: los puntos con E.</summary>
        protected abstract void Preparar();
        protected abstract void AlEmpezar(Monito m);
        protected abstract void Jugar(float dt);
        /// <summary>Siempre, aunque no haya nadie ni misión.</summary>
        public virtual void Fondo(float dt) { }
        /// <summary>Haya o no misión, mientras haya alguien cerca.</summary>
        public virtual void Siempre(float dt) { }
        protected virtual void AlTerminar(EstadoMision fin) { }
        /// <summary>Llegó el primero o se fue el último: poner y sacar a la gente del local.</summary>
        public virtual void Poblar(bool si) { if (!si) P.SacarActores(this); }
        /// <summary>Dónde se para un amigo de la máquina que no tiene nada que hacer.</summary>
        public virtual V3 PuestoDe(Monito m, int i) { return Centro + (Mate.Dir(i * 2.4f + 0.6f) * 2.2f).Con(0f); }
        /// <summary>Lo que hay que decidir a mano para la máquina, antes de mirar las tareas. True si ya le escribió qué hacer.</summary>
        public virtual bool Guiar(Monito m, out Interactuable usar, out V3 ir) { usar = null; ir = m.Mov.Pos; return false; }
        /// <summary>Le pegaron a uno de los personajes de esta parada.</summary>
        public virtual void AlGolpe(Monito quien, Cuerpo a) { }
        /// <summary>Se cruzó la puerta o se puso a correr… Cada parada mira lo suyo. TextoSalir: qué dice la puerta por dentro (null = lo de siempre).</summary>
        public virtual string TextoSalir(Monito m) { return null; }
        /// <summary>Antes de salir. False si se queda adentro (o si ya no hay a quién sacar).</summary>
        public virtual bool AlSalir(Monito m) { return true; }
        public virtual void AlCaerse(Monito m, string item, Objeto o) { }
        /// <summary>Alguien terminó ese minijuego en un encuentro de la calle: si calza con esta parada, vale aquí también.</summary>
        internal virtual void DeEncuentro(Monito m, string tipo, bool gano) { }

        // ---------- quién está ----------
        public bool Aqui(Monito m) { return L != null ? P.LocalDe(m) == L : P.LocalDe(m) == null && V3.Dist(m.Mov.Pos, Centro) < Radio; }
        protected int Presentes { get { int n = 0; for (int i = 0; i < S.Monitos.Count; i++) if (S.Monitos[i].EnPie && Aqui(S.Monitos[i])) n++; return n; } }
        public void Participa(Monito m) { if (!Jugando || Gente.Contains(m)) return; Gente.Add(m); if (LugarId != "") S.Parada(m, LugarId); P.Paro(m); tAviso = 0f; }
        /// <summary>Cuántos amigos de m están a menos de r del punto.</summary>
        protected int Barra(Monito m, V3 p, float r) { int n = 0; for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o != m && o.EnPie && Aqui(o) && V3.Dist(o.Mov.Pos, p) < r) n++; } return n; }
        /// <summary>Se puede partir: no está en eso, no está cerrada y a alguien de los que están le falta el premio.</summary>
        public bool Disponible(Monito m)
        {
            if (Jugando || Cerrada || Enfria > 0f || !m.EnPie || m.Cargando != 0) return false; if (P.LeFalta(m, Id)) return true;
            for (int i = 0; i < S.Monitos.Count; i++) if (S.Monitos[i].EnPie && Aqui(S.Monitos[i]) && P.LeFalta(S.Monitos[i], Id)) return true; return false;
        }

        // ---------- ciclo ----------
        public void Empezar(Monito m, float segundos, string frase)
        {
            if (Jugando) return; Jugando = true; Limpia = true; T = 0f; tLetrero = 0f; Queda = segundos; Intentos++; tSolos = 0f; Gente.Clear(); que = ""; hecho = 0; total = 0; SortearSucesos(); Participa(m);
            for (int i = 0; i < S.Monitos.Count; i++) if (Aqui(S.Monitos[i])) S.Toast(S.Monitos[i], Nombre + ": " + frase, 1);
            S.Aviso("mision", m, Id); AlEmpezar(m);
        }
        internal void Tick(float dt)
        {
            if (Enfria > 0f) Enfria -= dt; int hay = Presentes; if (hay > 0) Siempre(dt); if (!Jugando) return;
            T += dt; Queda -= dt; for (int i = 0; i < Gente.Count; i++) if (Aqui(Gente[i]) && Gente[i].Mov.Estado != Estado.Durmiendo) Gente[i].Quieto = Math.Min(Gente[i].Quieto, Reglas.QuietoUno - 2f);      // está en algo: no se queda pegado
            bool queda = false; for (int i = 0; i < Gente.Count; i++) queda |= Gente[i].EnPie && Aqui(Gente[i]); tSolos = queda ? 0f : tSolos + dt;
            if (tSolos > 6f) { Fin(EstadoMision.Abandonada, ""); return; }
            if (Queda <= 0f) { SeAcabo(); return; }
            Suceder(dt); if (!Jugando) return; Jugar(dt); if (!Jugando) return;
            tAviso -= dt; if (tAviso <= 0f) { tAviso = 5f; Contarles(EstadoMision.EnCurso, Gente); }
        }
        protected virtual void SeAcabo() { Perder("Se acabó el tiempo"); }
        /// <summary>Qué hay que hacer ahora, para la pantalla.</summary>
        protected void Toca(string texto, int van = 0, int son = 0) { if (que == texto && hecho == van && total == son) return; bool nuevo = que != texto; que = texto; hecho = van; total = son; tAviso = 0f; if (!nuevo || T < tLetrero) return; tLetrero = T + 2.5f; for (int i = 0; i < Gente.Count; i++) S.Toast(Gente[i], texto, 0); }
        public string QueToca { get { return que; } }
        void Contarles(EstadoMision e, List<Monito> l) { string t = AvisosParada.Mision + "|" + Id + "|" + que + "|" + hecho + "|" + total; for (int i = 0; i < l.Count; i++) if (l[i].Jugador >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = t, A = (int)e, B = L != null ? L.Indice : -1, N = Math.Max(0f, Queda), Pos = Centro, Para = l[i].Jugador }); }
        protected void Ganar(string frase) { if (!Jugando) return; Fin(Limpia ? EstadoMision.Perfecta : EstadoMision.Ganada, frase); }
        protected void Perder(string porque) { if (!Jugando) return; Fin(EstadoMision.Perdida, porque); }
        void Fin(EstadoMision e, string frase)
        {
            Jugando = false; Ultima = e; Enfria = e == EstadoMision.Perdida ? 25f : e == EstadoMision.Abandonada ? 8f : 12f; TerminarSuceso(); que = frase; hecho = total = 0; Contarles(e, Gente);
            for (int i = 0; i < Gente.Count; i++) { Monito m = Gente[i]; if (P.Minis.Abierto(m)) P.Minis.Cerrar(m); if (frase != "") S.Toast(m, frase, e == EstadoMision.Perdida ? 2 : 1); }
            AlTerminar(e); if (e == EstadoMision.Ganada || e == EstadoMision.Perfecta) P.Premiar(this, e == EstadoMision.Perfecta); else if (e == EstadoMision.Perdida) for (int i = 0; i < Gente.Count; i++) if (Gente[i].EnPie) S.Despabilar(Gente[i], ModuloParadas.SuenoConsuelo);
            S.Aviso(e == EstadoMision.Perdida ? "mision_perdida" : e == EstadoMision.Abandonada ? "mision_abandonada" : "mision_ganada", Gente.Count > 0 ? Gente[0] : null, Id);
        }
        /// <summary>Corta sin premio ni castigo (terminó la run).</summary>
        internal void Cortar() { Jugando = false; }

        // ---------- puntos con E ----------
        /// <summary>Un punto del plano. texto devuelve null cuando no toca. Si es tarea, los amigos de la máquina también la hacen (varios: más de uno a la vez).</summary>
        protected Interactuable Punto(string id, float segundos, Func<Monito, string> texto, Action<Monito> hacer, bool tarea = true, bool varios = false, int prioridad = 1, float cede = 3f)
        { PuntoInterior p; L.Plano.Punto(id, out p); return EnPunto(L.AMundo(p.Pos), p.Radio, segundos, texto, hacer, tarea, varios, prioridad, cede); }
        protected Interactuable EnPunto(V3 pos, float radio, float segundos, Func<Monito, string> texto, Action<Monito> hacer, bool tarea = true, bool varios = false, int prioridad = 1, float cede = 3f)
        {
            Interactuable i = S.Interactua("parada", pos, radio, segundos, m => m.Mini == "" && m.Cargando == 0 && !P.Minis.Abierto(m) ? texto(m) : null, m => { Participa(m); hacer(m); }); i.Prioridad = prioridad; if (tarea) Tareas.Add(new Tarea { I = i, Varios = varios, Cede = cede }); return i;
        }
        /// <summary>La primera tarea que ese monito puede hacer ahora y que nadie más de la máquina tomó.</summary>
        internal Interactuable TareaPara(Monito m)
        {
            bool gente = false; if (Jugando) for (int k = 0; k < Gente.Count; k++) gente |= Gente[k].EnPie && !P.EsMaquina(Gente[k]) && Aqui(Gente[k]);
            for (int k = 0; k < Tareas.Count; k++)
            {
                Tarea t = Tareas[k]; if (t.I.Borrar || t.I.Texto(m) == null) continue; if (S.Tick - t.Visto > 20) t.Desde = S.Tiempo; t.Visto = S.Tick; if (gente && P.EsMaquina(m) && S.Tiempo - t.Desde < t.Cede || !t.Varios && P.TomadaPorOtro(m, t.I)) continue; return t.I;
            }
            return null;
        }
        protected static string Lucas(int n) { return n + (n == 1 ? " luca" : " lucas"); }

        // ---------- sucesos: 1 o 2 por visita, sin repetir hasta que salgan todos ----------
        /// <summary>Los ids de lo que puede pasar aquí.</summary>
        public abstract string[] Sucesos { get; }
        /// <summary>Parte el suceso. Devuelve cuántos segundos dura, o 0 si ahora no corresponde.</summary>
        protected abstract float Pasa(string id);
        protected virtual void MientrasPasa(string id, float dt) { }
        /// <summary>Terminó. solo = nadie lo atendió.</summary>
        protected virtual void DejaDePasar(string id, bool solo) { }
        public string Suceso { get; private set; }
        protected float TSuceso { get; private set; }
        /// <summary>Alguien lo resolvió: no hay castigo al terminar.</summary>
        protected bool Resuelto; float quedaSuceso; readonly List<string> cola = new List<string>(), vistos = new List<string>(); readonly List<float> cuando = new List<float>();
        void SortearSucesos()
        {
            Tareas.RemoveAll(t => t.I.Borrar); Suceso = ""; cola.Clear(); cuando.Clear(); List<string> l = new List<string>(); foreach (string s in Sucesos) if (!vistos.Contains(s)) l.Add(s); if (l.Count < 2) { vistos.Clear(); l.Clear(); l.AddRange(Sucesos); }
            S.Azar.Barajar(l); cola.AddRange(l); int n = S.Azar.Prob(0.65f) ? 2 : 1; cuando.Add(S.Azar.Entre(5f, 12f)); if (n > 1) cuando.Add(S.Azar.Entre(26f, 38f));
        }
        void Suceder(float dt)
        {
            if (Suceso != "") { TSuceso += dt; quedaSuceso -= dt; if (quedaSuceso <= 0f || Resuelto) TerminarSuceso(); else MientrasPasa(Suceso, dt); return; }
            if (cuando.Count == 0 || T < cuando[0]) return; cuando.RemoveAt(0); while (cola.Count > 0) { string s = cola[0]; cola.RemoveAt(0); if (Empieza(s)) return; }
        }
        bool Empieza(string s) { Resuelto = false; TSuceso = 0f; float d = Pasa(s); if (d <= 0f) return false; Suceso = s; quedaSuceso = d; if (!vistos.Contains(s)) vistos.Add(s); Avisar(s, 1, d); return true; }
        /// <summary>Hace pasar algo ahora mismo (pruebas y consola).</summary>
        public bool Provocar(string id) { if (!Jugando) return false; TerminarSuceso(); return Empieza(id); }
        void TerminarSuceso() { if (string.IsNullOrEmpty(Suceso)) return; string s = Suceso; Suceso = ""; DejaDePasar(s, !Resuelto); P.SacarActores(this, s); Avisar(s, 0, 0f); }
        void Avisar(string s, int a, float n) { S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = AvisosParada.Suceso + "|" + Id + "|" + s, A = a, B = L != null ? L.Indice : -1, N = n, Pos = Centro, Para = -1, Radio = 60f }); }
        protected void ATodos(string txt, int tono = 0) { for (int i = 0; i < S.Monitos.Count; i++) if (Aqui(S.Monitos[i])) S.Toast(S.Monitos[i], txt, tono); }
    }
}
