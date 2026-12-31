using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>
    /// El juego entero, con todos los módulos y el pueblo de verdad: de la disco a la calle, la noche, el resumen y de vuelta a la disco, dos veces por sala para que nada quede pegado de una noche a otra.
    /// Veinte noches con puros amigos de la máquina y diez con gente que aprieta cualquier cosa por una red mala.
    /// </summary>
    static class PruebaTodo
    {
        const float Tope = 26f * 60f;
        static void Revisar(Sala s, List<string> mal)
        {
            foreach (Monito m in s.Monitos) { V3 p = m.Mov.Pos; if (float.IsNaN(p.X + p.Y + p.Z + m.Sueno + m.Curadera + m.Vida) || p.Y < -80f || p.Y > 120f) mal.Add(m.Ficha.Id + " en " + p + " sueño " + m.Sueno + " curadera " + m.Curadera); if (m.Vida > m.VidaMax + 0.5f || m.Plata < 0) mal.Add(m.Ficha.Id + " vida " + m.Vida + " plata " + m.Plata); }
            HashSet<int> ids = new HashSet<int>(); foreach (Monito m in s.Monitos) if (!ids.Add(m.Id)) mal.Add("id repetido " + m.Id);
        }

        // ---------- solo la máquina ----------
        static void Maquina(int desde, int salas)
        {
            List<string> mal = new List<string>(); int noches = 0; for (int k = desde; k < desde + salas; k++)
            {
                Sala s = FabricaSala.Nueva(Simulador.Mundo(), Simulador.Fichas(), k * 101); s.AlFallar = x => mal.Add("sala " + k + ": " + x); for (int i = 0; i < 4; i++) s.Entrar("Bot " + i, true);
                for (int n = 1; n <= 2; n++)
                {
                    Ver.Si(s.Fase == Fase.Lobby, "parte en la disco: " + s.Fase); for (int i = 0; i < 90; i++) s.Avanzar(); s.Empezar(k * 7 + n); float t = 0f; HashSet<Fase> vistas = new HashSet<Fase>(); int num = s.Run.Numero;
                    while (s.Fase != Fase.Lobby && t < Tope + 120f) { vistas.Add(s.Fase); s.Avanzar(); t += Reglas.Dt; if (s.Tick % 300 == 0) Revisar(s, mal); if (s.Fase == Fase.Final && s.TFase < 0.1f) { if (s.Run.Titular == "") mal.Add("sin titular"); foreach (Monito m in s.Monitos) if (!m.Fantasma && m.Donde == "" && m.Llego) mal.Add(m.Ficha.Id + " no amaneció en ninguna parte"); } }
                    if (s.Fase != Fase.Lobby || vistas.Count != 3) mal.Add("sala " + k + " noche " + n + " quedó en " + s.Fase + " tras " + (t / 60f).ToString("0.0") + " min"); else noches++;
                }
            }
            Ver.Si(mal.Count == 0, mal.Count + " problemas: " + string.Join(" · ", mal.GetRange(0, Math.Min(4, mal.Count)))); Ver.Si(noches == salas * 2, "noches completas: " + noches);
        }
        [Prueba] static void NochesDeMaquinaDeDiscoADiscoA() { Maquina(1, 5); }
        [Prueba] static void NochesDeMaquinaDeDiscoADiscoB() { Maquina(6, 5); }

        // ---------- gente al azar, por red ----------
        /// <summary>Uno que aprieta de todo: a ratos camina a algo que sirve, a ratos para cualquier lado, y le contesta cualquier cosa a lo que la sala le pregunte.</summary>
        sealed class Loco
        {
            public IPartida P; readonly Sala sala; public readonly Azar Az; public readonly List<Fase> Fases = new List<Fase>(); public string Titular = "", Causa = ""; public int Eventos, Compras, Minis, Charlas; readonly bool ordenado; bool presentado; Entrada e; float tCambio, tMsj, t, tMini, tListo; string mini = ""; int miniA; V2 meta; bool conMeta; readonly List<V2> ruta = new List<V2>(); ushort seq; Boton pega; float tPega;
            readonly Queue<Action> luego = new Queue<Action>(); static readonly string[] Txts = { "", "x", "casa:abdo", "lugar:mcdonalds", "jugar", "robar:completo", "completo", "ian", "tala", "maletin", "dura", "siguiente", "frase", "asustar", "|||", "por acá|10.0|-20.0", "avion", "ruleta", "Ian ha despertado", "LETHAL ALERT" };
            static readonly string[] Tipos = { "frase", "baile", "chat", "votar", "punto", "responder", "guardar", "pasar_plata", "telefono", "uber", "casino", "llamar", "like", "swipe", "tienda", "despertar", "posponer", "premio", "fantasma", "recuerdo", "charla", "opcion", "bolsillos", "elegir", "mini", "listo", "saltar", "no_existe" };
            public Loco(IPartida p, Sala s, int semilla) { P = p; sala = s; Az = new Azar(semilla); ordenado = semilla % 2 == 0; }
            void Ev(in Evento v)
            {
                Eventos++; if (v.Para >= 0 && v.Para != P.MiSlot) throw new Exception("llegó un evento ajeno: " + v.Tipo + " " + v.Txt); switch (v.Tipo)
                {
                    case TipoEvento.Mini: mini = (v.Txt ?? "").Split('|')[0]; miniA = 0; tMini = Az.Entre(0.6f, 6f); Minis++; break;
                    case TipoEvento.MiniFin: mini = ""; break;
                    case TipoEvento.Tienda: { List<Oferta> l = CartaLugares.Ofertas(v.Txt, P.Mundo, P.Run.Semilla, P.Run.Hora); if (l.Count == 0) throw new Exception("tienda vacía: " + v.Txt); string q = l[Az.Entre(0, l.Count)].Item.Id; int a = v.A; luego.Enqueue(() => { P.Mensaje("tienda", a, 0f, Az.Prob(0.2f) ? "robar:" + q : q); Compras++; }); break; }
                    case TipoEvento.Hub: if (v.Txt.StartsWith("charla|") && v.Txt.Length > 9) { int r = Az.Entre(0, 3); luego.Enqueue(() => { P.Mensaje("charla", r); Charlas++; }); } break;
                    case TipoEvento.Votos: if (v.N > 0f && Az.Prob(0.5f)) luego.Enqueue(() => P.Mensaje("votar", 0, 0f, Az.Prob(0.5f) ? "lugar:mcdonalds" : "casa:lillo")); break;
                    case TipoEvento.Punto: if (v.B == 1 && v.A != P.MiSlot && Az.Prob(0.4f)) { int a = v.A; luego.Enqueue(() => P.Mensaje("responder", a, Az.Prob(0.5f) ? 1f : 0f)); } break;
                }
            }
            public void Cuadro(float dt)
            {
                P.Actualizar(dt, e); Evento v; while (P.SacarEvento(out v)) Ev(v); if (!P.Conectada) return; t += dt; Fase f = P.Run.Fase; if (Fases.Count == 0 || Fases[Fases.Count - 1] != f) { Fases.Add(f); mini = ""; conMeta = false; if (f == Fase.Lobby) { presentado = false; tListo = Az.Entre(4f, 14f); } }
                if (f == Fase.Final && P.Run.Titular != "") Titular = P.Run.Titular; if (luego.Count > 0 && Az.Prob(dt * 2f)) luego.Dequeue()();
                if (f == Fase.Lobby) Disco(dt); else if (f == Fase.Intro && Az.Prob(dt * 0.3f)) P.Mensaje("saltar", 1); tMsj -= dt; if (tMsj <= 0f) { tMsj = Az.Entre(1.5f, 9f); P.Mensaje(Tipos[Az.Entre(0, Tipos.Length)], Az.Entre(-2, 130), Az.Entre(-1f, 2f), Txts[Az.Entre(0, Txts.Length)]); }
                if (mini != "") { tMini -= dt; if (tMini <= 0f) Contestar(); } Mover(dt);
            }
            void Contestar()
            {
                if (mini == "reja") { bool bien = Az.Prob(0.7f); if (bien) miniA++; P.Mensaje("mini", miniA, bien ? miniA >= 5 ? 1f : 0.5f : Az.Prob(0.3f) ? -1f : 0f, "reja"); if (!bien) { mini = ""; return; } tMini = Az.Entre(0.4f, 1.2f); if (miniA > 6) mini = ""; }
                else { P.Mensaje("mini", Az.Entre(0, 101), Az.Prob(0.12f) ? -1f : 1f, mini); mini = ""; }
            }
            void Disco(float dt)
            {
                if (!presentado) { presentado = true; P.Mensaje("perfil", Az.Entre(0, 64), Az.Entre(0, 24), Az.Prob(0.5f) ? "mi_casa,copec" : ""); P.Mensaje("recuerdo", 0, 0f, Recuerdos.Todos[Az.Entre(0, Recuerdos.Todos.Length)].Id); P.Mensaje("bolsillos", 0, 0f, "celular,billetera,llaves"); P.Mensaje("elegir", 0, 0f, P.Fichas.Jugables[Az.Entre(0, P.Fichas.Jugables.Count)].Id); }
                if (P.Yo.MonitoId == 0 && Az.Prob(dt * 0.7f)) P.Mensaje("caer"); if (P.Yo.MonitoId != 0) { tListo -= dt; if (tListo <= 0f) { tListo = 3f; P.Mensaje("listo", 1); } }
            }
            /// <summary>La gente ve los avisos en pantalla; éste le pregunta a la sala qué hay cerca y en el mismo lado de la puerta.</summary>
            Interactuable Cerca(V3 p)
            {
                MundoConInteriores w = (MundoConInteriores)P.Mundo; Monito m = sala.MonitoDe(P.MiSlot); if (m == null) return null; List<Interactuable> l = new List<Interactuable>(); foreach (Interactuable i in sala.Interactuables) if (!i.Borrar && V3.Dist(i.Pos, p) < 70f && w.En(i.Pos) == w.En(p) && i.Texto != null && i.Texto(m) != null) l.Add(i); return l.Count > 0 ? l[Az.Entre(0, l.Count)] : null;
            }
            void Mover(float dt)
            {
                EntidadVista yo = P.Mia; if (yo == null) { e = new Entrada { Seq = ++seq }; return; } tCambio -= dt; if (tCambio <= 0f)
                {
                    tCambio = Az.Entre(1f, 14f); conMeta = false; pega = Boton.Nada; if (P.Run.Fase == Fase.Run && Az.Prob(ordenado ? 0.85f : 0.45f))
                    {
                        // a algo que se use y quede a mano, a una parada, a una casa o a algo que se vea cerca
                        float q = Az.Entre(0f, 1f); Interactuable u = q < 0.55f ? Cerca(yo.Pos) : null; if (u != null) { MundoConInteriores w = (MundoConInteriores)P.Mundo; meta = u.Pos.XZ; if (w.En(yo.Pos) != null) { w.RutaEn(yo.Pos, u.Pos, ruta); conMeta = ruta.Count > 0; tCambio = 12f; return; } } else if (q < 0.7f) meta = P.Mundo.Lugares[Az.Entre(0, P.Mundo.Lugares.Count)].Entrada; else if (q < 0.85f) { CasaAmigo c = P.Mundo.Casas[Az.Entre(0, P.Mundo.Casas.Count)]; meta = c.Reja + Mate.Dir(c.RumboReja) * 1.2f; } else { EntidadVista x = P.Entidades[Az.Entre(0, P.Entidades.Count)]; meta = x.Pos.XZ; } conMeta = P.Mundo.Ruta(yo.Pos.XZ, meta, ruta, ModoRuta.Calle); tCambio = conMeta ? Az.Entre(20f, 90f) : 2f;
                    }
                    e.Mover = Az.Prob(0.8f) ? Mate.Dir(Az.Entre(0f, Mate.DosPI)) : new V2(0f, 0f); e.Rumbo = Mate.Rumbo(e.Mover);
                }
                if (conMeta) { while (ruta.Count > 0 && V2.Dist(ruta[0], yo.Pos.XZ) < 1.2f) ruta.RemoveAt(0); if (ruta.Count == 0) { conMeta = false; tCambio = Az.Entre(1f, 5f); e.Mover = new V2(0f, 0f); } else { e.Mover = (ruta[0] - yo.Pos.XZ).Normal; e.Rumbo = Mate.Rumbo(e.Mover); } }
                tPega -= dt; if (tPega <= 0f) { pega = Boton.Nada; tPega = Az.Entre(0.05f, 0.7f); float q = Az.Entre(0f, 1f); if (P.Yo.Aviso != "" && Az.Prob(0.6f)) { pega = Boton.Usar; tPega = Az.Prob(0.4f) ? Az.Entre(2f, 5f) : 0.15f; } else if (q < 0.10f) pega = Boton.Saltar; else if (q < 0.15f) pega = Boton.Golpe; else if (q < 0.19f) pega = Boton.Item; else if (q < 0.21f) pega = Boton.Botar; else if (q < 0.24f) pega = Boton.Poder; else if (q < 0.25f) pega = Boton.Lanzar; else if (q < 0.27f) pega = Boton.Linterna; else if (q < 0.29f) pega = Boton.Agachar; }
                e.Seq = ++seq; e.Botones = pega | (conMeta || Az.Prob(0.3f) ? Boton.Correr : Boton.Nada); if (Az.Prob(dt * 0.3f)) e.Casilla = (byte)Az.Entre(0, Reglas.Casillas);
            }
        }
        static void PorRed(int sem)
        {
            const float dt = 1f / 60f; List<string> mal = new List<string>(); Sala s = FabricaSala.Nueva(Simulador.Mundo(), Simulador.Fichas(), sem * 977); TransporteMemoria red = new TransporteMemoria(sem) { Latencia = 0.03f + 0.01f * (sem % 8), Variacion = 0.03f, Perdida = 0.02f + 0.008f * (sem % 8), Duplicados = 0.02f, Desorden = 0.03f };
            PartidaLocal local = new PartidaLocal(s, "Uno", "lillo", red, "LOCOS"); local.Servidor.AlFallar = x => mal.Add("sala: " + x); List<Loco> gente = new List<Loco> { new Loco(local, s, sem * 10) }; Func<int, IPartida> entrar = i => new ClientePartida(red.NuevoCliente(), Simulador.Mundo(), Simulador.Fichas(), "Loco " + i, "", 1000 + i); for (int i = 1; i < 4; i++) gente.Add(new Loco(entrar(i), s, sem * 10 + i));
            int noches = 0, volvio = 0; float t = 0f, fuera = -1f; bool saliendo = false; Fase antes = Fase.Lobby; while (noches < 2 && t < Tope * 2f + 400f)
            {
                t += dt; red.Avanzar(dt); for (int i = 0; i < gente.Count; i++) { if (i == 3 && fuera > 0f) continue; try { gente[i].Cuadro(dt); } catch (Exception x) { if (mal.Count < 8) mal.Add("jugador " + i + ": " + x); } if (gente[i].P.Error != "" && mal.Count < 8) mal.Add("jugador " + i + " se cayó en " + s.Fase + ": " + gente[i].P.Error); }
                if (mal.Count > 6) break; if ((int)(t * 60f) % 600 == 0) Revisar(s, mal);
                // el último se corta a media noche y vuelve
                if (!saliendo && s.Fase == Fase.Run && s.TFase > 60f + sem * 15f) { saliendo = true; gente[3].P.Cerrar(); fuera = 6f + sem; } if (fuera > 0f) { fuera -= dt; if (fuera <= 0f) { Loco n = new Loco(entrar(3), s, sem * 10 + 7); gente[3] = n; volvio++; } }
                if (s.Fase == Fase.Lobby && antes == Fase.Final) { noches++; for (int i = 0; i < 90; i++) { red.Avanzar(dt); foreach (Loco l in gente) l.Cuadro(dt); } string ti = gente[0].Titular; for (int i = 0; i < gente.Count; i++) { if (gente[i].Titular != ti || ti == "") mal.Add("titular distinto: " + ti + " / " + gente[i].Titular); if (gente[i].P.Run.Fase != Fase.Lobby) mal.Add(i + " no volvió a la disco: " + gente[i].P.Run.Fase); } } antes = s.Fase;
            }
            int ev = 0, co = 0, mi = 0, ch = 0; for (int i = 0; i < gente.Count; i++) { Loco l = gente[i]; ev += l.Eventos; co += l.Compras; mi += l.Minis; ch += l.Charlas; ClientePartida c = l.P as ClientePartida; if (c != null && c.Fallas > 0) mal.Add("el cliente " + i + " tuvo " + c.Fallas + " fallas"); }
            Console.WriteLine("       sala " + sem + ": " + noches + " noches en " + (t / 60f).ToString("0.0") + " min, " + ev + " eventos, " + co + " compras, " + mi + " minijuegos, " + ch + " conversaciones, volvió " + volvio);
            Ver.Si(mal.Count == 0, mal.Count + " problemas: " + string.Join("\n       · ", mal.GetRange(0, Math.Min(4, mal.Count)))); Ver.Si(noches == 2, "noches completas: " + noches + ", quedó en " + s.Fase); Ver.Si(ev > 500, "llegan eventos: " + ev);
        }
        [Prueba] static void GenteAlAzarPorRed1() { PorRed(1); }
        [Prueba] static void GenteAlAzarPorRed2() { PorRed(2); }
        [Prueba] static void GenteAlAzarPorRed3() { PorRed(3); }
        [Prueba] static void GenteAlAzarPorRed4() { PorRed(4); }
        [Prueba] static void GenteAlAzarPorRed5() { PorRed(5); }
        /// <summary>Más salas cuando se le piden: CANDE_SALAS="6-20".</summary>
        [Prueba] static void MasGenteAlAzarPorRed() { string q = Environment.GetEnvironmentVariable("CANDE_SALAS"); if (string.IsNullOrEmpty(q)) return; string[] x = q.Split('-'); string mal = ""; for (int i = int.Parse(x[0]); i <= int.Parse(x[1]); i++) try { PorRed(i); } catch (Exception e) { mal += "\n" + i + ": " + e.Message; } Ver.Si(mal == "", mal); }
    }
}
