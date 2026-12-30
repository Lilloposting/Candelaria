using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Los 24 poderes, por Ficha.PoderId. Radio, duración y recarga salen de la ficha; el resto de los números está junto a cada poder.
    /// Los que pasan al tiro están en PoderesAlTiro, los que duran son una Accion (PoderesEnCurso) y lo que usa la IA está en PoderesIA.
    /// </summary>
    public sealed partial class ModuloPoderes : Modulo
    {
        public static readonly string[] Ids = { "risa", "skip_cutscene", "maximini", "aceite", "tackle", "malukear", "stealth_puke", "escudo", "speedrun", "cachipun", "falta_1", "paquete_usa", "animo_mi_perro", "queso_senuelo", "impreza", "yo_apano", "tuf_en_la_nuca", "segun_yo", "lanzar_amigo", "grito_espanol", "torta_vasca", "contacto", "modo_maquina", "reposera" };

        readonly List<Accion> enCurso = new List<Accion>();
        readonly List<int> muertos = new List<int>();        // en orden: el primero lleva más rato muerto
        readonly List<int> animados = new List<int>();       // botados a los que Tuto ya les dio ánimo

        /// <summary>Cuántos poderes siguen andando.</summary>
        public int EnCurso { get { return enCurso.Count; } }

        protected override void AlConectar()
        {
            S.Fichas.AgregarInvocados();
            S.AlMorir += (m, q, c) => { muertos.Remove(m.Id); muertos.Add(m.Id); animados.Remove(m.Id); };
            S.AlRevivir += (m, q) =>
            {
                muertos.Remove(m.Id); if (animados.Remove(m.Id)) S.Curar(m, AnimoVida);
                if (q != null) Destapar(q);
            };
            S.AlGolpear += (m, c) => { Npc n = c as Npc; if (n != null) { Desencantar(n); Destapar(m); } };
            S.AlHerir += (v, quien, dano, causa) =>
            {
                for (int i = 0; i < enCurso.Count; i++) if (enCurso[i].M == v && !enCurso[i].Fin) enCurso[i].Herido();
                Npc n = v as Npc; if (n != null && !(quien is Npc)) Desencantar(n);
            };
        }
        public override void IniciarRun() { Limpiar(); }
        public override void TerminarRun() { Limpiar(); }
        void Limpiar() { enCurso.Clear(); muertos.Clear(); animados.Clear(); }

        /// <summary>Con la recarga lista. false = no había a quién y no se gasta nada.</summary>
        public override bool UsarPoder(Monito m)
        {
            FichaJugable f = m.Ficha; if (EsDeLaMaquina(m)) m.Ent.Rumbo = RumboPoder(m);       // la IA solo aprieta; aquí se le apunta
            if (!Hacer(m, f)) return false;
            if (m.Recarga > 0f) return true;                 // salió en falso: solo el grito, casi sin recarga
            S.Emitir(new Evento { Tipo = TipoEvento.Poder, A = m.Id, Txt = f.PoderId, Pos = m.Pos, N = f.PoderDuracion, Para = -1, Radio = Reglas.RangoRelevante });
            S.Aviso("poder", m, f.PoderId); return true;
        }
        bool EsDeLaMaquina(Monito m) { if (m.Jugador < 0) return true; Asiento a = S.Asientos[m.Jugador]; return a == null || a.EsBot || !a.Conectado; }
        bool Hacer(Monito m, FichaJugable f)
        {
            switch (f.PoderId)
            {
                case "risa": return Risa(m, f);
                case "skip_cutscene": return Partir(new Skip(), m, f.PoderDuracion);
                case "maximini": return Partir(new Maximini { Radio = f.PoderRadio }, m, f.PoderDuracion);
                case "aceite": return Aceite(m, f);
                case "tackle": return Partir(new Tackle { Metros = f.PoderRadio, Piso = f.PoderDuracion }, m, 0f);
                case "malukear": return Malukear(m, f);
                case "stealth_puke": return Partir(new Puke(), m, f.PoderDuracion);
                case "escudo": return Partir(new Plantado { Radio = f.PoderRadio }, m, f.PoderDuracion);
                case "speedrun": return Partir(new Speedrun(), m, f.PoderDuracion);
                case "cachipun": return Cachipun(m, f);
                case "falta_1": return Falta1(m, f);
                case "paquete_usa": return Partir(new Paquete { Radio = f.PoderRadio }, m, f.PoderDuracion);
                case "animo_mi_perro": return Animo(m, f);
                case "queso_senuelo": return Partir(new Queso { Radio = f.PoderRadio, Dura2 = f.PoderDuracion }, m, 0f);
                case "impreza": return Partir(new Impreza { Ancho = f.PoderRadio }, m, f.PoderDuracion);
                case "yo_apano": return YoApano(m, f);
                case "tuf_en_la_nuca": return Tuf(m, f);
                case "segun_yo": return Partir(new Teoria { Radio = f.PoderRadio }, m, f.PoderDuracion);
                case "lanzar_amigo": return Lanzar(m, f);
                case "grito_espanol": return Grito(m, f);
                case "torta_vasca": return Torta(m, f);
                case "contacto": return Contacto(m, f);
                case "modo_maquina": return Partir(new Maquina(), m, f.PoderDuracion);
                case "reposera": return Partir(new Reposera { Radio = f.PoderRadio }, m, f.PoderDuracion);
            }
            return false;
        }
        bool Partir(Accion a, Monito m, float dura) { a.P = this; a.S = S; a.M = m; a.Dura = dura; enCurso.Add(a); a.Partir(); return true; }

        // ---------- tick ----------
        public override void Tick(float dt)
        {
            for (int i = enCurso.Count - 1; i >= 0; i--)
            {
                Accion a = enCurso[i]; a.T += dt; if (!a.Fin && !a.Suelta && !a.M.EnPie) a.Fin = true;
                if (!a.Fin) a.Tick(dt); if (!a.Fin && a.Dura > 0f && a.T >= a.Dura) { a.Fin = a.Completa = true; }
                if (a.Fin) { enCurso.RemoveAt(i); a.Acabar(); }
            }
            for (int i = 0; i < S.Objetos.Count; i++) { Objeto o = S.Objetos[i]; if (o.Borrar) continue; if (o.Tipo == TipoObjeto.Aceite) TickAceite(o); else if (o.Tipo == TipoObjeto.Queso) TickQueso(o, dt); }
            // a la que va por un queso la mueve este módulo: "quieto" deja sin efecto lo que haga la IA de la gente
            for (int i = 0; i < S.Npcs.Count; i++) if (LaLlevo(S.Npcs[i])) S.Npcs[i].Poner("quieto", 0.05f);
        }
        public override void Despues(float dt)
        {
            for (int i = 0; i < enCurso.Count; i++) if (!enCurso[i].Fin) enCurso[i].Despues(dt);
            for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (!n.Borrar && n.Tiene("encantada")) SeguirEncanto(n, dt); }
        }
        public override float AlDanar(Cuerpo v, Entidad quien, float dano, string causa)
        {
            if (v.Tiene("duelo")) return 0f;                                                    // en pleno cachipún no se pega
            Npc n = v as Npc; if (n != null && n.Dueno != 0 && n.Ficha.Clase == "aliado") return 1f;  // el soldadito aguanta golpes, no puntos
            Npc q = quien as Npc; return q != null && v is Monito && q.Tiene("encantada") ? 0f : dano;
        }

        // ---------- ayudas ----------
        static V2 Mira(Monito m) { return Mate.Dir(m.Ent.Rumbo); }
        static bool EsJefa(Npc n) { return n.Ficha.Clase == "jefa"; }
        static bool EsEnemiga(Npc n) { return n.Hostil && n.Dueno == 0 && !n.Borrar && n.Vida > 0f && n.Mov.Estado != Estado.Adentro; }
        static readonly V3 Cabeza = new V3(0f, 1.4f, 0f);
        bool Ve(Entidad a, Entidad b) { return S.Mundo.Ve(a.Pos + Cabeza, b.Pos + Cabeza); }
        /// <summary>La enemiga más cercana, o null.</summary>
        Npc Enemiga(V3 p, float radio, Entidad menos = null)
        {
            Npc r = null; float md = radio;
            for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (n == menos || !EsEnemiga(n)) continue; float d = V3.Dist(n.Pos, p); if (d <= md) { md = d; r = n; } }
            return r;
        }
        int Enemigas(V3 p, float radio) { int k = 0; for (int i = 0; i < S.Npcs.Count; i++) if (EsEnemiga(S.Npcs[i]) && V3.Dist(S.Npcs[i].Pos, p) <= radio) k++; return k; }
        /// <summary>Un toast para un poder que no encontró a quién. No gasta recarga.</summary>
        bool Nada(Monito m, string txt) { S.Toast(m, txt, 2); return false; }
        /// <summary>El grito sale igual, pero no gasta: queda 1 s de recarga para que no lo spameen.</summary>
        bool EnFalso(Monito m, string dice) { S.Decir(m, dice); m.Recarga = 1f; return true; }
        void Ruido(Monito m, float metros) { S.Aviso("ruido", m, ((int)metros).ToString()); }
        /// <summary>La deja aturdida y se le pasa el encanto. El daño que eso les hace a las jefas lo pone su propia conducta.</summary>
        void Aturdir(Npc n, float segundos) { Desencantar(n); S.Aturdir(n, segundos); S.Visual("estrellas", n.Pos + Cabeza, segundos, n.Id); }
        /// <summary>Rapidez inicial para que un cuerpo botado resbale esos metros (0,28 s de vuelo y después FrenoFlop).</summary>
        static float RapidezPara(float metros) { return ((float)Math.Sqrt(0.0784f + metros * 2f / Reglas.FrenoFlop) - 0.28f) * Reglas.FrenoFlop; }
        /// <summary>La manda a volar y queda en el suelo. A las jefas no se las bota: se frenan y se corren menos.</summary>
        void Botar(Npc n, V2 dir, float metros, float segundos, float dano, Monito de, float metrosJefa, float segundosJefa)
        {
            Desencantar(n); S.Sonido("golpe", n.Pos);
            if (EsJefa(n)) { Aturdir(n, segundosJefa); S.Empujar(n, (dir * RapidezPara(metrosJefa)).Con(0f)); return; }
            S.Flop(n, (dir * RapidezPara(metros)).Con(2.5f), segundos); S.Visual("estrellas", n.Pos + Cabeza, segundos, n.Id);
            if (dano > 0f) S.Danar(n, de, dano, "poder");
        }

        void Seguir(Accion a, Monito m, float dura) { Partir(a, m, dura); }
        /// <summary>Todas las que iban por él le pierden el rastro.</summary>
        void Perder(Monito m) { for (int i = 0; i < S.Npcs.Count; i++) if (S.Npcs[i].Objetivo == m.Id) { S.Npcs[i].Objetivo = 0; S.Npcs[i].Ruta.Clear(); S.Npcs[i].IRuta = 0; } }
        Accion Busca(Monito m, Type t) { for (int i = 0; i < enCurso.Count; i++) if (enCurso[i].M == m && !enCurso[i].Fin && enCurso[i].GetType() == t) return enCurso[i]; return null; }
        bool Tapado(Monito m) { return Busca(m, typeof(Puke)) != null; }
        void Destapar(Monito m) { Accion a = Busca(m, typeof(Puke)); if (a != null) a.Fin = true; }
        bool LoLevantan(Monito caido) { for (int i = 0; i < S.Monitos.Count; i++) if (S.Monitos[i].Usando == -caido.Id && S.Monitos[i].EnPie) return true; return false; }
        bool EnAceite(Monito m) { return SobreAceite(m.Mov.Pos); }
        bool SobreAceite(V3 p) { for (int i = 0; i < S.Objetos.Count; i++) { Objeto o = S.Objetos[i]; if (o.Tipo == TipoObjeto.Aceite && !o.Borrar && V2.Dist2(o.Pos.XZ, p.XZ) <= o.Radio * o.Radio && Math.Abs(o.Pos.Y - p.Y) < 1.5f) return true; } return false; }
        /// <summary>La reja de su casa; si queda lejos o no tiene, la mas cercana a pata.</summary>
        bool Casa(Monito m, out V2 p)
        {
            CasaAmigo c = S.Mundo.BuscarCasa(m.Ficha.Id); if (c != null && (c.Lejos || c.Afuera)) c = null; float md = 1e9f;
            if (c == null) for (int i = 0; i < S.Mundo.Casas.Count; i++) { CasaAmigo x = S.Mundo.Casas[i]; float d = V2.Dist2(x.Reja, m.Pos.XZ); if (!x.Lejos && !x.Afuera && d < md) { md = d; c = x; } }
            p = c != null ? c.Reja : new V2(0f, 0f); return c != null;
        }

        // ---------- encanto: queso, torta y soldadito ----------
        /// <summary>Deja de perseguir y pegar, y se va detrás de esa entidad.</summary>
        void Encantar(Npc n, Entidad a, float segundos) { n.Sacar("encantada"); n.Poner("encantada", segundos, 1f, a.Id); n.Objetivo = 0; }
        /// <summary>Le pegaron: se acaba el encanto y se enoja con quien la tenía embobada.</summary>
        void Desencantar(Npc n)
        {
            if (!n.Tiene("encantada")) return; Monito d = S.Buscar(Encanto(n)) as Monito; n.Sacar("encantada"); n.Sacar("quieto");
            if (d != null) { n.Objetivo = d.Id; S.Visual("enojo", n.Pos + Cabeza, 1f, n.Id); S.Toast(d, "Le pegaron: ahora viene por ti", 2); }
        }
        static int Encanto(Npc n) { for (int i = 0; i < n.Efectos.Count; i++) if (n.Efectos[i].Clave == "encantada") return n.Efectos[i].De; return 0; }
        /// <summary>De = 0 es un encanto de otro módulo (donuts, excusas). Si sigue a un cuerpo y tiene conducta propia, camina ella con sus rutas; si no, la lleva este módulo.</summary>
        bool LaLlevo(Npc n) { int de = Encanto(n); return de != 0 && (n.Mente == null || !(S.Buscar(de) is Cuerpo)); }
        void SeguirEncanto(Npc n, float dt)
        {
            int de = Encanto(n); if (de == 0) return; Entidad a = S.Buscar(de); if (a == null || a.Borrar) { n.Sacar("encantada"); n.Sacar("quieto"); return; }
            if (LaLlevo(n)) Llevar(n, a.Pos, Mate.Limitar(n.Ficha.Velocidad, 3.2f, 5f), a is Monito ? 1.6f : 0.9f, dt);
        }
        /// <summary>Camina derecho hacia un punto, sin IA ni inercia, y para a esa distancia.</summary>
        void Llevar(Npc n, V3 meta, float rapidez, float hasta, float dt)
        {
            if (n.Mov.Estado != Estado.DePie || !n.Mov.EnSuelo || n.Ficha.Velocidad <= 0f) return;
            V2 d = meta.XZ - n.Mov.Pos.XZ; float l = d.Largo; if (l > 0.05f) n.Mov.Rumbo = Mate.GirarHacia(n.Mov.Rumbo, Mate.Rumbo(d), 10f * dt);
            if (l > hasta)
            {
                Choque c; V3 p = S.Mundo.Mover(n.Mov.Pos, (d.Normal * Math.Min(rapidez * n.Rapidez() * dt, l - hasta)).Con(0f), n.Radio, Reglas.Alto, out c);
                p.Y = S.Mundo.Suelo(p.X, p.Z, p.Y); n.Mov.Pos = p; n.Mov.Vel = new V3(0f, 0f, 0f);
            }
            n.SincPos();
        }

        // ---------- cosas en el suelo ----------
        const float AceiteAmigo = 1.4f, AceiteCaida = 2f, AceiteInmune = 3f;
        void TickAceite(Objeto o)
        {
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc n = S.Npcs[i]; if (!Pisa(n, o)) continue;
                n.Poner("resbala", 0.1f); if (!EsEnemiga(n) || n.Tiene("aceitada") || !n.Mov.EnSuelo) continue;
                float s = EsJefa(n) ? AceiteCaida * 0.5f : AceiteCaida; V2 v = n.Mov.Vel.XZ; if (v.Largo < 1f) v = Mate.Dir(n.Mov.Rumbo) * 2f;
                n.Poner("aceitada", s + AceiteInmune); S.Flop(n, v.Con(2f), s); S.Sonido("tropiezo", n.Pos); S.Visual("estrellas", n.Pos + Cabeza, s, n.Id);
            }
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.EnPie || m.Id == o.Dueno || m.Ficha.PoderId == "aceite" || m.Tiene("maquina") || !Pisa(m, o)) continue;
                if (!m.Tiene("rapido_aceite")) { m.Mov.Vel = new V3(m.Mov.Vel.X * AceiteAmigo, m.Mov.Vel.Y, m.Mov.Vel.Z * AceiteAmigo); if (m.Mov.Vel.XZ.Largo > 1f) S.Sonido("tropiezo", m.Pos, 0.5f); }
                m.Poner("resbala", 0.1f); m.Poner("rapido_aceite", 0.1f, AceiteAmigo);
            }
        }
        static bool Pisa(Cuerpo c, Objeto o) { return V2.Dist2(c.Mov.Pos.XZ, o.Pos.XZ) <= o.Radio * o.Radio && Math.Abs(c.Mov.Pos.Y - o.Pos.Y) < 1f && c.Mov.Estado != Estado.Adentro; }
        /// <summary>El queso funciona cuando ya cayó (Radio = a cuántos metros se huele). Cada una pica una sola vez por queso.</summary>
        void TickQueso(Objeto o, float dt)
        {
            if (o.Radio < 1f) return; bool comen = false;
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc n = S.Npcs[i]; float d = V3.Dist(n.Pos, o.Pos); if (d > o.Radio) continue;
                if (n.Tiene("encantada")) { comen |= d < 1.3f && Encanto(n) == o.Id; continue; }
                if (!EsEnemiga(n) && n.Ficha.Id != "quiltro" || n.Tiene("harto")) continue;
                n.Poner("harto", o.Queda + 0.5f); Encantar(n, o, EsJefa(n) ? o.Queda * 0.5f : o.Queda); S.Visual("corazones", n.Pos + Cabeza, 1f, n.Id);
            }
            if (comen && (int)o.T != (int)(o.T + dt)) { S.Sonido("comer", o.Pos); if (o.Extra < 3) o.Extra++; }
        }
    }
}
