using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>Una sala con varios clientes sobre una red simulada. Cada máquina va a su propio ritmo de cuadros.</summary>
    sealed class Banco
    {
        public readonly TransporteMemoria Red; public readonly Sala Sala; public readonly ServidorPartida Servidor; public readonly IMundo Mundo = new MundoPlano(); public readonly Catalogo Fichas = Armar.Fichas();
        public readonly List<Jugador> Js = new List<Jugador>(); public float T; readonly Azar az = new Azar(99);
        public sealed class Jugador { public ClientePartida P; public int Con; public float Cuadro, Falta; public Func<Jugador, Entrada> Juega; public readonly List<Evento> Ev = new List<Evento>(); public readonly List<float> Corr = new List<float>(); public int Vistas; public Azar Az; public Entrada Ultima; public float THasta; }
        public Banco(float latencia = 0f, float variacion = 0f, float perdida = 0f, float duplicados = 0f, float desorden = 0f, params Modulo[] mods)
        {
            Red = new TransporteMemoria(5) { Latencia = latencia, Variacion = variacion, Perdida = perdida, Duplicados = duplicados, Desorden = desorden }; Sala = new Sala(Mundo, Fichas, 7); foreach (Modulo m in mods) Sala.Con(m); Servidor = new ServidorPartida(Sala, Red);
        }
        public Jugador Entra(string nombre, long identidad = 0, float fps = 60f, string ficha = "")
        {
            int con; ITransporteCliente t = Red.NuevoCliente(out con); Jugador j = new Jugador { Con = con, Cuadro = 1f / fps, Az = new Azar(con * 31), P = new ClientePartida(t, new MundoPlano(), Fichas, nombre, ficha, identidad) }; Js.Add(j); return j;
        }
        public void Correr(float segundos, Action cadaPaso = null)
        {
            const float paso = 0.004f; int n = (int)Math.Round(segundos / paso); float servidor = 0f;
            for (int i = 0; i < n; i++)
            {
                T += paso; Red.Avanzar(paso); servidor += paso; if (servidor >= 0.016f) { Servidor.Actualizar(servidor); servidor = 0f; if (cadaPaso != null) cadaPaso(); }
                foreach (Jugador j in Js)
                {
                    j.Falta -= paso; if (j.Falta > 0f) continue; float dt = j.Cuadro * j.Az.Entre(0.8f, 1.2f); j.Falta += dt;
                    j.P.Actualizar(dt, j.Juega != null ? j.Juega(j) : new Entrada()); if (j.P.Correcciones != j.Vistas) { j.Vistas = j.P.Correcciones; j.Corr.Add(j.P.UltimaCorreccion); }
                    Evento e; while (j.P.SacarEvento(out e)) j.Ev.Add(e); Ver.Si(j.P.Fallas == 0, "ningún paquete hace saltar al cliente");
                }
            }
        }
        /// <summary>Entran, parte la run y pasa la intro.</summary>
        public void Partir(int jugadores)
        {
            for (int i = 0; i < jugadores; i++) Entra("J" + i, 1000 + i, 30f + i * 12f); Correr(1.5f); foreach (Jugador j in Js) Ver.Si(j.P.Conectada, "conectado: " + j.P.Error); foreach (Jugador j in Js) if (j.P.SoyAnfitrion) j.P.Mensaje("empezar", 21); Correr(Sala.DuracionIntro + 1f); Ver.Si(Sala.Fase == Fase.Run, "partió la run");
        }
        public void Inmortales() { foreach (Monito m in Sala.Monitos) { m.SinDano = 1f; m.Curadera = Math.Min(m.Curadera, 50f); } }
        /// <summary>Camina, corre, salta y cambia de rumbo como una persona.</summary>
        public static Entrada Pasea(Jugador j)
        {
            j.THasta -= j.Cuadro; if (j.THasta <= 0f) { j.THasta = j.Az.Entre(0.3f, 1.6f); float r = j.Az.Entre(0f, Mate.DosPI); j.Ultima = new Entrada { Mover = j.Az.Prob(0.15f) ? new V2(0, 0) : Mate.Dir(r), Rumbo = r, Botones = (j.Az.Prob(0.5f) ? Boton.Correr : Boton.Nada) | (j.Az.Prob(0.15f) ? Boton.Saltar : Boton.Nada) }; } return j.Ultima;
        }
        public static float P95(List<float> l) { List<float> c = new List<float>(l); c.Sort(); return c.Count == 0 ? 0f : c[(int)(c.Count * 0.95f)]; }
    }

    /// <summary>Hace caminar a cada npc una vez por tick.</summary>
    sealed class Andan : Modulo { public Func<Npc, V2> Hacia; public float Rapidez = 3f; public override void Tick(float dt) { if (Hacia != null) foreach (Npc n in S.Npcs) S.MoverNpc(n, Hacia(n), Rapidez); } }

    static class PruebaRed
    {
        [Prueba] static void EntradaViajaIgual()
        {
            Azar a = new Azar(2); Escritor e = new Escritor(); for (int i = 0; i < 3000; i++)
            {
                Entrada x = Protocolo.Redondear(new Entrada { Seq = 9, Mover = Mate.Dir(a.Entre(-9f, 9f)) * a.Entre(0f, 1.6f), Rumbo = a.Entre(-20f, 20f), Botones = (Boton)a.Entre(0, 65536), Casilla = (byte)a.Entre(0, 9) }); e.Limpiar(); Protocolo.Escribir(e, x);
                Lector l = new Lector(e.Copia()); Entrada y = Protocolo.LeerEntrada(l, 9); Ver.Si(x.Mover.Equals(y.Mover) && x.Rumbo == y.Rumbo && x.Botones == y.Botones && x.Casilla == y.Casilla && l.Quedan == 0, "lo que predice el cliente es lo que lee la sala");
            }
        }
        [Prueba] static void EventoYEnteros()
        {
            Escritor e = new Escritor(); int[] v = { 0, 1, -1, 63, 64, -64, 300, 65535, int.MaxValue, int.MinValue }; foreach (int x in v) Protocolo.Var(e, x);
            Evento ev = new Evento { Tipo = TipoEvento.Mini, A = 700, B = -123456789, N = 0.5f, Pos = new V3(1, 2, -3), Txt = "reja|ñ", Para = 3, Radio = 40 }; Protocolo.Escribir(e, ev); Lector l = new Lector(e.Copia()); foreach (int x in v) Ver.Si(Protocolo.LeerVar(l) == x, "entero " + x);
            Evento r = Protocolo.LeerEvento(l, 3); Ver.Si(r.Tipo == ev.Tipo && r.A == ev.A && r.B == ev.B && r.N == ev.N && r.Txt == ev.Txt && r.Para == 3 && r.Radio == 40f && V3.Dist(r.Pos, ev.Pos) < 0.03f && l.Quedan == 0 && !l.Error, "evento");
        }
        [Prueba] static void FotoPorDiferencia()
        {
            Azar a = new Azar(4); Foto antes = null, leida = null; Escritor e = new Escritor(); int total = 0;
            for (int k = 0; k < 60; k++)
            {
                Foto f = new Foto { Tick = k }; for (int id = 1; id < 120; id++) if (a.Prob(antes != null && antes.Indice(id) >= 0 ? 0.97f : 0.2f))
                    { int i = antes != null ? antes.Indice(id) : -1; EntidadRed x = i >= 0 ? antes.E[i] : new EntidadRed { Id = (ushort)id, Modelo = (ushort)a.Entre(0, 60), Slot = (byte)a.Entre(0, 3) }; if (a.Prob(0.4f)) { x.X += (short)a.Entre(-20, 20); x.Y = (short)a.Entre(-5, 5); x.Rumbo++; } if (a.Prob(0.05f)) { x.Marcas ^= 32768; x.Vida--; x.Cuerpo ^= 3; x.Extra++; } f.Agregar(x); }
                e.Limpiar(); f.Escribir(e, antes); total += e.Largo; Foto r = new Foto(); Ver.Si(r.Leer(new Lector(e.Copia()), leida) && r.N == f.N, "se lee"); for (int i = 0; i < f.N; i++) Ver.Si(f.E[i].Equals(r.E[i]), "idéntica " + k + "/" + i); antes = f; leida = r;
            }
            Ver.Si(total / 60 < 900, "liviana: " + total / 60 + " bytes por foto");
        }
        [Prueba] static void SolitarioRespondeAlTiro()
        {
            Sala s = new Sala(new MundoPlano(), Armar.Fichas(), 3); PartidaLocal p = new PartidaLocal(s, "Yo", "abdo"); Ver.Si(p.Conectada && p.MiSlot == 0 && p.SoyAnfitrion && p.Run.Jugadores.Count == 1 && p.Run.Jugadores[0].Ficha == "abdo", "parte listo");
            p.Mensaje("empezar", 5); Entrada e = new Entrada(); Evento ev; int fases = 0; for (int i = 0; i < 60 * 10; i++) { p.Actualizar(1f / 60f, e); while (p.SacarEvento(out ev)) if (ev.Tipo == TipoEvento.Fase) fases++; } Ver.Si(p.Run.Fase == Fase.Run && fases == 2 && p.Mia != null && p.Mia.EsMia, "llega a la calle " + p.Run.Fase + fases);
            Monito m = s.MonitoDe(0); m.Curadera = 0; float x0 = p.Mia.Pos.X; e.Mover = new V2(1, 0); for (int i = 0; i < 4; i++) p.Actualizar(1f / 60f, e); Ver.Si(p.Mia.Pos.X > x0, "se mueve en 4 cuadros");
            float peor = 0f, antes = p.Mia.Pos.X; for (int i = 0; i < 40; i++) p.Actualizar(1f / 144f, e); for (int i = 0; i < 400; i++) { antes = p.Mia.Pos.X; p.Actualizar(1f / 144f, e); peor = Math.Max(peor, Math.Abs(p.Mia.Pos.X - antes - m.Vel.X / 144f)); } Ver.Si(peor < 0.004f, "a 144 cuadros avanza parejo, sin escalones: " + peor); Ver.Cerca(p.Mia.Pos.X, m.Pos.X, 0.3f, "calza con la sala");
            p.Pausa = true; int t = s.Tick; p.Actualizar(0.1f, e); Ver.Si(s.Tick == t, "pausa"); p.Cerrar();
        }
        [Prueba] static void PasoFijoConCuadrosIrregulares()
        {
            Banco b = new Banco(); Azar a = new Azar(8); float t = 0f; while (t < 20f) { float dt = a.Prob(0.1f) ? a.Entre(0.1f, 0.24f) : a.Entre(0.001f, 0.05f); t += dt; b.Servidor.Actualizar(dt); } Ver.Cerca(b.Sala.Tick, t * Reglas.Hz, 1.5f, "ticks"); b.Servidor.Actualizar(float.NaN); b.Servidor.Actualizar(-3f);
        }
        static void OchoConRedMala(float ida, float variacion, float tope)
        {
            Andan andan = new Andan(); Banco b = new Banco(ida, variacion, 0.05f, 0.02f, 0.05f, andan); b.Partir(8); foreach (Banco.Jugador j in b.Js) { j.Juega = Banco.Pasea; j.Corr.Clear(); }
            Azar az = new Azar(1); List<Evento> dichos = new List<Evento>(); for (int i = 0; i < 40; i++) b.Sala.CrearNpc("vieja_en_bata", new V2(az.Entre(-60f, 60f), az.Entre(-60f, 60f)));
            long[] baja = new long[8], sube = new long[8]; long x, y, z, w; for (int i = 0; i < 8; i++) { b.Red.Medir(b.Js[i].Con, out x, out y, out z, out w); baja[i] = x + y * 40; sube[i] = z + w * 40; b.Js[i].Ev.Clear(); }
            int k = 0; andan.Hacia = n => Mate.Dir(n.Id + b.T * 0.7f); const float dura = 30f; b.Correr(dura, () => { b.Inmortales(); if (++k % 9 == 0) b.Sala.Emitir(new Evento { Tipo = TipoEvento.Toast, Para = -1, Txt = "n" + k, A = k }); });
            andan.Hacia = null; foreach (Banco.Jugador j in b.Js) j.Juega = null; b.Correr(1.5f);
            float peor = 0f, max = 0f, metros = 1e9f; int movidas = 0, todas = 0; foreach (Banco.Jugador j in b.Js) foreach (float c in j.Corr) { max = Math.Max(max, c); todas++; if (c > 0.01f) movidas++; } float bajaMax = 0f, subeMax = 0f, col = 0f, ping = 0f; string orden = null;
            for (int i = 0; i < 8; i++)
            {
                Banco.Jugador j = b.Js[i]; Ver.Si(j.P.Conectada && j.Corr.Count > 300, "sigue conectado, " + j.Corr.Count + " fotos"); peor = Math.Max(peor, Banco.P95(j.Corr)); b.Red.Medir(j.Con, out x, out y, out z, out w); bajaMax = Math.Max(bajaMax, (x + y * 40 - baja[i]) / dura / 1024f); subeMax = Math.Max(subeMax, (z + w * 40 - sube[i]) / dura / 1024f); col = Math.Max(col, j.P.Colchon); ping = Math.Max(ping, j.P.PingMs);
                string o = ""; foreach (Evento e in j.Ev) if (e.Tipo == TipoEvento.Toast) o += e.Txt + " "; if (orden == null) orden = o; Ver.Si(o == orden && o.Length > 100, "mismos eventos, mismo orden: " + j.P.MiSlot);
                Monito m = b.Sala.MonitoDe(j.P.MiSlot); metros = Math.Min(metros, m.Metros); Ver.Cerca(V3.Dist(j.P.Mia.Pos, m.Pos), 0f, 0.1f, "quieto, calza con la sala"); foreach (Monito q in b.Sala.Monitos) Ver.Cerca(V3.Dist(j.P.Buscar(q.Id).Pos, q.Pos), 0f, 0.1f, "ve a los demás donde están");
            }
            Console.WriteLine("       ida " + ida * 1000 + " ms: corrección p95 " + peor.ToString("0.000") + " m (máx " + max.ToString("0.00") + ", " + (100f * movidas / todas).ToString("0.0") + "% de las fotos corrige), baja " + bajaMax.ToString("0.0") + " KB/s, sube " + subeMax.ToString("0.0") + " KB/s, colchón " + (col * 1000).ToString("0") + " ms, ping " + ping.ToString("0") + " ms");
            Ver.Si(metros > 40f && movidas > 0, "de verdad se movieron: " + metros + " m"); Ver.Si(peor < tope, "corrección p95 " + peor); Ver.Si(bajaMax < 25f, "baja " + bajaMax + " KB/s"); Ver.Si(ping > ida * 1900f && ping < ida * 2000f + variacion * 2000f + 80f, "ping " + ping);
        }
        [Prueba] static void OchoConRedMala150() { OchoConRedMala(0.075f, 0.03f, 0.35f); }
        [Prueba] static void OchoConRedPeor300() { OchoConRedMala(0.15f, 0.03f, 0.35f); }

        [Prueba] static void InterpolaParejoYRecupera()
        {
            Andan andan = new Andan { Rapidez = 4f }; Banco b = new Banco(0.06f, 0.03f, 0.05f, 0.02f, 0.05f, andan); b.Partir(2); Npc n = b.Sala.CrearNpc("vieja_en_bata", new V2(-40, 5)); Banco.Jugador j = b.Js[1]; b.Correr(0.5f); float peor = 0f, x = float.NaN; int atras = 0, vistos = 0;
            andan.Hacia = x2 => new V2(1, 0);
            j.Juega = q => { EntidadVista v = q.P.Buscar(n.Id); if (v != null) { if (!float.IsNaN(x)) { float d = v.Pos.X - x; vistos++; if (d < -0.02f) atras++; peor = Math.Max(peor, d); } x = v.Pos.X; } return new Entrada(); };
            b.Correr(8f); Ver.Si(vistos > 300 && atras == 0 && peor < 0.2f, "camina suave: salto máximo " + peor + ", para atrás " + atras); EntidadVista w = j.P.Buscar(n.Id); Ver.Cerca(w.Vel.X, 4f, 0.8f, "rapidez"); Ver.Cerca(n.Pos.X - w.Pos.X, 4f * 0.23f, 0.5f, "poco atraso");
            // se pega dos segundos y vuelve
            j.Juega = null; j.Falta = 2f; b.Correr(3.2f); Ver.Si(j.P.Conectada, "aguanta un tirón"); Ver.Cerca(n.Pos.X, j.P.Buscar(n.Id).Pos.X, 1.6f, "se pone al día");
            // teletransporte: no se desliza
            float medio = 0f; andan.Hacia = null; b.Sala.Mandar(n, new V2(60, 60)); bool nueva = false; j.Juega = q => { EntidadVista v = q.P.Buscar(n.Id); if (v != null) { if (v.Pos.Z > 8f && v.Pos.Z < 57f) medio = v.Pos.Z; nueva |= v.Nueva; } return new Entrada(); }; b.Correr(1f); Ver.Si(medio == 0f && nueva, "aparece allá de una, pasó por " + medio); Ver.Cerca(j.P.Buscar(n.Id).Pos.Z, 60f, 0.1f, "llegó");
        }
        [Prueba] static void SoloLoCercano()
        {
            Banco b = new Banco(); b.Partir(2); b.Inmortales(); Monito a = b.Sala.MonitoDe(0), c = b.Sala.MonitoDe(1); b.Sala.Mandar(a, new V2(-150, 0)); b.Sala.Mandar(c, new V2(150, 0)); Npc n = b.Sala.CrearNpc("vieja_en_bata", new V2(-140, 0)); b.Correr(0.5f); ClientePartida pa = b.Js[0].P, pc = b.Js[1].P;
            Ver.Si(pa.Buscar(n.Id) != null && pc.Buscar(n.Id) == null, "la enemiga lejana no se manda"); Ver.Si(pc.Buscar(a.Id) != null, "los amigos siempre"); foreach (Banco.Jugador j in b.Js) j.Ev.Clear();
            b.Correr(0.02f, () => { }); b.Sala.Sonido("perro", n.Pos); b.Sala.Toast(1, "solo tú"); b.Sala.Dar(c, "completo"); b.Sala.Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = "todos", Para = -1 }); b.Correr(0.5f);
            string x = "", y = ""; foreach (Evento e in b.Js[0].Ev) x += e.Tipo + ":" + e.Txt + " "; foreach (Evento e in b.Js[1].Ev) y += e.Tipo + ":" + e.Txt + " "; Ver.Si(x == "Sonido:perro Toast:todos ", "al de cerca: " + x); Ver.Si(y == "Toast:solo tú Item:completo Toast:todos ", "al de lejos: " + y);
            int k = c.CasillaDe("completo"); Ver.Si(k >= 0 && pc.Yo.Items[k] == "completo" && pc.Yo.Cantidad[k] == 1 && pa.Yo.Items[k] != "completo", "lo propio"); Ver.Cerca(pc.Yo.Vida, c.Vida, 0.1f, "vida");
            for (int i = 0; i < 400; i++) b.Sala.CrearObjeto(TipoObjeto.Torta, new V3(-150 + (i % 20) * 3, 0, i / 20 * 3)); b.Correr(0.6f); Ver.Si(pa.Entidades.Count > 100 && pa.Entidades.Count <= Foto.Max && pa.Mia != null, "con demasiadas cosas manda las más cercanas: " + pa.Entidades.Count);
        }
        [Prueba] static void EntrarTardeSalirYVolver()
        {
            Banco b = new Banco(0.05f, 0.02f, 0.03f); b.Partir(3); int amigos = 0; foreach (Monito q in b.Sala.Monitos) if (q.Jugador < 0) amigos++; Ver.Si(amigos >= 2, "hay amigos solos"); b.Correr(2f, b.Inmortales);
            Banco.Jugador t = b.Entra("Tarde", 77); b.Correr(1.5f, b.Inmortales); Ver.Si(t.P.Conectada && t.P.Run.Fase == Fase.Run && t.P.Mia != null && t.P.Entidades.Count == b.Sala.Monitos.Count, "entra a la mitad y maneja a alguien: " + t.P.Error); Ver.Si(t.P.Run.Jugadores.Count == 4 && t.P.Run.Caidos.Count == b.Sala.Run.Caidos.Count && b.Js[0].P.Run.Jugadores.Count == 4, "todos lo saben");
            int mio = t.P.Yo.MonitoId; t.Juega = Banco.Pasea; b.Correr(3f, b.Inmortales); string ficha = b.Sala.Asientos[t.P.MiSlot].Ficha; t.P.Cerrar(); b.Js.Remove(t); b.Correr(1f, b.Inmortales); Ver.Si(b.Sala.Jugadores == 3 && ((Monito)b.Sala.Buscar(mio)).Jugador == -1, "al salir su amigo queda solo");
            t = b.Entra("Tarde", 77); b.Correr(1.5f, b.Inmortales); Ver.Si(t.P.Conectada && t.P.Yo.MonitoId == mio && b.Sala.Asientos[t.P.MiSlot].Ficha == ficha, "vuelve al mismo: " + t.P.Yo.MonitoId + " y era " + mio); int solos = 0; foreach (Monito q in b.Sala.Monitos) if (q.Jugador < 0) solos++; Ver.Si(solos == amigos - 1, "nadie quedó con dos");
            // vuelve antes de que se note que se cayó
            Banco.Jugador viejo = t; b.Js.Remove(viejo); t = b.Entra("Tarde", 77); b.Correr(1.5f, b.Inmortales); Ver.Si(t.P.Conectada && t.P.Yo.MonitoId == mio && b.Sala.Jugadores == 4, "la conexión nueva reemplaza a la vieja: " + b.Sala.Jugadores);
            // se apaga el computador: nadie se despide
            t.Juega = q => new Entrada { Mover = new V2(1, 0), Botones = Boton.Correr }; b.Correr(1f, b.Inmortales); b.Js.Remove(t); b.Correr(2f, b.Inmortales); Ver.Cerca(((Monito)b.Sala.Buscar(mio)).Vel.Largo, 0f, 0.01f, "no sigue corriendo solo"); b.Correr(19.5f, b.Inmortales); Ver.Si(b.Sala.Jugadores == 3 && b.Js[0].P.Run.Jugadores.Count == 3, "el silencio también lo saca");
            // se cae la sala
            b.Servidor.Cerrar(); b.Correr(0.5f); Ver.Si(!b.Js[1].P.Conectada && b.Js[1].P.Error.Contains("anfitrión"), "avisa que se cerró: " + b.Js[1].P.Error);
        }
        [Prueba] static void EntrarEnLaIntroYDosRuns()
        {
            Banco b = new Banco(); b.Entra("A"); b.Correr(0.3f); b.Js[0].P.Mensaje("empezar", 3); b.Correr(1f); Ver.Si(b.Sala.Fase == Fase.Intro, "intro"); Banco.Jugador t = b.Entra("B"); b.Correr(9f); Ver.Si(b.Sala.Fase == Fase.Run && t.P.Mia != null, "quien entra en la intro también juega"); int run = t.P.Run.Numero;
            b.Sala.Terminar(); b.Correr(1f); Ver.Si(t.P.Run.Fase == Fase.Final, "final"); b.Js[0].P.Mensaje("lobby"); b.Correr(0.5f); Ver.Si(t.P.Run.Fase == Fase.Lobby && t.P.Entidades.Count == 0 && t.P.Mia == null && t.P.Yo.MonitoId == 0, "lobby vacío: " + t.P.Entidades.Count);
            b.Js[0].P.Mensaje("empezar", 4); bool nuevas = false; t.Juega = q => { foreach (EntidadVista v in q.P.Entidades) nuevas |= v.Nueva; return new Entrada(); }; b.Correr(10.5f); Ver.Si(t.P.Run.Numero == run + 1 && t.P.Run.Fase == Fase.Run && nuevas && t.P.Entidades.Count == b.Sala.Monitos.Count, "segunda run limpia"); foreach (EntidadVista v in t.P.Entidades) Ver.Si(v.Modelo == b.Sala.Buscar(v.Id).Modelo, "cada id con su cuerpo");
        }
        [Prueba] static void RejasLleganAlInvitado()
        {
            Banco b = new Banco(0.05f); b.Partir(2); ClientePartida p = b.Js[1].P; Ver.Si(p.Run.Rejas.Length == 1 && p.Run.Rejas[0] == 0 && !p.Mundo.RejaAbierta(0), "cerrada"); b.Sala.Emitir(new Evento { Tipo = TipoEvento.Reja, A = 0, N = 1, Para = -1 }); b.Correr(0.3f); Ver.Si(p.Run.Rejas[0] == 1, "abriendo");
            b.Sala.Mundo.AbrirReja(0, true); b.Sala.DarPlata(b.Sala.MonitoDe(b.Js[0].P.MiSlot), 7); b.Sala.Run.Titular = "Ñandú suelto"; b.Correr(0.3f); Ver.Si(p.Run.Rejas[0] == 2 && p.Mundo.RejaAbierta(0) && p.Run.Vaca == 7 && b.Js[0].P.Yo.Plata == 7 && p.Yo.Plata == 0 && p.Run.Titular == "Ñandú suelto", "abierta también en su mundo"); Ver.Cerca(p.Run.Hora, b.Sala.Run.Hora, 0.01f, "reloj");
        }
        [Prueba] static void Rechazos()
        {
            Banco b = new Banco(0.02f); for (int i = 0; i < 9; i++) b.Entra("<b>J" + i + "</b>\n"); b.Correr(0.5f); int mal = 0; foreach (Banco.Jugador j in b.Js) if (!j.P.Conectada) { mal++; Ver.Si(j.P.Error.Contains("llena"), "motivo: " + j.P.Error); } Ver.Si(mal == 1 && b.Sala.Jugadores == 8, "el noveno queda afuera"); foreach (Asiento a in b.Sala.Asientos) Ver.Si(a.Nombre.IndexOf('<') < 0 && a.Nombre.IndexOf('\n') < 0, "nombre limpio: " + a.Nombre);
            Catalogo otro = Armar.Fichas(); otro.Agregar(new FichaNpc { Id = "nueva" }); ClientePartida p = new ClientePartida(b.Red.NuevoCliente(), new MundoPlano(), otro); int con; ITransporteCliente t = b.Red.NuevoCliente(out con); b.Correr(0.1f, () => p.Actualizar(0.016f, new Entrada())); b.Correr(0.3f, () => p.Actualizar(0.016f, new Entrada())); Ver.Si(p.Error.Contains("versión"), "datos distintos: " + p.Error);
            Escritor e = new Escritor(); e.Byte((int)Msj.Saludo); e.U16(Protocolo.Magia); e.U16(Protocolo.Version + 1); t.Enviar(e.Buffer, e.Largo, true); b.Correr(0.2f); byte[] d; int n; string motivo = ""; while (t.Recibir(out d, out n)) { Lector l = new Lector(d, 0, n); if (l.Byte() == (int)Msj.Rechazo) motivo = l.Texto(); } Ver.Si(motivo.Contains("versión"), "versión distinta: " + motivo); b.Correr(2f); Ver.Si(!t.Recibir(out d, out n) && t.Error != "", "y lo echa");
        }
        [Prueba] static void BytesMalosNoBotanLaSala()
        {
            Banco b = new Banco(0.02f); b.Partir(3); Azar az = new Azar(12); List<ITransporteCliente> malos = new List<ITransporteCliente>(); Escritor e = new Escritor(); byte[] d; int largo;
            Action saluda = () => { ITransporteCliente t = b.Red.NuevoCliente(); malos.Add(t); };
            for (int i = 0; i < 4; i++) saluda(); int vuelta = 0; for (int i = 0; i < 3; i++) b.Js[i].Juega = Banco.Pasea;
            b.Correr(12f, () =>
            {
                b.Inmortales(); vuelta++; if (vuelta % 40 == 0) saluda();
                for (int k = 0; k < malos.Count; k++)
                {
                    ITransporteCliente t = malos[k]; while (t.Recibir(out d, out largo)) { } if (!t.Conectado) continue; e.Limpiar();
                    if (k % 2 == 0 && vuelta % 40 < 3) { e.Byte((int)Msj.Saludo); e.U16(Protocolo.Magia); e.U16(Protocolo.Version); e.I32(Protocolo.Huella(b.Fichas, b.Mundo)); e.I32(k); e.I32(0); e.Texto("malo"); e.Texto("abdo"); }
                    else { int tipo = az.Entre(0, 4); e.Byte(tipo == 0 ? az.Entre(0, 256) : tipo == 1 ? (int)Msj.Entradas : (int)Msj.Orden); if (tipo == 3) { e.Texto(az.Uno(new[] { "elegir", "chat", "casilla", "empezar", "mini", "lobby" })); e.I32(az.Entre(-5, 9)); e.F32(float.NaN); e.Texto(new string('x', az.Entre(0, 300))); } int n = az.Entre(0, az.Prob(0.05f) ? 3000 : 40); for (int i = 0; i < n; i++) e.Byte(az.Entre(0, 256)); }
                    t.Enviar(e.Buffer, e.Largo, az.Prob(0.5f)); if (az.Prob(0.001f)) t.Cerrar();
                }
            });
            foreach (Banco.Jugador j in b.Js) { Ver.Si(j.P.Conectada, "los buenos siguen: " + j.P.Error); Ver.Si(Banco.P95(j.Corr) < 0.35f, "y juegan bien"); } int echados = 0; foreach (ITransporteCliente t in malos) if (t.Error != "") echados++; Ver.Si(echados > 5, "echa a los que insisten: " + echados + " de " + malos.Count); Ver.Si(b.Sala.Fase == Fase.Run, "nadie más pudo cambiar la fase");
        }
        [Prueba] static void InundarSaca()
        {
            Banco b = new Banco(); b.Partir(1); ITransporteCliente t = b.Red.NuevoCliente(); byte[] x = new byte[60]; x[0] = 2; b.Correr(5f, () => { for (int i = 0; i < 100; i++) t.Enviar(x, 60, false); }); byte[] d; int n; while (t.Recibir(out d, out n)) { } Ver.Si(t.Error != "" && b.Js[0].P.Conectada, "6000 paquetes por segundo: afuera");
        }
        sealed class Sucio : ITransporteCliente
        {
            readonly ITransporteCliente t; readonly Azar az; public float Prob; byte[] m = new byte[20000]; public Sucio(ITransporteCliente t, Azar a) { this.t = t; az = a; }
            public bool Conectado { get { return t.Conectado; } } public string Error { get { return t.Error; } } public void Actualizar() { t.Actualizar(); } public void Enviar(byte[] d, int n, bool f) { t.Enviar(d, n, f); } public void Cerrar() { t.Cerrar(); }
            public bool Recibir(out byte[] d, out int n)
            {
                if (!t.Recibir(out d, out n)) return false; if (n < 2 || d[0] == (int)Msj.Chao || d[0] == (int)Msj.Rechazo || !az.Prob(Prob)) return true; Array.Copy(d, m, n); d = m; int k = az.Entre(1, 6); for (int i = 0; i < k; i++) m[az.Entre(1, n)] = (byte)az.Entre(0, 256); if (az.Prob(0.3f)) n = az.Entre(1, n + 1); return true;
            }
        }
        [Prueba] static void ClienteAguantaBasura()
        {
            Banco b = new Banco(0.02f); Azar az = new Azar(6); Andan andan = new Andan(); b.Sala.Con(andan); andan.Hacia = n => Mate.Dir(b.T + n.Id); Sucio t = new Sucio(b.Red.NuevoCliente(), az); Banco.Jugador j = new Banco.Jugador { Con = 1, Cuadro = 1f / 60f, Az = az, P = new ClientePartida(t, new MundoPlano(), b.Fichas, "S"), Juega = Banco.Pasea }; b.Js.Add(j); b.Correr(0.5f); j.P.Mensaje("empezar", 9); b.Correr(10f); Ver.Si(j.P.Mia != null, "jugando");
            for (int i = 0; i < 30; i++) b.Sala.CrearNpc("vieja_en_bata", new V2(i, 20)); int k = 0; t.Prob = 0.5f; b.Correr(20f, () => { b.Inmortales(); if (++k % 5 == 0) b.Sala.Toast(-1, "hola " + k); }); Ver.Si(j.P.Conectada, "sigue: " + j.P.Error);
        }
        [Prueba] static void AnfitrionConInvitados()
        {
            TransporteMemoria red = new TransporteMemoria(3) { Latencia = 0.05f, Variacion = 0.02f, Perdida = 0.02f }; Sala s = new Sala(new MundoPlano(), Armar.Fichas(), 3); PartidaLocal h = new PartidaLocal(s, "Dueño", "lillo", red, "ABC123"); ClientePartida g = new ClientePartida(red.NuevoCliente(), new MundoPlano(), s.Fichas, "Visita", "lillo"); g.Mensaje("chat", 0, 0f, "hola"); int chats = 0; Evento e; Entrada quieto = new Entrada(), anda = new Entrada { Mover = new V2(0, 1) };
            Action<float, Entrada> correr = (seg, x) => { for (int i = 0; i < seg * 60; i++) { red.Avanzar(1f / 60f); h.Actualizar(1f / 60f, x); g.Actualizar(1f / 60f, x); while (h.SacarEvento(out e)) if (e.Tipo == TipoEvento.Chat && e.Txt == "hola") chats++; while (g.SacarEvento(out e)) { } } };
            correr(1f, quieto); Ver.Si(h.MiSlot == 0 && g.MiSlot == 1 && h.SoyAnfitrion && !g.SoyAnfitrion && g.Run.Codigo == "ABC123" && chats == 1, "entra con código y el chat que escribió antes de entrar llega"); Ver.Si(g.Run.Jugadores[1].Ficha != "lillo", "la ficha ocupada no se repite"); g.Mensaje("empezar"); correr(0.5f, quieto); Ver.Si(s.Fase == Fase.Lobby, "un invitado no puede empezar");
            h.Mensaje("empezar", 8); correr(10f, quieto); foreach (Monito m in s.Monitos) m.Curadera = 0f; V3 a = h.Mia.Pos, b = g.Mia.Pos; correr(1f, anda); Ver.Si(h.Mia.Pos.Z - a.Z > 2.5f && g.Mia.Pos.Z - b.Z > 2.5f, "caminan los dos"); correr(1f, quieto); Ver.Cerca(V3.Dist(h.Buscar(g.Yo.MonitoId).Pos, g.Mia.Pos), 0f, 0.1f, "se ven donde mismo"); h.Cerrar(); for (int i = 0; i < 30; i++) { red.Avanzar(1f / 60f); g.Actualizar(1f / 60f, quieto); } Ver.Si(g.Error.Contains("anfitrión"), "avisa: " + g.Error);
        }
        [Prueba] static void EmpujonYBrazos()
        {
            Banco b = new Banco(0.05f, 0.02f); b.Partir(2); ClientePartida p = b.Js[0].P, q = b.Js[1].P; Monito m = b.Sala.MonitoDe(p.MiSlot), o = b.Sala.MonitoDe(q.MiSlot); foreach (Monito x in b.Sala.Monitos) if (x != m && x != o) b.Sala.Matar(x, null, "x"); m.Curadera = o.Curadera = 0f; b.Sala.Mandar(m, new V2(0, 50)); b.Sala.Mandar(o, new V2(0, 51.2f)); b.Correr(0.5f); int k = 0;
            b.Js[0].Juega = j => new Entrada { Rumbo = 0f, Botones = k++ == 5 ? Boton.Golpe : Boton.Nada }; bool volo = false; b.Js[1].Juega = j => { volo |= j.P.Mia.Pose == Estado.Flop; return new Entrada(); }; b.Correr(0.5f); Ver.Si(volo && o.Pos.Z > 51.5f, "un clic de un solo cuadro alcanza a botarlo"); b.Correr(2f); Ver.Cerca(V3.Dist(q.Mia.Pos, o.Pos), 0f, 0.05f, "queda donde mismo"); Ver.Si(q.Mia.Pose == Estado.DePie, "se para: " + q.Mia.Pose);
            b.Sala.Tumbar(o, null, "x"); Ver.Si(b.Sala.Cargar(m, o), "lo toma en brazos"); b.Js[0].Juega = j => new Entrada { Mover = new V2(1, 0) }; float peor = 0f; V3 antes = q.Mia.Pos; b.Correr(0.3f); antes = q.Mia.Pos; b.Js[1].Juega = j => { peor = Math.Max(peor, V3.Dist(j.P.Mia.Pos, antes)); antes = j.P.Mia.Pos; return new Entrada(); }; b.Correr(3f); Ver.Si(q.Mia.Pose == Estado.Caido && peor < 0.25f, "en brazos se mueve suave: " + peor + " " + q.Mia.Pose); b.Js[0].Juega = null; b.Correr(1f); Ver.Cerca(V3.Dist(q.Mia.Pos, o.Pos), 0f, 0.1f, "y calza");
            o.Sueno = 41.3f; b.Correr(0.2f); Ver.Cerca(q.Yo.Sueno, o.Sueno, 0.2f, "ve su sueño"); b.Sala.Matar(o, null, "x"); b.Correr(0.5f); Ver.Si(q.Yo.Muerto && q.Yo.Llego && q.Mia != null && q.Mia.Es(Marca.Fantasma) && q.Yo.MonitoId != o.Id, "queda de fantasma"); Ver.Si(p.Buscar(o.Id) != null && p.Buscar(o.Id).Pose == Estado.Muerto, "y su cuerpo sigue ahí"); b.Sala.Reubicar(o, "casa:lillo"); b.Correr(0.3f); JugadorRun jo = p.Run.Jugadores.Find(x => x.Slot == q.MiSlot), jm = p.Run.Jugadores.Find(x => x.Slot == p.MiSlot); Ver.Si(jo.Donde == "casa:lillo" && jo.Llego && !jm.Llego, "todos saben dónde amanece: " + jo.Donde);
        }
        [Prueba] static void SinBasuraPorCuadro()
        {
            Sala s = new Sala(new MundoPlano(), Armar.Fichas(), 3); PartidaLocal p = new PartidaLocal(s, "Yo"); p.Mensaje("empezar", 5); Entrada e = new Entrada { Mover = new V2(0.1f, 0.1f) }; Evento ev; for (int i = 0; i < 700; i++) { p.Actualizar(1f / 60f, e); while (p.SacarEvento(out ev)) { } }
            for (int i = 0; i < 40; i++) s.CrearNpc("vieja_en_bata", new V2(i, 10)); for (int i = 0; i < 120; i++) p.Actualizar(1f / 60f, e); long a = GC.GetAllocatedBytesForCurrentThread(); System.Diagnostics.Stopwatch w = System.Diagnostics.Stopwatch.StartNew(); const int n = 1200; for (int i = 0; i < n; i++) { foreach (Npc x in s.Npcs) s.MoverNpc(x, new V2(1, 0), 0.5f); p.Actualizar(1f / 60f, e); }
            float porCuadro = (GC.GetAllocatedBytesForCurrentThread() - a) / (float)n; Console.WriteLine("       " + porCuadro.ToString("0") + " bytes y " + (w.Elapsed.TotalMilliseconds / n).ToString("0.000") + " ms por cuadro"); Ver.Si(porCuadro < 200f, "bytes por cuadro " + porCuadro);
        }
    }
}
