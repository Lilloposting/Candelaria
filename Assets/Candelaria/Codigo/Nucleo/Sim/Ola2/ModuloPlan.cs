using System;
using System.Collections.Generic;
using System.Text;

namespace Cande
{
    /// <summary>
    /// ¿Dónde vamos? Votación al salir y durante la noche, el plan del grupo, un punto por persona, "voy" o "paso" y la sugerencia al ver un lugar conocido.
    /// Nadie está obligado. Durante la noche el plan vigente vale por cada jugador que no votó: para botarlo hay que convencer a los demás.
    /// Avisa a los demás módulos: "plan" (txt = "lugar:id", "casa:apodo" o vacío), "plan_cumplido" (quien, txt = destino) y "voy" (un amigo de la máquina va a ese punto, txt = "x|z"). Escucha "after_en" (txt = índice de la casa): desde ahí se puede votar "lugar:after".
    /// </summary>
    public sealed class ModuloPlan : Modulo
    {
        public const float DuraPrimera = 15f, DuraOtra = 12f, EntreVotaciones = 40f, Llega = 12f, Juntos = 22f, Lejitos = 40f, RadioVer = 45f, EntreSugerencias = 20f, DuraSugerencia = 7f, SuenoCumplido = 10f, EsperaPunto = 0.8f, EntrePropuestas = 120f;
        /// <summary>El voto de un jugador vale por dos de la máquina.</summary>
        public const int PesaJugador = 2;

        sealed class Voto { public int Clave; public string Por; public bool Jugador; public int Orden; }
        sealed class Marca3 { public int Clave; public Monito De; public V3 Pos; public string Txt, Destino; public float Queda; public readonly Dictionary<int, bool> Resp = new Dictionary<int, bool>(); }
        struct Pensando { public Monito M; public float T; public int Punto; }       // Punto = clave del punto que va a contestar; Vota = va a votar
        const int Vota = -100;

        /// <summary>"lugar:id", "casa:apodo" o vacío: cada uno a la suya.</summary>
        public string Plan { get; private set; } = "";
        public V2 PosPlan { get; private set; }
        /// <summary>Segundos que le quedan a la votación; 0 = no hay.</summary>
        public float Queda { get; private set; }
        public int Votaciones { get; private set; }

        readonly List<Voto> votos = new List<Voto>(); readonly List<Marca3> puntos = new List<Marca3>(); readonly List<Pensando> pensando = new List<Pensando>();
        readonly HashSet<int> venianDeLejos = new HashSet<int>(); readonly HashSet<string> premiados = new HashSet<string>(), sugeridos = new HashSet<string>();
        readonly Dictionary<int, float> tSugerencia = new Dictionary<int, float>(), tHabla = new Dictionary<int, float>(); readonly float[] tPunto = new float[Reglas.MaxJugadores]; readonly Asiento[] aqui = new Asiento[Reglas.MaxJugadores]; readonly float[] tPropuso = new float[Reglas.MaxJugadores];
        readonly List<string> opciones = new List<string>(); readonly StringBuilder sb = new StringBuilder();
        bool primera, cumplido, defiende, hayAfter; V2 posAfter; float tDesde, tCumplido, tMaquina; int orden, segundo;

        protected override void AlConectar() { S.AlMensaje += AlMensaje; S.AlTerminar += m => { if (S.Fase == Fase.Run) Borrar(AyudaOla2.Clave(m)); }; S.AlAviso += (clave, q, txt) => { if (clave == "after_en" && S.Fase == Fase.Run) Conocer(txt); }; }
        public override void IniciarRun() { Limpiar(); primera = true; tMaquina = S.Azar.Entre(35f, 60f); }
        public override void TerminarRun() { Limpiar(); }
        void Limpiar()
        {
            votos.Clear(); puntos.Clear(); pensando.Clear(); venianDeLejos.Clear(); premiados.Clear(); sugeridos.Clear(); tSugerencia.Clear(); tHabla.Clear(); Plan = ""; Queda = 0f; Votaciones = 0; cumplido = defiende = hayAfter = false; tDesde = tCumplido = 0f; orden = segundo = 0;
            for (int i = 0; i < tPunto.Length; i++) { tPunto[i] = -99f; tPropuso[i] = -999f; aqui[i] = null; }
        }

