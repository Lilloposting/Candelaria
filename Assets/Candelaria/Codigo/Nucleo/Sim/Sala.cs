using System;
using System.Collections.Generic;

namespace Cande
{
    public sealed class Asiento
    {
        public int Slot; public string Nombre = "", Ficha = "", Recuerdo = ""; public bool Listo, Conectado = true, EsBot; public int MonitoId, Ping;
        public readonly Queue<Entrada> Entradas = new Queue<Entrada>(); public ushort UltimaSeq; public Entrada Ultima;
        /// <summary>Clics de las entradas que se botaron por ir atrasado: se suman a la siguiente, para no comerse ninguno.</summary>
        public Boton Saltados;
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
        /// <summary>Lo que eligió el anfitrión en el VIP (ModuloHub.Claves). Se conserva de una run a otra.</summary>
        public readonly Dictionary<string, float> Opciones = new Dictionary<string, float>();
        public float Opcion(string clave, float def) { float v; return Opciones.TryGetValue(clave, out v) ? v : def; }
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
        /// <summary>Terminó la noche de alguien (dormido, noqueado, preso, en una casa): Monito.Donde dice dónde.</summary>
        public event Action<Monito> AlTerminar;
        /// <summary>Golpe conectado: quien pega y a quién.</summary>
        public event Action<Monito, Cuerpo> AlGolpear;
        /// <summary>Alguien se cayó de verdad (pasó todos los AlFlop): quién y por qué causa.</summary>
        public event Action<Cuerpo, string> AlBotar;
        /// <summary>Aviso interno libre entre módulos: clave, monito (o null) y texto. Ej: "compro", "abrio_reja", "ruido".</summary>
        public event Action<string, Entidad, string> AlAviso;
        /// <summary>Decide si la run terminó. Lo pone el módulo de la reja; por defecto, cuando nadie queda en la calle.</summary>
        public Func<bool> Termino;
        /// <summary>La run se acaba en este tick; Fase todavía es Run. Para repartir finales y premios.</summary>
        public event Action AlAcabar;
        /// <summary>Alguien tiene cortesía para eso: "uber", "reja", "pacos" o "tienda:lugar". Lo pone ModuloFinales (los recuerdos).</summary>
        public Func<Monito, string, bool> Cortesia;
        /// <summary>true = esta vez le sale gratis. Si era de un uso, ya se gastó: preguntar solo cuando se va a cobrar.</summary>
        public bool Gratis(Monito m, string que) { return Cortesia != null && m != null && Cortesia(m, que); }
        /// <summary>Quién quedó con la escoba porque lo vio wajear a propósito: monito, personaje (o null) y id de lugar (o null). Lo pone ModuloWaja.</summary>
        public Func<Monito, Npc, string, bool> Escoba;
        /// <summary>true = ese personaje, o los del lugar con ese id, lo vio wajear y ya no le vende, no le pide favores ni lo pesca. Preguntar antes de atender.</summary>
        public bool NoAtiende(Monito m, Npc quien, string lugar = null) { return Escoba != null && m != null && Escoba(m, quien, lugar); }
        public float DuracionIntro = 9f, DuracionFinal = 45f;
        /// <summary>Si se pone, la falla de un módulo o de un monito se avisa aquí y el resto del tick sigue; si no, la excepción sale normal. Avisa las 3 primeras de cada uno y después una cada 1000.</summary>
        public Action<Exception> AlFallar; readonly Dictionary<string, int> fallas = new Dictionary<string, int>();
        void Falla(string de, Exception x) { int n; fallas.TryGetValue(de, out n); fallas[de] = n + 1; if (n < 3 || n % 1000 == 0) AlFallar(x); }

        public Sala(IMundo mundo, Catalogo fichas, int semilla)
        {
            Mundo = mundo; Fichas = fichas; Azar = new Azar(semilla); Run.Semilla = semilla;
            for (int i = 0; i < Asientos.Length; i++) Asientos[i] = null;
        }
        public Sala Con(Modulo m) { modulos.Add(m); m.Conectar(this); return this; }
        /// <summary>El primer módulo de ese tipo (sirve también con una interfaz), o null.</summary>
        public T Mod<T>() where T : class { foreach (Modulo m in modulos) { T t = m as T; if (t != null) return t; } return null; }

        // ---------- jugadores ----------
        /// <summary>sinCuerpo: no toma a ningún amigo aunque la noche ya haya partido; quien llama le da el suyo (VolverDeFantasma).</summary>
        public int Entrar(string nombre, bool bot = false, bool sinCuerpo = false)
        {
            for (int i = 0; i < Asientos.Length; i++) if (Asientos[i] == null)
                {
                    nombre = (nombre ?? "").Trim(); if (nombre.Length == 0) nombre = "Curado " + (i + 1); if (nombre.Length > 16) nombre = nombre.Substring(0, 16);
                    Asientos[i] = new Asiento { Slot = i, Nombre = nombre, EsBot = bot, Ficha = FichaLibre(null) };
                    if (Fase == Fase.Run && !bot && !sinCuerpo && !TomarNpc(Asientos[i])) EntrarDeFantasma(Asientos[i]);          // entró tarde: maneja a un amigo que iba solo; si no queda ninguno, mira de fantasma
                    return i;
                }
            if (!bot) for (int i = Asientos.Length - 1; i >= 0; i--) if (Asientos[i].EsBot) { Salir(i); return Entrar(nombre, false, sinCuerpo); }   // un bot de relleno le deja el puesto
            return -1;
        }
        public void Salir(int slot)
        {
            Asiento a = Asientos[slot]; if (a == null) return;
            Monito m = MonitoDe(slot); if (m != null && m.Fantasma) { Monito c = CuerpoDe(slot); if (c != null) c.SlotDueno = -1; porId.Remove(m.Id); Monitos.Remove(m); } else if (m != null) { m.Jugador = -1; m.Ent = new Entrada { Rumbo = m.Rumbo }; m.Mini = ""; }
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
            if (a.Entradas.Count > 12) a.Saltados |= a.Entradas.Dequeue().Botones & Clics;
            a.Entradas.Enqueue(e);
        }
        public void Mensaje(int slot, MensajeCliente m)
        {
            if (m.Tipo == null) return; if (m.Txt == null) m.Txt = "";
            if (Fase == Fase.Run && (m.Tipo == "frase" || m.Tipo == "baile")) Gesto(MonitoDe(slot), m);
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
            if (Fase == Fase.Lobby) foreach (Modulo x in modulos) x.MensajeLobby(slot, m);
            if (AlMensaje != null && (Fase != Fase.Lobby || DeMenu(m.Tipo))) AlMensaje(slot, m);
        }
        /// <summary>frase(A cuál de las suyas) y baile(A cuál): lo ven los que estén cerca. Bailar dura hasta que se mueva, y no da sueño.</summary>
        void Gesto(Monito m, MensajeCliente x)
        {
            if (m == null || !m.EnPie || m.EsperaGesto > 0f) return; m.EsperaGesto = 1.2f; List<string> f = m.Ficha.Frases;
            if (x.Tipo == "frase") { if (f.Count > 0) Decir(m, f[(x.A & 0xFFFF) % f.Count]); return; }
            if (m.Mov.Estado != Estado.DePie && m.Mov.Estado != Estado.Bailando || m.Mini != "" || m.Cargando != 0) return; m.Mov.Estado = Estado.Bailando; m.Mov.T = 0f; Emitir(new Evento { Tipo = TipoEvento.Baile, A = m.Id, N = x.A & 7, Pos = m.Pos, Para = -1, Radio = 60 });
        }
        /// <summary>Mensajes de menú: en el lobby son los únicos que escuchan los demás módulos.</summary>
        public static bool DeMenu(string tipo) { return Array.IndexOf(Menu, tipo) >= 0; }
        static readonly string[] Menu = { "elegir", "listo", "empezar", "lobby", "chat", "bot", "opcion", "recuerdo", "perfil", "bolsillos" };
        public int Anfitrion() { for (int i = 0; i < Asientos.Length; i++) if (Asientos[i] != null && !Asientos[i].EsBot) return i; return -1; }
        /// <summary>Desde este número hacia abajo, un "slot" es un amigo de la IA. Así manda mensajes (mini, tienda, baile) como cualquier jugador y MonitoDe lo encuentra.</summary>
        public const int SlotIA = -1000;
        /// <summary>El slot de quien maneja a ese monito, sea jugador o IA. Úsalo para Mensaje, no para Evento.Para.</summary>
        public static int SlotDe(Monito m) { return m.Jugador >= 0 ? m.Jugador : SlotIA - m.Id; }
        public Monito MonitoDe(int slot) { if (slot <= SlotIA) { Monito x = Buscar(SlotIA - slot) as Monito; return x != null && x.Jugador < 0 ? x : null; } if (slot < 0) return null; foreach (Monito m in Monitos) if (m.Jugador == slot) return m; return null; }
        /// <summary>El cuerpo de ese jugador: el que maneja o, si anda de fantasma, el que dejó durmiendo.</summary>
        public Monito CuerpoDe(int slot) { Monito r = MonitoDe(slot); if (r != null && !r.Fantasma || slot < 0) return r; foreach (Monito m in Monitos) if (m.SlotDueno == slot) return m; return null; }
        public int Jugadores { get { int n = 0; foreach (Asiento a in Asientos) if (a != null) n++; return n; } }

