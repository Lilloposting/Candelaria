using System;
using System.Collections.Generic;

namespace Cande.Pruebas
{
    /// <summary>
    /// Pueblo chico con problemas de verdad para probar la IA sin el mapa real: 240x240, manzanas macizas con calles de 12 m, bancas y muros bajos en el camino,
    /// un río con dos puentes, varias casas cercadas con reja y dos sectores amurallados donde solo entran autos. Las rutas son A* en grilla de 1 m y no saben de los muebles bajos: hay que saltarlos.
    /// </summary>
    sealed class MundoCiudad : IMundo
    {
        struct Caja { public float X0, Z0, X1, Z1, Tope; public bool Trepable, Mueble; public int Reja; }      // Reja: índice de casa + 1
        const int N = 240; const float Rio0 = 34f, Rio1 = 46f;
        readonly List<Caja> cajas = new List<Caja>(); readonly List<int>[] balde = new List<int>[60 * 60]; readonly bool[] tapado = new bool[N * N]; readonly byte[] reja = new byte[N * N];
        readonly List<Lugar> lug = new List<Lugar>(); readonly List<CasaAmigo> cas = new List<CasaAmigo>(); readonly List<V3> ban = new List<V3>(); readonly bool[] abierta = new bool[16];

        public MundoCiudad(bool muebles = true)
        {
            for (int i = 0; i < balde.Length; i++) balde[i] = new List<int>();
            for (int gx = -3; gx <= 3; gx++) for (int gz = -3; gz <= 3; gz++) { float x = gx * 34f, z = gz * 34f; if (gz == 1 || Donde(gx, gz) != null) continue; Poner(x - 11, z - 11, x + 11, z + 11, 8f, false); }
            for (int gx = -3; gx <= 3; gx++) for (int gz = -3; gz <= 3; gz++) { string de = Donde(gx, gz); if (de != null) PonerCasa(de, gx * 34f, gz * 34f, Math.Abs(gx) == 3 && gz == 3, false); }
            foreach (int k in new[] { -1, 1 }) { Poner(k > 0 ? 88f : -119f, 87.6f, k > 0 ? 119f : -88f, 88f, 8f, false); Poner(k > 0 ? 87.6f : -88f, 87.6f, k > 0 ? 88f : -87.6f, 119f, 8f, false); }
            PonerCasa("tala", 0, -300, false, true);
            if (muebles) { Azar a = new Azar(5); for (int i = 0; i < 46; i++) { float x = 17f + 34f * a.Entre(-3, 3) + a.Entre(-4.5f, 4.5f), z = a.Entre(-115f, 30f); if (a.Prob(0.5f)) { float t = x; x = z; z = t; } if (z > 28f && z < 60f || z > 85f || Math.Abs(x) < 3f && Math.Abs(z + 100f) < 12f) continue; Agregar(new Caja { X0 = x - 1f, X1 = x + 1f, Z0 = z - 0.3f, Z1 = z + 0.3f, Tope = 0.95f, Trepable = true, Mueble = true }); } }
            lug.Add(new Lugar { Indice = 0, Id = "candelaria", Nombre = "Candelaria", Pos = new V2(0, -102), Tam = new V2(22, 22), Entrada = new V2(17, -102), RumboEntrada = Mate.PI / 2 });
            lug.Add(new Lugar { Indice = 1, Id = "copec", Nombre = "Copec", Pos = new V2(34, 0), Tam = new V2(22, 22), Entrada = new V2(34, -12.5f), RumboEntrada = Mate.PI });
            for (int i = 0; i < 6; i++) ban.Add(new V3(-85 + 34 * i, 0, i % 2 == 0 ? -50 : 17));
        }
        static string Donde(int gx, int gz)
        {
            switch (gx * 10 + gz) { case 3: return "abdo"; case 22: return "pablo"; case -18: return "risv"; case 10: return "prato"; case -21: return "beals"; case 29: return "palacios"; case -7: return "jadre"; case -33: return "kevin"; case 33: return "lillo"; case -27: return "maluk"; } return null;
        }
        /// <summary>Patio cercado de 20x14 con reja de 2,4 m mirando al sur y la casa al fondo.</summary>
        void PonerCasa(string de, float x, float z, bool lejos, bool afuera)
        {
            int k = cas.Count; cas.Add(new CasaAmigo { Indice = k, Id = "casa_" + de, Apodo = de, Calle = "Calle " + de, Pos = new V2(x, z + 7.5f), Tam = new V2(20, 7), Entrada = new V2(x, z + 2.8f), Reja = new V2(x, z - 9.9f), RumboReja = Mate.PI, Lejos = lejos, Afuera = afuera }); if (afuera) return;
            Poner(x - 10, z - 10, x - 1.2f, z - 9.6f, 2.4f, true); Poner(x + 1.2f, z - 10, x + 10, z - 9.6f, 2.4f, true); Poner(x - 10, z - 10, x - 9.6f, z + 4, 2.4f, true); Poner(x + 9.6f, z - 10, x + 10, z + 4, 2.4f, true); Poner(x - 10, z + 4, x + 10, z + 11, 6f, false);
            Agregar(new Caja { X0 = x - 1.2f, X1 = x + 1.2f, Z0 = z - 10, Z1 = z - 9.7f, Tope = 2.4f, Trepable = true, Reja = k + 1 });
        }
        void Poner(float x0, float z0, float x1, float z1, float tope, bool trepable) { Agregar(new Caja { X0 = x0, Z0 = z0, X1 = x1, Z1 = z1, Tope = tope, Trepable = trepable }); }
        void Agregar(Caja c)
        {
            int k = cajas.Count; cajas.Add(c); for (int x = B(c.X0 - 1); x <= B(c.X1 + 1); x++) for (int z = B(c.Z0 - 1); z <= B(c.Z1 + 1); z++) balde[z * 60 + x].Add(k); if (c.Mueble) return;
            for (int x = 0; x < N; x++) for (int z = 0; z < N; z++) { float cx = x - 119.5f, cz = z - 119.5f; if (cx > c.X0 - 0.6f && cx < c.X1 + 0.6f && cz > c.Z0 - 0.6f && cz < c.Z1 + 0.6f) { if (c.Reja > 0) reja[z * N + x] = (byte)c.Reja; else tapado[z * N + x] = true; } }
        }
        bool Paso(int r) { return r > 0 && abierta[r - 1]; }
        static int B(float v) { return Mate.Limitar((int)((v + 120f) / 4f), 0, 59); }
        static bool Puente(float x) { return Math.Abs(x) < 5f || Math.Abs(x - 85f) < 5f; }

