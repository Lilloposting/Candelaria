using System;
using System.Collections.Generic;

namespace Cande
{
    public enum Paso : byte { Guardado, ALaVista, Cerrado }

    /// <summary>
    /// Algo que pasa en el camino. Una clase por encuentro y todas con el mismo ciclo: ElegirLugar (al partir la run) → Armar (cuando alguien se acerca: personajes, cosas y teclas)
    /// → Pasar (cada tick) → AlTerminarMini (resultados) → AlCerrar. Si se van todos antes de jugarlo se guarda (Desarmar) y vuelve a aparecer después.
    /// Lo que se crea con Crear, Poner, Tecla, Sentar y compañía se limpia solo: nadie queda pegado si se cierra a la mitad.
    /// </summary>
    public abstract class Encuentro
    {
        public int Num; public string Id = ""; public Paso Paso; public V2 Pos; public float Rumbo;
        /// <summary>Lugar del mapa donde quedó, o vacío si está en plena calle.</summary>
        public string LugarId = "";
        /// <summary>Alguien ya lo jugó (o lo está jugando).</summary>
        public bool Jugado;
        /// <summary>Si no hay lugar cerca puede instalarse en la calle, y si pasa mucho rato sin nada se les adelanta (Mudar). Los que ya son de una casa no se mueven.</summary>
        public virtual bool Movil { get { return true; } }
        /// <summary>Lugares del mapa donde puede salir, sin orden: gana el más cercano a la ruta.</summary>
        protected virtual string[] Donde { get { return Nada; } }
        /// <summary>Lo que se lee al acercarse a 40 m, una vez por jugador.</summary>
        protected virtual string Aviso { get { return null; } }
        protected virtual void AlAvisar(Monito m) { }
        protected virtual float RadioAviso { get { return 40f; } }
        /// <summary>Gente de relleno que trae (para no pasarse de 12 a la vez).</summary>
        public virtual int Personajes { get { return 4; } }
        protected static readonly string[] Nada = new string[0];

        protected ModuloEncuentros M; protected Sala S; protected Trazado T;
        protected readonly List<Npc> gente = new List<Npc>(); protected readonly List<Objeto> cosas = new List<Objeto>(); protected readonly List<Interactuable> teclas = new List<Interactuable>(); protected readonly List<Auto> autos = new List<Auto>();
        struct Agarre { public Monito M; public Estado E; public V3 Sale; public Auto A; public float Lado; }
        readonly List<Agarre> agarres = new List<Agarre>(); readonly HashSet<int> avisados = new HashSet<int>(); readonly HashSet<int> paradas = new HashSet<int>();
        float sinNadie, tFrase;
        public IList<Npc> Gente { get { return gente; } }
        public IList<Objeto> Objetos { get { return cosas; } }
        public IList<Interactuable> Teclas { get { return teclas; } }

        internal void Conectar(ModuloEncuentros m, Sala s, Trazado t) { M = m; S = s; T = t; }

        // ---------- el ciclo ----------
        /// <summary>Decide dónde queda. False = esta noche no sale.</summary>
        public virtual bool ElegirLugar() { return M.Ubicar(this, Donde, 150f) || Movil && M.EnLaCalle(this, false); }
        /// <summary>Alguien se acercó: crear personajes, cosas y teclas.</summary>
        protected abstract void Armar();
        protected virtual void Pasar(float dt) { }
        /// <summary>Se acabó: lo propio de cada uno (devolver plata, soltar algo). Lo creado se limpia solo.</summary>
        protected virtual void AlCerrar() { }
        /// <summary>Se fueron todos sin terminarlo.</summary>
        protected virtual void AlGuardar() { }
        /// <summary>Lo cambian de sitio antes de que alguien lo vea. Todo lo demás se calcula en Armar.</summary>
        internal void Mudar(V2 p, float rumbo) { if (Paso == Paso.Guardado && Movil) { Pos = p; Rumbo = rumbo; LugarId = ""; } }
        /// <summary>Hay algo a medio jugar: no se guarda aunque se alejen.</summary>
        public virtual bool Ocupado { get { return M.Jugando(this); } }

        /// <summary>Terminó un minijuego suelto. s.Resultado: 1, 0.5, 0 o -1 (interrumpido, la apuesta ya se devolvió). Pone s.Lucas para la pantalla.</summary>
        public virtual void AlTerminarMini(Sesion s) { }
        /// <summary>Terminó una partida de varios.</summary>
        public virtual void AlTerminarPartida(Partida p) { }
        public virtual void AlGolpear(Monito quien, Cuerpo a) { }
        public virtual void AlAviso(string clave, Monito quien, string txt) { }

