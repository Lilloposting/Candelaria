using System;

namespace Cande
{
    /// <summary>Los que dependen de los demás: Tuto, Vicho, Cleme, Oriol, Jadre, Pepo, Pedro.</summary>
    public sealed partial class ModuloMiniPoderes
    {
        // ---------- tuto: Marca el paso ----------
        /// <summary>Va = hay alguien más marchando con él.</summary>
        void Compas(Est e)
        {
            Monito m = e.M; e.Va = false; if (m.Mov.Estado != Estado.DePie || m.Mov.Vel.XZ.Largo < 1.2f) return;
            for (int i = 0; i < todos.Count; i++) { Est o = todos[i]; if (!o.M.EnPie || o != e && V3.Dist(o.M.Pos, m.Pos) > MiniPoderes.CompasRadio) continue; o.Compas = 0.3f; e.Va |= o != e; }
            if (e.Eco > 0f) return; Repite(e, "mini_compas"); S.Sonido("bombo", m.Pos, 0.7f, 18f); S.Aviso("ruido", m, "9");
        }
        /// <summary>Se cayó Tuto: a la banda se le enredan las patas.</summary>
        void Desarmar(Est e)
        { for (int i = 0; i < todos.Count; i++) { Est o = todos[i]; if (o == e || o.Compas <= 0f) continue; o.Compas = 0f; o.M.Poner("lento_compas", 1.2f, 0.8f); S.Visual("notas", o.M.Pos, 0f, o.M.Id); } e.Va = false; Muestra("mini_compas", e.M, 0f); }

        // ---------- vicho: Yo te llevo ----------
        /// <summary>Arma la fila: cada uno se cuelga del que tiene adelante y toma su velocidad. Va = lleva a alguien. Para subirse hay que ir bien atrás; el que ya va, aguanta un poco más lejos y más de lado.</summary>
        void Tren(Est e)
        {
            Monito cola = e.M; e.Va = false; V2 v = cola.Mov.Vel.XZ; if (cola.Mov.Estado != Estado.DePie || v.Largo < MiniPoderes.TrenRapidez) return; V2 d = v.Normal; e.TickTren = S.Tick;
            for (int vagon = 0; vagon < Reglas.MaxGrupo; vagon++)
            {
                Est sig = null; float md = 99f;
                for (int i = 0; i < todos.Count; i++)
                { Est o = todos[i]; if (o.TickTren == S.Tick || !Suelto(o.M)) continue; V2 r = o.M.Pos.XZ - cola.Pos.XZ; float l = r.Largo; bool va = o.Tren > 0f; if (l >= md || l > (va ? MiniPoderes.TrenSuelta : MiniPoderes.TrenRadio) || V2.Punto(r, d) >= (va ? -0.05f : -0.35f) * l || V2.Punto(o.M.Mov.Vel.XZ, d) < 1f) continue; md = l; sig = o; }
                if (sig == null) break; sig.TickTren = S.Tick; sig.Tren = 0.35f; sig.Vagon = vagon; e.Va = true; sig.Pegado = md < MiniPoderes.TrenPegado; sig.Tira = S.Param(cola).Velocidad; cola = sig.M;
            }
            if (e.Va) Repite(e, "mini_tren");
        }
        /// <summary>Se cae Vicho y arrastra al primero de la fila; el resto alcanza a frenar.</summary>
        void Descarrilar(Est e)
        { e.Va = false; for (int i = 0; i < todos.Count; i++) { Est o = todos[i]; if (o == e || o.Tren <= 0f) continue; o.Tren = 0f; if (o.Vagon == 0) S.Flop(o.M, (o.M.Mov.Vel.XZ * 0.4f).Con(2f), Reglas.FlopMin, Reglas.SueltaTropiezo, "tropiezo"); } }