        // ---------- destinos ----------
        /// <summary>Dónde queda un destino. Además de lo del mapa conoce el after de esta noche.</summary>
        bool Ubicar(string d, out V2 p) { if (d == Destinos.After) { p = posAfter; return hayAfter; } return Destinos.Ubicar(S.Mundo, d, out p); }
        bool Existe(string d) { V2 p; return Ubicar(d, out p); }
        /// <summary>Contaron dónde es el after: queda como destino y las pantallas se enteran (Punto B = 5).</summary>
        void Conocer(string casa) { int i; if (!int.TryParse(casa, out i) || i < 0 || i >= S.Mundo.Casas.Count) return; posAfter = S.Mundo.Casas[i].Reja; hayAfter = true; Contar(-1); }
        void Contar(int para) { S.Emitir(new Evento { Tipo = TipoEvento.Punto, A = -1, B = 5, Txt = Destinos.After, Pos = AyudaOla2.Suelo(S, posAfter), Para = para }); }

        // ---------- mensajes ----------
        void AlMensaje(int slot, MensajeCliente x)
        {
            if (S.Fase != Fase.Run || slot < 0 || slot >= Reglas.MaxJugadores) return;
            switch (x.Tipo)
            {
                case "votar": Votar(slot, x.Txt); break;
                case "punto": Marcar(slot, x.Txt); break;
                case "responder": { Monito m = S.MonitoDe(slot); if (m != null && !m.Fantasma) Responder(m, x.A, x.N >= 0.5f); break; }
            }
        }
        void Votar(int slot, string por)
        {
            Monito m = S.MonitoDe(slot); if (m == null || m.Fantasma || !m.Vivo) return; if (por != "" && (por == "lugar:candelaria" || !Existe(por))) return;
            if (Queda <= 0f)
            {
                if (por == "") return; if (!m.EnPie) return; if (!AyudaOla2.ConCelular(m)) { S.Toast(m, "Sin celular no puedes proponer nada", 2); return; }
                float falta = tDesde + EntreVotaciones - S.Tiempo; if (Votaciones > 0 && falta > 0f) { S.Toast(m, "Recién votaron. Espera " + (int)Math.Ceiling(falta) + " s", 2); return; }
                if (por == Plan && !cumplido) { S.Toast(m, "Ese ya es el plan", 0); return; } falta = tPropuso[slot] + EntrePropuestas - S.Tiempo; if (falta > 0f && OtroJugador(slot)) { S.Toast(m, "Tú ya propusiste. Que proponga otro, o espera " + (int)Math.Ceiling(falta) + " s", 2); return; }
                tPropuso[slot] = S.Tiempo; Abrir(DuraOtra, m.Ficha.Nombre + " propone ir " + Destinos.A(Destinos.Nombre(S, por))); defiende = Plan != "" && !cumplido;
            }
            Poner(AyudaOla2.Clave(m), por, true);
        }
        /// <summary>Hay otro jugador en pie que pueda proponer.</summary>
        bool OtroJugador(int slot) { foreach (Asiento a in S.Asientos) if (a != null && a.Slot != slot && EnJuego(a)) return true; return false; }
        bool EnJuego(Asiento a) { if (a == null || a.EsBot || !a.Conectado) return false; Monito m = S.MonitoDe(a.Slot); return m != null && !m.Fantasma && m.EnPie; }
        bool YaVoto(int clave) { for (int i = 0; i < votos.Count; i++) if (votos[i].Clave == clave) return true; return false; }
        /// <summary>Jugadores en pie que todavía no votan.</summary>
        int Faltan() { int n = 0; foreach (Asiento a in S.Asientos) if (EnJuego(a) && !YaVoto(a.Slot)) n++; return n; }
        void Abrir(float dura, string porQue)
        {
            votos.Clear(); orden = 0; defiende = false; Queda = dura; segundo = -1; Votaciones++; S.Toast(-1, porQue, 0); S.Sonido("mensaje", new V3(0, 0, 0), 0.6f, 0f);
            for (int i = pensando.Count - 1; i >= 0; i--) if (pensando[i].Punto == Vota) pensando.RemoveAt(i);
            foreach (Monito m in S.Monitos) if (!AyudaOla2.EsJugador(m) && m.EnPie && !m.Fantasma) pensando.Add(new Pensando { M = m, T = S.Azar.Entre(2f, dura - 3f), Punto = Vota });
        }
        void Poner(int clave, string por, bool jugador)
        {
            Voto v = null; for (int i = 0; i < votos.Count; i++) if (votos[i].Clave == clave) v = votos[i];
            if (v == null) votos.Add(v = new Voto { Clave = clave }); else if (v.Por == por) return; v.Por = por; v.Jugador = jugador; v.Orden = orden++; Mandar();
            if (jugador) Apurar();
        }
        /// <summary>Ya votaron todos los jugadores: no hay para qué esperar.</summary>
        void Apurar() { if (Queda <= 2.5f || Faltan() > 0) return; for (int i = 0; i < votos.Count; i++) if (votos[i].Jugador) { Queda = 2.5f; return; } }
        /// <summary>El primero de la lista es lo que va ganando. "-1=destino" es el plan vigente, que vale por los jugadores que no han votado.</summary>
        void Mandar()
        {
            string g = Ganador(false); sb.Length = 0; if (defiende && g == Plan) Anotar(-1, Plan);
            for (int v = 0; v < 2; v++) for (int i = 0; i < votos.Count; i++) if (votos[i].Por == g == (v == 0)) Anotar(votos[i].Clave, votos[i].Por); if (defiende && g != Plan) Anotar(-1, Plan);
            S.Emitir(new Evento { Tipo = TipoEvento.Votos, Txt = sb.ToString(), N = Math.Max(0f, Queda), Para = -1 });
        }
        void Anotar(int clave, string por) { if (sb.Length > 0) sb.Append(';'); sb.Append(clave).Append('=').Append(por); }
        /// <summary>Lo que va ganando. Empate: el plan vigente; si no, lo que haya pedido primero un jugador.</summary>
        string Ganador(bool soloJugadores)
        {
            string r = null; int mejor = 0, cuando = int.MaxValue, firmes = 0; if (defiende && !soloJugadores) { firmes = Faltan() * PesaJugador; if (firmes > 0) { r = Plan; mejor = firmes; cuando = -1; } }
            for (int i = 0; i < votos.Count; i++)
            {
                int n = 0, o = int.MaxValue; for (int k = 0; k < votos.Count; k++) if (votos[k].Por == votos[i].Por && (votos[k].Jugador || !soloJugadores)) { n += votos[k].Jugador ? PesaJugador : 1; o = Math.Min(o, votos[k].Orden + (votos[k].Jugador ? 0 : 1000)); }
                if (defiende && !soloJugadores && votos[i].Por == Plan) { n += firmes; o = -1; }
                if (n > mejor || n == mejor && n > 0 && o < cuando) { mejor = n; cuando = o; r = votos[i].Por; }
            }
            return r;
        }
        void Cerrar()
        {
            Queda = 0f; tDesde = S.Tiempo; string g = Ganador(false) ?? "", antes = Plan; Mandar(); defiende = false; if (g == antes && g != "" && !cumplido) { S.Toast(-1, "Sigue el plan: " + Destinos.Nombre(S, g), 0); return; }
            if (g == "") { S.Toast(-1, "Cada uno a la suya", 0); if (Plan != "") PonerPlan(""); return; }
            PonerPlan(g); S.Toast(-1, "El plan: " + Destinos.Nombre(S, g), 1);
        }
        public void PonerPlan(string destino)
        {
            V2 p; if (destino != "" && !Ubicar(destino, out p)) return; Plan = destino; cumplido = false; tCumplido = 0f; venianDeLejos.Clear(); QuitarRespuestas(-1);
            if (destino == "") { S.Emitir(new Evento { Tipo = TipoEvento.Punto, A = -1, B = 0, Txt = "", Para = -1 }); S.Aviso("plan", null, ""); return; }
            Ubicar(destino, out p); PosPlan = p; S.Emitir(new Evento { Tipo = TipoEvento.Punto, A = -1, B = 1, Txt = destino, Pos = AyudaOla2.Suelo(S, p), Para = -1 });
            foreach (Monito m in S.Monitos) if (m.EnPie && !m.Fantasma && AyudaOla2.Dist(m, p) > Lejitos) venianDeLejos.Add(m.Id); S.Aviso("plan", null, destino);
        }

