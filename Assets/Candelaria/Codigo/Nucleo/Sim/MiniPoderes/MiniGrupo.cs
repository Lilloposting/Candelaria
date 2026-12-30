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
        /// <summary>Arma la fila: cada uno se cuelga del que tiene adelante. Va = lleva a alguien.</summary>
        void Tren(Est e)
        {
            Monito cola = e.M; e.Va = false; V2 v = cola.Mov.Vel.XZ; if (cola.Mov.Estado != Estado.DePie || v.Largo < MiniPoderes.TrenRapidez) return; V2 d = v.Normal; e.TickTren = S.Tick;
            for (int vagon = 0; vagon < Reglas.MaxGrupo; vagon++)
            {
                Est sig = null; float md = MiniPoderes.TrenRadio;
                for (int i = 0; i < todos.Count; i++)
                { Est o = todos[i]; if (o.TickTren == S.Tick || !Suelto(o.M)) continue; V2 r = o.M.Pos.XZ - cola.Pos.XZ; float l = r.Largo; if (l >= md || V2.Punto(r, d) > -0.35f * l || V2.Punto(o.M.Mov.Vel.XZ, d) < 1f) continue; md = l; sig = o; }
                if (sig == null) break; sig.TickTren = S.Tick; sig.Tren = 0.35f; sig.Vagon = vagon; cola = sig.M; e.Va = true;
            }
            if (e.Va) Repite(e, "mini_tren");
        }
        /// <summary>Se cae Vicho y arrastra al primero de la fila; el resto alcanza a frenar.</summary>
        void Descarrilar(Est e)
        { e.Va = false; for (int i = 0; i < todos.Count; i++) { Est o = todos[i]; if (o == e || o.Tren <= 0f) continue; o.Tren = 0f; if (o.Vagon == 0) S.Flop(o.M, (o.M.Mov.Vel.XZ * 0.4f).Con(2f), Reglas.FlopMin, Reglas.SueltaTropiezo, "tropiezo"); } }

        // ---------- cleme: Línea de 8 ----------
        void Linea(Est e)
        {
            Monito m = e.M; e.Va = false; if (!EnLinea(m)) return; int n = 0;
            for (int i = 0; i < todos.Count; i++) if (todos[i] != e && EnLinea(todos[i].M) && V3.Dist(todos[i].M.Pos, m.Pos) < MiniPoderes.LineaRadio) n++;
            if (n < 2) return; e.Va = true; if (e.Linea <= 0f) S.Decir(m, "¡Línea de 8!"); e.Linea = 0.3f;
            for (int i = 0; i < todos.Count; i++) if (todos[i] != e && EnLinea(todos[i].M) && V3.Dist(todos[i].M.Pos, m.Pos) < MiniPoderes.LineaRadio) todos[i].Linea = 0.3f;
            Repite(e, "mini_linea");
        }
        static bool EnLinea(Monito m) { return m.Mov.Estado == Estado.DePie && !m.Ent.Tiene(Boton.Correr) && m.Mov.Vel.XZ.Largo < 4.8f; }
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
        /// <summary>Cuenta = segundos perdido. Un jugador tiene que quedarse quieto (así no se teletransporta sin querer); la máquina, no.</summary>
        void LlegoEn5(Est e, float dt)
        {
            Monito m = e.M; bool libre = e.Espera <= 0f && m.Mov.Estado == Estado.DePie && m.Mov.EnSuelo && m.Mini == "" && m.Cargando == 0 && m.Usando == 0 && (m.Jugador < 0 || m.Ent.Mover.Largo2 < 0.02f);
            if (!libre) { if (e.Cuenta > 3f) Muestra("mini_punteado", m, 0f); e.Cuenta = 0f; return; }
            if (Toca(e, 6))
            {
                Monito a = null; float md = 1e9f; for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o == m || !Suelto(o)) continue; float d = V3.Dist(o.Pos, m.Pos); if (d < md) { md = d; a = o; } }
                e.Va = a != null && md > MiniPoderes.PepoLejos && S.NpcCerca(m.Pos, MiniPoderes.PepoSinPeligro, esMala) == null; e.N = a != null ? a.Id : 0;
            }
            if (!e.Va) { e.Cuenta = 0f; return; } float antes = e.Cuenta; e.Cuenta += dt; if (antes <= 3f && e.Cuenta > 3f) Muestra("mini_punteado", m, 2f); if (e.Cuenta < MiniPoderes.PepoTarda) return;
            Monito amigo = S.Buscar(e.N) as Monito; e.Cuenta = 0f; e.Va = false; if (amigo == null || !Suelto(amigo)) return; e.Espera = e.P.Espera; bool mal = S.Azar.Prob(MiniPoderes.PepoFalla);
            S.Visual("teleport", m.Pos, 1f, m.Id); S.Mandar(m, mal ? S.Mundo.PuntoCalle(S.Azar, amigo.Pos.XZ, 25f, 40f) : S.Mundo.PuntoCalle(S.Azar, amigo.Pos.XZ, 5f, 9f)); m.SincPos();
            S.Visual("polvo", m.Pos, 1.5f, m.Id); Muestra("mini_aparece", m, mal ? 0f : 1f); S.Decir(m, mal ? "pta, me equivoqué de cuadra" : "abreeee");
        }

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
