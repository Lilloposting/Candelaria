using System;

namespace Cande
{
    /// <summary>Los que responden a un golpe o lo dan: Facuse, Ian (cono), Tfer, Maluk, Palacios, Abdo, Lillo, Camilo, Kevin, Ilabaca.</summary>
    public sealed partial class ModuloMiniPoderes
    {
        // ---------- facuse: Nel · ian: el cono ----------
        /// <summary>El golpe no llega. Corre también para la caída o el empujón que vengan en el mismo tick.</summary>
        bool Parar(Est e, Entidad quien)
        {
            if (quien == null || !e.M.EnPie) return false; Monito m = e.M;
            if (e.P.Cual == Mini.Nel)
            {
                if (e.Espera > 0f || m.Mov.Estado == Estado.Flop || Math.Abs(Mate.DifAngulo(m.Mov.Rumbo, Mate.Rumbo(Hacia(m, quien)))) > MiniPoderes.NelFrente) return false;
                e.Espera = e.P.Espera; e.TickTapa = S.Tick; S.Decir(m, "Nel"); S.Sonido("golpe", m.Pos); Muestra("mini_nel", m, e.P.Espera); Rebotar(quien, m, MiniPoderes.NelRebote); return true;
            }
            if (e.P.Cual == Mini.SinAmigos && e.N == 1)
            { e.N = 0; e.Espera = e.P.Espera; e.TickTapa = S.Tick; S.Sonido("golpe", m.Pos); S.Visual("chispas", m.Pos, 1f, m.Id); Muestra("mini_cono", m, -1f); S.Toast(m, "El cono dio la vida por ti", 1); return true; }
            return false;
        }

        // ---------- tfer: Empanizado ----------
        /// <summary>T = cuánto le queda a la costra. Se quiebra con un golpe y ese golpe no lo bota.</summary>
        void Quebrar(Est e) { e.T = 0f; e.TickTapa = S.Tick; Muestra("mini_costra", e.M, -1f); S.Sonido("vidrio", e.M.Pos, 0.5f, 15f); }

        // ---------- maluk: Me atrasé un touch ----------
        bool Atrasar(Est e, V3 impulso, float segundos)
        {
            if (e.T > 0f) return true; if (e.Espera > 0f) return false;
            e.T = MiniPoderes.TouchTarda; e.Impulso = impulso; e.Seg = segundos; e.Espera = e.P.Espera; Muestra("mini_touch", e.M, e.T); return true;
        }
        /// <summary>T = lo que falta para que le llegue la caída.</summary>
        void Touch(Est e, float dt)
        {
            if (e.T <= 0f) return; Monito m = e.M; Estado s = m.Mov.Estado;
            if (s == Estado.Sentado || s == Estado.EnAuto || s == Estado.Adentro || s == Estado.Trepando || s == Estado.Cargado || s == Estado.Durmiendo)
            { e.T = 0f; Muestra("mini_touch", m, 0f); if (s != Estado.Durmiendo && s != Estado.Cargado) S.Toast(m, "Llegaste tarde a tu propia caída. Te salvaste", 1); return; }
            e.T -= dt; if (e.T > 0f) return; e.T = 0f; S.Sonido("golpe", m.Pos); S.Visual("estrellas", m.Pos, 1f, m.Id); if (S.Flop(m, e.Impulso, e.Seg, causa: "touch")) S.Decir(m, "Me atrasé un touch");
        }

        // ---------- palacios: Sesenta stickers ----------
        void Stickers(Est e, Cuerpo quien)
        {
            if (quien == null || e.Espera > 0f || quien == e.M) return; e.Espera = e.P.Espera; Npc n = quien as Npc; bool jefa = EsJefa(quien);
            float dura = n == null || jefa ? 1.5f : MiniPoderes.StickerDura; if (n != null && !jefa) n.Poner("confuso", dura); quien.Poner("lento_stickers", dura, n == null || jefa ? 0.75f : MiniPoderes.StickerLento);
            S.Sonido("mensaje", quien.Pos); Muestra("mini_stickers", quien, dura);
        }