        internal void Aparecer() { Paso = Paso.ALaVista; sinNadie = 0f; Armar(); }
        internal void Vivir(float dt)
        {
            if (Paso == Paso.Guardado) { if ((S.Tick + Num * 7) % 15 == 0 && M.JugadorCerca(Pos, 95f) != null && M.HayCupo(this)) Aparecer(); return; }
            if (gente.Count > 0) MoverGente();
            if (Paso == Paso.Cerrado) return;
            if (tFrase > 0f) tFrase -= dt; Sostener();
            if (S.Tick % 15 == Num % 15) { Avisar(); if (Ocupado || M.JugadorCerca(Pos, 130f) != null) sinNadie = 0f; else if ((sinNadie += 0.5f) >= 10f) { Desarmar(); return; } }
            Pasar(dt);
        }
        void Avisar()
        {
            if (Aviso == null) return;
            foreach (Monito m in S.Monitos) if (m.Jugador >= 0 && m.EnPie && !avisados.Contains(m.Jugador) && D(m, Pos) < RadioAviso) { avisados.Add(m.Jugador); S.Toast(m, Aviso, 0); AlAvisar(m); M.Actividad(); }
        }
        /// <summary>Se terminó para siempre. La gente se queda 20 s más y se va.</summary>
        public void Cerrar()
        {
            if (Paso == Paso.Cerrado) return; Paso = Paso.Cerrado; M.CortarMinis(this); AlCerrar(); SoltarATodos();
            foreach (Interactuable i in teclas) i.Borrar = true; teclas.Clear();
            foreach (Npc n in gente) { n.Caduca = 20f; n.Hostil = false; n.Extra = 0; if (n.EstadoIA == Propio) { n.EstadoIA = Quieto; n.Meta = n.Mov.Pos.XZ; } }
            foreach (Objeto o in cosas) if (!o.Borrar) o.Queda = o.Queda < 0f ? 20f : Math.Min(o.Queda, 20f); cosas.Clear(); foreach (Auto a in autos) M.Olvidar(a); autos.Clear();
        }
        /// <summary>Nadie cerca: se borra todo y queda guardado como estaba.</summary>
        public void Desarmar()
        {
            if (Paso != Paso.ALaVista) return; Paso = Paso.Guardado; M.CortarMinis(this); AlGuardar(); SoltarATodos();
            foreach (Interactuable i in teclas) i.Borrar = true; teclas.Clear(); foreach (Npc n in gente) n.Borrar = true; gente.Clear(); foreach (Objeto o in cosas) o.Borrar = true; cosas.Clear(); foreach (Auto a in autos) a.Borrar = true; autos.Clear();
        }

