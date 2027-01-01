using System;
using System.Collections.Generic;

namespace Cande
{
    // La noche de cada uno: paradas del camino, a qué casa se va, Uber, reja, acostarse y llevar a caballito a los que quedaron botados.
    public sealed partial class ModuloAmigos
    {
        const int IgnoraCasa = -5000;                                    // Mente.Ignorar(IgnoraCasa - i): esa casa no le resultó
        static float Pensada { get { return CadaPensar * Reglas.Dt; } }

        // ---------- casas ----------
        static bool EsDe(CasaAmigo c, string ficha) { return c.EsDe(ficha); }
        /// <summary>Entre la reja y la puerta. Detrás de la casa no cuenta.</summary>
        static bool EnElPatio(CasaAmigo c, V2 p)
        {
            V2 eje = c.Entrada - c.Reja; float largo = eje.Largo; eje = eje.Normal; V2 v = p - c.Reja; float hondo = V2.Punto(v, eje);
            return hondo > 0.4f && hondo < largo + 1.5f && Math.Abs(V2.Punto(v, eje.Derecha)) < Math.Max(c.Tam.X, c.Tam.Z) * 0.5f + 1.5f;
        }
        static bool TieneLlaves(Monito m, CasaAmigo c) { for (int i = 0; i < m.Items.Length; i++) if (Cosas.Tipo(m.Items[i]) == Cosas.Llaves && EsDe(c, Cosas.De(m.Items[i]))) return true; return false; }
        Interactuable DeLaCasa(CasaAmigo c, string tipo) { V2 p = tipo == "puerta" ? c.Entrada : c.Reja; for (int i = 0; i < rejas.Count; i++) if (rejas[i].Tipo == tipo && !rejas[i].Borrar && V2.Dist(rejas[i].Pos.XZ, p) < 4f) return rejas[i]; return null; }
        CasaAmigo CasaDe(Mente b) { return b.Casa >= 0 && b.Casa < S.Mundo.Casas.Count ? S.Mundo.Casas[b.Casa] : null; }