        public IList<Lugar> Lugares { get { return lug; } }
        public IList<CasaAmigo> Casas { get { return cas; } }
        public IList<V3> Bancas { get { return ban; } }
        public V2 Min { get { return new V2(-120, -120); } }
        public V2 Max { get { return new V2(120, 120); } }
        public Lugar BuscarLugar(string id) { return lug.Find(l => l.Id == id); }
        public CasaAmigo BuscarCasa(string a) { return cas.Find(c => c.Apodo == a); }
        public float Suelo(float x, float z, float y)
        {
            float s = z > Rio0 && z < Rio1 && !Puente(x) ? -3f : 0f; List<int> b = balde[B(z) * 60 + B(x)];
            for (int i = 0; i < b.Count; i++) { Caja c = cajas[b[i]]; if (x > c.X0 && x < c.X1 && z > c.Z0 && z < c.Z1 && c.Tope <= y + Reglas.Escalon && c.Tope > s && !Paso(c.Reja)) s = c.Tope; } return s;
        }
        public V3 Mover(V3 p, V3 d, float r, float h, out Choque ch)
        {
            ch = new Choque(); V3 q = p + d; q.X = Mate.Limitar(q.X, -119, 119); q.Z = Mate.Limitar(q.Z, -119, 119);
            if (q.Y < -0.6f && q.Z > Rio0 - 1 && q.Z < Rio1 + 1) q.Z = Mate.Limitar(q.Z, Rio0 + r, Rio1 - r);
            List<int> b = balde[B(q.Z) * 60 + B(q.X)];
            for (int i = 0; i < b.Count; i++)
            {
                Caja c = cajas[b[i]]; if (Paso(c.Reja) || c.Tope <= q.Y + Reglas.Escalon) continue; float nx = Mate.Limitar(q.X, c.X0, c.X1), nz = Mate.Limitar(q.Z, c.Z0, c.Z1); V2 v = new V2(q.X - nx, q.Z - nz); float l = v.Largo; if (l >= r) continue; V2 n;
                if (l > 1e-4f) n = v * (1f / l); else { float a = q.X - c.X0, e = c.X1 - q.X, f = q.Z - c.Z0, g = c.Z1 - q.Z, m = Math.Min(Math.Min(a, e), Math.Min(f, g)); n = m == a ? new V2(-1, 0) : m == e ? new V2(1, 0) : m == f ? new V2(0, -1) : new V2(0, 1); l = -m; }
                q.X += n.X * (r - l); q.Z += n.Z * (r - l); ch.Muro = true; ch.Normal = n; ch.Tope = c.Tope; ch.Trepable = c.Trepable;
            }
            return q;
        }
        public bool Libre(V3 p, float r, float h)
        {
            if (Math.Abs(p.X) > 119 || Math.Abs(p.Z) > 119) return false; List<int> b = balde[B(p.Z) * 60 + B(p.X)];
            for (int i = 0; i < b.Count; i++) { Caja c = cajas[b[i]]; if (Paso(c.Reja) || c.Tope <= p.Y + 0.02f) continue; float dx = p.X - Mate.Limitar(p.X, c.X0, c.X1), dz = p.Z - Mate.Limitar(p.Z, c.Z0, c.Z1); if (dx * dx + dz * dz < r * r) return false; }
            return true;
        }
        public bool Ve(V3 a, V3 b) { int n = (int)V3.Dist(a, b) + 1; for (int i = 0; i <= n; i++) { V3 p = V3.Mezcla(a, b, i / (float)n); p.Y += 1.4f; if (!Libre(p, 0.05f, 0.1f)) return false; } return true; }

