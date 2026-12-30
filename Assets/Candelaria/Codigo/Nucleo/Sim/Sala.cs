using System;
using System.Collections.Generic;

namespace Cande
{
    public sealed class Asiento
    {
        public int Slot; public string Nombre = "", Ficha = "", Recuerdo = ""; public bool Listo, Conectado = true, EsBot; public int MonitoId, Ping;
        public readonly Queue<Entrada> Entradas = new Queue<Entrada>(); public ushort UltimaSeq; public Entrada Ultima;
    }

    /// <summary>Cómo es esta run.</summary>
    public sealed class InfoRun
    {
        public int Numero, Semilla, CasaDestino = -1, Vaca, Total; public float Hora = Reglas.HoraInicio; public Modificador Mods;
        /// <summary>Amigos que murieron en el proceso, con su causa: "id|causa".</summary>
        public readonly List<string> Caidos = new List<string>();
        /// <summary>Premios del final: "slot|título|detalle".</summary>
        public readonly List<string> Premios = new List<string>();
        public string Titular = "";
    }

    /// <summary>
    /// La sala manda: tiene la verdad de la partida. Corre solo en el anfitrión (o en las pruebas), a 30 ticks por segundo, sin Unity.
    /// Los módulos le agregan reglas; la red le mete Entradas y saca Fotos y Eventos.
    /// </summary>
    public sealed class Sala
    {
        public readonly IMundo Mundo; public readonly Catalogo Fichas; public Azar Azar; public readonly InfoRun Run = new InfoRun();
        public Fase Fase { get; private set; }
        public int Tick { get; private set; }
        public float Tiempo { get { return Tick * Reglas.Dt; } }
        public float TFase { get; private set; }
        public readonly Asiento[] Asientos = new Asiento[Reglas.MaxJugadores];
        public readonly List<Monito> Monitos = new List<Monito>(); public readonly List<Npc> Npcs = new List<Npc>(); public readonly List<Objeto> Objetos = new List<Objeto>(); public readonly List<Auto> Autos = new List<Auto>();
        public readonly List<Interactuable> Interactuables = new List<Interactuable>();
        /// <summary>Eventos de este tick; la red los lee y la sala los limpia al empezar el siguiente Avanzar.</summary>
        public readonly List<Evento> Eventos = new List<Evento>();
        readonly Dictionary<int, Entidad> porId = new Dictionary<int, Entidad>(); int sigId = 1, sigInter = 1; readonly List<Modulo> modulos = new List<Modulo>();

        // ganchos entre módulos
        public event Action<int, MensajeCliente> AlMensaje;
        public event Action<Monito, Entidad, string> AlCaer, AlMorir; public event Action<Monito, Monito> AlRevivir;
        public event Action<Cuerpo, Entidad, float, string> AlHerir; public event Action<Npc, Entidad> AlVencer; public event Action<Monito> AlLlegar;
        /// <summary>Golpe conectado: quien pega y a quién.</summary>
        public event Action<Monito, Cuerpo> AlGolpear;
        /// <summary>Aviso interno libre entre módulos: clave, monito (o null) y texto. Ej: "compro", "abrio_reja", "ruido".</summary>
        public event Action<string, Entidad, string> AlAviso;
        /// <summary>Decide si la run terminó. Lo pone el módulo de la reja; por defecto, cuando nadie queda en la calle.</summary>
        public Func<bool> Termino;
        public float DuracionIntro = 9f, DuracionFinal = 45f;

        public Sala(IMundo mundo, Catalogo fichas, int semilla)
        {
            Mundo = mundo; Fichas = fichas; Azar = new Azar(semilla); Run.Semilla = semilla;
            for (int i = 0; i < Asientos.Length; i++) Asientos[i] = null;
        }
        public Sala Con(Modulo m) { modulos.Add(m); m.Conectar(this); return this; }
        /// <summary>El primer módulo de ese tipo (sirve también con una interfaz), o null.</summary>
        public T Mod<T>() where T : class { foreach (Modulo m in modulos) { T t = m as T; if (t != null) return t; } return null; }