        // ---------- solos: pasear, y cuando ya estuvo bueno, irse ----------
        void Guiar(Monito m, Mente b)
        {
            b.Segura = true; b.Parado = false;
            if (!b.ADormir && HoraDeDormir(m, b)) ElegirCasa(m, b);
            if (b.ADormir) IrADormir(m, b); else Pasear(m, b);
        }
        bool HoraDeDormir(Monito m, Mente b)
        {
            if (b.TPlan > 0f || b.Terco && m.Sueno < 82f && b.Visita != null) return false; b.TPlan = 2f; b.Terco = false; float alLlegar = m.Sueno + SuenoDelViaje(m, b); if (!S.PuedeDormir(m) && alLlegar < Reglas.SuenoMinimo + 3f) return false;
            if (alLlegar > b.Tope || S.Run.Hora > Reglas.HoraSol - 0.9f || b.ViveLejos && PuedeUber(m, b) && S.PuedeDormir(m)) return true;                        // si espera más se duerme en el camino
            return m.Paradas.Count >= b.C.Paradas + (Ahorra(m, b) ? 2 : 0);
        }
        /// <summary>Cuánto sueño le va a dar caminar hasta la casa más cercana: es lo que decide si ya no puede esperar más.</summary>
        float SuenoDelViaje(Monito m, Mente b)
        {
            IList<CasaAmigo> l = S.Mundo.Casas; float d = 1e9f; if (b.ViveLejos && PuedeUber(m, b)) return 34f;      // esperar el auto e ir sentado también da sueño
            for (int i = 0; i < l.Count; i++) { CasaAmigo c = l[i]; if (c.Lejos || c.Afuera) continue; float x = V2.Dist(m.Pos.XZ, c.Reja); d = Math.Min(d, x); }
            return Caminata(m, d);
        }
        static float Caminata(Monito m, float metros) { return metros * 1.35f / 3.9f * Reglas.SuenoPorSeg * Copete.Sueno(m.Curadera); }
        /// <summary>Vive lejos y anda juntando para el Uber: no gasta, se fija más en el suelo y da más vueltas.</summary>
        /// <summary>Lo que sale el Uber esta noche (con Uber caro, más).</summary>
        int Tarifa { get { return ModuloUber.Tarifa(S.Run.Mods); } }
        bool Ahorra(Monito m, Mente b) { return b.ViveLejos && !b.SinUber && m.Plata < Tarifa; }
        void Pasear(Monito m, Mente b)
        {
            b.Pasar(Tarea.Guiar); V2 yo = m.Pos.XZ;
            // espera a los que se quedaron atrás, pero no toda la noche
            float atras = 0f; V2 lento = yo; for (int i = 0; i < S.Monitos.Count; i++) { Monito a = S.Monitos[i]; if (a == m || !a.EnPie) continue; Mente o = a.Mente as Mente; if (o == null || o.Sigue != m) continue; float q = V3.Dist(a.Pos, m.Pos); if (q < 90f && q > atras) { atras = q; lento = a.Pos.XZ; } }
            if (atras > 24f && b.TEspera < 7f && b.DEnemiga > 15f) { b.TEspera += Pensada; if (b.TEspera >= 7f) b.TEspera = 12f; Quedarse(m, b, lento); return; }
            b.TEspera = atras < 14f ? 0f : Math.Max(0f, b.TEspera - Pensada * 0.4f);
            if (b.TEstar > 0f) { b.TEstar -= Pensada; Quedarse(m, b, b.MiraA); if (b.TMira < 0.6f) ElegirMirada(m, b, lento); return; }
            if (b.Visita == null || b.Visita.Borrar) { b.Visita = ElegirParada(m, b); if (b.Visita != null && S.Azar.Prob(0.5f)) Di(m, b, b.C.Pasea != "" ? b.C.Pasea : S.Azar.Uno(Vamos), false); }
            if (b.Visita == null) { if (b.Llego || b.TTarea < 0.3f || b.SinRuta) Ir(b, S.Mundo.PuntoCalle(S.Azar, yo, 15f, 45f), 2f); return; }
            float d = V2.Dist(yo, b.Visita.Pos.XZ); if (d > 6f && !b.SinRuta) { Ir(b, b.Visita.Pos.XZ, 1.5f, m.Mov.Pila > 60f || b.Corre && m.Mov.Pila > 25f); return; }
            // llegó: se quedan un rato y cada cual hace lo suyo
            if (d < 7f) { b.TEstar = S.Azar.Entre(8f, 16f); b.Cosa = b.Visita; b.TTarea = 0f; b.TCompra = 0f; } else b.Ignorar(b.Visita.Id, S.Tiempo + 300f); b.Visto(b.Visita.Pos.XZ); b.Visita = null;
        }
        /// <summary>Un lugar donde no haya estado, que lo vaya acercando a su casa, con harto de capricho. El que junta para el Uber prefiere donde pagan.</summary>
        Interactuable ElegirParada(Monito m, Mente b)
        {
            Interactuable r = null; float mc = 1e9f, capricho = b.C.Explora ? 900f : 240f; CasaAmigo mia = S.Mundo.BuscarCasa(m.Ficha.Id); V2 yo = m.Pos.XZ;
            if (b.Antojo && paradas.Count > 0) { b.Antojo = false; float md = 0f; for (int k = 0; k < 4; k++) { string id = S.Azar.Uno(S.Mundo.Lugares).Id; for (int i = 0; i < paradas.Count; i++) { Interactuable x = paradas[i]; float d = x.LugarId == id ? V2.Dist(x.Pos.XZ, yo) : 0f; if (d > md && SirveDeParada(m, b, x)) { md = d; r = x; } } } if (r != null) { b.Terco = true; return r; } }      // hoy se le ocurrió ir a la cresta
            for (int i = 0; i < paradas.Count; i++)
            {
                Interactuable x = paradas[i]; V2 p = x.Pos.XZ; if (!SirveDeParada(m, b, x) || b.YaVio(p)) continue;
                float c = V2.Dist(yo, p) + (mia != null ? V2.Dist(p, mia.Reja) * (b.ViveLejos ? 0.3f : 0.9f) : 0f) + S.Azar.Entre(0f, capricho) - (Ahorra(m, b) && (x.Tipo == "pega" || x.Tipo == "cajero") ? 200f : 0f); if (c < mc) { mc = c; r = x; }
            }
            return r;
        }
        bool SirveDeParada(Monito m, Mente b, Interactuable x) { return !x.Borrar && !b.Ignora(x.Id, S.Tiempo) && !(x.LugarId != "" && m.Paradas.Contains(x.LugarId)) && (x.Tipo != "tienda" && x.Tipo != "apuesta" || m.Plata >= (b.ViveLejos && !b.SinUber ? Tarifa + 2 : 2) || b.Ratero && m.Plata == 0 && x.Tipo == "tienda") && !S.Mundo.SoloAuto(x.Pos.X, x.Pos.Z); }

