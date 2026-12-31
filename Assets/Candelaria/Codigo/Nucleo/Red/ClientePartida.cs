using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// La partida vista por un jugador. Interpola lo ajeno un poquito en el pasado y adelanta lo propio: el monito responde al tiro
    /// y, cuando la sala confirma, se corrige repitiendo las entradas pendientes. Usa el mismo Movimiento.Paso que la sala.
    /// </summary>
    public sealed class ClientePartida : IPartida
    {
        const float EsperaMax = 20f, ColchonMin = 0.045f, ColchonMax = 0.35f, Adivinar = 0.2f;    // segundos
        const float SaltoPropio = 3f;                                                              // metros: más que esto es teletransporte, no error
        const int Historia = 128, FotosMax = 40;

        readonly ITransporteCliente red; readonly string nombre, ficha; readonly long identidad; readonly bool mundoAjeno;
        readonly Escritor e = new Escritor(512); readonly Lector lector = new Lector(new byte[0]);
        bool saludo, bienvenido, conRun, cerrada; string error = ""; float callado, reloj; readonly List<MensajeCliente> pendientes = new List<MensajeCliente>();

        public bool Conectada { get { return bienvenido && conRun && !cerrada && error == ""; } }
        public string Error { get { return error; } }
        public int MiSlot { get; private set; }
        public bool SoyAnfitrion { get { foreach (JugadorRun j in Run.Jugadores) if (j.Slot == MiSlot) return j.Anfitrion; return false; } }
        public float PingMs { get; private set; }
        public EstadoRun Run { get; private set; }
        public EstadoPropio Yo { get; private set; }
        public IMundo Mundo { get; private set; }
        public Catalogo Fichas { get; private set; }
        /// <summary>Cuántos metros corrigió la última confirmación de la sala, y cuántas van. Para medir la predicción.</summary>
        public float UltimaCorreccion { get; private set; }
        public int Correcciones { get; private set; }
        /// <summary>Paquetes que hicieron saltar una excepción. Siempre debería ser 0.</summary>
        public int Fallas { get; private set; }
        /// <summary>Segundos en el pasado en que se dibuja lo ajeno, contra la última foto esperada.</summary>
        public float Colchon { get { return colchon; } }

        /// <param name="identidad">Número al azar guardado por el jugador: si se cae y vuelve con el mismo, recupera a su amigo. 0 = ninguno.</param>
        public ClientePartida(ITransporteCliente transporte, IMundo mundo, Catalogo fichas, string nombre = "", string ficha = "", long identidad = 0) : this(transporte, mundo, fichas, nombre, ficha, identidad, false) { }
        internal ClientePartida(ITransporteCliente t, IMundo mundo, Catalogo fichas, string nombre, string ficha, long identidad, bool mismoMundo)
        { red = t; Mundo = mundo; Fichas = fichas; this.nombre = nombre; this.ficha = ficha; this.identidad = identidad; mundoAjeno = mismoMundo; MiSlot = -1; Run = new EstadoRun(); Yo = new EstadoPropio(); }
        public static long NuevaIdentidad() { return BitConverter.ToInt64(Guid.NewGuid().ToByteArray(), 0) | 1L; }

        public void Actualizar(float dt, in Entrada entrada)
        {
            if (cerrada || error != "") return; dt = float.IsNaN(dt) ? 0f : Mate.Limitar(dt, 0f, 0.25f); reloj += dt; callado += dt;
            red.Actualizar(); if (!saludo && red.Conectado) Saludar();
            byte[] d; int largo; for (int n = 0; n < 2000 && red.Recibir(out d, out largo); n++) try { Atender(d, largo); } catch (Exception) { Fallas++; }      // un paquete malo no bota el juego
            if (nueva != null) { Llegada(nueva); nueva = null; }      // si llegan varias juntas, solo la última dice algo de la red: las otras estaban esperando
            if (error == "" && !string.IsNullOrEmpty(red.Error)) error = red.Error;
            if (error == "" && callado > EsperaMax) error = bienvenido ? "Se perdió la conexión con la sala" : "La sala no respondió"; if (error != "") return;
            Adelantar(dt, entrada); red.Actualizar(); Dibujar(dt);
        }
        public void Mensaje(string tipo, int a = 0, float n = 0f, string txt = "")
        {
            MensajeCliente m = new MensajeCliente { Tipo = tipo, A = a, N = n, Txt = txt }; if (cerrada || error != "") return;
            if (bienvenido) Mandar(m); else if (pendientes.Count < 16) pendientes.Add(m);
        }
        void Mandar(in MensajeCliente m) { e.Limpiar(); e.Byte((int)Msj.Orden); e.Texto(m.Tipo); e.I32(m.A); e.F32(m.N); e.Texto(m.Txt != null && m.Txt.Length > Protocolo.MaxTexto ? m.Txt.Substring(0, Protocolo.MaxTexto) : m.Txt); red.Enviar(e.Buffer, e.Largo, true); }
        public void Cerrar()
        {
            if (cerrada) return; cerrada = true; if (bienvenido && error == "") { e.Limpiar(); e.Byte((int)Msj.Adios); red.Enviar(e.Buffer, e.Largo, true); red.Actualizar(); } red.Cerrar();
        }
        void Saludar()
        {
            saludo = true; callado = 0f; e.Limpiar(); e.Byte((int)Msj.Saludo); e.U16(Protocolo.Magia); e.U16(Protocolo.Version); e.I32(Protocolo.Huella(Fichas, Mundo)); e.I32((int)identidad); e.I32((int)(identidad >> 32)); e.Texto(Protocolo.Limpio(nombre, 16)); e.Texto(ficha); red.Enviar(e.Buffer, e.Largo, true);
        }

        // ---------- lo que llega ----------
        void Atender(byte[] d, int largo)
        {
            if (largo < 1) return; Lector l = lector; l.Poner(d, 0, largo); Msj t = (Msj)l.Byte(); callado = 0f;
            switch (t)
            {
                case Msj.Bienvenida: MiSlot = l.Byte(); bienvenido = true; foreach (MensajeCliente m in pendientes) Mandar(m); pendientes.Clear(); break;
                case Msj.Rechazo: case Msj.Chao: error = l.Texto(); if (error == "") error = "La sala se cerró"; break;
                case Msj.Run: Protocolo.LeerRun(l, Run, mundoAjeno ? null : Mundo); conRun = true; break;
                case Msj.Propio: Protocolo.LeerPropio(l, Yo); break;
                case Msj.Eventos: int tick = l.I32(); while (l.Quedan > 0) { Evento v = Protocolo.LeerEvento(l, MiSlot); if (l.Error) break; eventos.Enqueue(new Pendiente { T = tick * Reglas.Dt, E = v }); } break;
                case Msj.Foto: LeerFoto(l); break;
            }
        }

        // ---------- eventos: en orden, y lo ajeno justo cuando se ve ----------
        struct Pendiente { public float T; public Evento E; }
        readonly Queue<Pendiente> eventos = new Queue<Pendiente>();
        public bool SacarEvento(out Evento v)
        {
            v = new Evento(); if (eventos.Count == 0) return false; Pendiente p = eventos.Peek(); Evento x = p.E; int yo = Yo.MonitoId; float falta = p.T - ahora;
            bool mio = x.Para >= 0 || yo != 0 && (x.A == yo || x.B == yo) || x.Tipo == TipoEvento.Fase || x.Tipo == TipoEvento.Chat;
            if (fotos.Count > 0 && !mio && falta < 2f) { if (falta > 0f) return false; if (falta > -0.25f && DeAlguien(x.Tipo) && x.A != 0 && Buscar(x.A) == null) return false; }     // el que habla todavía no aparece en pantalla
            v = eventos.Dequeue().E; return true;
        }
        static bool DeAlguien(TipoEvento t) { return t == TipoEvento.Decir || t == TipoEvento.Jefa || t == TipoEvento.Poder || t == TipoEvento.Flop; }

        // ---------- fotos y reloj ----------
        readonly List<Foto> fotos = new List<Foto>(FotosMax + 1); readonly Stack<Foto> libres = new Stack<Foto>(); Foto nueva; bool enHora; float desfase, desvioLlegada = 0.02f, colchon = 0.12f, cada = 0.066f, ahora;
        void LeerFoto(Lector l)
        {
            int tick = l.I32(), atras = l.Byte(); Foto antes = null; if (tick < 0) return;
            if (atras > 0) { foreach (Foto x in fotos) if (x.Tick == tick - atras) antes = x; if (antes == null) return; }
            int i = fotos.Count; while (i > 0 && fotos[i - 1].Tick >= tick) i--; if (i < fotos.Count && fotos[i].Tick == tick || i == 0 && fotos.Count >= FotosMax) return;
            Foto f = libres.Count > 0 ? libres.Pop() : new Foto(); f.Run = (byte)l.Byte(); f.Fase = (Fase)l.Byte(); f.Hora = l.F32(); f.TFase = l.F32(); int marca = l.U16(), guardada = l.U16();
            int id = l.U16(); ushort seq = (ushort)l.U16(); EstadoMov m = new EstadoMov(); ParamMov p = new ParamMov(); float vida = 0, bateria = 0, recarga = 0, caido = 0, progreso = 0, sueno = 0; bool enBrazos = false;
            if (id != 0) { Protocolo.Leer(l, out m, out p); vida = l.U16() / 10f; bateria = l.U16() / 10f; recarga = l.U16() / 10f; caido = l.U16() / 10f; sueno = l.U16() / 10f; progreso = l.Uno8(); enBrazos = l.Bool(); }
            if (!f.Leer(l, antes)) { libres.Push(f); return; }
            f.Tick = tick; bool ultima = i == fotos.Count; fotos.Insert(i, f); if (fotos.Count > FotosMax) { libres.Push(fotos[0]); fotos.RemoveAt(0); }
            if (!ultima) return; nueva = f;
            float ida = (ushort)((ushort)(int)(reloj * 1000f) - marca) - guardada; if (marca != 0 && ida >= 0f && ida < 5000f) PingMs = PingMs <= 0f ? ida : PingMs + (ida - PingMs) * 0.1f;
            Run.Hora = f.Hora; if (f.Fase == Run.Fase) Run.TFase = f.TFase;
            Yo.Vida = vida; Yo.Bateria = bateria; Yo.Recarga = recarga; Yo.TCaido = caido; Yo.Sueno = sueno; Yo.Progreso = progreso; Yo.Param = p; Yo.Curadera = p.Curadera; Yo.SeqConfirmada = seq;
            bool otro = Yo.MonitoId != id; Yo.MonitoId = id; pasivo = id == 0 || enBrazos || f.Fase != Fase.Run && f.Fase != Fase.Lobby || !SeMueve(m.Estado); Reconciliar(seq, m, otro);
        }
        /// <summary>Cuánto se adelanta o atrasa cada foto dice qué tan pareja está la red: de ahí sale el colchón.</summary>
        void Llegada(Foto f)
        {
            float muestra = f.Tiempo - reloj; int n = fotos.Count;
            if (!enHora || Math.Abs(muestra - desfase) > 1f) { enHora = true; desfase = muestra; ahora = f.Tiempo - colchon; return; }
            float dif = muestra - desfase, lejos = Math.Abs(dif);
            if (dif > 0.15f) desfase = muestra; else desfase += dif * (lejos > 0.15f ? 0.2f : 0.05f);            // llegar antes de lo esperado no es casualidad: el reloj venía atrasado
            desvioLlegada += (Math.Min(lejos, 0.15f) - desvioLlegada) * 0.05f; if (n > 1) cada += (Math.Min(0.2f, f.Tiempo - fotos[n - 2].Tiempo) - cada) * 0.05f;
        }

        // ---------- lo propio ----------
        readonly Entrada[] hist = new Entrada[Historia]; int histIni, histN; ushort seqSig = 1; float acumulado; Boton apretados; EstadoMov mov, movAntes; V3 desvio, ultimaPos; bool pasivo = true, estabaPasivo = true, salto;
        static bool SeMueve(Estado s) { return s != Estado.Muerto && s != Estado.Sentado && s != Estado.EnAuto && s != Estado.Cargado && s != Estado.Adentro && s != Estado.Durmiendo; }
        void Adelantar(float dt, in Entrada entrada)
        {
            apretados |= entrada.Botones; acumulado += dt; if (!bienvenido) { acumulado = 0f; return; }
            while (acumulado >= Reglas.Dt - 1e-5f)
            {
                acumulado -= Reglas.Dt; Entrada x = entrada; x.Botones |= apretados; apretados = Boton.Nada; x.Seq = seqSig++; x = Protocolo.Redondear(x);     // un clic entre dos ticks no se pierde
                if (histN == Historia) { histIni = (histIni + 1) % Historia; histN--; } hist[(histIni + histN++) % Historia] = x;
                movAntes = mov; if (!pasivo) Simular(ref mov, x); MandarEntradas();
            }
            Yo.Mov = mov;
        }
        void Simular(ref EstadoMov m, in Entrada x)
        {
            if (m.Estado == Estado.Flop && m.T >= 0f && m.EnSuelo) { m.Estado = Estado.DePie; m.T = 0f; }      // igual que la sala: se para solo
            if (m.Estado == Estado.Bailando && (x.Mover.Largo2 > 0.04f || (x.Botones & (Boton.Saltar | Boton.Golpe | Boton.Usar)) != 0 && m.T > 0.3f || m.T > 9f)) { m.Estado = Estado.DePie; m.T = 0f; }
            Movimiento.Paso(ref m, x, Yo.Param, Mundo);
        }
        void MandarEntradas()
        {
            int n = Math.Min(Protocolo.Redundancia, histN); e.Limpiar(); e.Byte((int)Msj.Entradas); e.I32(fotos.Count > 0 ? fotos[fotos.Count - 1].Tick : -1); e.U16((int)(reloj * 1000f)); e.U16((int)Math.Min(PingMs, 9999f)); e.Byte(n); e.U16(seqSig - 1);
            for (int i = histN - n; i < histN; i++) Protocolo.Escribir(e, hist[(histIni + i) % Historia]); red.Enviar(e.Buffer, e.Largo, false);
        }
        /// <summary>Parte del estado que confirmó la sala, repite lo que ella todavía no ve y esconde la diferencia de a poco.</summary>
        void Reconciliar(ushort seq, in EstadoMov m, bool otro)
        {
            while (histN > 0 && !Protocolo.Despues(hist[histIni].Seq, seq)) { histIni = (histIni + 1) % Historia; histN--; }
            V3 creia = mov.Pos; mov = m; if (!pasivo) for (int i = 0; i < histN; i++) Simular(ref mov, hist[(histIni + i) % Historia]);
            if (otro || pasivo || estabaPasivo) { movAntes = mov; if (otro) { desvio = new V3(0, 0, 0); salto = true; } return; }
            V3 d = creia - mov.Pos; movAntes.Pos = movAntes.Pos - d; float l = d.Largo; UltimaCorreccion = l; Correcciones++;      // el tick anterior se corre igual: el movimiento entre ticks sigue parejo
            desvio = desvio + d; if (l > SaltoPropio || desvio.Largo > SaltoPropio) { desvio = new V3(0, 0, 0); salto = true; }
        }

        // ---------- lo que se dibuja ----------
        sealed class Rastro { public readonly EntidadVista V = new EntidadVista(); public int Visto, Saltado = -1; }
        readonly Dictionary<int, Rastro> porId = new Dictionary<int, Rastro>(); readonly List<Rastro> rastros = new List<Rastro>(); readonly List<EntidadVista> lista = new List<EntidadVista>(); int cuadro, runVista = -1;
        public IList<EntidadVista> Entidades { get { return lista; } }
        public EntidadVista Buscar(int id) { Rastro r; return porId.TryGetValue(id, out r) ? r.V : null; }
        public EntidadVista Mia { get { return Yo.MonitoId != 0 ? Buscar(Yo.MonitoId) : null; } }

        void Dibujar(float dt)
        {
            int n = fotos.Count; if (n == 0) return; cuadro++;
            float quiere = Mate.Limitar(cada * 1.1f + desvioLlegada * 3.5f, ColchonMin, ColchonMax); colchon += (quiere - colchon) * Math.Min(1f, dt * (quiere > colchon ? 4f : 0.5f));
            float meta = reloj + desfase - colchon, falta = meta - ahora - dt; ahora = Math.Abs(falta) > 0.5f ? meta : ahora + dt + Mate.Limitar(falta * 3f, -0.15f, 0.6f) * dt;
            int k = n - 1; while (k > 0 && fotos[k].Tiempo > ahora) k--; Foto a = fotos[k], b = k + 1 < n ? fotos[k + 1] : a; if (b.Run != a.Run || b.Fase != a.Fase && (a.Fase == Fase.Lobby || b.Fase == Fase.Lobby)) b = a;
            if (b == a && k == n - 1 && k > 0 && fotos[k - 1].Run == a.Run) a = fotos[k - 1];                    // se acabaron las fotos: se adivina un poco para adelante
            if (a.Run != runVista) { runVista = a.Run; porId.Clear(); rastros.Clear(); lista.Clear(); }          // run nueva: los números se repiten
            float ancho = Math.Max(Reglas.Dt, b.Tiempo - a.Tiempo), t = a == b ? 0f : (ahora - a.Tiempo) / ancho; int i = 0, j = 0;
            while (i < a.N || j < b.N)
            {
                int x = i < a.N ? a.E[i].Id : int.MaxValue, y = j < b.N ? b.E[j].Id : int.MaxValue;
                if (x == y) Poner(a.E[i++], b.E[j++], b.Tick, t, ancho, dt); else if (x < y) { if (t < 1f) Poner(a.E[i], a.E[i], a.Tick, 0f, ancho, dt); i++; } else { Poner(b.E[j], b.E[j], b.Tick, 0f, ancho, dt); j++; }
            }
            Propio(dt);
            for (i = rastros.Count - 1; i >= 0; i--) if (rastros[i].Visto != cuadro) { porId.Remove(rastros[i].V.Id); int u = rastros.Count - 1; rastros[i] = rastros[u]; lista[i] = lista[u]; rastros.RemoveAt(u); lista.RemoveAt(u); }
        }
        void Poner(in EntidadRed a, in EntidadRed b, int tickB, float t, float ancho, float dt)
        {
            Rastro r; bool nueva = !porId.TryGetValue(a.Id, out r); if (nueva) { r = new Rastro(); r.V.Id = a.Id; porId[a.Id] = r; rastros.Add(r); lista.Add(r.V); }
            r.Visto = cuadro; EntidadVista v = r.V; v.Nueva = nueva; V3 pa = a.Pos, pb = b.Pos, d = pb - pa; V3 vel = d * (1f / ancho); bool atras = t < 0.5f;
            if (d.Largo > 2f + 30f * ancho) { v.Pos = atras ? pa : pb; vel = new V3(0, 0, 0); if (!atras && r.Saltado != tickB) { r.Saltado = tickB; v.Nueva = true; } }      // se teletransportó: no se desliza
            else if (t <= 1f) v.Pos = pa + d * Math.Max(0f, t); else { float s = Math.Min(Adivinar, (t - 1f) * ancho); v.Pos = new V3(pb.X + vel.X * s, pb.Y, pb.Z + vel.Z * s); if (t - 1f > Adivinar / ancho) vel = new V3(0, 0, 0); }
            v.Vel = v.Nueva ? vel : V3.Mezcla(v.Vel, vel, Math.Min(1f, dt * 12f)); v.Rumbo = Mate.MezclaAngulo(a.Angulo, b.Angulo, Mate.Uno(t));
            EntidadRed q = t < 1f ? a : b; Llenar(v, q, nueva ? -1f : dt); v.EsMia = false;
        }
        static void Llenar(EntidadVista v, in EntidadRed q, float dt)
        {
            if (dt < 0f || v.Pose != q.Pose) { v.Pose = q.Pose; v.TPose = 0f; } else v.TPose += dt;
            v.Clase = q.Clase; v.Modelo = q.Modelo; v.Marcas = (Marca)q.Marcas; v.Vida01 = q.Vida / 255f; v.Extra = q.Extra; v.Slot = q.Slot - 1;
        }
        /// <summary>El monito propio: posición adelantada en vez de interpolada, salvo cuando otro lo lleva (auto, brazos, sentado).</summary>
        void Propio(float dt)
        {
            if (Yo.MonitoId == 0) return; Foto u = fotos[fotos.Count - 1]; int k = u.Run == runVista ? u.Indice(Yo.MonitoId) : -1; if (k < 0) return; Rastro r;
            if (!porId.TryGetValue(Yo.MonitoId, out r) || r.Visto != cuadro) { Poner(u.E[k], u.E[k], u.Tick, 0f, 1f, dt); r = porId[Yo.MonitoId]; }
            EntidadVista v = r.V; v.EsMia = true; V3 p = v.Pos; Estado pose = v.Pose;
            if (!pasivo)
            {
                float t = Mate.Uno(acumulado / Reglas.Dt); p = V3.Dist(movAntes.Pos, mov.Pos) < 2f ? V3.Mezcla(movAntes.Pos, mov.Pos, t) : mov.Pos; v.Rumbo = Mate.MezclaAngulo(movAntes.Rumbo, mov.Rumbo, t); v.Vel = mov.Vel; pose = mov.Estado;
                v.Marcas = (Marca)u.E[k].Marcas; v.Vida01 = u.E[k].Vida / 255f; v.Extra = u.E[k].Extra;
            }
            if (pasivo != estabaPasivo && !v.Nueva) { V3 d = ultimaPos - p; desvio = d.Largo < SaltoPropio ? d : new V3(0, 0, 0); } estabaPasivo = pasivo;      // cambia de modo sin pegar un salto
            if (pose != posePropia) { posePropia = pose; tPose = 0f; } else tPose += dt; v.Pose = pose; v.TPose = tPose;
            desvio = desvio * (float)Math.Exp(-11f * dt); if (salto) { v.Nueva = true; salto = false; } ultimaPos = p + desvio; v.Pos = ultimaPos;
        }
        Estado posePropia; float tPose;
    }
}
