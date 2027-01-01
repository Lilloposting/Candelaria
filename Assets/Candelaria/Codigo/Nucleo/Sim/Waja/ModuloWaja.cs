using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Wajear a propósito (COLA 1). Con más de 90 de curadera el mensaje "wajear" (tecla X) te hace vomitar de pie: baja la curadera, deja el charco de Sala.IrseDeWaja y bota o marea a la enemiga que tengas al frente.
    /// El que te vea (cualquiera del pueblo con ojos y línea de vista) queda con la escoba: ya no te vende, no te pide favores ni te pesca (Sala.NoAtiende) y llama a los pacos. Mientras más te vieron, más rápido llegan.
    /// Los pacos son los de siempre (ficha pacos, con su ConductaPaco): este módulo los trae, les dice dónde te vieron por última vez y los despide. Escondido (canal, callejón, detrás de un auto) no pasa nada.
    /// A la HUD: Efecto "waja_ojos" (N = cuántos te ven ahora) y "waja_pacos" (B = etapa, N = cómo va la llamada), los dos solo para ese jugador.
    /// Avisos: "escoba" (quien = el que wajeó, txt = ficha del que lo vio) y "pacos_waja" (quien = el buscado, txt = llegan, lo_ven o se_van).
    /// </summary>
    public sealed class ModuloWaja : Modulo
    {
        /// <summary>Desde esta curadera se puede wajear a propósito.</summary>
        public const float Desde = 90f;
        /// <summary>Hasta dónde le llega la waja a la que está al frente, y medio segundo doblado vomitando.</summary>
        public const float Alcance = 3.2f, Doblado = 0.6f;
        /// <summary>Segundos que tarda la llamada con un solo testigo: con dos, la mitad, y así. Un paco o un guardia que te ve cuenta por dos y medio.</summary>
        public const float Llamada = 40f, PesoAutoridad = 2.5f;
        /// <summary>Lo nuevo no se amontona en la salida: los pacos no llegan a menos de 80 m de la disco ni en el primer minuto.</summary>
        public const float LejosDisco = 80f, PrimerMinuto = 60f;
        /// <summary>Cuánto te buscan sin verte antes de rendirse, y lo más que dura el turno.</summary>
        public const float Busqueda = 14f, Turno = 90f;
        /// <summary>Si la patrulla no puede venir en este rato después de la llamada, cortan.</summary>
        public const float Colgar = 90f;
        /// <summary>Etapas del evento "waja_pacos" (B). -1 = se acabó.</summary>
        public const int Llamando = 0, Buscando = 1, Viendo = 2, Control = 3, SeVan = 4;
        const float VistaMin = 10f, Oido = 3f, Semi = 1.25f, VistaPaco = 25f;

        sealed class Denuncia
        {
            public Monito M; public float Avance, Peso, T, SinVer, TFrase = 2f, THud, Espera; public V2 Visto; public int Etapa; public Npc A, B; public bool EnPrueba; public float TSapo;
            public readonly List<Npc> Testigos = new List<Npc>();
        }

        readonly List<Monito> pedidos = new List<Monito>(); readonly List<Denuncia> denuncias = new List<Denuncia>(); readonly List<Npc> vistos = new List<Npc>(), curados = new List<Npc>();
        readonly HashSet<long> escoba = new HashSet<long>(); readonly Dictionary<int, HashSet<string>> fichas = new Dictionary<int, HashSet<string>>(), lugares = new Dictionary<int, HashSet<string>>(); readonly Dictionary<int, int> ojos = new Dictionary<int, int>();
        MundoConInteriores locales;

        protected override void AlConectar()
        {
            S.Escoba = Escoba;
            S.AlMensaje += (slot, e) => { if (e.Tipo != "wajear" || S.Fase != Fase.Run) return; Monito m = S.MonitoDe(slot); if (m != null && !pedidos.Contains(m)) pedidos.Add(m); };
        }
        public override void IniciarRun() { Limpiar(); locales = S.Mundo as MundoConInteriores; }
        public override void TerminarRun() { Limpiar(); }
        void Limpiar() { pedidos.Clear(); denuncias.Clear(); escoba.Clear(); fichas.Clear(); lugares.Clear(); ojos.Clear(); }

        // ---------- la escoba ----------
        static long Clave(Monito m, Npc n) { return (long)m.Id << 32 | (uint)n.Id; }
        static bool Esta(Dictionary<int, HashSet<string>> d, Monito m, string k) { HashSet<string> h; return d.TryGetValue(m.Id, out h) && h.Contains(k); }
        static void Poner(Dictionary<int, HashSet<string>> d, Monito m, string k) { if (string.IsNullOrEmpty(k)) return; HashSet<string> h; if (!d.TryGetValue(m.Id, out h)) d[m.Id] = h = new HashSet<string>(); h.Add(k); }
        bool Escoba(Monito m, Npc n, string lugar)
        {
            if (n != null && (escoba.Contains(Clave(m, n)) || Esta(fichas, m, n.Ficha.Id))) return true;
            return !string.IsNullOrEmpty(lugar) && Esta(lugares, m, lugar);
        }
        /// <summary>Atiende en un local (o es la caja que camina): con la escoba, no vende ahí.</summary>
        static bool Vende(Npc n) { return n.Ficha.Clase == "tienda" || Array.IndexOf(ModuloParadas.DeAdentro, n.Ficha.Id) >= 0; }
        /// <summary>Lo vio: ese personaje no lo atiende más. A las tiendas y minas se les nota aunque vuelvan a aparecer, y a la caja, en todo el local.</summary>
        void Marcar(Monito m, Npc n)
        {
            escoba.Add(Clave(m, n)); string c = n.Ficha.Clase; if (c == "tienda" || c == "mina") Poner(fichas, m, n.Ficha.Id);
            if (Vende(n)) { Poner(lugares, m, n.Ficha.Id); Poner(lugares, m, LugarDe(n)); }
        }
        /// <summary>La caja que lleva encima (los que venden caminando) o la del local donde atiende.</summary>
        string LugarDe(Npc n)
        {
            string r = ""; float md = 8f;
            for (int i = 0; i < S.Interactuables.Count; i++)
            {
                Interactuable x = S.Interactuables[i]; if (x.Borrar || x.LugarId == "" || x.Tipo != "tienda" && x.Tipo != "caja") continue; if (x.Sigue == n.Id) return x.LugarId;
                float d = V3.Dist(x.Pos, n.Mov.Pos); if (d < md) { md = d; r = x.LugarId; }
            }
            return r;
        }

        // ---------- quién mira ----------
        const int Nadie = 0, Sapo = 1, Curado = 2;
        /// <summary>Si le importa: la gente del pueblo sapea; los curados celebran; las enemigas, los perros y las bromas no cuentan.</summary>
        static int Tipo(Npc n)
        {
            if (n.Borrar || n.Dueno > 0 || n.Vida <= 0f || n.Mov.Estado == Estado.Flop || n.Mov.Estado == Estado.Durmiendo || n.Tiene("aturdido")) return Nadie;
            switch (n.Ficha.Clase) { case "tienda": case "mina": case "autoridad": case "ambiente": case "transporte": break; default: return Nadie; }
            if (n.Ficha.Id == "quiltro" || n.Ficha.Id == "chofer_uber") return Nadie; return Array.IndexOf(TextosWaja.Curados, n.Ficha.Id) >= 0 ? Curado : Sapo;
        }
        float Luz() { return ((S.Run.Mods & Modificador.Niebla) != 0 ? 0.65f : 1f) * ((S.Run.Mods & Modificador.CorteDeLuz) != 0 ? 0.85f : 1f); }
        /// <summary>Lo ve de verdad: a su distancia de vista (o 10 m), mirando para allá (a menos de 3 m da lo mismo) y sin nada entremedio. Agachado se ve menos.</summary>
        bool LoVe(Npc n, Monito m, float vista)
        {
            if (m.Tiene("invisible") || m.Fantasma) return false; V3 a = n.Mov.Pos, b = m.Mov.Pos; if (Math.Abs(a.Y - b.Y) > 4f) return false; V2 d = b.XZ - a.XZ; float l = d.Largo;
            float alcance = vista * Luz() * m.Visible * (m.Es(Marca.Agachado) ? 0.6f : 1f); if (l > alcance) return false;
            if (l > Oido && Math.Abs(Mate.DifAngulo(n.Mov.Rumbo, Mate.Rumbo(d))) > Semi) return false;
            return S.Mundo.Ve(a + new V3(0, 1.5f, 0), b + new V3(0, 0.9f, 0));
        }
        bool LoVe(Npc n, Monito m) { return LoVe(n, m, Math.Max(VistaMin, n.Ficha.Vision)); }
        /// <summary>Los que lo están viendo ahora: los que sapean y, aparte, los curados.</summary>
        void Testigos(Monito m)
        {
            vistos.Clear(); curados.Clear();
            for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; int k = Tipo(n); if (k == Nadie || !LoVe(n, m)) continue; if (k == Curado) curados.Add(n); else vistos.Add(n); }
        }
        public int Mirando(Monito m) { Testigos(m); return vistos.Count; }

        // ---------- wajear ----------
        /// <summary>De pie, en el suelo, sin minijuego ni nadie en brazos y con más de 90.</summary>
        public static bool Puede(Monito m) { return m.EnPie && !m.Fantasma && m.Curadera > Desde && (m.Mov.Estado == Estado.DePie || m.Mov.Estado == Estado.Bailando) && m.Mov.EnSuelo && m.Mini == "" && m.Cargando == 0 && m.CargadoPor == 0; }
        void Pedir(Monito m)
        {
            if (!m.EnPie || m.Fantasma || m.Mini != "") return;
            if (m.Curadera <= Desde) { S.Toast(m, "Todavía no te da: se waja con más de " + (int)Desde + " de curadera", 0); return; }
            if (m.Mov.Estado == Estado.EnAuto) { S.Toast(m, "Arriba del auto no, que cobran la limpieza", 0); return; }
            if (m.Cargando != 0) { S.Toast(m, "Suelta a tu amigo primero", 0); return; }
            if (!Puede(m)) { S.Toast(m, "Así no: párate primero", 0); return; }
            Wajear(m);
        }
        /// <summary>Waja de pie hacia donde mira. Devuelve el charco, o null si no se pudo.</summary>
        public Objeto Wajear(Monito m)
        {
            if (!Puede(m)) return null; m.Mov.Rumbo = m.Rumbo = m.Ent.Rumbo; V2 d = Mate.Dir(m.Rumbo);
            Objeto charco = S.IrseDeWaja(m, false); if (charco == null) return null; m.Poner("quieto", Doblado);
            if (charco.Borrar) return charco;          // fue a la bolsa (ModuloEncuentros): ni charco ni escándalo
            int botadas = AlFrente(m, d); Testigos(m); Celebrar(m);
            if (vistos.Count == 0) { if (botadas == 0) S.Toast(m, curados.Count > 0 ? "Solo te vieron curados: te aplaudieron" : "Nadie te vio. Como nuevo", 1); }
            else Escobas(m);
            S.Aviso("susto", m, "4"); return charco;
        }
        /// <summary>La enemiga que está al frente resbala (la jefa queda mareada); al amigo que está pegado le cae encima.</summary>
        int AlFrente(Monito m, V2 d)
        {
            int n = 0; Npc primera = null;
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc e = S.Npcs[i]; if (e.Borrar || !e.Hostil || e.Vida <= 0f || !Delante(m, e, d, Alcance)) continue;
                if (e.Ficha.Id == "vieja_en_bata") { S.Decir(e, S.Azar.Uno(TextosWaja.Reto)); continue; }          // la Vieja del Pepo no se ensucia: reta
                V2 sale = (e.Pos.XZ - m.Pos.XZ).Normal; if (sale.Largo2 < 0.5f) sale = d;
                if (e.Ficha.Clase == "jefa") { S.Aturdir(e, 2.2f); e.Poner("lento_waja", 6f, 0.6f); } else if (!S.Flop(e, (sale * 4.5f).Con(2.6f), 1.8f)) S.Aturdir(e, 1.5f);
                S.Visual("salpicon", e.Pos, 1.5f, e.Id); S.Visual("estrellas", e.Pos, 1f, e.Id); S.Sonido("tropiezo", e.Pos, 0.8f, 20f); S.DecirUna(e, e.Ficha.FrasesDerrota); if (primera == null) primera = e; n++;
            }
            if (primera != null) S.Toast(m, primera.Ficha.Clase == "jefa" ? primera.Ficha.Nombre + " quedó mareada con tu waja" : n > 1 ? "Resbalaron " + n + " en tu waja" : primera.Ficha.Nombre + " se resbaló en tu waja", 1);
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito o = S.Monitos[i]; if (o == m || !o.EnPie || o.Fantasma || o.Mov.Estado == Estado.Adentro || o.Mov.Estado == Estado.EnAuto || !Delante(m, o, d, 1.9f)) continue;
                if (S.Flop(o, ((o.Pos.XZ - m.Pos.XZ).Normal * 3f).Con(2f), 0.9f, Reglas.SueltaTropiezo, "tropiezo")) { S.Toast(o, m.Ficha.Nombre + " te wajeó encima", 2); S.Decir(o, S.Azar.Uno(TextosWaja.Encima)); }
            }
            return n;
        }
        static bool Delante(Monito m, Cuerpo c, V2 d, float alcance) { V2 v = c.Pos.XZ - m.Pos.XZ; float l = v.Largo - c.Radio; if (l > alcance || Math.Abs(c.Pos.Y - m.Pos.Y) > 1.5f) return false; return l < 0.5f || V2.Punto(v.Normal, d) > 0.3f; }
        void Celebrar(Monito m) { for (int i = 0; i < curados.Count; i++) { S.Decir(curados[i], S.Azar.Uno(TextosWaja.Aplauso)); S.Visual("notas", curados[i].Pos, 1f, curados[i].Id); } }
        /// <summary>Los que lo vieron quedan con la escoba y llaman. La mina que andaba detrás de él se va.</summary>
        void Escobas(Monito m)
        {
            Denuncia d = De(m); if (d == null) { d = new Denuncia { M = m, Visto = m.Pos.XZ }; denuncias.Add(d); }
            for (int i = 0; i < vistos.Count; i++)
            {
                Npc n = vistos[i]; bool paco = n.Ficha.Clase == "autoridad"; if (!paco) Marcar(m, n);          // los pacos y guardias no venden nada: llaman, y más rápido
                if (!d.Testigos.Contains(n)) { d.Testigos.Add(n); d.Peso += paco ? PesoAutoridad : 1f; }
                S.Decir(n, S.Azar.Uno(TextosWaja.Reaccion(n.Ficha.Clase))); S.Visual("enojo", n.Pos, 1.5f, n.Id); S.Aviso("escoba", m, n.Ficha.Id);
                if (n.Mente is ConductaMina && n.Objetivo == m.Id && n.EstadoIA != Ia.SeVa) { n.EstadoIA = Ia.SeVa; n.TEstado = 0f; n.Objetivo = 0; n.Hostil = false; n.Marcar(Marca.Persiguiendo, false); }
            }
            d.Visto = m.Pos.XZ; d.SinVer = 0f; S.Toast(m, TextosWaja.Visto(vistos, Vende, d.Etapa == Llamando), 2); Hud(d, d.Etapa);
        }
        Denuncia De(Monito m) { for (int i = 0; i < denuncias.Count; i++) if (denuncias[i].M == m && denuncias[i].Etapa != SeVan) return denuncias[i]; return null; }

        // ---------- cada tick ----------
        public override void Tick(float dt)
        {
            for (int i = 0; i < pedidos.Count; i++) Pedir(pedidos[i]); pedidos.Clear();
            if (S.Tick % 15 == 0) Mirar();
            for (int i = denuncias.Count - 1; i >= 0; i--) Seguir(denuncias[i], i, dt);
        }
        /// <summary>A los jugadores con más de 90 se les cuenta quién los ve; los de la máquina wajean solos si nadie mira o si tienen una enemiga encima.</summary>
        void Mirar()
        {
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!Puede(m)) { ojos.Remove(m.Id); continue; }
                if (m.Jugador < 0) { if (Encima(m) || m.Waja > 0.45f && Mirando(m) == 0) Wajear(m); continue; }
                int n = Mirando(m), antes; if (ojos.TryGetValue(m.Id, out antes) && antes == n && S.Tick % 60 != 0) continue; ojos[m.Id] = n;
                S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "waja_ojos", A = m.Id, N = n, Pos = m.Pos, Para = m.Jugador });
            }
        }
        bool Encima(Monito m) { V2 d = Mate.Dir(m.Ent.Rumbo); for (int i = 0; i < S.Npcs.Count; i++) { Npc e = S.Npcs[i]; if (!e.Borrar && e.Hostil && e.Vida > 0f && e.Objetivo == m.Id && e.Ficha.Id != "vieja_en_bata" && Delante(m, e, d, 2.4f)) return true; } return false; }

        void Seguir(Denuncia d, int i, float dt)
        {
            Monito m = d.M; d.T += dt; d.THud -= dt;
            if (m.Llego || !m.Vivo || S.Buscar(m.Id) != m) { if (d.Etapa != SeVan && (Vivo(d.A) != null || Vivo(d.B) != null)) Despedir(d, ""); else Hud(d, -1); denuncias.RemoveAt(i); return; }          // su noche terminó
            if (d.Etapa == SeVan) { if (d.T > 20f || Vivo(d.A) == null && Vivo(d.B) == null) denuncias.RemoveAt(i); return; }
            if (d.Etapa == Llamando)
            {
                d.Avance = Math.Min(1f, d.Avance + dt * d.Peso / Llamada); Llamar(d, dt); if (d.Avance >= 1f) d.Espera += dt;
                if (d.Espera > Colgar) { Hud(d, -1); denuncias.RemoveAt(i); return; }          // no hubo cómo traerlos (cerca de la disco, sin cupo, arriba del Uber): cortaron
                if (d.Avance >= 1f && S.Tick % 15 == 0) Traer(d);
            }
            else Buscar(d, dt);
            if (d.THud <= 0f && d.Etapa != SeVan) Hud(d, d.Etapa);
        }
        /// <summary>Mientras llaman se les escucha al teléfono.</summary>
        void Llamar(Denuncia d, float dt)
        {
            d.TFrase -= dt; if (d.TFrase > 0f) return; d.TFrase = S.Azar.Entre(5f, 8f); Npc n = null;
            for (int k = 0; k < d.Testigos.Count; k++) { Npc t = Vivo(d.Testigos[k]); if (t != null && t.Ficha.Clase != "autoridad" && (n == null || S.Azar.Prob(0.5f))) n = t; }
            if (n != null) S.Decir(n, S.Azar.Uno(TextosWaja.Telefono), 25f);
        }
        static Npc Vivo(Npc n) { return n != null && !n.Borrar && n.Vida > 0f ? n : null; }
        LocalInterior Local(Monito m) { return locales != null ? locales.En(m.Mov.Pos) : null; }
        /// <summary>Dónde buscarlo: donde está, o en la puerta del local en que se metió.</summary>
        V2 Referencia(Monito m) { LocalInterior l = Local(m); return l != null ? l.Afuera : m.Pos.XZ; }
        bool CercaDisco(V2 p) { Lugar c = S.Mundo.BuscarLugar("candelaria"); return c != null && V2.Dist(c.Entrada, p) < LejosDisco; }
        /// <summary>Llegó la llamada: aparece la patrulla a la vuelta, donde nadie la vea. De a una, respetando el tope de gente, lejos de la disco y nunca en el primer minuto.</summary>
        bool Traer(Denuncia d)
        {
            Monito m = d.M; if (S.TFase < PrimerMinuto || m.Mov.Estado == Estado.EnAuto || m.Mov.Estado == Estado.Adentro || m.Mov.Estado == Estado.Cargado) return false;
            for (int i = 0; i < denuncias.Count; i++) if (denuncias[i] != d && denuncias[i].Etapa != Llamando && (Vivo(denuncias[i].A) != null || Vivo(denuncias[i].B) != null)) return false;
            if (ModuloDirector.Gente(S, true) + 2 > ModuloDirector.MaxNpcs) return false; V2 r = Referencia(m); if (CercaDisco(r)) return false;
            V2 p; if (!Sitio(r, out p)) return false; float rumbo = Mate.Rumbo(r - p);
            Npc a = S.CrearNpc("pacos", p, rumbo); if (a == null) { d.Etapa = SeVan; d.T = 0f; Hud(d, -1); return false; }
            Npc b = S.CrearNpc("pacos", p + Mate.Dir(rumbo).Derecha * 2.5f, rumbo); d.A = a; d.B = b; d.Visto = r; d.Etapa = Buscando; d.T = 0f; d.SinVer = 0f;
            S.Sonido("sirena", a.Pos, 0.8f, 90f); S.Decir(a, S.Azar.Uno(TextosWaja.Llegan), 40f); S.Toast(m, Local(m) != null ? "Llegaron los pacos: te esperan afuera" : "¡Llegaron los pacos! Te andan buscando: escóndete o camina derechito", 2);
            if (m.Jugador >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "flecha", Pos = a.Pos, N = 5f, A = m.Id, Para = m.Jugador });
            Hud(d, Buscando); S.Aviso("pacos_waja", m, "llegan"); return true;
        }
        /// <summary>Un punto de calle a 26-42 m, lejos de otros pacos y fuera de la vista de todos (si se puede).</summary>
        bool Sitio(V2 r, out V2 p)
        {
            p = r; bool hay = false;
            for (int i = 0; i < 12; i++)
            {
                V2 q = S.Mundo.Caminable(S.Mundo.PuntoCalle(S.Azar, r, 26f, 42f)); if (S.Mundo.SoloAuto(q.X, q.Z) || S.Mundo.EnRio(q.X, q.Z) || V2.Dist(q, r) < 14f || CercaDisco(q)) continue;
                bool otros = false; for (int k = 0; k < S.Npcs.Count; k++) otros |= !S.Npcs[k].Borrar && S.Npcs[k].Ficha.Id == "pacos" && V2.Dist(S.Npcs[k].Pos.XZ, q) < 20f; if (otros) continue;
                p = q; hay = true; if (FueraDeVista(q)) return true;
            }
            return hay;
        }
        bool FueraDeVista(V2 p)
        {
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.EnPie || m.Fantasma) continue; V2 d = p - m.Pos.XZ; float l = d.Largo; if (l < 18f) return false; if (l > 60f) continue;
                if (Math.Abs(Mate.DifAngulo(m.Jugador >= 0 ? m.Ent.Rumbo : m.Mov.Rumbo, Mate.Rumbo(d))) < 0.95f && S.Mundo.Ve(m.Pos + new V3(0, 1.5f, 0), p.Con(m.Pos.Y + 1.2f))) return false;
            }
            return true;
        }
        /// <summary>
        /// Los pacos lo buscan donde lo vieron por última vez (y los testigos les van contando). Si lo ven, lo persiguen y lo paran a caminar derecho, como en cualquier control.
        /// Si lo pierden de vista un rato, se rinden. Sale bien la prueba (o terminó su noche): se van.
        /// </summary>
        void Buscar(Denuncia d, float dt)
        {
            Monito m = d.M; Npc a = Vivo(d.A), b = Vivo(d.B); if (a == null && b == null) { d.Etapa = SeVan; d.T = 0f; Hud(d, -1); return; }
            if (d.T > Turno) { Despedir(d, S.Azar.Uno(TextosWaja.Rinden)); return; }
            if (En(a, "prueba") || En(b, "prueba")) { d.EnPrueba = true; if (d.Etapa != Control) { d.Etapa = Control; Hud(d, Control); } return; }
            if (d.EnPrueba) { d.EnPrueba = false; if (m.Tiene("pase")) { Despedir(d, "Ya, siga no más. Y no vomite en la vía pública"); return; } }
            LocalInterior l = Local(m); bool blanco = Conducta.Blanco(m) && l == null, ve = blanco && (VePaco(a, m) || VePaco(b, m));
            if (!ve && l != null) d.Visto = l.Afuera;
            else if (!ve && blanco) { d.TSapo -= dt; for (int k = 0; k < d.Testigos.Count; k++) { Npc t = Vivo(d.Testigos[k]); if (t == null || !LoVe(t, m)) continue; d.Visto = m.Pos.XZ; if (d.TSapo <= 0f) { d.TSapo = 6f; S.Decir(t, S.Azar.Uno(TextosWaja.Sapeo), 30f); } break; } }
            if (ve)
            {
                d.Visto = m.Pos.XZ; d.SinVer = 0f; Perseguir(a ?? b, m); if (a != null) Ir(b, m.Pos.XZ);          // corre uno solo: si corren los dos, lo paran dos veces
                if (d.Etapa != Viendo) { d.Etapa = Viendo; S.Decir(a ?? b, S.Azar.Uno(TextosWaja.Pillan)); S.Toast(m, "¡Te vieron los pacos! Piérdete o camina derecho", 2); Hud(d, Viendo); S.Aviso("pacos_waja", m, "lo_ven"); }
                return;
            }
            if (l == null) d.SinVer += dt; if (d.Etapa == Viendo && d.SinVer > 1.5f) { d.Etapa = Buscando; Hud(d, Buscando); }          // si se metió a un local lo esperan en la puerta (hasta que se acabe el turno)
            if (d.Etapa == Buscando || d.Etapa == Control) { d.Etapa = Buscando; Ir(a, d.Visto); Ir(b, d.Visto + new V2(2f, 0f)); }
            if (d.SinVer > Busqueda && (Cerca(a, d.Visto) || Cerca(b, d.Visto) || d.SinVer > Busqueda * 2f)) { Despedir(d, S.Azar.Uno(TextosWaja.Rinden)); S.Toast(m, "Los pacos te perdieron la pista", 1); }
        }
        static bool En(Npc n, string estado) { return n != null && n.EstadoIA == estado; }
        static bool Cerca(Npc n, V2 p) { return n != null && V2.Dist(n.Pos.XZ, p) < 4f; }
        bool VePaco(Npc n, Monito m) { return n != null && n.Mov.Estado != Estado.Flop && !n.Tiene("aturdido") && LoVe(n, m, Math.Max(VistaPaco, n.Ficha.Vision)); }
        /// <summary>Lo ven: van detrás de él (ConductaPaco, "persigue"). Al alcanzarlo lo paran ellos mismos.</summary>
        static void Perseguir(Npc n, Monito m)
        {
            if (n == null || n.Mente == null) return; n.Casa = m.Pos.XZ;
            if (n.EstadoIA == "control" || n.EstadoIA == Ia.Cansada || n.EstadoIA == Ia.Persigue && n.Objetivo != m.Id) { n.EstadoIA = Ia.Persigue; n.TEstado = 0f; n.Objetivo = m.Id; n.Marcar(Marca.Persiguiendo, true); }
        }
        /// <summary>No lo ven: caminan hasta donde lo vieron por última vez y alumbran ("control").</summary>
        static void Ir(Npc n, V2 p)
        {
            if (n == null || n.Mente == null) return; n.Casa = p;
            if (n.EstadoIA == Ia.Persigue) { n.EstadoIA = "control"; n.TEstado = 0f; n.Objetivo = 0; n.Marcar(Marca.Persiguiendo, false); }
        }
        void Despedir(Denuncia d, string frase)
        {
            Npc a = Vivo(d.A), b = Vivo(d.B); if (frase != "" && (a ?? b) != null) S.Decir(a ?? b, frase);
            foreach (Npc n in new[] { a, b }) if (n != null && n.Mente != null) { n.EstadoIA = Ia.SeVa; n.TEstado = 0f; n.Objetivo = 0; n.Hostil = false; n.Marcar(Marca.Persiguiendo, false); }
            d.Etapa = SeVan; d.T = 0f; Hud(d, -1); S.Aviso("pacos_waja", d.M, "se_van");
        }
        void Hud(Denuncia d, int etapa)
        {
            d.THud = 1f; if (d.M.Jugador < 0) return; Npc a = Vivo(d.A) ?? Vivo(d.B);
            S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "waja_pacos", A = d.M.Id, B = etapa, N = etapa == Llamando ? d.Avance : 1f, Pos = a != null ? a.Pos : d.Visto.Con(d.M.Pos.Y), Para = d.M.Jugador });
        }

        // ---------- para pruebas y otros ----------
        /// <summary>Cómo va la llamada contra ese monito: -1 = nadie llamó; 0..1 llamando; las etapas de arriba en Etapa.</summary>
        public float Llamado(Monito m, out int etapa) { Denuncia d = De(m); etapa = d != null ? d.Etapa : -1; return d != null ? d.Avance : -1f; }
        /// <summary>Los pacos que vienen por él (null si todavía no).</summary>
        public Npc PacoDe(Monito m) { Denuncia d = De(m); return d != null ? Vivo(d.A) ?? Vivo(d.B) : null; }
    }
}