        // A* con montículo; costo octil
        readonly float[] g = new float[N * N]; readonly int[] de = new int[N * N], marca = new int[N * N]; int vuelta; readonly List<KeyValuePair<float, int>> cola = new List<KeyValuePair<float, int>>();
        bool Pasa(int x, int z) { if (x < 1 || z < 1 || x >= N - 1 || z >= N - 1) return false; int k = z * N + x; if (tapado[k] || reja[k] > 0 && !Paso(reja[k])) return false; float cx = x - 119.5f, cz = z - 119.5f; return !(cz > Rio0 - 0.8f && cz < Rio1 + 0.8f && !(Puente(cx - 0.8f) && Puente(cx + 0.8f))); }
        public int Rutas;
        public bool Ruta(V2 a, V2 b, List<V2> p, ModoRuta modo)
        {
            Rutas++; p.Clear(); int ax = (int)(a.X + 120), az = (int)(a.Z + 120), bx = (int)(b.X + 120), bz = (int)(b.Z + 120); if (!Pasa(ax, az) || !Pasa(bx, bz)) return false; vuelta++; cola.Clear(); int ini = az * N + ax, fin = bz * N + bx; g[ini] = 0; de[ini] = -1; marca[ini] = vuelta; Meter(0, ini);
            while (cola.Count > 0)
            {
                int k = Sacar(); if (k == fin) { for (; k != ini; k = de[k]) p.Add(new V2(k % N - 119.5f, k / N - 119.5f)); p.Reverse(); if (p.Count == 0) p.Add(b); Alisar(a, p); p[p.Count - 1] = b; return true; } int x = k % N, z = k / N;
                for (int dx = -1; dx <= 1; dx++) for (int dz = -1; dz <= 1; dz++) { if (dx == 0 && dz == 0 || !Pasa(x + dx, z + dz) || dx != 0 && dz != 0 && (!Pasa(x + dx, z) || !Pasa(x, z + dz))) continue; int q = (z + dz) * N + x + dx; float c = g[k] + (dx != 0 && dz != 0 ? 1.414f : 1f); if (marca[q] == vuelta && g[q] <= c) continue; marca[q] = vuelta; g[q] = c; de[q] = k; int hx = Math.Abs(x + dx - bx), hz = Math.Abs(z + dz - bz); Meter(c + Math.Max(hx, hz) + 0.414f * Math.Min(hx, hz), q); }
            }
            return false;
        }
        void Meter(float f, int k) { cola.Add(new KeyValuePair<float, int>(f, k)); int i = cola.Count - 1; while (i > 0) { int p = (i - 1) / 2; if (cola[p].Key <= cola[i].Key) break; KeyValuePair<float, int> t = cola[p]; cola[p] = cola[i]; cola[i] = t; i = p; } }
        int Sacar() { int r = cola[0].Value; int u = cola.Count - 1; cola[0] = cola[u]; cola.RemoveAt(u); int i = 0; while (true) { int h = i * 2 + 1; if (h >= u) break; if (h + 1 < u && cola[h + 1].Key < cola[h].Key) h++; if (cola[i].Key <= cola[h].Key) break; KeyValuePair<float, int> t = cola[h]; cola[h] = cola[i]; cola[i] = t; i = h; } return r; }
        void Alisar(V2 a, List<V2> p) { V2 d = a; int w = 0; for (int i = 0; i < p.Count - 1; i++) if (!Linea(d, p[i + 1])) { d = p[i]; p[w++] = d; } p[w++] = p[p.Count - 1]; p.RemoveRange(w, p.Count - w); }
        bool Linea(V2 a, V2 b) { float l = V2.Dist(a, b); int n = (int)(l * 2) + 1; for (int i = 0; i <= n; i++) { V2 q = V2.Mezcla(a, b, i / (float)n); if (!Pasa((int)(q.X + 120), (int)(q.Z + 120))) return false; } return true; }