        // ---------- jugadores ----------
        public int Entrar(string nombre, bool bot = false)
        {
            for (int i = 0; i < Asientos.Length; i++) if (Asientos[i] == null)
                {
                    nombre = (nombre ?? "").Trim(); if (nombre.Length == 0) nombre = "Curado " + (i + 1); if (nombre.Length > 16) nombre = nombre.Substring(0, 16);
                    Asientos[i] = new Asiento { Slot = i, Nombre = nombre, EsBot = bot, Ficha = FichaLibre(null) };
                    if (Fase == Fase.Run && !bot) TomarNpc(Asientos[i]);  // entró tarde: maneja a un amigo que iba solo
                    return i;
                }
            if (!bot) for (int i = Asientos.Length - 1; i >= 0; i--) if (Asientos[i].EsBot) { Salir(i); return Entrar(nombre); }   // un bot de relleno le deja el puesto
            return -1;
        }
        public void Salir(int slot)
        {
            Asiento a = Asientos[slot]; if (a == null) return;
            Monito m = MonitoDe(slot); if (m != null) { m.Jugador = -1; m.Ent = new Entrada { Rumbo = m.Rumbo }; m.Mini = ""; }
            Asientos[slot] = null;
        }
        string FichaLibre(string quiere)
        {
            if (quiere != null && Fichas.Jugable(quiere) != null && !Ocupada(quiere)) return quiere;
            List<string> l = new List<string>(); foreach (FichaJugable f in Fichas.Jugables) if (!Ocupada(f.Id)) l.Add(f.Id);
            return l.Count > 0 ? Azar.Uno(l) : "";
        }
        bool Ocupada(string id) { foreach (Asiento a in Asientos) if (a != null && a.Ficha == id) return true; return false; }
        public void Entrada(int slot, in Entrada e)
        {
            Asiento a = slot >= 0 && slot < Asientos.Length ? Asientos[slot] : null; if (a == null) return;
            if (a.Entradas.Count > 12) a.Entradas.Dequeue();
            a.Entradas.Enqueue(e);
        }
        public void Mensaje(int slot, MensajeCliente m)
        {
            if (m.Tipo == null) return; if (m.Txt == null) m.Txt = "";
            if (slot <= SlotIA) { if (MonitoDe(slot) != null && AlMensaje != null) AlMensaje(slot, m); return; }
            Asiento a = slot >= 0 && slot < Asientos.Length ? Asientos[slot] : null; if (a == null) return;
            switch (m.Tipo)
            {
                case "elegir": if (Fase != Fase.Run && Fase != Fase.Intro && (a.Ficha == m.Txt || !Ocupada(m.Txt)) && Fichas.Jugable(m.Txt) != null) a.Ficha = m.Txt; break;
                case "listo": a.Listo = m.A != 0; break;
                case "empezar": if (slot == Anfitrion() && (Fase == Fase.Lobby || Fase == Fase.Final)) Empezar(m.A); break;
                case "lobby": if (slot == Anfitrion() && Fase == Fase.Final) AlLobby(); break;
                case "chat": { string t = m.Txt.Trim(); if (t.Length > 120) t = t.Substring(0, 120); if (t.Length > 0) Emitir(new Evento { Tipo = TipoEvento.Chat, A = slot, Txt = t, Para = -1 }); break; }
                case "casilla": { Monito x = MonitoDe(slot); if (x != null) x.Casilla = Mate.Limitar(m.A, 0, Reglas.Casillas - 1); break; }
            }
            if (AlMensaje != null) AlMensaje(slot, m);
        }
        public int Anfitrion() { for (int i = 0; i < Asientos.Length; i++) if (Asientos[i] != null && !Asientos[i].EsBot) return i; return -1; }
        /// <summary>Desde este número hacia abajo, un "slot" es un amigo de la IA. Así manda mensajes (mini, tienda, baile) como cualquier jugador y MonitoDe lo encuentra.</summary>
        public const int SlotIA = -1000;
        /// <summary>El slot de quien maneja a ese monito, sea jugador o IA. Úsalo para Mensaje, no para Evento.Para.</summary>
        public static int SlotDe(Monito m) { return m.Jugador >= 0 ? m.Jugador : SlotIA - m.Id; }
        public Monito MonitoDe(int slot) { if (slot <= SlotIA) { Monito x = Buscar(SlotIA - slot) as Monito; return x != null && x.Jugador < 0 ? x : null; } if (slot < 0) return null; foreach (Monito m in Monitos) if (m.Jugador == slot) return m; return null; }
        public int Jugadores { get { int n = 0; foreach (Asiento a in Asientos) if (a != null) n++; return n; } }