        // ---------- crear ----------
        protected const string Quieto = "quieto", Propio = "propio";
        protected V3 Piso(V2 p) { return p.Con(S.Mundo.Suelo(p.X, p.Z, 2f)); }
        /// <summary>Punto caminable a tantos metros adelante y a la derecha del encuentro.</summary>
        protected V2 Al(float adelante, float derecha) { V2 d = Mate.Dir(Rumbo); return S.Mundo.Caminable(Pos + d * adelante + d.Derecha * derecha); }
        /// <summary>Un personaje del encuentro. Con relleno = true se salta si ya hay 12. Null si el catálogo viene vacío.</summary>
        protected Npc Crear(string ficha, V2 p, float rumbo, bool relleno = false)
        {
            if (relleno && M.GenteViva >= ModuloEncuentros.MaxGente) return null; FichaNpc f = M.FichaDe(ficha); if (f == null) return null;
            Npc n = S.CrearNpc(f.Id, p, rumbo); n.Dueno = -1; n.Mente = this; n.Hostil = false; n.EstadoIA = Quieto; n.Meta = n.Mov.Pos.XZ; gente.Add(n); return n;
        }
        /// <summary>Un ruedo de curados mirando al centro.</summary>
        protected void Curados(int cuantos, V2 centro, float radio, float desde = 0f, float abanico = Mate.DosPI, bool adentro = false) { for (int i = 0; i < cuantos; i++) { float a = desde + abanico * (i + 0.5f) / cuantos; V2 p = centro + Mate.Dir(a) * radio; Npc n = Crear("colado", p, a + Mate.PI, true); if (adentro) Meter(n, p); } }
        /// <summary>Lo pone justo ahí aunque sea adentro de un sitio con reja (Caminable lo dejaría en la vereda).</summary>
        protected void Meter(Npc n, V2 p) { if (n == null) return; V3 q = Piso(p); if (S.Mundo.Libre(q + new V3(0, 0.05f, 0), Reglas.Radio, Reglas.Alto)) { n.Poner(q); n.Casa = n.Meta = p; } }
        protected Objeto Poner(TipoObjeto t, V2 p, int extra = 0, float rumbo = 0f, float radio = 0.5f) { Objeto o = S.CrearObjeto(t, Piso(p)); o.Extra = (byte)extra; o.Rumbo = rumbo; o.Radio = radio; cosas.Add(o); return o; }
        protected Objeto Poner(Utileria u, V2 p, float rumbo = 0f, float radio = 0.5f) { return Poner(TipoObjeto.Utileria, p, (int)u, rumbo, radio); }
        protected Auto PonerAuto(TipoAuto t, V2 p, float rumbo) { Auto a = S.CrearAuto(t, p, rumbo); autos.Add(a); return a; }
        /// <summary>Algo que se hace con E. Solo para jugadores libres; texto null = ahora no.</summary>
        protected Interactuable Tecla(string tipo, V3 p, float radio, float segundos, Func<Monito, string> texto, Action<Monito> hacer, Entidad sigue = null)
        {
            Interactuable i = S.Interactua(tipo, p, radio, segundos, m => Paso == Paso.ALaVista && M.Libre(m) ? texto(m) : null, m => { if (Paso == Paso.ALaVista && M.Libre(m)) hacer(m); });
            i.Prioridad = 1; i.LugarId = LugarId; if (sigue != null) i.Sigue = sigue.Id; teclas.Add(i); return i;
        }
        /// <summary>Como Tecla, pero la decide entera el encuentro (para soltar algo que se lleva con las dos manos).</summary>
        protected Interactuable TeclaPara(string tipo, V3 p, float radio, Func<Monito, string> texto, Action<Monito> hacer)
        { Interactuable i = S.Interactua(tipo, p, radio, 0f, m => Paso == Paso.ALaVista && m.EnPie && m.Mini == "" ? texto(m) : null, hacer); i.Prioridad = 2; i.LugarId = LugarId; teclas.Add(i); return i; }
        protected void Quitar(Interactuable i) { if (i == null) return; i.Borrar = true; teclas.Remove(i); }
        protected static bool Vivo(Npc n) { return n != null && !n.Borrar; }

        // ---------- la gente ----------
        /// <summary>El que está Quieto vuelve a su puesto y mira al jugador más cercano. Al Propio lo mueve su encuentro.</summary>
        void MoverGente()
        {
            for (int i = gente.Count - 1; i >= 0; i--)
            {
                Npc n = gente[i]; if (n.Borrar) { gente.RemoveAt(i); continue; } if (n.EstadoIA != Quieto) continue; V2 d = n.Meta - n.Mov.Pos.XZ; float l = d.Largo;
                if (l > 0.5f) S.MoverNpc(n, d * (1f / l), Math.Min(2.4f, l * 2f)); else { S.MoverNpc(n, new V2(0, 0), 0f); if ((S.Tick + n.Id) % 10 == 0) Mirar(n, M.JugadorCerca(n.Mov.Pos.XZ, 12f)); }
            }
        }
        protected void Mirar(Npc n, Entidad a) { if (a != null) { n.Mov.Rumbo = Mate.GirarHacia(n.Mov.Rumbo, Mate.Rumbo(a.Pos.XZ - n.Mov.Pos.XZ), 0.8f); n.SincPos(); } }
        /// <summary>Camina hacia un punto. True cuando llegó a menos de radio.</summary>
        protected bool Ir(Npc n, V2 p, float rapidez, float radio) { V2 d = p - n.Mov.Pos.XZ; float l = d.Largo; if (l <= radio) { S.MoverNpc(n, new V2(0, 0), 0f); return true; } S.MoverNpc(n, d * (1f / l), rapidez); return false; }
        /// <summary>Dice una frase del documento o de su ficha, sin atropellarse con las anteriores.</summary>
        protected void Di(Entidad e, IList<string> frases, bool altiro = false)
        {
            if (e == null || !altiro && tFrase > 0f) return; tFrase = 2.5f; Npc n = e as Npc;
            if (n != null && n.Ficha.Frases.Count > 0 && (frases == null || S.Azar.Prob(0.4f))) S.DecirUna(n, n.Ficha.Frases); else S.DecirUna(e, frases);
        }
        protected void Di(Entidad e, string frase) { if (e != null) { tFrase = 2.5f; S.Decir(e, frase); } }

