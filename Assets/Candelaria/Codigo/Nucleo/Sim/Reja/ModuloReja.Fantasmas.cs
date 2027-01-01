using System;

namespace Cande
{
    /// <summary>
    /// Jugadores que ya terminaron su noche: la sala les crea un fantasma (Marca.Fantasma) y aqui se mueve. Vuelan por todo el mapa, hablan y asustan.
    /// Atraviesan paredes: si vuelan a la altura de la gente sobre un local (McDo, Copec, Líquidos, farmacia, el after), quedan adentro y lo ven por dentro; saliendo por un muro o subiendo por el techo vuelven a la calle.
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

        const float EntraBajo = 2.4f, SaleArriba = 3.2f;
        void Volar(Monito m, float dt)
        {
            V2 q = m.Ent.Mover; if (q.Largo2 > 1f) q = q.Normal; MundoConInteriores w = S.Mundo as MundoConInteriores; LocalInterior l = w != null ? w.En(m.Mov.Pos) : null; q = q * (m.Ent.Tiene(Boton.Correr) ? (l != null ? 7f : 15f) : (l != null ? 3.5f : 7f));
            float vy = m.Ent.Tiene(Boton.Saltar) ? 4f : m.Ent.Tiene(Boton.Agachar) ? -4f : 0f; V3 p = m.Mov.Pos + new V3(q.X, vy, q.Z) * dt;
            if (l != null)
            {
                bool porMuro = !l.Planta(p.X, p.Z, -0.25f), porTecho = p.Y > l.Piso + l.Plano.Alto - 0.3f && vy > 0f;
                if (porMuro || porTecho) p = Calle(p, porTecho ? SaleArriba + 0.4f : 1.4f, porTecho);
                else p.Y = Mate.Limitar(p.Y, l.Piso + 0.5f, l.Piso + l.Plano.Alto - 0.35f);
            }
            else
            {
                p.X = Mate.Limitar(p.X, S.Mundo.Min.X, S.Mundo.Max.X); p.Z = Mate.Limitar(p.Z, S.Mundo.Min.Z, S.Mundo.Max.Z); float suelo = S.Mundo.Suelo(p.X, p.Z, p.Y); p.Y = Mate.Limitar(p.Y, suelo + 0.6f, suelo + Techo);
                LocalInterior d = w != null && p.Y < suelo + EntraBajo ? Sobre(w, p.X, p.Z) : null; if (d != null) p = Dentro(d, p, 1.3f);
            }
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
                    for (int i = 0; i < S.Monitos.Count; i++)
                    {
                        sigueA = (sigueA + 1) % S.Monitos.Count; Monito v = S.Monitos[sigueA]; if (!EnLaCalle(v)) continue; V3 p = v.Mov.Pos + new V3(0, 1.5f, 0) - Mate.Dir(v.Mov.Rumbo).Con(0f) * 3f;
                        MundoConInteriores w = S.Mundo as MundoConInteriores; LocalInterior l = w != null ? w.En(v.Mov.Pos) : null; m.Mov.Pos = l != null ? Dentro(l, p, 1.3f) : p; break;          // si está en un local, el fantasma entra con él
                    }
                    break;
            }
        }
        /// <summary>El local que está bajo ese punto de la calle (con un poco de margen hacia adentro), o null.</summary>
        static LocalInterior Sobre(MundoConInteriores w, float x, float z) { for (int i = 0; i < w.Locales.Count; i++) if (w.Locales[i].Planta(x, z, -1f)) return w.Locales[i]; return null; }
        /// <summary>Ese punto puesto adentro del local, entre las paredes y a esa altura del piso.</summary>
        static V3 Dentro(LocalInterior l, V3 p, float alto) { float mx = l.Plano.MedioX - 0.8f, mz = l.Plano.MedioZ - 0.8f; return new V3(Mate.Limitar(p.X, l.Centro.X - mx, l.Centro.X + mx), l.Piso + Mate.Limitar(alto, 0.6f, l.Plano.Alto - 0.5f), Mate.Limitar(p.Z, l.Centro.Z - mz, l.Centro.Z + mz)); }
        /// <summary>De vuelta a la calle, en el mismo x y z, a esa altura del suelo.</summary>
        V3 Calle(V3 p, float alto, bool techo) { MundoConInteriores w = S.Mundo as MundoConInteriores; IMundo b = w != null ? w.Base : S.Mundo; return new V3(p.X, b.Suelo(p.X, p.Z, techo ? 60f : 0.5f) + alto, p.Z); }          // por el techo queda sobre el techo; por un muro, en la vereda
        /// <summary>Quien se asusta y como arranca lo decide la IA de la gente con el aviso "susto" (txt = radio).</summary>
        void Asustar(Monito m)
        {
            S.Sonido("grito", m.Mov.Pos); S.Visual("grito", m.Mov.Pos, RadioSusto, m.Id); S.Aviso("susto", m, "9");
            for (int i = 0; i < S.Npcs.Count; i++) if (!S.Npcs[i].Borrar && !EsJefa(S.Npcs[i]) && V3.Dist(S.Npcs[i].Pos, m.Mov.Pos) < RadioSusto) { De(m).Sustos++; break; }
        }
    }
}