        // ---------- fases ----------
        void AlLobby() { LimpiarRun(); Cambiar(Fase.Lobby); }
        void Cambiar(Fase f) { Fase = f; TFase = 0f; Emitir(new Evento { Tipo = TipoEvento.Fase, N = (int)f, Para = -1 }); }
        void LimpiarRun()
        {
            foreach (Modulo m in modulos) m.TerminarRun();
            Monitos.Clear(); Npcs.Clear(); Objetos.Clear(); Autos.Clear(); Interactuables.Clear(); porId.Clear(); sigId = 1; sigInter = 1;
            Run.Caidos.Clear(); Run.Premios.Clear(); Run.Vaca = 0; Run.Mods = Modificador.Nada; Run.Hora = Reglas.HoraInicio; Run.Titular = "";
            for (int i = 0; i < Mundo.Casas.Count; i++) Mundo.AbrirReja(i, false); for (int i = 0; i < Mundo.Puentes; i++) Mundo.CortarPuente(i, false);
            foreach (Asiento a in Asientos) if (a != null) { a.MonitoId = 0; a.Listo = a.EsBot; a.Entradas.Clear(); }
        }
        /// <summary>Arma una run nueva. semilla 0 = al azar.</summary>
        public void Empezar(int semilla)
        {
            if (Jugadores == 0) return;
            LimpiarRun(); Run.Numero++; Run.Semilla = semilla != 0 ? semilla : Azar.Entre(1, int.MaxValue); Azar = new Azar(Run.Semilla);
            CrearGrupo();
            foreach (Modulo m in modulos) m.IniciarRun();
            Cambiar(Fase.Intro);
        }
        static readonly string[] Causas = { "se quedó pegado en la fila del guardarropa", "pidió una más y no volvió", "le ganó el bartender al cachipún", "se fue siguiendo un olor a completo", "se quedó conversando con el guardia", "se durmió en el baño de la disco", "dijo \"voy y vuelvo\"", "se subió al uber equivocado", "se quedó buscando la chaqueta", "se cayó bailando y ahí quedó", "se puso a dar un discurso y lo dejaron", "apretó skip cutscene" };
        void CrearGrupo()
        {
            Lugar cande = Mundo.BuscarLugar("candelaria"); V2 ini = cande != null ? cande.Entrada : new V2(0, 0); float r0 = cande != null ? cande.RumboEntrada : 0f;
            List<FichaJugable> resto = new List<FichaJugable>(); foreach (FichaJugable f in Fichas.Jugables) if (!Ocupada(f.Id)) resto.Add(f);
            Azar.Barajar(resto);
            List<Monito> grupo = new List<Monito>();
            foreach (Asiento a in Asientos) if (a != null) { if (Fichas.Jugable(a.Ficha) == null) a.Ficha = FichaLibre(null); Monito m = NuevoMonito(Fichas.Jugable(a.Ficha)); m.Jugador = a.EsBot ? -1 : a.Slot; a.MonitoId = m.Id; grupo.Add(m); }
            int solos = Math.Min(Reglas.MaxGrupo - grupo.Count, Math.Min(resto.Count, Azar.Entre(2, 5)));
            for (int i = 0; i < solos; i++) grupo.Add(NuevoMonito(resto[i]));
            int muertos = Math.Min(resto.Count - solos, Azar.Entre(3, 7)); List<string> cs = new List<string>(Causas); Azar.Barajar(cs);
            for (int i = 0; i < muertos; i++) Run.Caidos.Add(resto[solos + i].Id + "|" + cs[i % cs.Count]);
            Run.Total = grupo.Count;
            for (int i = 0; i < grupo.Count; i++)
            {
                V2 p = Mundo.Caminable(ini + Mate.Dir(r0) * (2f + (i / 4) * 1.4f) + Mate.Dir(r0).Derecha * ((i % 4 - 1.5f) * 1.4f)); Monito m = grupo[i];
                m.Poner(p.Con(Mundo.Suelo(p.X, p.Z, 2f))); m.Mov.Rumbo = m.Rumbo = r0; m.Mov.EnSuelo = true;
            }
        }
        public Monito NuevoMonito(FichaJugable f)
        {
            Monito m = new Monito { Ficha = f }; m.Mov.Pila = Reglas.PilaMax; m.Mov.EnSuelo = true;
            m.VidaMax = Reglas.VidaMax * FichaJugable.Mult(f.Aguante, 0.06f); m.Vida = m.VidaMax; m.Curadera = Mate.Limitar(Azar.Entre(45f, 78f) * FichaJugable.Mult(f.Higado, -0.07f), 35f, 80f); m.Bateria = Azar.Entre(35f, 95f);
            Registrar(m); Monitos.Add(m); return m;
        }
        /// <summary>Un jugador sin cuerpo pasa a manejar a un amigo de la IA.</summary>
        public bool TomarNpc(Asiento a)
        {
            Monito mejor = null; float md = 1e9f; Entidad mio = Buscar(a.MonitoId);
            foreach (Monito m in Monitos) if (m.Jugador < 0 && m.Vivo && !m.Llego) { float d = mio != null ? V3.Dist(mio.Pos, m.Pos) : 0f; if (d < md) { md = d; mejor = m; } }
            if (mejor == null) return false;
            Monito viejo = MonitoDe(a.Slot); if (viejo != null) viejo.Jugador = -1;
            mejor.Jugador = a.Slot; mejor.Mente = null; a.MonitoId = mejor.Id; a.Entradas.Clear(); Toast(a.Slot, "Ahora manejas a " + mejor.Ficha.Nombre, 0); return true;
        }

        // ---------- entidades ----------
        void Registrar(Entidad e) { while (sigId == 0 || porId.ContainsKey(sigId)) sigId = (sigId + 1) & 0xFFFF; e.Id = sigId; porId[sigId] = e; sigId = (sigId + 1) & 0xFFFF; }
        public Entidad Buscar(int id) { Entidad e; return porId.TryGetValue(id, out e) ? e : null; }
        public Npc CrearNpc(string id, V2 p, float rumbo = 0f)
        {
            FichaNpc f = Fichas.Npc(id); if (f == null) return null; p = Mundo.Caminable(p);
            Npc n = new Npc { Ficha = f, Casa = p, Meta = p, Hostil = f.Hostil, Vida = f.Vida, VidaMax = f.Vida }; n.Poner(p.Con(Mundo.Suelo(p.X, p.Z, 2f))); n.Mov.Rumbo = n.Rumbo = rumbo; n.Mov.EnSuelo = true; n.Mov.Pila = Reglas.PilaMax; Registrar(n); Npcs.Add(n); return n;
        }
        public Objeto CrearObjeto(TipoObjeto t, V3 p, float dura = -1f, int dueno = 0, string item = "") { Objeto o = new Objeto { Tipo = t, Pos = p, Queda = dura, Dueno = dueno, Item = item }; Registrar(o); Objetos.Add(o); return o; }
        public Auto CrearAuto(TipoAuto t, V2 p, float rumbo) { Auto a = new Auto { Tipo = t, Pos = p.Con(Mundo.Suelo(p.X, p.Z, 3f)), Rumbo = rumbo }; Registrar(a); Autos.Add(a); return a; }
        public Interactuable Interactua(string tipo, V3 pos, float radio, float segundos, Func<Monito, string> texto, Action<Monito> hacer)
        { Interactuable i = new Interactuable { Id = sigInter++, Tipo = tipo, Pos = pos, Radio = radio, Segundos = segundos, Texto = texto, Hacer = hacer }; Interactuables.Add(i); return i; }

