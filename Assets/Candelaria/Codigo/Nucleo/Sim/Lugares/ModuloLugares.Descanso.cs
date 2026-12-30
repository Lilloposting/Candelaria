using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Bancas, refugios y la noche donde una mina. Dormirse es el final de cada uno: lo hace la sala (Cabecear, Llegar); aquí se decide cuándo.</summary>
    public sealed partial class ModuloLugares
    {
        const float HastaDormirse = 12f, AvisoDormirse = 8f, MaxRefugio = 25f, Fundido = 3f, SiestaDeAbdo = 3f;
        /// <summary>Alguien sentado en una banca (Modo Sentado, aunque ya se haya dormido) o escondido en un refugio (Adentro).</summary>
        sealed class Descanso { public Monito M; public Interactuable I; public Estado Modo; public float T, Dormido; public V3 Vuelve; public int Lado; public bool DeAbdo, Aviso; }
        sealed class Noche { public Monito M; public float T; public string Donde; }
        readonly List<Descanso> descansos = new List<Descanso>(); readonly List<Noche> noches = new List<Noche>();

        Descanso DescansoDe(Monito m) { for (int i = 0; i < descansos.Count; i++) if (descansos[i].M == m) return descansos[i]; return null; }
        bool EnBanca(Monito m) { Descanso d = DescansoDe(m); return d != null && d.Modo == Estado.Sentado; }
        void Pararse(Monito m) { Descanso d = DescansoDe(m); if (d != null && d.Modo == Estado.Sentado && m.Mov.Estado == Estado.Sentado) Levantar(d); }

        // ---------- bancas ----------
        bool HayBanca(V2 p) { foreach (V3 b in S.Mundo.Bancas) if (V2.Dist(b.XZ, p) < 30f) return true; return false; }
        bool Ocupado(Interactuable i, int lado) { for (int k = 0; k < descansos.Count; k++) if (descansos[k].I == i && descansos[k].Lado == lado) return true; return false; }
        void PonerBanca(V3 b, bool deAbdo)
        {
            Interactuable i = null; i = S.Interactua("banca", b, 1.9f, 0f, m =>
            {
                Descanso d = DescansoDe(m); if (d != null) return d.I == i && m.Mov.Estado == Estado.Sentado ? "Pararse" : null;
                return m.Disponible() && m.Cargando == 0 && (!Ocupado(i, 1) || !Ocupado(i, -1)) ? deAbdo ? "Sentarse en la banquita de Abdo" : "Sentarse un rato" : null;
            }, m => { Descanso d = DescansoDe(m); int lado = !Ocupado(i, 1) ? 1 : !Ocupado(i, -1) ? -1 : 0; if (d != null) Levantar(d); else if (lado != 0) Sentar(m, i, b, lado, deAbdo); });
        }
        void Sentar(Monito m, Interactuable i, V3 b, int lado, bool deAbdo)
        {
            V2 frente = m.Pos.XZ - b.XZ; frente = frente.Largo2 > 0.04f ? frente.Normal : Mate.Dir(m.Rumbo); descansos.Add(new Descanso { M = m, I = i, Modo = Estado.Sentado, Vuelve = m.Pos, Lado = lado, DeAbdo = deAbdo }); S.Parada(m, deAbdo ? "banquita" : "banca");
            m.Poner(b + (frente.Derecha * (0.45f * lado)).Con(0f)); m.Mov.Rumbo = m.Rumbo = Mate.Rumbo(frente); m.Mov.Estado = Estado.Sentado; m.Mov.T = 0f;
        }
        /// <summary>De vuelta al lugar desde donde se sentó o entró.</summary>
        void Levantar(Descanso d) { descansos.Remove(d); if (d.Modo == Estado.Adentro) { d.M.Parar(); Ocupar(d.I, d.M, 30f); } else S.Dejar(d.M, d.Vuelve.XZ, d.Vuelve.Y); }

        void TickDescansos(float dt)
        {
            for (int i = descansos.Count - 1; i >= 0; i--)
            {
                Descanso d = descansos[i]; Monito m = d.M; Estado e = m.Mov.Estado; d.T += dt; if (m.Llego || m.CargadoPor != 0) { descansos.RemoveAt(i); continue; }
                if (d.Modo == Estado.Sentado && e == Estado.Durmiendo) { d.Dormido += dt; if (d.DeAbdo && d.Dormido > SiestaDeAbdo) { descansos.RemoveAt(i); Skip(m); } continue; }
                if (d.Dormido > 0f && e == Estado.DePie) { Levantar(d); continue; }                                                 // un amigo lo despertó: baja de la banca
                if (e != d.Modo) { descansos.RemoveAt(i); continue; }                                                               // lo botaron
                if (d.T > 0.6f && (m.Ent.Mover.Largo2 > 0.2f || m.Apreto(Boton.Saltar))) { Levantar(d); continue; }
                if (d.Modo == Estado.Adentro) { m.DarPila(20f * dt); if (d.T > MaxRefugio) { Levantar(d); S.Toast(m, "Van a cerrar: te echaron", 2); } continue; }
                m.DarPila(30f * dt); m.Curar(-1.2f * dt); m.Vida = Math.Min(m.VidaMax, m.Vida + 1.5f * dt); bool cae = d.DeAbdo || S.PuedeDormir(m);
                if (m.Jugador < 0 && m.Sueno < Reglas.SuenoAviso) { if (d.T > AvisoDormirse) Levantar(d); continue; }                // la máquina no termina su noche por descansar un rato
                if (!d.Aviso && d.T > AvisoDormirse) { d.Aviso = true; S.Toast(m, cae ? "Se te cierran los ojos. Muévete si no quieres dormir aquí" : "Todavía no tienes sueño", cae ? 2 : 0); }
                if (cae && d.T > HastaDormirse) S.Cabecear(m);
            }
        }
        /// <summary>Solo pasa en la banquita de Abdo: despierta en cualquier parte del pueblo, sin acordarse, y sigue.</summary>
        void Skip(Monito m)
        {
            V3 antes = m.Pos; V2 p = antes.XZ; S.Despertar(m, null); S.Cine(m, "skip", 3f); for (int i = 0; i < 8; i++) { p = S.Mundo.PuntoCalle(S.Azar, antes.XZ, 80f, 380f); if (!S.Mundo.SoloAuto(p.X, p.Z)) break; }
            S.Visual("teleport", antes); S.Dejar(m, p, 40f); m.SinDano = Math.Max(m.SinDano, 3f); m.Sueno = Math.Min(m.Sueno, 45f); S.Visual("teleport", m.Pos); S.Toast(m, "Skip cutscene. ¿Dónde estoy?", 0); S.Aviso("skip", m);
        }

        // ---------- refugio ----------
        void PonerRefugio(Lugar l, V3 p)
        {
            string txt = "Esconderse en " + l.Nombre; Interactuable i = null; i = S.Interactua("refugio", p, 1.8f, 0f, m =>
            { Descanso d = DescansoDe(m); if (d != null) return d.I == i ? "Salir" : null; return m.Disponible() && m.Cargando == 0 && Libre(i, m) ? txt : null; }, m =>
            {
                Descanso d = DescansoDe(m); if (d != null) { Levantar(d); return; }
                descansos.Add(new Descanso { M = m, I = i, Modo = Estado.Adentro, Vuelve = m.Pos }); m.Mov.Vel = new V3(0, 0, 0); m.Mov.Estado = Estado.Adentro; m.Mov.T = 0f; S.Parada(m, l.Id); S.Toast(m, "Muévete para salir", 0);
            }); i.LugarId = l.Id;
        }

        // ---------- la noche donde una mina ----------
        /// <summary>Aviso "invita_noche" cuando ya aceptó (txt = "after" o "vieja" si es ahí; si no, donde una mina). Fundido a negro y ahí termina su noche.</summary>
        void Invitar(Monito m, string txt)
        {
            Pararse(m); Estado e = m.Mov.Estado; if (!m.EnPie || m.CargadoPor != 0 || e == Estado.EnAuto || e == Estado.Adentro || e == Estado.Trepando) return;
            if (!S.PuedeDormir(m)) { S.Toast(m, "Todavía no tienes sueño. Da otra vuelta", 2); return; }
            S.Soltar(m); m.Mini = ""; noches.Add(new Noche { M = m, Donde = txt == "after" || txt == "vieja" ? txt : "mina" }); m.Mov.Vel = new V3(0, 0, 0); m.Mov.Estado = Estado.Adentro; m.Mov.T = 0f; S.Cine(m, "noche", Fundido);
        }
        void TickNoches(float dt)
        {
            for (int i = noches.Count - 1; i >= 0; i--)
            {
                Noche n = noches[i]; Monito m = n.M; n.T += dt; if (m.Mov.Estado != Estado.Adentro || m.Llego) { noches.RemoveAt(i); continue; } if (n.T < Fundido) continue;
                noches.RemoveAt(i); if (n.Donde == "vieja") S.Aviso("pegar_peste", m, "sifilis"); else if (S.Azar.Prob(0.35f)) S.Aviso("pegar_peste", m); S.Llegar(m, n.Donde);
            }
        }
    }
}
