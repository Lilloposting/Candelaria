using System;
using System.Collections.Generic;
using System.Diagnostics;

namespace Cande.Pruebas
{
    /// <summary>Rejas mínimas que cumplen el contrato: minijuego por mensaje, abrir, sostener y acostarse.</summary>
    sealed class RejaDePrueba : Modulo
    {
        public int Minis, Abiertas; public float Sostuvo;
        protected override void AlConectar()
        {
            S.AlMensaje += (slot, x) =>
            {
                if (x.Tipo != "mini") return; Monito m = S.MonitoDe(slot); if (m == null || m.Mini != "reja") return; Minis++; if (x.N == 0.5f) return; m.Mini = ""; if (x.N != 1f) return;
                for (int i = 0; i < S.Mundo.Casas.Count; i++) if (V2.Dist(m.Pos.XZ, S.Mundo.Casas[i].Reja) < 4f) { S.Mundo.AbrirReja(i, true); Abiertas++; }
            };
        }
        public override void IniciarRun()
        {
            for (int k = 0; k < S.Mundo.Casas.Count; k++)
            {
                CasaAmigo c = S.Mundo.Casas[k]; int i = k; if (c.Afuera) continue; V3 p = (c.Reja + Mate.Dir(c.RumboReja) * 0.8f).Con(0);
                S.Interactua("reja", p, 1.9f, 0f, m => S.Mundo.RejaAbierta(i) || Quien(c) != null ? null : "Abrir la reja", m => m.Mini = "reja").LugarId = c.Id;
                S.Interactua("sostener", p, 2.2f, 2f, m => Quien(c) != null && Quien(c) != m ? "Sostener la reja" : null, m => Sostuvo += 2f).LugarId = c.Id;
                S.Interactua("puerta", c.Entrada.Con(0), 2f, 0f, m => "Acostarse", m => { if (S.PuedeDormir(m)) S.Llegar(m, "casa:" + c.Apodo); }).LugarId = c.Id;
            }
        }
        Monito Quien(CasaAmigo c) { foreach (Monito m in S.Monitos) if (m.Mini == "reja" && V2.Dist(m.Pos.XZ, c.Reja) < 4f) return m; return null; }
    }
    /// <summary>Bancas, tiendas y lucas botadas. Cada lugar cuenta como parada.</summary>
    sealed class LugaresDePrueba : Modulo
    {
        public int Lucas = 9, Ventas, Recogidas;
        protected override void AlConectar() { S.AlMensaje += (slot, x) => { Monito m = S.MonitoDe(slot), q = S.Buscar(x.A) as Monito; int n = (int)x.N; if (x.Tipo == "pasar_plata" && m != null && q != null && S.Pagar(m, n)) S.DarPlata(q, n); }; }
        public override void IniciarRun()
        {
            int k = 0; foreach (V3 b in S.Mundo.Bancas) { V3 p = b; string id = "banca" + k++; S.Interactua("banca", p, 1.9f, 0f, m => m.Mov.Estado == Estado.DePie ? "Sentarse" : null, m => { m.Mov.Estado = Estado.Sentado; S.Parada(m, id); }).LugarId = id; }
            foreach (V2 t in new[] { new V2(34, -12.6f), new V2(-17, -51), new V2(-51, 17), new V2(51, 51), new V2(-85, -17), new V2(17, 85) }) { string id = "tienda" + k++; V2 q = S.Mundo.Caminable(t); S.Interactua("tienda", q.Con(0), 2.2f, 0f, m => "Comprar", m => { if (S.Pagar(m, 2)) { Ventas++; S.Curar(m, 30f); S.Despabilar(m, 15f); S.Parada(m, id); } }).LugarId = id; }
            for (int i = 0; i < Lucas; i++) { V2 q = S.Mundo.PuntoCalle(S.Azar, new V2(0, 0), 10f, 110f); if (S.Mundo.SoloAuto(q.X, q.Z)) continue; Objeto o = S.CrearObjeto(TipoObjeto.Item, q.Con(0), -1f, 0, Cosas.Lucas); o.Cantidad = S.Azar.Entre(1, 4); }
        }
        public override void Tick(float dt)
        {
            foreach (Monito m in S.Monitos) if (m.Mov.Estado == Estado.Sentado && (m.Ent.Mover.Largo2 > 0.2f || m.Apreto(Boton.Saltar))) m.Mov.Estado = Estado.DePie;
            foreach (Objeto o in S.Objetos) { if (o.Borrar || o.Dueno == -77 || o.Tipo != TipoObjeto.Item) continue; Objeto x = o; bool ya = false; foreach (Interactuable i in S.Interactuables) ya |= i.Sigue == o.Id; if (ya) continue; S.Interactua("recoger", o.Pos, 1.6f, 0f, m => x.Borrar ? null : "Recoger", m => { if (S.Recoger(m, x)) Recogidas++; }).Sigue = o.Id; }
        }
    }
    /// <summary>Uber sin sorpresas: cobra 5, llega en 8 s, espera un rato y deja en la reja; si la casa queda fuera del mapa, ahí termina la noche.</summary>
    sealed class UberDePrueba : Modulo
    {
        public int Pedidos; Auto a; CasaAmigo c; float t; int fase; Interactuable x; Monito quien;
        protected override void AlConectar() { S.AlMensaje += (slot, m) => { Monito q = S.MonitoDe(slot); if (m.Tipo != "uber" || q == null || fase != 0 || S.Mundo.BuscarCasa(m.Txt) == null || !S.Pagar(q, Reglas.UberLucas)) return; quien = q; c = S.Mundo.BuscarCasa(m.Txt); Pedidos++; fase = 1; t = 8f; }; }
        public override void Tick(float dt)
        {
            if (fase == 0) return; t -= dt; if (t > 0f) return;
            if (fase == 1) { a = S.CrearAuto(TipoAuto.Uber, S.Mundo.Caminable(quien.Pos.XZ + new V2(4, 3)), 0f); x = S.Interactua("uber", a.Pos, 3f, 0f, m => m.Mov.Estado == Estado.DePie && Array.IndexOf(a.Asientos, 0) >= 0 ? "Subirse" : null, m => { a.Asientos[Array.IndexOf(a.Asientos, 0)] = m.Id; m.Mov.Estado = Estado.EnAuto; }); x.Sigue = a.Id; fase = 2; t = 9f; return; }
            if (fase == 2) { x.Borrar = true; fase = 3; t = 6f; return; }
            foreach (int id in a.Asientos) { Monito m = S.Buscar(id) as Monito; if (m == null) continue; m.Mov.Estado = Estado.DePie; if (c.Afuera) S.Llegar(m, "casa:" + c.Apodo); else S.Mandar(m, c.Reja + Mate.Dir(c.RumboReja) * 3f); }
            a.Borrar = true; fase = 0;
        }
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
        public override bool UsarItem(Monito m, string item, ref bool gasta) { if (item != "completo" && item != "curita") return false; Comidas++; S.Curar(m, 30f); return true; }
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
            Sala s = new Sala(mundo, Armar.Fichas(), semilla); foreach (Modulo m in mods) s.Con(m); ModuloAmigos a = new ModuloAmigos { Locura = 0f }; s.Con(a); for (int i = 0; i < bots; i++) a.AgregarBot();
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
                ModuloAmigos a = new ModuloAmigos { Locura = 0f }; Sala s = Armar.Sala(1, sem, new MundoCiudad(), a); Monito h = s.MonitoDe(0); h.Curadera = 0f; Caminante c = new Caminante(s, new V2(20, 80)); float peor = 0f; int k = 0;
                Armar.Correr(s, 100f, () => { if (c.Llego) return; c.Tick(); if (k++ % 30 == 0 && s.TFase > 25f) { int lejos = 0; foreach (Monito m in s.Monitos) if (V3.Dist(m.Pos, h.Pos) > 55f) lejos++; peor = Math.Max(peor, lejos); } });
                Ver.Si(c.Llego, "el jugador cruzó"); Armar.Correr(s, 12f, () => s.Entrada(0, new Entrada())); int cerca = 0;
                foreach (Monito m in s.Monitos) { Ver.Si(m.EnPie, m.Ficha.Id + " sigue en pie: " + m.Mov.Estado + " " + m.Donde + " sueño " + m.Sueno + " vida " + m.Vida + " semilla " + sem + " " + a.QueHace(m)); if (m == h) continue; if (V3.Dist(m.Pos, h.Pos) < 24f) cerca++; else Console.WriteLine("     semilla " + sem + ": " + m.Ficha.Id + " quedó a " + V3.Dist(m.Pos, h.Pos) + " m en " + m.Pos + " " + a.QueHace(m)); }
                Ver.Si(cerca == s.Monitos.Count - 1, "llegan todos con él: " + cerca + " de " + (s.Monitos.Count - 1)); Ver.Si(peor <= 1f, "nadie se pierde en el camino: " + peor);
            }
        }
        [Prueba] static void AmigosNoSeAmontonanNiTapanAlJugador()
        {
            Sala s = Armar.Sala(1, 3, new MundoCiudad(), new ModuloAmigos { Locura = 0f }); Monito h = s.MonitoDe(0); int malos = 0, total = 0;
            Armar.Correr(s, 40f, () => { s.Entrada(0, new Entrada()); if (s.TFase < 8f || s.Tick % 15 != 0) return; for (int i = 0; i < s.Monitos.Count; i++) for (int j = 0; j < i; j++) { total++; if (V3.Dist(s.Monitos[i].Pos, s.Monitos[j].Pos) < 0.75f) malos++; } foreach (Monito m in s.Monitos) if (m != h && V2.Dist(m.Pos.XZ, s.Mundo.Lugares[0].Entrada) < 1.2f) malos++; });
            Ver.Si(malos <= total * 0.02f, "encima de otro o en la puerta: " + malos + " de " + total);
        }
        [Prueba] static void AmigosSeCorrenSiElJugadorVieneDerecho()
        {
            Sala s = Armar.Sala(1, 4, null, new ModuloAmigos { Locura = 0f }); Monito h = s.MonitoDe(0); h.Curadera = 0f; Armar.Correr(s, 6f, () => s.Entrada(0, new Entrada())); Monito a = null; foreach (Monito m in s.Monitos) if (m != h && a == null && m.EnPie) a = m;
            float min = 9f; Armar.Correr(s, 3f, () => { V2 d = (a.Pos.XZ - h.Pos.XZ); s.Entrada(0, Armar.Ent(new V2(0, 0))); }); s.Mandar(h, a.Pos.XZ + new V2(0, -4)); float x0 = a.Pos.X; Armar.Correr(s, 2.2f, () => { s.Entrada(0, Armar.Ent(new V2(0, 1))); min = Math.Min(min, V2.Dist(a.Pos.XZ, h.Pos.XZ)); }); Ver.Si(min > 0.45f, "le hace el quite: pasó a " + min);
        }
        [Prueba] static void AmigosRescatan()
        {
            for (int sem = 1; sem <= 8; sem++)
            {
                Sala s = Armar.Sala(1, sem, new MundoCiudad(), new ModuloAmigos { Locura = 0f }); Monito h = s.MonitoDe(0); SinCurados(s); Armar.Correr(s, 4f, () => s.Entrada(0, new Entrada())); s.Danar(h, null, 999f, "prueba"); Ver.Si(h.Mov.Estado == Estado.Caido, "cae"); float t0 = s.TFase;
                Armar.Correr(s, 34f, () => s.Entrada(0, new Entrada())); Ver.Si(s.MonitoDe(0) == h && h.EnPie, "semilla " + sem + ": lo levantaron, quedó " + h.Mov.Estado); int r = 0; foreach (Monito m in s.Monitos) r += m.Rescates; Ver.Si(r == 1, "un rescate: " + r);
            }
        }
        [Prueba] static void AmigosEmpujanALaQuePersigueAlJugador()
        {
            int defendidos = 0; for (int sem = 1; sem <= 6; sem++)
            {
                ViejasDePrueba v = new ViejasDePrueba { Cuantas = 0, Rapidez = 4f }; Sala s = Armar.Sala(1, sem, null, v, new ModuloAmigos { Locura = 0f }); Monito h = s.MonitoDe(0); h.Curadera = 0f; Armar.Correr(s, 5f, () => s.Entrada(0, new Entrada()));
                Npc n = s.CrearNpc("vieja_en_bata", h.Pos.XZ + new V2(9, 0)); n.Objetivo = h.Id; Armar.Correr(s, 9f, () => s.Entrada(0, new Entrada())); if (v.Empujadas > 0) defendidos++;
            }
            Ver.Si(defendidos >= 5, "lo defienden casi siempre: " + defendidos + " de 6");
        }
        static Modulo[] Noche(params Modulo[] mas) { List<Modulo> l = new List<Modulo> { new RejaDePrueba(), new LugaresDePrueba(), new UberDePrueba() }; l.AddRange(mas); return l.ToArray(); }
        [Prueba] static void AmigosSolosPaseanYSeVanAAcostar()
        {
            int casas = 0, suyas = 0, total = 0, lejos = 0; float min = 1e9f, max = 0f; for (int sem = 1; sem <= 12; sem++)
            {
                Sala s = Solos(6, sem, new MundoCiudad(), Noche()); Quietud q = new Quietud(s); Armar.Correr(s, 780f, q.Mirar); string z = "";
                foreach (Monito m in s.Monitos)
                {
                    total++; Ver.Si(m.Llego, "semilla " + sem + ": terminó la noche de " + m.Ficha.Id + m.Pos + s.Mod<ModuloAmigos>().QueHace(m)); bool casa = m.Donde.StartsWith("casa:"); if (casa) { casas++; CasaAmigo k = s.Mundo.BuscarCasa(m.Donde.Substring(5)); if (k.Lejos || k.Afuera) lejos++; if (k.Apodo == m.Ficha.Id) suyas++; }
                    z += " " + m.Ficha.Id + "→" + (m.Donde == "" ? "calle" : m.Donde) + "(" + m.Paradas.Count + ")";
                }
                min = Math.Min(min, q.Hasta); max = Math.Max(max, q.Hasta); Console.WriteLine("     semilla " + sem + ": " + (int)q.Hasta + " s, peor atasco " + q.Peor.ToString("0.0") + " s (" + q.Quien + ")" + z); Ver.Si(q.Peor < 9f, "nadie se quedó pegado: " + q.Quien + " " + q.Peor + " s");
            }
            Console.WriteLine("     en casas " + casas + " de " + total + ", en la suya " + suyas + ", lejos en Uber " + lejos + ", entre " + (int)min + " y " + (int)max + " s"); Ver.Si(casas >= total * 0.85f, "casi todos duermen en una casa: " + casas + " de " + total); Ver.Si(suyas >= total * 0.3f, "varios en la suya: " + suyas); Ver.Si(lejos > 0, "alguno llega lejos en Uber"); Ver.Si(min > 90f, "no se van corriendo a acostar: " + min);
        }
        /// <summary>Mide el mayor rato que alguien pasó queriendo caminar sin moverse.</summary>
        sealed class Quietud
        {
            readonly Sala s; readonly Dictionary<int, V2> pos = new Dictionary<int, V2>(); readonly Dictionary<int, float> t = new Dictionary<int, float>(); public float Peor, Hasta; public string Quien = "";
            public Quietud(Sala s) { this.s = s; }
            public void Mirar() { Hasta = s.TFase; foreach (Monito m in s.Monitos) { V2 p; if (!pos.TryGetValue(m.Id, out p) || V2.Dist(p, m.Pos.XZ) > 1f || !m.EnPie || m.Ent.Mover.Largo < 0.35f || m.Mov.Estado == Estado.Flop) { pos[m.Id] = m.Pos.XZ; t[m.Id] = s.TFase; } else if (s.TFase - t[m.Id] > Peor) { Peor = s.TFase - t[m.Id]; Quien = m.Ficha.Id + " en " + m.Pos + " " + s.Mod<ModuloAmigos>().QueHace(m); } } }
        }
        [Prueba] static void AmigosTerminanBienAunqueLosPersigan()
        {
            int bien = 0, total = 0; for (int sem = 1; sem <= 6; sem++)
            {
                ViejasDePrueba v = new ViejasDePrueba { Cuantas = 14, Rapidez = 5.8f, Dano = 20f }; float t = 0f; Sala s = Solos(6, sem, new MundoCiudad(), Noche(v)); int caidas = 0; s.AlCaer += (a, b, d) => caidas++; Armar.Correr(s, 780f, () => t = s.TFase); int ll = 0, resc = 0; foreach (Monito m in s.Monitos) { if (m.Donde.StartsWith("casa:")) ll++; resc += m.Rescates; } bien += ll; total += s.Monitos.Count;
                Console.WriteLine("     semilla " + sem + ": " + ll + " de " + s.Monitos.Count + " en " + (int)t + " s, " + caidas + " caídas, " + resc + " rescates, " + v.Empujadas + " empujones, " + v.Chancletazos + " chancletazos, " + v.Persecuciones + " persecuciones");
            }
            Ver.Si(bien >= total * 0.55f, "la mayoría duerme en una casa: " + bien + " de " + total);
        }
        [Prueba] static void AmigosAyudanEnLaRejaAlJugadorYSeAcuestanConEl()
        {
            RejaDePrueba r = new RejaDePrueba(); Sala s = Armar.Sala(2, 5, new MundoCiudad(), r, new ModuloAmigos { Locura = 0f }); CasaAmigo c = s.Mundo.BuscarCasa("abdo"); foreach (Monito m in s.Monitos) { s.Mandar(m, new V2(m.Id - 3, 84)); m.Sueno = 45f; } Monito h = s.MonitoDe(0), otro = s.MonitoDe(1); s.Mandar(h, c.Reja + new V2(0, -1.4f)); s.Mandar(otro, new V2(-60, -100)); h.Curadera = 0f; int ias = s.Monitos.Count - 2;
            Action quietos = () => { s.Entrada(0, new Entrada()); s.Entrada(1, new Entrada()); }; Armar.Correr(s, 1f, quietos); s.Entrada(0, new Entrada { Botones = Boton.Usar }); s.Avanzar(); Ver.Si(h.Mini == "reja", "el jugador abre: " + h.Aviso); Armar.Correr(s, 12f, quietos); Ver.Si(r.Sostuvo >= 2f, "un amigo sostiene la reja");
            int tapan = 0; foreach (Monito m in s.Monitos) if (m != h && m.Mini == "" && V2.Dist(m.Pos.XZ, h.Pos.XZ) < 1.3f) tapan++; Ver.Si(tapan <= 1, "el resto no se amontona: " + tapan);
            s.Mensaje(0, new MensajeCliente { Tipo = "mini", Txt = "reja", A = 5, N = 1f }); Ver.Si(s.Mundo.RejaAbierta(c.Indice), "abre"); Armar.Correr(s, 3f, quietos); foreach (Monito m in s.Monitos) Ver.Si(!m.Llego, "nadie se acuesta antes que el jugador: " + m.Ficha.Id);
            Armar.Correr(s, 6f, () => { s.Entrada(0, Armar.Ent((c.Entrada - h.Pos.XZ).Normal, s.Tick % 9 == 0 ? Boton.Usar : Boton.Nada)); s.Entrada(1, new Entrada()); }); Ver.Si(h.Donde == "casa:abdo", "el jugador durmió: " + h.Donde + h.Pos); Armar.Correr(s, 40f, () => s.Entrada(1, new Entrada())); int ll = 0; foreach (Monito m in s.Monitos) if (m != h && m.Donde == "casa:abdo") ll++; Ver.Si(ll == ias, "se quedan todos donde Abdo: " + ll + " de " + ias);
        }
        [Prueba] static void AmigosAbrenSiElJugadorEsperaEnLaReja()
        {   // forzada son cinco aciertos seguidos: a veces se les va toda la espera fallando, pero casi siempre la abren
            int abren = 0; for (int sem = 1; sem <= 10; sem++) { RejaDePrueba r = new RejaDePrueba(); Sala s = Armar.Sala(1, sem, new MundoCiudad(), r, new ModuloAmigos { Locura = 0f }); CasaAmigo c = s.Mundo.BuscarCasa("abdo"); foreach (Monito m in s.Monitos) s.Mandar(m, new V2(m.Id - 3, 86)); s.Mandar(s.MonitoDe(0), c.Reja + new V2(1.5f, -2f)); Armar.Correr(s, 100f, () => s.Entrada(0, new Entrada())); if (s.Mundo.RejaAbierta(c.Indice)) abren++; Ver.Si(r.Minis > 0, "semilla " + sem + ": por lo menos lo intentan"); }
            Ver.Si(abren >= 8, "la abren ellos en vez de quedarse mirando: " + abren + " de 10");
        }
        [Prueba] static void AmigosDespiertanAlQueCabecea()
        {
            for (int sem = 1; sem <= 6; sem++) { Sala s = Armar.Sala(1, sem, new MundoCiudad(), new ModuloAmigos { Locura = 0f }); Monito h = s.MonitoDe(0); Armar.Correr(s, 5f, () => s.Entrada(0, new Entrada())); s.Cabecear(h); Ver.Si(h.Mov.Estado == Estado.Durmiendo, "cabecea"); Armar.Correr(s, 13f, () => s.Entrada(0, new Entrada())); Ver.Si(h.EnPie && s.MonitoDe(0) == h && h.Sueno < 80f, "semilla " + sem + ": lo despiertan, quedó " + h.Mov.Estado); }
        }
        [Prueba] static void AmigoAyudaALlevarACaballito()
        {
            for (int sem = 1; sem <= 6; sem++)
            {
                Sala s = Armar.Sala(1, sem, null, new ModuloAmigos { Locura = 0f }); Monito h = s.MonitoDe(0), a = null; h.Curadera = 20f; foreach (Monito m in s.Monitos) if (m != h) a = m; Armar.Correr(s, 4f, () => s.Entrada(0, new Entrada())); s.Terminar(a, ""); a.Mov.Estado = Estado.Durmiendo; s.Mandar(a, h.Pos.XZ + new V2(1, 0)); Ver.Si(s.Cargar(h, a), "el jugador lo toma"); Armar.Correr(s, 7f, () => s.Entrada(0, new Entrada())); Ver.Si(s.Cargadores(a) == 2, "semilla " + sem + ": un amigo le ayuda");
                float z = a.Pos.Z; ushort q = 0; Armar.Correr(s, 14f, () => s.Entrada(0, new Entrada { Seq = ++q, Mover = new V2(0, 1) })); Ver.Si(s.Cargadores(a) == 2 && a.Pos.Z - z > 28f, "semilla " + sem + ": van juntos sin que se les caiga: " + s.Cargadores(a) + ", " + (a.Pos.Z - z) + " m");
            }
        }
        [Prueba] static void AmigosSolosLlevanAlBotadoAUnaCasa()
        {
            int salvados = 0; for (int sem = 1; sem <= 6; sem++)
            {
                Sala s = Solos(4, sem, new MundoCiudad(), Noche()); Monito a = s.Monitos[0]; foreach (Monito m in s.Monitos) { s.Mandar(m, new V2(-3 + m.Id, 80)); m.Sueno = 50f; } s.Terminar(a, ""); a.Mov.Estado = Estado.Durmiendo; Armar.Correr(s, 150f); if (a.Donde.StartsWith("casa:")) salvados++; else Console.WriteLine("     semilla " + sem + ": quedó en " + a.Pos + " " + a.Donde);
            }
            Ver.Si(salvados >= 5, "le salvan la noche: " + salvados + " de 6");
        }
        [Prueba] static void AmigoLejosSeVaEnUberSiJuntoLaPlata()
        {
            foreach (string id in new[] { "lillo", "tala" }) foreach (int plata in new[] { Reglas.UberLucas, 0 })
                {
                    UberDePrueba u = new UberDePrueba(); Sala s = new Sala(new MundoCiudad(), Armar.Fichas(), 4); foreach (Modulo x in new Modulo[] { new RejaDePrueba(), u, new ModuloAmigos { Locura = 0f } }) s.Con(x); int slot = s.Mod<ModuloAmigos>().AgregarBot(id); s.Empezar(4); while (s.Fase == Fase.Intro) s.Avanzar(); Monito m = null; foreach (Monito a in s.Monitos) if (a.Ficha.Id == id) m = a; m.Sueno = 64f; if (plata > 0) s.DarPlata(m, plata);
                    Armar.Correr(s, 230f); if (plata > 0) Ver.Si(m.Donde == "casa:" + id && u.Pedidos >= 1, id + " con plata llega a la suya: " + m.Donde + m.Pos + s.Mod<ModuloAmigos>().QueHace(m)); else Ver.Si(m.Donde.StartsWith("casa:") && m.Donde != "casa:" + id && u.Pedidos == 0, id + " sin plata duerme donde un amigo: " + m.Donde + m.Pos);
                }
        }
        [Prueba] static void AmigoPoneLoQueFaltaParaElUber()
        {
            Sala s = Armar.Sala(1, 4, null, new ModuloAmigos { Locura = 0f }); Monito h = s.MonitoDe(0), a = null; foreach (Monito m in s.Monitos) if (m != h && a == null) a = m; s.DarPlata(h, Reglas.UberLucas - 2); s.DarPlata(a, 4); MensajeCliente x = new MensajeCliente(); int n = 0; s.AlMensaje += (slot, m) => { if (m.Tipo == "pasar_plata") { n++; x = m; Ver.Si(s.MonitoDe(slot) == a, "lo manda él"); } }; Armar.Correr(s, 15f, () => s.Entrada(0, new Entrada())); Ver.Si(n == 1 && x.A == h.Id && x.N == 2f, "pone 2 lucas una sola vez: " + n + " " + x.N);
            s = Armar.Sala(1, 4, null, new ModuloAmigos { Locura = 0f }); s.Run.Mods = Modificador.UberCaro; h = s.MonitoDe(0); a = null; foreach (Monito m in s.Monitos) if (m != h && a == null) a = m; s.DarPlata(h, Reglas.UberLucas); s.DarPlata(a, 4); n = 0; s.AlMensaje += (slot, m) => { if (m.Tipo == "pasar_plata") { n++; x = m; } }; Armar.Correr(s, 15f, () => s.Entrada(0, new Entrada()));
            Ver.Si(n == 1 && x.N == Reglas.UberLucasCaro - Reglas.UberLucas, "con Uber caro pone lo que falta para la tarifa cara: " + n + " " + x.N);
        }
        [Prueba] static void AmigosRecogenLoSuyoYLasLucas()
        {
            LugaresDePrueba l = new LugaresDePrueba { Lucas = 0 }; Sala s = Armar.Sala(1, 4, null, l, new ModuloAmigos { Locura = 0f }); Monito h = s.MonitoDe(0), a = null; foreach (Monito m in s.Monitos) if (m != h && a == null) a = m; Armar.Correr(s, 3f, () => s.Entrada(0, new Entrada())); s.AlSuelo(a, a.CasillaDe(Cosas.Celular)); Ver.Si(!a.TieneCelular, "se le cayó"); Objeto o = s.CrearObjeto(TipoObjeto.Item, a.Pos + new V3(4, 0, 0), -1f, 0, Cosas.Lucas); o.Cantidad = 3; Armar.Correr(s, 14f, () => s.Entrada(0, new Entrada())); int plata = 0; foreach (Monito m in s.Monitos) plata += m.Plata; Ver.Si(a.TieneCelular, "recupera su celular"); Ver.Si(plata == 3, "alguien recoge las lucas: " + plata);
        }
        [Prueba] static void AmigoSacaDelBolsilloYUsa()
        {
            CosasDePrueba c = new CosasDePrueba(); Sala s = Armar.Sala(1, 2, null, c, new ModuloAmigos { Locura = 0f }); Monito a = null; foreach (Monito m in s.Monitos) if (m.Jugador < 0) a = m; a.Vida = 40f; a.Items[0] = "curita"; a.Cantidad[0] = 1; Armar.Correr(s, 10f, () => s.Entrada(0, new Entrada())); Ver.Si(c.Comidas == 1 && !a.TieneItem("curita"), "del bolsillo a la mano y de ahí a la herida: " + c.Comidas);
        }
        [Prueba] static void AmigosNoSeTiranAlRio()
        {
            for (int sem = 1; sem <= 20; sem++)
            {
                Sala s = Armar.Sala(1, sem, new MundoCiudad(), new ModuloAmigos { Locura = 0f }); foreach (Monito m in s.Monitos) { s.Mandar(m, new V2(40 + m.Id, 31)); m.Curadera = 70f; } Monito h = s.MonitoDe(0); s.Mandar(h, new V2(40, 50)); int mojados = 0; Queue<string> hist = new Queue<string>(); s.AlHerir += (v, q, d, c) => { if (c.Contains("Mapocho")) { mojados++; Console.WriteLine("     al agua: " + ((Monito)v).Ficha.Id + v.Mov.Pos + " " + s.Mod<ModuloAmigos>().QueHace((Monito)v) + " " + v.Mov.Estado + "\n" + string.Join("\n", hist)); } };
                Armar.Correr(s, 60f, () => { s.Entrada(0, new Entrada()); foreach (Monito m in s.Monitos) if (m.Ficha.Id == "kevin") { hist.Enqueue("      " + m.Pos + " v " + m.Vel + " e " + m.Ent.Mover + " " + m.Ent.Botones + " " + m.Mov.Estado); if (hist.Count > 40) hist.Dequeue(); } }); Ver.Si(mojados == 0, "al río: " + mojados); foreach (Monito m in s.Monitos) Ver.Si(V3.Dist(m.Pos, h.Pos) < 30f, "dan la vuelta por el puente: " + m.Ficha.Id + m.Pos);
            }
        }
        [Prueba] static void AmigosComenSiTienenHambre()
        {
            CosasDePrueba c = new CosasDePrueba(); Sala s = Armar.Sala(1, 2, null, c, new ModuloAmigos { Locura = 0f }); Monito a = null; foreach (Monito m in s.Monitos) if (m.Jugador < 0) a = m; a.Vida = 40f; s.Dar(a, "completo"); Armar.Correr(s, 8f, () => s.Entrada(0, new Entrada())); Ver.Si(c.Comidas == 1 && a.Vida >= 69f && !a.TieneItem("completo"), "se comió el completo: " + a.Vida); Armar.Correr(s, 8f, () => s.Entrada(0, new Entrada())); Ver.Si(c.Comidas == 1, "no insiste");
        }
        [Prueba] static void AmigosRodeanLaCalleDondeHayUna()
        {
            int cerca = 0, total = 0, afuera = 0; for (int sem = 1; sem <= 6; sem++)
            {
                MundoCiudad w = new MundoCiudad(); foreach (CasaAmigo c in w.Casas) c.Lejos |= c.Apodo != "abdo";      // solo queda una casa a pata, derecho por esa calle
                ViejasDePrueba v = new ViejasDePrueba { Cuantas = 0 }; Sala s = Solos(5, sem, w, Noche(v)); foreach (Monito m in s.Monitos) { s.Mandar(m, new V2(17, -98 + m.Id)); m.Sueno = 45f; } Npc n = s.CrearNpc("vieja_en_bata", new V2(17, -45)); n.Espera = 999f;      // no ataca: solo está ahí
                HashSet<int> pasaron = new HashSet<int>(); Armar.Correr(s, 330f, () => { foreach (Monito m in s.Monitos) if (V3.Dist(m.Pos, n.Pos) < 7f) pasaron.Add(m.Id); }); foreach (Monito m in s.Monitos) if (!m.Donde.StartsWith("casa:")) afuera++; cerca += pasaron.Count; total += s.Monitos.Count;
            }
            Console.WriteLine("     se arrimaron " + cerca + " de " + total); Ver.Si(afuera <= total * 0.4f, "la mayoría llega igual: " + afuera + " no"); Ver.Si(cerca <= total * 0.35f, "se le arriman pocos: " + cerca + " de " + total);
        }
        [Prueba] static void AmigosSeAtrevenSiUnaTapaElPaso()
        {
            for (int sem = 1; sem <= 6; sem++)
            {
                ModuloAmigos a = new ModuloAmigos { Locura = 0f }; Sala s = Armar.Sala(1, sem, new MundoCiudad(), new ChancleteraDePrueba(), a); Monito h = s.MonitoDe(0); foreach (Monito m in s.Monitos) s.Mandar(m, new V2(17, m.Id)); s.Mandar(h, new V2(0, 68));
                Armar.Correr(s, 70f, () => s.Entrada(0, new Entrada())); foreach (Monito m in s.Monitos) Ver.Si(V3.Dist(m.Pos, h.Pos) < 30f, "semilla " + sem + ": " + m.Ficha.Id + " cruza igual, quedó en " + m.Pos + " " + a.QueHace(m));
            }
        }
        [Prueba] static void AmigosSeSubenAlAutoPeroCedenElCupo()
        {
            AutoYManosDePrueba u = new AutoYManosDePrueba(); Sala s = Armar.Sala(1, 5, null, u, new ModuloAmigos { Locura = 0f }); while (s.Monitos.Count > 5) s.Monitos.RemoveAt(5); Monito h = s.MonitoDe(0); Ver.Si(s.Monitos.Count >= 4, "hay grupo");
            Armar.Correr(s, 6f, () => s.Entrada(0, new Entrada())); int antes = 0; foreach (int i in u.A.Asientos) if (i != 0) antes++; Ver.Si(antes == 0, "nadie se sube antes que el jugador: " + antes);
            s.Mandar(h, u.Donde + new V2(1, 0)); Armar.Correr(s, 1f, () => s.Entrada(0, new Entrada { Botones = s.Tick % 9 == 0 ? Boton.Usar : Boton.Nada })); Ver.Si(h.Mov.Estado == Estado.EnAuto, "el jugador sí"); Armar.Correr(s, 8f, () => s.Entrada(0, new Entrada())); int n = 0; foreach (int i in u.A.Asientos) if (i != 0) n++; Ver.Si(n == Math.Min(4, s.Monitos.Count), "y el resto con él: " + n);
        }
        [Prueba] static void AmigosPasanComidaAlQueAndaMal()
        {
            AutoYManosDePrueba u = new AutoYManosDePrueba { Donde = new V2(120, 0) }; Sala s = Armar.Sala(1, 4, null, u, new ModuloAmigos { Locura = 0f }); Monito h = s.MonitoDe(0), a = null; foreach (Monito m in s.Monitos) if (m != h && a == null) a = m; h.Vida = 30f; s.Dar(a, "hamburguesa");
            Armar.Correr(s, 15f, () => s.Entrada(0, new Entrada())); Ver.Si(u.Pasadas == 1 && h.TieneItem("hamburguesa") && !a.TieneItem("hamburguesa"), "le pasó la hamburguesa: " + u.Pasadas);
        }
        sealed class AsesorSi : IAsesorPoder { public bool ConvieneUsar(Monito m) { return true; } public float RumboPoder(Monito m) { return m.Rumbo; } }
        [Prueba] static void AmigosUsanSuPoderCuandoLesDicen()
        {
            CosasDePrueba c = new CosasDePrueba(); ModuloAmigos a = new ModuloAmigos { Asesor = new AsesorSi() }; Sala s = Armar.Sala(1, 2, null, c, a); Armar.Correr(s, 6f, () => s.Entrada(0, new Entrada())); Ver.Si(c.Poderes == s.Monitos.Count - 1, "cada uno una vez y a esperar la recarga: " + c.Poderes);
            c = new CosasDePrueba(); s = Armar.Sala(1, 2, null, c, new ModuloAmigos { Locura = 0f }); Armar.Correr(s, 6f, () => s.Entrada(0, new Entrada())); Ver.Si(c.Poderes == 0, "sin motivo no lo gastan: " + c.Poderes);
        }
        [Prueba] static void AmigosHablanSinSpam()
        {
            Sala s = Armar.Sala(1, 6, new MundoCiudad(), new ModuloAmigos { Locura = 0f }); foreach (Monito m in s.Monitos) m.Ficha.Frases.AddRange(new[] { "a", "b", "c", "d" }); int n = 0; float ult = -9f, min = 99f; Armar.Correr(s, 120f, () => { foreach (Evento e in s.Eventos) if (e.Tipo == TipoEvento.Decir) { n++; min = Math.Min(min, s.TFase - ult); ult = s.TFase; } s.Entrada(0, new Entrada()); });
            Ver.Si(n >= 8 && n <= 45, "globos en 2 minutos: " + n); Ver.Si(min > 0.8f, "uno a la vez: " + min);
        }
        [Prueba] static void AmigosSeVenVivosCuandoElJugadorEspera()
        {
            ModuloAmigos a = new ModuloAmigos { Locura = 0f }; Sala s = Armar.Sala(1, 9, new MundoCiudad(), a); int pajarean = 0; Dictionary<int, float> metros = new Dictionary<int, float>(); Armar.Correr(s, 6f, () => s.Entrada(0, new Entrada())); foreach (Monito m in s.Monitos) metros[m.Id] = m.Metros;
            Armar.Correr(s, 60f, () => { s.Entrada(0, new Entrada()); foreach (Monito m in s.Monitos) if (a.QueHace(m) == "Pajarear") pajarean++; }); int movidos = 0; foreach (Monito m in s.Monitos) if (m.Jugador < 0) { if (m.Metros - metros[m.Id] > 3f) movidos++; Ver.Si(V3.Dist(m.Pos, s.MonitoDe(0).Pos) < 45f, "no se van lejos: " + m.Ficha.Id + V3.Dist(m.Pos, s.MonitoDe(0).Pos)); }
            Ver.Si(pajarean > 60, "alguno se queda mirando algo: " + pajarean); Ver.Si(movidos == s.Monitos.Count - 1, "nadie es estatua: " + movidos);
        }
        [Prueba] static void AmigoTomaElMandoSiElJugadorSeVa()
        {
            ModuloAmigos a = new ModuloAmigos { Locura = 0f }; Sala s = Armar.Sala(2, 3, new MundoCiudad(), a); Monito m = s.MonitoDe(1); Ver.Si(a.QueHace(m) == "", "lo maneja una persona"); s.Asientos[1].Conectado = false; Armar.Correr(s, 4f, () => s.Entrada(0, Armar.Ent(new V2(0, 1)))); Ver.Si(a.QueHace(m) != "" && m.Metros > 2f, "se cayó de la red y sigue solo: " + a.QueHace(m)); s.Salir(1); Armar.Correr(s, 1f); Ver.Si(m.Jugador < 0 && a.QueHace(m) != "", "se fue y sigue"); 
        }
        [Prueba] static void SlotDeLaIA()
        {
            Sala s = Armar.Sala(1, 3); Monito a = null; foreach (Monito m in s.Monitos) if (m.Jugador < 0) a = m; int visto = 0; s.AlMensaje += (slot, x) => visto = slot; s.Mensaje(Sala.SlotDe(a), new MensajeCliente { Tipo = "mini" }); Ver.Si(visto == Sala.SlotDe(a) && s.MonitoDe(visto) == a, "el mensaje llega con su slot"); Ver.Si(s.MonitoDe(-1) == null, "-1 no es nadie"); Ver.Si(Sala.SlotDe(s.MonitoDe(0)) == 0, "jugador");
            int n = s.Eventos.Count; s.Emitir(new Evento { Tipo = TipoEvento.Mini, Para = -1 }); Ver.Si(s.Eventos.Count == n, "no le abre el minijuego a todos"); s.Emitir(new Evento { Tipo = TipoEvento.Mini, Para = 0 }); Ver.Si(s.Eventos.Count == n + 1, "al jugador sí");
        }
        [Prueba] static void BotsDelLobby()
        {
            ModuloAmigos a = new ModuloAmigos { Locura = 0f }; Sala s = new Sala(new MundoPlano(), Armar.Fichas(), 5); s.Con(a); s.Entrar("Yo"); for (int i = 0; i < 9; i++) s.Mensaje(0, new MensajeCliente { Tipo = "bot", A = 1 }); Ver.Si(s.Jugadores == 8, "se llena: " + s.Jugadores); HashSet<string> nom = new HashSet<string>(), fic = new HashSet<string>(); foreach (Asiento x in s.Asientos) { nom.Add(x.Nombre); fic.Add(x.Ficha); Ver.Si(x.Slot == 0 || x.EsBot && x.Listo, "bot listo"); } Ver.Si(nom.Count == 8 && fic.Count == 8, "sin repetir");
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
                Cronometro c = new Cronometro(); Sala s = Armar.Sala(1, 11, ciudad ? new MundoCiudad() : (IMundo)new MundoPlano(), new ViejasDePrueba { Cuantas = 12, Dano = 5f }, c, new ModuloAmigos { Locura = 0f }, new Cronometro.Fin(c)); while (s.Monitos.Count > 8) s.Monitos.RemoveAt(8); for (int i = s.Monitos.Count; i < 8; i++) s.NuevoMonito(s.Fichas.Jugables[i]); foreach (Monito m in s.Monitos) s.Mandar(m, new V2(17 + m.Id % 3, -90 + m.Id));
                Caminante h = new Caminante(s, new V2(20, 80)); Armar.Correr(s, 10f, h.Tick); c.Cero(); Armar.Correr(s, 60f, h.Tick); Stopwatch w = c.W; int n = c.N; long mem = c.Memoria; double peor = c.Peor;
                double ms = w.Elapsed.TotalMilliseconds / n; Console.WriteLine("     " + (ciudad ? "ciudad" : "plano") + ": " + ms.ToString("0.000") + " ms por tick, peor " + peor.ToString("0.00") + ", " + mem / n + " bytes por tick"); Ver.Si(ms < 1.0, "7 amigos bajo 1 ms: " + ms); Ver.Si(mem / n < 400, "casi sin memoria: " + mem / n);
            }
        }
    }
}
