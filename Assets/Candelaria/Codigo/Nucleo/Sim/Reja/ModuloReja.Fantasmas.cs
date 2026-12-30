using System;

namespace Cande
{
    /// <summary>
    /// Jugadores que ya terminaron su noche: la sala les crea un fantasma (Marca.Fantasma) y aqui se mueve. Vuelan por todo el mapa, hablan y asustan.
    /// mensaje fantasma(Txt): "frase", "asustar" o "siguiente" (salta al amigo despierto que sigue).
    /// </summary>
    public sealed partial class ModuloReja
    {
        const float RadioSusto = 9f, Techo = 14f;
        readonly float[] esperaSusto = new float[Reglas.MaxJugadores], esperaFrase = new float[Reglas.MaxJugadores];
        int sigueA;

        static bool EnLaCalle(Monito m) { return m.Vivo && !m.Llego && !m.Fantasma; }
        void TickFantasmas(float dt)
        {
            for (int s = 0; s < S.Asientos.Length; s++)
            {
                if (esperaSusto[s] > 0f) esperaSusto[s] -= dt; if (esperaFrase[s] > 0f) esperaFrase[s] -= dt;
                Asiento a = S.Asientos[s]; if (a == null || a.EsBot) continue; Monito m = S.MonitoDe(s);
                if (m == null) { if (S.TFase > 1f && !S.TomarNpc(a)) LlegaTarde(a); continue; } if (m.Fantasma) Volar(m, dt);
            }
        }
        /// <summary>Entro cuando ya no quedaba ningun amigo libre: mira la noche como fantasma.</summary>
        void LlegaTarde(Asiento a)
        {
            Monito f = S.NuevoMonito(S.Fichas.Jugable(a.Ficha) ?? S.Fichas.Jugables[0]); for (int i = 0; i < f.Items.Length; i++) { f.Items[i] = null; f.Cantidad[i] = 0; }
            f.Mov.Estado = Estado.Muerto; f.Llego = true; f.Jugador = a.Slot; f.Marcar(Marca.Fantasma, true); a.MonitoId = f.Id;
            Monito v = Vecino(new V3(0, 0, 0)); f.Poner((v != null ? v.Mov.Pos : new V3(0, 0, 0)) + new V3(0, 1.4f, 0)); S.Toast(f, "Llegaste tarde al carrete: anda a penar un rato", 0);
        }
        Monito Vecino(V3 p) { Monito r = null; float md = 1e9f; for (int i = 0; i < S.Monitos.Count; i++) if (EnLaCalle(S.Monitos[i])) { float d = V3.Dist(S.Monitos[i].Mov.Pos, p); if (d < md) { md = d; r = S.Monitos[i]; } } return r; }

        void Volar(Monito m, float dt)
        {
            V2 q = m.Ent.Mover; if (q.Largo2 > 1f) q = q.Normal; q = q * (m.Ent.Tiene(Boton.Correr) ? 15f : 7f);
            float vy = m.Ent.Tiene(Boton.Saltar) ? 4f : m.Ent.Tiene(Boton.Agachar) ? -4f : 0f; V3 p = m.Mov.Pos + new V3(q.X, vy, q.Z) * dt;
            p.X = Mate.Limitar(p.X, S.Mundo.Min.X, S.Mundo.Max.X); p.Z = Mate.Limitar(p.Z, S.Mundo.Min.Z, S.Mundo.Max.Z);
            float suelo = S.Mundo.Suelo(p.X, p.Z, p.Y); p.Y = Mate.Limitar(p.Y, suelo + 0.6f, suelo + Techo);
            m.Mov.Pos = p; m.Mov.Vel = q.Con(vy); if (q.Largo2 > 0.1f) m.Mov.Rumbo = Mate.GirarHacia(m.Mov.Rumbo, Mate.Rumbo(q), 8f * dt);
        }

        void AccionFantasma(int slot, Monito m, string accion)
        {
            if (!m.Fantasma) return;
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
