using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>Rutas a pie y en auto: A* por la red de calles, carriles por la vereda (o por la pista derecha) y estirado del camino. Los tramos raros los resuelve la grilla fina.</summary>
    internal sealed class Rutas
    {
        struct Arista { public int A, B, Puente; public V2 P, U; public float L, Costo, Medio, Vereda, TPuente; public bool Rodada; /* tramo dentro de un sector solo para autos */ public SectorMapa Sector; public float S0, S1; public bool LlegaA, LlegaB; /* a cada punta se llega sin pasar por un sector */ }
        /// <summary>Un punto pegado a una calle: metros desde la punta A.</summary>
        struct Enganche { public int Ar; public float T; }

        readonly MapaDatos d; readonly Navegacion nav; readonly Arista[] ar; readonly V2[] nodo; readonly int[] inicio, vecinas; readonly bool[] cortado;
        // memoria de trabajo: se reusa en cada llamada
        readonly float[] g; readonly int[] viene, sello; int turno; readonly Monton cola = new Monton(256);
        readonly List<int> tramos = new List<int>(64); readonly List<V2> eje = new List<V2>(64), pts = new List<V2>(96), celdas = new List<V2>(256), colaIda = new List<V2>(64), colaVuelta = new List<V2>(64);
        readonly Dictionary<int, V2[]> rabos = new Dictionary<int, V2[]>();

        public Rutas(MapaDatos d, Navegacion nav, bool[] cortado)
        {
            this.d = d; this.nav = nav; this.cortado = cortado; nodo = d.Nodos.ToArray(); List<Arista> l = new List<Arista>();
            foreach (int[] e in d.Aristas)
            {
                CalleMapa c = d.Calles[e[2]]; V2 v = nodo[e[1]] - nodo[e[0]]; float largo = v.Largo; if (largo < 0.01f) continue;
                Arista a = new Arista { A = e[0], B = e[1], P = nodo[e[0]], U = v.Normal, L = largo, Costo = largo * (c.Tipo == TipoCalle.Sendero ? 1.25f : 1f), Medio = c.Medio, Vereda = c.Vereda, Rodada = c.Rodada, Puente = -1 };
                for (int i = 0; i < cortado.Length; i++) if (d.Puentes[i].CalleId == c.Id) { float t; if (Mate.DistSegmento(d.Puentes[i].Pos, a.P, nodo[a.B], out t) < 1.5f) { a.Puente = i; a.TPuente = t * largo; } }
                foreach (SectorMapa s in d.Sectores) { float t0, t1; if (MapaDatos.Cruza(s, a.P, v, out t0, out t1)) { a.Sector = s; a.S0 = t0 * largo - 0.6f; a.S1 = t1 * largo + 0.6f; } }
                l.Add(a);
            }
            ar = l.ToArray(); inicio = new int[nodo.Length + 1]; foreach (Arista a in ar) { inicio[a.A + 1]++; inicio[a.B + 1]++; }
            for (int i = 1; i < inicio.Length; i++) inicio[i] += inicio[i - 1]; vecinas = new int[ar.Length * 2]; int[] va = (int[])inicio.Clone();
            for (int i = 0; i < ar.Length; i++) { vecinas[va[ar[i].A]++] = i; vecinas[va[ar[i].B]++] = i; }
            g = new float[nodo.Length]; viene = new int[nodo.Length]; sello = new int[nodo.Length]; Alcanzar();
        }
        /// <summary>Marca los pedazos de calle que quedaron detras de una casa lejos: ahi no conviene engancharse.</summary>
        void Alcanzar()
        {
            bool[] si = new bool[nodo.Length]; Lugar c = d.Lugares.Find(x => x.Id == "candelaria"); V2 ini = c != null ? c.Acceso : new V2(0, 0); int n0 = 0; for (int i = 1; i < nodo.Length; i++) if (V2.Dist2(nodo[i], ini) < V2.Dist2(nodo[n0], ini)) n0 = i;
            List<int> pila = new List<int> { n0 }; if (nodo.Length > 0) si[n0] = true; while (pila.Count > 0 && nodo.Length > 0)
            { int n = pila[pila.Count - 1]; pila.RemoveAt(pila.Count - 1); for (int k = inicio[n]; k < inicio[n + 1]; k++) { Arista a = ar[vecinas[k]]; int o = a.A == n ? a.B : a.A; if (a.Sector == null && !si[o]) { si[o] = true; pila.Add(o); } } }
            for (int i = 0; i < ar.Length; i++) { ar[i].LlegaA = si[ar[i].A]; ar[i].LlegaB = si[ar[i].B]; }
        }
        /// <summary>Esos pedazos dejan de contar como calle en la grilla: el que ande por ahi sale por los patios.</summary>
        public void BorrarCiegas()
        {
            List<V2> l = new List<V2> { new V2(0, 0), new V2(0, 0) }; if (d.Sectores.Count == 0) return;
            foreach (Arista a in ar) for (int k = 0; k < 2; k++)
                {
                    if (k == 0 ? a.LlegaA : a.LlegaB) continue; float t0 = k == 0 || a.Sector == null ? 0f : a.S1, t1 = k == 1 || a.Sector == null ? a.L : a.S0; if (t1 <= t0) continue;
                    l[0] = a.P + a.U * t0; l[1] = a.P + a.U * t1; nav.Linea(l, a.Medio + a.Vereda + 0.3f, 7 << 4, Navegacion.Patio << 4);
                }
        }
        /// <summary>Llamar cuando se abre una reja o se corta un puente.</summary>
        public void Olvidar() { rabos.Clear(); }

        // ---------- red ----------
        bool Corta(in Arista a, float t0, float t1, bool autos) { return a.Puente >= 0 && cortado[a.Puente] && a.TPuente > t0 != a.TPuente > t1 || !autos && Vedada(a) && Math.Max(t0, t1) > a.S0 && Math.Min(t0, t1) < a.S1; }
        bool Vedada(in Arista a) { return a.Sector != null && a.Sector != nav.Abierto; }
        V2 En(Enganche e) { return ar[e.Ar].P + ar[e.Ar].U * e.T; }
        Enganche Pegar(V2 p, bool autos)
        {
            Enganche r = new Enganche { Ar = -1 }; float m = 1e9f, tope = 1e18f;
            for (int i = 0; i < ar.Length; i++)
            {
                ref Arista a = ref ar[i]; float px = p.X - a.P.X, pz = p.Z - a.P.Z, t = px * a.U.X + pz * a.U.Z; if (!autos && nav.Abierto == null && d.Sectores.Count > 0) { if (a.Sector == null) { if (!a.LlegaA) continue; } else { bool porA = a.LlegaA && a.S0 > 0f, porB = a.LlegaB && a.S1 < a.L; if (!porA && !porB) continue; if (porA && (t < a.S0 || !porB || t - a.S0 < a.S1 - t)) t = Math.Min(t, a.S0); else t = Math.Max(t, a.S1); } } t = t < 0f ? 0f : t > a.L ? a.L : t; px -= a.U.X * t; pz -= a.U.Z * t; float q = px * px + pz * pz;
                if (q > tope || autos && !a.Rodada) continue; q = (float)Math.Sqrt(q) - (autos ? 0f : a.Medio + a.Vereda); if (q < m) { m = q; r.Ar = i; r.T = t; tope = (m + 10f) * (m + 10f); }     // 10 m: la avenida más ancha
            }
            return r;
        }
        /// <summary>A* de un enganche a otro. Deja en tramos las aristas y en eje los puntos por el medio de la calle, con ambos extremos.</summary>
        bool Red(Enganche de, Enganche a, bool autos)
        {
            tramos.Clear(); eje.Clear(); turno++; cola.Limpiar(); V2 fin = En(a); float mejor = 1e9f; int llega = -2;
            ref Arista x = ref ar[de.Ar]; ref Arista y = ref ar[a.Ar];
            if (de.Ar == a.Ar && !Corta(x, de.T, a.T, autos)) { mejor = Math.Abs(de.T - a.T); llega = -1; }
            if (!Corta(x, 0f, de.T, autos)) Abrir(x.A, de.T, -1, fin); if (!Corta(x, de.T, x.L, autos)) Abrir(x.B, x.L - de.T, -1, fin);
            bool porA = !Corta(y, 0f, a.T, autos), porB = !Corta(y, a.T, y.L, autos);
            while (cola.Cuenta > 0)
            {
                float f; int n = cola.Sacar(out f); if (f >= mejor) break; if (f > g[n] + V2.Dist(nodo[n], fin) + 1e-3f) continue;
                if (n == y.A && porA && g[n] + a.T < mejor) { mejor = g[n] + a.T; llega = n; } if (n == y.B && porB && g[n] + y.L - a.T < mejor) { mejor = g[n] + y.L - a.T; llega = n; }
                for (int k = inicio[n]; k < inicio[n + 1]; k++)
                {
                    int i = vecinas[k]; ref Arista e = ref ar[i]; if (autos ? !e.Rodada : Vedada(e)) continue; if (e.Puente >= 0 && cortado[e.Puente]) continue; Abrir(e.A == n ? e.B : e.A, g[n] + e.Costo, i, fin);
                }
            }
            if (llega == -2) return false; eje.Add(fin); tramos.Add(a.Ar);
            for (int n = llega; n >= 0;) { eje.Add(nodo[n]); int i = viene[n]; tramos.Add(i < 0 ? de.Ar : i); if (i < 0) break; n = ar[i].A == n ? ar[i].B : ar[i].A; }
            eje.Add(En(de)); eje.Reverse(); tramos.Reverse(); return true;
        }
        void Abrir(int n, float c, int por, V2 fin) { if (sello[n] == turno && g[n] <= c) return; sello[n] = turno; g[n] = c; viene[n] = por; cola.Meter(c + V2.Dist(nodo[n], fin), n); }

        /// <summary>Corre el eje hacia un lado (positivo = derecha de la marcha) y agrega las esquinas a pts. No agrega los extremos.</summary>
        void Carril(float lado, bool autos)
        {
            V2 ua = new V2(0, 0); float da = 0f; bool hay = false;
            for (int i = 0; i + 1 < eje.Count; i++)
            {
                V2 v = eje[i + 1] - eje[i]; if (v.Largo2 < 0.04f) continue; V2 u = v.Normal; ref Arista a = ref ar[tramos[i]]; float w = lado * (autos ? Pista(a) : a.Vereda > 0f ? a.Medio + 0.35f + a.Vereda * 0.5f : 0f);
                if (hay)
                {
                    V2 p = eje[i], na = ua.Derecha, n = u.Derecha; float s = V2.Punto(ua, n);
                    if (Math.Abs(s) < 0.2f) { pts.Add(p + na * da); if (Math.Abs(da - w) > 0.5f) pts.Add(p + n * w); }
                    else pts.Add(p + na * da + ua * Mate.Limitar((w - da * V2.Punto(na, n)) / s, -16f, 16f));
                }
                ua = u; da = w; hay = true;
            }
        }

        // ---------- a pie ----------
        public bool APie(V2 de, V2 a, List<V2> sale, ModoRuta modo)
        {
            sale.Clear(); bool calle = modo == ModoRuta.Calle; int c0 = Buena(de), c1 = Buena(a); if (c0 < 0 || c1 < 0) { sale.Add(a); return false; }
            V2 p0 = de; if (c0 != nav.Celda(de)) { p0 = nav.Centro(c0); if (V2.Dist2(p0, de) > 0.2f) sale.Add(p0); }     // estaba en mala parte: primero sale de ahí
            V2 p1 = c1 == nav.Celda(a) ? a : nav.Centro(c1); float lejos = V2.Dist(p0, p1); if (lejos < 90f && nav.Derecho(p0, p1, calle && lejos > 14f && EnCalle(p0) && EnCalle(p1))) { sale.Add(p1); return true; }
            if (lejos < 45f && nav.Corto(c0, c1, celdas)) { Estirar(p0, p1, sale); return true; }

            bool ok = Rabo(c0, colaIda); ok &= Rabo(c1, colaVuelta); V2 q0 = colaIda.Count > 0 ? colaIda[colaIda.Count - 1] : p0, q1 = colaVuelta.Count > 0 ? colaVuelta[colaVuelta.Count - 1] : p1;
            Enganche e0 = Pegar(q0, false), e1 = Pegar(q1, false); if (!Red(e0, e1, false)) { sale.Add(p1); return false; }
            pts.Clear(); pts.Add(p0); for (int i = 0; i < colaIda.Count; i++) pts.Add(colaIda[i]);
            float s0 = V2.Punto(q0 - eje[0], Hacia(0, 1).Derecha), s1 = V2.Punto(q1 - eje[eje.Count - 1], Hacia(eje.Count - 1, -1).Derecha);
            int antes = pts.Count; Carril((Math.Abs(s0) > 1.5f ? s0 : s1) < 0f ? -1f : 1f, false);
            for (int i = antes; i < pts.Count; i++) if (!nav.Sirve(nav.Celda(pts[i]))) { int c = nav.Cercana(pts[i], 6f); if (c >= 0) pts[i] = nav.Centro(c); }
            if (ok) { for (int i = colaVuelta.Count - 1; i >= 0; i--) pts.Add(colaVuelta[i]); pts.Add(p1); } else pts.Add(q1);
            return Afinar(sale, calle) && ok;
        }
        bool EnCalle(V2 p) { return Navegacion.EsCalle(nav.C[nav.Celda(p)]); }
        /// <summary>Dirección de la marcha en la punta i del eje (paso = hacia adentro).</summary>
        V2 Hacia(int i, int paso) { for (int j = i + paso; j >= 0 && j < eje.Count; j += paso) { V2 v = (eje[j] - eje[i]) * paso; if (v.Largo2 > 0.04f) return v.Normal; } return new V2(0, 1); }
        int Buena(V2 p) { int c = nav.Celda(p); if (nav.Sirve(c)) return c; if (Navegacion.Clase(nav.C[c]) == Navegacion.Canal && (c = nav.Cercana(p, 8f, true)) >= 0) return c; return nav.Cercana(p, 40f); }

        /// <summary>Cómo se llega desde una celda hasta la calle más a mano. Vacío si ya está en la calle; false si está encerrada.</summary>
        bool Rabo(int c, List<V2> sale)
        {
            sale.Clear(); if (Navegacion.EsCalle(nav.C[c]) && nav.Sirve(c)) return true; V2[] r;
            if (!rabos.TryGetValue(c, out r))
            {
                if (nav.Salir(c, celdas)) { V2 p = nav.Centro(c); sale.Add(p); Estirar(p, celdas[celdas.Count - 1], sale); }
                r = sale.ToArray(); if (rabos.Count > 400) rabos.Clear(); rabos[c] = r;
            }
            else sale.AddRange(r);
            return r.Length > 0;
        }
        /// <summary>Saca los puntos que sobran de pts y rodea lo que se cruce. El primero no va en la salida.</summary>
        bool Afinar(List<V2> sale, bool calle)
        {
            bool ok = true; int i = 0;
            while (i < pts.Count - 1)
            {
                int j = Math.Min(pts.Count - 1, i + 5); bool ci = calle && EnCalle(pts[i]);
                for (; j > i + 1; j--) if (V2.Dist2(pts[i], pts[j]) < 8100f && nav.Derecho(pts[i], pts[j], ci && EnCalle(pts[j]))) break;
                if (j == i + 1 && !nav.Derecho(pts[i], pts[j], false))
                {
                    if (V2.Dist2(pts[i], pts[j]) > 200f && pts.Count < 400)                              // largo y tapado: se parte y se intenta de a pedazos
                    { V2 m = (pts[i] + pts[j]) * 0.5f; int c = nav.Celda(m); if (!nav.Sirve(c) && (c = nav.Cercana(m, 7f)) >= 0) m = nav.Centro(c); pts.Insert(j, m); continue; }
                    int a = Buena(pts[i]), b = Buena(pts[j]); if (a >= 0 && b >= 0 && nav.Corto(a, b, celdas)) { Estirar(pts[i], pts[j], sale); i = j; continue; }
                    ok = false;
                }
                sale.Add(pts[j]); i = j;
            }
            return ok;
        }
        /// <summary>Convierte las celdas del último camino corto en pocos puntos rectos, desde p0 (que no se agrega) hasta p1.</summary>
        void Estirar(V2 p0, V2 p1, List<V2> sale)
        {
            int n = celdas.Count; V2 de = p0; int i = 0; if (n == 0) { sale.Add(p1); return; } celdas[n - 1] = p1;
            while (i < n - 1)
            {
                int bueno = i + 1, salto = 2; while (i + salto < n && nav.Derecho(de, celdas[i + salto], false)) { bueno = i + salto; salto *= 2; }
                int alto = Math.Min(n - 1, i + salto); while (alto - bueno > 1) { int m = (alto + bueno) / 2; if (nav.Derecho(de, celdas[m], false)) bueno = m; else alto = m; }
                if (bueno < n - 1 && nav.Derecho(de, p1, false)) bueno = n - 1; de = celdas[bueno]; sale.Add(de); i = bueno;
            }
            if (n == 1) sale.Add(p1);
        }

        // ---------- en auto ----------
        public V2 PuntoAuto(V2 p, out float rumbo) { Enganche e = Pegar(p, true); rumbo = 0f; if (e.Ar < 0) return p; rumbo = Mate.Rumbo(ar[e.Ar].U); return En(e); }
        public bool EnAuto(V2 de, V2 a, List<V2> sale)
        {
            sale.Clear(); Enganche e0 = Pegar(de, true), e1 = Pegar(a, true); if (e0.Ar < 0 || !Red(e0, e1, true)) { sale.Add(a); return false; }
            pts.Clear(); Carril(1f, true); V2 u = Hacia(eje.Count - 1, -1); pts.Add(eje[eje.Count - 1] + u.Derecha * Pista(ar[e1.Ar])); V2 antes = de; int isla = -1;
            for (int i = 0; i < pts.Count; i++) { V2 p = pts[i]; int k = Isla(p); if (k >= 0) { isla = k; if (i < pts.Count - 1) continue; } else if (V2.Dist2(antes, p) < 1f && i < pts.Count - 1) continue; Rotonda(antes, p, isla, sale); isla = -1; sale.Add(p); antes = p; }
            return true;
        }
        /// <summary>Metros desde el eje hasta la pista derecha. En las calles va cerca del medio: al lado hay autos estacionados.</summary>
        static float Pista(in Arista a) { return a.Medio > 5f ? a.Medio * 0.5f : 1.2f; }
        int Isla(V2 p) { for (int i = 0; i < d.Rotondas.Count; i++) if (V2.Dist(p, d.Rotondas[i].Pos) < d.Rotondas[i].Isla + 1.5f) return i; return -1; }
        /// <summary>Si el tramo pisa la isla de una rotonda (o cual ya dice que pasa por esa), la rodea contra el reloj.</summary>
        void Rotonda(V2 a, V2 b, int cual, List<V2> sale)
        {
            for (int k = 0; k < d.Rotondas.Count; k++)
            {
                RotondaMapa r = d.Rotondas[k]; float t, radio = (r.Isla + r.Radio) * 0.5f; if (k != cual && Mate.DistSegmento(r.Pos, a, b, out t) > r.Isla + 1.5f) continue;
                float ra = Mate.Rumbo(a - r.Pos), rb = Mate.Rumbo(b - r.Pos), giro = Mate.Angulo(rb - ra); if (giro > 0f) giro -= Mate.DosPI; int n = (int)(-giro / 0.5f) + 1;
                for (int i = V2.Dist(a, r.Pos) < radio + 2f ? 1 : 0; i < n; i++) sale.Add(r.Pos + Mate.Dir(ra + giro * i / n) * radio);
            }
        }
    }
}
