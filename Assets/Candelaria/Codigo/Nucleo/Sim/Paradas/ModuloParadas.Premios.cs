using System;
using System.Collections.Generic;

namespace Cande
{
    // Lo que se gana, cuánto dura y cómo se nota. Efectos que quedan puestos en el monito, para que otros módulos los lean:
    // guata_llena, respeto, maletin, en_la_dura (Fuerza = cargas), rapido_racha (1,05) y noche_historica.
    public sealed partial class ModuloParadas
    {
        public const float GuataSegundos = 240f, RespetoSegundos = 240f, VoladoSegundos = 40f, TodaLaNoche = 1e6f;
        /// <summary>Con la guata vacía da más sueño: segundos sin parar en ninguna parte y cuánto más rápido sube desde ahí. Así, irse directo a una casa lejos casi nunca alcanza.</summary>
        public const float VaciaUno = 150f, VaciaDos = 240f, VaciaExtraUno = 0.5f, VaciaExtraDos = 1.1f;

        readonly HashSet<string> sellos = new HashSet<string>(); int nivelRacha, sinSufijo = -1;
        /// <summary>Paradas distintas que lleva ganadas el grupo.</summary>
        public int Sellos { get { return sellos.Count; } }
        public bool TieneSello(string parada) { return sellos.Contains(parada); }
        public bool EnRacha { get { return nivelRacha >= 1; } }
        /// <summary>5 sellos: el final bueno vale 1 punto más. ModuloFinales lo suma con el aviso "noche_historica", que sale una vez por cada monito.</summary>
        public bool NocheHistorica { get { return nivelRacha >= 2; } }

        /// <summary>Todavía no tiene el premio de esa parada.</summary>
        public bool LeFalta(Monito m, string parada) { return !De(m).Premios.Contains(parada); }
        internal bool LeFaltaAAlguien(string parada) { foreach (Monito m in S.Monitos) if (m.EnPie && LeFalta(m, parada)) return true; return false; }
        /// <summary>Paró en alguna parte: se le pasa la guata vacía.</summary>
        internal void Paro(Monito m) { De(m).SinParar = 0f; }

        /// <summary>Ganaron: cada uno de los que participó recibe lo suyo, una sola vez por noche.</summary>
        internal void Premiar(MisionParada x, bool perfecta)
        {
            sellos.Add(x.Id); MisionCorta c = x as MisionCorta;
            for (int i = 0; i < x.Gente.Count; i++)
            {
                Monito m = x.Gente[i]; if (!m.Vivo || m.Llego) continue; Persona p = De(m); p.SinParar = 0f; if (x.LugarId != "") S.Parada(m, x.LugarId);
                if (!p.Premios.Add(x.Id)) { S.Despabilar(m, SuenoConsuelo); S.Toast(m, "Este premio ya lo tenías. Igual despierta un poco", 0); continue; }
                if (c != null) c.Dar(m, perfecta); else Dar(m, p, x.Id, perfecta); S.Visual("confeti", m.Pos + new V3(0, 1.6f, 0), 1f, m.Id);
            }
            S.Sonido("magia", x.Centro, 0.8f, 40f); Rachas();
        }
        /// <summary>El premio de una parada que se jugó en un encuentro de la calle.</summary>
        internal void PremiarSolo(MisionParada x, Monito m) { Persona p = De(m); p.SinParar = 0f; if (!p.Premios.Add(x.Id)) return; sellos.Add(x.Id); MisionCorta c = x as MisionCorta; if (c != null) c.Dar(m, false); else Dar(m, p, x.Id, false); Rachas(); }

