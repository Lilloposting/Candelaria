using System;

namespace Cande
{
    /// <summary>Los del cuerpo: Prato arrolla, Valde rueda, Tala da la lata, Ian anda solo, Beals y Risv se mueven distinto (eso está en Movimiento), Ilabaca cuida la batería.</summary>
    public sealed partial class ModuloMiniPoderes
    {
        // ---------- prato: Enorme ----------
        /// <summary>Corriendo pasa por encima de la que esté adelante. A los amigos los corre para el lado y contra una jefa rebotan los dos.</summary>
        void Arrollar(Est e)
        {
            Monito m = e.M; V2 v = m.Mov.Vel.XZ; if (m.Mov.Estado != Estado.DePie || !m.Ent.Tiene(Boton.Correr) || v.Largo < MiniPoderes.EnormeCorre) return; V2 d = v.Normal;
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc n = S.Npcs[i]; if (!Mala(n) || n.Mov.Estado == Estado.Flop || n.Tiene("mini_arrollado") || !Delante(m, n, d, m.Radio + n.Radio + 0.35f)) continue;
                n.Poner("mini_arrollado", MiniPoderes.EnormeEspera); m.Mov.Pila = Math.Max(0f, m.Mov.Pila - MiniPoderes.EnormePila); S.Visual("polvo", n.Pos, 1.5f, m.Id);
                Botar(n, (d + Hacia(m, n)).Normal, MiniPoderes.EnormeChoque, 1.2f, m, MiniPoderes.EnormeDano, "le pasó Prato por encima"); if (EsJefa(n)) { m.Mov.Vel = (d * -3f).Con(1.5f); return; }
            }
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito o = S.Monitos[i]; if (o == m || !Suelto(o) || o.Tiene("mini_arrollado") || !Delante(m, o, d, m.Radio + o.Radio + 0.2f)) continue;
                o.Poner("mini_arrollado", 1.5f); V2 l = d.Derecha * (V2.Punto(Hacia(m, o), d.Derecha) >= 0f ? 1f : -1f); S.Empujar(o, (l * 3.5f).Con(0.5f)); S.Visual("polvo", o.Pos, 0.7f, m.Id);
            }
        }
        static bool Delante(Monito m, Cuerpo c, V2 d, float alcance) { V2 r = c.Mov.Pos.XZ - m.Mov.Pos.XZ; return r.Largo2 < alcance * alcance && V2.Punto(r, d) > 0.25f * r.Largo && Math.Abs(c.Mov.Pos.Y - m.Mov.Pos.Y) < 1.5f; }
        /// <summary>Prato está entre el amigo y quien le pega, y el amigo va pegado a él.</summary>
        bool Tapado(Monito m, Entidad quien)
        {
            for (int i = 0; i < todos.Count; i++)
            {
                Est e = todos[i]; Monito p = e.M; if (e.P.Cual != Mini.Enorme || p == m || p == quien || !p.EnPie || V3.Dist(p.Pos, m.Pos) > MiniPoderes.EnormeTapaRadio) continue;
                float t; if (Mate.DistSegmento(p.Pos.XZ, quien.Pos.XZ, m.Pos.XZ, out t) > 0.9f || t <= 0.05f || t >= 0.98f) continue; S.Visual("chispas", p.Pos, 1f, p.Id); return true;
            }
            return false;
        }

        // ---------- pablo: Musculoso ----------
        /// <summary>El efecto "cargador" de la sala quita el freno de llevar a alguien. Si lo llevan entre dos, al otro también, o Pablo lo dejaría atrás.</summary>
        void Llevar(Monito m) { for (int i = 0; i < S.Monitos.Count; i++) if (S.Monitos[i].Cargando == m.Cargando) S.Monitos[i].Poner("cargador", 0.2f, 1f); }

        // ---------- valde: Rueda ----------
        /// <summary>La máquina no se agacha: rueda sola si va derecho y hay bajada, o una enemiga cerca. Va = rodando sola, T = cuánto le queda.</summary>
        void RodarSolo(Est e, float dt)
        {
            Monito m = e.M; if (m.Jugador >= 0) { e.Va = false; return; }
            V2 v = m.Mov.Vel.XZ; bool corre = m.Mov.Estado == Estado.DePie && m.Mov.EnSuelo && m.Ent.Tiene(Boton.Correr) && m.Ent.Mover.Largo2 > 0.2f && v.Largo > 4.2f;
            if (e.Va) { e.T -= dt; if (e.T <= 0f || !corre || m.Mov.Pila < 16f || !Despejado(m, v.Normal, 4f)) { e.Va = false; e.Espera = 7f; } return; }          // rodar gasta como correr: para antes de vaciarse, así le queda para arrancar de las que botó
            if (e.Espera > 0f || !corre || !Toca(e, 6) || m.Mov.Pila < Reglas.RodarPila || m.Cargando != 0 || V2.Punto(v.Normal, m.Ent.Mover.Normal) < 0.94f || !Despejado(m, v.Normal, 9f)) return;
            if (Baja(m, v.Normal) || S.NpcCerca(m.Pos, 8f, esMala) != null) { e.Va = true; e.T = 3f; }
        }
        /// <summary>De aquí a 4 m el suelo baja más que una solera, y parejo: el borde del canal no es una bajada.</summary>
        bool Baja(Monito m, V2 d)
        { V3 p = m.Mov.Pos; float medio = p.Y - S.Mundo.Suelo(p.X + d.X * 2f, p.Z + d.Z * 2f, p.Y), final = p.Y - S.Mundo.Suelo(p.X + d.X * 4f, p.Z + d.Z * 4f, p.Y); return final > 0.22f && final < 2.6f && Math.Abs(final * 0.5f - medio) < 0.12f + final * 0.15f; }
        bool Despejado(Monito m, V2 d, float metros)
        {
            V3 ojo = m.Mov.Pos + new V3(0, 0.7f, 0); V2 f = ojo.XZ + d * metros; float y = S.Mundo.Suelo(f.X, f.Z, m.Mov.Pos.Y + metros * 0.5f); if (!S.Mundo.Ve(ojo, f.Con(y + 0.7f))) return false;
            for (float k = 2f; k <= metros + 4f; k += 2f) { V2 q = ojo.XZ + d * k; if (S.Mundo.EnRio(q.X, q.Z)) return false; } return true;
        }
        /// <summary>Cuenta = rapidez anterior, N = palos botados en esta rodada.</summary>
        void Rodar(Est e, float dt)
        {
            Monito m = e.M; V2 v = m.Mov.Vel.XZ; float r = v.Largo; bool rueda = Movimiento.Rueda(m.Mov, m.Ent, S.Param(m)) && r > Reglas.Agachado * 1.6f;
            if (e.Rodaba && e.RapidezAntes > MiniPoderes.ChoqueRapidez && r < e.RapidezAntes * 0.45f && m.Mov.Estado == Estado.DePie)
            { S.Sonido("caida", m.Pos); S.Visual("estrellas", m.Pos, 1.5f, m.Id); e.Rodaba = false; S.Flop(m, (Mate.Dir(m.Mov.Rumbo) * -2f).Con(2.5f), 1.1f, Reglas.SueltaTropiezo, "caida"); rueda = false; }
            if (rueda)
            {
                if (!e.Rodaba) { e.N = 0; e.Rodo = 0f; e.Eco = 0f; } int seg = (int)e.Rodo; e.Rodo += dt; m.Marcar(Marca.Agachado, true); Repite(e, "mini_bola"); if ((int)e.Rodo != seg) S.Aviso("ruido", m, "18");
                if (r > 4f) Bolos(e, v.Normal, r);
            }
            else if (e.Rodaba) { if (e.N >= MiniPoderes.Chuza) Chuza(e); Muestra("mini_bola", m, 0f); }
            if (!rueda && m.Cargando == 0 && m.Ent.Tiene(Boton.Correr)) m.Marcar(Marca.Agachado, false);      // con las dos teclas y sin pila va caminando: la vista no lo dibuja hecho bolita
            e.Rodaba = rueda; e.RapidezAntes = r;
        }
        void Bolos(Est e, V2 d, float r)
        {
            Monito m = e.M;
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc n = S.Npcs[i]; if (!Mala(n) || n.Tiene("mini_bolo") || !Delante(m, n, d, m.Radio + n.Radio + 0.35f + r * Reglas.Dt)) continue; n.Poner("mini_bolo", MiniPoderes.BoloEspera); Palo(e);
                Botar(n, (d * 1.5f + Hacia(m, n)).Normal, 3.5f + r * 0.5f, 1.5f, m, MiniPoderes.BoloDano, "la bota Valde rodando"); if (EsJefa(n)) { S.Flop(m, (d * -4f).Con(2.5f), 1f, Reglas.SueltaTropiezo, "caida"); return; }
            }
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito o = S.Monitos[i]; if (o == m || !Suelto(o) || o.Tiene("mini_bolo") || !Delante(m, o, d, m.Radio + o.Radio + 0.2f + r * Reglas.Dt)) continue; o.Poner("mini_bolo", MiniPoderes.BoloEspera);
                V2 l = d.Derecha * (V2.Punto(Hacia(m, o), d.Derecha) >= 0f ? 1f : -1f);
                if (m.Jugador < 0) S.Empujar(o, (l * 4f).Con(1f)); else if (S.Flop(o, (d * 3f + l * 3f).Con(3f), 0.9f)) Palo(e);        // la máquina no te bota por accidente; un amigo, sí
            }
        }
        void Palo(Est e) { e.N++; S.Sonido("palitroques", e.M.Pos); S.Visual("mini_palos", e.M.Pos, e.N, e.M.Id); }
        void Chuza(Est e)
        {
            Monito m = e.M; S.Decir(m, "¡CHUZA!"); S.Visual("confeti", m.Pos, 2f, m.Id); S.Sonido("victoria", m.Pos, 0.7f, 30f);
            for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o.EnPie && V3.Dist(o.Pos, m.Pos) < MiniPoderes.ChuzaRadio) o.Mov.Pila = Math.Min(Reglas.PilaMax, o.Mov.Pila + MiniPoderes.ChuzaPila); }
        }

        // ---------- tala: Obeso y no para de hablar ----------
        /// <summary>Cuenta = segundos sin correr. Conversando, a las enemigas de al lado les da lata.</summary>
        void Lata(Est e, float dt)
        {
            Monito m = e.M; if (!m.EnPie || m.Mov.Estado != Estado.DePie || m.Mov.Vel.XZ.Largo > 4.2f) { e.Cuenta = 0f; return; }
            e.Cuenta += dt; if (e.Cuenta < MiniPoderes.LataParte || !Toca(e, 4)) return; bool alguna = false;
            for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (!Mala(n) || V3.Dist(n.Pos, m.Pos) > MiniPoderes.LataRadio) continue; alguna = true; n.Poner("lento_lata", 0.4f, EsJefa(n) ? MiniPoderes.LataJefa : MiniPoderes.LataLento); if (e.Eco <= 0f) S.Visual("zzz", n.Pos, 1.5f, n.Id); }
            if (alguna && e.Eco <= 0f) { e.Eco = 3f; Muestra("mini_lata", m, 3f); S.DecirUna(m, m.Ficha.Frases, 25f); }
        }

        // ---------- ian: No tiene amigos ----------
        /// <summary>Va = está solo, Cuenta = hace cuánto, N = 1 si lo acompaña el cono.</summary>
        void Solo(Est e, float dt)
        {
            Monito m = e.M;
            if (Toca(e, 5))
            {
                float d = 1e9f; for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o != m && o.Vivo && !o.Llego && o.Mov.Estado != Estado.Adentro) d = Math.Min(d, V3.Dist(o.Pos, m.Pos)); }
                bool solo = d > MiniPoderes.SoloRadio; if (solo != e.Va) { e.Va = solo; e.Cuenta = 0f; Muestra("mini_solo", m, solo ? 1f : 0f); }
                if (e.N == 1 && d < MiniPoderes.ConoCelos) { e.N = 0; Muestra("mini_cono", m, 0f); S.Decir(m, "Ya, chao cono. Falta 1 pal lol"); }
                if (solo && Toca(e, 15)) for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (n.Objetivo == m.Id && !EsJefa(n) && V3.Dist(n.Pos, m.Pos) > MiniPoderes.SoloOlvido) n.Objetivo = 0; }
            }
            if (!e.Va) return; e.Cuenta += dt; m.Visible *= MiniPoderes.SoloVisible;
            if (e.N == 0 && e.Espera <= 0f && e.Cuenta > MiniPoderes.ConoTarda && m.EnPie) { e.N = 1; Muestra("mini_cono", m, 1f); S.Decir(m, "¿Su lol?"); }
        }

        // ---------- risv: ¿Cerro ahora? ----------
        /// <summary>Lo suyo está en ModoMov. Aquí contagia a los que van con él mientras sube o va por el pasto. T = para volver a decirlo.</summary>
        void Cerro(Est e)
        {
            Monito m = e.M; if (e.T > 0f) e.T -= 5f * Reglas.Dt; if (m.Mov.Estado != Estado.Trepando && (m.Mov.Estado != Estado.DePie || m.Mov.Vel.XZ.Largo < 1.5f || Movimiento.Cuesta(m.Mov.Pos, m.Mov.Vel.XZ, S.Mundo) < Reglas.SubidaMin && !Movimiento.Campo(S.Mundo.Tipo(m.Pos.X, m.Pos.Z)))) return;
            if (e.Eco <= 0f) { e.Eco = 6f; Muestra("mini_cerro", m, MiniPoderes.CerroDura); if (e.T <= 0f) { e.T = MiniPoderes.CerroFrase; S.Decir(m, "¿Cerro ahora?"); } }
            for (int i = 0; i < todos.Count; i++) if (todos[i] != e && todos[i].M.EnPie && V3.Dist(todos[i].M.Pos, m.Pos) < MiniPoderes.CerroRadio) todos[i].Contagio = MiniPoderes.CerroDura;
        }

        // ---------- ilabaca: la batería del A50 ----------
        /// <summary>Le devuelve la mitad de lo que gastó en el tick. Un cobro grande (pedir Uber) no cuenta. Cuenta = batería anterior, T = lo que tarda en volver el celular que se le cayó; con un amigo en brazos espera.</summary>
        void Bateria(Est e, float dt)
        {
            Monito m = e.M; float g = e.Cuenta - m.Bateria; if (g > 0f && g < 0.05f) m.Bateria += g * MiniPoderes.A50Bateria; e.Cuenta = m.Bateria;
            if (e.T <= 0f || m.Cargando != 0) return; e.T -= dt; if (e.T > 0f) return; string mio = Cosas.Celular + ":" + m.Ficha.Id;
            for (int i = 0; i < S.Objetos.Count; i++) { Objeto o = S.Objetos[i]; if (!o.Borrar && o.Item == mio && o.Dueno == m.Id) { if (S.Recoger(m, o)) S.Visual("mini_a50", o.Pos, 0f, m.Id); return; } }
        }
    }
}
