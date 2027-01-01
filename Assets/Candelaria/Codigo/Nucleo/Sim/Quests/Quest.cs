using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>En qué va una quest (Evento.A de "quest"). Ofrecida: alguien la está ofreciendo y nadie ha dicho que sí.</summary>
    public enum EstadoQuest : byte { Ofrecida = 0, Activa = 1, Lista = 2, Dejada = 3, Perdida = 4 }

    /// <summary>
    /// Lo que las quests le cuentan a la vista. Todo viaja en eventos que ya existen: no hay nada nuevo en la red. Partes del texto separadas por '|'.
    /// </summary>
    public static class AvisosQuest
    {
        /// <summary>
        /// Efecto "quest|id|título|qué hacer|paso|pasos|marca|nombre del paso": A = EstadoQuest, N = segundos que quedan (0 = sin reloj), Pos = adonde ir (si marca = "1"), Para = −1.
        /// Se repite cada 4 s y en cada cambio. Al cerrar llega una vez con Lista, Dejada o Perdida: la tarjeta se muestra un rato y se va.
        /// </summary>
        public const string Quest = "quest";
        /// <summary>Efecto "tulita": A = el monito que fumó, N = segundos que le quedan volado (0 = se le pasó), Para = ese jugador. Mientras dure: el mundo verde, ovnis, extraterrestres y el sapo, solo para él.</summary>
        public const string Volado = "tulita";
        /// <summary>Efecto "sapo|frase": lo que dice el sapo, Para = el que fumó. Pos = dónde está sentado el sapo.</summary>
        public const string Sapo = "sapo";
        /// <summary>Evento Punto con este A: la marca de la quest para todos (B = 1 poner, 0 sacar; Txt = título corto).</summary>
        public const int Punto = 82;
        public static bool Es(in Evento e, string clave) { return AvisosParada.Es(e, clave); }
    }

    /// <summary>
    /// Una quest larga: 4 a 6 pasos que cruzan el pueblo. Cada paso sirve por sí solo (deja algo), así que se puede dejar a medias.
    /// El ciclo lo lleva ModuloQuests: Preparar (una vez por noche) → Buscar (¿hay dónde ofrecerla ahora?) → Ofrecer (el gancho) → Empezar (alguien dijo que sí) → Jugar (cada tick) → Cerrar.
    /// Una quest no llama a otros módulos: usa la sala (avisos, efectos, entidades) igual que ellos. Ver Docs/QUESTS.md.
    /// </summary>
    public abstract class Quest
    {
        protected ModuloQuests Q; protected Sala S;
        public readonly string Id, Titulo;
        /// <summary>Nombre corto de cada paso, en orden.</summary>
        public readonly string[] Pasos;
        public EstadoQuest Etapa { get; private set; }
        /// <summary>Paso actual, desde 0.</summary>
        public int Paso { get; private set; }
        /// <summary>Qué hay que hacer ahora, en una frase.</summary>
        public string Que { get; private set; } = "";
        /// <summary>Adónde ir. ConMarca = false: no hay un punto, el panel solo dice qué hacer.</summary>
        public V3 Donde { get; private set; }
        public bool ConMarca { get; private set; }
        /// <summary>Segundos que quedan para algo del paso (0 = sin reloj). Lo baja cada quest si lo usa.</summary>
        public float Reloj;
        /// <summary>Dónde se ofreció.</summary>
        public V3 Gancho { get; private set; }
        /// <summary>Cuándo cambió de estado o de paso (S.Tiempo).</summary>
        public float TEstado { get; private set; }
        public float TAvance { get; private set; }
        /// <summary>Los que han hecho algo de esta quest.</summary>
        public readonly List<Monito> Metidos = new List<Monito>();
        /// <summary>Cuántas veces se ofreció esta noche.</summary>
        public int Ofrecida { get; internal set; }
        /// <summary>Alguien dijo que sí alguna vez esta noche: ya no se vuelve a ofrecer.</summary>
        public bool Jugada { get; private set; }
        /// <summary>Segundos que se ofrece sin que nadie diga que sí; después el gancho se va.</summary>
        public virtual float Espera { get { return 60f; } }
        /// <summary>Sin avanzar ni un paso en este rato, y sin nadie cerca de la marca, queda a medias.</summary>
        public virtual float Paciencia { get { return 240f; } }

        internal bool Sucio;
        readonly List<Interactuable> teclas = new List<Interactuable>(); readonly List<Npc> npcs = new List<Npc>(); readonly List<Objeto> cosas = new List<Objeto>(); readonly List<Auto> autos = new List<Auto>(); readonly HashSet<string> guinos = new HashSet<string>();

        protected Quest(string id, string titulo, params string[] pasos) { Id = id; Titulo = titulo; Pasos = pasos; }
        internal void Conectar(ModuloQuests q, Sala s) { Q = q; S = s; Etapa = EstadoQuest.Dejada; }

        // ---------- lo que pone cada quest ----------
        /// <summary>Una vez por noche, al partir. False = esta noche no va (no se dan las condiciones).</summary>
        public virtual bool Preparar() { return true; }
        /// <summary>¿Hay dónde ofrecerla ahora? donde = el gancho. El armazón ya revisó la hora, la distancia a la disco y que no haya otra; aquí va lo propio.</summary>
        public abstract bool Buscar(out V3 donde);
        /// <summary>Pone el gancho: quién la ofrece y la tecla para decir que sí (que llame a Empezar).</summary>
        protected abstract void AlOfrecer(V3 donde);
        protected abstract void AlEmpezar(Monito m);
        /// <summary>Cada tick mientras está activa.</summary>
        protected abstract void Jugar(float dt);
        /// <summary>Cada tick mientras se ofrece.</summary>
        protected virtual void Esperar(float dt) { }
        /// <summary>Terminó (bien, a medias o mal). Lo puesto con Tecla, Poner y Dejar se saca solo después de esto.</summary>
        protected virtual void AlCerrar(EstadoQuest fin) { }
        internal virtual void Aviso(string clave, Entidad quien, string txt) { }
        internal virtual void Golpe(Monito m, Cuerpo a) { }
        /// <summary>Terminó la noche de uno (se durmió, lo llevaron, se fue preso).</summary>
        internal virtual void Termino(Monito m) { }
        /// <summary>Último toque a cómo se mueve un monito (lectura pura, ver Modulo.AlMover).</summary>
        internal virtual void AlMover(Monito m, ref ParamMov p) { }

        // ---------- ciclo ----------
        internal void Ofrecer(V3 donde) { Etapa = EstadoQuest.Ofrecida; Paso = 0; Que = ""; ConMarca = false; Reloj = 0f; Gancho = donde; TEstado = TAvance = S.Tiempo; Metidos.Clear(); Ofrecida++; Sucio = true; AlOfrecer(donde); }
        /// <summary>Alguien dijo que sí. Lo llama la tecla del gancho.</summary>
        protected void Empezar(Monito m)
        {
            if (Etapa != EstadoQuest.Ofrecida) return; Etapa = EstadoQuest.Activa; Jugada = true; Paso = 0; TEstado = TAvance = S.Tiempo; Sucio = true; Meter(m);
            S.Toast(-1, "Quest: " + Titulo + " (" + Pasos.Length + " pasos)", 1); S.Sonido("mensaje", m.Pos, 0.8f, 30f); S.Aviso("quest", m, Id); AlEmpezar(m);
        }
        internal void Tick(float dt) { if (Etapa == EstadoQuest.Ofrecida) Esperar(dt); else if (Etapa == EstadoQuest.Activa) Jugar(dt); QuietosLosMios(); }
        /// <summary>Pasa al paso que sigue. El que lo hizo cobra lo suyo antes de llamar a esto.</summary>
        protected void Avanzar(string porQue = "")
        {
            if (Etapa != EstadoQuest.Activa) return; Paso++; TAvance = S.Tiempo; Sucio = true; Reloj = 0f;
            if (Paso >= Pasos.Length) { Cerrar(EstadoQuest.Lista, porQue != "" ? porQue : Titulo + ": ¡lista!"); return; }
            S.Toast(-1, (porQue != "" ? porQue + ". " : "") + "Paso " + (Paso + 1) + " de " + Pasos.Length + ": " + Pasos[Paso], 1); S.Sonido("mensaje", Gancho, 0.6f, 0f);
        }
        /// <summary>Saltarse al último paso (p. ej. cuando lo que faltaba ya no tiene caso).</summary>
        protected void IrAlPaso(int k) { if (Etapa != EstadoQuest.Activa || k <= Paso || k >= Pasos.Length) return; Paso = k; TAvance = S.Tiempo; Sucio = true; S.Toast(-1, "Paso " + (Paso + 1) + " de " + Pasos.Length + ": " + Pasos[Paso], 1); }
        /// <summary>Cierra la quest. frase vacía = sin aviso.</summary>
        public void Cerrar(EstadoQuest fin, string frase)
        {
            if (Etapa != EstadoQuest.Ofrecida && Etapa != EstadoQuest.Activa) return; Etapa = fin; TEstado = S.Tiempo; ConMarca = false; Reloj = 0f; Sucio = true;
            if (frase != "") S.Toast(-1, frase, fin == EstadoQuest.Lista ? 1 : fin == EstadoQuest.Perdida ? 2 : 0);
            if (fin == EstadoQuest.Lista) { S.Sonido("victoria", Gancho, 0.8f, 0f); foreach (Monito m in Metidos) if (m.EnPie) S.Visual("confeti", m.Pos + new V3(0, 1.5f, 0), 2f, m.Id); }
            S.Aviso(fin == EstadoQuest.Lista ? "quest_lista" : fin == EstadoQuest.Perdida ? "quest_perdida" : "quest_dejada", Metidos.Count > 0 ? Metidos[0] : null, Id);
            AlCerrar(fin); Limpiar();
        }
        /// <summary>Se acabó la noche: se corta sin avisos.</summary>
        internal void Cortar() { if (Etapa == EstadoQuest.Ofrecida || Etapa == EstadoQuest.Activa) { Etapa = EstadoQuest.Dejada; AlCerrar(EstadoQuest.Dejada); } Limpiar(); }
        void Limpiar()
        {
            foreach (Interactuable i in teclas) i.Borrar = true; teclas.Clear();
            foreach (Npc n in npcs) if (!n.Borrar && S.Buscar(n.Id) == n) { n.Caduca = n.Caduca >= 0f ? Math.Min(n.Caduca, 8f) : 8f; n.Mov.Estado = n.Mov.Estado == Estado.Bailando ? Estado.DePie : n.Mov.Estado; } npcs.Clear();
            foreach (Objeto o in cosas) o.Borrar = true; cosas.Clear();
            foreach (Auto a in autos) { a.Rapidez = 0f; Q.Olvidar(a); } autos.Clear(); guinos.Clear();
        }

        // ---------- lo que se ve ----------
        /// <summary>Qué hay que hacer ahora y adónde. Sin punto: solo el texto.</summary>
        protected void Toca(string que) { if (que == Que) return; Que = que; Sucio = true; }
        protected void Toca(string que, V3 donde) { Toca(que); Ir(donde); }
        protected void Ir(V3 donde) { if (ConMarca && V3.Dist(donde, Donde) < 1.5f) return; Donde = donde; ConMarca = true; Sucio = true; }
        protected void SinMarca() { if (!ConMarca) return; ConMarca = false; Sucio = true; }

        // ---------- quién está ----------
        protected void Meter(Monito m) { if (m != null && !m.Fantasma && !Metidos.Contains(m)) Metidos.Add(m); }
        protected static bool Persona(Monito m) { return m.Jugador >= 0 && !m.Fantasma; }
        /// <summary>Hay una persona (no de la máquina) en pie a menos de r de ese punto.</summary>
        protected bool GenteCerca(V3 p, float r) { return JugadorCerca(p, r) != null; }
        protected Monito JugadorCerca(V3 p, float r) { Monito x = null; float md = r; foreach (Monito m in S.Monitos) if (Persona(m) && m.EnPie && AyudaOla2.Afuera(m)) { float d = V3.Dist(m.Pos, p); if (d < md) { md = d; x = m; } } return x; }
        /// <summary>El amigo con esa ficha (en pie o no, nunca un fantasma), o null.</summary>
        protected Monito Amigo(string ficha) { foreach (Monito m in S.Monitos) if (!m.Fantasma && m.Ficha.Id == ficha && m.Vivo && !m.Llego) return m; return null; }

        // ---------- lo que pone la quest en el mundo (se saca solo al cerrar) ----------
        /// <summary>Una tecla E. Vale solo mientras la quest está ofrecida o activa, y para quien tenga el cuerpo libre.</summary>
        protected Interactuable Tecla(V3 pos, float radio, float segundos, Func<Monito, string> texto, Action<Monito> hacer, int prioridad = 2)
        {
            Interactuable i = S.Interactua("quest", pos, radio, segundos, m => (Etapa == EstadoQuest.Ofrecida || Etapa == EstadoQuest.Activa) && m.Cargando == 0 && m.Mini == "" && m.EnPie ? texto(m) : null, m => { if (Etapa == EstadoQuest.Ofrecida || Etapa == EstadoQuest.Activa) hacer(m); }); i.Prioridad = prioridad; i.LugarId = "quest_" + Id; teclas.Add(i); return i;
        }
        /// <summary>Un personaje que maneja esta quest: nadie más lo mueve (Mente = esta quest, Dueno = −1) y el director no lo saca.</summary>
        protected Npc Poner(string ficha, V2 p, float rumbo = 0f)
        { Npc n = S.CrearNpc(ficha, S.Mundo.Caminable(p), rumbo); if (n == null) return null; n.Mente = this; n.Dueno = -1; n.Hostil = false; n.Objetivo = 0; npcs.Add(n); return n; }
        /// <summary>Una cosa en el suelo o de utilería.</summary>
        protected Objeto Dejar(TipoObjeto t, V3 p, string item = "", byte extra = 0) { Objeto o = S.CrearObjeto(t, p, -1f, 0, item); o.Extra = extra; cosas.Add(o); return o; }
        /// <summary>Un auto de la quest (parado, con brillo). Al cerrar se queda donde estaba y se borra cuando nadie lo mira.</summary>
        protected Auto PonerAuto(TipoAuto t, V2 p, float rumbo) { Auto a = S.CrearAuto(t, p, rumbo); a.Extra = 1; a.Mente = this; a.Marcar(Marca.Brillo, true); autos.Add(a); return a; }
        protected bool EsMio(Entidad e) { Npc n = e as Npc; return n != null && n.Mente == this; }
        /// <summary>Anda alguien con esa ficha que no es de esta quest (para no poner dos del mismo personaje).</summary>
        protected bool Anda(string ficha, V3 cerca = default(V3), float radio = 0f) { foreach (Npc n in S.Npcs) if (!n.Borrar && n.Ficha.Id == ficha && n.Mente != this && (radio <= 0f || V3.Dist(n.Pos, cerca) < radio)) return true; return false; }
        /// <summary>Hay cupo para alguien más sin pasarse del tope de gente del director (los peatones de relleno no cuentan).</summary>
        protected bool HayCupo(int cuantos = 1) { return ModuloDirector.Gente(S, true) + cuantos <= ModuloDirector.MaxNpcs; }
        /// <summary>Se queda a dormir donde lo invitó la quest (fundido y final con ese Donde; ver ModuloQuests.Dormir).</summary>
        protected bool Dormir(Monito m, string donde, string grande, string chico) { return Q.Dormir(m, donde, grande, chico); }
        /// <summary>Un amigo de la máquina en pie a menos de r (para que ayude o comente).</summary>
        protected Monito Maquina(V3 p, float r, Func<Monito, bool> si = null) { Monito x = null; float md = r; foreach (Monito m in S.Monitos) if (m.Jugador < 0 && !m.Fantasma && m.EnPie && AyudaOla2.Afuera(m) && (si == null || si(m))) { float d = V3.Dist(m.Pos, p); if (d < md) { md = d; x = m; } } return x; }
        /// <summary>Si ese amigo anda cerca (persona o máquina), dice su frase. Una vez por quest por cada clave.</summary>
        protected bool Guino(string ficha, V3 p, float r, string frase, string clave = null)
        {
            clave = clave ?? ficha + frase; if (guinos.Contains(clave)) return false; Monito a = Amigo(ficha); if (a == null || !a.EnPie || V3.Dist(a.Pos, p) > r) return false; guinos.Add(clave); S.Decir(a, frase); return true;
        }
        /// <summary>Lo que un personaje de la quest no deja de decir: una frase cada tantos segundos, sin repetir la última.</summary>
        protected void Charla(Npc n, IList<string> frases, ref float t, float dt, float cada) { if (n == null || (t += dt) < cada) return; t = 0f; S.DecirUna(n, frases); }
        /// <summary>El local más cercano entre min y max metros de ahí, lejos de la disco, que venda algo que cumpla. null si no hay.</summary>
        protected Lugar Local(V2 de, float min, float max, Func<ItemInfo, bool> vende)
        {
            Lugar r = null; float md = max; foreach (Lugar l in S.Mundo.Lugares)
            {
                float d = V2.Dist(l.Entrada, de); if (d >= md || d < min || l.Id == "candelaria" || !Q.LejosDeLaDisco(l.Entrada)) continue; bool si = false;
                foreach (Oferta o in CartaLugares.Ofertas(l.Id, S.Mundo, S.Run.Semilla, S.Run.Hora)) if (o.Item != null && vende(o.Item)) { si = true; break; }
                if (si) { md = d; r = l; }
            }
            return r;
        }
        /// <summary>Saca una cosa de la mano o del bolsillo (con el aviso que dibuja la vista).</summary>
        protected void Sacarle(Monito m, int k) { string c = m.Items[k]; m.Cantidad[k]--; if (m.Cantidad[k] <= 0) { m.Items[k] = null; m.Cantidad[k] = 0; } S.Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = c, N = 0, Pos = m.Pos, Para = -1, Radio = 40 }); }
        /// <summary>En qué casilla lleva algo de esa lista (por tipo), o −1.</summary>
        protected static int Trae(Monito m, params string[] cosas) { for (int i = m.Items.Length - 1; i >= 0; i--) if (m.Cantidad[i] > 0 && m.Items[i] != null && Array.IndexOf(cosas, Cosas.Tipo(m.Items[i])) >= 0) return i; return -1; }
        /// <summary>Los míos que no están caminando se quedan parados donde están (con gravedad y choques).</summary>
        void QuietosLosMios() { for (int i = npcs.Count - 1; i >= 0; i--) { Npc n = npcs[i]; if (n.Borrar || S.Buscar(n.Id) != n) { npcs.RemoveAt(i); continue; } if (n.TEstado != S.Tiempo) S.MoverNpc(n, new V2(0, 0), 0f); } }
        /// <summary>Camina hacia ese punto (marca que ya se movió en este tick). True al llegar.</summary>
        protected bool Caminar(Npc n, V2 a, float vel, float llega = 1.2f)
        {
            V2 d = a - n.Mov.Pos.XZ; float l = d.Largo; n.TEstado = S.Tiempo; if (l < llega) { S.MoverNpc(n, new V2(0, 0), 0f); return true; }
            S.MoverNpc(n, d * (1f / l), vel); return false;
        }
        /// <summary>Sigue una ruta de la calle. i = el punto que toca. True al llegar al último.</summary>
        protected bool Seguir(Npc n, List<V2> ruta, ref int i, float vel)
        {
            while (i < ruta.Count - 1 && V2.Dist(n.Mov.Pos.XZ, ruta[i]) < 1.6f) i++; if (ruta.Count == 0) return true;
            return Caminar(n, ruta[Math.Min(i, ruta.Count - 1)], vel, 1.2f) && i >= ruta.Count - 1;
        }
        /// <summary>Lleva un auto de la quest por una ruta (acelera de a poco y dobla suave). True al llegar al último punto: queda parado. extra = false no toca Auto.Extra (en los autos de tránsito es el color).</summary>
        protected bool Manejar(Auto a, List<V2> ruta, ref int i, float vel, float dt, bool extra = true)
        {
            a.Rapidez = Mate.Hacia(a.Rapidez, vel, 6f * dt); float paso = a.Rapidez * dt;
            while (paso > 0f && i < ruta.Count) { V2 d = ruta[i] - a.Pos.XZ; float l = d.Largo; if (l < 0.05f) { i++; continue; } float k = Math.Min(paso, l); V2 p = a.Pos.XZ + d * (k / l); a.Pos = p.Con(S.Mundo.Suelo(p.X, p.Z, a.Pos.Y + 1f)); a.Rumbo = Mate.GirarHacia(a.Rumbo, Mate.Rumbo(d), 0.12f); if (k >= l) i++; paso -= k; }
            if (i < ruta.Count) { if (extra) a.Extra = 0; return false; } a.Rapidez = 0f; if (extra) a.Extra = 1; return true;
        }
        protected void Mirar(Npc n, V3 p) { V2 d = p.XZ - n.Mov.Pos.XZ; if (d.Largo2 > 0.04f) n.Mov.Rumbo = n.Rumbo = Mate.Rumbo(d); }
        /// <summary>Que esa persona vea un globo de lo que pide ese personaje (lo dibuja la interfaz de los favores): Efecto "antojo:clave", B = avance 0..100.</summary>
        protected void Antojo(Npc n, string clave, float avance = 0f, float segundos = 4f)
        { if (n != null) S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "antojo:" + clave, A = n.Id, B = Mate.Limitar((int)(avance * 100f), 0, 100), N = segundos, Pos = n.Pos, Para = -1, Radio = ModuloFavores.SeVe }); }
        /// <summary>La tarjeta de "favor cumplido" con sus premios (misma clave que ModuloFavores) y los premios de verdad.</summary>
        protected void Premiar(Monito m, Npc de, string premios)
        {
            if (de != null) S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "favor:" + de.Ficha.Id + "|" + premios, A = m.Id, B = de.Id, N = 1f, Pos = de.Pos, Para = -1, Radio = ModuloFavores.SeVe }); S.Sonido("victoria", m.Pos, 0.5f, 18f);
            foreach (string d in premios.Split('+'))
            {
                int k = d.IndexOf(':'); string que = k < 0 ? d : d.Substring(0, k), x = k < 0 ? "" : d.Substring(k + 1); float v; if (!AyudaOla2.Numero(x, out v)) v = 0f;
                switch (que)
                {
                    case "item": { int c = 1, j = x.IndexOf('*'); if (j > 0) { int.TryParse(x.Substring(j + 1), out c); x = x.Substring(0, j); } if (!S.Dar(m, x, c)) { Objeto o = S.CrearObjeto(TipoObjeto.Item, AyudaOla2.Suelo(S, m.Pos.XZ + Mate.Dir(m.Rumbo) * 0.8f, m.Pos.Y + 1f) + new V3(0, 0.1f, 0), 120f, m.Id, x); o.Cantidad = c; o.Marcar(Marca.Brillo, true); } break; }
                    case "lucas": if (!S.DarPlata(m, (int)v)) { Objeto o = S.CrearObjeto(TipoObjeto.Item, m.Pos + new V3(0.6f, 0.1f, 0), 180f, 0, Cosas.Lucas); o.Cantidad = (int)v; o.Marcar(Marca.Brillo, true); } break;
                    case "vida": S.Curar(m, v); break;
                    case "sueno": S.Despabilar(m, v); m.Quieto = 0f; break;
                    case "poder": m.Recarga = 0f; S.Visual("luz", m.Pos + new V3(0, 1f, 0), 1.5f, m.Id); break;
                    case "pila": m.Mov.Pila = Reglas.PilaMax; m.Poner("pila_infinita", 8f); break;
                    case "pacos": m.Poner("pase", 180f); break;
                }
            }
        }

        // ---------- dónde ----------
        static readonly List<V2> tmp = new List<V2>();
        /// <summary>Un punto de la calle entre min y max metros de ahí, a pie, fuera del río y lejos de la disco. False si no hay.</summary>
        protected bool Sitio(V2 de, float min, float max, out V2 p)
        {
            p = de; for (int i = 0; i < 12; i++)
            {
                V2 q = S.Mundo.Caminable(S.Mundo.PuntoCalle(S.Azar, de, min, max)); float d = V2.Dist(q, de);
                if (d < min * 0.6f || d > max * 1.5f || S.Mundo.SoloAuto(q.X, q.Z) || S.Mundo.EnRio(q.X, q.Z) || !Q.LejosDeLaDisco(q) || !S.Mundo.Ruta(de, q, tmp, ModoRuta.Calle)) continue; p = q; return true;
            }
            return false;
        }
        protected V3 Suelo(V2 p) { return AyudaOla2.Suelo(S, p); }
    }
}