        /// <summary>Le faltan lucas y hay un monje cerca que todavía no ha pagado: un empujón y salen las cinco del Uber.</summary>
        bool Cobrarle(Monito m, Mente b)
        {
            if (b.Presa != null && (b.Presa.Borrar || b.Presa.EstadoIA == Ia.Huye || b.Presa.EstadoIA == Ia.SeVa || V3.Dist(b.Presa.Pos, m.Pos) > 45f || b.TPresa > 12f)) { b.Ignorar(-b.Presa.Id, S.Tiempo + 90f); b.Presa = null; }
            if (b.Presa == null) { b.TPresa = 0f; if (!Ahorra(m, b) || m.Cargando != 0 || b.DEnemiga < 12f) return false; for (int i = 0; i < S.Npcs.Count; i++) { Npc n = S.Npcs[i]; if (n.Ficha.Id == "el_monje" && !n.Borrar && !b.Ignora(-n.Id, S.Tiempo) && V3.Dist(n.Pos, m.Pos) < 32f) b.Presa = n; } if (b.Presa == null) return false; }
            b.TPresa += Pensada; b.Pasar(Tarea.Buscar); Ir(b, b.Presa.Pos.XZ, 0.9f, true); return true;
        }

        // ---------- a dónde se va a dormir ----------
        bool PuedeUber(Monito m, Mente b) { return !b.SinUber && m.TieneCelular && m.TieneBilletera && m.Bateria > ModuloUber.Bateria + 1f && m.Plata >= ModuloUber.Tarifa(S.Run.Mods); }
        /// <summary>La suya si se puede; si queda lejos y no hay para el Uber, la de un amigo, ojalá uno que ya vaya para allá.</summary>
        void ElegirCasa(Monito m, Mente b)
        {
            int mejor = -1; float mc = 1e9f; bool auto = false; V2 yo = m.Pos.XZ; IList<CasaAmigo> l = S.Mundo.Casas;
            for (int i = 0; i < l.Count; i++)
            {
                CasaAmigo c = l[i]; if (b.Ignora(IgnoraCasa - i, S.Tiempo)) continue; bool mia = EsDe(c, m.Ficha.Id), lejos = c.Lejos || c.Afuera; float d = V2.Dist(yo, c.Reja) * 1.3f, v = d;
                if (lejos) { if (!mia || !PuedeUber(m, b)) continue; v = 50f; }
                else
                {
                    if (!mia) { Monito q = Dueno(c); v += 650f; Mente o = q != null ? q.Mente as Mente : null; if (q == null) v += 160f; else if (q.Llego && q.Donde != "") v += 30f; else if (!q.EnPie || V2.Dist(q.Pos.XZ, yo) > 70f) v += 120f; else if (o != null && o.ADormir && o.Casa == i) v -= 70f; }
                    if (m.Sueno + Caminata(m, d / 1.3f) > 97f) v += 500f;     // se quedaría dormido en el camino
                }
                if (v < mc) { mc = v; mejor = i; auto = lejos; }
            }
            if (mejor < 0) return; b.Casa = mejor; b.ADormir = true; b.PorUber = auto; b.PidioUber = b.Subio = false; b.Fallos = 0; b.TReja = 0f; b.Sigue = null; b.Visita = null; b.TPlan = 20f;
            Di(m, b, EsDe(l[mejor], m.Ficha.Id) ? S.Azar.Uno(MeVoy) : S.Azar.Uno(DondeUnAmigo).Replace("{a}", NombreDe(l[mejor])), true);
        }
        Monito Dueno(CasaAmigo c) { for (int i = 0; i < S.Monitos.Count; i++) if (!S.Monitos[i].Fantasma && EsDe(c, S.Monitos[i].Ficha.Id)) return S.Monitos[i]; return null; }
        string NombreDe(CasaAmigo c) { List<FichaJugable> f = S.Fichas.Jugables; for (int i = 0; i < f.Count; i++) if (EsDe(c, f[i].Id)) return f[i].Nombre; return c.Apodo; }