        // ---------- tener a alguien sentado, escondido o arriba de un auto ----------
        /// <summary>Lo deja sentado, adentro o en un auto. Se suelta solo si lo botan, si se cierra el encuentro o con Largar.</summary>
        protected void Agarrar(Monito m, Estado e, V3 donde, float rumbo, Auto auto = null, float lado = 0f)
        {
            S.Soltar(m); agarres.Add(new Agarre { M = m, E = e, Sale = m.Mov.Pos, A = auto, Lado = lado }); m.Poner(donde); m.Mov.Rumbo = m.Rumbo = rumbo; m.Mov.Estado = e; m.Mov.T = 0f; m.Usando = 0; m.TUsando = 0f;
        }
        protected bool Agarrado(Monito m) { for (int i = 0; i < agarres.Count; i++) if (agarres[i].M == m) return true; return false; }
        protected int Agarrados { get { return agarres.Count; } }
        /// <summary>Lo suelta de pie donde estaba antes de agarrarlo, o en p.</summary>
        protected void Largar(Monito m, V2? p = null)
        {
            for (int i = agarres.Count - 1; i >= 0; i--)
            {
                Agarre a = agarres[i]; if (a.M != m) continue; agarres.RemoveAt(i); if (m.Mov.Estado != a.E || m.Llego) return; m.Mov.Estado = Estado.DePie; m.Mov.T = 0f; m.Mov.Vel = new V3(0, 0, 0); m.Mov.EnSuelo = true;
                if (p.HasValue) S.Mandar(m, p.Value); else if (a.A != null) S.Mandar(m, a.A.Pos.XZ + Mate.Dir(a.A.Rumbo).Derecha * (1.9f + a.Lado)); else m.Poner(a.Sale); return;
            }
        }
        protected void SoltarATodos() { while (agarres.Count > 0) Largar(agarres[agarres.Count - 1].M); }
        void Sostener()
        {
            for (int i = agarres.Count - 1; i >= 0; i--)
            {
                Agarre a = agarres[i]; if (a.M.Mov.Estado != a.E || a.M.Llego || !a.M.Vivo) { agarres.RemoveAt(i); continue; } a.M.Quieto = 0f;          // está en algo: no se queda dormido por quedarse quieto
                if (a.A != null) { if (a.A.Borrar) { Largar(a.M); continue; } V2 d = Mate.Dir(a.A.Rumbo); a.M.Mov.Pos = a.A.Pos + (d.Derecha * a.Lado).Con(0.35f); a.M.Mov.Rumbo = a.A.Rumbo; a.M.Pos = a.M.Mov.Pos; }
            }
        }