        // ---------- puntos ----------
        void Marcar(int slot, string txt)
        {
            Monito m = S.MonitoDe(slot); if (m == null || m.Fantasma || !m.EnPie) return; int clave = AyudaOla2.Clave(m); if (txt == "") { Borrar(clave); return; }
            if (S.Tiempo - tPunto[slot] < EsperaPunto) return; string[] p = txt.Split('|'); float x, z; int n = p.Length; if (n < 3 || !AyudaOla2.Numero(p[n - 2], out x) || !AyudaOla2.Numero(p[n - 1], out z)) return; tPunto[slot] = S.Tiempo;
            V2 a = S.Mundo.Min, b = S.Mundo.Max; PonerPunto(m, new V2(Mate.Limitar(x, a.X, b.X), Mate.Limitar(z, a.Z, b.Z)), AyudaOla2.Limpio(p[0], 24));
        }
        /// <summary>Uno por persona, se ve hasta que llegue o venza. A Tala nadie le responde: el suyo dura la mitad.</summary>
        public void PonerPunto(Monito m, V2 p, string texto)
        {
            int clave = AyudaOla2.Clave(m); Marca3 k = Buscar(clave); if (k == null) puntos.Add(k = new Marca3 { Clave = clave }); QuitarRespuestas(clave); k.Resp.Clear(); k.De = m; k.Queda = Reglas.PuntoDura * (m.Ficha.Id == "tala" ? 0.5f : 1f);
            k.Destino = Destinos.En(S.Mundo, p); string nombre = k.Destino != "" ? Destinos.Nombre(S, k.Destino, m.Ficha.Id) : ""; bool delLugar = texto == "" || nombre != "" && nombre.EndsWith(texto, StringComparison.OrdinalIgnoreCase) || Destinos.Existe(S.Mundo, texto);
            if (texto == "" && k.Destino != "") Ubicar(k.Destino, out p); k.Pos = AyudaOla2.Suelo(S, p); k.Txt = delLugar ? k.Destino != "" ? k.Destino : m.Ficha.Nombre + " va para acá" : texto; Emitir(k, -1);
            S.Decir(m, delLugar && nombre != "" ? "Voy " + (nombre == "su casa" ? "a mi casa" : Destinos.A(nombre)) : "Voy para allá"); S.Aviso("punto", m, k.Txt);
            int n = 0; foreach (Monito o in S.Monitos) if (o != m && !AyudaOla2.EsJugador(o) && o.EnPie && !o.Fantasma && n < 4 && !Hablo(o)) { n++; pensando.Add(new Pensando { M = o, T = S.Azar.Entre(1f, 4f), Punto = clave }); }
        }
        bool Hablo(Monito o) { float t; if (tHabla.TryGetValue(o.Id, out t) && S.Tiempo - t < 20f) return true; tHabla[o.Id] = S.Tiempo; return false; }
        void Emitir(Marca3 k, int para) { S.Emitir(new Evento { Tipo = TipoEvento.Punto, A = k.Clave, B = 1, Txt = k.Txt, Pos = k.Pos, N = k.Queda, Para = para }); }
        Marca3 Buscar(int clave) { for (int i = 0; i < puntos.Count; i++) if (puntos[i].Clave == clave) return puntos[i]; return null; }
        public bool HayPunto(Monito m) { return Buscar(AyudaOla2.Clave(m)) != null; }
        void Borrar(int clave) { Marca3 k = Buscar(clave); if (k == null) return; puntos.Remove(k); QuitarRespuestas(clave); S.Emitir(new Evento { Tipo = TipoEvento.Punto, A = clave, B = 0, Txt = "", Pos = k.Pos, Para = -1 }); }
        void QuitarRespuestas(int clave) { for (int i = pensando.Count - 1; i >= 0; i--) if (pensando[i].Punto == clave) pensando.RemoveAt(i); }
        void Responder(Monito m, int clave, bool voy)
        {
            Marca3 k = Buscar(clave); int yo = AyudaOla2.Clave(m); if (clave == yo || !m.EnPie || k == null && !(clave == -1 && Plan != "")) return; bool antes; if (k != null) { if (k.Resp.TryGetValue(yo, out antes) && antes == voy) return; k.Resp[yo] = voy; } else if (m.Jugador >= 0 && Hablo(m)) return;
            S.Emitir(new Evento { Tipo = TipoEvento.Punto, A = clave, B = voy ? 2 : 3, N = yo, Txt = m.Ficha.Nombre, Pos = k != null ? k.Pos : PosPlan.Con(0f), Para = -1 }); S.Decir(m, voy ? "voy" : m.Ficha.Id == "pepo" ? "Soy pepo" : "paso");
            if (voy && !AyudaOla2.EsJugador(m)) { V2 p = k != null ? k.Pos.XZ : PosPlan; S.Aviso("voy", m, AyudaOla2.Mult(p.X) + "|" + AyudaOla2.Mult(p.Z)); }
        }

