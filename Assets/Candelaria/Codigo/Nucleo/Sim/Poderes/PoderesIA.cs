using System;

namespace Cande
{
    // Lo que usa ModuloAmigos para gastar bien el poder. Barato: solo recorre las listas de la sala, sin rutas ni memoria.
    public sealed partial class ModuloPoderes : IAsesorPoder
    {
        /// <summary>¿Es buen momento para que este amigo apriete el poder? Sigue el "Cuando lo maneja la máquina" de cada ficha. Ya mira la recarga.</summary>
        public bool ConvieneUsar(Monito m)
        {
            if (m.Recarga > 0f || !m.EnPie || m.Mov.Estado != Estado.DePie || m.Mini != "" || m.Tiene("quieto") || m.Tiene("sin_frenos")) return false;
            FichaJugable f = m.Ficha; float r = f.PoderRadio; Npc n; Monito o;
            switch (f.PoderId)
            {
                case "risa": return Enemigas(m.Pos, r) >= 2 || Enemigas(m.Pos, 4f) > 0;
                case "skip_cutscene": return m.Vida01 < 0.3f && Enemigas(m.Pos, 6f) > 0;
                case "maximini": n = Enemiga(m.Pos, 10f); return n != null && EsJefa(n) || Enemigas(m.Pos, 10f) >= 2 || BotadoConUna(m, r, 6f) != null;
                case "aceite": return Persigue(m, 8f) != null;
                case "tackle": n = Enemiga(m.Pos, r * 0.9f); return n != null && Ve(m, n) && (AmigoCon(n, m, 3f) || n.Objetivo == m.Id && V3.Dist(n.Pos, m.Pos) < 4f);
                case "malukear": return Enemigas(m.Pos, r) >= 3 || Persigue(m, 15f) != null && Amigo(m, r) != null;
                case "stealth_puke": return Persigue(m, 10f) != null || Enemigas(m.Pos, 4f) > 0;
                case "escudo": n = Enemiga(m.Pos, 4f); return n != null && (Amigo(m, 8f) != null || m.Vida01 < 0.5f);
                case "speedrun": n = Persigue(m, 12f); return n != null && Recta(m, 20f);
                case "cachipun": n = Enemiga(m.Pos, r); return n != null && !n.Tiene("encantada");
                case "falta_1": return HayMuerto() != null && Enemigas(m.Pos, 12f) == 0;
                case "paquete_usa": return Amigos(m, 8f) >= 2 && Enemigas(m.Pos, 10f) == 0 && S.TFase > Reglas.SalidaQuieta;          // regalo para el camino, no para la puerta de la disco
                case "animo_mi_perro": o = MasHerido(m, r); return o != null && o.Vida < 60f;
                case "queso_senuelo": return Enemigas(m.Pos, 12f) >= 2;
                case "impreza": n = Enemiga(m.Pos, 25f); return n != null && Ve(m, n) && (EsJefa(n) && V3.Dist(n.Pos, m.Pos) < 8f || EnLinea(m, (n.Pos.XZ - m.Pos.XZ).Normal, 30f, 2f) >= 2);
                case "yo_apano": o = EnPeligro(m, r); return o != null && (o.Mov.Estado == Estado.Caido || Enemiga(o.Pos, 3.5f) != null && o.Vida01 < 0.8f || o.Vida01 < 0.25f);
                case "tuf_en_la_nuca": n = Enemiga(m.Pos, r); return n != null && !n.Tiene("aturdido") && !n.Tiene("encantada") && (DeEspaldas(n, m) || m.Vida01 > 0.5f);
                case "segun_yo": return Enemigas(m.Pos, r) >= 2;
                case "lanzar_amigo": o = Lanzable(m, r); return o != null && Enemiga(o.Pos, 6f) != null && (o.Mov.Estado == Estado.Caido || o.Vida01 < 0.4f);
                case "grito_espanol": n = Enemiga(m.Pos, r); return n != null && (Enemigas(m.Pos, 8f) >= 2 || AmigoCon(n, m, 4f) || V3.Dist(n.Pos, m.Pos) < 3f);
                case "torta_vasca": n = Enemiga(m.Pos, Math.Min(r, 8f)); return n != null && !n.Tiene("encantada") && !DeEspaldas(n, m) && Ve(m, n);
                case "contacto": o = Contactable(m, r); return o != null && (o.Peste != "" || o.Ficha.PoderId == "falta_1" || o.Recarga > 20f);
                case "modo_maquina": return m.Cargando != 0 && Enemigas(m.Pos, 12f) > 0 || BotadoConUna(m, 6f, 10f) != null;
                case "reposera": return Heridos(m, 10f) >= 2 && Enemigas(m.Pos, 18f) == 0;
            }
            return false;
        }

