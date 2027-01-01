using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// La Tía Pocha (ficha tia_pocha, inventada): espera sentada al lado de su puerta. Al dormido que le lleven a caballito lo despierta de un beso, y al que no tiene dónde llegar le presta el sofá.
    /// De las dos maneras te vas con sífilis. Ella hace lo suyo aunque la haya puesto otro módulo.
    /// </summary>
    public sealed partial class ModuloDespertar
    {
        public const float BesoDura = 1.5f, BesoRadio = 3f, SofaDura = 1.2f, PochaVe = 14f, SofaSueno = 60f, PochaLejos = 90f; const string FichaPocha = "tia_pocha";
        sealed class Pocha { public Npc N; public Objeto Luz; public Interactuable Beso, Sofa; public float TFrase; }
        readonly List<Pocha> pochas = new List<Pocha>();

        /// <summary>Su puerta queda más allá de la mitad del camino, un poco para adentro, y nunca cerca de la esquina de la Vieja del Pepo.</summary>
        void PonerPocha()
        {
            if (S.Fichas.Npc(FichaPocha) == null || S.Monitos.Count == 0) return; List<V2> r = new List<V2>(); V2 de = AyudaOla2.Camino(S, r); float largo = 0f; V2 a = de; foreach (V2 q in r) { largo += V2.Dist(a, q); a = q; } if (largo < 100f) largo = 300f; CasaAmigo pepo = S.Mundo.BuscarCasa("pepo");
            for (int i = 0; i < 12; i++) { V2 p = S.Mundo.Caminable(S.Mundo.PuntoCalle(S.Azar, AyudaOla2.EnRuta(S, de, r, largo * S.Azar.Entre(0.35f, 0.75f)), 8f, 30f)); if (i < 11 && (pepo != null && V2.Dist(p, pepo.Reja) < PochaLejos || V2.Dist(p, de) < 40f || S.Mundo.SoloAuto(p.X, p.Z) || S.Mundo.EnRio(p.X, p.Z))) continue; Npc n = S.CrearNpc(FichaPocha, p, S.Azar.Entre(0f, Mate.DosPI)); if (n != null) Adoptar(n); return; }
        }
        void Adoptar(Npc n)
        {
            Pocha p = new Pocha { N = n, TFrase = 3f }; n.Mente = p; n.Dueno = -1; n.Hostil = false; n.Marcar(Marca.Brillo, true); p.Luz = S.CrearObjeto(TipoObjeto.Vela, n.Mov.Pos + (Mate.Dir(n.Mov.Rumbo).Derecha * 0.9f).Con(0f), -1f, n.Id, "puerta_pocha"); p.Luz.Radio = 0.4f; pochas.Add(p);
            p.Beso = S.Interactua("beso", n.Pos, BesoRadio, BesoDura, m => Cargado(m) != null ? "Que la Tía Pocha lo despierte de un beso" : null, m => Besar(p, m)); p.Beso.Sigue = n.Id; p.Beso.Prioridad = 3;
            p.Sofa = S.Interactua("sofa", n.Pos, 2.6f, SofaDura, m => m.Cargando == 0 && AyudaOla2.Libre(m) && QuiereSofa(m) && !S.NoAtiende(m, n) ? "Aceptarle el sofá a la Tía Pocha" : null, m => Hospedar(p, m)); p.Sofa.Sigue = n.Id; p.Sofa.Prioridad = 1;
        }
        /// <summary>El dormido o noqueado que esa persona trae a caballito.</summary>
        Monito Cargado(Monito m) { Monito b = m.Cargando != 0 ? S.Buscar(m.Cargando) as Monito : null; return b != null && AyudaOla2.Raja(b) ? b : null; }
        /// <summary>Con harto sueño, o sin las llaves de su casa.</summary>
        bool QuiereSofa(Monito m) { return S.PuedeDormir(m) && (m.Sueno > SofaSueno || !m.ConLlaves); }
        void Besar(Pocha p, Monito m)
        {
            Monito b = Cargado(m); if (b == null || SinCaso(m, b)) return; Monito q = S.Buscar(b.CargadoPor) as Monito, q2 = S.Buscar(b.CargadoPor2) as Monito; if (!Volver(b, m, "beso", b.VidaMax, "¿Quién fue? ¿QUIÉN FUE?")) return;
            foreach (Monito x in new[] { q, q2 }) if (x != null && x != m) x.Rescates++; S.Decir(p.N, S.Azar.Prob(0.5f) ? "Déjenmelo a mí. ¡MUA!" : "Yo despierto a cualquiera. Tengo diploma"); p.TFrase = 6f; S.Visual("corazones", b.Pos + new V3(0, 1.8f, 0), 2f, b.Id); b.SinDano = Math.Max(b.SinDano, 4f); S.Aviso("pegar_peste", b, "sifilis"); S.Toast(b, "Te despertó un beso. Algo te pica", 2);
        }
        void Hospedar(Pocha p, Monito m)
        {
            S.Decir(p.N, "Pasa, si el sofá se hace cama"); S.Aviso("invita_noche", m, "vieja"); if (m.Mov.Estado == Estado.Adentro || m.Llego) return; S.Aviso("pegar_peste", m, "sifilis"); S.Llegar(m, "vieja");           // si no hay módulo de lugares que haga la escena, termina aquí mismo
        }
        void TickPocha(float dt)
        {
            if (S.Tick % 30 == 0) for (int i = 0; i < S.Npcs.Count; i++) if (S.Npcs[i].Mente == null && S.Npcs[i].Dueno == 0 && S.Npcs[i].Ficha.Id == FichaPocha) Adoptar(S.Npcs[i]);
            for (int i = pochas.Count - 1; i >= 0; i--)
            {
                Pocha p = pochas[i]; if (p.N.Borrar || S.Buscar(p.N.Id) != p.N) { p.Luz.Borrar = p.Beso.Borrar = p.Sofa.Borrar = true; pochas.RemoveAt(i); continue; }
                S.MoverNpc(p.N, new V2(0, 0), 0f); p.TFrase -= dt; if ((S.Tick + p.N.Id) % 15 != 0) continue; Monito m = S.MonitoCerca(p.N.Pos, PochaVe); if (m == null) continue; p.N.Mov.Rumbo = Mate.Rumbo(m.Pos.XZ - p.N.Mov.Pos.XZ);
                if (p.TFrase <= 0f) { p.TFrase = 9f; if (Cargado(m) != null) S.Decir(p.N, "Tráiganlo para acá, déjenmelo a mí"); else S.DecirUna(p.N, p.N.Ficha.Frases); }
            }
        }
    }
}
