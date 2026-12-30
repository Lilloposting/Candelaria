using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Envuelve al pueblo y le agrega los locales por dentro, bajo tierra (ver MedidasInteriores). Se decide por la altura: lo que pasa a y > −54 es del pueblo o de otro envoltorio (la disco está en −50).
    /// Se apila con MundoConHub: va afuera de todo, new MundoConInteriores(new MundoConHub(mapa)). Igual en la sala y en cada cliente.
    /// A los locales solo se entra y se sale por la puerta (ModuloParadas): por eso las jefas y la gente del pueblo no llegan nunca.
    /// Caminable, Ruta, PuntoCalle y Tipo no reciben altura y siempre hablan del pueblo; adentro están CaminableEn y RutaEn.
    /// </summary>
    public sealed class MundoConInteriores : IMundo
    {
        public readonly IMundo Base; public readonly List<LocalInterior> Locales = new List<LocalInterior>();
        /// <summary>Locales donde alguien está usando algo en este tick (lo llena ModuloParadas): ahí Caminable, que no recibe altura, contesta con puntos de adentro.</summary>
        public readonly List<LocalInterior> Apurados = new List<LocalInterior>();
        readonly float techo = -1e9f; readonly Dictionary<PlanoInterior, Grilla> grillas = new Dictionary<PlanoInterior, Grilla>();

        public MundoConInteriores(IMundo b)
        {
            Base = b; for (int i = 0; i < b.Lugares.Count; i++) { Lugar l = b.Lugares[i]; PlanoInterior p = MedidasInteriores.PlanoDe(l); if (p != null) Poner(p, l, null, l.Pos, l.Entrada, l.RumboEntrada); }
            // el after cambia de casa cada noche: todas las casas a las que se llega a pie tienen el suyo listo
            for (int i = 0; i < b.Casas.Count; i++) { CasaAmigo c = b.Casas[i]; if (!c.Lejos && !c.Afuera) Poner(MedidasInteriores.After, null, c, c.Pos, AlLado(c), c.RumboReja); }      // se toca y se entra desde la vereda: no hace falta abrir la reja
            foreach (LocalInterior l in Locales) techo = Math.Max(techo, l.Piso + l.Plano.Alto + 0.6f);
        }
        /// <summary>La puerta del after va al lado de la reja y no encima: quien quiera dormir en esa casa tiene que poder abrirla. El lado que quede más libre.</summary>
        V2 AlLado(CasaAmigo c)
        {
            V2 f = Mate.Dir(c.RumboReja), r = c.Reja + f.Derecha * Costado; float peor = 1e9f; for (int k = 1; k >= -1; k -= 2) { V2 q = c.Reja + f.Derecha * (Costado * k), a = Base.Caminable(q + f * 1.1f); float corre = V2.Dist(a, q + f * 1.1f) + (V2.Dist(a, c.Reja) < Costado - 0.6f ? 10f : 0f) + (k < 0 ? 0.3f : 0f); if (corre < peor) { peor = corre; r = q; } } return r;
        }
        /// <summary>Metros entre la reja y la puerta del after.</summary>
        public const float Costado = 3.4f;
        void Poner(PlanoInterior p, Lugar l, CasaAmigo c, V2 centro, V2 entrada, float rumbo)
        {
            LocalInterior n = new LocalInterior { Indice = Locales.Count, Plano = p, Lugar = l, Casa = c, Centro = centro, RumboAfuera = rumbo };
            for (bool pisa = true; pisa;) { pisa = false; foreach (LocalInterior o in Locales) if (o.Piso == n.Piso && Math.Abs(o.Centro.X - centro.X) < o.Plano.MedioX + p.MedioX + 1.5f && Math.Abs(o.Centro.Z - centro.Z) < o.Plano.MedioZ + p.MedioZ + 1.5f) { n.Piso -= MedidasInteriores.BajoPiso; pisa = true; break; } }
            V2 a = entrada + Mate.Dir(rumbo) * 1.1f; n.Afuera = Base.Caminable(a); Locales.Add(n);
        }

        /// <summary>El local en que está ese punto, o null si está en el pueblo.</summary>
        public LocalInterior En(V3 p) { if (p.Y > techo) return null; for (int i = 0; i < Locales.Count; i++) if (Locales[i].Tiene(p)) return Locales[i]; return null; }
        public LocalInterior Local(string idLugar) { for (int i = 0; i < Locales.Count; i++) if (Locales[i].Id == idLugar) return Locales[i]; return null; }

        // ---------- adentro ----------
        static float SueloLocal(PlanoInterior p, float x, float z, float y)
        {
            float r = 0f; CajaInterior[] m = p.Choques; for (int i = 0; i < m.Length; i++) if (m[i].Y1 > r && m[i].Y1 + Reglas.Alto <= p.Alto && m[i].Y1 <= y + Reglas.Escalon + 0.001f && x >= m[i].X0 && x <= m[i].X1 && z >= m[i].Z0 && z <= m[i].Z1) r = m[i].Y1; return r;
        }
        public float Suelo(float x, float z, float y)
        {
            if (y <= techo) { LocalInterior l = En(new V3(x, y, z)); if (l != null) return l.Piso + SueloLocal(l.Plano, x - l.Centro.X, z - l.Centro.Z, y - l.Piso); } return Base.Suelo(x, z, y);
        }
        public V3 Mover(V3 pos, V3 delta, float radio, float alto, out Choque c)
        {
            LocalInterior l = En(pos); if (l == null) return Base.Mover(pos, delta, radio, alto, out c);
            c = new Choque(); PlanoInterior p = l.Plano; V3 q = l.ALocal(pos); float largo = delta.XZ.Largo; int n = Math.Max(1, (int)Math.Ceiling(largo / 0.15f));
            for (int k = 0; k < n; k++) { q.X += delta.X / n; q.Z += delta.Z / n; for (int v = 0; v < 4 && Apartar(p, l.Piso, ref q, radio, alto, ref c); v++) { } }
            float mx = p.MedioX - radio, mz = p.MedioZ - radio, x = Mate.Limitar(q.X, -mx, mx), z = Mate.Limitar(q.Z, -mz, mz);
            if (x != q.X || z != q.Z) { c.Muro = true; c.Trepable = false; c.Tope = l.Piso + p.Alto + 40f; c.Normal = new V2(x - q.X, z - q.Z).Normal; q.X = x; q.Z = z; }
            if (delta.Y > 0f)
            {
                float sube = delta.Y, tope = p.Alto; for (int i = 0; i < p.Choques.Length; i++) { CajaInterior m = p.Choques[i]; if (m.Y0 >= q.Y + alto - 0.01f && m.Y0 < tope && Toca(m, q, radio)) tope = m.Y0; }
                if (q.Y + alto + sube > tope) { sube = Math.Max(0f, tope - alto - q.Y); c.Techo = true; } q.Y += sube;
            }
            else q.Y += delta.Y;
            return l.AMundo(q);
        }
        static bool Toca(in CajaInterior m, V3 q, float r) { float dx = Math.Max(Math.Max(m.X0 - q.X, 0f), q.X - m.X1), dz = Math.Max(Math.Max(m.Z0 - q.Z, 0f), q.Z - m.Z1); return dx * dx + dz * dz < r * r; }
        /// <summary>Sobre lo que casi topa el techo no cabe nadie: por más vuelo que traiga, es muro.</summary>
        static bool Estorba(in CajaInterior m, float y, float alto, float techo) { return m.Y0 < y + alto && (m.Y1 > y + Reglas.Escalon || m.Y1 + alto > techo); }
        /// <summary>Lo saca del mueble en que esté más metido. True si había que sacarlo.</summary>
        static bool Apartar(PlanoInterior p, float piso, ref V3 q, float r, float alto, ref Choque c)
        {
            float peor = 0.0005f; V2 nor = new V2(0, 0); int cual = -1; CajaInterior[] l = p.Choques;
            for (int i = 0; i < l.Length; i++)
            {
                CajaInterior m = l[i]; if (q.X < m.X0 - r || q.X > m.X1 + r || q.Z < m.Z0 - r || q.Z > m.Z1 + r || !Estorba(m, q.Y, alto, p.Alto)) continue;
                float cx = Mate.Limitar(q.X, m.X0, m.X1), cz = Mate.Limitar(q.Z, m.Z0, m.Z1); V2 d = new V2(q.X - cx, q.Z - cz); float largo = d.Largo, hondo; V2 n;
                if (largo > 1e-4f) { hondo = r - largo; n = d * (1f / largo); }
                else { float a = q.X - m.X0, b = m.X1 - q.X, e = q.Z - m.Z0, f = m.Z1 - q.Z, k = Math.Min(Math.Min(a, b), Math.Min(e, f)); hondo = r + k; n = k == a ? new V2(-1, 0) : k == b ? new V2(1, 0) : k == e ? new V2(0, -1) : new V2(0, 1); }
                if (hondo > peor) { peor = hondo; nor = n; cual = i; }
            }
            if (cual < 0) return false; q.X += nor.X * peor; q.Z += nor.Z * peor; c.Muro = true; c.Normal = nor; c.Tope = piso + l[cual].Y1; c.Trepable = l[cual].Y1 <= MedidasInteriores.Saltable; return true;
        }
        public bool Libre(V3 p, float radio, float alto)
        {
            LocalInterior l = En(p); if (l == null) return Base.Libre(p, radio, alto); V3 q = l.ALocal(p); return LibreLocal(l.Plano, q, radio, alto) && q.Y + alto <= l.Plano.Alto + 0.01f && q.Y > -0.05f;
        }
        static bool LibreLocal(PlanoInterior p, V3 q, float r, float alto)
        {
            if (Math.Abs(q.X) > p.MedioX - r + 0.001f || Math.Abs(q.Z) > p.MedioZ - r + 0.001f) return false; for (int i = 0; i < p.Choques.Length; i++) if (Estorba(p.Choques[i], q.Y, alto, p.Alto) && Toca(p.Choques[i], q, r - 0.001f)) return false; return true;
        }
        public bool Ve(V3 a, V3 b)
        {
            LocalInterior l = En(a), k = En(b); if (l != k) return false; if (l == null) return Base.Ve(a, b);
            V3 o = l.ALocal(a), d = b - a; CajaInterior[] m = l.Plano.Choques;
            for (int i = 0; i < m.Length; i++) { float t0 = 0f, t1 = 1f; if (Franja(o.X, d.X, m[i].X0, m[i].X1, ref t0, ref t1) && Franja(o.Y, d.Y, m[i].Y0, m[i].Y1, ref t0, ref t1) && Franja(o.Z, d.Z, m[i].Z0, m[i].Z1, ref t0, ref t1)) return false; }
            return true;
        }
        static bool Franja(float o, float d, float a, float b, ref float t0, ref float t1)
        {
            if (Math.Abs(d) < 1e-6f) return o > a && o < b; float u = (a - o) / d, v = (b - o) / d; if (u > v) { float t = u; u = v; v = t; } if (u > t0) t0 = u; if (v < t1) t1 = v; return t0 < t1;
        }

        // ---------- caminos adentro ----------
        Grilla De(PlanoInterior p) { Grilla g; if (!grillas.TryGetValue(p, out g)) grillas[p] = g = new Grilla(p); return g; }
        /// <summary>El punto libre más cercano dentro del mismo local (a ras de piso). Si el punto es del pueblo, usa Caminable.</summary>
        public V3 CaminableEn(V3 p)
        {
            LocalInterior l = En(p); if (l == null) { V2 a = Base.Caminable(p.XZ); return a.Con(Base.Suelo(a.X, a.Z, p.Y)); }
            V3 q = l.ALocal(p); if (LibreLocal(l.Plano, new V3(q.X, 0f, q.Z), Reglas.Radio, Reglas.Alto) && De(l.Plano).Sirve(q.XZ)) return l.AMundo(new V3(q.X, 0f, q.Z)); V2 c = De(l.Plano).Cercano(q.XZ); return l.AMundo(c.Con(0f));
        }
        /// <summary>Ruta a pie dentro de un local, en metros del mundo y sin el punto inicial. False si los puntos no están en el mismo local.</summary>
        public bool RutaEn(V3 de, V3 a, List<V2> puntos)
        {
            puntos.Clear(); LocalInterior l = En(de); if (l == null || l != En(a)) return false; if (!De(l.Plano).Ruta(l.ALocal(de).XZ, l.ALocal(a).XZ, puntos)) return false;
            for (int i = 0; i < puntos.Count; i++) puntos[i] = puntos[i] + l.Centro; return true;
        }

        /// <summary>Cuadritos de 25 cm por donde cabe un monito, y búsqueda A* sobre ellos. Una por plano.</summary>
        sealed class Grilla
        {
            const float Lado = 0.25f, Holgura = 0.44f; readonly int nx, nz; readonly float ox, oz; readonly bool[] libre; readonly float[] costo; readonly int[] viene, vuelta; readonly int[] monton; readonly float[] peso; int n, turno; readonly List<V2> tmp = new List<V2>();
            public Grilla(PlanoInterior p)
            {
                nx = (int)(p.MedioX * 2f / Lado); nz = (int)(p.MedioZ * 2f / Lado); ox = -p.MedioX + Lado * 0.5f; oz = -p.MedioZ + Lado * 0.5f; int t = nx * nz; libre = new bool[t]; costo = new float[t]; viene = new int[t]; vuelta = new int[t]; monton = new int[t * 4]; peso = new float[t * 4];
                for (int i = 0; i < t; i++) libre[i] = LibreLocal(p, Centro(i).Con(0f), Holgura, Reglas.Alto);
                // solo lo que se alcanza desde la puerta: así nadie apunta a un rincón encerrado
                int ini = Celda(p.Puerta.XZ); List<int> cola = new List<int> { ini }; bool[] ya = new bool[t]; ya[ini] = true; for (int k = 0; k < cola.Count; k++) for (int d = 0; d < 4; d++) { int v = Vecino(cola[k], d); if (v >= 0 && libre[v] && !ya[v]) { ya[v] = true; cola.Add(v); } }
                Array.Copy(ya, libre, t);
            }
            V2 Centro(int i) { return new V2(ox + (i % nx) * Lado, oz + (i / nx) * Lado); }
            int Celda(V2 p) { return Mate.Limitar((int)Math.Round((p.Z - oz) / Lado), 0, nz - 1) * nx + Mate.Limitar((int)Math.Round((p.X - ox) / Lado), 0, nx - 1); }
            int Vecino(int i, int d) { int x = i % nx + (d == 0 || d == 4 || d == 5 ? 1 : d == 1 || d == 6 || d == 7 ? -1 : 0), z = i / nx + (d == 2 || d == 4 || d == 6 ? 1 : d == 3 || d == 5 || d == 7 ? -1 : 0); return x < 0 || z < 0 || x >= nx || z >= nz ? -1 : z * nx + x; }
            public bool Sirve(V2 p) { return libre[Celda(p)]; }
            int Cerca(V2 p) { int c = Celda(p); if (libre[c]) return c; float md = 1e9f; int r = -1; for (int i = 0; i < libre.Length; i++) if (libre[i]) { float d = V2.Dist2(Centro(i), p); if (d < md) { md = d; r = i; } } return r; }
            public V2 Cercano(V2 p) { return Centro(Cerca(p)); }
            void Meter(int c, float w) { int i = n++; while (i > 0) { int q = (i - 1) / 2; if (peso[q] <= w) break; peso[i] = peso[q]; monton[i] = monton[q]; i = q; } peso[i] = w; monton[i] = c; }
            int Sacar() { int r = monton[0]; n--; if (n > 0) { float w = peso[n]; int c = monton[n], i = 0; while (true) { int h = i * 2 + 1; if (h >= n) break; if (h + 1 < n && peso[h + 1] < peso[h]) h++; if (peso[h] >= w) break; peso[i] = peso[h]; monton[i] = monton[h]; i = h; } peso[i] = w; monton[i] = c; } return r; }
            public bool Ruta(V2 de, V2 a, List<V2> r)
            {
                int ini = Cerca(de), fin = Cerca(a); if (ini < 0 || fin < 0) return false; V2 f = Centro(fin); turno++; n = 0; costo[ini] = 0f; viene[ini] = -1; vuelta[ini] = turno; Meter(ini, 0f); bool llego = false;
                while (n > 0)
                {
                    int c = Sacar(); if (c == fin) { llego = true; break; }
                    for (int d = 0; d < 8; d++)
                    {
                        int v = Vecino(c, d); if (v < 0 || !libre[v]) continue; if (d > 3 && (!libre[c / nx * nx + v % nx] || !libre[v / nx * nx + c % nx])) continue; float g = costo[c] + (d > 3 ? 1.4142f : 1f) * Lado;
                        if (vuelta[v] == turno && costo[v] <= g) continue; if (n >= monton.Length - 1) break; vuelta[v] = turno; costo[v] = g; viene[v] = c; Meter(v, g + V2.Dist(Centro(v), f));
                    }
                }
                if (!llego) return false; tmp.Clear(); for (int c = fin; c >= 0; c = viene[c]) tmp.Add(Centro(c)); tmp.Reverse();
                int k = 0; while (k < tmp.Count - 1) { int j = tmp.Count - 1; while (j > k + 1 && !Recto(tmp[k], tmp[j])) j--; r.Add(tmp[j]); k = j; }
                if (r.Count == 0) r.Add(f); if (libre[Celda(a)]) r[r.Count - 1] = a; return true;
            }
            bool Recto(V2 a, V2 b) { float l = V2.Dist(a, b); int m = (int)(l / (Lado * 0.4f)) + 1; for (int i = 1; i < m; i++) if (!libre[Celda(V2.Mezcla(a, b, (float)i / m))]) return false; return true; }
        }

        // ---------- lo demás es del pueblo ----------
        public IList<Lugar> Lugares { get { return Base.Lugares; } }
        public IList<CasaAmigo> Casas { get { return Base.Casas; } }
        public IList<V3> Bancas { get { return Base.Bancas; } }
        public V2 Min { get { return Base.Min; } }
        public V2 Max { get { return Base.Max; } }
        public Lugar BuscarLugar(string id) { return Base.BuscarLugar(id); }
        public CasaAmigo BuscarCasa(string apodo) { return Base.BuscarCasa(apodo); }
        public bool Ruta(V2 de, V2 a, List<V2> puntos, ModoRuta modo) { return Base.Ruta(de, a, puntos, modo); }
        public V2 Caminable(V2 p) { for (int i = 0; i < Apurados.Count; i++) { LocalInterior l = Apurados[i]; if (l.Planta(p.X, p.Z, 2.3f)) return CaminableEn(new V3(Mate.Limitar(p.X, l.Centro.X - l.Plano.MedioX, l.Centro.X + l.Plano.MedioX), l.Piso, Mate.Limitar(p.Z, l.Centro.Z - l.Plano.MedioZ, l.Centro.Z + l.Plano.MedioZ))).XZ; } return Base.Caminable(p); }
        public V2 PuntoCalle(Azar az, V2 centro, float min, float max) { return Base.PuntoCalle(az, centro, min, max); }
        public V2 PuntoAuto(V2 p, out float rumbo) { return Base.PuntoAuto(p, out rumbo); }
        public bool RutaAuto(V2 de, V2 a, List<V2> puntos) { return Base.RutaAuto(de, a, puntos); }
        public TipoSuelo Tipo(float x, float z) { return Base.Tipo(x, z); }
        public TipoSuelo TipoEn(V3 p) { return En(p) != null ? TipoSuelo.Adentro : Base.Tipo(p.X, p.Z); }
        /// <summary>El río no pasa por debajo de un local: sin esto, a la sala le parecería que el que está adentro se cayó al agua (mira y &lt; −1,5).</summary>
        public bool EnRio(float x, float z) { if (!Base.EnRio(x, z)) return false; for (int i = 0; i < Locales.Count; i++) if (Locales[i].Planta(x, z)) return false; return true; }
        public bool SoloAuto(float x, float z) { return Base.SoloAuto(x, z); }
        public void AbrirReja(int casa, bool abierta) { Base.AbrirReja(casa, abierta); }
        public bool RejaAbierta(int casa) { return Base.RejaAbierta(casa); }
        public void CortarPuente(int indice, bool cortado) { Base.CortarPuente(indice, cortado); }
        public int Puentes { get { return Base.Puentes; } }
    }
}
