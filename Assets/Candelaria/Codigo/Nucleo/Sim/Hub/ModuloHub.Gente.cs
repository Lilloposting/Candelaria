using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Quién anda en la disco: bartender, DJ, guardia, las minas que conversan, el Wajeado en su charco, el Regador que riega al hablar y los amigos de la máquina.</summary>
    public sealed partial class ModuloHub
    {
        const float Corre = 4.2f, DuraCharco = 12f, CharcoRegador = 0.85f, HablaRegador = 10f; const int MaxCharcos = 10;

        /// <summary>Un camino adentro de la disco, en metros locales.</summary>
        sealed class Camino { public readonly List<V2> P = new List<V2>(); public int I; public V2 Meta, Antes; public float T, Pegado; public bool Hay; }
        /// <summary>Un amigo de la máquina haciendo la previa.</summary>
        sealed class Cabeza { public readonly Camino C = new Camino(); public V2 Meta; public float T; public int Que; public bool Ahi; }
        sealed class Mina { public Npc N; public MinaHub D; public float T; }

        Npc bartender, dj, guardia, wajeado, regador; readonly List<Mina> minas = new List<Mina>(); readonly Camino caminoRegador = new Camino(); readonly Dictionary<int, float> regados = new Dictionary<int, float>();
        Objeto charco, zapato; bool entregado, viene; float tWajeado, tOtra, tCharco, tRegador, tRocia; int oyente; V2 metaRegador;
        /// <summary>true si alguien ya le devolvió el zapato esta noche.</summary>
        public bool ZapatoEntregado { get { return entregado; } }

        void PonerGente()
        {
            bartender = Crear("bartender", MedidasHub.Bartender, Mate.PI * 0.5f); dj = Crear("dj", MedidasHub.Dj, Mate.PI); guardia = Crear("guardia_candelaria", MedidasHub.Guardia, 0f); regador = Crear("el_regador", MedidasHub.Regador, 0f); if (dj != null) dj.Mov.Estado = Estado.Bailando;
            List<MinaHub> l = new List<MinaHub>(TextosHub.Minas); S.Azar.Barajar(l); minas.Clear();
            for (int i = 0; i < l.Count && minas.Count < MedidasHub.Minas.Length; i++) { Npc n = Crear(l[i].Ficha, MedidasHub.Minas[minas.Count], MedidasHub.MinasRumbo[minas.Count]); if (n == null) continue; Mina x = new Mina { N = n, D = l[i], T = S.Azar.Entre(3f, 12f) }; minas.Add(x); PonerMina(x); }
            entregado = viene = false; tWajeado = 8f; tOtra = tCharco = tRegador = tRocia = 0f; oyente = 0; regados.Clear(); metaRegador = MedidasHub.Regador.XZ; charco = zapato = null;
            wajeado = Crear("el_wajeado", MedidasHub.Wajeado, Mate.PI * 0.75f); if (wajeado == null) return; wajeado.Mov.Estado = Estado.Durmiendo; wajeado.Marcar(Marca.Mojado, true);
            charco = S.CrearObjeto(TipoObjeto.Vomito, M(MedidasHub.Wajeado + new V3(0, 0.03f, 0)), -1f, wajeado.Id); charco.Radio = MedidasHub.CharcoWajeado; TirarZapato();
            Interactuable w = S.Interactua("wajeado", wajeado.Pos, 2.1f, 0f, m => { Puesto p = Mio(m); return p == null || !Suelto(m) ? null : m.TieneItem("zapato") ? "Devolverle su zapato" : "Preguntarle si está bien"; }, HablarWajeado); w.Sigue = wajeado.Id;
        }
        void SacarGente() { bartender = dj = guardia = wajeado = regador = null; charco = zapato = null; minas.Clear(); }
        Npc Crear(string id, V3 local, float rumbo) { Npc n = S.CrearNpc(id, centro, rumbo); if (n == null) return null; n.Poner(M(local)); n.Mov.Rumbo = n.Rumbo = rumbo; n.Casa = n.Mov.Pos.XZ; n.Hostil = false; n.Mente = this; return n; }
        void DiceNpc(Npc n, IList<string> frases, float prob) { if (n == null || !S.Azar.Prob(prob) || prob < 1f && n.TFrase > 0f) return; n.TFrase = 3f; S.DecirUna(n, frases ?? n.Ficha.Frases, 14f); }

        void TickGente(float dt)
        {
            foreach (Npc n in S.Npcs) if (n.TFrase > 0f) n.TFrase -= dt; foreach (Monito m in S.Monitos) m.Marcar(Marca.Mojado, m.Tiene("mojado"));
            foreach (Mina x in minas) TickMina(x, dt); if (wajeado != null) TickWajeado(dt); if (regador != null) TickRegador(dt);
        }

        // ---------- minas ----------
        void PonerMina(Mina x)
        {
            string id = x.D.Ficha, txt = "Hablarle a " + x.N.Ficha.Nombre; Interactuable i = S.Interactua("mina", x.N.Pos, 2f, 0f, m => { Puesto p = Mio(m); return p == null || p.C != null || !Suelto(m) || p.Minas.Contains(id) ? null : txt; }, m => { Puesto p = Mio(m); if (p == null) return; p.Minas.Add(id); Conversar(p, m, x, 0, 0, -1); }); i.Sigue = x.N.Id; i.LugarId = id;
        }
        void TickMina(Mina x, float dt)
        {
            x.T -= dt; if (x.T > 0f) return; x.T = S.Azar.Entre(8f, 20f); foreach (Puesto p in puestos) if (p != null && p.C != null && p.C.Npc == x.N.Id) return;          // está conversando
            x.N.Mov.Estado = x.N.Mov.Estado == Estado.Bailando ? Estado.DePie : Estado.Bailando; x.N.Mov.T = 0f; if (S.MonitoCerca(x.N.Pos, 5f, m => m.Jugador >= 0) != null) DiceNpc(x.N, null, 0.6f);
        }
        /// <summary>Dos preguntas, tres respuestas cada una. Con labia se perdona más; muy curado, una respuesta sale en idioma piscola.</summary>
        void Conversar(Puesto p, Monito m, Mina x, int vuelta, int puntos, int usada)
        {
            if (x.N.Mov.Estado == Estado.Bailando) { x.N.Mov.Estado = Estado.DePie; x.N.Mov.T = 0f; } V2 d = m.Mov.Pos.XZ - x.N.Mov.Pos.XZ; if (d.Largo2 > 0.01f) x.N.Mov.Rumbo = x.N.Rumbo = Mate.Rumbo(d);
            int k = S.Azar.Entre(0, x.D.Preguntas.Length); if (k == usada) k = (k + 1) % x.D.Preguntas.Length; PreguntaHub q = x.D.Preguntas[k]; int[] o = { 0, 1, 2 }; S.Azar.Barajar(o); string[] r = { q.R[o[0]], q.R[o[1]], q.R[o[2]] }; int[] v = { q.P[o[0]], q.P[o[1]], q.P[o[2]] };
            if (m.Curadera > 75f) for (int i = 0; i < 3; i++) if (v[i] == 0) { r[i] = S.Azar.Uno(TextosHub.Ebrio); v[i] = -1; }
            S.Decir(x.N, q.Frase, 10f); Abrir(p, x.N.Id, x.N.Ficha.Nombre, q.Frase, r, 15f, e =>
            {
                if (p.M != m || S.Buscar(x.N.Id) != x.N) return; int n = puntos + (e < 0 ? -1 : v[e]); if (e >= 0) S.Decir(m, r[e], 12f);
                bool lejos = V3.Dist(m.Mov.Pos, x.N.Mov.Pos) > 4.5f; if (vuelta < 1 && !lejos && e >= 0) { Conversar(p, m, x, vuelta + 1, n, k); return; }
                int pide = m.Ficha.Labia <= 2 ? 2 : m.Ficha.Labia >= 5 ? 0 : 1; if (lejos || e < 0 || n < pide) { S.Decir(x.N, x.D.Mal, 12f); S.Toast(m, "Te dejó hablando solo", 2); x.N.Mov.Rumbo = x.N.Rumbo = Mate.Angulo(x.N.Mov.Rumbo + Mate.PI); return; }
                p.Contactos.Add(x.D.Ficha); S.Decir(x.N, x.D.Bien, 12f); S.Visual("corazones", x.N.Pos + new V3(0, 1.9f, 0), 1.5f, x.N.Id); S.Sonido("mensaje", m.Pos, 0.8f, 10f); Hub(p.Slot, "contacto|" + x.D.Ficha + "|" + x.N.Ficha.Nombre + "|" + x.D.Usuario); S.Toast(m, x.N.Ficha.Nombre + " te dio su Instagram", 1);
            });
        }

        // ---------- el Wajeado ----------
        void TirarZapato()
        {
            V3 z = S.Azar.Uno(MedidasHub.Zapatos); zapato = S.CrearObjeto(TipoObjeto.Item, M(z + new V3(0, 0.05f, 0)), -1f, 0, "zapato"); Objeto o = zapato;
            Interactuable i = S.Interactua("zapato", o.Pos, 1.5f, 0f, m => Mio(m) != null && Suelto(m) ? "Recoger un zapato" : null, m => { if (!S.Recoger(m, o)) return; S.Toast(m, "Un zapato solo, medio húmedo. Alguien lo debe echar de menos", 0); }); i.Sigue = o.Id;
        }
        void HablarWajeado(Monito m)
        {
            if (!S.Quitar(m, "zapato")) { DiceNpc(wajeado, S.Azar.Prob(0.5f) ? TextosHub.Consejos : null, 1f); return; }
            entregado = true; S.Decir(wajeado, "¿Ese zapato es mío? Quédate con lo que tenga adentro", 14f); S.Visual("corazones", wajeado.Pos + new V3(0, 0.8f, 0), 1.5f, wajeado.Id); S.DarPlata(m, 2); S.Toast(-1, m.Ficha.Nombre + " sale de Candelaria con 2 lucas. Lujo", 1);
        }
        void TickWajeado(float dt)
        {
            tWajeado -= dt; if (tWajeado <= 0f) { tWajeado = S.Azar.Entre(20f, 40f); DiceNpc(wajeado, null, 1f); }
            if (!entregado && (zapato == null || zapato.Borrar)) { bool alguien = false; foreach (Monito m in S.Monitos) if (m.TieneItem("zapato")) alguien = true; if (!alguien) TirarZapato(); }
            if (tCharco > 0f) { tCharco -= dt; if (tCharco <= 0f) { if (viene) { viene = false; tCharco = 6f; charco.Radio = MedidasHub.CharcoWajeadoOtra; charco.Extra = 1; S.Sonido("vomito", wajeado.Pos, 1f, 25f); S.Visual("salpicon", wajeado.Pos + new V3(0, 0.3f, 0), 1.5f, wajeado.Id); } else { charco.Radio = MedidasHub.CharcoWajeado; charco.Extra = 0; tOtra = -15f; } } return; }
            int n = 0; foreach (Monito m in S.Monitos) if (m.Mov.Estado == Estado.Bailando && V3.Dist(m.Mov.Pos, wajeado.Mov.Pos) < 3f) n++; tOtra = tOtra < 0f ? Math.Min(0f, tOtra + dt) : n >= 2 ? tOtra + dt : 0f;
            if (tOtra >= 8f) { tOtra = 0f; viene = true; tCharco = 2f; S.Decir(wajeado, "Aléjense, viene otra", 14f); }
        }

        // ---------- el Regador ----------
        /// <summary>Pasea, ve a alguien, se le pone al frente y habla. Lo que queda delante de él, queda mojado.</summary>
        void TickRegador(float dt)
        {
            Npc n = regador; if (n.Mov.Estado == Estado.Flop) { S.MoverNpc(n, new V2(0, 0), 1f); return; } V2 yo = L(n.Mov.Pos).XZ; Monito a = S.Buscar(oyente) as Monito;
            if (a == null || !a.EnPie)
            {
                oyente = 0; tRegador -= dt; Monito cerca = tRegador <= 0f ? S.MonitoCerca(n.Mov.Pos, 14f, m => { float t; return m.Mini == "" && (!regados.TryGetValue(m.Id, out t) || S.Tiempo > t) && S.Mundo.Ve(n.Mov.Pos + new V3(0, 1.5f, 0), m.Mov.Pos + new V3(0, 1.5f, 0)); }) : null;
                if (cerca != null) { oyente = cerca.Id; tRegador = HablaRegador + 6f; tRocia = 0f; S.DecirUna(n, n.Ficha.Frases, 14f); return; } if (tRegador <= 0f) tRegador = 0.3f;
                bool ya; V2 d = Hacia(yo, metaRegador, caminoRegador, dt, out ya); if (ya) metaRegador = RutaHub.Cercano(new V2(S.Azar.Entre(-9f, 12f), S.Azar.Entre(-5.5f, 7.5f))); S.MoverNpc(n, d, 1.6f); return;
            }
            tRegador -= dt; float dist = V3.Dist(a.Mov.Pos, n.Mov.Pos); if (tRegador <= 0f || dist > 9f && tRegador < HablaRegador) { regados[a.Id] = S.Tiempo + 60f; oyente = 0; tRegador = 6f; S.DecirUna(n, n.Ficha.FrasesDerrota, 14f); S.Sonido("tomar", n.Mov.Pos, 0.6f, 12f); return; }
            V2 hacia = a.Mov.Pos.XZ - n.Mov.Pos.XZ; if (dist > 1.9f) { bool ya; V2 d = Hacia(yo, L(a.Mov.Pos).XZ, caminoRegador, dt, out ya); S.MoverNpc(n, d, dist > 4f ? 4.2f : 2.4f); if (dist > 2.6f) return; } else S.MoverNpc(n, new V2(0, 0), 1f);
            if (hacia.Largo2 > 0.01f) n.Mov.Rumbo = n.Rumbo = Mate.GirarHacia(n.Mov.Rumbo, Mate.Rumbo(hacia), 6f * dt); tRocia -= dt; if (tRocia > 0f) return; tRocia = 1.2f; Rociar(1.35f, a); if (n.TFrase <= 0f) DiceNpc(n, null, 1f);
        }
        void Rociar(float lejos, Monito a)
        {
            Npc n = regador; V2 f = Mate.Dir(n.Mov.Rumbo); V2 p = L(n.Mov.Pos).XZ + f * lejos + f.Derecha * S.Azar.Entre(-0.45f, 0.45f); S.Visual("salpicon", n.Mov.Pos + new V3(f.X * 0.5f, 1.45f, f.Z * 0.5f), 0.6f, n.Id); if (a != null && V3.Dist(a.Mov.Pos, n.Mov.Pos) < 3f) a.Poner("mojado", 10f);
            if (!RutaHub.Cabe(p, 0.1f)) return; V3 q = M(p.Con(RutaHub.Piso(p) + 0.03f)); int c = 0; Objeto viejo = null; foreach (Objeto o in S.Objetos) if (o.Item == "regador" && !o.Borrar) { c++; if (viejo == null || o.Queda < viejo.Queda) viejo = o; if (V3.Dist(o.Pos, q) < 0.5f) { o.Queda = DuraCharco; return; } }
            if (c >= MaxCharcos) viejo.Borrar = true; S.CrearObjeto(TipoObjeto.Charco, q, DuraCharco, n.Id, "regador").Radio = CharcoRegador;
        }
        /// <summary>Le contestaron: se emociona y llega más lejos.</summary>
        void Contestaron(Monito m) { if (regador == null || oyente == 0 || m.Id != oyente || V3.Dist(m.Mov.Pos, regador.Mov.Pos) > 5f) return; DiceNpc(regador, TextosHub.Reta, 1f); S.Sonido("grito", regador.Mov.Pos, 0.7f, 20f); Rociar(1.35f, m); Rociar(2.4f, m); Rociar(3.5f, m); tRocia = 1.2f; }

        // ---------- resbalarse ----------
        /// <summary>Corriendo sobre un charco te vas de poto. En lo que deja el Regador, a veces basta con caminar.</summary>
        void Resbalones(float dt)
        {
            foreach (Objeto o in S.Objetos)
            {
                if (o.Borrar || o.Tipo != TipoObjeto.Vomito && o.Tipo != TipoObjeto.Charco) continue;
                foreach (Monito m in S.Monitos)
                {
                    if (m.Mov.Estado != Estado.DePie || !m.Mov.EnSuelo || m.Tiene("ya_resbalo") || V2.Dist2(m.Mov.Pos.XZ, o.Pos.XZ) > o.Radio * o.Radio || Math.Abs(m.Mov.Pos.Y - o.Pos.Y) > 0.5f) continue; float v = m.Mov.Vel.XZ.Largo;
                    if (v < Corre && !(o.Item == "regador" && v > 0.8f && S.Azar.Prob(1.1f * dt))) continue;
                    m.Poner("ya_resbalo", 3f); V2 d = m.Mov.Vel.XZ.Normal; if (m.Mini != "") continue; S.Flop(m, (d * Math.Max(3f, v)).Con(2.4f), 1.2f, 0f); S.Sonido("tropiezo", m.Mov.Pos); S.Visual("salpicon", m.Mov.Pos, 0.8f, m.Id);
                    if (wajeado != null && o.Dueno == wajeado.Id) DiceNpc(wajeado, wajeado.Ficha.FrasesAtaque, 1f); else if (regador != null && o.Dueno == regador.Id) DiceNpc(regador, null, 0.5f);
                }
            }
        }

        // ---------- caminar adentro ----------
        /// <summary>Dirección para ir de un punto a otro sin chocar con los muebles. Si se queda pegado, busca de nuevo.</summary>
        V2 Hacia(V2 de, V2 meta, Camino c, float dt, out bool llego)
        {
            llego = V2.Dist(de, meta) < 0.55f; if (llego) { c.Hay = false; return new V2(0, 0); } c.T -= dt; c.Pegado = V2.Dist(de, c.Antes) > 0.25f ? 0f : c.Pegado + dt; if (c.Pegado == 0f) c.Antes = de; if (c.Pegado > 4f) { c.Pegado = 0f; llego = true; c.Hay = false; return new V2(0, 0); }
            if (!c.Hay || c.T <= 0f && V2.Dist(meta, c.Meta) > 0.8f) { c.Meta = meta; c.T = 0.5f; c.I = 0; c.Hay = RutaHub.Buscar(de, meta, c.P); if (!c.Hay) { llego = true; return new V2(0, 0); } }
            while (c.I < c.P.Count && V2.Dist(de, c.P[c.I]) < 0.4f) c.I++; if (c.I >= c.P.Count) { c.Hay = false; llego = V2.Dist(de, c.Meta) < 0.8f; return new V2(0, 0); } return (c.P[c.I] - de).Normal;
        }

        // ---------- amigos de la máquina ----------
        void TickBots(float dt)
        {
            for (int i = 0; i < puestos.Length; i++)
            {
                Puesto p = De(i); if (p == null || !p.A.EsBot) continue; if (!p.Cayo) { p.Cayo = true; Encarnar(p, M(MedidasHub.Aparecer[i]), MedidasHub.RumboAparecer); p.B = new Cabeza(); }
                Monito m = p.M; Cabeza b = p.B; m.EntAntes = m.Ent; Entrada e = new Entrada { Seq = (ushort)S.Tick, Rumbo = m.Mov.Rumbo }; m.Ent = e; if (m.Mov.Estado != Estado.DePie && m.Mov.Estado != Estado.Bailando) continue; b.T -= dt;
                if (b.Que == 0 || b.T <= 0f)
                {   // qué hacer ahora
                    if (m.Mov.Estado == Estado.Bailando) { m.Mov.Estado = Estado.DePie; m.Mov.T = 0f; } b.Ahi = false; b.T = 30f; b.C.Hay = false; float r = S.Azar.F(); b.Que = r < 0.35f && m.Curadera < 66f ? 1 : r < 0.75f ? 2 : 3;
                    b.Meta = RutaHub.Cercano(b.Que == 1 ? MedidasHub.Puntos[MedidasHub.Punto(S.Azar.Prob(0.6f) ? "chela" : "piscola")].Pos.XZ : b.Que == 2 ? new V2(S.Azar.Entre(MedidasHub.PistaX0, MedidasHub.PistaX1), S.Azar.Entre(MedidasHub.PistaZ0, MedidasHub.PistaZ1)) : new V2(S.Azar.Entre(-8f, 12f), S.Azar.Entre(-5f, 7f)));
                }
                if (b.Ahi) continue; bool ya; e.Mover = Hacia(L(m.Mov.Pos).XZ, b.Meta, b.C, dt, out ya); m.Ent = e; if (!ya) continue; b.Ahi = true;
                if (b.Que == 1) { b.T = 4f; if (barraCerrada <= 0f) S.Tomar(m, S.Azar.Prob(0.6f) ? Chela : Piscola, "chela"); } else if (b.Que == 2) { b.T = S.Azar.Entre(9f, 20f); Bailar(m, S.Azar.Entre(0, 6)); } else { b.T = S.Azar.Entre(4f, 9f); S.DecirUna(m, m.Ficha.Frases, 14f); }
            }
        }
    }
}
