using System;

namespace Cande
{
    /// <summary>Le dice a la IA si a ese amigo le conviene apretar su poder ahora y hacia dónde apuntarlo. ModuloPoderes ya tiene los dos métodos: basta que declare la interfaz y ModuloAmigos lo encuentra solo. Si nadie la implementa, decide AsesorFichas.</summary>
    public interface IAsesorPoder { bool ConvieneUsar(Monito m); float RumboPoder(Monito m); }

    /// <summary>Criterio de reserva: las condiciones de la ficha de cada uno, mirando solo lo que hay en la sala.</summary>
    public sealed class AsesorFichas : IAsesorPoder
    {
        readonly Sala S;
        public AsesorFichas(Sala s) { S = s; }

        public bool ConvieneUsar(Monito m)
        {
            if (m.Recarga > 0f || m.Mini != "" || m.Mov.Estado != Estado.DePie) return false;
            int en9 = Enemigas(m.Pos, 9f), en12 = Enemigas(m.Pos, 12f); float cerca = Cerca(m.Pos); Monito caido = Caido(m, 30f);
            switch (m.Ficha.PoderId)
            {
                case "risa": return en9 >= 2 || cerca < 4f;
                case "skip_cutscene": return m.Vida < m.VidaMax * 0.3f && cerca < 6f;
                case "maximini": return Jefa(m.Pos, 10f) || caido != null && Enemigas(caido.Pos, 6f) > 0 || en9 >= 2;
                case "aceite": return MePersiguen(m, 8f);
                case "tackle": return cerca < 5.5f && (AmigoAtacado(m, 10f) != null || MePersiguen(m, 5f));
                case "malukear": return Enemigas(m.Pos, 35f) >= 3 || MePersiguen(m, 10f);
                case "stealth_puke": return MePersiguen(m, 10f);
                case "escudo": return MePersiguen(m, 4f) || AmigoAtacado(m, 4f) != null;
                case "speedrun": return MePersiguen(m, 12f);
                case "cachipun": return cerca < 4f;
                case "falta_1": return en12 == 0 && HayMuerto();
                case "paquete_usa": return en12 == 0 && Amigos(m, 8f, 2f) >= 2 && S.TFase > Reglas.SalidaQuieta;
                case "animo_mi_perro": return Amigos(m, 10f, 0.6f) >= 1 || m.Vida < m.VidaMax * 0.4f;
                case "queso_senuelo": return en12 >= 2 || MePersiguen(m, 7f);
                case "impreza": return Enemigas(m.Pos, 30f) >= 2 && cerca < 14f || Jefa(m.Pos, 8f);
                case "yo_apano": { Monito a = AmigoAtacado(m, 25f); return a != null && V3.Dist(a.Pos, m.Pos) > 4f; }
                case "tuf_en_la_nuca": return cerca < 2.3f;
                case "segun_yo": return en9 >= 2 || MePersiguen(m, 5f);
                case "lanzar_amigo": { Monito a = AmigoAtacado(m, 3f); return a != null; }
                case "grito_espanol": return Enemigas(m.Pos, 8f) >= 2 || cerca < 4f;
                case "torta_vasca": return cerca < 8f && (MePersiguen(m, 8f) || AmigoAtacado(m, 8f) != null);
                case "contacto": return en12 == 0 && NecesitaContacto(m);
                case "modo_maquina": return MePersiguen(m, 10f) || caido != null && Enemigas(caido.Pos, 10f) > 0;
                case "reposera": return Enemigas(m.Pos, 18f) == 0 && Amigos(m, 10f, 0.6f) + (m.Vida < m.VidaMax * 0.6f ? 1 : 0) >= 2;
            }
            return MePersiguen(m, 6f);
        }

        public float RumboPoder(Monito m) { Npc q = null; float md = 30f; for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; float d = V3.Dist(n.Pos, m.Pos); if (d < md && Amenaza(n)) { md = d; q = n; } } return q != null ? Mate.Rumbo(q.Pos.XZ - m.Pos.XZ) : m.Rumbo; }

        /// <summary>Hostil y en condiciones de molestar.</summary>
        public static bool Amenaza(Npc n) { return !n.Borrar && n.Dueno == 0 && n.Hostil && n.Vida > 0f && !n.Tiene("aturdido") && !n.Tiene("encantada"); }
        int Enemigas(V3 p, float r) { int c = 0; for (int i = 0; i < S.Npcs.Count; i++) if (Amenaza(S.Npcs[i]) && V3.Dist(S.Npcs[i].Pos, p) < r) c++; return c; }
        float Cerca(V3 p) { float d = 1e9f; for (int i = 0; i < S.Npcs.Count; i++) if (Amenaza(S.Npcs[i])) d = Math.Min(d, V3.Dist(S.Npcs[i].Pos, p)); return d; }
        bool Jefa(V3 p, float r) { for (int i = 0; i < S.Npcs.Count; i++) if (S.Npcs[i].Ficha.Clase == "jefa" && Amenaza(S.Npcs[i]) && V3.Dist(S.Npcs[i].Pos, p) < r) return true; return false; }
        bool MePersiguen(Monito m, float r) { for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (n.Objetivo == m.Id && Amenaza(n) && V3.Dist(n.Pos, m.Pos) < r) return true; } return false; }
        Monito AmigoAtacado(Monito m, float r)
        {
            for (int i = 0; i < S.Npcs.Count; i++)
            {
                Npc n = S.Npcs[i]; if (n.Objetivo == 0 || n.Objetivo == m.Id || !Amenaza(n)) continue; Monito a = S.Buscar(n.Objetivo) as Monito;
                if (a != null && a.Vivo && !a.Llego && V3.Dist(a.Pos, m.Pos) < r && V3.Dist(a.Pos, n.Pos) < 7f) return a;
            }
            return null;
        }
        Monito Caido(Monito m, float r) { for (int i = 0; i < S.Monitos.Count; i++) { Monito a = S.Monitos[i]; if (a != m && a.Mov.Estado == Estado.Caido && V3.Dist(a.Pos, m.Pos) < r) return a; } return null; }
        bool HayMuerto() { for (int i = 0; i < S.Monitos.Count; i++) if (!S.Monitos[i].Vivo && !S.Monitos[i].Fantasma) return true; return false; }
        /// <summary>Amigos en pie a menos de r metros con menos de esa fracción de vida.</summary>
        int Amigos(Monito m, float r, float vida) { int c = 0; for (int i = 0; i < S.Monitos.Count; i++) { Monito a = S.Monitos[i]; if (a != m && a.EnPie && a.Vida < a.VidaMax * vida && V3.Dist(a.Pos, m.Pos) < r) c++; } return c; }
        bool NecesitaContacto(Monito m) { for (int i = 0; i < S.Monitos.Count; i++) { Monito a = S.Monitos[i]; if (a.EnPie && V3.Dist(a.Pos, m.Pos) < 6f && (a.Peste != "" || a != m && a.Recarga > 20f)) return true; } return false; }
    }
}