        // ---------- abdo: Lloroso ----------
        /// <summary>T = cuánto le queda de llanto, Cuenta = para el próximo charco, N = charcos, Seg = abrazo, Va = el abrazo cura (le pegó alguien de afuera o cayó un amigo; si lo webeó un amigo, solo se calma).</summary>
        void Llorar(Est e, bool cura)
        {
            Monito m = e.M; if (e.T > 0f) { e.Va |= cura; return; } if (e.Espera > 0f || !m.EnPie) return; e.Va = cura; e.T = MiniPoderes.LlantoDura; e.Espera = e.P.Espera; e.Cuenta = 0f; e.N = 0; e.Seg = 0f;
            S.Sonido("llanto", m.Pos); Muestra("mini_llanto", m, e.T); S.Decir(m, "siempre me pasa algo :(");
            Npc n = S.NpcCerca(m.Pos, MiniPoderes.PenaRadio, esMala); if (n == null) return;
            if (EsJefa(n)) n.Poner("lento_pena", MiniPoderes.PenaDura, 0.5f); else { n.Poner("quieto", MiniPoderes.PenaDura); n.Poner("lento_pena", MiniPoderes.PenaDura, 0.3f); } Muestra("mini_pena", n, MiniPoderes.PenaDura);
        }
        void Llanto(Est e, float dt)
        {
            if (e.T <= 0f) return; Monito m = e.M; e.T -= dt; e.Cuenta -= dt; if (e.T <= 0f || !m.EnPie) { e.T = 0f; return; }
            if (e.Cuenta <= 0f && e.N < 4 && m.Mov.EnSuelo && m.Mov.Estado == Estado.DePie)
            { e.N++; e.Cuenta = MiniPoderes.LlantoCharco; Objeto o = S.CrearObjeto(TipoObjeto.Charco, m.Mov.Pos + new V3(0, 0.02f, 0), MiniPoderes.LlantoCharcoDura, m.Id, "lagrimas"); o.Radio = 0.9f + e.N * 0.1f; }
            Monito a = MiniPoderes.LlantoDura - e.T > 1.2f ? Cercano(m, MiniPoderes.ConsueloRadio) : null; e.Seg = a != null ? e.Seg + dt : 0f; if (e.Seg < 0.7f) return;
            e.T = 0f; if (e.Va) { S.Curar(m, MiniPoderes.ConsueloVida); S.Curar(a, MiniPoderes.ConsueloVida); } S.Visual("corazones", m.Pos, 1.5f, m.Id); Muestra("mini_llanto", m, 0f);
        }
        Monito Cercano(Monito m, float radio) { Monito r = null; float md = radio; for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o == m || !Suelto(o)) continue; float d = V3.Dist(o.Pos, m.Pos); if (d < md) { md = d; r = o; } } return r; }

        // ---------- lillo: Imparable, y waja en círculo ----------
        /// <summary>Cuenta = rabia 0..100, T = lo que le queda imparable, Seg = lo que aguanta la rabia antes de bajar, Giro = regando.</summary>
        void Rabia(Est e, float cuanta)
        {
            Monito m = e.M; if (e.T > 0f || e.Espera > 0f || !m.EnPie) return; e.Cuenta = Math.Min(100f, e.Cuenta + cuanta); e.Seg = 8f; S.Visual("enojo", m.Pos, e.Cuenta / 100f, m.Id); if (e.Cuenta < 100f) return;
            e.Cuenta = 0f; e.T = MiniPoderes.RabiaDura; e.Eco = 0f; m.Sacar("aturdido"); S.Sonido("grito", m.Pos); S.Visual("onda", m.Pos, 2f, m.Id); Muestra("mini_rabia", m, e.T); S.Decir(m, "Con amigos como estos..."); S.Toast(m, "IMPARABLE", 1);
            if (m.Mov.Estado == Estado.Flop || m.Mov.Estado == Estado.Aturdido) { m.Mov.Estado = Estado.DePie; m.Mov.T = 0f; }
        }
        void Rabioso(Est e, float dt)
        {
            if (e.Giro > 0f) Girar(e, dt);
            if (e.T <= 0f) { if (e.Seg > 0f) e.Seg -= dt; else if (e.Cuenta > 0f) e.Cuenta = Math.Max(0f, e.Cuenta - MiniPoderes.RabiaBaja * dt); return; }
            Monito m = e.M; e.T -= dt; m.Sacar("aturdido"); if (e.T > 0f) return;
            // solo el piso le gana: se va de hocico y barre a la que quede adelante
            e.T = 0f; e.Espera = 6f; Muestra("mini_rabia", m, 0f); if (!Suelto(m)) return; V2 d = Mate.Dir(m.Mov.Rumbo);
            for (int i = 0; i < S.Npcs.Count; i++) if (Mala(S.Npcs[i]) && Delante(m, S.Npcs[i], d, 3f)) { Botar(S.Npcs[i], d, 4f, 1.1f, m, 6f, "la barrió Lillo de guata"); break; }
            if (S.Flop(m, (d * 6f).Con(1.8f), S.Mundo.Tipo(m.Pos.X, m.Pos.Z) == TipoSuelo.Pasto ? Reglas.FlopMin : 1.3f, Reglas.SueltaTropiezo, "caida")) S.Decir(m, "Perdí contra el piso");
        }
        /// <summary>En vez de caerse, abre los brazos y riega en redondo. Sentado o en un auto wajea como cualquiera. El giro lo hace Movimiento (ModoMov.Gira), así el cliente lo ve parejo.</summary>
        void Regar(Est e)
        {
            Monito m = e.M; if (!Suelto(m)) return; m.Sacar("aturdido"); e.Giro = MiniPoderes.RegadorDura; e.N = 0; Muestra("mini_regador", m, e.Giro); S.Sonido("vomito", m.Pos); S.Aviso("ruido", m, "14");
        }
        void Girar(Est e, float dt)
        {
            Monito m = e.M; if (!Suelto(m)) { e.Giro = 0f; Muestra("mini_regador", m, 0f); return; } e.Giro -= dt; m.EsperaGolpe = Math.Max(m.EsperaGolpe, 0.1f); float a = m.Mov.Rumbo;
            if (e.N < 6 && (1f - e.Giro / MiniPoderes.RegadorDura) * 12f > e.N)
            { e.N++; V2 p = m.Pos.XZ + Mate.Dir(a) * 2.6f; Objeto o = S.CrearObjeto(TipoObjeto.Vomito, p.Con(S.Mundo.Suelo(p.X, p.Z, m.Pos.Y) + 0.03f), 20f, m.Id, "regador"); o.Radio = 0.9f; S.Visual("salpicon", o.Pos, 1f, m.Id); }
            for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (!Mala(n) || !Salpica(m, n, a)) continue; Botar(n, Hacia(m, n), 5f, 1.5f, m, MiniPoderes.RegadorDano, "la regó Lillo"); }
            for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o != m && Suelto(o) && Salpica(m, o, a)) S.Flop(o, (Hacia(m, o) * 4f).Con(2f), Reglas.FlopMin); }
            if (e.Giro <= 0f) { e.Giro = 0f; S.Decir(m, "Voy a buscar el paño"); }
        }
        static bool Salpica(Monito m, Cuerpo c, float a)
        { if (c.Tiene("mini_regado") || V3.Dist(c.Pos, m.Pos) > MiniPoderes.RegadorRadio + c.Radio || Math.Abs(Mate.DifAngulo(a, Mate.Rumbo(Hacia(m, c)))) > 0.5f) return false; c.Poner("mini_regado", MiniPoderes.RegadorDura); return true; }
        /// <summary>Con más de 70 de curadera el empujón es un chorro. Cada uno le baja la curadera, así que se le acaba solo. Pega lo mismo que un empujón, porque avisa a los mismos (S.Conecto). Al que no es enemigo (el Monje, un paco, la patota) lo empuja con las manos.</summary>
        bool Chorro(Est e, V2 d)
        {
            Monito m = e.M; if (m.Curadera < MiniPoderes.ChorroCuradera) return false; Npc tranqui = S.AlAlcance(m, d) as Npc; if (tranqui != null && !Mala(tranqui)) return false;
            m.EsperaGolpe = MiniPoderes.ChorroEspera; m.Curadera = Math.Max(Reglas.CuraderaPiso, m.Curadera - MiniPoderes.ChorroGasta); m.Waja = Math.Max(0f, m.Waja - 0.35f); int primero = 0; float extra = e.T > 0f ? MiniPoderes.RabiaExtra : 0f;
            for (int i = 0; i < S.Npcs.Count; i++)
            { Npc n = S.Npcs[i]; if (!Mala(n) || !Alcanza(m, n, d)) continue; if (primero == 0) primero = n.Id; bool mojada = n.Tiene("mini_mojada"); if (!mojada) n.Poner("mini_mojada", 3f); n.Poner("lento_waja", 3f, 0.75f);      // a la misma la bota una vez cada 3 s; entremedio solo la corre
              if (mojada) { S.Danar(n, m, extra, "un chorro de waja"); S.Empujar(n, (d * 4f).Con(0.5f)); } else Botar(n, d, 5f, 1f, m, extra, "un chorro de waja"); S.Conecto(m, n); }
            for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o == m || !Suelto(o) || !Alcanza(m, o, d)) continue; if (primero == 0) primero = o.Id; Webeo(De(o), m); S.Flop(o, (d * 4f).Con(2f), Reglas.FlopMin, causa: "empujon"); S.Conecto(m, o); }
            V2 f = m.Pos.XZ + d * (MiniPoderes.ChorroAlcance * 0.6f); Objeto c = S.CrearObjeto(TipoObjeto.Vomito, f.Con(S.Mundo.Suelo(f.X, f.Z, m.Pos.Y) + 0.03f), 12f, m.Id, "chorro"); c.Radio = 0.8f;
            if (primero != 0) m.Golpes++; S.Emitir(new Evento { Tipo = TipoEvento.Golpe, A = m.Id, B = primero, Pos = m.Pos, Para = -1, Radio = Reglas.RangoRelevante });
            S.Sonido("vomito", m.Pos); Muestra("mini_chorro", m, MiniPoderes.ChorroAlcance); S.Visual("salpicon", c.Pos, 1f, m.Id); S.Aviso("ruido", m, "12"); return true;
        }
        bool Alcanza(Monito m, Cuerpo c, V2 d)
        { V2 r = c.Pos.XZ - m.Pos.XZ; float l = r.Largo; return l - c.Radio < MiniPoderes.ChorroAlcance && V2.Punto(r, d) > 0.9f * l && Math.Abs(c.Pos.Y - m.Pos.Y) < 1.6f && S.Mundo.Ve(m.Pos + new V3(0, 1.3f, 0), c.Pos + new V3(0, 1f, 0)); }

        // ---------- camilo: Guantes de 14 onzas ----------
        /// <summary>N = empujones acertados de la serie, T = tiempo para seguirla.</summary>
        void Gancho(Est e, Cuerpo a, bool mala, bool jefa, ref V3 impulso, ref float flop)
        {
            if (e.N == 0) e.T = MiniPoderes.GuantesSerie; e.N++; Muestra("mini_gancho", e.M, e.N); if (e.N < 3) return; e.N = 0; e.T = 0f; Monito m = e.M;
            impulso = impulso.XZ.Normal.Con(0f) * (jefa ? MiniPoderes.GuantesFuerza * 0.6f : MiniPoderes.GuantesFuerza) + new V3(0, 3.5f, 0); S.Sonido("campana", a.Pos); S.Visual("estrellas", a.Pos, 2f, a.Id); S.Decir(m, "¡KO!");
            if (mala) { S.Danar((Npc)a, m, MiniPoderes.GuantesDano, "un gancho de Camilo"); if (jefa) ((Npc)a).Poner("lento_mini", 1.5f, 0.6f); else flop = MiniPoderes.GuantesSuelo; } else if (a is Monito) flop = 1.4f;
        }

        // ---------- kevin: Mullet con atraso ----------
        void Mullet(Est e)
        {
            Monito m = e.M; if (e.Espera > 0f || m.Mov.Estado != Estado.DePie || m.Mov.Vel.XZ.Largo < 2f) return; V2 d = Mate.Dir(m.Mov.Rumbo);
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc n = S.Npcs[i]; if (!Mala(n) || n.Mov.Estado == Estado.Flop) continue; V2 r = n.Mov.Pos.XZ - m.Mov.Pos.XZ; float l = r.Largo; if (l - n.Radio > MiniPoderes.MulletRadio || V2.Punto(r, d) > -0.2f * l || Math.Abs(n.Pos.Y - m.Pos.Y) > 1.4f) continue;
                e.Espera = e.P.Espera; float lado = V2.Punto(r, d.Derecha) >= 0f ? 1f : -1f; Muestra("mini_mullet", m, lado); S.Visual("pelos", n.Pos, 1f, m.Id); S.Decir(m, "womp womp");
                Botar(n, (d.Derecha * lado - d * 0.6f).Normal, MiniPoderes.MulletFuerza, 1.2f, m, MiniPoderes.MulletDano, "un latigazo de mullet"); return;
            }
        }

        // ---------- ilabaca: El A50 no se muere ----------
        void A50(Est e)
        {
            Monito m = e.M; if (e.Espera > 0f || !m.TieneCelular && e.T <= 0f) return; Npc n = S.NpcCerca(m.Pos, MiniPoderes.A50Radio, esMalaDePie); if (n == null) return; e.Espera = e.P.Espera;
            S.Visual("mini_a50", m.Pos, n.Id, m.Id); S.Sonido("golpe", n.Pos); S.Visual("estrellas", n.Pos, 1f, n.Id); S.Danar(n, m, MiniPoderes.A50Dano, "un A50 en la cabeza"); if (n.Borrar) return;
            if (EsJefa(n)) n.Poner("lento_mini", 1.5f, 0.7f); else S.Aturdir(n, MiniPoderes.A50Aturde);
        }
    }
}
