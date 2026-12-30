using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Karting de carritos de supermercado: uno empuja y otro va sentado inclinándose en las curvas. Dos vueltas a cinco conos contra tres curados con casco.</summary>
    public sealed class EncKarting : Encuentro
    {
        enum Modo { Espera, Junta, Partida, Carrera, Fin }
        sealed class Carro { public Objeto O; public Monito Empuja, Va; public Npc Rival; public float Rapidez, TVolcar, TPiso, TGiro, Rumbo, Cuota = 0.10f; public int Cono, Vuelta, Lugar; public bool Salio, Fuera; public string Nombre = ""; public V2 Pos { get { return Empuja != null ? Empuja.Mov.Pos.XZ : Rival.Mov.Pos.XZ; } } }
        static readonly string[] Lugares = { "jumbo_portal", "portal", "lider", "pie_andino_mall", "pumptrack" }, FCurva = { "¡Dobla! ¡DOBLA!", "¡Me llevai muy rápido!", "¡El carro tiene una rueda mala!" }, FFin = { "Los raritos de la F1 me van a pasear", "Mi cuota de karting está sobrepasada", "Salí noveno" };
        static readonly V2[] Vuelta = { new V2(2.5f, 16f), new V2(3f, 40f), new V2(0f, 60f), new V2(-3f, 40f), new V2(-2.5f, 16f) }; static readonly float[] Rapideces = { 7.4f, 7.9f, 8.3f };
        readonly V2[] conos = new V2[5]; readonly List<Carro> carros = new List<Carro>(); Modo modo; float t; int llegaron; V2 partida; Interactuable inscribir; readonly HashSet<int> corrieron = new HashSet<int>(); Objeto semaforo; bool corridaHecha;
        protected override string[] Donde { get { return Lugares; } }
        protected override string Aviso { get { return "Carrera de carritos. Cobran inscripción"; } }
        public override int Personajes { get { return 3; } }
        public override bool Ocupado { get { return modo != Modo.Espera || base.Ocupado; } }
        public string Etapa { get { return modo.ToString(); } }
        public IList<V2> Conos { get { return conos; } }
        protected override void Armar()
        {
            modo = Modo.Espera; float r; V2 p = S.Mundo.PuntoAuto(Pos, out r); if (V2.Dist(p, Pos) > 45f) { p = Pos; r = Rumbo; } partida = S.Mundo.Caminable(p); V2 d = Mate.Dir(r), l = d.Derecha;
            for (int i = 0; i < 5; i++) { conos[i] = S.Mundo.Caminable(partida + d * Vuelta[i].Z + l * Vuelta[i].X); Poner(Utileria.Cono, conos[i] + l * (Vuelta[i].X >= 0f ? -1.4f : 1.4f), r); } semaforo = Poner(Utileria.Meta, partida - l * 4f, r); semaforo.Marcar(Marca.Brillo, true);
            carros.Clear(); for (int i = 0; i < 3; i++) { Npc n = Crear("colado", partida + l * ((i - 1) * 1.6f) + d * 1f, r); if (n == null) continue; n.EstadoIA = Propio; Carro c = new Carro { Rival = n, Rapidez = Rapideces[i], Nombre = "Un curado con casco", Rumbo = r }; c.O = Poner(TipoObjeto.Carrito, n.Pos.XZ, 0, r); carros.Add(c); }
            Monito j = M.AmigoLlamado("jadre", partida, 40f); if (j != null && carros.Count > 0) { Carro c = carros[carros.Count - 1]; c.Rapidez = 8.6f; c.Cuota = 0.25f; c.Nombre = "Jadre"; S.Decir(j, "Yo corro. Préstenme un carrito"); }
            inscribir = Tecla("karting", Piso(partida - d * 2f), 3f, 0f, m => modo != Modo.Espera && modo != Modo.Junta || corrieron.Contains(m.Id) || Corre(m) || Propios() >= 4 ? null : m.Plata >= 2 ? "Inscribirse (2 lucas)" : "Inscribirse (paga lo que tengas)", m => { if (M.Perseguido(m)) return; Cobrar(m, 2); Participa(m); corrieron.Add(m.Id); Carro c = new Carro { Empuja = m, Nombre = m.Ficha.Nombre, Rumbo = Mate.Rumbo(d) }; c.O = Poner(TipoObjeto.Carrito, m.Pos.XZ, 0, c.Rumbo); carros.Add(c); if (modo == Modo.Espera) { modo = Modo.Junta; t = 5f; } S.Toast(m, "Empujas tú. Falta alguien que se suba", 0); });
            Tecla("carrito", Piso(partida - d * 2f + l * 1.5f), 3f, 0f, m => modo == Modo.Junta && !Corre(m) && SinPasajero() != null ? "Subirse al carrito" : null, m => { Carro c = SinPasajero(); if (c == null) return; Montar(c, m); Participa(m); }).Prioridad = 2;
        }
        bool Corre(Monito m) { foreach (Carro c in carros) if (c.Empuja == m || c.Va == m) return true; return false; }
        int Propios() { int n = 0; foreach (Carro c in carros) if (c.Empuja != null) n++; return n; }
        Carro SinPasajero() { foreach (Carro c in carros) if (c.Empuja != null && c.Va == null && !c.Fuera) return c; return null; }
        void Montar(Carro c, Monito m) { c.Va = m; Agarrar(m, Estado.Sentado, c.Empuja.Pos, c.Empuja.Rumbo); Montado(c); }
        /// <summary>El carrito va adelante del que empuja, con el pasajero sentado adentro.</summary>
        void Montado(Carro c)
        {
            V2 d = Mate.Dir(c.Rumbo); if (c.Empuja != null) { c.Rumbo = c.Empuja.Mov.Rumbo; c.O.Pos = c.Empuja.Mov.Pos + (d * 0.9f).Con(0f); } else { c.Rumbo = c.Rival.Mov.Rumbo; c.O.Pos = c.Rival.Mov.Pos + (d * 0.9f).Con(0f); }
            c.O.Rumbo = c.Rumbo; if (c.Va == null) return; if (!Agarrado(c.Va)) { c.Va = null; return; } c.Va.Mov.Pos = c.O.Pos + new V3(0, 0.55f, 0); c.Va.Mov.Rumbo = c.Rumbo; c.Va.Pos = c.Va.Mov.Pos;
        }
        protected override void Pasar(float dt)
        {
            foreach (Carro c in carros) Montado(c); if (modo == Modo.Espera) { foreach (Carro c in carros) if (Vivo(c.Rival)) S.MoverNpc(c.Rival, new V2(0, 0), 0f); return; }
            t -= dt;
            if (modo == Modo.Junta)
            {
                for (int i = carros.Count - 1; i >= 0; i--) if (carros[i].Empuja != null && (!M.Libre(carros[i].Empuja) || V2.Dist(carros[i].Pos, partida) > 14f)) Sacar(carros[i]); if (Propios() == 0) { modo = Modo.Espera; return; }
                if (t > 0f) return; foreach (Carro c in carros) if (c.Empuja != null && c.Va == null) { Monito a = M.Amigo(c.Pos, 12f, x => Papeles.De(x.Ficha.Id) == Papel.SeMete || x.Ficha.Id == "valde"); if (a != null) { Montar(c, a); S.Decir(a, "Yo voy arriba"); } } modo = Modo.Partida; t = 3f; S.Sonido("campana", semaforo.Pos);
            }
            else if (modo == Modo.Partida) { foreach (Carro c in carros) if (c.Empuja != null) c.Empuja.Poner("quieto", 0.2f); if (t > 0f) { if ((int)(t + dt) != (int)t) S.Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = (int)Math.Ceiling(t) + "...", Pos = semaforo.Pos, Para = -1, Radio = 30f }); return; } modo = Modo.Carrera; t = 0f; llegaron = 0; S.Sonido("silbato", semaforo.Pos); S.Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = "¡YA! Dos vueltas a los conos", N = 1, Pos = semaforo.Pos, Para = -1, Radio = 30f }); }
            else if (modo == Modo.Carrera) Correr(dt, -t); else if (!corridaHecha && t < -1f) { corridaHecha = true; Cerrar(); }
        }
        void Sacar(Carro c) { c.Fuera = true; if (c.Va != null) { Largar(c.Va, c.Pos + Mate.Dir(c.Rumbo).Derecha); c.Va = null; } if (c.Empuja != null) c.Empuja.Sacar("sin_frenos"); c.O.Borrar = true; carros.Remove(c); }
        void Correr(float dt, float van)
        {
            bool quedan = false;
            for (int i = carros.Count - 1; i >= 0; i--)
            {
                if (i >= carros.Count) continue; Carro c = carros[i]; if (c.Salio) { if (Vivo(c.Rival)) S.MoverNpc(c.Rival, new V2(0, 0), 0f); continue; } bool mio = c.Empuja != null; if (mio) { quedan = true; if (!c.Empuja.EnPie || c.Empuja.Mini != "" || V2.Dist(c.Pos, partida) > 110f) { S.Toast(c.Empuja, "Abandonaste la carrera", 2); Sacar(c); continue; } if (van > 60f) { S.Toast(c.Empuja, "Descalificado: más de un minuto", 2); Sacar(c); continue; } }
                if (c.TPiso > 0f) { c.TPiso -= dt; if (mio) { if (c.TPiso <= 0f) { V2 v = c.Cono == 0 ? partida : conos[c.Cono - 1]; S.Mandar(c.Empuja, v); } } else S.MoverNpc(c.Rival, new V2(0, 0), 0f); continue; }
                V2 meta = conos[c.Cono]; if (mio) { Rodar(c.Empuja, c.Va != null ? c.Va.Ficha.Id == "valde" ? 9.0f : 8.6f : 8.0f); Curva(c, dt); if (c.TPiso > 0f) continue; } else Ir(c.Rival, meta, c.Rapidez, 1.5f);
                if (V2.Dist(c.Pos, meta) < 4f) { if (++c.Cono >= 5) { c.Cono = 0; c.Vuelta++; if (c.Vuelta >= 2) { Llega(c); continue; } } if (!mio && S.Azar.Prob(c.Cuota)) { c.TPiso = 3f; S.Flop(c.Rival, new V3(0, 2.5f, 0), 1.5f); S.Sonido("golpe", c.Rival.Pos); } }
                for (int k = 0; k < i; k++) { Carro o = carros[k]; if (!o.Salio && o.TPiso <= 0f && V2.Dist(o.O.Pos.XZ, c.O.Pos.XZ) < 1.2f) Topon(c, o); }
            }
            if (!quedan) { modo = Modo.Fin; t = 0f; }
        }
        /// <summary>Doblar fuerte vuelca el carrito si el pasajero no se inclina hacia ese lado.</summary>
        void Curva(Carro c, float dt)
        {
            float r = c.Empuja.Mov.Rumbo, giro = Mate.DifAngulo(c.TGiro, r) / dt; c.TGiro = r; if (Math.Abs(giro) < 1.6f || Lento(c)) { c.TVolcar = 0f; return; } if ((c.TVolcar += dt) < 0.5f) return; float p;
            if (c.Va == null) p = 0.15f; else { bool bien = c.Va.Jugador < 0 ? S.Azar.Prob(0.7f) : V2.Punto(c.Va.Ent.Mover, Mate.Dir(c.Rumbo).Derecha) * Math.Sign(giro) > 0.3f; if (bien) return; p = 0.35f; } if (S.Azar.Prob(p * dt)) Volcar(c);
        }
        static bool Lento(Carro c) { return c.Empuja.Mov.Vel.XZ.Largo < 3f; }
        void Volcar(Carro c)
        {
            c.TPiso = 2f; c.TVolcar = 0f; S.DecirUna(c.Empuja, FCurva); S.Sonido("caida", c.O.Pos); S.Visual("polvo", c.O.Pos, 1.5f); Monito v = c.Va; c.Empuja.Sacar("sin_frenos"); Castigar(c.Empuja, 12f, "se volcó en un carrito"); S.Flop(c.Empuja, (c.Empuja.Vel.XZ * 0.4f).Con(2.5f), 1.8f, 0.2f);
            if (v != null) { Largar(v, c.O.Pos.XZ); c.Va = null; Castigar(v, 12f, "se volcó en un carrito"); S.Flop(v, new V3(0, 3f, 0), 1.8f, 0.2f); }
        }
        /// <summary>De lado cae el que recibe; de frente, los dos.</summary>
        void Topon(Carro a, Carro b)
        {
            V2 da = Mate.Dir(a.Rumbo), db = Mate.Dir(b.Rumbo), v = (b.Pos - a.Pos).Normal; bool frente = V2.Punto(da, db) < -0.5f, aPega = Math.Abs(V2.Punto(da, v)) < Math.Abs(V2.Punto(db, v)); if (frente || !aPega) AlSuelo(b, v); if (frente || aPega) AlSuelo(a, v * -1f);
        }
        void AlSuelo(Carro c, V2 d) { c.TPiso = 1.5f; S.Sonido("golpe", c.O.Pos); if (c.Empuja != null) { c.Empuja.Sacar("sin_frenos"); S.Flop(c.Empuja, (d * 3f).Con(2f), 1.4f, 0.1f); } else S.Flop(c.Rival, (d * 3f).Con(2f), 1.4f); }
        void Llega(Carro c)
        {
            c.Salio = true; c.Lugar = ++llegaron; Monito m = c.Empuja; if (m == null) return; m.Sacar("sin_frenos"); if (c.Va != null) { Monito v = c.Va; Largar(v, c.Pos + Mate.Dir(c.Rumbo).Derecha * 1.2f); c.Va = null; if (c.Lugar < 3 && v.Jugador >= 0) S.Toast(v, "Llegaste " + c.Lugar + "° de copiloto", 1); }
            if (c.Lugar == 1) { Premiar(m, 8); S.Toast(m, "¡Ganaste! Te quedas el carrito 90 segundos para llevar a quien se caiga", 1); M.PrestarCarrito(m); S.Visual("confeti", m.Pos); } else if (c.Lugar == 2) { Premiar(m, 4); S.Toast(m, "Segundo lugar", 1); } else if (c.Lugar == 3) { Regalar(m, "monster"); S.Toast(m, "Tercero: un Monster y gracias", 0); } else { S.Toast(m, "Diploma de noveno", 0); S.Sonido("risa", m.Pos); S.DecirUna(m, FFin); }
            c.O.Borrar = true;
        }
        protected override void AlCerrar() { foreach (Carro c in carros) if (c.Empuja != null) c.Empuja.Sacar("sin_frenos"); carros.Clear(); modo = Modo.Fin; }
        protected override void AlGuardar() { AlCerrar(); modo = Modo.Espera; }
    }

    /// <summary>Pusieron el himno (uno inventado, el de la Rotonda): mientras suena, todos firmes; cuando se corta, se camina. Dos cortes son en falso.</summary>
    public sealed class EncHimno : Encuentro
    {
        static readonly string[] Lugares = { "medialuna" }, FFirme = { "¡Firmes, wn!", "¡Respete!", "Yo me lo sé en inglés", "Favor salir de la disco", "¿Cuántas estrofas tiene esta wea?" };
        sealed class Fila { public Monito M; public int Faltas; public bool Marcada, Perdonada; }
        readonly List<Fila> filas = new List<Fila>(); Objeto parlante; bool partio, suena; int vuelta, falso1, falso2; float t, respiro; Monito ultimo;
        protected override string[] Donde { get { return Lugares; } }
        protected override string Aviso { get { return "Pusieron el himno. FIRMES"; } }
        public override int Personajes { get { return 3; } }
        public override bool Ocupado { get { return partio; } }
        public bool Suena { get { return partio && suena; } }
        public int Faltas(Monito m) { foreach (Fila f in filas) if (f.M == m) return f.Faltas; return -1; }
        protected override void Armar() { float r; V2 p = S.Mundo.PuntoAuto(Pos, out r); PonerAuto(TipoAuto.Transito, p, r); parlante = Poner(Utileria.Parlante, Pos, Rumbo); parlante.Pos.Y += 0.2f; Curados(3, Pos, 4f); }
        protected override void Pasar(float dt)
        {
            if (!partio)
            {
                if (M.JugadorAPie(Pos, 18f) == null) return; partio = true; M.Actividad(); vuelta = 0; falso1 = S.Azar.Entre(1, 3); falso2 = S.Azar.Entre(3, 5); filas.Clear(); foreach (Monito m in S.Monitos) if (ModuloEncuentros.APie(m) && D(m, Pos) < 35f && m.Mini == "") { filas.Add(new Fila { M = m }); S.Toast(m, "Suena el himno: quieto. Cuando se corte, camina", 0); } Sonar(); return;
            }
            t -= dt; for (int i = filas.Count - 1; i >= 0; i--) { Monito m = filas[i].M; if (!m.EnPie || m.Mini != "" || D(m, Pos) > 35f) { S.Toast(m, "Te fuiste a la mitad del himno", 0); filas.RemoveAt(i); } }
            if (!HayJugador()) { if (vuelta > 0) { Cerrar(); return; } partio = suena = false; filas.Clear(); parlante.Marcar(Marca.Brillo, false); return; }          // nadie se quedó ni a la primera vuelta: no cuenta, parte de nuevo cuando llegue otro
            if (suena) { Vigilar(dt); if (t <= 0f) { suena = false; parlante.Marcar(Marca.Brillo, false); S.Sonido("aguja", parlante.Pos, 1f, 60f); if (++vuelta == 1) foreach (Fila f in filas) if (f.M.Jugador >= 0) Participa(f.M); t = vuelta == falso1 + 1 || vuelta == falso2 + 1 ? 0.5f : S.Azar.Entre(1.6f, 2.6f); if (vuelta >= 6) Terminar(); } }
            else if (t <= 0f) Sonar();
        }
        bool HayJugador() { foreach (Fila f in filas) if (f.M.Jugador >= 0) return true; return false; }
        void Sonar() { suena = true; t = S.Azar.Entre(2.2f, 4f); respiro = 0f; parlante.Marcar(Marca.Brillo, true); S.Sonido("himno", parlante.Pos, 1f, 60f); S.Visual("notas", parlante.Pos, t); ultimo = null; foreach (Fila f in filas) f.Marcada = f.Perdonada = false; Di(gente.Count > 0 ? gente[S.Azar.Entre(0, gente.Count)] : null, FFirme); }
        void Vigilar(float dt)
        {
            respiro += dt; if (S.Tick % 6 == 0) foreach (Npc n in S.Npcs) if (n.Ficha.Clase != "jefa" && !(n.Mente is Encuentro) && V2.Dist(n.Pos.XZ, Pos) < 35f) { n.Poner("quieto", 0.4f); if (n.Hostil) n.Poner("encantada", 0.4f); }       // tiesos todos, también las enemigas
            foreach (Fila f in filas)
            {
                Monito m = f.M; m.Quieto = 0f; if (f.Marcada || f.Perdonada || respiro < Mate.Mezcla(0.70f, 0.35f, Minis.Curado(m.Curadera))) continue;
                if (m.Jugador < 0) { if (m.Ficha.Id == "tala") continue; if (!m.Tiene("quieto")) m.Poner("quieto", 0.3f); if (S.Azar.Prob(0.08f * dt / 3f)) Falta(f); continue; }
                if (m.Mov.Vel.XZ.Largo > 0.6f) { ultimo = m; Falta(f); }
            }
        }
        void Falta(Fila f) { f.Marcada = true; f.Faltas++; S.Toast(f.M, f.Faltas == 1 ? "¡Falta! Te moviste con el himno" : "Otra falta. Ya te cacharon", 2); if (f.M.Jugador < 0) return; Ruido(f.M, "25"); if (gente.Count > 0) S.DecirUna(gente[S.Azar.Entre(0, gente.Count)], FFirme); }
        /// <summary>Empujar a alguien mientras suena: la falta es del que empujó.</summary>
        public override void AlGolpear(Monito quien, Cuerpo a) { if (!partio || !suena) return; foreach (Fila f in filas) { if (f.M == a) f.Perdonada = true; if (f.M == quien && !f.Marcada) Falta(f); } }
        void Terminar()
        {
            foreach (Fila f in filas)
            {
                Monito m = f.M; if (m.Jugador < 0) continue; if (f.Faltas == 0) { Premiar(m, 3); S.Curar(m, 10f); S.Toast(m, "Ni un músculo. 3 lucas por patriota de la Rotonda", 1); } else if (f.Faltas == 1) { Premiar(m, 1); S.Toast(m, "Una falta: 1 luca igual", 0); } else { S.Toast(m, "Dos faltas o más: ahora te miran feo", 2); Ruido(m, "35"); foreach (Npc n in S.Npcs) if (n.Hostil && n.Ficha.Clase != "jefa" && !(n.Mente is Encuentro) && V2.Dist(n.Pos.XZ, Pos) < 35f) { n.Objetivo = m.Id; n.Poner("marcada", 10f); } }
            }
            if (ultimo != null) S.Toast(ultimo, "Quedaste de abanderado", 0); Cerrar();
        }
        protected override void AlCerrar() { partio = suena = false; filas.Clear(); }
        protected override void AlGuardar() { AlCerrar(); }
    }

    /// <summary>El furgón de las 3:30 (viene atrasado): sale en 45 segundos o cuando alguien diga "ya, vámonos". Falta uno, tirado por ahí cerca; si lo traen, devuelven la mitad.</summary>
    public sealed class EncFurgon : Encuentro
    {
        enum Modo { Espera, Cuenta, Viaje, Fin }
        static readonly string[] Lugares = { "selvatik", "terraza_arrayan", "one" }, FChofer = { "¿Están todos? ¿Seguro?", "Yo salgo a las tres y media, sean las que sean", "Falta uno" }, FGrupo = { "El que no está se queda", "Bye bye", "¿Alguien ha visto al que falta?", "Copié la lista y borré a tres" };
        readonly List<Monito> arriba = new List<Monito>(); readonly Dictionary<int, int> pago = new Dictionary<int, int>(); Auto auto; Npc falta; Modo modo; float t, tFrase; bool completo, apuro, llamado; Lugar destino;
        protected override string[] Donde { get { return Lugares; } }
        protected override string Aviso { get { return "El furgón de las 3:30 sale en 45 segundos"; } }
        public override int Personajes { get { return 1; } }
        public override bool Ocupado { get { return modo == Modo.Cuenta && arriba.Count > 0 || modo == Modo.Viaje; } }
        public bool Completo { get { return completo; } }
        public Lugar Destino { get { return destino; } }
        public override bool ElegirLugar() { if (base.ElegirLugar() && Conviene()) return true; for (int i = 0; i < 8; i++) if (M.EnLaCalle(this, true, 0.12f, 0.6f) && Conviene()) return true; return false; }
        /// <summary>La bencinera más cercana a la casa, si acorta 120 m o más.</summary>
        bool Conviene()
        {
            float m; int k = T.MasCerca(Pos, out m); V2 casa = T.Rutas[k][T.Rutas[k].Count - 1]; destino = null; float md = 1e9f; foreach (Lugar l in S.Mundo.Lugares) if (l.Tipo == "bencinera") { float d = V2.Dist(l.Entrada, casa); if (d < md) { md = d; destino = l; } }
            return destino != null && V2.Dist(Pos, casa) - md >= 120f;
        }
        protected override void Armar()
        {
            modo = Modo.Espera; Conviene(); float r; V2 p = S.Mundo.PuntoAuto(Pos, out r); auto = PonerAuto(TipoAuto.Furgon, p, r); auto.Extra = 1; auto.EstadoAuto = "furgon"; auto.Marcar(Marca.Brillo, true); V2 l = Mate.Dir(r).Derecha; completo = llamado = false;
            falta = Crear("colado", S.Mundo.PuntoCalle(S.Azar, Pos, 35f, 50f), 0f); if (falta != null) { falta.EstadoIA = Propio; falta.Mov.Estado = Estado.Durmiendo; Tecla("falta_uno", falta.Pos, 6f, 0f, m => completo || llamado || modo != Modo.Cuenta && modo != Modo.Espera ? null : "Gritarle que ya sale el furgón", m => { llamado = true; Participa(m); S.Decir(m, "¡Ya po, que se va!"); S.Sonido("grito", m.Pos, 0.7f); falta.Mov.Estado = Estado.DePie; falta.Mov.T = 0f; S.Decir(falta, "Voy, voy, voy"); }, falta); }
            Tecla("furgon", auto.Pos + (l * 1.6f).Con(0f), 2.6f, 0f, m => modo == Modo.Viaje || modo == Modo.Fin || arriba.Count >= 10 ? null : m.Plata >= 1 ? "Subirse (1 luca por cabeza)" : "Subirse (de colado)", Subir);
            Tecla("vamonos", auto.Pos + (Mate.Dir(r) * 2.6f).Con(0f), 1.8f, 0f, m => modo == Modo.Cuenta && arriba.Count > 0 ? apuro ? "¡Espera, espera!" : "Ya, vámonos" : null, m => { apuro = !apuro; if (apuro) { t = Math.Min(t, 3f); S.Decir(m, "Ya, vámonos"); } else { t = 12f; S.Decir(m, "¡Esperen!"); } });
        }
        void Subir(Monito m)
        {
            if (M.Perseguido(m)) return; int n = Cobrar(m, 1); pago[m.Id] = n; Participa(m); Montar(m); foreach (Monito a in S.Monitos) if (a.Jugador < 0 && a.EnPie && !a.Fantasma && a.Mov.Estado == Estado.DePie && a.Cargando == 0 && arriba.Count < 10 && !arriba.Contains(a) && D(a, auto.Pos.XZ) < 14f) { if (a.Ficha.Id == "pepo" && S.Azar.Prob(0.5f)) { S.Decir(a, "Yo me bajo"); continue; } Montar(a); }
            if (modo == Modo.Espera) { modo = Modo.Cuenta; t = 45f; } if (apuro) { apuro = false; t = Math.Max(t, 6f); } S.Toast(m, completo ? "Están todos. ¿Vámonos?" : "Falta uno: está tirado " + Rumbos.Hacia(auto.Pos.XZ, falta != null ? falta.Pos.XZ : Pos) + ". Muévete para bajarte", 0);
        }
        void Montar(Monito m) { int i = arriba.Count; arriba.Add(m); Agarrar(m, Estado.EnAuto, auto.Pos, auto.Rumbo, auto, ((i % 3) - 1) * 0.6f); }
        protected override void Pasar(float dt)
        {
            for (int i = arriba.Count - 1; i >= 0; i--) { Monito m = arriba[i]; if (!Agarrado(m)) { arriba.RemoveAt(i); continue; } if (modo == Modo.Cuenta && m.Jugador >= 0 && m.Mov.T > 1f && (m.Ent.Mover.Largo2 > 0.2f || m.Apreto(Boton.Saltar))) { Largar(m, auto.Pos.XZ + Mate.Dir(auto.Rumbo).Derecha * 2.4f); arriba.RemoveAt(i); int n; if (pago.TryGetValue(m.Id, out n) && n > 0) S.DarPlata(m, n); pago.Remove(m.Id); } }
            if (falta != null && Vivo(falta)) { if (!llamado || completo) { if (falta.Mov.Estado != Estado.Durmiendo) S.MoverNpc(falta, new V2(0, 0), 0f); } else if (Ir(falta, auto.Pos.XZ, 2f, 2.4f)) { completo = true; falta.Mov.Estado = Estado.Adentro; falta.SincPos(); S.Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = "Llegó el que faltaba. Están todos", N = 1, Pos = auto.Pos, Para = -1, Radio = 60f }); } }
            if (modo != Modo.Fin && (tFrase += dt) > 10f) { tFrase = 0f; S.Sonido("bocina", auto.Pos, 0.6f, 60f); S.DecirUna(auto, S.Azar.Prob(0.7f) ? FChofer : FGrupo, 30f); }
            if (modo == Modo.Espera) { if (M.JugadorAPie(Pos, 30f) != null) { modo = Modo.Cuenta; t = 45f; } return; } t -= dt; if (modo == Modo.Cuenta && t <= 0f) Partir(); else if (modo == Modo.Viaje && t <= 0f) Llegar();
        }
        void Partir()
        {
            bool jugador = false; foreach (Monito m in arriba) jugador |= m.Jugador >= 0; if (!jugador) { S.Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = "Se fue el furgón. Vacío, como siempre", N = 0, Pos = auto.Pos, Para = -1, Radio = 60f }); modo = Modo.Fin; Cerrar(); return; }
            modo = Modo.Viaje; t = 8f; auto.Extra = 0; S.Sonido("motor", auto.Pos); foreach (Monito m in arriba) M.Cine(m, "furgon", 8f); foreach (Monito m in S.Monitos) if (m.Jugador >= 0 && m.EnPie && !arriba.Contains(m)) M.Telefono(m, "WhatsApp", "El grupo", "Foto desde el furgón. Bye bye");
        }
        void Llegar()
        {
            modo = Modo.Fin; S.Run.Hora = Math.Max(S.Run.Hora, Math.Min(S.Run.Hora + 5f / 60f, Reglas.HoraSol - 2f / 60f)); V2 p = destino != null ? destino.Entrada + Mate.Dir(destino.RumboEntrada) * 5f : Pos; List<Monito> l = new List<Monito>(arriba); arriba.Clear();
            for (int i = 0; i < l.Count; i++) { Monito m = l[i]; Largar(m, p + Mate.Dir(i * 1.1f) * (1.2f + 0.2f * i)); if (completo) { S.Curar(m, 15f); int n; if (pago.TryGetValue(m.Id, out n) && n > 0 && i % 2 == 0) S.DarPlata(m, n); } S.Toast(m, "Llegaron a " + (destino != null ? destino.Nombre : "otra parte") + (completo ? ". Fueron todos: devuelven la mitad" : ". Falta uno, pero nadie dijo nada"), completo ? 1 : 0); } Cerrar();
        }
        protected override void AlCerrar() { arriba.Clear(); modo = Modo.Fin; }
        protected override void AlGuardar() { arriba.Clear(); modo = Modo.Espera; apuro = false; }
    }
}
