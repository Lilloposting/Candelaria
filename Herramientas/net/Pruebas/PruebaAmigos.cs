using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Cande.Pruebas
{
    /// <summary>Reja mínima que cumple el contrato: llaves botadas, minijuego por mensaje, entrar y llegar.</summary>
    sealed class RejaDePrueba : Modulo
    {
        public bool Llaves = true; public V2 DondeLlaves = new V2(51, -17); public int Minis; public float TAbrio, Sostuvo;
        protected override void AlConectar() { S.AlMensaje += (slot, x) => { if (x.Tipo != "mini") return; Monito m = S.MonitoDe(slot); if (m == null || m.Mini != "reja") return; Minis++; if (x.N == 0.5f) return; m.Mini = ""; if (x.N == 1f) { S.Mundo.AbrirReja(0, true); TAbrio = S.TFase; S.Aviso("abrio_reja", m, "0"); } }; }
        public override void IniciarRun()
        {
            S.Run.CasaDestino = 0; CasaAmigo c = S.Mundo.Casas[0]; V3 p = (c.Reja + Mate.Dir(c.RumboReja) * 0.8f).Con(0);
            S.Interactua("reja", p, 1.9f, 0f, m => S.Mundo.RejaAbierta(0) || Quien() != 0 ? null : "Abrir la reja", m => m.Mini = "reja");
            S.Interactua("sostener", p, 2.2f, 2f, m => Quien() != 0 && Quien() != m.Id ? "Sostener la reja" : null, m => Sostuvo += 2f);
            if (!Llaves) return; Objeto o = S.CrearObjeto(TipoObjeto.Llaves, DondeLlaves.Con(0)); Interactuable i = null; i = S.Interactua("llaves", o.Pos, 1.8f, 0f, m => "Agarrar las llaves", m => { m.ConLlaves = true; o.Borrar = true; i.Borrar = true; S.Aviso("encontro_llaves", m); }); i.Sigue = o.Id;
        }
        int Quien() { foreach (Monito m in S.Monitos) if (m.Mini == "reja") return m.Id; return 0; }
        public override void Despues(float dt) { foreach (Monito m in S.Monitos) if (m.Vivo && !m.Llego && V2.Dist(m.Pos.XZ, S.Mundo.Casas[0].Entrada) < 1.6f) S.Llegar(m); }
    }

    /// <summary>Viejas en bata simples: patrullan, persiguen, pegan, se aturden con un empujón y se aburren.</summary>
    sealed class ViejasDePrueba : Modulo
    {
        public int Cuantas = 6; public float Rapidez = 5.2f, Dano = 12f; public int Empujadas, Chancletazos, Persecuciones;
        protected override void AlConectar() { S.AlGolpear += (m, c) => { if (c is Npc) { Empujadas++; S.Aturdir(c, 2.2f); } }; }
        public override void IniciarRun() { for (int i = 0; i < Cuantas; i++) S.CrearNpc("vieja_en_bata", S.Mundo.Caminable(new V2(S.Azar.Entre(-3, 4) * 34f - 17f, S.Azar.Entre(-65f, 82f)))); }
        public override void Tick(float dt)
        {
            foreach (Npc n in S.Npcs)
            {
                n.Espera -= dt; n.TEstado += dt; Monito o = n.Objetivo != 0 ? S.Buscar(n.Objetivo) as Monito : null;
                if (o == null || !o.EnPie || n.TEstado > 11f || V3.Dist(o.Pos, n.Pos) > 26f) { if (n.Objetivo != 0) { n.Objetivo = 0; n.Espera = 7f; } if (n.Espera <= 0f) { Monito m = S.MonitoCerca(n.Pos, 13f, x => S.Mundo.Ve(n.Pos, x.Pos)); if (m != null) { n.Objetivo = m.Id; n.TEstado = 0f; Persecuciones++; } } S.MoverNpc(n, Mate.Dir(S.Tiempo * 0.3f + n.Id), 1.2f); continue; }
                V2 v = o.Pos.XZ - n.Pos.XZ; V2 d = v.Normal; if (!S.Mundo.Ve(n.Pos, o.Pos)) { if ((S.Tick + n.Id) % 8 == 0) S.Mundo.Ruta(n.Pos.XZ, o.Pos.XZ, n.Ruta, ModoRuta.Libre); if (n.Ruta.Count > 0) d = (n.Ruta[0] - n.Pos.XZ).Normal; }
                S.MoverNpc(n, d, Rapidez); if (v.Largo < 1f && n.Espera <= 0f && !n.Tiene("aturdido")) { n.Espera = 1.6f; Chancletazos++; S.Danar(o, n, Dano, "chancletazo"); S.Flop(o, (d * 4f).Con(2f), 1f); }
            }
        }
    }
    /// <summary>Una que no se mueve y tira chancletas a 12 m: tapa el puente.</summary>
    sealed class ChancleteraDePrueba : Modulo
    {
        public V2 Donde = new V2(0, 31); Npc n;
        protected override void AlConectar() { S.AlGolpear += (m, c) => { if (c == n) S.Aturdir(n, 2f); }; }
        public override void IniciarRun() { n = S.CrearNpc("vieja_en_bata", Donde); }
        public override void Tick(float dt) { Monito o = S.MonitoCerca(n.Pos, 12f); n.Objetivo = o != null ? o.Id : 0; n.Espera -= dt; n.Mov.Vel = new V3(0, 0, 0); if (o != null && !n.Tiene("aturdido") && n.Espera <= 0f) { n.Espera = 2.5f; S.Danar(o, n, 4f, "chancletazo"); S.Aturdir(o, 0.5f); } }
    }
    /// <summary>Un auto parado con cuatro asientos, y pasarse cosas de mano en mano.</summary>
    sealed class AutoYManosDePrueba : Modulo
    {
        public Auto A; public int Pasadas; public V2 Donde = new V2(8, 12);
        public override void IniciarRun()
        {
            A = S.CrearAuto(TipoAuto.Uber, Donde, 0f); S.Interactua("uber", A.Pos, 3.6f, 0f, m => m.Mov.Estado == Estado.DePie && Array.IndexOf(A.Asientos, 0) >= 0 ? "Subirse" : null, m => { A.Asientos[Array.IndexOf(A.Asientos, 0)] = m.Id; m.Mov.Estado = Estado.EnAuto; }).Sigue = A.Id;
            foreach (Monito a in S.Monitos) { Monito x = a; Interactuable i = S.Interactua("pasar", x.Pos, 1.5f, 0f, m => m != x && m.ItemActual != "" ? "Pasar " + m.ItemActual : null, m => { string it = m.ItemActual; if (S.Quitar(m, it)) { S.Dar(x, it); Pasadas++; } }); i.Sigue = x.Id; i.Prioridad = -1; }
        }
    }
    /// <summary>Comida y poderes de mentira.</summary>
    sealed class CosasDePrueba : Modulo
    {
        public int Comidas, Poderes;
        public override bool UsarItem(Monito m, string item, ref bool gasta) { if (item != "completo") return false; Comidas++; S.Curar(m, 30f); return true; }
        public override bool UsarPoder(Monito m) { Poderes++; return true; }
    }

    /// <summary>Mide lo que pasa entre él y su Fin en la lista de módulos.</summary>
    sealed class Cronometro : Modulo
    {
        public readonly Stopwatch W = new Stopwatch(); public int N; public long Memoria; public double Peor; public int TickPeor; long t0, m0;
        public void Cero() { W.Reset(); N = 0; Memoria = 0; Peor = 0; }
        public override void Tick(float dt) { m0 = GC.GetAllocatedBytesForCurrentThread(); t0 = W.ElapsedTicks; W.Start(); }
        public sealed class Fin : Modulo { readonly Cronometro c; public Fin(Cronometro c) { this.c = c; } public override void Tick(float dt) { c.W.Stop(); c.N++; c.Memoria += GC.GetAllocatedBytesForCurrentThread() - c.m0; double ms = (c.W.ElapsedTicks - c.t0) * 1000.0 / Stopwatch.Frequency; if (ms > c.Peor) { c.Peor = ms; c.TickPeor = S.Tick; } } }
    }

    static class PruebaAmigos
    {
        /// <summary>Una partida de solo bots.</summary>
        static Sala Solos(int bots, int semilla, IMundo mundo, params Modulo[] mods)
        {
            Sala s = new Sala(mundo, Armar.Fichas(), semilla); foreach (Modulo m in mods) s.Con(m); ModuloAmigos a = new ModuloAmigos(); s.Con(a); for (int i = 0; i < bots; i++) a.AgregarBot();
            s.Empezar(semilla); while (s.Fase == Fase.Intro) s.Avanzar(); return s;
        }
        /// <summary>Un jugador de mentira que camina por una ruta corriendo mientras le queda pila.</summary>
        sealed class Caminante
        {
            readonly Sala s; readonly List<V2> r = new List<V2>(); int i; bool corre = true; ushort seq; public bool Llego { get { return i >= r.Count; } }
            public Caminante(Sala s, V2 a) { this.s = s; Ver.Si(s.Mundo.Ruta(s.MonitoDe(0).Pos.XZ, a, r, ModoRuta.Calle), "hay ruta"); }
            public void Tick()
            {
                Monito m = s.MonitoDe(0); while (i < r.Count && V2.Dist(m.Pos.XZ, r[i]) < 1f) i++; if (Llego) { s.Entrada(0, new Entrada { Seq = ++seq }); return; }
                if (m.Mov.Pila < 5f) corre = false; else if (m.Mov.Pila > 60f) corre = true; V2 d = (r[i] - m.Pos.XZ).Normal; bool salta = m.Vel.XZ.Largo < 1f && s.Tick % 20 < 2; Entrada e = Armar.Ent(d, (corre ? Boton.Correr : 0) | (salta ? Boton.Saltar : 0)); e.Seq = ++seq; s.Entrada(0, e);
            }
        }
        static void SinCurados(Sala s) { foreach (Monito m in s.Monitos) m.Curadera = 20f; }

        [Prueba] static void AmigosSiguenAlJugadorQueCruzaElPueblo()
        {
            for (int sem = 1; sem <= 6; sem++)
            {
                ModuloAmigos a = new ModuloAmigos(); Sala s = Armar.Sala(1, sem, new MundoCiudad(), a); Monito h = s.MonitoDe(0); h.Curadera = 0f; Caminante c = new Caminante(s, new V2(20, 80)); float peor = 0f; int k = 0;
                Armar.Correr(s, 100f, () => { if (c.Llego) return; c.Tick(); if (k++ % 30 == 0 && s.TFase > 25f) { int lejos = 0; foreach (Monito m in s.Monitos) if (V3.Dist(m.Pos, h.Pos) > 55f) lejos++; peor = Math.Max(peor, lejos); } });
                Ver.Si(c.Llego, "el jugador cruzó"); Armar.Correr(s, 12f, () => s.Entrada(0, new Entrada())); int cerca = 0;
                foreach (Monito m in s.Monitos) { Ver.Si(m.EnPie, m.Ficha.Id + " sigue en pie"); if (m == h) continue; if (V3.Dist(m.Pos, h.Pos) < 24f) cerca++; else Console.WriteLine("     semilla " + sem + ": " + m.Ficha.Id + " quedó a " + V3.Dist(m.Pos, h.Pos) + " m en " + m.Pos + " " + a.QueHace(m)); }
                Ver.Si(cerca == s.Monitos.Count - 1, "llegan todos con él: " + cerca + " de " + (s.Monitos.Count - 1)); Ver.Si(peor <= 1f, "nadie se pierde en el camino: " + peor);
            }
        }
        [Prueba] static void AmigosNoSeAmontonanNiTapanAlJugador()
        {
            Sala s = Armar.Sala(1, 3, new MundoCiudad(), new ModuloAmigos()); Monito h = s.MonitoDe(0); int malos = 0, total = 0;
            Armar.Correr(s, 40f, () => { s.Entrada(0, new Entrada()); if (s.TFase < 8f || s.Tick % 15 != 0) return; for (int i = 0; i < s.Monitos.Count; i++) for (int j = 0; j < i; j++) { total++; if (V3.Dist(s.Monitos[i].Pos, s.Monitos[j].Pos) < 0.75f) malos++; } foreach (Monito m in s.Monitos) if (m != h && V2.Dist(m.Pos.XZ, s.Mundo.Lugares[0].Entrada) < 1.2f) malos++; });
            Ver.Si(malos <= total * 0.02f, "encima de otro o en la puerta: " + malos + " de " + total);
        }
        [Prueba] static void AmigosSeCorrenSiElJugadorVieneDerecho()
        {
            Sala s = Armar.Sala(1, 4, null, new ModuloAmigos()); Monito h = s.MonitoDe(0); h.Curadera = 0f; Armar.Correr(s, 6f, () => s.Entrada(0, new Entrada())); Monito a = null; foreach (Monito m in s.Monitos) if (m != h && a == null && m.EnPie) a = m;
            float min = 9f; Armar.Correr(s, 3f, () => { V2 d = (a.Pos.XZ - h.Pos.XZ); s.Entrada(0, Armar.Ent(new V2(0, 0))); }); s.Mandar(h, a.Pos.XZ + new V2(0, -4)); float x0 = a.Pos.X; Armar.Correr(s, 2.2f, () => { s.Entrada(0, Armar.Ent(new V2(0, 1))); min = Math.Min(min, V2.Dist(a.Pos.XZ, h.Pos.XZ)); }); Ver.Si(min > 0.45f, "le hace el quite: pasó a " + min);
        }
        [Prueba] static void AmigosRescatan()
        {
            for (int sem = 1; sem <= 8; sem++)
            {
                Sala s = Armar.Sala(1, sem, new MundoCiudad(), new ModuloAmigos()); Monito h = s.MonitoDe(0); SinCurados(s); Armar.Correr(s, 4f, () => s.Entrada(0, new Entrada())); s.Danar(h, null, 999f, "prueba"); Ver.Si(h.Mov.Estado == Estado.Caido, "cae"); float t0 = s.TFase;
                Armar.Correr(s, 34f, () => s.Entrada(0, new Entrada())); Ver.Si(s.MonitoDe(0) == h && h.EnPie, "semilla " + sem + ": lo levantaron, quedó " + h.Mov.Estado); int r = 0; foreach (Monito m in s.Monitos) r += m.Rescates; Ver.Si(r == 1, "un rescate: " + r);
            }
        }
        [Prueba] static void AmigosEmpujanALaQuePersigueAlJugador()
        {
            int defendidos = 0; for (int sem = 1; sem <= 6; sem++)
            {
                ViejasDePrueba v = new ViejasDePrueba { Cuantas = 0, Rapidez = 4f }; Sala s = Armar.Sala(1, sem, null, v, new ModuloAmigos()); Monito h = s.MonitoDe(0); h.Curadera = 0f; Armar.Correr(s, 5f, () => s.Entrada(0, new Entrada()));
                Npc n = s.CrearNpc("vieja_en_bata", h.Pos.XZ + new V2(9, 0)); n.Objetivo = h.Id; Armar.Correr(s, 9f, () => s.Entrada(0, new Entrada())); if (v.Empujadas > 0) defendidos++;
            }
            Ver.Si(defendidos >= 5, "lo defienden casi siempre: " + defendidos + " de 6");
        }
        [Prueba] static void AmigosLleganSolosALaCasa()
        {
            for (int sem = 1; sem <= 10; sem++)
            {
                RejaDePrueba r = new RejaDePrueba { Llaves = sem % 3 != 0 }; Sala s = Solos(5, sem, new MundoCiudad(), r); bool llaves = false; Quietud q = new Quietud(s); Armar.Correr(s, 300f, () => { q.Mirar(); foreach (Monito m in s.Monitos) llaves |= m.ConLlaves; });
                int ll = 0; string falta = ""; foreach (Monito m in s.Monitos) if (m.Llego) ll++; else falta += " " + m.Ficha.Id + m.Pos + s.Mod<ModuloAmigos>().QueHace(m);
                Ver.Si(ll == s.Monitos.Count, "semilla " + sem + ": llegaron " + ll + " de " + s.Monitos.Count + falta); Ver.Si(!r.Llaves || llaves, "pasaron a buscar las llaves"); Ver.Si(q.Peor < 9f, "nadie se quedó pegado: " + q.Quien + " " + q.Peor + " s");
                Console.WriteLine("     semilla " + sem + ": " + (int)q.Hasta + " s, reja a los " + (int)r.TAbrio + " s, " + r.Minis + " jugadas, peor atasco " + q.Peor.ToString("0.0") + " s (" + q.Quien + ")");
            }
        }
        /// <summary>Mide el mayor rato que alguien pasó queriendo caminar sin moverse.</summary>
        sealed class Quietud
        {
            readonly Sala s; readonly Dictionary<int, V2> pos = new Dictionary<int, V2>(); readonly Dictionary<int, float> t = new Dictionary<int, float>(); public float Peor, Hasta; public string Quien = "";
            public Quietud(Sala s) { this.s = s; }
            public void Mirar() { Hasta = s.TFase; foreach (Monito m in s.Monitos) { V2 p; if (!pos.TryGetValue(m.Id, out p) || V2.Dist(p, m.Pos.XZ) > 1f || !m.EnPie || m.Ent.Mover.Largo < 0.35f || m.Mov.Estado == Estado.Flop) { pos[m.Id] = m.Pos.XZ; t[m.Id] = s.TFase; } else if (s.TFase - t[m.Id] > Peor) { Peor = s.TFase - t[m.Id]; Quien = m.Ficha.Id + " en " + m.Pos + " " + s.Mod<ModuloAmigos>().QueHace(m); } } }
        }
        [Prueba] static void AmigosLleganAunqueLosPersigan()
        {
            int llegaron = 0, total = 0, runs = 0; for (int sem = 1; sem <= 6; sem++)
            {
                ViejasDePrueba v = new ViejasDePrueba { Cuantas = 26, Rapidez = 5.8f, Dano = 24f }; float t = 0f; Sala s = Solos(6, sem, new MundoCiudad(), new RejaDePrueba { Llaves = sem % 2 == 0 }, v); int caidas = 0, muertos = 0; s.AlCaer += (a, b, d) => caidas++; s.AlMorir += (a, b, d) => muertos++; Armar.Correr(s, 400f, () => t = s.TFase); int ll = 0, resc = 0; foreach (Monito m in s.Monitos) { if (m.Llego) ll++; resc += m.Rescates; } llegaron += ll; total += s.Monitos.Count; if (ll > 0) runs++;
                Console.WriteLine("     semilla " + sem + ": " + ll + " de " + s.Monitos.Count + " en " + (int)t + " s, " + caidas + " caídas, " + muertos + " muertos, " + resc + " rescates, " + v.Empujadas + " empujones, " + v.Chancletazos + " chancletazos, " + v.Persecuciones + " persecuciones");
            }
            Ver.Si(runs == 6, "en todas llega alguien: " + runs); Ver.Si(llegaron >= total * 0.6f, "llega la mayoría: " + llegaron + " de " + total);
        }
        [Prueba] static void AmigosAyudanEnLaRejaAlJugador()
        {
            RejaDePrueba r = new RejaDePrueba { Llaves = false }; Sala s = Armar.Sala(1, 5, new MundoCiudad(), r, new ModuloAmigos()); foreach (Monito m in s.Monitos) s.Mandar(m, new V2(m.Id - 3, 84)); Monito h = s.MonitoDe(0); s.Mandar(h, new V2(0, 90.6f)); h.Curadera = 0f;
            Armar.Correr(s, 1f, () => s.Entrada(0, new Entrada())); s.Entrada(0, new Entrada { Botones = Boton.Usar }); s.Avanzar(); Ver.Si(h.Mini == "reja", "el jugador abre: " + h.Aviso); Armar.Correr(s, 12f, () => s.Entrada(0, new Entrada())); Ver.Si(r.Sostuvo >= 2f, "un amigo sostiene la reja");
            int tapan = 0; foreach (Monito m in s.Monitos) if (m != h && m.Mini == "" && V2.Dist(m.Pos.XZ, h.Pos.XZ) < 1.3f) tapan++; Ver.Si(tapan <= 1, "el resto no se amontona: " + tapan);
            s.Mensaje(0, new MensajeCliente { Tipo = "mini", Txt = "reja", A = 5, N = 1f }); Ver.Si(s.Mundo.RejaAbierta(0), "abre"); Armar.Correr(s, 3f, () => s.Entrada(0, new Entrada())); int antes = 0; foreach (Monito m in s.Monitos) if (m.Llego) antes++; Ver.Si(antes <= 1, "esperan al jugador antes de entrar: " + antes);
            Armar.Correr(s, 30f, () => { Monito x = s.MonitoDe(0); if (x != null) s.Entrada(0, Armar.Ent((new V2(0, 108.8f) - x.Pos.XZ).Normal)); }); int ll = 0; foreach (Monito m in s.Monitos) if (m.Llego) ll++; Ver.Si(ll == s.Monitos.Count, "entran todos: " + ll + " de " + s.Monitos.Count);
        }
        [Prueba] static void AmigosNoSeTiranAlRio()
        {
            for (int sem = 1; sem <= 20; sem++)
            {
                Sala s = Armar.Sala(1, sem, new MundoCiudad(), new ModuloAmigos()); foreach (Monito m in s.Monitos) { s.Mandar(m, new V2(40 + m.Id, 31)); m.Curadera = 70f; } Monito h = s.MonitoDe(0); s.Mandar(h, new V2(40, 50)); int mojados = 0; Queue<string> hist = new Queue<string>(); s.AlHerir += (v, q, d, c) => { if (c.Contains("Mapocho")) { mojados++; Console.WriteLine("     al agua: " + ((Monito)v).Ficha.Id + v.Mov.Pos + " " + s.Mod<ModuloAmigos>().QueHace((Monito)v) + " " + v.Mov.Estado + "\n" + string.Join("\n", hist)); } };
                Armar.Correr(s, 60f, () => { s.Entrada(0, new Entrada()); foreach (Monito m in s.Monitos) if (m.Ficha.Id == "kevin") { hist.Enqueue("      " + m.Pos + " v " + m.Vel + " e " + m.Ent.Mover + " " + m.Ent.Botones + " " + m.Mov.Estado); if (hist.Count > 40) hist.Dequeue(); } }); Ver.Si(mojados == 0, "al río: " + mojados); foreach (Monito m in s.Monitos) Ver.Si(V3.Dist(m.Pos, h.Pos) < 30f, "dan la vuelta por el puente: " + m.Ficha.Id + m.Pos);
            }
        }
        [Prueba] static void AmigosComenSiTienenHambre()
        {
            CosasDePrueba c = new CosasDePrueba(); Sala s = Armar.Sala(1, 2, null, c, new ModuloAmigos()); Monito a = null; foreach (Monito m in s.Monitos) if (m.Jugador < 0) a = m; a.Vida = 40f; s.Dar(a, "llavero"); s.Dar(a, "completo"); Armar.Correr(s, 8f, () => s.Entrada(0, new Entrada())); Ver.Si(c.Comidas == 1 && a.Vida >= 69f && !a.TieneItem("completo"), "se comió el completo: " + a.Vida); Armar.Correr(s, 8f, () => s.Entrada(0, new Entrada())); Ver.Si(c.Comidas == 1, "no insiste");
        }
        [Prueba] static void AmigosRodeanLaCalleDondeHayUna()
        {
            int cerca = 0, total = 0; for (int sem = 1; sem <= 6; sem++)
            {
                ViejasDePrueba v = new ViejasDePrueba { Cuantas = 0 }; Sala s = Solos(5, sem, new MundoCiudad(), new RejaDePrueba { Llaves = false }, v); foreach (Monito m in s.Monitos) s.Mandar(m, new V2(17, -98 + m.Id)); Npc n = s.CrearNpc("vieja_en_bata", new V2(17, -45)); n.Espera = 999f;      // no ataca: solo está ahí
                HashSet<int> pasaron = new HashSet<int>(); Armar.Correr(s, 200f, () => { foreach (Monito m in s.Monitos) if (V3.Dist(m.Pos, n.Pos) < 7f) pasaron.Add(m.Id); }); foreach (Monito m in s.Monitos) Ver.Si(m.Llego, m.Ficha.Id + " llega igual"); cerca += pasaron.Count; total += s.Monitos.Count;
            }
            Ver.Si(cerca <= total * 0.2f, "se le arriman pocos: " + cerca + " de " + total);
        }
        [Prueba] static void AmigosSeAtrevenSiUnaTapaElPaso()
        {
            for (int sem = 1; sem <= 6; sem++)
            {
                ModuloAmigos a = new ModuloAmigos(); Sala s = Armar.Sala(1, sem, new MundoCiudad(), new ChancleteraDePrueba(), a); Monito h = s.MonitoDe(0); foreach (Monito m in s.Monitos) s.Mandar(m, new V2(17, m.Id)); s.Mandar(h, new V2(0, 68));
                Armar.Correr(s, 70f, () => s.Entrada(0, new Entrada())); foreach (Monito m in s.Monitos) Ver.Si(V3.Dist(m.Pos, h.Pos) < 30f, "semilla " + sem + ": " + m.Ficha.Id + " cruza igual, quedó en " + m.Pos + " " + a.QueHace(m));
            }
        }
        [Prueba] static void AmigosSeSubenAlAutoPeroCedenElCupo()
        {
            AutoYManosDePrueba u = new AutoYManosDePrueba(); Sala s = Armar.Sala(1, 5, null, u, new ModuloAmigos()); while (s.Monitos.Count > 5) s.Monitos.RemoveAt(5); Monito h = s.MonitoDe(0); Ver.Si(s.Monitos.Count >= 4, "hay grupo");
            Armar.Correr(s, 6f, () => s.Entrada(0, new Entrada())); int antes = 0; foreach (int i in u.A.Asientos) if (i != 0) antes++; Ver.Si(antes == 0, "nadie se sube antes que el jugador: " + antes);
            s.Mandar(h, u.Donde + new V2(1, 0)); Armar.Correr(s, 1f, () => s.Entrada(0, new Entrada { Botones = s.Tick % 9 == 0 ? Boton.Usar : Boton.Nada })); Ver.Si(h.Mov.Estado == Estado.EnAuto, "el jugador sí"); Armar.Correr(s, 8f, () => s.Entrada(0, new Entrada())); int n = 0; foreach (int i in u.A.Asientos) if (i != 0) n++; Ver.Si(n == Math.Min(4, s.Monitos.Count), "y el resto con él: " + n);
        }
        [Prueba] static void AmigosPasanComidaAlQueAndaMal()
        {
            AutoYManosDePrueba u = new AutoYManosDePrueba { Donde = new V2(120, 0) }; Sala s = Armar.Sala(1, 4, null, u, new ModuloAmigos()); Monito h = s.MonitoDe(0), a = null; foreach (Monito m in s.Monitos) if (m != h && a == null) a = m; h.Vida = 30f; s.Dar(a, "pelota"); s.Dar(a, "hamburguesa");
            Armar.Correr(s, 15f, () => s.Entrada(0, new Entrada())); Ver.Si(u.Pasadas == 1 && h.TieneItem("hamburguesa") && a.TieneItem("pelota"), "le pasó la hamburguesa: " + u.Pasadas);
        }
        sealed class AsesorSi : IAsesorPoder { public bool ConvieneUsar(Monito m) { return true; } public float RumboPoder(Monito m) { return m.Rumbo; } }
        [Prueba] static void AmigosUsanSuPoderCuandoLesDicen()
        {
            CosasDePrueba c = new CosasDePrueba(); ModuloAmigos a = new ModuloAmigos { Asesor = new AsesorSi() }; Sala s = Armar.Sala(1, 2, null, c, a); Armar.Correr(s, 6f, () => s.Entrada(0, new Entrada())); Ver.Si(c.Poderes == s.Monitos.Count - 1, "cada uno una vez y a esperar la recarga: " + c.Poderes);
            c = new CosasDePrueba(); s = Armar.Sala(1, 2, null, c, new ModuloAmigos()); Armar.Correr(s, 6f, () => s.Entrada(0, new Entrada())); Ver.Si(c.Poderes == 0, "sin motivo no lo gastan: " + c.Poderes);
        }
        [Prueba] static void AmigosHablanSinSpam()
        {
            Sala s = Armar.Sala(1, 6, new MundoCiudad(), new ModuloAmigos()); foreach (Monito m in s.Monitos) m.Ficha.Frases.AddRange(new[] { "a", "b", "c", "d" }); int n = 0; float ult = -9f, min = 99f; Armar.Correr(s, 120f, () => { foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Decir) { n++; min = Math.Min(min, s.TFase - ult); ult = s.TFase; } s.Entrada(0, new Entrada()); });
            Ver.Si(n >= 8 && n <= 45, "globos en 2 minutos: " + n); Ver.Si(min > 0.8f, "uno a la vez: " + min);
        }
        [Prueba] static void AmigosSeVenVivosCuandoElJugadorEspera()
        {
            ModuloAmigos a = new ModuloAmigos(); Sala s = Armar.Sala(1, 9, new MundoCiudad(), a); int pajarean = 0; Dictionary<int, float> metros = new Dictionary<int, float>(); Armar.Correr(s, 6f, () => s.Entrada(0, new Entrada())); foreach (Monito m in s.Monitos) metros[m.Id] = m.Metros;
            Armar.Correr(s, 60f, () => { s.Entrada(0, new Entrada()); foreach (Monito m in s.Monitos) if (a.QueHace(m) == "Pajarear") pajarean++; }); int movidos = 0; foreach (Monito m in s.Monitos) if (m.Jugador < 0) { if (m.Metros - metros[m.Id] > 3f) movidos++; Ver.Si(V3.Dist(m.Pos, s.MonitoDe(0).Pos) < 45f, "no se van lejos: " + m.Ficha.Id + V3.Dist(m.Pos, s.MonitoDe(0).Pos)); }
            Ver.Si(pajarean > 60, "alguno se queda mirando algo: " + pajarean); Ver.Si(movidos == s.Monitos.Count - 1, "nadie es estatua: " + movidos);
        }
        [Prueba] static void AmigoTomaElMandoSiElJugadorSeVa()
        {
            ModuloAmigos a = new ModuloAmigos(); Sala s = Armar.Sala(2, 3, new MundoCiudad(), a); Monito m = s.MonitoDe(1); Ver.Si(a.QueHace(m) == "", "lo maneja una persona"); s.Asientos[1].Conectado = false; Armar.Correr(s, 4f, () => s.Entrada(0, Armar.Ent(new V2(0, 1)))); Ver.Si(a.QueHace(m) != "" && m.Metros > 2f, "se cayó de la red y sigue solo: " + a.QueHace(m)); s.Salir(1); Armar.Correr(s, 1f); Ver.Si(m.Jugador < 0 && a.QueHace(m) != "", "se fue y sigue"); 
        }
        [Prueba] static void SlotDeLaIA()
        {
            Sala s = Armar.Sala(1, 3); Monito a = null; foreach (Monito m in s.Monitos) if (m.Jugador < 0) a = m; int visto = 0; s.AlMensaje += (slot, x) => visto = slot; s.Mensaje(Sala.SlotDe(a), new MensajeCliente { Tipo = "mini" }); Ver.Si(visto == Sala.SlotDe(a) && s.MonitoDe(visto) == a, "el mensaje llega con su slot"); Ver.Si(s.MonitoDe(-1) == null, "-1 no es nadie"); Ver.Si(Sala.SlotDe(s.MonitoDe(0)) == 0, "jugador");
            int n = s.Eventos.Count; s.Emitir(new Evento { Tipo = TipoEvento.Mini, Para = -1 }); Ver.Si(s.Eventos.Count == n, "no le abre el minijuego a todos"); s.Emitir(new Evento { Tipo = TipoEvento.Mini, Para = 0 }); Ver.Si(s.Eventos.Count == n + 1, "al jugador sí");
        }
        [Prueba] static void BotsDelLobby()
        {
            ModuloAmigos a = new ModuloAmigos(); Sala s = new Sala(new MundoPlano(), Armar.Fichas(), 5); s.Con(a); s.Entrar("Yo"); for (int i = 0; i < 9; i++) s.Mensaje(0, new MensajeCliente { Tipo = "bot", A = 1 }); Ver.Si(s.Jugadores == 8, "se llena: " + s.Jugadores); HashSet<string> nom = new HashSet<string>(), fic = new HashSet<string>(); foreach (Asiento x in s.Asientos) { nom.Add(x.Nombre); fic.Add(x.Ficha); Ver.Si(x.Slot == 0 || x.EsBot && x.Listo, "bot listo"); } Ver.Si(nom.Count == 8 && fic.Count == 8, "sin repetir");
            string suya = s.Asientos[3].Ficha, mia = s.Asientos[0].Ficha; s.Mensaje(0, new MensajeCliente { Tipo = "elegir", Txt = suya }); Ver.Si(s.Asientos[0].Ficha == suya && s.Asientos[3].Ficha == mia, "el bot cede su amigo"); int slot = s.Entrar("Otro"); Ver.Si(slot >= 0 && !s.Asientos[slot].EsBot && s.Jugadores == 8, "un bot deja el puesto"); s.Mensaje(slot, new MensajeCliente { Tipo = "bot", A = 0 }); Ver.Si(s.Jugadores == 8, "solo el anfitrión"); s.Mensaje(0, new MensajeCliente { Tipo = "bot", A = 0 }); Ver.Si(s.Jugadores == 7, "saca uno");
            s.Empezar(5); while (s.Fase == Fase.Intro) s.Avanzar(); int solos = 0; foreach (Monito m in s.Monitos) if (a.LoManejaLaIA(m)) solos++; Ver.Si(solos == s.Monitos.Count - 2, "los bots los mueve la IA: " + solos);
        }
        [Prueba] static void CaracterSaleDeLaFicha()
        {
            Caracter l = Caracter.De(new FichaJugable { Id = "lillo", NpcPrioridad = "rescatar", Labia = 4 }), p = Caracter.De(new FichaJugable { Id = "prato", NpcPrioridad = "huir", Velocidad = 5, Aguante = 4 }), x = Caracter.De(new FichaJugable { Id = "nadie", NpcPrioridad = "???" });
            Ver.Si(l.Rescate > p.Rescate && l.EntraUltimo && l.Sigue == "perdido", "Lillo cuenta a todos"); Ver.Si(p.Miedo > l.Miedo && p.Adelanto > 8f, "Prato va adelante y arranca"); Ver.Si(x.Cerca > 1f && x.HablaCada > 5f, "ficha rara no rompe nada");
        }
        [Prueba] static void SieteAmigosEnMenosDeUnMilisegundo()
        {
            foreach (bool ciudad in new[] { false, true })
            {
                Cronometro c = new Cronometro(); Sala s = Armar.Sala(1, 11, ciudad ? new MundoCiudad() : (IMundo)new MundoPlano(), new ViejasDePrueba { Cuantas = 12, Dano = 5f }, c, new ModuloAmigos(), new Cronometro.Fin(c)); while (s.Monitos.Count > 8) s.Monitos.RemoveAt(8); for (int i = s.Monitos.Count; i < 8; i++) s.NuevoMonito(s.Fichas.Jugables[i]); foreach (Monito m in s.Monitos) s.Mandar(m, new V2(17 + m.Id % 3, -90 + m.Id));
                Caminante h = new Caminante(s, new V2(20, 80)); Armar.Correr(s, 10f, h.Tick); c.Cero(); Armar.Correr(s, 60f, h.Tick); Stopwatch w = c.W; int n = c.N; long mem = c.Memoria; double peor = c.Peor;
                double ms = w.Elapsed.TotalMilliseconds / n; Console.WriteLine("     " + (ciudad ? "ciudad" : "plano") + ": " + ms.ToString("0.000") + " ms por tick, peor " + peor.ToString("0.00") + ", " + mem / n + " bytes por tick"); Ver.Si(ms < 1.0, "7 amigos bajo 1 ms: " + ms); Ver.Si(mem / n < 400, "casi sin memoria: " + mem / n);
            }
        }
    }
}