        // ---------- los amigos de la máquina ----------
        void Pensar(float dt)
        {
            for (int i = pensando.Count - 1; i >= 0; i--)
            {
                if (i >= pensando.Count) continue; Pensando x = pensando[i]; x.T -= dt; if (x.T > 0f) { pensando[i] = x; continue; } pensando.RemoveAt(i); if (!x.M.EnPie || AyudaOla2.EsJugador(x.M)) continue;
                if (x.Punto != Vota) { Responder(x.M, x.Punto, S.Azar.Prob(Ganas(x.M))); continue; }
                if (Queda > 0f) { string d = Prefiere(x.M); if (d != "") Poner(AyudaOla2.Clave(x.M), d, false); }
            }
            tMaquina -= dt; if (tMaquina > 0f || Queda > 0f) return; tMaquina = S.Azar.Entre(45f, 90f); foreach (Marca3 k in puntos) if (!AyudaOla2.EsJugador(k.De)) return;
            Monito m = AlAzar(); if (m == null) return; Lugar l = Destinos.Cerca(S, m.Pos.XZ, 15f, 60f, q => !m.Paradas.Contains(q.Id)); if (l == null) return; PonerPunto(m, l.Entrada, ""); S.Decir(m, "Vamos " + Destinos.A(Destinos.DeLugar(l)) + " po");
        }
        static float Ganas(Monito m) { switch (m.Ficha.Id) { case "vicho": return 1f; case "lillo": case "abdo": return 0.8f; case "ian": return 0.2f; case "pepo": return 0.25f; default: return m.Sueno > 70f ? 0.35f : 0.55f; } }
        Monito AlAzar() { int n = 0; Monito r = null; foreach (Monito m in S.Monitos) if (!AyudaOla2.EsJugador(m) && AyudaOla2.Afuera(m) && S.Azar.Prob(1f / ++n)) r = m; return r; }
        /// <summary>La mitad de las veces se suman a lo que diga un jugador; si no, cada uno tira para su lado.</summary>
        string Prefiere(Monito m)
        {
            string g = Ganador(true); if (!string.IsNullOrEmpty(g) && S.Azar.Prob(m.Ficha.NpcPrioridad == "seguir" || m.Ficha.NpcPrioridad == "rescatar" ? 0.7f : 0.45f)) return g;
            CasaAmigo mia = S.Mundo.BuscarCasa(m.Ficha.Id); if (mia != null && !mia.Lejos && !mia.Afuera && (m.Sueno > 60f || m.Ficha.NpcPrioridad == "huir" && S.Azar.Prob(0.5f))) return "casa:" + m.Ficha.Id;
            opciones.Clear(); for (int i = 0; i < S.Mundo.Lugares.Count; i++) { Lugar l = S.Mundo.Lugares[i]; float d = AyudaOla2.Dist(m, l.Entrada); if (Destinos.Conocido(l) && d > Lejitos && d < 420f && !m.Paradas.Contains(l.Id)) opciones.Add("lugar:" + l.Id); }
            if (opciones.Count == 0) return g ?? ""; string r = "", mejor = ""; float md = 1e9f; for (int k = 0; k < 3; k++) { r = S.Azar.Uno(opciones); V2 p; Ubicar(r, out p); float d = AyudaOla2.Dist(m, p) * (r.Contains("mcdonalds") || r.Contains("copec") ? 0.7f : 1f); if (d < md) { md = d; mejor = r; } } return mejor;
        }

