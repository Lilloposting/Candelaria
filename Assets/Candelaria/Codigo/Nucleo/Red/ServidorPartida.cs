using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Une la Sala con quienes juegan. Corre solo en el anfitrión: hace avanzar la sala a paso fijo, le entrega las entradas de cada uno
    /// y le manda a cada cual solo lo que le toca. Desconfía de todo lo que llega: tamaño, frecuencia y contenido.
    /// </summary>
    public sealed class ServidorPartida
    {
        const float Silencio = 20f, EsperaSaludo = 20f, Suelta = 0.7f;      // segundos: darlo por perdido (cargar el pueblo puede tardar), saludar, y dejar de caminar solo
        const float MensajesPorSeg = 90f, OrdenesPorSeg = 12f;    // lo normal son 30 y casi 0
        const int FotosGuardadas = 32, MaxEventosPorTick = 64;
        const float Holgura = 10f;                                // metros extra antes de dejar de mandar algo que ya se veía

        sealed class Conexion
        {
            public int Id, Slot = -1, Ack = -1, Marca, ColaMin = 99, ColaT, EventosTick, TickPing = -999; public long Identidad; public float Malos, Callado, Edad, TMarca, Cupo = 60f, CupoOrden = 20f, Echar = -1f; public bool Partio, Local;
            public ushort UltimaSeq; public readonly Album Fotos = new Album(FotosGuardadas); public Foto Ultima;
            public Escritor Propio = new Escritor(256), PropioAntes = new Escritor(256); public readonly Escritor Eventos = new Escritor(1500);
        }
        sealed class Recuerdo { public int MonitoId, Numero; public string Ficha; }

        public readonly Sala Sala; readonly ITransporteServidor red;
        /// <summary>Código para compartir; llega a todos en EstadoRun.</summary>
        public string Codigo = "";
        /// <summary>Por qué se cortó la sala online; "" si anda bien. La partida del anfitrión sigue igual.</summary>
        public string Problema { get; private set; } = "";
        /// <summary>Conexión del anfitrión en la misma máquina: recibe fotos en cada tick. -1 = ninguna.</summary>
        public int ConexionLocal = -1;
        /// <summary>El de la sala: si se pone, una falla de un módulo se avisa aquí y la partida sigue; si no, la excepción sale normal.</summary>
        public Action<Exception> AlFallar { get { return Sala.AlFallar; } set { Sala.AlFallar = value; } }
        /// <summary>Jugadores conectados (sin contar bots).</summary>
        public int Conectados { get { int n = 0; foreach (Conexion c in conexiones) if (c.Slot >= 0) n++; return n; } }

        readonly List<Conexion> conexiones = new List<Conexion>(); readonly Dictionary<long, Recuerdo> recuerdos = new Dictionary<long, Recuerdo>();
        readonly Escritor e = new Escritor(4096); Escritor run = new Escritor(1024), runAntes = new Escritor(1024); readonly Lector lector = new Lector(new byte[0]);
        readonly byte[] rejas; EntidadRed[] todas = new EntidadRed[128]; int nTodas;
        float acumulado; int leidos; bool cerrado; readonly int huella;

        public ServidorPartida(Sala sala, ITransporteServidor transporte)
        {
            Sala = sala; red = transporte; rejas = new byte[sala.Mundo.Casas.Count]; huella = Protocolo.Huella(sala.Fichas, sala.Mundo);
        }

        /// <summary>Una vez por cuadro con el dt real. La sala avanza siempre de a Reglas.Dt, sean como sean los cuadros.</summary>
        public void Actualizar(float dt)
        {
            if (cerrado) return; red.Actualizar(); int id, largo; AvisoRed aviso; byte[] datos;
            for (int n = 0; n < 4000 && red.Recibir(out id, out aviso, out datos, out largo); n++)
            {
                Conexion c = Buscar(id);
                if (aviso == AvisoRed.Conecto) { if (c != null) Soltar(c); if (conexiones.Count < 32) conexiones.Add(new Conexion { Id = id, Local = id == ConexionLocal }); else red.Echar(id); }
                else if (c == null) continue;
                else if (aviso == AvisoRed.Desconecto) Soltar(c);
                else try { Atender(c, datos, largo); } catch (Exception x) { c.Malos += 10; if (AlFallar != null) AlFallar(x); }
            }
            if (Problema == "" && !string.IsNullOrEmpty(red.Error)) { Problema = red.Error; Codigo = ""; Sala.Toast(Sala.Anfitrion(), "Se cortó la sala online: tus invitados se cayeron. Puedes seguir, o crear otra desde el menú", 2); }
            dt = float.IsNaN(dt) ? 0f : Mate.Limitar(dt, 0f, 0.25f); Vigilar(dt);
            acumulado += dt; while (acumulado >= Reglas.Dt - 1e-5f) { acumulado -= Reglas.Dt; Paso(); }
            red.Actualizar();                                      // para que lo recién escrito salga en este mismo cuadro
        }
        /// <summary>Se despide de todos y cierra el transporte.</summary>
        public void Cerrar(string motivo = "El anfitrión cerró la sala")
        {
            if (cerrado) return; cerrado = true; e.Limpiar(); e.Byte((int)Msj.Chao); e.Texto(motivo); foreach (Conexion c in conexiones) Enviar(c, e, true); red.Actualizar(); red.Cerrar(); conexiones.Clear();
        }
        Conexion Buscar(int id) { foreach (Conexion c in conexiones) if (c.Id == id) return c; return null; }
        void Enviar(Conexion c, Escritor x, bool fiable) { red.Enviar(c.Id, x.Buffer, x.Largo, fiable); }

        // ---------- lo que llega ----------
        void Vigilar(float dt)
        {
            for (int i = conexiones.Count - 1; i >= 0; i--)
            {
                Conexion c = conexiones[i]; c.Callado += dt; c.Edad += dt; c.TMarca += dt; if (c.Local) { c.Malos = 0f; c.Cupo = 120f; c.CupoOrden = 1000f; continue; }      // el dueño de casa no se echa a sí mismo
                c.Malos = Math.Max(0f, c.Malos - 4f * dt); c.Cupo = Math.Min(120f, c.Cupo + MensajesPorSeg * dt); c.CupoOrden = Math.Min(20f, c.CupoOrden + OrdenesPorSeg * dt);
                if (c.Echar >= 0f && (c.Echar -= dt) < 0f || c.Callado > Silencio || c.Slot < 0 && c.Edad > EsperaSaludo || c.Malos > 200f) { red.Echar(c.Id); Soltar(c); }
            }
        }
        void Atender(Conexion c, byte[] d, int largo)
        {
            if (c.Echar >= 0f) return; if (largo < 1 || largo > Protocolo.MaxDelCliente) { c.Malos += 20; return; }
            if (c.Cupo < 1f) { c.Malos += 0.25f; return; } c.Cupo -= 1f; c.Callado = 0f;
            Lector l = lector; l.Poner(d, 0, largo); Msj t = (Msj)l.Byte();
            if (c.Slot < 0) { if (t == Msj.Saludo) Saludar(c, l); else c.Malos++; return; }
            switch (t)
            {
                case Msj.Entradas: LeerEntradas(c, l); break;
                case Msj.Orden:
                    MensajeCliente m = new MensajeCliente { Tipo = l.Texto(), A = l.I32(), N = l.F32(), Txt = Protocolo.Limpio(l.Texto(), Protocolo.MaxTexto) };
                    if (l.Error || m.Tipo.Length > 24 || c.CupoOrden < 1f) { c.Malos += 2; break; } c.CupoOrden -= 1f; try { Sala.Mensaje(c.Slot, m); } catch (Exception x) when (AlFallar != null) { AlFallar(x); } break;      // la falla es de la sala, no de quien lo mandó
                case Msj.Adios: Soltar(c); red.Echar(c.Id); break;
                case Msj.Saludo: break;
                default: c.Malos += 2; break;
            }
        }
        void Saludar(Conexion c, Lector l)
        {
            int magia = l.U16(), version = l.U16(); if (l.Error || magia != Protocolo.Magia) { c.Malos += 50; return; }
            if (version != Protocolo.Version) { Rechazar(c, "Tienes otra versión del juego. Pónganse todos la misma."); return; }
            int h = l.I32(); long ident = (uint)l.I32(); ident |= (long)l.I32() << 32; string nombre = Protocolo.Limpio(l.Texto(), 16), ficha = l.Texto(); if (l.Error) { c.Malos += 50; return; }
            if (h != huella) { Rechazar(c, "Tu juego trae otros personajes u otro mapa. Pónganse todos la misma versión."); return; }
            if (ident != 0) for (int i = conexiones.Count - 1; i >= 0; i--) if (conexiones[i] != c && conexiones[i].Identidad == ident) { Conexion vieja = conexiones[i]; red.Echar(vieja.Id); Soltar(vieja); }     // volvió antes de que se cayera la anterior
            Recuerdo r = null; if (ident != 0) recuerdos.TryGetValue(ident, out r); bool enMarcha = Sala.Fase == Fase.Run || Sala.Fase == Fase.Intro;
            int slot = Sala.Entrar(nombre, false, true); if (slot < 0) { Rechazar(c, "La sala está llena."); return; } c.Slot = slot; c.Identidad = ident; Asiento a = Sala.Asientos[slot];
            // el que se cayó y vuelve recupera a su amigo; si su noche ya había terminado, sigue de fantasma
            Monito suyo = enMarcha && r != null && r.Numero == Sala.Run.Numero ? Sala.Buscar(r.MonitoId) as Monito : null; if (suyo != null) a.MonitoId = suyo.Id;
            if (enMarcha) { if (!Sala.VolverDeFantasma(a, suyo) && !Sala.TomarNpc(a) && Sala.Fase == Fase.Run) Sala.EntrarDeFantasma(a); } else { string quiere = r != null ? r.Ficha : ficha; if (Sala.Fichas.Jugable(quiere) != null) Sala.Mensaje(slot, new MensajeCliente { Tipo = "elegir", Txt = quiere }); }
            e.Limpiar(); e.Byte((int)Msj.Bienvenida); e.Byte(slot); Enviar(c, e, true);
            ArmarRun(); Enviar(c, run, true); Repetir(c);
        }
        void Rechazar(Conexion c, string motivo) { e.Limpiar(); e.Byte((int)Msj.Rechazo); e.Texto(motivo); Enviar(c, e, true); c.Echar = 1.5f; }
        void Soltar(Conexion c)
        {
            conexiones.Remove(c); if (c.Slot < 0) return; Asiento a = Sala.Asientos[c.Slot]; Monito m = Sala.CuerpoDe(c.Slot);
            if (c.Identidad != 0 && a != null) { if (recuerdos.Count > 64) recuerdos.Clear(); recuerdos[c.Identidad] = new Recuerdo { Ficha = a.Ficha, MonitoId = m != null ? m.Id : 0, Numero = Sala.Run.Numero }; }
            Sala.Salir(c.Slot); c.Slot = -1;
        }
        void LeerEntradas(Conexion c, Lector l)
        {
            int ack = l.I32(), marca = l.U16(), ping = l.U16(), n = l.Byte(); ushort ultima = (ushort)l.U16(); if (l.Error || n < 1 || n > Protocolo.Redundancia) { c.Malos += 2; return; }
            if (ack > c.Ack && ack <= Sala.Tick) c.Ack = ack; if (Protocolo.Despues((ushort)marca, (ushort)c.Marca) || !c.Partio) { c.Marca = marca; c.TMarca = 0f; }
            if (Math.Abs(ping - Sala.Asientos[c.Slot].Ping) >= 25 && Sala.Tick - c.TickPing > 60)      // va en EstadoRun: cada cambio lo reenvía entero a todos
            { c.TickPing = Sala.Tick; Sala.Asientos[c.Slot].Ping = Math.Min(999, ping / 10 * 10); }
            for (int i = n - 1; i >= 0; i--)                       // van de la más vieja a la más nueva
            {
                Entrada x = Protocolo.LeerEntrada(l, (ushort)(ultima - i)); if (l.Error) { c.Malos += 2; return; }
                if (c.Partio && !Protocolo.Despues(x.Seq, c.UltimaSeq)) continue; c.Partio = true; c.UltimaSeq = x.Seq; Sala.Entrada(c.Slot, x);
            }
        }

        // ---------- un tick ----------
        void Paso()
        {
            if (Sala.Eventos.Count > leidos) { MandarRun(); Repartir(); }     // lo que salió entre ticks (chat, empezar): la sala lo borra al avanzar
            foreach (Conexion c in conexiones) if (c.Slot >= 0) CuidarEntradas(c);
            try { Sala.Avanzar(); } catch (Exception x) when (AlFallar != null) { AlFallar(x); }
            leidos = 0; MandarRun(); Repartir(); bool juntas = false;
            foreach (Conexion c in conexiones)
            {
                if (c.Slot < 0) continue; Monito m = Sala.MonitoDe(c.Slot); MandarPropio(c, m); if (!c.Local && (Sala.Tick + c.Slot) % Reglas.TicksPorFoto != 0) continue;
                if (!juntas) { Juntar(); juntas = true; } MandarFoto(c, m);
            }
        }
        /// <summary>
        /// La sala repite la última entrada mientras no llega otra: si el silencio se alarga, se le sueltan los botones para que no siga corriendo solo.
        /// Y si la cola lleva 2 s sin vaciarse nunca, le sobra espera: se salta una para que responda antes.
        /// </summary>
        void CuidarEntradas(Conexion c)
        {
            Asiento a = Sala.Asientos[c.Slot]; Queue<Entrada> q = a.Entradas; if (c.Callado > Suelta && q.Count == 0) { a.Ultima.Mover = new V2(0, 0); a.Ultima.Botones = Boton.Nada; }
            c.ColaMin = Math.Min(c.ColaMin, q.Count); if (++c.ColaT < 60) return;
            if (c.ColaMin >= 3 && q.Peek().Botones == a.Ultima.Botones) q.Dequeue(); c.ColaMin = 99; c.ColaT = 0;
        }
        void ArmarRun() { run.Limpiar(); run.Byte((int)Msj.Run); Protocolo.EscribirRun(run, Sala, Codigo, rejas); }
        void MandarRun()
        {
            ArmarRun(); if (Protocolo.Iguales(run, runAntes)) return;
            foreach (Conexion c in conexiones) if (c.Slot >= 0) Enviar(c, run, true); Escritor t = run; run = runAntes; runAntes = t;
        }
        void MandarPropio(Conexion c, Monito m)
        {
            c.Propio.Limpiar(); c.Propio.Byte((int)Msj.Propio); Protocolo.EscribirPropio(c.Propio, m); if (Protocolo.Iguales(c.Propio, c.PropioAntes)) return;
            Enviar(c, c.Propio, true); Escritor t = c.Propio; c.Propio = c.PropioAntes; c.PropioAntes = t;
        }

        // ---------- eventos ----------
        void Repartir()
        {
            List<Evento> l = Sala.Eventos;
            for (; leidos < l.Count; leidos++)
            {
                Evento v = l[leidos];
                if (v.Tipo == TipoEvento.Reja && v.A >= 0 && v.A < rejas.Length) rejas[v.A] = (byte)Mate.Limitar((int)v.N, 0, 2);
                if (v.Tipo == TipoEvento.Fase && (int)v.N <= (int)Fase.Intro) Array.Clear(rejas, 0, rejas.Length); Recordar(v);
                foreach (Conexion c in conexiones)
                {
                    if (c.Slot < 0 || !LeToca(v, c.Slot)) continue; if (c.EventosTick >= MaxEventosPorTick && (v.Tipo == TipoEvento.Sonido || v.Tipo == TipoEvento.Efecto)) continue;
                    if (c.Eventos.Largo == 0) { c.Eventos.Byte((int)Msj.Eventos); c.Eventos.I32(Sala.Tick); } Protocolo.Escribir(c.Eventos, v); c.EventosTick++; if (c.Eventos.Largo > 1100) MandarEventos(c);
                }
            }
            foreach (Conexion c in conexiones) { MandarEventos(c); c.EventosTick = 0; }
        }
        struct Vigente { public Evento E; public int Hasta; }
        readonly List<Vigente> vigentes = new List<Vigente>();
        /// <summary>Lo que sigue pasando aunque su evento ya haya salido (la jefa suelta, los puntos del mapa, la votación): se le repite al que entra tarde.</summary>
        void Recordar(in Evento v)
        {
            if (v.Tipo == TipoEvento.Fase) { if ((int)v.N == (int)Fase.Lobby || (int)v.N == (int)Fase.Final) vigentes.Clear(); return; } if (v.Para >= 0 || v.Tipo != TipoEvento.Jefa && v.Tipo != TipoEvento.Votos && (v.Tipo != TipoEvento.Punto || v.B > 1)) return;
            for (int i = vigentes.Count - 1; i >= 0; i--) if (vigentes[i].E.Tipo == v.Tipo && (v.Tipo != TipoEvento.Punto || vigentes[i].E.A == v.A)) vigentes.RemoveAt(i);
            if (v.Tipo == TipoEvento.Punto ? v.B == 1 : v.N > 0f) vigentes.Add(new Vigente { E = v, Hasta = v.Tipo == TipoEvento.Jefa ? int.MaxValue : Sala.Tick + (int)(v.N * Reglas.Hz) });
        }
        void Repetir(Conexion c)
        {
            if (vigentes.Count == 0) return; e.Limpiar(); e.Byte((int)Msj.Eventos); e.I32(Sala.Tick); int van = 0;
            foreach (Vigente x in vigentes) { if (x.Hasta <= Sala.Tick) continue; Evento v = x.E; if (v.Tipo != TipoEvento.Jefa) v.N = (x.Hasta - Sala.Tick) * Reglas.Dt; Protocolo.Escribir(e, v); van++; } if (van > 0) Enviar(c, e, true);
        }
        void MandarEventos(Conexion c) { if (c.Eventos.Largo == 0) return; Enviar(c, c.Eventos, true); c.Eventos.Limpiar(); }
        bool LeToca(in Evento v, int slot)
        {
            if (v.Para >= 0) return v.Para == slot; if (v.Radio <= 0f) return true;
            Monito m = Sala.MonitoDe(slot); if (m != null && (v.A == m.Id || v.B == m.Id)) return true;
            V3 p = v.Pos; if (p.X == 0f && p.Y == 0f && p.Z == 0f) { Entidad x = Sala.Buscar(v.A); if (x == null) return true; p = x.Pos; }     // evento sin lugar: el de su entidad
            V3 centro; return !Centro(slot, m, out centro) || V3.Dist(p, centro) <= v.Radio;
        }
        /// <summary>Desde dónde mira: su monito o su fantasma; si no tiene, el amigo despierto más cercano.</summary>
        bool Centro(int slot, Monito m, out V3 p)
        {
            p = m != null ? m.Pos : new V3(0, 0, 0); if (m != null && (m.Fantasma || m.Vivo && !m.Llego)) return true; Monito mejor = null; float md = 1e9f;
            foreach (Monito o in Sala.Monitos) if (o.Vivo && !o.Llego) { float d = V3.Dist(o.Pos, p); if (d < md) { md = d; mejor = o; } }
            if (mejor != null) p = mejor.Pos; return m != null || mejor != null;
        }

        // ---------- fotos ----------
        void Juntar()
        {
            nTodas = 0; foreach (Monito x in Sala.Monitos) Sumar(x); foreach (Npc x in Sala.Npcs) Sumar(x); foreach (Objeto x in Sala.Objetos) Sumar(x); foreach (Auto x in Sala.Autos) Sumar(x);
            Array.Sort(todas, 0, nTodas, PorId.Yo);
        }
        void Sumar(Entidad x) { if (x.Borrar) return; if (nTodas == todas.Length) Array.Resize(ref todas, nTodas * 2); todas[nTodas++] = new EntidadRed(x); }
        void MandarFoto(Conexion c, Monito m)
        {
            Foto antes = c.Ultima, f = c.Fotos.Nueva(), b = c.Fotos.De(c.Ack); V3 centro; bool hay = Centro(c.Slot, m, out centro);
            for (float r = hay ? Reglas.RangoRelevante : 1e6f; ; r *= 0.75f)       // si no caben, solo lo más cercano
            {
                f.N = 0; float cerca = r * r, lejos = (r + Holgura) * (r + Holgura);
                for (int i = 0; i < nTodas && f.N < Foto.Max; i++)
                {
                    float dx = todas[i].X * EntidadRed.Paso - centro.X, dz = todas[i].Z * EntidadRed.Paso - centro.Z, d = dx * dx + dz * dz;
                    if (todas[i].Clase == Clase.Monito || d <= cerca || d <= lejos && antes != null && antes.Indice(todas[i].Id) >= 0) f.Agregar(todas[i]);
                }
                if (f.N < Foto.Max || r < 5f) break;
            }
            f.Tick = Sala.Tick; f.Run = (byte)Sala.Run.Numero; f.Fase = Sala.Fase; c.Ultima = f; bool completa = b == null || f.Tick - b.Tick > 255;
            e.Limpiar(); e.Byte((int)Msj.Foto); e.I32(f.Tick); e.Byte(completa ? 0 : f.Tick - b.Tick); e.Byte(f.Run); e.Byte((int)f.Fase); e.F32(Sala.Run.Hora); e.F32(Sala.TFase); e.U16(c.Marca); e.U16((int)Mate.Limitar(c.TMarca * 1000f, 0f, 65535f));
            Asiento a = Sala.Asientos[c.Slot]; e.U16(m != null ? m.Id : 0); e.U16(a.UltimaSeq); if (m != null) EscribirCuerpo(m);
            f.Escribir(e, completa ? null : b); Enviar(c, e, false);
        }
        void EscribirCuerpo(Monito m)
        {
            Protocolo.Escribir(e, m.Mov, Sala.Param(m)); Decimo(m.Vida); Decimo(m.Bateria); Decimo(m.Recarga); Decimo(m.TCaido); Decimo(m.Sueno);
            float p = 0f; if (m.Mov.Estado == Estado.Caido) p = m.Reviviendo / Reglas.TiempoRevivir; else if (m.Mov.Estado == Estado.Durmiendo) p = m.Reviviendo / Reglas.SegundosDespertar; else if (m.Usando < 0) p = m.TUsando / Demora(m, Sala.Buscar(-m.Usando) as Monito); else if (m.Usando > 0) foreach (Interactuable i in Sala.Interactuables) if (i.Id == m.Usando) { p = m.TUsando / Math.Max(0.1f, i.Segundos); break; }
            e.Uno8(p); e.Bool(m.CargadoPor != 0);
        }
        /// <summary>Cuanto hay que mantener apretado con ese amigo: cargarlo, despertarlo o revivirlo.</summary>
        static float Demora(Monito m, Monito a) { return a == null || a.Llego || m.Ent.Tiene(Boton.Agachar) ? Reglas.CargarSegundos : a.Mov.Estado == Estado.Durmiendo ? Reglas.SegundosDespertar : Reglas.TiempoRevivir; }
        void Decimo(float v) { e.U16((int)Mate.Limitar(v * 10f + 0.5f, 0f, 65535f)); }
    }
}