        void Dar(Monito m, Persona p, string id, bool perfecta)
        {
            switch (id)
            {
                case "mcdo":
                    S.Despabilar(m, 50f); m.Curadera = Math.Max(Reglas.CuraderaPiso, m.Curadera - 12f); if (p.Guata <= 0f) m.VidaMax *= 1.2f; p.Guata = GuataSegundos; p.GolpeGratis = true; m.Poner("guata_llena", GuataSegundos); S.Curar(m, 60f); S.Sonido("eructo", m.Pos, 0.7f, 20f);
                    Sello(m, id, "Guata llena", "20% más de vida y no sueltas nada al primer golpe. 4 minutos", GuataSegundos); if (perfecta) { Regalo(m, S.Azar.Uno(Juguetes)); S.Toast(m, "Pedido perfecto: viene con juguete", 1); }
                    break;
                case "copec":
                    S.Despabilar(m, 40f); S.Curar(m, 30f); if (m.TieneCelular) m.Bateria = 100f; p.Respeto = RespetoSegundos; m.Poner("respeto", RespetoSegundos); Sello(m, id, "Respeto", "Empujas 25% más fuerte y las enemigas la piensan antes de atacarte. 4 minutos", RespetoSegundos); if (perfecta) Plata(m, 2);
                    break;
                case "liquidos":
                    S.Despabilar(m, 30f); p.Maletin = true; p.Tragos = perfecta ? 3 : 2; m.Poner("maletin", TodaLaNoche); Sello(m, id, "El maletín", p.Tragos + " tragos colgando del cuello, y el copete te dura 50% más toda la noche", -1f); Premio(m, "maletin", "Trago del maletín", p.Tragos, -1f); S.Toast(m, "Con la mano vacía, usar = un trago del maletín", 0);
                    break;
                case "plaza":
                    S.Despabilar(m, 35f); p.Dura += perfecta ? 2 : 1; m.Poner("en_la_dura", TodaLaNoche, p.Dura); Sello(m, id, "En la dura", "40 segundos volado cuando quieras: te ven menos y la comida cura más", -1f); Premio(m, "dura", "En la dura", p.Dura, -1f);
                    break;
            }
        }
        static readonly string[] Juguetes = { "bocina", "bocina", "linterna_buena", "cono" };
        /// <summary>A la mano si le cabe; si no, queda a sus pies.</summary>
        internal void Regalo(Monito m, string item) { if (S.Dar(m, item)) return; Objeto o = S.CrearObjeto(TipoObjeto.Item, m.Pos + (Mate.Dir(m.Rumbo) * 0.8f).Con(0.05f), 180f, m.Id, item); if (mundo != null && LocalDe(m) != null) o.Pos = mundo.CaminableEn(o.Pos) + new V3(0, 0.05f, 0); }
        internal void Plata(Monito m, int n) { if (!S.DarPlata(m, n)) { Regalo(m, Cosas.Lucas); S.Objetos[S.Objetos.Count - 1].Cantidad = n; } }
        internal void Sello(Monito m, string id, string titulo, string detalle, float segundos) { if (m.Jugador < 0) return; S.Toast(m, titulo + ": " + detalle, 1); S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = AvisosParada.Sello + "|" + id + "|" + titulo + "|" + detalle, A = sellos.Count, N = segundos, Pos = m.Pos, Para = m.Jugador }); }
        void Premio(Monito m, string clave, string nombre, int usos, float queda) { if (m.Jugador >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = AvisosParada.Premio + "|" + clave + "|" + nombre, A = usos, N = queda, Pos = m.Pos, Para = m.Jugador }); }

        /// <summary>Mensaje "premio" (Txt = maletin o dura; vacío = lo que tenga). También sirve apretar usar con la mano vacía.</summary>
        public bool UsarPremio(Monito m, string cual)
        {
            if (!m.EnPie || m.Mini != "" || m.Cargando != 0) return false; Persona p = De(m);
            if ((cual == "maletin" || cual == "") && p.Tragos > 0) { p.Tragos--; S.Tomar(m, 12f, "maletin"); S.Curar(m, 10f); Premio(m, "maletin", "Trago del maletín", p.Tragos, p.Tragos > 0 ? -1f : 0f); return true; }
            if ((cual == "dura" || cual == "") && p.Dura > 0)
            {
                if (m.Tiene("volado")) return false; p.Dura--; m.Poner("volado", VoladoSegundos); m.Poner("bajon", VoladoSegundos, 1.6f); if (p.Dura > 0) m.Poner("en_la_dura", TodaLaNoche, p.Dura); else m.Sacar("en_la_dura"); if (m.Curadera > 75f) m.Poner("palida", 7f);
                S.Visual("humo", m.Pos + new V3(0, 1.5f, 0), 2f, m.Id); S.Toast(m, "Definitivo. 40 segundos en la dura", 1); Premio(m, "dura", "En la dura", p.Dura, p.Dura > 0 ? -1f : 0f); S.Aviso("volado", m); return true;
            }
            return false;
        }

        void TickPremios(Monito m, Persona p, float dt)
        {
            p.SinParar += dt; if (p.En == null && p.SinParar > VaciaUno && m.Mov.Estado != Estado.EnAuto) { m.Sueno = Math.Min(100f, m.Sueno + Reglas.SuenoPorSeg * dt * (p.SinParar > VaciaDos ? VaciaExtraDos : VaciaExtraUno)); if (p.SinParar - dt <= VaciaUno) S.Toast(m, "Con la guata vacía da más sueño. Para en alguna parte", 2); }
            if (p.Guata > 0f) { p.Guata -= dt; if (p.Guata <= 0f) { p.GolpeGratis = false; m.VidaMax /= 1.2f; m.Vida = Math.Min(m.Vida, m.VidaMax); Premio(m, "guata_llena", "Guata llena", -1, 0f); S.Toast(m, "Se te pasó la guata llena", 0); } }
            if (p.Respeto > 0f) { p.Respeto -= dt; if (p.Respeto <= 0f) Premio(m, "respeto", "Respeto", -1, 0f); else if (p.En == null && S.Tick % 3 == 0) QueDuden(m); }
            if (m.Apreto(Boton.Item) && m.ItemActual == "" && m.Mini == "" && (p.Tragos > 0 || p.Dura > 0)) UsarPremio(m, "");
        }
        static readonly string[] Dudas = { "¿Y este quién es?", "Mmm… a ese lo conozco", "Dicen que en la Copec…" };
        /// <summary>Las comunes que ya le iban a pegar se quedan pensándolo un segundo (cada una, cada 8 s). A las jefas les da lo mismo.</summary>
        void QueDuden(Monito m)
        {
            for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (n.Borrar || !n.Hostil || n.Objetivo != m.Id || n.Extra != 1 || n.Ficha.Clase == "jefa" || n.Tiene("dudo")) continue; n.Poner("dudo", 8f); S.Aturdir(n, 1f); S.DecirUna(n, Dudas, 25f); }
        }
        void MasFuerte(Monito m, Cuerpo c) { if (De(m).Respeto <= 0f) return; S.Empujar(c, (Mate.Dir(m.Mov.Rumbo) * (Reglas.EmpujonFuerza * Copete.Empuje(m.Curadera) * 0.25f)).Con(0.5f)); }

        // ---------- sellos y rachas ----------
        void Rachas()
        {
            int nivel = sellos.Count >= 5 ? 2 : sellos.Count >= 3 ? 1 : 0;
            while (nivelRacha < nivel)
            {
                nivelRacha++; bool dos = nivelRacha == 2; S.Emitir(new Evento { Tipo = TipoEvento.Toast, Txt = dos ? "NOCHE HISTÓRICA: el final bueno vale 1 punto más" : "¡EN RACHA! 3 sellos: todos 5% más rápido", N = 1, Para = -1 });
                S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = AvisosParada.Racha + "|" + nivelRacha, A = sellos.Count, Para = -1 }); if (!dos) S.Aviso("en_racha", null);
            }
            if (nivelRacha == 0 || S.Tick % 10 != 0) return;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (m.Fantasma) continue; if (nivelRacha >= 2 && !m.Tiene("noche_historica")) { m.Poner("noche_historica", TodaLaNoche); S.Aviso("noche_historica", m); }      // uno por uno, también a los que ya se durmieron: Finales le suma el punto a cada quien
                if (!m.EnPie) continue;
                if (!m.Tiene("rapido_racha")) { float antes = S.Param(m).Velocidad; m.Poner("rapido_racha", TodaLaNoche, 1.05f); if (sinSufijo < 0) sinSufijo = S.Param(m).Velocidad > antes * 1.01f ? 0 : 1; }
                // si la sala todavía no multiplica los efectos "rapido_algo" (Cuerpo.Rapidez), va por la clave de siempre, sin pisar la de nadie
                if (sinSufijo == 1 && (!m.Tiene("rapido") || m.Fuerza("rapido", 1f) == 1.05f)) m.Poner("rapido", 0.6f, 1.05f);
            }
        }
    }
}