        // ---------- cada tick ----------
        public override void Tick(float dt)
        {
            if (primera) { primera = false; Abrir(DuraPrimera, "¿Dónde vamos? Voten"); }
            Recibir(); if (Queda > 0f) { if (S.Tick % 15 == 0) Apurar(); Queda -= dt; if (Queda <= 0f) Cerrar(); else if ((int)Queda != segundo) { segundo = (int)Queda; Mandar(); } }
            Pensar(dt);
            for (int i = puntos.Count - 1; i >= 0; i--) { Marca3 k = puntos[i]; k.Queda -= dt; if (k.Queda <= 0f || !k.De.EnPie || AyudaOla2.Dist(k.De, k.Pos.XZ) < Llega) Borrar(k.Clave); }
            if (S.Tick % 10 == 0) Cumplir(dt * 10f); if (S.Tick % 5 == 0 && S.Monitos.Count > 0) Sugerir(S.Monitos[S.Tick / 5 % S.Monitos.Count]);
        }
        /// <summary>Al que acaba de conectarse hay que contarle lo que ya está marcado.</summary>
        void Recibir()
        {
            for (int i = 0; i < aqui.Length; i++)
            {
                Asiento a = S.Asientos[i]; if (a != null && !a.Conectado) a = null; if (a == aqui[i]) continue; if (aqui[i] != null) Olvidar(i); aqui[i] = a; if (a == null || S.TFase < 1f) continue;
                if (hayAfter) Contar(i); if (Queda > 0f) Mandar();
                if (Plan != "") S.Emitir(new Evento { Tipo = TipoEvento.Punto, A = -1, B = 1, Txt = Plan, Pos = AyudaOla2.Suelo(S, PosPlan), Para = i }); foreach (Marca3 k in puntos) Emitir(k, i);
            }
        }
        /// <summary>Se fue quien ocupaba ese puesto: su voto y su punto se van con él. Su monito sigue, pero ya vota como los de la máquina.</summary>
        void Olvidar(int slot)
        {
            tPunto[slot] = -99f; tPropuso[slot] = -999f; Borrar(slot); bool habia = false; for (int i = votos.Count - 1; i >= 0; i--) if (votos[i].Clave == slot) { votos.RemoveAt(i); habia = true; }
            if (Queda <= 0f) return; if (habia) Mandar(); Apurar();
        }
        /// <summary>El plan se cumple cuando la mitad de los jugadores está ahí. Cuando se van, se vota de nuevo.</summary>
        void Cumplir(float dt)
        {
            if (Plan == "" || !Plan.StartsWith("lugar:", StringComparison.Ordinal)) return; int hay = 0, son = 0, cerca = 0; bool gente = false; foreach (Asiento a in S.Asientos) gente |= a != null && !a.EsBot;
            foreach (Monito m in S.Monitos) if (m.EnPie && !m.Fantasma && (m.Jugador >= 0 || !gente)) { son++; float d = AyudaOla2.Dist(m, PosPlan); if (d < Juntos) hay++; if (d < Juntos + 15f) cerca++; } if (son == 0) return;
            if (!cumplido)
            {
                if (hay == 0 || hay * 2 < son) return; cumplido = true; tCumplido = 0f; string lugar = Plan.Substring(6); S.Toast(-1, "Plan cumplido: " + Destinos.Nombre(S, Plan), 1);
                foreach (Monito m in S.Monitos) if (m.EnPie && !m.Fantasma && AyudaOla2.Dist(m, PosPlan) < Juntos && venianDeLejos.Contains(m.Id) && premiados.Add(m.Id + lugar)) { S.Despabilar(m, SuenoCumplido); S.Visual("notas", m.Pos + new V3(0, 1.8f, 0), 1f, m.Id); S.Aviso("plan_cumplido", m, Plan); }
                return;
            }
            tCumplido += dt; if (cerca > 0 && tCumplido < 90f || Queda > 0f || S.Tiempo - tDesde < EntreVotaciones) return; PonerPlan(""); Abrir(DuraOtra, "¿Y ahora dónde? Voten");
        }
        /// <summary>"Vi el McDo": una vez por lugar y persona, sin interrumpir.</summary>
        void Sugerir(Monito m)
        {
            if (m.Jugador < 0 || !AyudaOla2.Afuera(m) || Queda > 0f || HayPunto(m)) return; float t; if (tSugerencia.TryGetValue(m.Id, out t) && S.Tiempo - t < EntreSugerencias) return;
            string d; V2 p; CasaAmigo c = S.Mundo.BuscarCasa(m.Ficha.Id);
            if (c != null && AyudaOla2.Dist(m, c.Reja) < RadioVer + 15f && !sugeridos.Contains(m.Id + c.Id)) { sugeridos.Add(m.Id + c.Id); d = "casa:" + c.Apodo.ToLowerInvariant(); p = c.Reja; }
            else { Lugar l = Destinos.Cerca(S, m.Pos.XZ, 14f, RadioVer, q => "lugar:" + q.Id != Plan && !m.Paradas.Contains(q.Id) && !sugeridos.Contains(m.Id + q.Id)); if (l == null) return; sugeridos.Add(m.Id + l.Id); d = "lugar:" + l.Id; p = l.Entrada; }
            tSugerencia[m.Id] = S.Tiempo; S.Emitir(new Evento { Tipo = TipoEvento.Punto, A = m.Jugador, B = 4, Txt = d, Pos = AyudaOla2.Suelo(S, p), N = DuraSugerencia, Para = m.Jugador });
        }
    }
}
