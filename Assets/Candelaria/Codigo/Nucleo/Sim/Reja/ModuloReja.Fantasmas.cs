using System;

namespace Cande
{
    /// <summary>
    /// Jugadores sin cuerpo: murieron o llegaron y ya no queda ningun amigo libre. Usan su mismo monito con Marca.Fantasma, vuelan cerca de los vivos y penan.
    /// mensaje fantasma(Txt): "frase", "asustar" o "siguiente" (salta al amigo vivo que sigue).
    /// </summary>
    public sealed partial class ModuloReja
    {
        const float EsperaFantasma = 2f, CorreaFantasma = 40f, RadioSusto = 9f;
        readonly float[] sinCuerpo = new float[Reglas.MaxJugadores], esperaSusto = new float[Reglas.MaxJugadores], esperaFrase = new float[Reglas.MaxJugadores];
        int sigueA;

        static bool EnLaCalle(Monito m) { return m.Vivo && !m.Llego; }
        void TickFantasmas(float dt)
        {
            for (int i = 0; i < S.Monitos.Count; i++) if (S.Monitos[i].Es(Marca.Fantasma) && (EnLaCalle(S.Monitos[i]) || S.Monitos[i].Jugador < 0)) S.Monitos[i].Marcar(Marca.Fantasma, false);      // revivio o quedo sin dueño
            for (int s = 0; s < S.Asientos.Length; s++)
            {
                if (esperaSusto[s] > 0f) esperaSusto[s] -= dt; if (esperaFrase[s] > 0f) esperaFrase[s] -= dt;
                Asiento a = S.Asientos[s]; Monito m = a == null || a.EsBot ? null : S.MonitoDe(s);
                if (a == null || a.EsBot || m != null && EnLaCalle(m)) { sinCuerpo[s] = 0f; continue; }
                sinCuerpo[s] += dt; if (sinCuerpo[s] < EsperaFantasma) continue;
                if (HayLibre()) { S.TomarNpc(a); sinCuerpo[s] = 0f; continue; }        // revivieron a alguien: hay cuerpo de nuevo
                if (m == null) m = CuerpoFantasma(a);
                if (!m.Es(Marca.Fantasma)) { m.Marcar(Marca.Fantasma, true); S.Toast(m, m.Llego ? "Ya llegaste. Ahora puedes penar a los demás" : "Quedaste de fantasma", 0); }
                Volar(m, dt);
            }
        }
        bool HayLibre() { for (int i = 0; i < S.Monitos.Count; i++) if (S.Monitos[i].Jugador < 0 && EnLaCalle(S.Monitos[i])) return true; return false; }
        /// <summary>Entro tarde y no quedaba nadie: se le crea un cuerpo ya muerto. Si lo reviven, juega.</summary>
        Monito CuerpoFantasma(Asiento a)
        {
            Monito m = S.NuevoMonito(S.Fichas.Jugable(a.Ficha) ?? S.Fichas.Jugables[0]); m.Vida = 0f; m.Mov.Estado = Estado.Muerto; m.Causa = "llegó tarde al carrete"; m.Jugador = a.Slot; a.MonitoId = m.Id;
            Monito v = Vecino(new V3(0, 0, 0)); if (v != null) m.Poner(v.Mov.Pos); De(m); return m;
        }
        Monito Vecino(V3 p) { Monito r = null; float md = 1e9f; for (int i = 0; i < S.Monitos.Count; i++) if (EnLaCalle(S.Monitos[i])) { float d = V3.Dist(S.Monitos[i].Mov.Pos, p); if (d < md) { md = d; r = S.Monitos[i]; } } return r; }

        void Volar(Monito m, float dt)
        {
            V2 q = m.Ent.Mover; if (q.Largo2 > 1f) q = q.Normal; q = q * (m.Ent.Tiene(Boton.Correr) ? 11f : 6.5f);
            float vy = m.Ent.Tiene(Boton.Saltar) ? 4f : m.Ent.Tiene(Boton.Agachar) ? -4f : 0f; V3 p = m.Mov.Pos + new V3(q.X, vy, q.Z) * dt;
            Monito v = Vecino(p); if (v != null) { V2 d = p.XZ - v.Mov.Pos.XZ; if (d.Largo > CorreaFantasma) p = (v.Mov.Pos.XZ + d.Normal * CorreaFantasma).Con(p.Y); }      // siempre cerca de alguien
            p.X = Mate.Limitar(p.X, S.Mundo.Min.X, S.Mundo.Max.X); p.Z = Mate.Limitar(p.Z, S.Mundo.Min.Z, S.Mundo.Max.Z);
            float suelo = S.Mundo.Suelo(p.X, p.Z, p.Y); p.Y = Mate.Limitar(p.Y, suelo + 0.6f, suelo + 9f);
            m.Mov.Pos = p; m.Mov.Vel = q.Con(vy); if (q.Largo2 > 0.1f) m.Mov.Rumbo = Mate.GirarHacia(m.Mov.Rumbo, Mate.Rumbo(q), 8f * dt);
        }

        void AccionFantasma(int slot, Monito m, string accion)
        {
            if (!m.Es(Marca.Fantasma)) return;
            switch (accion)
            {
                case "frase": if (esperaFrase[slot] > 0f) return; esperaFrase[slot] = 2.5f; S.DecirUna(m, m.Ficha.Frases); De(m).Mensajes++; break;
                case "asustar": if (esperaSusto[slot] > 0f) return; esperaSusto[slot] = 12f; Asustar(m); break;
                case "siguiente":
                    for (int i = 0; i < S.Monitos.Count; i++) { sigueA = (sigueA + 1) % S.Monitos.Count; Monito v = S.Monitos[sigueA]; if (EnLaCalle(v)) { m.Mov.Pos = v.Mov.Pos + new V3(0, 1.5f, 0) - Mate.Dir(v.Mov.Rumbo).Con(0f) * 3f; break; } }
                    break;
            }
        }
        /// <summary>Quien se asusta y como arranca lo decide la IA de la gente con el aviso "susto" (txt = radio).</summary>
        void Asustar(Monito m)
        {
            S.Sonido("grito", m.Mov.Pos); S.Visual("grito", m.Mov.Pos, RadioSusto, m.Id); S.Aviso("susto", m, "9");
            for (int i = 0; i < S.Npcs.Count; i++) if (!S.Npcs[i].Borrar && !EsJefa(S.Npcs[i]) && V3.Dist(S.Npcs[i].Pos, m.Mov.Pos) < RadioSusto) { De(m).Sustos++; break; }
        }
    }
}