        // ---------- cleme: Línea de 8 ----------
        const float LineaGrita = 20f;
        void Linea(Est e)
        {
            Monito m = e.M; e.Va = false; if (!EnLinea(m)) return; int n = 0;
            for (int i = 0; i < todos.Count; i++) if (todos[i] != e && EnLinea(todos[i].M) && V3.Dist(todos[i].M.Pos, m.Pos) < MiniPoderes.LineaRadio) n++;
            if (n < 2) return; e.Va = true; if (e.Linea <= 0f && e.T <= 0f) { S.Decir(m, "¡Línea de 8!"); e.T = LineaGrita; } e.Linea = 0.3f;          // la grita al armarla, no cada vez que se desarma un paso
            for (int i = 0; i < todos.Count; i++) if (todos[i] != e && EnLinea(todos[i].M) && V3.Dist(todos[i].M.Pos, m.Pos) < MiniPoderes.LineaRadio) todos[i].Linea = 0.3f;
            Repite(e, "mini_linea");
        }
        /// <summary>Hay que ir caminando: parados en la reja o reviviendo a alguien no hay línea.</summary>
        static bool EnLinea(Monito m) { float v = m.Mov.Vel.XZ.Largo; return m.Mov.Estado == Estado.DePie && !m.Ent.Tiene(Boton.Correr) && v > MiniPoderes.LineaAnda && v < 4.8f; }
        /// <summary>A nadie de la línea lo botan y la que choca rebota. Una jefa rebota una vez; a la segunda pasa.</summary>
        bool AguantaLinea(Est e, Entidad quien, bool jefa)
        { if (jefa) { if (lineaJefa > 0f) return false; lineaJefa = MiniPoderes.LineaJefa; } e.TickTapa = S.Tick; S.Visual("polvo", e.M.Pos, 1f, e.M.Id); Rebotar(quien, e.M, MiniPoderes.LineaRebote); return true; }