        public V2 Caminable(V2 p) { int x = Mate.Limitar((int)(p.X + 120), 1, N - 2), z = Mate.Limitar((int)(p.Z + 120), 1, N - 2); if (Pasa(x, z)) return p; for (int r = 1; r < 40; r++) for (int dx = -r; dx <= r; dx++) for (int dz = -r; dz <= r; dz++) if (Math.Max(Math.Abs(dx), Math.Abs(dz)) == r && Pasa(x + dx, z + dz)) return new V2(x + dx - 119.5f, z + dz - 119.5f); return p; }
        public V2 PuntoCalle(Azar az, V2 c, float min, float max) { return Caminable(c + Mate.Dir(az.Entre(0f, Mate.DosPI)) * az.Entre(min, max)); }
        public V2 PuntoAuto(V2 p, out float r) { r = 0f; return p; }
        public bool RutaAuto(V2 a, V2 b, List<V2> p) { p.Clear(); p.Add(b); return true; }
        public TipoSuelo Tipo(float x, float z) { return EnRio(x, z) ? TipoSuelo.Agua : TipoSuelo.Asfalto; }
        public bool EnRio(float x, float z) { return z > Rio0 && z < Rio1; }        // también da true arriba del puente, como puede pasar en el mapa real
        public bool SoloAuto(float x, float z) { return Math.Abs(x) > 88f && z > 88f; }
        public void AbrirReja(int c, bool a) { abierta[c] = a; }
        public bool RejaAbierta(int c) { return abierta[c]; }
        public void CortarPuente(int i, bool c) { }
        public int Puentes { get { return 0; } }
    }
}
