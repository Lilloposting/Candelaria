using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Estado de un Regador (va en Npc.Mente).</summary>
    sealed class Regador
    {
        public Npc N; public string Hace = "pasea"; public float T, TRocia, TEmocion, TFrase, TRuta, TAtasco; public int A; public bool Emocionado; public V2 Meta, Antes; public readonly List<V2> Ruta = new List<V2>(); public int IRuta;
        public readonly Dictionary<int, float> Ya = new Dictionary<int, float>(); public int Mojadas;
    }

    /// <summary>
    /// El Regador: compañero buena onda que te conoce de algún lado. Te ve, se te pone al frente y habla; cada frase es una rociada que deja resbaloso el piso DELANTE de él. Escucharlo de lado o por detrás no moja.
    /// Si contestas, se emociona y llega más lejos. A un dormido lo despierta si le habla en la cara. Siempre hay uno en el camino.
    /// </summary>
    public sealed partial class ModuloExtras
    {
        public const float RiegaVe = 14f, RiegaCerca = 1.8f, RiegaHabla = 10f, RiegaCada = 1.2f, RiegaLargo = 2.5f, RiegaEmocion = 4f, RiegaSemi = 0.65f, RiegaDura = 12f, RiegaRepite = 60f, RiegaTrote = 4.2f, RiegaVida = 45f, RiegaCorre = 3.4f; const int CharcosMax = 8;
        readonly List<Regador> regadores = new List<Regador>(); readonly List<Objeto> charcos = new List<Objeto>();
        void LimpiarRegador() { regadores.Clear(); charcos.Clear(); }

        /// <summary>Uno siempre, en el primer tercio del camino; a veces otro más adelante.</summary>
        void PonerRegador()
        {
            if (S.Fichas.Npc("el_regador") == null || S.Monitos.Count == 0) return; Monito m = S.Monitos[0]; foreach (Monito x in S.Monitos) if (x.Jugador >= 0) { m = x; break; }
            V2 de = m.Pos.XZ; CasaAmigo c = S.Mundo.BuscarCasa(m.Ficha.Id); V2 a = c != null && !c.Afuera ? c.Reja : S.Mundo.PuntoCalle(S.Azar, de, 200f, 300f); List<V2> r = new List<V2>(); if (!S.Mundo.Ruta(de, a, r, ModoRuta.Calle)) r.Clear();
            NacerRegador(EnRuta(de, r, S.Azar.Entre(55f, 110f), 60f)); if (S.Azar.Prob(0.35f)) NacerRegador(EnRuta(de, r, S.Azar.Entre(220f, 340f), 240f));
        }
        V2 EnRuta(V2 de, List<V2> r, float metros, float def)
        { V2 p = de; for (int i = 0; i < r.Count; i++) { float l = V2.Dist(p, r[i]); if (l >= metros) return p + (r[i] - p).Normal * metros; metros -= l; p = r[i]; } return r.Count > 0 ? p : S.Mundo.PuntoCalle(S.Azar, de, def * 0.7f, def); }
        void NacerRegador(V2 p) { Npc n = S.CrearNpc("el_regador", p, S.Azar.Entre(0f, Mate.DosPI)); if (n != null) Adoptar(n); }
        void Adoptar(Npc n) { Regador r = new Regador { N = n, Meta = n.Mov.Pos.XZ, Antes = n.Mov.Pos.XZ }; n.Mente = r; n.Dueno = -1; n.Hostil = false; regadores.Add(r); }
        internal Npc UnRegador() { return regadores.Count > 0 ? regadores[0].N : null; }

        void TickRegador(float dt)
        {
            if (S.Tick % 30 == 0) for (int i = 0; i < S.Npcs.Count; i++) if (S.Npcs[i].Mente == null && S.Npcs[i].Ficha.Id == "el_regador" && S.Npcs[i].Dueno == 0) Adoptar(S.Npcs[i]);        // el que haya puesto otro módulo también habla así
            for (int i = charcos.Count - 1; i >= 0; i--) if (charcos[i].Borrar || S.Buscar(charcos[i].Id) != charcos[i]) charcos.RemoveAt(i);
            for (int i = regadores.Count - 1; i >= 0; i--) { Regador r = regadores[i]; if (r.N.Borrar || S.Buscar(r.N.Id) != r.N) { regadores.RemoveAt(i); continue; } Vivir(r, dt); }
            if (charcos.Count > 0) Resbalar(dt);
        }
        void Pasa(Regador r, string que, int a = 0) { r.Hace = que; r.T = 0f; r.A = a; r.Ruta.Clear(); r.IRuta = 0; r.TRuta = 0f; r.N.EstadoIA = que == "habla" ? "conversa" : "patrulla"; r.N.Extra = (byte)(que == "habla" ? 1 : 0); r.N.Marcar(Marca.Hablando, que == "habla"); }
        void Vivir(Regador r, float dt)
        {
            Npc n = r.N; r.T += dt; if (r.TFrase > 0f) r.TFrase -= dt; if (r.TEmocion > 0f) r.TEmocion -= dt; V2 yo = n.Mov.Pos.XZ;
            if (n.Mov.Estado == Estado.Flop || n.Tiene("aturdido")) { S.MoverNpc(n, new V2(0, 0), 0f); if (r.Hace == "habla") { S.DecirUna(n, n.Ficha.FrasesDerrota); Fin(r); } return; }
            switch (r.Hace)
            {
                case "pasea":
                    if ((S.Tick + n.Id) % 15 == 0) { Monito v = Elegir(r); if (v != null) { Pasa(r, "va", v.Id); Hablar(r, n.Ficha.Frases, true); return; } }
                    if (Ir(r, r.Meta, 1.4f, dt, 1.2f) || r.T > 25f) { r.T = 0f; r.Meta = S.Mundo.PuntoCalle(S.Azar, n.Casa, 3f, 18f); } if (r.TFrase <= 0f && S.MonitoCerca(n.Pos, 18f) != null) Hablar(r, n.Ficha.Frases, false); break;
                case "va":
                {
                    Monito v = S.Buscar(r.A) as Monito; if (v == null || !Sirve(v) || r.T > 14f) { Fin(r); return; } V2 cara = Al_frente(v); float d = V2.Dist(yo, v.Mov.Pos.XZ);
                    if (d < RiegaCerca + 0.6f || d < 3f && V2.Dist(yo, cara) < 0.8f) { Pasa(r, "habla", v.Id); r.TRocia = 0.7f; r.Emocionado = false; S.Toast(v, "Te pilló " + n.Ficha.Nombre + ". Escúchalo de lado", 0); return; } Ir(r, cara, RiegaTrote, dt, 0.4f); break;
                }
                default:
                {
                    Monito v = S.Buscar(r.A) as Monito; if (v == null || !Sirve(v) || V2.Dist(yo, v.Mov.Pos.XZ) > 9f) { S.DecirUna(n, new[] { "¡Oye, si no he terminado!", "¿Por qué te hai ido?" }); Fin(r); return; }
                    // te sigue y se te pone al frente
                    V2 cara = Al_frente(v); float falta = V2.Dist(yo, cara); if (falta > 0.7f) { V2 paso = cara - yo; if (V2.Dist(yo, v.Mov.Pos.XZ) < 1.1f) paso = paso + (yo - v.Mov.Pos.XZ).Normal; S.MoverNpc(n, paso.Normal, Math.Min(RiegaTrote, 1.5f + falta * 1.6f)); } else S.MoverNpc(n, new V2(0, 0), 0f);
                    n.Mov.Rumbo = Mate.GirarHacia(n.Mov.Rumbo, Mate.Rumbo(v.Mov.Pos.XZ - n.Mov.Pos.XZ), 5f * dt); r.TRocia -= dt; if (r.TRocia <= 0f) { r.TRocia = RiegaCada; Rociar(r, r.Emocionado ? RiegaEmocion : RiegaLargo); r.Emocionado = false; if (r.TFrase <= 0f) Hablar(r, n.Ficha.Frases, true); }
                    if (r.T >= RiegaHabla) Despedirse(r, v); break;
                }
            }
        }
        void Fin(Regador r) { if (r.A != 0) r.Ya[r.A] = S.Tiempo; r.N.Casa = r.N.Mov.Pos.XZ; r.Meta = r.N.Casa; Pasa(r, "pasea"); }
        void Hablar(Regador r, IList<string> l, bool ya) { if (l.Count == 0 || !ya && r.TFrase > 0f) return; r.TFrase = r.Hace == "pasea" ? 9f : 2.3f; S.DecirUna(r.N, l); }
        /// <summary>Escuchó hasta el final: un dato si lo hay, y si no, se le pasó un poco el sueño de tanta agua.</summary>
        void Despedirse(Regador r, Monito v)
        {
            Fin(r); if (AyudaOla2.Raja(v)) return; S.Decir(r.N, S.Azar.Prob(0.5f) ? "Compañero, usted sí que sabe escuchar" : "Me quedé seco"); Objeto o = null; float md = 120f; for (int i = 0; i < S.Objetos.Count; i++) { Objeto x = S.Objetos[i]; if (x.Borrar || x.Tipo != TipoObjeto.Item || x.Item != Cosas.Lucas) continue; float d = V3.Dist(x.Pos, v.Pos); if (d < md && d > 6f) { md = d; o = x; } }
            if (o != null && S.Azar.Prob(0.5f)) { o.Marcar(Marca.Brillo, true); S.Toast(v, "Te sopló un dato: hay lucas botadas " + AyudaOla2.Hacia(v.Pos, o.Pos), 1); } else { S.Despabilar(v, 5f); S.Toast(v, "Quedaste mojado y más despierto", 0); }
        }
        /// <summary>Le sirve cualquiera a pie, y con gusto un dormido: ese no se le arranca.</summary>
        bool Sirve(Monito m) { return AyudaOla2.Raja(m) && m.CargadoPor == 0 && m.Mov.Pos.Y > -20f && (!m.Llego || m.Despertadas < Reglas.DespertadasMax) || AyudaOla2.Afuera(m) && m.Mini == "" && !m.Tiene("invisible"); }
        Monito Elegir(Regador r)
        {
            Monito b = null; float md = RiegaVe; foreach (Monito m in S.Monitos) { float t; if (!Sirve(m) || Math.Abs(m.Mov.Pos.Y - r.N.Mov.Pos.Y) > 3f || r.Ya.TryGetValue(m.Id, out t) && S.Tiempo - t < RiegaRepite) continue; float d = V3.Dist(m.Mov.Pos, r.N.Mov.Pos) - (AyudaOla2.Raja(m) ? 6f : 0f) + (m.Jugador >= 0 ? 0f : 4f); if (d < md) { md = d; b = m; } } return b;
        }
        /// <summary>Un poco más allá de la nariz del otro (si va corriendo, le corta el paso).</summary>
        static V2 Al_frente(Monito v) { V2 d = AyudaOla2.Raja(v) ? Mate.Dir(v.Mov.Rumbo) : v.Mov.Vel.XZ.Largo > 1f ? v.Mov.Vel.XZ.Normal : Mate.Dir(v.Mov.Rumbo); return v.Mov.Pos.XZ + d * RiegaCerca + v.Mov.Vel.XZ * 0.25f; }
        bool Ir(Regador r, V2 meta, float vel, float dt, float llega)
        {
            Npc n = r.N; V2 yo = n.Mov.Pos.XZ; float d = V2.Dist(yo, meta); if (d < llega) { S.MoverNpc(n, new V2(0, 0), 0f); return true; } r.TRuta -= dt; V2 paso = meta;
            if (d > 4f) { if (r.TRuta <= 0f) { r.TRuta = r.Hace == "va" ? 0.9f : 6f; r.IRuta = 0; if (!S.Mundo.Ruta(yo, meta, r.Ruta, ModoRuta.Libre)) r.Ruta.Clear(); } while (r.IRuta < r.Ruta.Count && V2.Dist2(yo, r.Ruta[r.IRuta]) < 0.8f) r.IRuta++; if (r.IRuta < r.Ruta.Count) paso = r.Ruta[r.IRuta]; else if (r.Ruta.Count == 0 && r.Hace == "pasea") return true; }
            S.MoverNpc(n, (paso - yo).Normal, vel); r.TAtasco += dt; if (r.TAtasco < 2f) return false; r.TAtasco = 0f; bool pegado = V2.Dist(r.Antes, yo) < 0.4f; r.Antes = yo; if (pegado) r.TRuta = 0f; return pegado && r.Hace == "pasea";
        }

        // ---------- la rociada ----------
        static bool EnCono(V2 de, float rumbo, V2 p, float largo, float semi) { V2 d = p - de; float l = d.Largo; return l < largo && (l < 0.4f || Math.Abs(Mate.DifAngulo(rumbo, Mate.Rumbo(d))) < semi); }
        void Rociar(Regador r, float largo)
        {
            Npc n = r.N; V2 yo = n.Mov.Pos.XZ, f = Mate.Dir(n.Mov.Rumbo); if (r.Mojadas > 0) { r.Mojadas--; largo += 1.5f; }
            S.Sonido("regadera", n.Pos, 0.7f, 22f); S.Emitir(new Evento { Tipo = TipoEvento.Efecto, Txt = "riega", A = n.Id, N = largo, Pos = n.Pos + f.Con(1.4f), Para = -1, Radio = 60f });
            // el paraguas abierto del que está al frente corta todo lo que hay detrás
            float tope = largo; foreach (Monito m in S.Monitos) if (m.EnPie && ConParaguas(m) && EnCono(yo, n.Mov.Rumbo, m.Mov.Pos.XZ, largo, RiegaSemi)) { tope = Math.Min(tope, Math.Max(0.3f, V2.Dist(yo, m.Mov.Pos.XZ) - 0.5f)); if (S.Azar.Prob(0.4f)) S.Decir(n, "¿Y ese paraguas? Si está despejado"); }
            Charco(yo + f * Math.Min(tope * 0.55f, 1.6f), 0.55f + tope * 0.22f, n.Id); if (tope > 3f) Charco(yo + f * (tope * 0.85f), 0.9f, n.Id);
            for (int i = S.Monitos.Count - 1; i >= 0; i--)
            {
                if (i >= S.Monitos.Count) continue; Monito m = S.Monitos[i]; if (m.Fantasma || Math.Abs(m.Mov.Pos.Y - n.Mov.Pos.Y) > 1.6f || !EnCono(yo, n.Mov.Rumbo, m.Mov.Pos.XZ, tope, RiegaSemi)) continue;
                if (AyudaOla2.Raja(m)) { if (m.CargadoPor == 0 && S.Espabilar(m, null, "regador", RiegaVida)) { m.Poner("mojado", 10f); S.Decir(m, "¿Está lloviendo?"); } continue; } if (!AyudaOla2.Afuera(m) || ConParaguas(m)) continue;
                if (!m.Tiene("mojado")) { m.Curadera = Math.Max(Math.Min(m.Curadera, Reglas.CuraderaPiso), m.Curadera - 3f); if (m.Jugador < 0 && S.Azar.Prob(0.5f)) S.Decir(m, "¿Está lloviendo o soy yo?"); } m.Poner("mojado", 10f); m.Poner("resbala", 1f);
            }
            foreach (Npc e in S.Npcs) if (e.Hostil && !e.Borrar && e.Mov.Estado == Estado.DePie && e.Ficha.Clase != "jefa" && EnCono(yo, n.Mov.Rumbo, e.Mov.Pos.XZ, tope, RiegaSemi) && e.Mov.Vel.XZ.Largo > 2f) { S.Flop(e, (e.Mov.Vel.XZ * 0.6f).Con(2.5f), 1.3f); S.Sonido("tropiezo", e.Pos); }
        }
        void Charco(V2 p, float radio, int de)
        {
            V3 q = p.Con(S.Mundo.Suelo(p.X, p.Z, 40f)); Objeto c = null; Npc n = S.Buscar(de) as Npc; if (n != null) q.Y = S.Mundo.Suelo(p.X, p.Z, n.Mov.Pos.Y + 0.3f) + 0.03f; for (int i = 0; i < charcos.Count; i++) if (V3.Dist(charcos[i].Pos, q) < 0.9f) c = charcos[i];
            if (c == null && charcos.Count >= CharcosMax) { c = charcos[0]; charcos.RemoveAt(0); charcos.Add(c); c.Pos = q; } if (c == null) { c = S.CrearObjeto(TipoObjeto.Charco, q, RiegaDura, de, "regador"); charcos.Add(c); } c.Queda = RiegaDura; c.Radio = Math.Max(c.Radio, Math.Min(1.7f, radio));
        }
        /// <summary>Pasar apurado por lo mojado es irse al suelo; caminando no pasa nada. Las enemigas también caen.</summary>
        void Resbalar(float dt)
        {
            for (int i = 0; i < charcos.Count; i++)
            {
                Objeto c = charcos[i]; if (c.Borrar) continue;
                foreach (Monito m in S.Monitos) { if (m.Mov.Estado != Estado.DePie || m.Fantasma || m.Tiene("escudo") || m.Tiene("no_resbala") || V3.Dist(m.Mov.Pos, c.Pos) > c.Radio) continue; m.Poner("resbala", 0.35f); float v = m.Mov.Vel.XZ.Largo; if (v < (m.Ent.Tiene(Boton.Correr) ? RiegaCorre : 4.8f) || !S.Azar.Prob(5f * dt)) continue; S.Flop(m, (m.Mov.Vel.XZ * 0.5f).Con(2.3f), 1.2f); S.Sonido("tropiezo", m.Pos); S.Toast(m, "Resbalaste al frente del Regador", 2); Celebrar(); }
                foreach (Npc e in S.Npcs) if (e.Hostil && !e.Borrar && e.Mov.Estado == Estado.DePie && !(e.Mente is Regador) && V3.Dist(e.Mov.Pos, c.Pos) < c.Radio && e.Mov.Vel.XZ.Largo > 2.5f && S.Azar.Prob(4f * dt)) { S.Flop(e, (e.Mov.Vel.XZ * 0.5f).Con(2.3f), e.Ficha.Clase == "jefa" ? 0.9f : 1.5f); S.Sonido("tropiezo", e.Pos); }
            }
        }
        void Celebrar() { foreach (Regador r in regadores) if (r.TFrase <= 0.8f && S.Azar.Prob(0.6f)) { r.TFrase = 3f; S.Decir(r.N, S.Azar.Prob(0.5f) ? "¡Cuidado, perro, que está mojado!" : "Tranquilo, se seca solo"); } }
        /// <summary>Le contestaron: se emociona, grita y llega más lejos.</summary>
        void Hablo(Monito m)
        {
            foreach (Regador r in regadores) if (r.Hace == "habla" && r.TEmocion <= 0f && (r.A == m.Id || V3.Dist(m.Pos, r.N.Pos) < 4f)) { r.TEmocion = 4f; r.Emocionado = true; r.TRocia = Math.Min(r.TRocia, 0.35f); r.TFrase = 2.5f; S.DecirUna(r.N, r.N.Ficha.FrasesAtaque); S.Sonido("grito", r.N.Pos, 0.6f, 25f); }
        }
        /// <summary>Un chorro de agua lo inspira; pasarle la diapositiva lo calla.</summary>
        internal void Mojar(Npc n) { Regador r = n.Mente as Regador; if (r != null) { r.Mojadas += 1; S.Decir(n, "¡Eso es compañerismo!"); } }
        internal bool Callar(Npc n) { Regador r = n.Mente as Regador; if (r == null || r.Hace == "pasea") return false; Monito v = S.Buscar(r.A) as Monito; if (v != null && r.Hace == "habla") Despedirse(r, v); else Fin(r); return true; }
    }
}