        // ---------- ayudas para módulos ----------
        public void Emitir(Evento e)
        {
            // pantallas para un solo jugador con Para = -1: eran para un amigo de la IA, que no tiene pantalla. Sin esto se le abrirían a todos
            if (e.Para < 0 && (e.Tipo == TipoEvento.Mini || e.Tipo == TipoEvento.Tienda)) return;
            Eventos.Add(e);
        }
        public void Sonido(string clave, V3 pos, float vol = 1f, float radio = 45f) { Emitir(new Evento { Tipo = TipoEvento.Sonido, Txt = clave, Pos = pos, N = vol, Para = -1, Radio = radio }); }
        public void Decir(Entidad quien, string frase, float radio = 40f) { if (!string.IsNullOrEmpty(frase)) Emitir(new Evento { Tipo = TipoEvento.Decir, A = quien.Id, Txt = frase, Pos = quien.Pos, Para = -1, Radio = radio }); }
        public void DecirUna(Entidad quien, IList<string> frases, float radio = 40f) { if (frases != null && frases.Count > 0) Decir(quien, Azar.Uno(frases), radio); }
        public void Toast(int slot, string txt, int tono = 0) { Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = txt, N = tono, Para = slot }); }
        public void Toast(Monito m, string txt, int tono = 0) { if (m.Jugador >= 0) Toast(m.Jugador, txt, tono); }
        public void Visual(string clave, V3 pos, float n = 0f, int a = 0) { Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = clave, Pos = pos, N = n, A = a, Para = -1, Radio = Reglas.RangoRelevante }); }
        public void Aviso(string clave, Entidad quien, string txt = "") { if (AlAviso != null) AlAviso(clave, quien, txt); }
        public Monito MonitoCerca(V3 p, float radio, Func<Monito, bool> si = null) { Monito r = null; float md = radio; foreach (Monito m in Monitos) if (m.EnPie && m.Mov.Estado != Estado.Adentro && (si == null || si(m))) { float d = V3.Dist(m.Pos, p); if (d < md) { md = d; r = m; } } return r; }
        public Npc NpcCerca(V3 p, float radio, Func<Npc, bool> si = null) { Npc r = null; float md = radio; foreach (Npc m in Npcs) if (!m.Borrar && (si == null || si(m))) { float d = V3.Dist(m.Pos, p); if (d < md) { md = d; r = m; } } return r; }
        public bool Gastar(int lucas) { if (Run.Vaca < lucas) return false; Run.Vaca -= lucas; return true; }

        public bool Dar(Monito m, string item, int cuantos = 1)
        {
            for (int i = 0; i < m.Items.Length; i++) if (m.Items[i] == item && m.Cantidad[i] > 0 && m.Cantidad[i] < 3) { m.Cantidad[i] = Math.Min(3, m.Cantidad[i] + cuantos); Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = item, N = 1, Para = -1, Radio = 40 }); return true; }
            for (int i = 0; i < m.Items.Length; i++) if (string.IsNullOrEmpty(m.Items[i])) { m.Items[i] = item; m.Cantidad[i] = cuantos; Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = item, N = 1, Para = -1, Radio = 40 }); return true; }
            return false;
        }
        public bool Quitar(Monito m, string item, int cuantos = 1) { for (int i = 0; i < m.Items.Length; i++) if (m.Items[i] == item && m.Cantidad[i] >= cuantos) { m.Cantidad[i] -= cuantos; if (m.Cantidad[i] <= 0) { m.Items[i] = null; m.Cantidad[i] = 0; } return true; } return false; }

        public void Danar(Cuerpo v, Entidad quien, float dano, string causa)
        {
            if (dano <= 0f || v.Borrar || v.Tiene("escudo")) return;
            Monito m = v as Monito; if (m != null && (!m.Vivo || m.Llego || m.SinDano > 0f || m.Mov.Estado == Estado.Adentro)) return;
            foreach (Modulo x in modulos) dano = x.AlDanar(v, quien, dano, causa);
            if (dano <= 0f) return;
            if (m != null && m.Mov.Estado == Estado.Caido) { m.TCaido -= dano * 0.15f; return; }
            v.Vida -= dano; Emitir(new Evento { Tipo = TipoEvento.Dano, A = v.Id, B = quien != null ? quien.Id : 0, N = dano, Pos = v.Pos, Para = -1, Radio = Reglas.RangoRelevante });
            if (AlHerir != null) AlHerir(v, quien, dano, causa);
            if (m != null) { m.DanoRecibido += dano; if (m.Vida <= 0f) Tumbar(m, quien, causa); }
            else { Npc n = v as Npc; if (n != null && n.Vida <= 0f) { n.Vida = 0f; DecirUna(n, n.Ficha.FrasesDerrota); if (AlVencer != null) AlVencer(n, quien); else n.Borrar = true; } }
        }
        public void Curar(Cuerpo c, float cuanto) { Monito m = c as Monito; if (cuanto <= 0f || m != null && !m.EnPie || c.Vida >= c.VidaMax) return; c.Vida = Math.Min(c.VidaMax, c.Vida + cuanto); Emitir(new Evento { Tipo = TipoEvento.Curar, A = c.Id, N = cuanto, Pos = c.Pos, Para = -1, Radio = 40 }); }
        /// <summary>Lo deja sin vida, esperando que lo revivan.</summary>
        public void Tumbar(Monito m, Entidad quien, string causa)
        {
            if (!m.Vivo || m.Mov.Estado == Estado.Caido) return;
            Soltar(m); m.Vida = 0f; m.Causa = causa; m.Mov.Estado = Estado.Caido; m.Mov.T = 0f; m.TCaido = Reglas.TiempoCaido; m.Reviviendo = 0f; m.Mini = ""; m.Usando = 0;
            Emitir(new Evento { Tipo = TipoEvento.Caido, A = m.Id, B = quien != null ? quien.Id : 0, Txt = causa, Pos = m.Pos, Para = -1 }); DecirUna(m, m.Ficha.FrasesBotado, 60f);
            if (AlCaer != null) AlCaer(m, quien, causa);
        }
        public void Matar(Monito m, Entidad quien, string causa)
        {
            if (!m.Vivo) return; Soltar(m); m.Vida = 0f; m.Mov.Estado = Estado.Muerto; m.Mov.T = 0f; m.Causa = causa; m.Muertes++; m.Mini = "";
            Emitir(new Evento { Tipo = TipoEvento.Muerto, A = m.Id, B = quien != null ? quien.Id : 0, Txt = causa, Pos = m.Pos, Para = -1 });
            if (AlMorir != null) AlMorir(m, quien, causa);
            if (m.Jugador >= 0 && Asientos[m.Jugador] != null) TomarNpc(Asientos[m.Jugador]);
        }
        public void Revivir(Monito m, Monito quien, float vida)
        {
            if (m.Mov.Estado != Estado.Caido && m.Mov.Estado != Estado.Muerto) return;
            m.Mov.Estado = Estado.DePie; m.Mov.T = 0f; m.Vida = Math.Min(m.VidaMax, vida); m.SinDano = 2.5f; m.Reviviendo = 0f; m.Causa = ""; if (quien != null) { quien.Rescates++; DecirUna(quien, quien.Ficha.FrasesRescate); }
            Emitir(new Evento { Tipo = TipoEvento.Revivido, A = m.Id, B = quien != null ? quien.Id : 0, Pos = m.Pos, Para = -1 }); if (AlRevivir != null) AlRevivir(m, quien);
        }
        /// <summary>Lo bota al suelo con un impulso. No hace daño por sí solo.</summary>
        public void Flop(Cuerpo c, V3 impulso, float segundos)
        {
            Monito m = c as Monito; if (c.Tiene("escudo") || m != null && (!m.EnPie || m.Mov.Estado == Estado.Adentro || m.Mov.Estado == Estado.EnAuto)) return;
            if (m != null) { Soltar(m); m.Botadas++; m.Usando = 0; m.TUsando = 0f; }
            c.Mov.Estado = Estado.Flop; c.Mov.T = -Math.Max(Reglas.FlopMin, segundos); c.Mov.Vel = c.Mov.Vel * 0.3f + impulso; c.Mov.EnSuelo = false;
            Emitir(new Evento { Tipo = TipoEvento.Flop, A = c.Id, N = segundos, Pos = c.Pos, Para = -1, Radio = Reglas.RangoRelevante });
        }
        public void Aturdir(Cuerpo c, float segundos) { if (c.Tiene("escudo")) return; c.Poner("aturdido", segundos); }
        public void Empujar(Cuerpo c, V3 impulso) { if (!c.Tiene("escudo")) { c.Mov.Vel = c.Mov.Vel + impulso; if (impulso.Y > 1f) c.Mov.EnSuelo = false; } }
        /// <summary>Se toma un trago: sube la curadera y da un empujón de velocidad. Lo usan chela, piscola y todo copete.</summary>
        public void Tomar(Monito m, float grados, string que)
        {
            if (!m.EnPie) return; m.Tragos++; m.Curadera = Math.Min(100f, m.Curadera + grados * FichaJugable.Mult(m.Ficha.Higado, -0.1f)); m.Poner("copete", Reglas.CopeteDura, Reglas.CopeteEmpuje);
            Sonido("tomar", m.Pos); Visual("notas", m.Pos + new V3(0, 1.8f, 0), 1f, m.Id); Aviso("tomo", m, que);
            if (m.Curadera >= 99f) m.Waja += 0.45f; if (m.Curadera > Reglas.CuraderaWaja) Toast(m, "Te estás yendo de waja", 2);
        }
        /// <summary>Se pasó de copete: wajea, se cae, deja el piso resbaloso y se le pasa un poco.</summary>
        public void IrseDeWaja(Monito m)
        {
            if (!m.EnPie) return; m.Waja = 0f; m.Wajas++; m.Curadera = Math.Max(Reglas.CuraderaPiso, m.Curadera - Reglas.WajaBaja); m.Sacar("copete"); m.Poner("lento", 9f, 0.72f);
            V3 p = m.Pos + (Mate.Dir(m.Rumbo) * 0.9f).Con(0.03f); Objeto o = CrearObjeto(TipoObjeto.Vomito, p, 45f, m.Id); o.Radio = 1.1f; Sonido("vomito", p); Visual("salpicon", p, 1f, m.Id);
            Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = m.Ficha.Nombre + " se fue de waja", N = 2, Para = -1 }); Flop(m, new V3(0, 1.2f, 0), 2.2f); Aviso("waja", m);
        }
        /// <summary>Teletransporta con seguridad.</summary>
        public void Mandar(Cuerpo c, V2 p) { p = Mundo.Caminable(p); c.Poner(p.Con(Mundo.Suelo(p.X, p.Z, 40f))); c.Mov.EnSuelo = true; }
        public void Cargar(Monito quien, Monito a) { if (quien.Cargando != 0 || a.CargadoPor != 0 || quien == a) return; quien.Cargando = a.Id; a.CargadoPor = quien.Id; if (a.Mov.Estado != Estado.Caido) a.Mov.Estado = Estado.Cargado; }
        /// <summary>Suelta lo que carga y se suelta de quien lo carga.</summary>
        public void Soltar(Monito m)
        {
            if (m.Cargando != 0) { Monito a = Buscar(m.Cargando) as Monito; m.Cargando = 0; if (a != null) { a.CargadoPor = 0; if (a.Mov.Estado == Estado.Cargado) a.Mov.Estado = Estado.DePie; } }
            if (m.CargadoPor != 0) { Monito q = Buscar(m.CargadoPor) as Monito; m.CargadoPor = 0; if (q != null) q.Cargando = 0; if (m.Mov.Estado == Estado.Cargado) m.Mov.Estado = Estado.DePie; }
        }
        public void Llegar(Monito m) { if (m.Llego || !m.Vivo) return; Soltar(m); m.Llego = true; m.Mov.Estado = Estado.Adentro; m.Mini = ""; Toast(-1, m.Ficha.Nombre + " llegó vivo", 1); if (AlLlegar != null) AlLlegar(m); if (m.Jugador >= 0 && Asientos[m.Jugador] != null) TomarNpc(Asientos[m.Jugador]); }

        // ---------- tick ----------
        public void Avanzar()
        {
            Eventos.Clear(); Tick++; TFase += Reglas.Dt;
            LeerEntradas();
            switch (Fase)
            {
                case Fase.Lobby: return;
                case Fase.Intro: if (TFase >= DuracionIntro) Cambiar(Fase.Run); Fotografiar(); return;
                case Fase.Final: if (TFase >= DuracionFinal) AlLobby(); return;
            }
            const float dt = Reglas.Dt; Run.Hora += Reglas.HorasPorSegundo * dt;
            foreach (Modulo m in modulos) m.Tick(dt);
            for (int i = 0; i < Monitos.Count; i++) TickMonito(Monitos[i], dt);
            for (int i = 0; i < Npcs.Count; i++) TickEfectos(Npcs[i], dt);
            foreach (Modulo m in modulos) m.Despues(dt);
            for (int i = Npcs.Count - 1; i >= 0; i--) { Npc n = Npcs[i]; if (n.Caduca >= 0f) { n.Caduca -= dt; if (n.Caduca <= 0f) n.Borrar = true; } if (n.Borrar) { porId.Remove(n.Id); Npcs.RemoveAt(i); } }
            for (int i = Objetos.Count - 1; i >= 0; i--) { Objeto o = Objetos[i]; o.T += dt; if (o.Queda >= 0f) { o.Queda -= dt; if (o.Queda <= 0f) o.Borrar = true; } if (o.Borrar) { porId.Remove(o.Id); Objetos.RemoveAt(i); } }
            for (int i = Autos.Count - 1; i >= 0; i--) if (Autos[i].Borrar) { porId.Remove(Autos[i].Id); Autos.RemoveAt(i); }
            for (int i = Interactuables.Count - 1; i >= 0; i--) if (Interactuables[i].Borrar) Interactuables.RemoveAt(i);
            Fotografiar();
            if (Termino != null ? Termino() : NadieEnLaCalle()) Terminar();
        }
        public bool NadieEnLaCalle() { foreach (Monito m in Monitos) if (m.Vivo && !m.Llego) return false; return true; }
        public void Terminar() { if (Fase == Fase.Run) Cambiar(Fase.Final); }
        void Fotografiar() { foreach (Monito m in Monitos) m.SincPos(); foreach (Npc n in Npcs) n.SincPos(); }
        void LeerEntradas()
        {
            foreach (Asiento a in Asientos)
            {
                if (a == null) continue; Monito m = MonitoDe(a.Slot);
                if (a.Entradas.Count > 6) while (a.Entradas.Count > 3) a.Entradas.Dequeue();        // iba atrasado: se pone al día
                if (a.Entradas.Count > 0) { a.Ultima = a.Entradas.Dequeue(); a.UltimaSeq = a.Ultima.Seq; }
                if (m != null && Fase == Fase.Run) { m.EntAntes = m.Ent; m.Ent = a.Ultima; m.Casilla = Mate.Limitar(a.Ultima.Casilla, 0, Reglas.Casillas - 1); }
            }
        }
        void TickEfectos(Cuerpo c, float dt)
        {
            for (int i = c.Efectos.Count - 1; i >= 0; i--) { Efecto e = c.Efectos[i]; e.Queda -= dt; if (e.Queda <= 0f) c.Efectos.RemoveAt(i); else c.Efectos[i] = e; if (e.Clave == "regenera") Subir(c, e.Fuerza * dt); }
            c.Marcar(Marca.Invisible, c.Tiene("invisible")); c.Marcar(Marca.Escudo, c.Tiene("escudo")); c.Marcar(Marca.Encantada, c.Tiene("encantada")); c.Marcar(Marca.Marcada, c.Tiene("marcada")); c.Marcar(Marca.Turbo, c.Tiene("rapido") || c.Tiene("sin_frenos"));
            if (c.Tiene("aturdido")) { if (c.Mov.Estado == Estado.DePie) { c.Mov.Estado = Estado.Aturdido; c.Mov.T = 0f; } } else if (c.Mov.Estado == Estado.Aturdido) { c.Mov.Estado = Estado.DePie; c.Mov.T = 0f; }
            if (c.Mov.Estado == Estado.Flop && c.Mov.T >= 0f && c.Mov.EnSuelo) { c.Mov.Estado = Estado.DePie; c.Mov.T = 0f; }
        }
        static void Subir(Cuerpo c, float n) { c.Vida = Math.Min(c.VidaMax, c.Vida + n); }
        public ParamMov Param(Monito m)
        {
            ParamMov p = ParamMov.Normal; p.Curadera = m.Curadera; p.Aguante = FichaJugable.Mult(m.Ficha.Aguante, -0.08f);
            p.Velocidad = FichaJugable.Mult(m.Ficha.Velocidad, 0.045f) * Movimiento.Animo(m.Curadera) * m.Fuerza("copete", 1f) * (m.Tiene("palida") ? 0.25f : m.Tiene("volado") ? 0.92f : 1f) * m.Fuerza("rapido", 1f) * m.Fuerza("lento", 1f) * (m.Cargando != 0 ? 0.62f : 1f) * (m.Peste != "" ? 0.92f : 1f);
            if (m.Tiene("sin_frenos")) { p.SinFrenos = true; p.PilaInfinita = true; p.Velocidad *= m.Fuerza("sin_frenos", 1.9f); }
            if (m.Tiene("pila_infinita")) p.PilaInfinita = true; p.Resbala = m.Tiene("resbala"); p.Quieto = m.Tiene("quieto") || m.Mini != "" || m.TUsando > 0f && m.Usando != 0; return p;
        }
        void TickMonito(Monito m, float dt)
        {
            TickEfectos(m, dt); if (m.Llego || !m.Vivo) return;
            if (m.Recarga > 0f) m.Recarga = Math.Max(0f, m.Recarga - dt); if (m.EsperaGolpe > 0f) m.EsperaGolpe -= dt; if (m.SinDano > 0f) m.SinDano -= dt;
            if (m.Curadera > Reglas.CuraderaPiso) m.Curadera = Math.Max(Reglas.CuraderaPiso, m.Curadera - Reglas.CuraderaBajaPorMin / 60f * dt); m.Waja = m.Curadera > Reglas.CuraderaWaja ? m.Waja + dt / Reglas.WajaAguante * (1f + (m.Curadera - Reglas.CuraderaWaja) / 7f) : Math.Max(0f, m.Waja - dt * 0.2f); if (m.Waja >= 1f && m.EnPie && m.Mov.EnSuelo) IrseDeWaja(m); if (m.Curadera > Reglas.CuraderaTambalea) m.TiempoCurado += dt;
            if (m.Apreto(Boton.Linterna)) m.Linterna = !m.Linterna && m.Bateria > 1f; m.Bateria = Math.Max(0f, m.Bateria - (Reglas.BateriaBase + (m.Linterna ? Reglas.BateriaLinterna : 0f)) * dt); if (m.Bateria <= 0f) m.Linterna = false;
            m.Extra = (byte)Mate.Limitar((int)m.Curadera, 0, 100); m.Marcar(Marca.Linterna, m.Linterna); m.Marcar(Marca.Peste, m.Peste != ""); m.Marcar(Marca.ConLlaves, m.ConLlaves); m.Marcar(Marca.Agachado, m.Ent.Tiene(Boton.Agachar)); m.Marcar(Marca.Cargando, m.Cargando != 0);

            if (m.Mov.Estado == Estado.Caido) { m.TCaido -= dt; if (m.Reviviendo > 0f && m.Reviviendo < Reglas.TiempoRevivir) m.Reviviendo = Math.Max(0f, m.Reviviendo - dt * 0.5f); if (m.TCaido <= 0f) { Matar(m, null, m.Causa); return; } }
            else if (m.Mov.EnSuelo && m.Curadera > Reglas.CuraderaTropieza && m.Ent.Tiene(Boton.Correr) && m.Vel.XZ.Largo > 5f && Azar.Prob(0.045f * dt)) { Flop(m, new V3(m.Vel.X * 0.5f, 2.5f, m.Vel.Z * 0.5f), 1.1f); Sonido("tropiezo", m.Pos); }

            if (m.CargadoPor != 0) { Monito q = Buscar(m.CargadoPor) as Monito; if (q == null || !q.EnPie) Soltar(m); else { m.Mov.Pos = q.Mov.Pos + new V3(0, 1.15f, 0); m.Mov.Rumbo = q.Mov.Rumbo; m.Mov.Vel = q.Mov.Vel; if (m.Mov.Estado == Estado.Cargado && m.Apreto(Boton.Saltar)) { Soltar(m); m.Mov.Vel = new V3(0, 4f, 0); } return; } }

            ParamMov p = Param(m); V3 antes = m.Mov.Pos; float golpe = Movimiento.Paso(ref m.Mov, m.Ent, p, Mundo);
            m.Metros += V2.Dist(antes.XZ, m.Mov.Pos.XZ);
            if (golpe > 11f) { Danar(m, null, (golpe - 10f) * 6f, "se cayó de muy alto"); Flop(m, new V3(0, 1, 0), 1.2f); }
            if (Mundo.EnRio(m.Mov.Pos.X, m.Mov.Pos.Z) && m.Mov.Pos.Y < -1.5f) { Sonido("agua", m.Mov.Pos); Danar(m, null, 22f, "se lo llevó el Mapocho"); if (m.Vivo) { Mandar(m, m.Mov.Pos.XZ); Flop(m, new V3(0, 3, 0), 1.5f); m.Poner("lento", 12f, 0.8f); Toast(m, "Quedaste empapado", 2); } }
            m.Pos = m.Mov.Pos;
            if (!m.EnPie) { m.Aviso = ""; m.AvisoId = 0; m.Usando = 0; return; }
            Usar(m, dt); if (p.Quieto && m.Mini != "") return;
            if (m.Mov.Estado != Estado.DePie && m.Mov.Estado != Estado.Aire) return;
            if (m.Apreto(Boton.Golpe) && m.EsperaGolpe <= 0f && m.Cargando == 0) Golpear(m);
            if (m.Apreto(Boton.Poder)) { if (m.Recarga > 0f) Toast(m, "Te falta: " + (int)Math.Ceiling(m.Recarga) + " s", 2); else foreach (Modulo x in modulos) if (x.UsarPoder(m)) { if (m.Recarga <= 0f) m.Recarga = m.Ficha.PoderRecarga; DecirUna(m, m.Ficha.FrasesPoder); break; } }
            if (m.Apreto(Boton.Item) && m.ItemActual != "") { string it = m.ItemActual; bool gasta = true; foreach (Modulo x in modulos) if (x.UsarItem(m, it, ref gasta)) { Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = it, N = 2, Pos = m.Pos, Para = -1, Radio = 40 }); if (gasta) Quitar(m, it); break; } }
            if (m.Apreto(Boton.Botar) && m.ItemActual != "") { string it = m.ItemActual; if (Quitar(m, it)) { V2 d = Mate.Dir(m.Rumbo) * 1.1f; Objeto o = CrearObjeto(TipoObjeto.Item, m.Pos + d.Con(0.1f), 180f, m.Id, it); o.Radio = 0.4f; Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = it, N = 3, Pos = m.Pos, Para = -1, Radio = 40 }); } }
        }
        void Golpear(Monito m)
        {
            m.EsperaGolpe = Reglas.EmpujonRecarga; m.Mov.Pila = Math.Max(0f, m.Mov.Pila - Reglas.EmpujonPila); V2 d = Mate.Dir(m.Ent.Rumbo); m.Mov.Rumbo = m.Ent.Rumbo; Cuerpo mejor = null; float md = Reglas.EmpujonAlcance;
            foreach (Npc n in Npcs) { V2 v = n.Pos.XZ - m.Pos.XZ; float l = v.Largo - n.Radio; if (l < md && V2.Punto(v.Normal, d) > 0.35f && Math.Abs(n.Pos.Y - m.Pos.Y) < 1.5f) { md = l; mejor = n; } }
            if (mejor == null) foreach (Monito o in Monitos) if (o != m && o.EnPie && o.Mov.Estado != Estado.Adentro) { V2 v = o.Pos.XZ - m.Pos.XZ; float l = v.Largo - o.Radio; if (l < md && V2.Punto(v.Normal, d) > 0.35f && Math.Abs(o.Pos.Y - m.Pos.Y) < 1.5f) { md = l; mejor = o; } }
            Emitir(new Evento { Tipo = TipoEvento.Golpe, A = m.Id, B = mejor != null ? mejor.Id : 0, Pos = m.Pos, Para = -1, Radio = Reglas.RangoRelevante });
            if (mejor == null) return; m.Golpes++; Sonido("golpe", mejor.Pos); V3 imp = (d * Reglas.EmpujonFuerza).Con(2.2f);
            if (mejor is Monito) Flop(mejor, imp, 0.9f); else Empujar(mejor, imp);
            if (AlGolpear != null) AlGolpear(m, mejor);
        }
        void Usar(Monito m, float dt)
        {
            // revivir y levantar amigos tiene prioridad sobre todo lo demás
            Monito caido = null; float md = 1.7f; foreach (Monito o in Monitos) if (o != m && o.Mov.Estado == Estado.Caido && o.CargadoPor == 0) { float d = V3.Dist(o.Mov.Pos, m.Mov.Pos); if (d < md) { md = d; caido = o; } }
            if (caido != null && m.Cargando == 0)
            {
                m.Aviso = "Revivir a " + caido.Ficha.Nombre; m.AvisoId = -caido.Id;
                if (m.Ent.Tiene(Boton.Usar)) { m.Usando = -caido.Id; caido.Reviviendo += dt * 1.5f; m.TUsando = caido.Reviviendo; if (caido.Reviviendo >= Reglas.TiempoRevivir) { Revivir(caido, m, Reglas.VidaAlRevivir); m.Usando = 0; m.TUsando = 0f; } } else { m.Usando = 0; m.TUsando = 0f; }
                return;
            }
            Interactuable mejor = null; string txt = null; float mejorD = 1e9f;
            foreach (Interactuable i in Interactuables)
            {
                if (i.Borrar) continue; V3 p = i.Pos; if (i.Sigue != 0) { Entidad s = Buscar(i.Sigue); if (s == null) { i.Borrar = true; continue; } p = s.Pos; i.Pos = p; }
                float d = V3.Dist(p, m.Mov.Pos); if (d > i.Radio) continue; d -= i.Prioridad * 10f; if (d >= mejorD) continue; string t = i.Texto != null ? i.Texto(m) : null; if (t == null) continue; mejorD = d; mejor = i; txt = t;
            }
            if (mejor == null) { m.Aviso = ""; m.AvisoId = 0; m.Usando = 0; m.TUsando = 0f; return; }
            m.Aviso = txt; m.AvisoId = mejor.Id;
            if (mejor.Segundos <= 0f) { m.Usando = 0; m.TUsando = 0f; if (m.Apreto(Boton.Usar)) mejor.Hacer(m); return; }
            if (!m.Ent.Tiene(Boton.Usar)) { m.Usando = 0; m.TUsando = 0f; return; }
            if (m.Usando != mejor.Id) { if (!m.Apreto(Boton.Usar)) return; m.Usando = mejor.Id; m.TUsando = 0f; }
            m.TUsando += dt; if (m.TUsando >= mejor.Segundos) { m.Usando = 0; m.TUsando = 0f; mejor.Hacer(m); }
        }
        /// <summary>Mueve un npc hacia una dirección con choques y gravedad. Los módulos de IA lo llaman una vez por tick.</summary>
        public void MoverNpc(Npc n, V2 dir, float rapidez)
        {
            Entrada e = new Entrada { Mover = dir, Rumbo = dir.Largo2 > 0.01f ? Mate.Rumbo(dir) : n.Mov.Rumbo }; ParamMov p = ParamMov.Normal; p.Velocidad = Math.Max(0.01f, rapidez * n.Fuerza("lento", 1f) * n.Fuerza("rapido", 1f) / Reglas.Caminar); p.PilaInfinita = true; p.Resbala = n.Tiene("resbala"); p.Quieto = n.Tiene("aturdido") || n.Tiene("quieto");
            Movimiento.Paso(ref n.Mov, e, p, Mundo); n.SincPos();
        }
    }
}
