using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Lo que hace cada recuerdo. Casi todos se resuelven aquí mirando lo que pasa; los que dependen de otro módulo salen por S.Gratis o por un efecto (ver CONTRATO.md).</summary>
    public sealed partial class ModuloFinales
    {
        const float Siempre = 99999f, Alcance = 14f, RadioPano = 9f;

        void Equipar(Cuenta c, string recuerdo)
        {
            Monito m = c.M; string id = recuerdo ?? ""; int k = id.IndexOf('+'); if (k >= 0) { c.Sifilis = true; id = id.Substring(0, k); } FichaRecuerdo r = Recuerdos.Buscar(id); if (r == null && !c.Sifilis) return; if (id == "sifilis") c.Sifilis = true; c.R = r != null ? r.Id : ""; c.Usos = r != null ? r.Usos : 0;
            switch (c.R)
            {
                case "crocs": m.Poner("no_resbala", Siempre); break;
                case "toalla": m.Poner("seco", Siempre); break;
                case "almohada": c.Colchon = 30f; break;
                case "completo_frio": S.Dar(m, "completo"); break;
                case "llavero": S.DarPlata(m, 2); break;
                case "zapatillas": m.Poner("rapido_zapatillas", Siempre, 1.06f); break;
                case "chaleco": m.Poner(ModuloConos.DeLaObra, Siempre); break;
            }
            if (r != null) Quedan(c);
        }
        void Quedan(Cuenta c) { int s = Slot(c.M); if (s >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Hub, Txt = "recuerdo|" + c.R, N = Recuerdos.Buscar(c.R).Usos == 0 ? -1f : c.Usos, Para = s }); }
        /// <summary>Gasta un uso. false si ya no quedan o si trajo otro.</summary>
        bool Gastar(Cuenta c, string id, string dice) { if (c.R != id || c.Usos <= 0) return false; c.Usos--; if (dice != null) S.Toast(c.M, dice, 1); Quedan(c); return true; }

        /// <summary>S.Gratis: "uber", "tienda:lugar", "reja" o "pacos".</summary>
        bool Cortesia(Monito m, string que)
        {
            Cuenta c; if (m.Fantasma || !cuentas.TryGetValue(m.Id, out c)) return false; string t = Cosas.Tipo(que);
            if (t == "reja") return c.R == "llave_repuesto"; if (t == "pacos") return Gastar(c, "donuts", null); if (t == "uber") { if (!Gastar(c, "cinco_estrellas", "Cinco estrellas: va por la casa y llega")) return false; m.Poner("uber_seguro", 180f); return true; }
            if (t != "tienda" || c.R != "tarjeta" || c.Tiendas.Contains(que)) return false; c.Tiendas.Add(que); S.Toast(m, "Cliente frecuente: va por la casa", 1); return true;
        }

        // ---------- lo que se mira cada tick ----------
        public override void Tick(float dt)
        {
            for (int i = 0; i < todas.Count; i++)
            {
                Cuenta c = todas[i]; Monito m = c.M; if (m.Llego || !m.Vivo) continue; c.SuenoAntes = m.Sueno;
                switch (c.R)
                {
                    case "crocs": m.Sacar("resbala"); break;
                    case "toalla": if ((S.Run.Mods & Modificador.Lluvia) != 0) m.Sacar("resbala"); break;
                    case "bolsa": if (m.Waja >= 0.93f && m.EnPie && Gastar(c, "bolsa", "Alcanzaste a sacar la bolsa. Un caballero")) { m.Waja = 0f; m.Wajas++; m.Curadera = Math.Max(Reglas.CuraderaPiso, m.Curadera - Reglas.WajaBaja); S.Sonido("vomito", m.Pos, 0.6f, 15f); S.Aviso("waja", m); } break;
                    case "zapatillas": if (m.Botadas > c.BotadasAntes && m.Tiene("rapido_zapatillas")) { m.Sacar("rapido_zapatillas"); S.Toast(m, "Se te mancharon las zapatillas nuevas", 2); } break;
                }
                if (c.TBistec > 0f && (c.TBistec -= dt) <= 0f && m.Mov.Estado == Estado.Caido) { S.Revivir(m, null, 45f); S.Toast(m, "El bistec hizo lo suyo", 1); }
                if (c.TBanca > 0f) Descansar(c, dt);
            }
        }
        public override void Despues(float dt)
        {
            for (int i = 0; i < todas.Count; i++)
            {
                Cuenta c = todas[i]; Monito m = c.M; if (m.Llego || !m.Vivo) continue; float d = m.Sueno - c.SuenoAntes;                 // lo que subió solo en este tick; los saltos grandes son de otra cosa
                if (d > 0f && d < 1f)
                {
                    float k = Balance.Sueno(m.Ficha.Id); m.Sueno += d * (k - 1f); d *= k;
                    if (c.R == "almohada") { float quita = c.Colchon > 0f ? Math.Min(d, c.Colchon) : d * 0.15f; c.Colchon = Math.Max(0f, c.Colchon - d); m.Sueno -= quita; }
                    else if (c.R == "lentes" && S.Run.Hora >= Reglas.HoraSol) m.Sueno -= d * 0.75f;
                }
                if (c.R == "cepillo" && m.Peste != "" && Gastar(c, "cepillo", "Te lavaste los dientes a tiempo: no te pegó nada")) Sanar(m);
                if (c.Rio) { c.Rio = false; if (c.R == "toalla") { m.Sacar("lento"); m.Marcar(Marca.Mojado, false); } }          // salió del río seco
                if (c.Sifilis) Arrastrar(c);
            }
        }
        void Sanar(Monito m) { S.Aviso("curar_peste", m); if (m.Peste != "") { string p = m.Peste; m.Peste = ""; m.PesteT = 0f; S.Emitir(new Evento { Tipo = TipoEvento.Peste, A = m.Id, Txt = p, N = 0f, Pos = m.Pos, Para = -1, Radio = 40f }); } }
        /// <summary>La sífilis de anoche: se pega sola una vez. Cuando se la quitan, el perfil se entera.</summary>
        void Arrastrar(Cuenta c)
        {
            Monito m = c.M; if (c.PesteAntes == "") { S.Aviso("pegar_peste", m, "sifilis"); if (m.Peste == "") { m.Peste = "sifilis"; m.PesteT = Siempre; S.Emitir(new Evento { Tipo = TipoEvento.Peste, A = m.Id, Txt = "sifilis", N = 1f, Pos = m.Pos, Para = -1, Radio = 40f }); } c.PesteAntes = m.Peste; return; }
            if (m.Peste != "") return; c.Sifilis = false; int s = Slot(m); if (s >= 0) S.Emitir(new Evento { Tipo = TipoEvento.Hub, Txt = "curado|sifilis", Para = s });
        }

        // ---------- golpes ----------
        public override float AlDanar(Cuerpo victima, Entidad quien, float dano, string causa)
        {
            Monito m = victima as Monito; Cuenta c; if (m == null || dano <= 0f || !cuentas.TryGetValue(m.Id, out c)) return dano;
            if ((c.R == "alitas" || c.R == "toalla") && causa != null && causa.IndexOf("Mapocho", StringComparison.Ordinal) >= 0) { c.Rio = true; return 0f; }
            if (quien != null && c.R == "cono" && m.Mov.Estado != Estado.Caido && Gastar(c, "cono", c.Usos > 1 ? "El cono aguantó" : "El cono aguantó. Ya no da más")) { m.Poner("escudo", 0.2f); S.Sonido("golpe", m.Pos, 0.6f, 25f); S.Visual("chispas", m.Pos + new V3(0, 1.8f, 0), 0.6f, m.Id); return 0f; }
            return dano;
        }
        void AlCaer(Monito m) { if (!m.Fantasma) { Cuenta c = De(m); if (Gastar(c, "bistec", null)) c.TBistec = 2.5f; } }
        void AlGolpear(Monito m, Cuerpo a)
        {
            Npc n = a as Npc; if (n == null || m.Fantasma) return; Cuenta c = De(m); if (n.Ficha.Id == "el_monje" && !c.Golpeados.Contains(n.Id)) { c.Golpeados.Add(n.Id); c.Monjes++; }
            if (!Gastar(c, "taco", null)) return; S.Empujar(n, (Mate.Dir(m.Mov.Rumbo) * (Reglas.EmpujonFuerza * Copete.Empuje(m.Curadera))).Con(1.5f)); if (n.Hostil) S.Aturdir(n, n.Ficha.Clase == "jefa" ? 0.4f : 0.9f); S.Visual("estrellas", n.Pos + new V3(0, 1.8f, 0), 0.8f, n.Id);
        }

        // ---------- los de botón ----------
        void Usar(Monito m)
        {
            if (m == null || m.Fantasma || !m.EnPie || m.Cargando != 0 || m.Mini != "" || m.Mov.Estado != Estado.DePie && m.Mov.Estado != Estado.Aire && m.Mov.Estado != Estado.Bailando) return; Cuenta c = De(m); FichaRecuerdo r = Recuerdos.Buscar(c.R);
            if (r == null || !r.Boton) { S.Toast(m, r == null ? "No trajiste ningún recuerdo" : r.Nombre + " funciona solo", 0); return; } if (c.Usos <= 0) { S.Toast(m, "Ya lo usaste", 2); return; } V3 p = m.Mov.Pos;
            switch (c.R)
            {
                case "pano_lillo":
                    foreach (Objeto o in S.Objetos) if ((o.Tipo == TipoObjeto.Vomito || o.Tipo == TipoObjeto.Charco || o.Tipo == TipoObjeto.Aceite || o.Tipo == TipoObjeto.Helado) && V3.Dist(o.Pos, p) < RadioPano) o.Borrar = true;
                    m.Curadera = Reglas.CuraderaPiso; m.Waja = 0f; S.Visual("vapor", p, RadioPano, m.Id); S.Sonido("magia", p); Gastar(c, c.R, "Quedó todo impecable. Hasta tú"); return;
                case "torta_vasca":
                    { Npc n = S.NpcCerca(p, Alcance, x => x.Hostil); if (n == null) { S.Toast(m, "No hay a quién convidarle", 2); return; } n.Poner("encantada", 8f, 1f, m.Id); n.Objetivo = 0; S.Visual("corazones", n.Pos + new V3(0, 1.9f, 0), 8f, n.Id); S.Decir(n, "¿Es vasca? ¿De verdad?"); Gastar(c, c.R, "Le convidaste torta. Se le olvidó todo"); return; }
                case "parlante":
                    foreach (Npc n in S.Npcs) if (V3.Dist(n.Pos, p) < Alcance) { n.Poner("bailando", 5f); n.Poner("quieto", 5f); if (n.Hostil) n.Objetivo = 0; S.Visual("notas", n.Pos + new V3(0, 1.8f, 0), 5f, n.Id); }
                    S.Sonido("cumbia", p, 1f, 50f); S.Visual("onda", p, Alcance, m.Id); S.Aviso("ruido", m, "30"); Gastar(c, c.R, "Nadie se resiste a esa cumbia"); return;
                case "juguete":
                    {
                        int n = 0; foreach (Npc x in S.Npcs) if (x.Hostil && V3.Dist(x.Pos, p) < 25f && (x.Objetivo == m.Id || x.Es(Marca.Persiguiendo) && V3.Dist(x.Pos, p) < Alcance)) { x.Objetivo = 0; x.Poner("encantada", 6f, 1f, m.Id); S.Visual("notas", x.Pos + new V3(0, 1.8f, 0), 3f, x.Id); n++; }
                        if (n == 0) { S.Toast(m, "No te sigue nadie", 2); return; } S.Sonido("risa", p, 0.8f, 25f); Gastar(c, c.R, n == 1 ? "Se quedó jugando con el juguete" : "Se pelean por el juguete"); return;
                    }
                case "foto_ovni":
                    {
                        int n = 0; foreach (Npc x in S.Npcs) if (x.Hostil && !x.Borrar && V3.Dist(x.Pos, p) < Alcance && x.Ficha.Clase != "jefa") { x.Objetivo = 0; x.Poner("encantada", 5f); x.Poner("quieto", 5f); S.Visual("estrellas", x.Pos + new V3(0, 1.9f, 0), 5f, x.Id); n++; }
                        if (n == 0) { S.Toast(m, "No hay a quién mostrarle la foto", 2); return; } S.Visual("luz", p + new V3(0, 1.6f, 0), 2f, m.Id); S.Sonido("magia", p, 0.8f, 25f); Gastar(c, c.R, n == 1 ? "Se quedó mirando el cielo" : "Se quedaron todas mirando el cielo"); return;
                    }
                case "chancla_vieja":
                    {
                        Npc n = S.NpcCerca(p, Alcance, x => x.Hostil); if (n == null) { S.Toast(m, "No hay a quién tirarle la chancla", 2); return; } S.Sonido("chancleta", p, 1f, 30f); S.Sonido("golpe", n.Pos, 0.7f, 20f);
                        S.Aturdir(n, n.Ficha.Clase == "jefa" ? 1f : 3f); n.Objetivo = 0; S.Visual("estrellas", n.Pos + new V3(0, 1.9f, 0), 3f, n.Id); S.Decir(m, "¡Chanclazo! Como enseñó la Vieja"); Gastar(c, c.R, "La chancla pegó y volvió sola"); return;
                    }
                case "pendrive":
                    {
                        S.Sonido("aguja", p, 0.7f, 18f); float z = S.Azar.F(); string t;
                        if (z < 0.3f) { m.Poner("rapido_mods", 8f, 1.4f); S.Visual("vapor", p, 1f, m.Id); t = "Pata de fibra: corres más 8 segundos"; }
                        else if (z < 0.55f) { m.Poner("invisible", 7f); S.Visual("teleport", p, 1f, m.Id); t = "Cachitos: 7 segundos sin que te reconozcan"; }
                        else if (z < 0.8f) { m.Recarga = 0f; S.Visual("luz", p + new V3(0, 1f, 0), 1.5f, m.Id); t = "RAM europea: el poder, listo"; }
                        else { m.Poner("marcada", 8f); t = "Obviamente era fake: las enemigas te ven a ti"; }
                        Gastar(c, c.R, t); return;
                    }
                case "banquita": c.TBanca = 9f; m.Mov.Estado = Estado.Sentado; m.Mov.T = 0f; m.Mov.Vel = new V3(0, 0, 0); S.Sonido("golpe", p, 0.4f, 10f); Gastar(c, c.R, "Abriste la banquita. Muévete para pararte"); return;
                case "mayonesa":
                    {
                        V2 f = Mate.Dir(m.Ent.Rumbo); Npc n = S.NpcCerca(p, 9f, x => x.Hostil && V2.Punto((x.Pos.XZ - p.XZ).Normal, f) > 0.2f); if (n == null) { S.Curar(m, 20f); S.Sonido("comer", p); Gastar(c, c.R, "Con cuchara. Sin pan. Bien"); return; }
                        S.CrearObjeto(TipoObjeto.Aceite, new V3(n.Pos.X, n.Pos.Y + 0.03f, n.Pos.Z), 10f, m.Id, "mayonesa").Radio = 1.5f; S.Flop(n, (f * 4f).Con(2f), n.Ficha.Clase == "jefa" ? 1.2f : 1.8f); S.Sonido("caida", n.Pos); S.Visual("salpicon", n.Pos, 1.2f, n.Id); Gastar(c, c.R, "La tiraste. Resbaló"); return;
                    }
            }
        }
        /// <summary>Sentado en la banquita: pila, vida y curadera; no da sueño, porque es de camping.</summary>
        void Descansar(Cuenta c, float dt)
        {
            Monito m = c.M; if (m.Mov.Estado != Estado.Sentado) { c.TBanca = -1f; return; } c.TBanca -= dt; m.Quieto = 0f; m.Mov.Pila = Math.Min(Reglas.PilaMax, m.Mov.Pila + 28f * dt); m.Vida = Math.Min(m.VidaMax, m.Vida + 3.5f * dt); m.Curadera = Math.Max(Reglas.CuraderaPiso, m.Curadera - 1.5f * dt); m.Sueno = Math.Max(0f, m.Sueno - 1.2f * dt); c.SuenoAntes = m.Sueno;
            if (c.TBanca > 0f && (c.TBanca > 8.4f || m.Ent.Mover.Largo2 < 0.2f && !m.Apreto(Boton.Saltar))) return; c.TBanca = -1f; m.Mov.Estado = Estado.DePie; m.Mov.T = 0f; S.Toast(m, "La banquita no dio para más", 0);
        }
    }
}