        // ---------- fases ----------
        void AlLobby() { int sigue = sigId; LimpiarRun(); sigId = sigue; Cambiar(Fase.Lobby); }          // los números siguen: Run.Numero no cambia y el cliente no puede confundir a los de la disco con los de la noche
        void Cambiar(Fase f) { Fase = f; TFase = 0f; Emitir(new Evento { Tipo = TipoEvento.Fase, N = (int)f, Para = -1 }); }
        void LimpiarRun()
        {
            foreach (Modulo m in modulos) try { m.TerminarRun(); } catch (Exception x) when (AlFallar != null) { Falla(m.GetType().Name, x); }
            Monitos.Clear(); Npcs.Clear(); Objetos.Clear(); Autos.Clear(); Interactuables.Clear(); porId.Clear(); sigId = 1; sigInter = 1;
            Run.Caidos.Clear(); Run.Premios.Clear(); Run.Vaca = 0; Run.Mods = Modificador.Nada; Run.Hora = Reglas.HoraInicio; Run.Titular = "";
            for (int i = 0; i < Mundo.Casas.Count; i++) Mundo.AbrirReja(i, false); for (int i = 0; i < Mundo.Puentes; i++) Mundo.CortarPuente(i, false);
            foreach (Asiento a in Asientos) if (a != null) { a.MonitoId = 0; a.Listo = a.EsBot; a.Entradas.Clear(); a.Saltados = Boton.Nada; }
        }
        /// <summary>Arma una run nueva. semilla 0 = al azar.</summary>
        public void Empezar(int semilla)
        {
            if (Jugadores == 0) return;
            LimpiarRun(); Run.Numero++; Run.Semilla = semilla != 0 ? semilla : Azar.Entre(1, int.MaxValue); Azar = new Azar(Run.Semilla);
            CrearGrupo();
            foreach (Modulo m in modulos) try { m.IniciarRun(); } catch (Exception x) when (AlFallar != null) { Falla(m.GetType().Name, x); }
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
            int quiere = Azar.Entre(2, 5), pide = (int)Run.Opcion("amigos", -1f); int solos = Math.Max(0, Math.Min(Reglas.MaxGrupo - grupo.Count, Math.Min(resto.Count, pide >= 0 ? pide : quiere)));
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
            RepartirCosas(m); m.Sueno = Azar.Entre(0f, 14f); Registrar(m); Monitos.Add(m); return m;
        }
        /// <summary>Lo saca del mundo (en la disco: se cambió de amigo o se fue).</summary>
        public void QuitarMonito(Monito m) { Soltar(m); porId.Remove(m.Id); Monitos.Remove(m); }
        /// <summary>
        /// Un jugador sin cuerpo pasa a manejar a un amigo de la IA. Si el que tenía anotado sigue libre, vuelve a ese y tal como iba; si no, el que esté mejor parado:
        /// en pie, despierto y cerca de otro jugador. Ese parte con un respiro, para que su noche no dure nada.
        /// </summary>
        public bool TomarNpc(Asiento a)
        {
            Monito mio = Buscar(a.MonitoId) as Monito, mejor = mio != null && Libre(mio) ? mio : null; bool suyo = mejor != null;
            if (!suyo) { float mc = 1e9f; foreach (Monito m in Monitos) if (Libre(m)) { float c = m.Sueno + (m.EnPie ? 0f : 1000f) + (m.Cargando != 0 || m.Mini != "" ? 25f : 0f) + LejosDeJugadores(m) * 0.15f; if (c < mc) { mc = c; mejor = m; } } }
            if (mejor == null) return false;
            Monito viejo = MonitoDe(a.Slot); if (viejo != null) viejo.Jugador = -1; foreach (Asiento o in Asientos) if (o != null && o != a && o.Ficha == mejor.Ficha.Id) o.Ficha = a.Ficha;      // era de un bot: cambian de ficha, nunca dos iguales
            mejor.Jugador = a.Slot; mejor.Mente = null; a.MonitoId = mejor.Id; a.Ficha = mejor.Ficha.Id; a.Entradas.Clear(); a.Saltados = Boton.Nada; if (!suyo) { mejor.Sueno = Math.Min(mejor.Sueno, Reglas.SuenoAlEntrar); mejor.Quieto = 0f; mejor.SinDano = Math.Max(mejor.SinDano, 3f); }
            Toast(a.Slot, "Ahora manejas a " + mejor.Ficha.Nombre, 0); return true;
        }
        static bool Libre(Monito m) { return m.Jugador < 0 && m.Vivo && !m.Llego && !m.Fantasma; }
        float LejosDeJugadores(Monito m) { float r = 200f; foreach (Monito o in Monitos) if (o.Jugador >= 0 && !o.Fantasma && o.EnPie) r = Math.Min(r, V3.Dist(o.Pos, m.Pos)); return r; }
        /// <summary>Se había ido con la noche terminada y volvió: sigue de fantasma sobre su propio cuerpo, no le toca otro amigo.</summary>
        public bool VolverDeFantasma(Asiento a, Monito cuerpo)
        {
            if (cuerpo == null || cuerpo.Fantasma || !cuerpo.Llego || cuerpo.SlotDueno >= 0 || cuerpo.Jugador >= 0 || MonitoDe(a.Slot) != null) return false;
            cuerpo.Jugador = a.Slot; a.Ficha = cuerpo.Ficha.Id; HacerFantasma(a); return true;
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
        public void Aviso(string clave, Entidad quien, string txt = "") { if (Fase == Fase.Lobby) { foreach (Modulo x in modulos) x.AvisoLobby(clave, quien, txt); return; } if (AlAviso != null) AlAviso(clave, quien, txt); }
        public Monito MonitoCerca(V3 p, float radio, Func<Monito, bool> si = null) { Monito r = null; float md = radio; foreach (Monito m in Monitos) if (m.EnPie && m.Mov.Estado != Estado.Adentro && (si == null || si(m))) { float d = V3.Dist(m.Pos, p); if (d < md) { md = d; r = m; } } return r; }
        public Npc NpcCerca(V3 p, float radio, Func<Npc, bool> si = null) { Npc r = null; float md = radio; foreach (Npc m in Npcs) if (!m.Borrar && (si == null || si(m))) { float d = V3.Dist(m.Pos, p); if (d < md) { md = d; r = m; } } return r; }
        /// <summary>Paga con lo que lleva encima. Sin billetera ni lucas sueltas no puede.</summary>
        public bool Pagar(Monito m, int lucas)
        {
            if (lucas <= 0) return true; if (m.Plata < lucas) return false;
            for (int v = 0; v < 2; v++) for (int i = 0; i < m.Items.Length && lucas > 0; i++)       // primero las sueltas, después la billetera
                { string t = Cosas.Tipo(m.Items[i]); if (v == 0 && t == Cosas.Lucas) { int n = Math.Min(lucas, m.Cantidad[i]); m.Cantidad[i] -= n; lucas -= n; if (m.Cantidad[i] <= 0) { m.Items[i] = null; m.Cantidad[i] = 0; } } else if (v == 1 && t == Cosas.Billetera) { int n = Math.Min(lucas, m.Cantidad[i] - 1); m.Cantidad[i] -= n; lucas -= n; } }
            Sonido("plata", m.Pos); return true;
        }
        /// <summary>Recibe plata: a la billetera, o suelta en una mano si no tiene. False si no le cabe.</summary>
        public bool DarPlata(Monito m, int lucas)
        {
            if (lucas <= 0) return true; int b = m.CasillaDe(Cosas.Billetera); if (b < 0) b = m.CasillaDe(Cosas.Lucas);
            if (b < 0) { b = Hueco(m, Cosas.Lucas); if (b < 0) { Toast(m, "No tienes dónde guardar la plata", 2); return false; } m.Items[b] = Cosas.Lucas; m.Cantidad[b] = 0; }
            m.Cantidad[b] += lucas; Sonido("plata", m.Pos); Toast(m, "+" + lucas + (lucas == 1 ? " luca" : " lucas"), 1); return true;
        }
        static int Hueco(Monito m, string cosa)
        {
            if (string.IsNullOrEmpty(m.Items[Reglas.ManoDer])) return Reglas.ManoDer; if (string.IsNullOrEmpty(m.Items[Reglas.ManoIzq])) return Reglas.ManoIzq;
            if (Cosas.Cabe(cosa)) for (int i = 0; i < Reglas.Bolsillos; i++) if (string.IsNullOrEmpty(m.Items[i])) return i; return -1;
        }
        /// <summary>Celular en una mano, billetera vacía y llaves en los bolsillos: así salen todos de la disco.</summary>
        public void RepartirCosas(Monito m)
        {
            for (int i = 0; i < m.Items.Length; i++) { m.Items[i] = null; m.Cantidad[i] = 0; } string de = ":" + m.Ficha.Id;
            m.Items[0] = Cosas.Billetera + de; m.Items[1] = Cosas.Llaves + de; m.Items[Reglas.ManoIzq] = Cosas.Celular + de; m.Cantidad[0] = m.Cantidad[1] = m.Cantidad[Reglas.ManoIzq] = 1;
        }
        /// <summary>Se le cae lo que lleva en las manos, cada una con esa probabilidad. Queda en el suelo para quien lo pille.</summary>
        public void Soltarse(Monito m, float prob) { if (Fase == Fase.Lobby) return; for (int i = Reglas.Bolsillos; i < m.Items.Length; i++) if (!string.IsNullOrEmpty(m.Items[i]) && Azar.Prob(prob)) AlSuelo(m, i); }
        public Objeto AlSuelo(Monito m, int casilla)
        {
            string c = m.Items[casilla]; if (string.IsNullOrEmpty(c)) return null; V2 d = Mate.Dir(Azar.Entre(0f, Mate.DosPI)) * Azar.Entre(0.6f, 1.5f); V2 p = Mundo.Caminable(m.Mov.Pos.XZ + d);
            Objeto o = CrearObjeto(TipoObjeto.Item, p.Con(Mundo.Suelo(p.X, p.Z, m.Mov.Pos.Y) + 0.05f), Cosas.Personal(c) ? -1f : 180f, m.Id, c); o.Cantidad = m.Cantidad[casilla]; o.Radio = 0.4f; m.Items[casilla] = null; m.Cantidad[casilla] = 0;
            Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = c, N = 3, Pos = o.Pos, Para = -1, Radio = 40 }); if (Cosas.Personal(c)) Toast(m, "Se te cayó: " + Cosas.Tipo(c), 2); Aviso("se_cayo", m, c); return o;
        }
        public bool Recoger(Monito m, Objeto o)
        {
            if (o.Borrar || o.Tipo != TipoObjeto.Item) return false; int h = Hueco(m, o.Item); if (Cosas.Tipo(o.Item) == Cosas.Lucas) { if (!DarPlata(m, o.Cantidad)) return false; o.Borrar = true; return true; }
            if (h < 0) { Toast(m, "Manos llenas: usa algo o bótalo con G", 2); return false; } m.Items[h] = o.Item; m.Cantidad[h] = Math.Max(1, o.Cantidad); o.Borrar = true; Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = o.Item, N = 1, Pos = o.Pos, Para = -1, Radio = 40 }); return true;
        }
        /// <summary>Cambia lo de un bolsillo con lo de la mano derecha (o la izquierda si la derecha no cabe en el bolsillo).</summary>
        public bool Sacar(Monito m, int bolsillo)
        {
            if (bolsillo < 0 || bolsillo >= Reglas.Bolsillos || string.IsNullOrEmpty(m.Items[bolsillo])) return false;
            for (int h = Reglas.ManoDer; h >= Reglas.ManoIzq; h--) if (string.IsNullOrEmpty(m.Items[h]) || Cosas.Cabe(m.Items[h])) { string t = m.Items[h]; int n = m.Cantidad[h]; m.Items[h] = m.Items[bolsillo]; m.Cantidad[h] = m.Cantidad[bolsillo]; m.Items[bolsillo] = t; m.Cantidad[bolsillo] = n; return true; }
            Toast(m, "Manos llenas: usa algo o bótalo con G", 2); return false;
        }
        /// <summary>Guarda algo de una mano en un bolsillo libre.</summary>
        public bool Guardar(Monito m, int mano)
        {
            if (mano < Reglas.Bolsillos || string.IsNullOrEmpty(m.Items[mano]) || !Cosas.Cabe(m.Items[mano])) return false;
            for (int i = 0; i < Reglas.Bolsillos; i++) if (string.IsNullOrEmpty(m.Items[i])) { m.Items[i] = m.Items[mano]; m.Cantidad[i] = m.Cantidad[mano]; m.Items[mano] = null; m.Cantidad[mano] = 0; return true; } return false;
        }
        /// <summary>Anota una parada (cada lugar cuenta una vez).</summary>
        public void Parada(Monito m, string lugar) { if (!m.Paradas.Contains(lugar)) { m.Paradas.Add(lugar); Despabilar(m, Reglas.ParadaDespierta); Aviso("parada", m, lugar); } }
        public void Despabilar(Monito m, float cuanto) { m.Sueno = Math.Max(0f, m.Sueno - cuanto); }
        public bool PuedeDormir(Monito m) { return m.Sueno >= Reglas.SuenoMinimo || m.Paradas.Count >= Reglas.ParadasMinimas; }

        public bool Dar(Monito m, string item, int cuantos = 1)
        {
            for (int i = 0; i < m.Items.Length; i++) if (m.Items[i] == item && !Cosas.Personal(item) && m.Cantidad[i] > 0 && m.Cantidad[i] < 3) { m.Cantidad[i] = Math.Min(3, m.Cantidad[i] + cuantos); Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = item, N = 1, Para = -1, Radio = 40 }); return true; }
            int h = Hueco(m, item); if (h < 0) return false; m.Items[h] = item; m.Cantidad[h] = cuantos; Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = item, N = 1, Para = -1, Radio = 40 }); return true;
        }
        public bool Quitar(Monito m, string item, int cuantos = 1) { for (int i = 0; i < m.Items.Length; i++) if (m.Items[i] == item && m.Cantidad[i] >= cuantos) { m.Cantidad[i] -= cuantos; if (m.Cantidad[i] <= 0) { m.Items[i] = null; m.Cantidad[i] = 0; } return true; } return false; }

        public void Danar(Cuerpo v, Entidad quien, float dano, string causa)
        {
            if (dano <= 0f || v.Borrar || v.Tiene("escudo") || Fase == Fase.Lobby) return;          // en la disco nadie pierde nada
            Monito m = v as Monito; if (m != null && (!m.Vivo || m.Mov.Estado == Estado.Durmiendo || m.Llego || m.SinDano > 0f || m.Mov.Estado == Estado.Adentro)) return;
            if (m != null) dano *= Copete.Dolor(m.Curadera); foreach (Modulo x in modulos) dano = x.AlDanar(v, quien, dano, causa);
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
            Terminar(m, "noqueado");
        }
        public void Revivir(Monito m, Monito quien, float vida)
        {
            if (m.Mov.Estado != Estado.Caido && m.Mov.Estado != Estado.Muerto) return;
            VolverAlCuerpo(m); m.Llego = false; m.Donde = ""; m.Sueno = Math.Min(m.Sueno, Reglas.SuenoAlDespertar); m.Mov.Estado = Estado.DePie; m.Mov.T = 0f; m.Vida = Math.Min(m.VidaMax, vida); m.SinDano = 2.5f; m.Reviviendo = 0f; m.Causa = ""; if (quien != null) { quien.Rescates++; DecirUna(quien, quien.Ficha.FrasesRescate); }
            Emitir(new Evento { Tipo = TipoEvento.Revivido, A = m.Id, B = quien != null ? quien.Id : 0, Pos = m.Pos, Para = -1 }); if (AlRevivir != null) AlRevivir(m, quien);
        }
        /// <summary>Lo bota al suelo con un impulso. No hace daño por sí solo. suelta = probabilidad de que se le caiga lo de cada mano. Devuelve false si no se cayó (escudo, o un módulo lo evitó en AlFlop).</summary>
        public bool Flop(Cuerpo c, V3 impulso, float segundos, float suelta = Reglas.SueltaFlop, string causa = "")
        {
            Monito m = c as Monito; if (c.Tiene("escudo") || m != null && (!m.EnPie || m.Mov.Estado == Estado.Adentro || m.Mov.Estado == Estado.EnAuto)) return false;
            segundos = Math.Max(Reglas.FlopMin, segundos); foreach (Modulo x in modulos) if (!x.AlFlop(c, causa, ref impulso, ref segundos, ref suelta)) return false;
            if (m != null) { Soltar(m); m.Botadas++; m.Usando = 0; m.TUsando = 0f; Soltarse(m, suelta); }
            c.Mov.Estado = Estado.Flop; c.Mov.T = -segundos; c.Mov.Vel = c.Mov.Vel * 0.3f + impulso; c.Mov.EnSuelo = false;
            Emitir(new Evento { Tipo = TipoEvento.Flop, A = c.Id, N = segundos, Pos = c.Pos, Para = -1, Radio = Reglas.RangoRelevante }); if (AlBotar != null) AlBotar(c, causa); return true;
        }
        public void Aturdir(Cuerpo c, float segundos) { if (c.Tiene("escudo")) return; foreach (Modulo x in modulos) if (!x.AlAturdir(c, ref segundos)) return; c.Poner("aturdido", segundos); }
        public void Empujar(Cuerpo c, V3 impulso)
        {
            if (c.Tiene("escudo")) return; foreach (Modulo x in modulos) if (!x.AlEmpujar(c, ref impulso)) return;
            c.Mov.Vel = c.Mov.Vel + impulso; if (impulso.Y > 1f) c.Mov.EnSuelo = false;
        }
        /// <summary>Come algo. La vida se multiplica por el bajón (el del vasito de cheddar dura una comida; el de andar volado, lo que dure) y el orégano suma 8. Con la guata llena además se pasa un poco el sueño.</summary>
        public void Comer(Monito m, float vida, float curadera = 0f, float pila = 0f)
        {
            if (vida > 0f) { float k = m.Fuerza("bajon", 1f), extra = m.Fuerza("aderezo", 0f); if (k > 1f && k < 1.5f) m.Sacar("bajon"); if (extra > 0f) m.Sacar("aderezo"); Curar(m, vida * k + extra); Despabilar(m, vida * 0.25f); }
            if (curadera != 0f) m.Curadera = Mate.Limitar(m.Curadera + curadera, Math.Min(m.Curadera, Reglas.CuraderaPiso), 100f); m.Mov.Pila = Mate.Limitar(m.Mov.Pila + pila, 0f, Reglas.PilaMax); Sonido("comer", m.Pos, 0.7f, 12f);
        }
        /// <summary>Se toma un trago: sube la curadera y da un empujón de velocidad. Lo usan chela, piscola y todo copete.</summary>
        public void Tomar(Monito m, float grados, string que)
        {
            if (!m.EnPie) return; m.Tragos++; m.Curadera = Math.Min(100f, m.Curadera + grados * FichaJugable.Mult(m.Ficha.Higado, -0.1f)); m.Poner("copete", Reglas.CopeteDura, Reglas.CopeteEmpuje);
            Sonido("tomar", m.Pos); Visual("notas", m.Pos + new V3(0, 1.8f, 0), 1f, m.Id); Aviso("tomo", m, que);
            if (m.Curadera >= 99f) m.Waja += 0.45f; if (m.Curadera > Reglas.CuraderaWaja) Toast(m, "Te estás yendo de waja", 2);
        }
        /// <summary>Se pasó de copete: wajea, se cae, deja el piso resbaloso y se le pasa un poco. caer = false: la waja a propósito (ModuloWaja), de pie y sin anunciarla. Devuelve el charco, o null si no estaba en pie.</summary>
        public Objeto IrseDeWaja(Monito m, bool caer = true)
        {
            if (!m.EnPie) return null; m.Waja = 0f; m.Wajas++; m.Curadera = Math.Max(Reglas.CuraderaPiso, m.Curadera - Reglas.WajaBaja); m.Sacar("copete"); m.Poner("lento", caer ? 9f : 3f, caer ? 0.72f : 0.85f);
            V3 p = m.Pos + (Mate.Dir(m.Rumbo) * 0.9f).Con(0.03f); Objeto o = CrearObjeto(TipoObjeto.Vomito, p, 45f, m.Id); o.Radio = 1.1f; Sonido("vomito", p); Visual("salpicon", p, 1f, m.Id);
            if (caer) { Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = m.Ficha.Nombre + " se fue de waja", N = 2, Para = -1 }); Flop(m, new V3(0, 1.2f, 0), 2.2f, Reglas.SueltaWaja, "waja"); } Aviso("waja", m); return o;
        }
        /// <summary>Teletransporta con seguridad.</summary>
        public void Mandar(Cuerpo c, V2 p) { p = Mundo.Caminable(p); c.Poner(p.Con(Mundo.Suelo(p.X, p.Z, 2f))); c.Mov.EnSuelo = true; }
        /// <summary>Se puede llevar a caballito: caído, dormido o noqueado, con a lo más un amigo cargándolo.</summary>
        public bool SePuedeCargar(Monito quien, Monito a) { return quien != a && quien.EnPie && quien.Cargando == 0 && !a.Fantasma && (a.CargadoPor == 0 || a.CargadoPor2 == 0) && (a.Mov.Estado == Estado.Caido || a.Mov.Estado == Estado.Durmiendo || a.Mov.Estado == Estado.Muerto); }
        /// <summary>Lo toma en brazos con las DOS manos: lo que llevaba en ellas va al bolsillo si cabe; si no, queda en el suelo.</summary>
        public bool Cargar(Monito quien, Monito a)
        {
            if (!SePuedeCargar(quien, a)) return false;
            for (int i = Reglas.Bolsillos; i < quien.Items.Length; i++) if (!string.IsNullOrEmpty(quien.Items[i]) && !Guardar(quien, i)) AlSuelo(quien, i);
            quien.Cargando = a.Id; if (a.CargadoPor == 0) a.CargadoPor = quien.Id; else a.CargadoPor2 = quien.Id; Aviso("cargo", quien, a.Ficha.Id); return true;
        }
        public int Cargadores(Monito a) { return (a.CargadoPor != 0 ? 1 : 0) + (a.CargadoPor2 != 0 ? 1 : 0); }
        void LlevarA(Monito a)
        {
            Monito p = Buscar(a.CargadoPor) as Monito, q = Buscar(a.CargadoPor2) as Monito;
            if (p != null && !p.EnPie) { Soltar(p); p = null; } if (q != null && !q.EnPie) { Soltar(q); q = null; }
            if (p != null && q != null && V2.Dist(p.Mov.Pos.XZ, q.Mov.Pos.XZ) > Reglas.CargarDistancia) { Soltar(q); q = null; Sonido("tropiezo", a.Mov.Pos); }
            Monito g = p ?? q; if (g == null) return; V3 c = q != null && p != null ? V3.Mezcla(p.Mov.Pos, q.Mov.Pos, 0.5f) : g.Mov.Pos - Mate.Dir(g.Mov.Rumbo).Con(0f) * 0.8f;
            a.Mov.Pos = c + new V3(0, p != null && q != null ? 0.95f : 0.1f, 0); a.Mov.Rumbo = g.Mov.Rumbo; a.Mov.Vel = g.Mov.Vel; a.Pos = a.Mov.Pos;
        }
        /// <summary>Suelta lo que carga y se suelta de quien lo carga.</summary>
        public void Soltar(Monito m)
        {
            if (m.Cargando != 0)
            {
                Monito a = Buscar(m.Cargando) as Monito; m.Cargando = 0;
                if (a != null) { if (a.CargadoPor == m.Id) { a.CargadoPor = a.CargadoPor2; a.CargadoPor2 = 0; } else if (a.CargadoPor2 == m.Id) a.CargadoPor2 = 0; if (a.CargadoPor == 0) { V2 s = Mundo.Caminable(a.Mov.Pos.XZ); a.Mov.Pos = s.Con(Mundo.Suelo(s.X, s.Z, a.Mov.Pos.Y)); a.Mov.Vel = new V3(0, 0, 0); if (a.Mov.Estado == Estado.Cargado) a.Mov.Estado = Estado.DePie; } }
            }
            if (m.CargadoPor != 0) { Monito q = Buscar(m.CargadoPor) as Monito, r = Buscar(m.CargadoPor2) as Monito; m.CargadoPor = m.CargadoPor2 = 0; if (q != null) q.Cargando = 0; if (r != null) r.Cargando = 0; if (m.Mov.Estado == Estado.Cargado) m.Mov.Estado = Estado.DePie; }
        }
        /// <summary>A un dormido o noqueado lo llevaron a otra parte: cambia dónde amanece.</summary>
        public void Reubicar(Monito m, string donde)
        {
            Soltar(m); if (m.Mov.Estado == Estado.Muerto || m.Mov.Estado == Estado.Caido) m.Vida = 1f; m.Mov.Estado = Estado.Adentro; m.Donde = donde; Aviso("salvado", m, donde);
            if (!m.Llego) { Terminar(m, donde); return; } Emitir(new Evento { Tipo = TipoEvento.Dormido, A = m.Id, Txt = donde, N = 2, Pos = m.Pos, Para = -1 }); if (AlTerminar != null) AlTerminar(m);
        }
        /// <summary>Se durmió adentro de una casa u otro lugar: donde = "casa:apodo", "lugar:id", "mina", "after", "vieja", "preso".</summary>
        public void Llegar(Monito m, string donde) { if (m.Llego || !m.Vivo) return; Monito carga = Buscar(m.Cargando) as Monito; Soltar(m); if (carga != null) Reubicar(carga, donde); m.Mov.Estado = Estado.Adentro; m.Mini = ""; if (AlLlegar != null) AlLlegar(m); Terminar(m, donde); }
        /// <summary>El sueño lo venció: cabecea donde esté. Un amigo lo puede despertar por un rato; si no, ahí terminó su noche.</summary>
        public void Cabecear(Monito m)
        {
            if (!m.EnPie) return; Soltar(m); m.Mov.Estado = Estado.Durmiendo; m.Mov.T = 0f; m.Mov.Vel = new V3(0, 0, 0); m.TCaido = Reglas.TiempoDespertar; m.Reviviendo = 0f; m.Mini = ""; m.Usando = 0;
            Emitir(new Evento { Tipo = TipoEvento.Dormido, A = m.Id, N = 1, Pos = m.Pos, Para = -1 }); Visual("zzz", m.Pos + new V3(0, 1.2f, 0), Reglas.TiempoDespertar, m.Id); Aviso("durmio", m);
        }
        public void Despertar(Monito m, Monito quien)
        {
            if (m.Mov.Estado != Estado.Durmiendo) return; m.Mov.Estado = Estado.DePie; m.Mov.T = 0f; m.Sueno = Math.Min(m.Sueno, Reglas.SuenoAlDespertar); m.Reviviendo = 0f; if (m.Llego) { m.Llego = false; m.Donde = ""; VolverAlCuerpo(m); }
            if (quien != null) { quien.Rescates++; DecirUna(quien, quien.Ficha.FrasesRescate); } Emitir(new Evento { Tipo = TipoEvento.Revivido, A = m.Id, B = quien != null ? quien.Id : 0, Pos = m.Pos, Para = -1 });
        }
        /// <summary>Lo despierta algo fuerte (chela, beso, grito…) aunque ya se haya dormido del todo o esté noqueado. False si ya no hay caso.</summary>
        public bool Espabilar(Monito m, Monito quien, string como, float vida)
        {
            if (m.Fantasma || m.Mov.Estado == Estado.Adentro || m.EnPie) return false;
            if (m.Llego) { if (m.Despertadas >= Reglas.DespertadasMax) { if (quien != null) Toast(quien, "A " + m.Ficha.Nombre + " ya no lo despierta nada", 2); return false; } m.Despertadas++; }
            Soltar(m); if (m.Mov.Estado == Estado.Durmiendo) { Despertar(m, quien); m.Vida = Math.Max(m.Vida, Math.Min(m.VidaMax, vida)); } else Revivir(m, quien, vida); m.Quieto = 0f; Aviso("espabilo", m, como); return true;
        }
        /// <summary>Terminó la noche de este monito. donde: ver Llegar; en la calle lo resuelve el módulo de finales con la posición.</summary>
        public void Terminar(Monito m, string donde)
        {
            if (m.Llego) return; Soltar(m); m.Llego = true; m.Donde = donde ?? ""; m.Aviso = ""; m.AvisoId = 0; Emitir(new Evento { Tipo = TipoEvento.Dormido, A = m.Id, Txt = m.Donde, N = 2, Pos = m.Pos, Para = -1 });
            if (AlTerminar != null) AlTerminar(m); if (m.Jugador >= 0 && Asientos[m.Jugador] != null) HacerFantasma(Asientos[m.Jugador]);
        }
        public void Preso(Monito m) { if (m.Llego) return; if (Gratis(m, "pacos")) { Toast(m, "Les convidaste las donuts del turno. Circule, joven", 1); return; } Soltar(m); m.Mov.Estado = Estado.Adentro; Toast(-1, m.Ficha.Nombre + " se fue en cana", 2); Sonido("sirena", m.Pos); Terminar(m, "preso"); }
        /// <summary>El jugador sigue dando vueltas como fantasma; su cuerpo queda donde se durmió (se puede cargar).</summary>
        void HacerFantasma(Asiento a)
        {
            Monito c = MonitoDe(a.Slot); if (c == null) return; c.Jugador = -1; c.SlotDueno = a.Slot; c.Ent = new Entrada { Rumbo = c.Rumbo };
            NuevoFantasma(a, c.Ficha, c.Curadera, c.Pos);
        }
        void NuevoFantasma(Asiento a, FichaJugable ficha, float curadera, V3 p)
        {
            Monito f = new Monito { Ficha = ficha, Jugador = a.Slot, SlotDueno = -1, Llego = true, Curadera = curadera, Bateria = 0f }; f.Mov.Estado = Estado.Muerto; f.Mov.Pila = Reglas.PilaMax; f.Poner(p + new V3(0, 1.4f, 0)); f.Marcar(Marca.Fantasma, true); Registrar(f); Monitos.Add(f); a.MonitoId = f.Id;
        }
        /// <summary>Entró tarde y ya no quedan amigos libres: da vueltas de fantasma al lado de alguien que siga en pie. Su noche no cuenta.</summary>
        public void EntrarDeFantasma(Asiento a)
        {
            FichaJugable f = Fichas.Jugable(a.Ficha); if (f == null || MonitoDe(a.Slot) != null) return; Monito cerca = null; foreach (Monito m in Monitos) if (!m.Fantasma && (cerca == null || m.EnPie && !cerca.EnPie)) cerca = m;
            Lugar c = Mundo.BuscarLugar("candelaria"); V2 p = c != null ? c.Entrada : new V2(0, 0); NuevoFantasma(a, f, 30f, cerca != null ? cerca.Pos : p.Con(Mundo.Suelo(p.X, p.Z, 2f))); Toast(a.Slot, "Llegaste tarde: ya no quedan amigos libres. Mira y molesta", 0);
        }
        void VolverAlCuerpo(Monito c)
        {
            if (c.SlotDueno < 0) return; Asiento a = Asientos[c.SlotDueno]; if (a != null) { Monito f = MonitoDe(a.Slot); if (f != null && f.Fantasma) { porId.Remove(f.Id); Monitos.Remove(f); } c.Jugador = a.Slot; a.MonitoId = c.Id; a.Entradas.Clear(); } c.SlotDueno = -1;
        }

        // ---------- tick ----------
        public void Avanzar()
        {
            Eventos.Clear(); Tick++; TFase += Reglas.Dt;
            LeerEntradas();
            switch (Fase)
            {
                case Fase.Lobby: TickLobby(); return;
                case Fase.Intro: if (TFase >= DuracionIntro) Cambiar(Fase.Run); Fotografiar(); return;
                case Fase.Final: if (TFase >= DuracionFinal) AlLobby(); return;
            }
            const float dt = Reglas.Dt; Run.Hora += Reglas.HorasPorSegundo * dt;
            for (int i = 0; i < Monitos.Count; i++) Monitos[i].Visible = 1f;
            foreach (Modulo m in modulos) try { m.Tick(dt); } catch (Exception x) when (AlFallar != null) { Falla(m.GetType().Name, x); }
            for (int i = 0; i < Monitos.Count; i++) try { TickMonito(Monitos[i], dt); } catch (Exception x) when (AlFallar != null) { Falla("monitos", x); }
            for (int i = 0; i < Npcs.Count; i++) TickEfectos(Npcs[i], dt);
            foreach (Modulo m in modulos) try { m.Despues(dt); } catch (Exception x) when (AlFallar != null) { Falla(m.GetType().Name, x); }
            Barrer(dt);
            int total = 0; for (int i = 0; i < Monitos.Count; i++) total += Monitos[i].Plata; Run.Vaca = total;
            Fotografiar();
            if (Termino != null ? Termino() : NadieEnLaCalle()) Terminar();
        }
        /// <summary>Saca lo que se borró o caducó.</summary>
        void Barrer(float dt)
        {
            for (int i = Npcs.Count - 1; i >= 0; i--) { Npc n = Npcs[i]; if (n.Caduca >= 0f) { n.Caduca -= dt; if (n.Caduca <= 0f) n.Borrar = true; } if (n.Borrar) { porId.Remove(n.Id); Npcs.RemoveAt(i); } }
            for (int i = Objetos.Count - 1; i >= 0; i--) { Objeto o = Objetos[i]; o.T += dt; if (o.Queda >= 0f) { o.Queda -= dt; if (o.Queda <= 0f) o.Borrar = true; } if (o.Borrar) { porId.Remove(o.Id); Objetos.RemoveAt(i); } }
            for (int i = Autos.Count - 1; i >= 0; i--) if (Autos[i].Borrar) { porId.Remove(Autos[i].Id); Autos.RemoveAt(i); }
            for (int i = Interactuables.Count - 1; i >= 0; i--) if (Interactuables[i].Borrar) Interactuables.RemoveAt(i);
        }
        /// <summary>La disco: se camina, se baila, se toma y se empuja, pero no corre el sueño, la batería ni la noche, y no se pierde nada. Todo lo demás lo pone ModuloHub.</summary>
        void TickLobby()
        {
            const float dt = Reglas.Dt; foreach (Modulo m in modulos) try { m.TickLobby(dt); } catch (Exception x) when (AlFallar != null) { Falla(m.GetType().Name, x); } if (Fase != Fase.Lobby) { Fotografiar(); return; }          // salieron en este tick
            for (int i = 0; i < Monitos.Count; i++) try { TickEnDisco(Monitos[i], dt); } catch (Exception x) when (AlFallar != null) { Falla("monitos", x); } for (int i = 0; i < Npcs.Count; i++) TickEfectos(Npcs[i], dt);
            foreach (Modulo m in modulos) try { m.DespuesLobby(dt); } catch (Exception x) when (AlFallar != null) { Falla(m.GetType().Name, x); } Barrer(dt); Fotografiar();
        }
        void TickEnDisco(Monito m, float dt)
        {
            TickEfectos(m, dt); if (m.EsperaGolpe > 0f) m.EsperaGolpe -= dt; if (m.SinDano > 0f) m.SinDano -= dt;
            m.Waja = m.Curadera > Reglas.CuraderaWaja ? m.Waja + dt / Reglas.WajaAguante * (1f + (m.Curadera - Reglas.CuraderaWaja) / 7f) : Math.Max(0f, m.Waja - dt * 0.2f); if (m.Waja >= 1f && m.EnPie && m.Mov.EnSuelo) IrseDeWaja(m);
            m.Extra = (byte)Mate.Limitar((int)m.Curadera, 0, 100); m.Marcar(Marca.ConLlaves, m.ConLlaves); m.Marcar(Marca.Agachado, m.Ent.Tiene(Boton.Agachar));
            ParamMov p = Param(m); Movimiento.Paso(ref m.Mov, m.Ent, p, Mundo); m.Pos = m.Mov.Pos; if (!m.EnPie) { m.Aviso = ""; m.AvisoId = 0; return; }
            Usar(m, dt); if (p.Quieto && m.Mini != "" || m.Mov.Estado != Estado.DePie && m.Mov.Estado != Estado.Aire) return;
            if (m.Apreto(Boton.Golpe) && m.EsperaGolpe <= 0f) Golpear(m);
        }
        /// <summary>Ya no queda en pie ningún jugador (o nadie, si solo juega la máquina).</summary>
        public bool NadieEnLaCalle()
        {
            bool hayGente = false; foreach (Asiento a in Asientos) if (a != null && !a.EsBot) hayGente = true;
            foreach (Monito m in Monitos) if (!m.Fantasma && m.Vivo && !m.Llego && (!hayGente || m.Jugador >= 0)) return false; return true;
        }
        public void Terminar() { if (Fase != Fase.Run) return; if (AlAcabar != null) AlAcabar(); Cambiar(Fase.Final); }
        void Fotografiar() { foreach (Monito m in Monitos) m.SincPos(); foreach (Npc n in Npcs) n.SincPos(); }
        const Boton Clics = Boton.Saltar | Boton.Usar | Boton.Golpe | Boton.Item | Boton.Botar | Boton.Poder | Boton.Lanzar | Boton.Linterna;
        void LeerEntradas()
        {
            foreach (Asiento a in Asientos)
            {
                if (a == null) continue; Monito m = MonitoDe(a.Slot);
                if (a.Entradas.Count > 6) while (a.Entradas.Count > 3) a.Saltados |= a.Entradas.Dequeue().Botones & Clics;        // iba atrasado: se pone al día, sin comerse los clics
                if (a.Entradas.Count > 0) { a.Ultima = a.Entradas.Dequeue(); a.UltimaSeq = a.Ultima.Seq; a.Ultima.Botones |= a.Saltados; a.Saltados = Boton.Nada; }
                if (m != null && (Fase == Fase.Run || Fase == Fase.Lobby)) { m.EntAntes = m.Ent; m.Ent = a.Ultima; m.Casilla = Mate.Limitar(a.Ultima.Casilla, 0, Reglas.Casillas - 1); }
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
        /// <summary>Cuánto lo frena lo que carga. El efecto "cargador" (Pablo) lo alivia.</summary>
        float PesoCarga(Monito m) { if (m.Cargando == 0) return 1f; Monito a = Buscar(m.Cargando) as Monito; float k = a != null && a.CargadoPor2 != 0 ? Reglas.CargarDos : a != null && a.Mov.Estado == Estado.Cargado ? 0.62f : Reglas.CargarSolo; return Mate.Mezcla(k, 1f, Mate.Uno(m.Fuerza("cargador", 0f))); }
        public ParamMov Param(Monito m)
        {
            ParamMov p = ParamMov.Normal; p.Curadera = m.Curadera; p.Aguante = FichaJugable.Mult(m.Ficha.Aguante, -0.08f);
            p.Velocidad = FichaJugable.Mult(m.Ficha.Velocidad, 0.045f) * Movimiento.Animo(m.Curadera) * m.Fuerza("copete", 1f) * (m.Tiene("palida") ? 0.25f : m.Tiene("volado") ? 0.92f : 1f) * m.Rapidez() * PesoCarga(m) * (m.Peste != "" ? 0.92f : 1f);
            if (m.Tiene("sin_frenos")) { p.SinFrenos = true; p.PilaInfinita = true; p.Velocidad *= m.Fuerza("sin_frenos", 1.9f); }
            if (m.Tiene("pila_infinita")) p.PilaInfinita = true; p.Resbala = m.Tiene("resbala"); p.Quieto = m.Tiene("quieto") || m.Mini != "" || m.TUsando > 0f && m.Usando != 0;
            foreach (Modulo x in modulos) x.AlMover(m, ref p); return p;
        }
        void TickMonito(Monito m, float dt)
        {
            TickEfectos(m, dt); if (m.CargadoPor != 0 && m.Mov.Estado != Estado.Cargado) LlevarA(m); if (m.Llego || !m.Vivo) return;
            if (m.Mov.Estado == Estado.Durmiendo) { m.TCaido -= dt; if (m.Reviviendo > 0f) m.Reviviendo = Math.Max(0f, m.Reviviendo - dt * 0.5f); if (m.TCaido <= 0f) Terminar(m, ""); return; }
            m.Quieto = m.Vel.XZ.Largo > 0.4f && m.Mov.Estado != Estado.EnAuto || m.Mini != "" || m.Usando != 0 || m.Mov.Estado == Estado.Bailando ? 0f : m.Quieto + dt;
            m.Sueno = Math.Min(100f, m.Sueno + Reglas.SuenoPorSeg * dt * FichaJugable.Mult(m.Ficha.Velocidad, 0.045f) * Copete.Sueno(m.Curadera) * (m.Mov.Estado == Estado.Sentado ? 1.5f : 1f) * (m.Quieto > Reglas.QuietoDos ? 10f : m.Quieto > Reglas.QuietoUno ? 4f : 1f) * (m.Tiene("volado") ? 1.3f : 1f) * (Run.Hora >= Reglas.HoraSol ? 4f : 1f));
            if (m.Sueno >= 100f && (m.Mov.EnSuelo || m.Mov.Estado == Estado.Sentado) && m.EnPie) { Cabecear(m); return; }
            if (m.Recarga > 0f) m.Recarga = Math.Max(0f, m.Recarga - dt * Copete.Recarga(m.Curadera)); if (m.EsperaGolpe > 0f) m.EsperaGolpe -= dt; if (m.EsperaGesto > 0f) m.EsperaGesto -= dt; if (m.SinDano > 0f) m.SinDano -= dt;
            if (m.Curadera > Reglas.CuraderaPiso) m.Curadera = Math.Max(Reglas.CuraderaPiso, m.Curadera - Reglas.CuraderaBajaPorMin / 60f * dt); m.Waja = m.Curadera > Reglas.CuraderaWaja ? m.Waja + dt / Reglas.WajaAguante * (1f + (m.Curadera - Reglas.CuraderaWaja) / 7f) : Math.Max(0f, m.Waja - dt * 0.2f); if (m.Waja >= 1f && m.EnPie && m.Mov.EnSuelo) IrseDeWaja(m); if (m.Curadera > Reglas.CuraderaTambalea) m.TiempoCurado += dt;
            if (m.Apreto(Boton.Linterna)) m.Linterna = !m.Linterna && m.Bateria > 1f; m.Bateria = Math.Max(0f, m.Bateria - (Reglas.BateriaBase + (m.Linterna ? Reglas.BateriaLinterna : 0f)) * dt); if (m.Bateria <= 0f) m.Linterna = false;
            m.Extra = (byte)Mate.Limitar((int)m.Curadera, 0, 100); if (m.Linterna && !m.TieneCelular) m.Linterna = false; m.Marcar(Marca.Linterna, m.Linterna); m.Marcar(Marca.Peste, m.Peste != ""); m.Marcar(Marca.ConLlaves, m.ConLlaves); m.Marcar(Marca.Agachado, m.Ent.Tiene(Boton.Agachar)); m.Marcar(Marca.Cargando, m.Cargando != 0);

            if (m.Mov.Estado == Estado.Caido) { m.TCaido -= dt; if (m.Reviviendo > 0f && m.Reviviendo < Reglas.TiempoRevivir) m.Reviviendo = Math.Max(0f, m.Reviviendo - dt * 0.5f); if (m.TCaido <= 0f) { Matar(m, null, m.Causa); return; } }
            else if (m.Mov.EnSuelo && m.Curadera > Reglas.CuraderaTropieza && m.Ent.Tiene(Boton.Correr) && m.Vel.XZ.Largo > 5f && !m.Tiene("maquina") && Azar.Prob(0.045f * dt)) { if (Flop(m, new V3(m.Vel.X * 0.5f, 2.5f, m.Vel.Z * 0.5f), 1.1f, Reglas.SueltaTropiezo, "tropiezo")) Sonido("tropiezo", m.Pos); }

            if (m.CargadoPor != 0 && m.Mov.Estado != Estado.Cargado) return;
            if (m.Mov.Estado == Estado.Bailando && (m.Ent.Mover.Largo2 > 0.04f || (m.Ent.Botones & (Boton.Saltar | Boton.Golpe | Boton.Usar)) != 0 && m.Mov.T > 0.3f || m.Mov.T > 9f)) { m.Mov.Estado = Estado.DePie; m.Mov.T = 0f; }
            if (m.CargadoPor != 0) { Monito q = Buscar(m.CargadoPor) as Monito; if (q == null || !q.EnPie) Soltar(m); else { m.Mov.Pos = q.Mov.Pos + new V3(0, 1.15f, 0); m.Mov.Rumbo = q.Mov.Rumbo; m.Mov.Vel = q.Mov.Vel; if (m.Mov.Estado == Estado.Cargado && m.Apreto(Boton.Saltar)) { Soltar(m); m.Mov.Vel = new V3(0, 4f, 0); } return; } }

            ParamMov p = Param(m); V3 antes = m.Mov.Pos; float golpe = Movimiento.Paso(ref m.Mov, m.Ent, p, Mundo);
            m.Metros += V2.Dist(antes.XZ, m.Mov.Pos.XZ);
            if (golpe > 11f) { Danar(m, null, (golpe - 10f) * 6f, "se cayó de muy alto"); Flop(m, new V3(0, 1, 0), 1.2f, causa: "caida"); }
            if (Mundo.EnRio(m.Mov.Pos.X, m.Mov.Pos.Z) && m.Mov.Pos.Y < -1.5f) { Sonido("agua", m.Mov.Pos); Danar(m, null, 22f, "se lo llevó el Mapocho"); if (m.Vivo) { Mandar(m, m.Mov.Pos.XZ); Flop(m, new V3(0, 3, 0), 1.5f); m.Poner("lento", 12f, 0.8f); Toast(m, "Quedaste empapado", 2); } }
            m.Pos = m.Mov.Pos;
            if (!m.EnPie) { m.Aviso = ""; m.AvisoId = 0; m.Usando = 0; return; }
            Usar(m, dt); if (p.Quieto && m.Mini != "") return;
            if (m.Mov.Estado != Estado.DePie && m.Mov.Estado != Estado.Aire) return;
            if (m.Cargando != 0) { if (m.Apreto(Boton.Botar)) Soltar(m); return; }          // con las dos manos ocupadas no se hace nada más
            if (m.Apreto(Boton.Golpe) && m.EsperaGolpe <= 0f && m.Cargando == 0) Golpear(m);
            if (m.Apreto(Boton.Poder)) { if (m.Recarga > 0f) Toast(m, "Te falta: " + (int)Math.Ceiling(m.Recarga) + " s", 2); else foreach (Modulo x in modulos) if (x.UsarPoder(m)) { if (m.Recarga <= 0f) { m.Recarga = m.Ficha.PoderRecarga; DecirUna(m, m.Ficha.FrasesPoder); } break; } }
            if (m.Apreto(Boton.Item) && m.ItemActual != "" && m.Casilla < Reglas.Bolsillos) { int b = m.Casilla; Sacar(m, b); }
            else if (m.Apreto(Boton.Item) && m.ItemActual != "") { string it = m.ItemActual; bool gasta = true; foreach (Modulo x in modulos) if (x.UsarItem(m, it, ref gasta)) { Emitir(new Evento { Tipo = TipoEvento.Item, A = m.Id, Txt = it, N = 2, Pos = m.Pos, Para = -1, Radio = 40 }); if (gasta) Quitar(m, it); break; } }
            if (m.Apreto(Boton.Botar) && m.ItemActual != "") AlSuelo(m, m.Casilla);
        }
        void Golpear(Monito m)
        {
            m.EsperaGolpe = Reglas.EmpujonRecarga; m.Mov.Pila = Math.Max(0f, m.Mov.Pila - Reglas.EmpujonPila); V2 d = Mate.Dir(m.Ent.Rumbo); m.Mov.Rumbo = m.Ent.Rumbo;
            foreach (Modulo x in modulos) if (x.Golpe(m, d)) return;
            Cuerpo mejor = AlAlcance(m, d);
            Emitir(new Evento { Tipo = TipoEvento.Golpe, A = m.Id, B = mejor != null ? mejor.Id : 0, Pos = m.Pos, Para = -1, Radio = Reglas.RangoRelevante });
            if (mejor == null) return; m.Golpes++; Sonido("golpe", mejor.Pos); V3 imp = (d * (Reglas.EmpujonFuerza * Copete.Empuje(m.Curadera))).Con(2.2f); Despabilar(m, 2f);
            float flop = mejor is Monito ? 0.9f : 0f; foreach (Modulo x in modulos) x.AlPegar(m, mejor, ref imp, ref flop);
            if (flop > 0f) Flop(mejor, imp, flop, causa: "empujon"); else Empujar(mejor, imp);
            Conecto(m, mejor);
        }
        /// <summary>A quién le llegaría el empujón de m hacia d: el personaje más cercano y, si no hay, el amigo más cercano. null = al aire.</summary>
        public Cuerpo AlAlcance(Monito m, V2 d)
        {
            Cuerpo mejor = null; float md = Reglas.EmpujonAlcance;
            foreach (Npc n in Npcs) { V2 v = n.Pos.XZ - m.Pos.XZ; float l = v.Largo - n.Radio; if (l < md && V2.Punto(v.Normal, d) > 0.35f && Math.Abs(n.Pos.Y - m.Pos.Y) < 1.5f) { md = l; mejor = n; } }
            if (mejor == null) foreach (Monito o in Monitos) if (o != m && o.EnPie && o.Mov.Estado != Estado.Adentro) { V2 v = o.Pos.XZ - m.Pos.XZ; float l = v.Largo - o.Radio; if (l < md && V2.Punto(v.Normal, d) > 0.35f && Math.Abs(o.Pos.Y - m.Pos.Y) < 1.5f) { md = l; mejor = o; } }
            return mejor;
        }
        /// <summary>Avisa a todos (AlGolpear) que m le pegó a ese. El módulo que hace el empujón a su manera (Modulo.Golpe) lo llama por cada alcanzado.</summary>
        public void Conecto(Monito m, Cuerpo a) { if (AlGolpear != null && Fase == Fase.Run) AlGolpear(m, a); }
        void Usar(Monito m, float dt)
        {
            // revivir y levantar amigos tiene prioridad sobre todo lo demás
            Monito caido = null; float md = 1.7f; foreach (Monito o in Monitos) if (o != m && (o.Mov.Estado == Estado.Caido || o.Mov.Estado == Estado.Durmiendo && !o.Llego) && o.CargadoPor == 0) { float d = V3.Dist(o.Mov.Pos, m.Mov.Pos); if (d < md) { md = d; caido = o; } }
            if (m.Cargando == 0 && (caido == null || m.Ent.Tiene(Boton.Agachar)))
            {
                Monito b = null; float mb = 1.7f; foreach (Monito o in Monitos) if (SePuedeCargar(m, o)) { float d = V3.Dist(o.Mov.Pos, m.Mov.Pos); if (d < mb) { mb = d; b = o; } }
                if (b != null && (b.Llego || m.Ent.Tiene(Boton.Agachar)) && !(b.Donde.StartsWith("casa") || b.Donde == "mina"))
                {
                    m.Aviso = (b.CargadoPor != 0 ? "Ayudar a llevar a " : "Llevar a caballito a ") + b.Ficha.Nombre; m.AvisoId = -b.Id;
                    if (!m.Ent.Tiene(Boton.Usar)) { m.Usando = 0; m.TUsando = 0f; } else { if (m.Usando != -b.Id) { m.Usando = -b.Id; m.TUsando = 0f; } m.TUsando += dt; if (m.TUsando >= Reglas.CargarSegundos) { m.Usando = 0; m.TUsando = 0f; Cargar(m, b); } }
                    return;
                }
            }
            if (caido != null && m.Cargando == 0)
            {
                bool dormido = caido.Mov.Estado == Estado.Durmiendo; m.Aviso = (dormido ? "Despertar a " : "Revivir a ") + caido.Ficha.Nombre; m.AvisoId = -caido.Id;
                if (m.Ent.Tiene(Boton.Usar)) { m.Usando = -caido.Id; caido.Reviviendo += dt * 1.5f; m.TUsando = caido.Reviviendo; if (caido.Reviviendo >= (dormido ? Reglas.SegundosDespertar : Reglas.TiempoRevivir)) { if (dormido) Despertar(caido, m); else Revivir(caido, m, Reglas.VidaAlRevivir); m.Usando = 0; m.TUsando = 0f; } } else { m.Usando = 0; m.TUsando = 0f; }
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
            Entrada e = new Entrada { Mover = dir, Rumbo = dir.Largo2 > 0.01f ? Mate.Rumbo(dir) : n.Mov.Rumbo }; ParamMov p = ParamMov.Normal; p.Velocidad = Math.Max(0.01f, rapidez * n.Rapidez() / Reglas.Caminar); p.PilaInfinita = true; p.Resbala = n.Tiene("resbala"); p.Quieto = n.Tiene("aturdido") || n.Tiene("quieto");
            Movimiento.Paso(ref n.Mov, e, p, Mundo); n.SincPos();
        }
    }
}