        void IrADormir(Monito m, Mente b)
        {
            CasaAmigo c = CasaDe(b); if (c == null || !S.PuedeDormir(m) && V2.Dist(m.Pos.XZ, c.Reja) < 12f) { b.ADormir = false; b.Casa = -1; return; }
            b.Pasar(Tarea.Dormir); if (b.PorUber) { EsperarUber(m, b, c); return; }
            if (b.SinRuta && b.TTarea > 6f) { b.Ignorar(IgnoraCasa - b.Casa, S.Tiempo + 150f); ElegirCasa(m, b); return; }
            Ir(b, c.Reja + Mate.Dir(c.RumboReja) * 1.6f, 1.4f, m.Cargando == 0 && (m.Mov.Pila > 60f || b.Corre && m.Mov.Pila > 25f));
        }
        /// <summary>Lo pide por el celular, espera en la vereda y se sube. Si no llega o lo deja tirado en otra parte, se busca otra casa.</summary>
        void EsperarUber(Monito m, Mente b, CasaAmigo c)
        {
            if (b.Subio) { b.PorUber = false; if (V2.Dist(m.Pos.XZ, c.Reja) > 110f) { b.SinUber = true; ElegirCasa(m, b); } return; }
            Interactuable x = PuertaDeUber(m, b, 45f); if (x != null) { Usar(m, b, x, true); return; }
            if (!b.PidioUber) { b.PidioUber = true; b.TUber = 60f; Di(m, b, S.Azar.Uno(PidoUber), true); S.Mensaje(Sala.SlotDe(m), new MensajeCliente { Tipo = "uber", Txt = c.Apodo }); }
            if (b.TUber <= 0f) { b.SinUber = true; ElegirCasa(m, b); return; }
            Quedarse(m, b, b.MiraA); if (b.TMira < 0.6f) ElegirMirada(m, b, m.Pos.XZ);
        }
        Interactuable PuertaDeUber(Monito m, Mente b, float radio)
        {
            for (int i = 0; i < S.Autos.Count; i++) { Auto a = S.Autos[i]; if (a.Borrar || a.Tipo != TipoAuto.Uber || a.Vel.XZ.Largo > 2f || V3.Dist(a.Pos, m.Pos) > radio) continue; Interactuable x = InterDe(a.Id, "uber"); if (x != null && !b.Ignora(x.Id, S.Tiempo) && (x.Texto == null || x.Texto(m) != null)) return x; }
            return null;
        }