        // ---------- oriol: ¡ÚLTIMA HORA! ----------
        /// <summary>N = id del caído, T = cuánto dura la noticia, Va = corre hacia allá.</summary>
        void DarNoticia(Est e, Monito caido)
        {
            if (e.T > 0f) return; e.N = caido.Id; e.T = MiniPoderes.NoticiaDura; S.Sonido("sirena", e.M.Pos, 0.6f, 25f); S.Decir(e.M, "¡ÚLTIMA HORA! Se cayó " + caido.Ficha.Nombre, 80f);
            S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "mini_ultima_hora", A = caido.Id, B = e.M.Id, Pos = caido.Pos, N = e.T, Para = -1 });
        }
        void Noticia(Est e, float dt)
        {
            e.Va = false; if (e.T <= 0f) return; e.T -= dt; Monito m = e.M, c = S.Buscar(e.N) as Monito; if (c == null || c.Mov.Estado != Estado.Caido || !m.EnPie) { e.T = 0f; return; }
            V2 d = c.Pos.XZ - m.Pos.XZ; e.Va = V2.Punto(m.Ent.Mover, d) > 0.5f * d.Largo * m.Ent.Mover.Largo && m.Ent.Mover.Largo2 > 0.05f;
            if (m.Usando == -c.Id && m.Ent.Tiene(Boton.Usar)) c.Reviviendo += dt * MiniPoderes.NoticiaRevive;
        }

        // ---------- jadre: Nuevo icono del grupo ----------
        void Foto(Est e, Cuerpo caido)
        {
            Monito m = e.M; if (e.Espera > 0f || !m.EnPie || V3.Dist(m.Pos, caido.Pos) > MiniPoderes.FotoRadio) return; e.Espera = e.P.Espera;
            S.Sonido("foto", m.Pos); S.Visual("luz", m.Pos, 1f, m.Id); Muestra("mini_foto", caido, 10f);
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc n = S.Npcs[i]; if (!Mala(n) || V3.Dist(n.Pos, m.Pos) > MiniPoderes.FotoCiega && V3.Dist(n.Pos, caido.Pos) > MiniPoderes.FotoCiega) continue;
                if (EsJefa(n)) n.Poner("lento_mini", MiniPoderes.FotoDura, 0.6f); else S.Aturdir(n, MiniPoderes.FotoDura); S.Visual("estrellas", n.Pos, MiniPoderes.FotoDura, n.Id);
            }
        }

        // ---------- pepo: Llego en 5 ----------
        /// <summary>Cuenta = segundos borrándose, N = a quién llega, Va = quedó atrás. Un jugador se agacha quieto (así no salta sin querer mientras espera el Uber o mira una tienda); a la máquina le sale sola.</summary>
        void LlegoEn5(Est e, float dt)
        {
            Monito m = e.M; bool puede = e.Espera <= 0f && m.Mov.Estado == Estado.DePie && m.Mov.EnSuelo && m.Mini == "" && m.Cargando == 0 && m.Usando == 0 && !m.Tiene("espera_uber"), jugador = m.Jugador >= 0;
            if (!puede) e.Va = false; else if (Toca(e, 6)) e.Va = Atras(e);
            if (e.Va && jugador && !e.Avisado) { e.Avisado = true; S.Toast(m, "Quedaste atrás. Agáchate quieto y llegas en 5"); }
            if (!e.Va || jugador && (m.Ent.Mover.Largo2 > 0.02f || !m.Ent.Tiene(Boton.Agachar))) { if (e.Cuenta > 3f) Muestra("mini_punteado", m, 0f); e.Cuenta = 0f; return; }
            float antes = e.Cuenta; e.Cuenta += dt; if (antes <= 3f && e.Cuenta > 3f) Muestra("mini_punteado", m, 2f); if (e.Cuenta < MiniPoderes.PepoTarda) return;
            Monito amigo = S.Buscar(e.N) as Monito; e.Cuenta = 0f; e.Va = false; bool mal = S.Azar.Prob(MiniPoderes.PepoFalla); V2 p;
            if (amigo == null || !Suelto(amigo) || !Arbusto(amigo.Pos.XZ, mal ? 25f : 5f, mal ? 40f : 9f, out p)) { e.Espera = MiniPoderes.PepoReintenta; Muestra("mini_punteado", m, 0f); return; }
            e.Espera = e.P.Espera; e.Avisado = false; S.Visual("teleport", m.Pos, 1f, m.Id); S.Mandar(m, p); m.SincPos();
            S.Visual("polvo", m.Pos, 1.5f, m.Id); Muestra("mini_aparece", m, mal ? 0f : 1f); S.Decir(m, mal ? "pta, me equivoqué de cuadra" : "abreeee");
        }
        /// <summary>Está lejos de todos, sin enemigas, y hay alguien a quien se llega a pata. A los sectores con caseta solo se entra en Uber, así que ni entra ni sale de ahí con esto.</summary>
        bool Atras(Est e)
        {
            Monito m = e.M; float cerca = 1e9f, md = 1e9f; e.N = 0; if (S.Mundo.SoloAuto(m.Pos.X, m.Pos.Z)) return false;
            for (int i = 0; i < S.Monitos.Count; i++)
            { Monito o = S.Monitos[i]; if (o == m || !Suelto(o)) continue; float d = V2.Dist(o.Pos.XZ, m.Pos.XZ); cerca = Math.Min(cerca, d); if (d < md && !S.Mundo.SoloAuto(o.Pos.X, o.Pos.Z)) { md = d; e.N = o.Id; } }
            return e.N != 0 && cerca > MiniPoderes.PepoLejos && S.NpcCerca(m.Pos, MiniPoderes.PepoSinPeligro, esMala) == null;
        }
        /// <summary>Un punto en la calle a esa distancia, de este lado de la caseta. False si no hay.</summary>
        bool Arbusto(V2 c, float min, float max, out V2 p)
        { p = c; for (int i = 0; i < MiniPoderes.PepoIntentos; i++) { p = S.Mundo.Caminable(S.Mundo.PuntoCalle(S.Azar, c, min, max)); if (!S.Mundo.SoloAuto(p.X, p.Z) && !S.Mundo.EnRio(p.X, p.Z)) return true; } return false; }

        // ---------- pedro: El pez avisa ----------
        /// <summary>Una enemiga que no estaba cerca se acercó. T = lo que le dura el susto.</summary>
        void Pez(Est e)
        {
            Monito m = e.M; if (!m.EnPie || m.Mov.Estado == Estado.Adentro) return;
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc n = S.Npcs[i]; if (!Mala(n) || V3.Dist(n.Pos, m.Pos) > MiniPoderes.PezRadio) continue; bool vista = n.Tiene("mini_pez"); if (!vista && e.Espera > 0f) continue; n.Poner("mini_pez", 8f); if (vista) continue;
                e.Espera = e.P.Espera; e.T = MiniPoderes.PezDura; n.Poner("marcada", MiniPoderes.PezMarca); S.Sonido("agua", m.Pos, 0.4f, 8f); S.Visual("mini_pez", m.Pos, Mate.Rumbo(Hacia(m, n)), m.Id); S.Decir(m, "zi?"); return;
            }
        }
    }
}