        /// <summary>Hacia dónde lo apunta la IA. Si el poder no se apunta, el rumbo que ya tiene.</summary>
        public float RumboPoder(Monito m)
        {
            Npc n; Monito o; V2 casa;
            switch (m.Ficha.PoderId)
            {
                case "tackle": case "impreza": case "torta_vasca": case "maximini": n = Enemiga(m.Pos, 25f); return n != null ? Hacia(m.Pos, n.Pos) : m.Rumbo;
                case "queso_senuelo": return Casa(m, out casa) ? Mate.Rumbo(m.Pos.XZ - casa) : (n = Enemiga(m.Pos, 12f)) != null ? Hacia(m.Pos, n.Pos) : m.Rumbo;      // al lado contrario de la casa
                case "lanzar_amigo": o = Lanzable(m, 4f); n = o != null ? Enemiga(o.Pos, 12f) : null; return n != null ? Hacia(n.Pos, m.Pos) : Casa(m, out casa) ? Mate.Rumbo(casa - m.Pos.XZ) : m.Rumbo;
                case "speedrun": n = Persigue(m, 12f); return n != null && V2.Punto(Mate.Dir(m.Rumbo), n.Pos.XZ - m.Pos.XZ) > 0f ? Hacia(n.Pos, m.Pos) : m.Rumbo;
            }
            return m.Rumbo;
        }

        static float Hacia(V3 de, V3 a) { return Mate.Rumbo(a.XZ - de.XZ); }
        static bool DeEspaldas(Npc n, Monito m) { return V2.Punto(Mate.Dir(n.Mov.Rumbo), m.Pos.XZ - n.Pos.XZ) < 0f; }
        Npc Persigue(Monito m, float radio) { Npc r = null; float md = radio; for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (n.Objetivo != m.Id || !EsEnemiga(n)) continue; float d = V3.Dist(n.Pos, m.Pos); if (d < md) { md = d; r = n; } } return r; }
        static bool Sirve(Monito o, Monito m) { return o != m && o.EnPie && o.Mov.Estado != Estado.Adentro; }
        Monito Amigo(Monito m, float radio) { for (int i = 0; i < S.Monitos.Count; i++) if (Sirve(S.Monitos[i], m) && V3.Dist(S.Monitos[i].Pos, m.Pos) <= radio) return S.Monitos[i]; return null; }
        int Amigos(Monito m, float radio) { int k = 0; for (int i = 0; i < S.Monitos.Count; i++) if (Sirve(S.Monitos[i], m) && V3.Dist(S.Monitos[i].Pos, m.Pos) <= radio) k++; return k; }
        int Heridos(Monito m, float radio) { int k = 0; for (int i = 0; i < S.Monitos.Count; i++) if (Sirve(S.Monitos[i], m) && S.Monitos[i].Vida < 60f && V3.Dist(S.Monitos[i].Pos, m.Pos) <= radio) k++; return k; }
        Monito MasHerido(Monito m, float radio) { Monito r = null; for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (Sirve(o, m) && V3.Dist(o.Pos, m.Pos) <= radio && (r == null || o.Vida < r.Vida)) r = o; } return r; }
        /// <summary>¿Esa enemiga tiene encima a un amigo que no sea m?</summary>
        bool AmigoCon(Npc n, Monito m, float radio) { for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o != m && o.Vivo && !o.Llego && V3.Dist(o.Pos, n.Pos) <= radio) return true; } return false; }
        Monito BotadoConUna(Monito m, float radio, float enemiga) { for (int i = 0; i < S.Monitos.Count; i++) { Monito o = S.Monitos[i]; if (o != m && o.Mov.Estado == Estado.Caido && V3.Dist(o.Pos, m.Pos) <= radio && Enemiga(o.Pos, enemiga) != null) return o; } return null; }
        int EnLinea(Monito m, V2 dir, float largo, float medio) { int k = 0; for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (!EsEnemiga(n)) continue; V2 d = n.Pos.XZ - m.Pos.XZ; float a = V2.Punto(d, dir); if (a > 0f && a < largo && Math.Abs(V2.Punto(d, dir.Derecha)) < medio) k++; } return k; }
        bool Recta(Monito m, float metros) { V3 p = m.Pos + Cabeza; return S.Mundo.Ve(p, p + (Mate.Dir(m.Rumbo) * metros).Con(0f)); }
    }
}