        // ---------- la reja ----------
        static bool EnElLote(CasaAmigo c, V2 p) { LoteMapa l = c.Lote; V2 v = p - l.Pos, f = Mate.Dir(l.Rot); return Math.Abs(V2.Punto(v, f)) < l.Tam.Z * 0.5f && Math.Abs(V2.Punto(v, f.Derecha)) < l.Tam.X * 0.5f; }
        /// <summary>Quedó adentro de un patio con la reja cerrada y no venía a dormir ahí: va al portón y lo trepa.</summary>
        bool SalirDelPatio(Monito m, Mente b)
        {
            V2 yo = m.Pos.XZ; IList<CasaAmigo> l = S.Mundo.Casas; CasaAmigo c = null; for (int i = 0; i < l.Count; i++) if (l[i].Lote != null && V2.Dist2(l[i].Reja, yo) < 1600f && !(b.ADormir && b.Casa == i) && !S.Mundo.RejaAbierta(i) && !l[i].Afuera && EnElLote(l[i], yo)) c = l[i];
            if (c == null || b.Sigue != null && EnElLote(c, b.Sigue.Pos.XZ) || m.Cargando != 0) return false; V2 afuera = Mate.Dir(c.RumboReja); b.Pasar(Tarea.Reja); b.Trepa = V2.Dist(yo, c.Reja) < 2.2f; Ir(b, c.Reja + afuera * (b.Trepa ? 2f : -1.2f), 0.7f, false, true); return true;
        }
        /// <summary>La casa a la que el jugador está tratando de entrar, o -1. Pasar por fuera de una no cuenta.</summary>
        int CasaDelJugador(Mente b)
        {
            Monito g = b.Sigue; if (g == null || LoManejaLaIA(g)) return -1; V2 p = g.Pos.XZ; IList<CasaAmigo> l = S.Mundo.Casas;
            if (b.Casa >= 0 && b.Casa < l.Count && V2.Dist(p, l[b.Casa].Reja) < 12f && (g.Mini == "reja" || S.Mundo.RejaAbierta(b.Casa) || g.Vel.XZ.Largo < 2f)) return b.Casa;
            for (int i = 0; i < l.Count; i++) if (V2.Dist2(p, l[i].Reja) < 25f && (g.Mini == "reja" || S.Mundo.RejaAbierta(i) || b.TPlantado > 2.5f)) return i;
            return -1;
        }
        bool EnLaReja(Monito m, Mente b)
        {
            if (!b.ADormir) b.Casa = CasaDelJugador(b); CasaAmigo c = CasaDe(b); if (c == null || b.PorUber) return false;
            V2 yo = m.Pos.XZ, afuera = Mate.Dir(c.RumboReja); float d = V2.Dist(yo, c.Reja); bool patio = EnElPatio(c, yo); if (d > 22f && !patio) return false;
            if (patio || S.Mundo.RejaAbierta(b.Casa)) { b.TReja = 0f; return b.ADormir && Entrar(m, b, c, afuera, patio); }     // con un jugador, entran siguiéndolo
            int papel = Papel(m, b, c); if (papel > 0 && Abrir(m, b, c, afuera, papel == 2)) return true;
            // el resto hace guardia en medialuna, sin tapar la entrada
            b.Pasar(Tarea.Cuidar); float ang = c.RumboReja + (b.Lado > 0f ? 1f : -1f) * (0.65f + Math.Abs(Mate.Sen(b.Angulo)) * 0.75f);
            Ir(b, c.Reja + Mate.Dir(ang) * (4f + Math.Abs(b.Lado) * 0.5f), 1.4f, d > 14f);
            if (b.TMira <= 0f) { b.TMira = S.Azar.Entre(1.5f, 4f); b.MiraA = b.Enemiga != null && b.DEnemiga < 25f ? b.Enemiga.Pos.XZ : c.Reja + Mate.Dir(c.RumboReja + S.Azar.Entre(-1.2f, 1.2f)) * 15f; }
            return true;
        }
        /// <summary>1 = abre, 2 = ayuda, 0 = hace guardia. Primero el que tiene las llaves; si hay un jugador al lado de la reja se le da la oportunidad.</summary>
        int Papel(Monito m, Mente b, CasaAmigo c)
        {
            bool abriendo = false, humano = false, soyElMejor = true; float mio = Costo(m, b, c);
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito a = S.Monitos[i]; if (a == m || !a.EnPie || V2.Dist(a.Pos.XZ, c.Reja) > 8f) continue; if (a.Mini == "reja") { abriendo = true; continue; }
                if (!LoManejaLaIA(a)) { humano = true; continue; } Mente o = a.Mente as Mente; if (o != null && o.Casa == b.Casa && o.Rescata == 0 && a.Mini == "" && PuedeMoverse(a) && Costo(a, o, c) < mio) soyElMejor = false;
            }
            b.TReja = abriendo ? 0f : b.TReja + Pensada; if (!soyElMejor || V2.Dist(m.Pos.XZ, c.Reja) > 9f) return 0;
            return abriendo ? 2 : !humano || b.TReja > 9f ? 1 : 0;
        }
        float Costo(Monito m, Mente b, CasaAmigo c) { return V2.Dist(m.Pos.XZ, c.Reja) - (TieneLlaves(m, c) ? 40f : 0f) - b.C.Mano * 10f + m.Curadera * 0.06f + b.Fallos * 4f - (b.Tarea == Tarea.Reja ? 6f : 0f) + (m.Cargando != 0 ? 50f : 0f) + m.Id * 0.001f; }
        bool Abrir(Monito m, Mente b, CasaAmigo c, V2 afuera, bool ayudante)
        {
            Interactuable x = DeLaCasa(c, ayudante ? "sostener" : "reja");
            if (x != null && b.Fallos < 6 && !b.Ignora(x.Id, S.Tiempo) && (x.Texto == null || x.Texto(m) != null)) { b.Pasar(Tarea.Reja); Usar(m, b, x, true); return true; }
            if (ayudante) return false;
            // no hay cómo abrirla (o ya falló harto): a trepar por encima
            b.Pasar(Tarea.Reja); b.Trepa = b.TReja > 6f && m.Cargando == 0; Ir(b, c.Reja + afuera * (b.Trepa ? -2f : 1.2f), 0.8f, false, true); return true;
        }
        bool Entrar(Monito m, Mente b, CasaAmigo c, V2 afuera, bool patio)
        {
            V2 yo = m.Pos.XZ; bool guardia = m.Cargando == 0 && (b.C.EntraUltimo || EsElMasValiente(m, b, c)), apurado = guardia ? m.Vida < m.VidaMax * 0.3f && b.DEnemiga < 9f : b.DEnemiga < 9f || b.C.Directo || m.Cargando != 0;
            if (!S.PuedeDormir(m) || patio && b.Tarea == Tarea.Entrar && b.TTarea > 45f) { b.Ignorar(IgnoraCasa - b.Casa, S.Tiempo + 120f); b.ADormir = false; b.Casa = -1; return false; }
            if (!patio && !apurado && b.TTarea < (guardia ? 22f : 4f + b.C.Valentia * 8f) && QuedanAfuera(m, b, c))
            {
                b.Pasar(Tarea.Entrar); Ir(b, c.Reja + (afuera + afuera.Derecha * (b.Lado > 0f ? 1f : -1f)) * 2.2f, 1f, false); b.MiraA = c.Reja + afuera * 12f; b.TMira = 0.5f; return true;
            }
            b.Pasar(Tarea.Entrar); bool pasillo = !patio && V2.Dist(yo, c.Reja) > 1.6f && Math.Abs(V2.Punto(yo - c.Reja, afuera.Derecha)) > 0.8f;
            Ir(b, pasillo ? c.Reja + afuera * 1.2f : c.Entrada, pasillo ? 0.8f : 0.7f, m.Cargando == 0, true);
            Interactuable p = DeLaCasa(c, "puerta"); if (p != null) { b.IdAviso = p.Id; b.Segundos = p.Segundos; }
            return true;
        }
        /// <summary>De los que van a esta casa y siguen en la calle, el que aguanta la puerta hasta que entren los demás.</summary>
        bool EsElMasValiente(Monito m, Mente b, CasaAmigo c)
        {
            V2 afuera = Mate.Dir(c.RumboReja);
            for (int i = 0; i < S.Monitos.Count; i++) { Monito a = S.Monitos[i]; if (a == m || !a.EnPie || !LoManejaLaIA(a) || V2.Punto(a.Pos.XZ - c.Reja, afuera) < 0f || V2.Dist(a.Pos.XZ, c.Reja) > 20f) continue; Mente o = a.Mente as Mente; if (o != null && o.Casa == b.Casa && (o.C.Valentia > b.C.Valentia || o.C.Valentia == b.C.Valentia && a.Id < m.Id)) return false; }
            return true;
        }
        /// <summary>Todavía viene alguien: un jugador cerca, o un amigo que también duerme aquí.</summary>
        bool QuedanAfuera(Monito m, Mente b, CasaAmigo c)
        {
            V2 afuera = Mate.Dir(c.RumboReja);
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito a = S.Monitos[i]; if (a == m || !a.Vivo || a.Llego) continue; V2 v = a.Pos.XZ - c.Reja; if (v.Largo > 40f || V2.Punto(v, afuera) < -0.3f) continue; if (!LoManejaLaIA(a)) return true;
                Mente o = a.Mente as Mente; if (o != null && o.ADormir && o.Casa == b.Casa && !o.C.EntraUltimo && (b.C.EntraUltimo || !EsElMasValiente(a, o, c))) return true;
            }
            return false;
        }
        /// <summary>Terminó la noche de alguien. Si un jugador se acostó en una casa, los que andaban con él se acuestan ahí también.</summary>
        void AlTerminar(Monito h)
        {
            if (h.Fantasma) return; int casa = -1; if (h.Donde.StartsWith("casa:", StringComparison.Ordinal)) for (int i = 0; i < S.Mundo.Casas.Count; i++) if (EsDe(S.Mundo.Casas[i], h.Donde.Substring(5))) casa = i;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; Mente b = m.Mente as Mente; if (b == null || b.Sigue != h || m.Llego) continue; b.Sigue = null; b.TElegir = 0f;
                if (casa >= 0 && !b.ADormir && V3.Dist(m.Pos, h.Pos) < 60f && S.PuedeDormir(m)) { b.Casa = casa; b.ADormir = true; b.PorUber = false; b.Fallos = 0; b.TReja = 0f; }
            }
            if (h.Donde == "") { Monito t = Testigo(h.Pos, 18f, h); if (t != null) Responder(t, S.Azar.Uno(SeDurmio), 1f); }
        }

        // ---------- a caballito ----------
        /// <summary>Quedó botado en la calle, o alguien ya lo lleva y le falta el otro.</summary>
        static bool Cargable(Monito a)
        {
            if (a.Fantasma || a.CargadoPor2 != 0 || a.Mov.Estado != Estado.Caido && a.Mov.Estado != Estado.Durmiendo && a.Mov.Estado != Estado.Muerto) return false;
            return a.CargadoPor != 0 || a.Llego && a.Donde != "mina" && !a.Donde.StartsWith("casa", StringComparison.Ordinal);
        }
        /// <summary>Si un jugador lo está arrastrando, va el más cercano a ayudar. Si andan solos y son dos, lo llevan a la casa donde va a dormir uno de ellos.</summary>
        void BuscarCargadores(Monito a)
        {
            bool loLlevan = a.CargadoPor != 0; int ya = 0; Monito uno = null, dos = null; float d1 = 24f, d2 = 24f;
            for (int i = 0; i < S.Monitos.Count; i++)
            {
                Monito m = S.Monitos[i]; if (!m.EnPie || !LoManejaLaIA(m)) continue; Mente b = De(m); if (b.Carga == a.Id) { ya++; continue; }
                if (b.Carga != 0 || b.Rescata != 0 || b.Objetivo != null || b.PorUber || m.Mini != "" || m.Cargando != 0 || b.DEnemiga < 12f || b.Ignora(-a.Id, S.Tiempo) || !PuedeMoverse(m) || !loLlevan && !AndaSolo(m)) continue;
                float d = V3.Dist(m.Pos, a.Pos); if (d < d1) { dos = uno; d2 = d1; uno = m; d1 = d; } else if (d < d2) { dos = m; d2 = d; }
            }
            if (loLlevan) { if (ya == 0 && uno != null) Asignar(uno, a); return; }
            if (ya > 0 || uno == null || dos == null) return; if (!S.PuedeDormir(uno)) { Monito t = uno; uno = dos; dos = t; } if (!S.PuedeDormir(uno)) return;
            Mente g = De(uno); if (!g.ADormir) ElegirCasa(uno, g); CasaAmigo c = CasaDe(g); if (c == null || g.PorUber || V2.Dist(c.Reja, a.Pos.XZ) > 300f) { g.Ignorar(-a.Id, S.Tiempo + 60f); return; }
            Asignar(uno, a); Asignar(dos, a); Di(uno, g, S.Azar.Uno(Caballito).Replace("{a}", a.Ficha.Nombre), true);
        }
        void Asignar(Monito m, Monito a) { Mente b = De(m); b.Carga = a.Id; b.TCarga = b.TSolo = 0f; }
        void DejarCarga(Monito m, Mente b) { if (b.Carga != 0) b.Ignorar(-b.Carga, S.Tiempo + 60f); b.Carga = 0; if (m.Cargando != 0) b.Aprieta |= Boton.Botar; }
        bool Llevar(Monito m, Mente b)
        {
            if (b.Carga == 0) { if (m.Cargando != 0) b.Aprieta |= Boton.Botar; return false; }
            Monito a = S.Buscar(b.Carga) as Monito; bool mio = a != null && m.Cargando == a.Id; b.TCarga += Pensada;
            if (a == null || !mio && !S.SePuedeCargar(m, a) || b.TCarga > 150f) { DejarCarga(m, b); return false; }
            b.Pasar(Tarea.Cargar);
            if (!mio) { Ir(b, a.Pos.XZ, 0.9f, true); b.IdAviso = -a.Id; b.Segundos = 1f; b.Agacha = !a.Llego && V3.Dist(m.Pos, a.Pos) < 3f; return true; }
            Monito otro = S.Buscar(a.CargadoPor == m.Id ? a.CargadoPor2 : a.CargadoPor) as Monito;
            if (otro == null) { b.TSolo += Pensada; if (b.TSolo > 10f) { DejarCarga(m, b); return false; } Quedarse(m, b, a.Pos.XZ); return true; }
            // manda el jugador; entre amigos de la IA, el que va a su casa (si van los dos, el primero de la lista)
            b.TSolo = 0f; Mente o = LoManejaLaIA(otro) ? otro.Mente as Mente : null; bool loSigue = o != null && o.ADormir;
            if (o != null && b.ADormir && (!loSigue || m.Id < otro.Id)) { if (!EnLaReja(m, b)) IrADormir(m, b); return true; }
            if (o != null && !b.ADormir && !loSigue) { DejarCarga(m, b); return false; }
            // acompaña al otro codo a codo: si se separan mucho, se les cae
            Ir(b, otro.Pos.XZ + Mate.Dir(otro.Mov.Rumbo).Derecha * (V2.Punto(m.Pos.XZ - otro.Pos.XZ, Mate.Dir(otro.Mov.Rumbo).Derecha) >= 0f ? 0.95f : -0.95f), 0.25f, otro.Vel.XZ.Largo > 3f, true); return true;
        }
    }
}