        // ---------- premios y castigos ----------
        /// <summary>Le paga a uno, con la barra de los amigos que estén a 5 m (+10% cada uno, hasta 30%). Devuelve cuánto fue.</summary>
        protected int Premiar(Monito m, int lucas) { if (lucas <= 0) return 0; int n = M.ConBarra(m, lucas); S.DarPlata(m, n); return n; }
        /// <summary>Reparte entre varios lo más parejo que se pueda; las que sobran van para los primeros.</summary>
        protected int Repartir(IList<Monito> ms, int lucas) { if (ms.Count == 0 || lucas <= 0) return 0; int n = M.ConBarra(ms[0], lucas), c = n / ms.Count, r = n % ms.Count; for (int i = 0; i < ms.Count; i++) { int k = c + (i < r ? 1 : 0); if (k > 0) S.DarPlata(ms[i], k); } return n; }
        /// <summary>Cobra lo que haya, hasta esa cantidad. Devuelve cuánto pagó.</summary>
        protected int Cobrar(Monito m, int lucas, Entidad quien = null) { int n = Math.Min(m.Plata, lucas); if (n > 0) S.Pagar(m, n); if (n < lucas && quien != null && m.Jugador >= 0) S.Decir(quien, n == 0 ? "¿Nada? Jajaja. Ya, anda no más" : "¿Eso es todo? Ya, filo"); return n; }
        /// <summary>Daño de juego: nunca deja a nadie con menos de 10 de vida.</summary>
        protected void Castigar(Monito m, float dano, string causa) { float d = Math.Min(dano, m.Vida - 10f); if (d > 0f) S.Danar(m, null, d, causa); }
        protected void Botar(Monito m, V2 hacia, float fuerza, float segundos) { S.Flop(m, (hacia.Largo2 > 0.001f ? hacia.Normal * fuerza : new V2(0, 0)).Con(2f), segundos); S.Visual("estrellas", m.Pos + new V3(0, 1.8f, 0), segundos, m.Id); }
        protected void CargarPoder(Monito m) { m.Recarga = 0f; S.Visual("chispas", m.Pos, 1f, m.Id); }
        protected void Curadera(Monito m, float n) { m.Curadera = Mate.Limitar(m.Curadera + n, Math.Min(m.Curadera, Reglas.CuraderaPiso), 100f); }
        /// <summary>Va arriba de algo con ruedas: tantos metros por segundo sin cansarse, apriete o no el botón de correr, y le cuesta doblar.</summary>
        protected static void Rodar(Monito m, float metros) { m.Poner("sin_frenos", 0.3f, metros / (m.Ent.Tiene(Boton.Correr) && !m.Ent.Tiene(Boton.Agachar) ? Reglas.Correr : Reglas.Caminar)); }
        protected void Ruido(Entidad de, string metros) { S.Aviso("ruido", de, metros); }
        protected void Regalar(Monito m, string item, int cuantos = 1) { M.DarOBotar(m, item, cuantos); }
        /// <summary>Le cuenta como parada y como que este encuentro ya se jugó.</summary>
        protected void Participa(Monito m) 
        {
            Jugado = true; M.Actividad(); if (!paradas.Add(m.Id)) return; string l = LugarId != "" ? LugarId : "enc_" + Id; S.Parada(m, l); S.Aviso("encuentro", m, Id);
            foreach (Monito a in S.Monitos) if (a.Jugador < 0 && a.EnPie && V3.Dist(a.Pos, m.Pos) < 12f && paradas.Add(a.Id)) S.Parada(a, l);       // los amigos de la máquina que andan con él también estuvieron
        }
        protected static float D(Monito m, V2 p) { return ModuloEncuentros.Abajo(m) ? 1e6f : V2.Dist(m.Mov.Pos.XZ, p); }
        protected static bool EsComida(string item) { return Array.IndexOf(Comestibles, item) >= 0; }
        static readonly string[] Comestibles = { "completo", "hamburguesa", "papas", "helado", "pan_con_queso", "turbo_tasty", "empanada", "siete_carnes", "combo_499", "pizza", "miguelayo", "torta", "trencito", "cajita_feliz", "picante", "donuts", "snack_gringo", "papas_mayo", "calamar_frito", "barrita_proteina" };
        protected static bool EsTrago(string item) { return Array.IndexOf(Tragos, item) >= 0; }
        static readonly string[] Tragos = { "chela", "piscola", "ron", "six_pack", "promo", "tequila", "pipeno", "tropical_gin", "chelas_comunitarias", "piscola_hora_media" };
    }

    /// <summary>Objeto.Extra de TipoObjeto.Utileria: qué mueble o cosa del encuentro es.</summary>
    public enum Utileria : byte { Puerta = 0, Parlante = 1, Tarima = 2, Cordon = 3, Sillon = 4, Bandeja = 5, Meta = 6, Cono = 7, Congelador = 8, Letrero = 9, Pendrive = 10, Tarro = 11, Lata = 12, Torta = 13, Prestado = 14, Hielo = 15, Banca = 16, Scooter = 17, Radiografia = 18, Cocos = 19, Coco = 20 }      // 18 a 20: la clínica de ModuloClinica

    /// <summary>Junta de gente antes de partir: 4 s para que otros se sumen con E.</summary>
    public sealed class Junta
    {
        public readonly List<Monito> Quienes = new List<Monito>(); public float Queda; public int Max = 4; public bool Abierta { get { return Quienes.Count > 0; } }
        public void Partir(Monito m, float segundos = 4f, int max = 4) { Quienes.Clear(); Quienes.Add(m); Queda = segundos; Max = max; }
        public bool Sumar(Monito m) { if (!Abierta || Quienes.Contains(m) || Quienes.Count >= Max) return false; Quienes.Add(m); return true; }
        public bool Puede(Monito m) { return Abierta && Quienes.Count < Max && !Quienes.Contains(m); }
        /// <summary>True el tick en que se cumple el plazo. Se caen los que se fueron o los botaron.</summary>
        public bool Lista(float dt, Func<Monito, bool> sigue) { if (!Abierta) return false; for (int i = Quienes.Count - 1; i >= 0; i--) if (!sigue(Quienes[i])) Quienes.RemoveAt(i); if (Quienes.Count == 0) return false; Queda -= dt; return Queda <= 0f || Quienes.Count >= Max; }
        public void Vaciar() { Quienes.Clear(); }
    }
}
