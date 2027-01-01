using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Los 24 mini poderes. No se aprietan: siempre están o saltan solos con algo normal (correr, caerse, pegar, quedarse solo), así que sirven igual si al amigo lo maneja la máquina.
    /// Aquí van el estado, los ganchos de la sala y el reparto. MiniCuerpo tiene los que chocan y ruedan, MiniGolpes los que responden a un golpe y MiniGrupo los que dependen de los demás.
    /// </summary>
    public sealed partial class ModuloMiniPoderes : Modulo
    {
        /// <summary>Lo que recuerda de cada amigo. Los nombres genéricos (T, Cuenta, N) los explica cada mini poder.</summary>
        sealed class Est
        {
            public Monito M; public MiniPoder P;
            public float Espera, T, Cuenta, Eco, Seg; public int N; public V3 Impulso; public bool Va;
            public int Quien, TickQuien = -9, TickTapa = -9, TickBota = -9;             // quién le pegó recién, cuándo paró un golpe (la caída del mismo tick no corre) y cuándo se cayó
            public Estado Antes; public float RapidezAntes, Giro, Rodo; public bool Rodaba;
            public float Compas, Tren, Linea, Contagio; public int Vagon, TickTren = -9; public float Tira; public bool Pegado, Avisado;     // lo que le dan los demás, en segundos. Tira = velocidad del que lleva adelante en el trencito
            public int Carga = -1, Slot = -1;                             // última carga mostrada en la interfaz
        }

        readonly Dictionary<int, Est> porId = new Dictionary<int, Est>(); readonly List<Est> todos = new List<Est>(); bool rebota; float lineaJefa;

        protected override void AlConectar() { S.AlHerir += AlHerir; S.AlCaer += AlCaer; S.AlRevivir += AlRevivir; S.AlBotar += AlBotar; S.AlAviso += AlAviso; S.AlTerminar += m => { if (!m.Fantasma) Apagar(De(m)); }; }
        public override void IniciarRun() { Limpiar(); Conocer(); }
        public override void TerminarRun() { Limpiar(); }
        void Limpiar() { porId.Clear(); todos.Clear(); rebota = false; lineaJefa = 0f; }

        /// <summary>Los fantasmas no tienen mini poder: el suyo sigue en el cuerpo que quedó durmiendo.</summary>
        void Conocer() { for (int i = 0; i < S.Monitos.Count; i++) if (!S.Monitos[i].Fantasma) De(S.Monitos[i]); }
        /// <summary>Se cayó o se durmió: lo que estaba haciendo se corta.</summary>
        static void Apagar(Est e) { e.T = e.Giro = e.Cuenta = e.Seg = 0f; e.Rodaba = e.Va = false; }
        /// <summary>El estado de ese amigo. La primera vez le pone el porte y la vida que le tocan.</summary>
        Est De(Monito m)
        {
            Est e; if (porId.TryGetValue(m.Id, out e)) return e;
            e = new Est { M = m, P = MiniPoderes.De(m.Ficha.Id) }; porId[m.Id] = e; todos.Add(e); m.Radio = e.P.Radio; m.VidaMax *= e.P.Vida; m.Vida *= e.P.Vida; return e;
        }

        // ---------- cada tick ----------
        public override void Tick(float dt)
        {
            if (lineaJefa > 0f) lineaJefa -= dt;
            Conocer();
            for (int i = 0; i < todos.Count; i++)
            {
                Est e = todos[i]; Monito m = e.M; if (e.Espera > 0f) e.Espera -= dt; if (e.Eco > 0f) e.Eco -= dt;
                if (e.Compas > 0f) e.Compas -= dt; if (e.Tren > 0f) e.Tren -= dt; if (e.Linea > 0f) e.Linea -= dt; if (e.Contagio > 0f) e.Contagio -= dt;
                m.Visible *= e.P.Visible; if (!m.Vivo || m.Llego) continue;
                switch (e.P.Cual)
                {
                    case Mini.Musculoso: if (m.Cargando != 0) Llevar(m); break;
                    case Mini.Obeso: Lata(e, dt); break;
                    case Mini.SinAmigos: Solo(e, dt); break;
                    case Mini.Lloroso: Llanto(e, dt); break;
                    case Mini.Imparable: Rabioso(e, dt); break;
                    case Mini.Rueda: RodarSolo(e, dt); if (e.Rodaba) m.Visible *= MiniPoderes.BolaVisible; break;      // va con la marca de agachado, pero no va escondido
                    case Mini.Cerro: if (Toca(e, 5)) Cerro(e); break;
                    case Mini.Touch: Touch(e, dt); break;
                    case Mini.Empanizado: if (e.T > 0f) { e.T -= dt; if (e.T <= 0f) Muestra("mini_costra", m, 0f); } break;
                    case Mini.Mullet: Mullet(e); break;
                    case Mini.Compas: if (Toca(e, 3)) Compas(e); break;
                    case Mini.A50: Bateria(e, dt); break;
                    case Mini.Tren: if (Toca(e, 3)) Tren(e); break;
                    case Mini.UltimaHora: Noticia(e, dt); break;
                    case Mini.LlegoEn5: LlegoEn5(e, dt); break;
                    case Mini.Pez: if (e.T > 0f) e.T -= dt; if (Toca(e, 3)) Pez(e); break;
                    case Mini.Guantes: if (e.T > 0f) { e.T -= dt; if (e.T <= 0f) e.N = 0; } break;
                    case Mini.Linea8: if (e.T > 0f) e.T -= dt; if (Toca(e, 3)) Linea(e); break;
                }
                if (m.Jugador >= 0 && Toca(e, 5)) Carga(e);
            }
        }
        public override void Despues(float dt)
        {
            for (int i = 0; i < todos.Count; i++)
            {
                Est e = todos[i]; Monito m = e.M; if (!m.Vivo || m.Llego) continue;
                if (e.P.Cual == Mini.Enorme) Arrollar(e); else if (e.P.Cual == Mini.Rueda) Rodar(e, dt);
                if (e.Antes == Estado.Flop && m.Mov.Estado == Estado.DePie && e.P.Cual == Mini.Empanizado) { e.T = MiniPoderes.CostraDura; Muestra("mini_costra", m, e.T); }
                e.Antes = m.Mov.Estado;
            }
        }
        bool Toca(Est e, int ticks) { return (S.Tick + e.M.Id) % ticks == 0; }

        // ---------- ganchos de la sala ----------
        /// <summary>Solo lee el estado: la red también lo llama para mandarle el resultado al cliente.</summary>
        public override void AlMover(Monito m, ref ParamMov p)
        {
            Est e; if (!porId.TryGetValue(m.Id, out e)) return; float k = 1f, propia = p.Velocidad;
            switch (e.P.Cual)
            {
                case Mini.Musculoso: p.Modo |= ModoMov.Trepador; break;
                case Mini.Obeso: p.Modo |= ModoMov.Pesado; break;
                case Mini.SinAmigos: if (e.Va) k *= MiniPoderes.SoloVel; break;
                case Mini.Imparable: if (e.T > 0f) { k *= MiniPoderes.RabiaVel; p.PilaInfinita = true; } if (e.Giro > 0f) { p.Quieto = true; p.Modo |= ModoMov.Gira; } break;
                case Mini.Rueda: if (m.Cargando != 0) break; p.Modo |= ModoMov.Rueda; if (e.Va) p.Modo |= ModoMov.RuedaSola; break;
                case Mini.Cerro: p.Modo |= ModoMov.Cerro | ModoMov.Trepador; break;
                case Mini.Caminante: p.Modo |= ModoMov.Caminante; break;
                case Mini.Tren: if (e.Va) { k *= MiniPoderes.TrenVel; p.Aguante *= MiniPoderes.TrenPila; } break;
                case Mini.UltimaHora: if (e.T > 0f && e.Va) k *= MiniPoderes.NoticiaVel; break;
                case Mini.Pez: if (e.T > 0f) k *= MiniPoderes.PezVel; break;
            }
            if (e.Contagio > 0f) p.Modo |= ModoMov.Cerro | ModoMov.Trepador;
            if (e.Compas > 0f) { p.Modo |= ModoMov.Firme; k *= MiniPoderes.CompasVel; }
            if (e.Linea > 0f) k *= MiniPoderes.LineaVel;
            p.Velocidad = propia * Mate.Limitar(k, MiniPoderes.VelMin, MiniPoderes.VelMax); if (e.Tren <= 0f) return;
            // en el trencito: 12% más, sin quedarse abajo y sin pasar por encima al de adelante. Nunca va más lento que sin tren
            p.Aguante *= MiniPoderes.TrenPila; float con = propia * Mate.Limitar(k * MiniPoderes.TrenVel, MiniPoderes.VelMin, MiniPoderes.VelMax);
            con = e.Pegado ? Math.Min(con, e.Tira * MiniPoderes.TrenAfloja) : Math.Max(con, Math.Min(e.Tira, propia * MiniPoderes.VelMax)); p.Velocidad = Math.Max(p.Velocidad, con);
        }

        public override float AlDanar(Cuerpo v, Entidad quien, float dano, string causa)
        {
            Monito m = v as Monito; if (dano <= 0f || m == null || quien == null || quien == v) return dano;
            Est e = De(m); e.Quien = quien.Id; e.TickQuien = S.Tick; if (!m.EnPie) return dano;
            if (Parar(e, quien)) return 0f;
            if (e.P.Cual == Mini.Empanizado && e.T > 0f) { Quebrar(e); dano *= MiniPoderes.CostraDano; }
            else if (e.P.Cual == Mini.Imparable && e.T > 0f) dano *= MiniPoderes.RabiaDano;
            if (e.Linea > 0f) dano *= MiniPoderes.LineaDano;
            if (Tapado(m, quien)) dano *= MiniPoderes.EnormeTapa;
            return dano;
        }

        public override bool AlFlop(Cuerpo c, string causa, ref V3 impulso, ref float segundos, ref float suelta)
        {
            Monito m = c as Monito; if (m == null) return true; Est e = De(m); Mini mini = e.P.Cual;
            if (causa == "tropiezo" || causa == "waja" || causa == "caida")                      // se cayó solo: el piso les gana a casi todos
            {
                if (mini == Mini.Imparable && (causa == "waja" && Suelto(m) || e.T > 0f || e.Giro > 0f)) return false;
                if (mini == Mini.Rueda && e.Rodaba && causa == "tropiezo") return false;
                if (mini == Mini.Caminante && causa == "tropiezo" && !m.Ent.Tiene(Boton.Correr)) return false;
            }
            else if (causa != "touch")
            {
                if (e.TickTapa == S.Tick) return false; Entidad q = Atacante(e); bool jefa = EsJefa(q);
                if (e.Linea > 0f && AguantaLinea(e, q, jefa) || Parar(e, q)) return false;
                switch (mini)
                {
                    case Mini.Imparable: if (e.T <= 0f && e.Giro <= 0f) break; S.Visual("chispas", m.Pos, 1f, m.Id); return false;
                    case Mini.Enorme:
                        if (jefa) { impulso = impulso * MiniPoderes.EnormeJefa; break; }
                        Correr(m, impulso, MiniPoderes.EnormeAguanta); m.Mov.Pila = Math.Max(0f, m.Mov.Pila - MiniPoderes.EnormePila); S.Visual("polvo", m.Pos, 1f, m.Id); return false;
                    case Mini.Obeso:
                        if (jefa) { impulso = impulso * MiniPoderes.ObesoJefa; break; }
                        Correr(m, impulso, MiniPoderes.ObesoAguanta); Muestra("mini_rebote", m, 1f); Rebotar(q, m, MiniPoderes.ObesoRebote); return false;
                    case Mini.Empanizado: if (e.T <= 0f) break; Quebrar(e); return false;
                    case Mini.Rueda: if (!e.Rodaba || jefa) break; return false;
                    case Mini.Touch: if (Atrasar(e, impulso, segundos)) return false; break;
                }
            }
            if (mini == Mini.Piscola) { segundos = Math.Max(0.5f, segundos * MiniPoderes.PiscolaSuelo); suelta = 0f; Muestra("mini_vaso", m, segundos); }
            e.TickBota = S.Tick; return true;
        }

        public override bool AlEmpujar(Cuerpo c, ref V3 impulso)
        {
            Monito m = c as Monito; if (m == null) return true; Est e = De(m); if (e.TickTapa == S.Tick) return false;
            if (impulso.Largo > 3f && Parar(e, Atacante(e))) return false;
            float k = 1f;
            switch (e.P.Cual) { case Mini.Imparable: if (e.T > 0f || e.Giro > 0f) k = 0.15f; break; case Mini.Enorme: k = 0.4f; break; case Mini.Obeso: k = 0.35f; break; case Mini.Rueda: if (e.Rodaba) k = 0.5f; break; }
            if (e.Linea > 0f) k *= 0.3f; impulso = impulso * k; return true;
        }

        /// <summary>El golpe que se paró tampoco lo deja viendo estrellas (el chancletazo a distancia), y a Lillo con rabia o regando no lo aturde nada.</summary>
        public override bool AlAturdir(Cuerpo c, ref float segundos)
        { Monito m = c as Monito; if (m == null) return true; Est e = De(m); return e.TickTapa != S.Tick && !(e.P.Cual == Mini.Imparable && (e.T > 0f || e.Giro > 0f)); }

        public override bool Golpe(Monito m, V2 dir)
        {
            Est e = De(m); if (e.P.Cual == Mini.Imparable) return Chorro(e, dir);
            if (e.P.Cual == Mini.Guantes) { if (e.Va) e.N = 0; e.Va = true; }                     // Va = el anterior quedó en el aire
            return false;
        }

        public override void AlPegar(Monito quien, Cuerpo a, ref V3 impulso, ref float flop)
        {
            Est e = De(quien); Npc n = a as Npc; bool mala = n != null && Mala(n), jefa = EsJefa(a);
            switch (e.P.Cual)
            {
                case Mini.Musculoso:
                    impulso = (impulso.XZ * MiniPoderes.MusculoFuerza).Con(impulso.Y); quien.Mov.Pila = Math.Max(0f, quien.Mov.Pila - MiniPoderes.MusculoPila); S.Visual("onda", a.Pos, 1f, quien.Id);
                    if (n == null) flop = 1.3f; else if (mala && !jefa && !n.Tiene("mini_musculo")) { flop = Reglas.FlopMin; n.Poner("mini_musculo", MiniPoderes.MusculoBota); }
                    break;
                case Mini.Imparable:
                    if (e.T <= 0f) break; impulso = (impulso.XZ * MiniPoderes.RabiaFuerza).Con(impulso.Y); S.Visual("onda", a.Pos, 1.5f, quien.Id);
                    if (mala) { S.Danar(n, quien, MiniPoderes.RabiaExtra, "la rabia de Lillo"); if (!jefa) flop = 1.1f; } else if (n == null) flop = 1.3f;
                    break;
                case Mini.Guantes: e.Va = false; Gancho(e, a, mala, jefa, ref impulso, ref flop); break;
            }
            if (a is Monito) Webeo(De((Monito)a), quien);
        }
        /// <summary>Un amigo webeando también cuenta como golpe, pero no como para que lo consuelen con vida.</summary>
        void Webeo(Est v, Monito quien)
        {
            v.Quien = quien.Id; v.TickQuien = S.Tick;
            if (v.P.Cual == Mini.Imparable) Rabia(v, MiniPoderes.RabiaBotada); else if (v.P.Cual == Mini.Lloroso) Llorar(v, false); else if (v.P.Cual == Mini.Stickers) Stickers(v, quien);
        }

        void AlHerir(Cuerpo c, Entidad quien, float dano, string causa)
        {
            Monito m = c as Monito; if (m == null || quien == null || quien == c || S.Fase != Fase.Run) return; Est e = De(m);
            if (e.P.Cual == Mini.Stickers) Stickers(e, quien as Cuerpo); else if (e.P.Cual == Mini.Lloroso) Llorar(e, !(quien is Monito)); else if (e.P.Cual == Mini.Imparable) Rabia(e, MiniPoderes.RabiaGolpe);
        }
        void AlBotar(Cuerpo c, string causa)
        {
            for (int i = 0; i < todos.Count; i++)
            {
                Est e = todos[i];
                if (e.P.Cual == Mini.Foto && e.M != c) Foto(e, c);
                else if (e.M != c) continue;
                else if (e.P.Cual == Mini.A50) A50(e); else if (e.P.Cual == Mini.Compas) Desarmar(e); else if (e.P.Cual == Mini.Tren) Descarrilar(e);
            }
        }
        void AlCaer(Monito m, Entidad quien, string causa)
        {
            for (int i = 0; i < todos.Count; i++)
            {
                Est e = todos[i];
                if (e.M == m) { Apagar(e); if (e.P.Cual == Mini.A50) A50(e); continue; }
                if (!e.M.EnPie) continue; float d = V3.Dist(e.M.Pos, m.Pos);
                if (e.P.Cual == Mini.Foto) Foto(e, m); else if (e.P.Cual == Mini.Lloroso) { if (d < MiniPoderes.LlantoAmigo) Llorar(e, true); }
                else if (e.P.Cual == Mini.Imparable) { if (d < MiniPoderes.LlantoAmigo) Rabia(e, MiniPoderes.RabiaAmigo); } else if (e.P.Cual == Mini.UltimaHora && d < MiniPoderes.NoticiaRadio) DarNoticia(e, m);
            }
        }
        void AlRevivir(Monito m, Monito quien)
        { if (quien == null) return; Est e = De(quien); if (e.P.Cual != Mini.UltimaHora || e.N != m.Id || e.T <= 0f) return; e.T = 0f; S.Decir(quien, "Exclusiva, chavales: " + m.Ficha.Nombre + " está de pie"); }
        void AlAviso(string clave, Entidad quien, string txt)
        {
            Monito m = quien as Monito; if (m == null || m.Fantasma || clave != "tomo" && clave != "waja" && clave != "se_cayo") return; Est e = De(m);
            if (clave == "se_cayo") { if (e.P.Cual == Mini.A50 && e.TickBota == S.Tick && txt == Cosas.Celular + ":" + m.Ficha.Id) e.T = MiniPoderes.A50Vuelve; }      // solo si lo botaron: el que dejó en el suelo para cargar a alguien o pasárselo a otro, ahí se queda
            else if (clave == "waja") { if (e.P.Cual == Mini.Imparable) Regar(e); }
            else if (e.P.Cual == Mini.Piscola && m.Tiene("copete")) { m.Poner("copete", Reglas.CopeteDura * MiniPoderes.PiscolaDura, m.Fuerza("copete", 1f)); Muestra("mini_vaso", m, 1f); }
        }

        // ---------- ayudas ----------
        static readonly Func<Npc, bool> esMala = n => Mala(n), esMalaDePie = n => Mala(n) && n.Mov.Estado != Estado.Flop;
        static bool Mala(Npc n) { return n.Hostil && n.Dueno == 0 && !n.Borrar && n.Mov.Estado != Estado.Adentro; }
        static bool EsJefa(Entidad e) { Npc n = e as Npc; return n != null && n.Ficha.Clase == "jefa"; }
        static bool Suelto(Monito m) { return m.EnPie && (m.Mov.Estado == Estado.DePie || m.Mov.Estado == Estado.Aire); }
        /// <summary>Quien le está pegando en este mismo tick, o null.</summary>
        Entidad Atacante(Est e) { return e.TickQuien == S.Tick ? S.Buscar(e.Quien) : null; }
        static V2 Hacia(Entidad de, Entidad a) { V2 d = a.Pos.XZ - de.Pos.XZ; return d.Largo2 > 0.0025f ? d.Normal : Mate.Dir(de.Rumbo); }
        static void Correr(Monito m, V3 impulso, float k) { m.Mov.Vel = m.Mov.Vel + (impulso.XZ * k).Con(0f); }
        /// <summary>Aviso visual de un mini poder: A = de quién es, N = segundos que dura (0 = se acabó) o lo que diga el contrato.</summary>
        void Muestra(string clave, Entidad de, float n) { S.Visual(clave, de.Pos, n, de.Id); }
        /// <summary>Lo mismo, repetido cada 2 s mientras dure, para que lo vea quien llega después.</summary>
        void Repite(Est e, string clave) { if (e.Eco > 0f) return; e.Eco = 2f; Muestra(clave, e.M, 2.4f); }
        /// <summary>El golpe de casi todos: a la gente la bota, a una jefa solo la frena.</summary>
        void Botar(Npc n, V2 dir, float fuerza, float segundos, Monito por, float dano, string causa)
        {
            bool jefa = EsJefa(n); S.Sonido("golpe", n.Pos); S.Visual("estrellas", n.Pos, 1f, n.Id); S.Danar(n, por, jefa ? dano * 0.7f : dano, causa); if (n.Borrar) return;
            if (jefa) { S.Empujar(n, (dir * (fuerza * 0.4f)).Con(0.5f)); n.Poner("lento_mini", 1.5f, 0.7f); } else S.Flop(n, (dir * fuerza).Con(2.4f), segundos);
        }
        /// <summary>El que pegó sale para atrás. Con rebota se corta la cadena si dos rebotan entre sí.</summary>
        void Rebotar(Entidad quien, Monito m, float fuerza)
        {
            Cuerpo c = quien as Cuerpo; if (c == null || rebota || V3.Dist(c.Pos, m.Pos) > 3.2f) return; rebota = true; V2 d = Hacia(m, c);
            S.Visual("chispas", c.Pos, 1f, c.Id); if (EsJefa(c)) S.Empujar(c, (d * (fuerza * 0.5f)).Con(0.5f)); else S.Flop(c, (d * fuerza).Con(2.2f), Reglas.FlopMin);
            rebota = false;
        }
        /// <summary>Lo que muestra la tarjeta del jugador: 0 vacío, 1 listo o lleno. Va en décimos y solo cuando cambia.</summary>
        void Carga(Est e)
        {
            float v; switch (e.P.Cual)
            {
                case Mini.Imparable: v = e.T > 0f ? e.T / MiniPoderes.RabiaDura : e.Cuenta / 100f; break;
                case Mini.Guantes: v = e.N / 3f; break;
                case Mini.Empanizado: v = e.T / MiniPoderes.CostraDura; break;
                case Mini.SinAmigos: v = e.N; break;
                case Mini.UltimaHora: v = e.T / MiniPoderes.NoticiaDura; break;
                case Mini.Compas: case Mini.Tren: case Mini.Linea8: v = e.Va ? 1f : 0f; break;
                default: v = e.P.Espera > 0f && e.Espera > 0f ? 1f - e.Espera / e.P.Espera : 1f; break;
            }
            int c = (int)(Mate.Uno(v) * 10f); if (c == e.Carga && e.Slot == e.M.Jugador) return; e.Carga = c; e.Slot = e.M.Jugador;
            S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "mini_carga", A = e.M.Id, N = c / 10f, Para = e.Slot });
        }
    }
}
