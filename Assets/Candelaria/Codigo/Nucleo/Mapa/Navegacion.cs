using System;
using System.Collections.Generic;

namespace Cande
{
    /// <summary>
    /// Por dónde se puede caminar, en celdas de medio metro: grilla fina para búsquedas cortas y para saber si un punto sirve.
    /// Cada celda es un byte: dura, barrera, reja, conectada al pueblo y clase de suelo.
    /// </summary>
    internal sealed class Navegacion
    {
        public const float Lado = 0.5f, Holgura = 0.42f;
        public const byte Dura = 1, Barrera = 2, Reja = 4, Pueblo = 8, Sector = 128, NoPasa = Dura | Barrera;
        public const int Suelto = 0, Calzada = 1, Vereda = 2, Paso = 3, Canal = 4, Cerro = 5, Patio = 6;
        static readonly float[] costo = { 1.25f, 1.06f, 1f, 1f, 1.3f, 1.5f, 1.05f, 1f };

        public readonly byte[] C; public readonly int NX, NZ; readonly V2 min; readonly Choques ch;
        /// <summary>Para las celdas marcadas Reja: si en este momento está cerrada.</summary>
        public Func<int, bool> Cerrada;
        /// <summary>Sector (casas lejos) por el que ahora se puede caminar, porque alguien parte adentro. Null = ninguno.</summary>
        public SectorMapa Abierto;
        bool Vedada(int c) { if (Abierto == null) return true; V2 p = Centro(c); return !Abierto.Dentro(p.X, p.Z); }
        public Navegacion(V2 min, V2 max, Choques ch) { this.min = min; this.ch = ch; NX = (int)Math.Ceiling((max.X - min.X) / Lado); NZ = (int)Math.Ceiling((max.Z - min.Z) / Lado); C = new byte[NX * NZ]; }
        public int CX(float x) { return Mate.Limitar((int)((x - min.X) / Lado), 0, NX - 1); }
        public int CZ(float z) { return Mate.Limitar((int)((z - min.Z) / Lado), 0, NZ - 1); }
        public int Celda(V2 p) { return CZ(p.Z) * NX + CX(p.X); }
        public V2 Centro(int c) { return new V2(min.X + (c % NX + 0.5f) * Lado, min.Z + (c / NX + 0.5f) * Lado); }
        public static int Clase(byte b) { return b >> 4 & 7; }
        public static bool EsCalle(byte b) { int k = b >> 4 & 7; return k >= Calzada && k <= Paso; }

        // ---------- pintar ----------
        /// <summary>Deja en cada celda cuyo centro cae en la caja: (celda y no saca) o pone.</summary>
        public void Caja(V2 c, float rumbo, float mx, float mz, int saca, int pone)
        {
            float cos = Mate.Cos(rumbo), sen = Mate.Sen(rumbo), ez = Math.Abs(sen) * mx + Math.Abs(cos) * mz; int j1 = CZ(c.Z + ez);
            for (int j = CZ(c.Z - ez); j <= j1; j++)
            {
                float dz = min.Z + (j + 0.5f) * Lado - c.Z, a = -1e9f, b = 1e9f;
                if (!Corte(cos, -dz * sen, mx, ref a, ref b) || !Corte(sen, dz * cos, mz, ref a, ref b)) continue;
                Fila(j, c.X + a, c.X + b, saca, pone);
            }
        }
        static bool Corte(float k, float o, float m, ref float a, ref float b)
        {
            if (Math.Abs(k) < 1e-6f) return Math.Abs(o) <= m;
            float t0 = (-m - o) / k, t1 = (m - o) / k; if (t0 > t1) { float t = t0; t0 = t1; t1 = t; }
            if (t0 > a) a = t0; if (t1 < b) b = t1; return a <= b;
        }
        public void Disco(V2 c, float r, int saca, int pone)
        { int j1 = CZ(c.Z + r); for (int j = CZ(c.Z - r); j <= j1; j++) { float dz = min.Z + (j + 0.5f) * Lado - c.Z, q = r * r - dz * dz; if (q < 0f) continue; q = (float)Math.Sqrt(q); Fila(j, c.X - q, c.X + q, saca, pone); } }
        /// <summary>Franja de ancho 2·m por una polilínea, con las puntas y codos redondos.</summary>
        public void Linea(List<V2> p, float m, int saca, int pone)
        { for (int i = 0; i < p.Count; i++) { Disco(p[i], m, saca, pone); if (i > 0) { V2 d = p[i] - p[i - 1]; Caja((p[i] + p[i - 1]) * 0.5f, Mate.Rumbo(d), m, d.Largo * 0.5f, saca, pone); } } }
        public void Poligono(List<V2> p, int saca, int pone)
        {
            V2 a, b; Terreno.Caja(p, out a, out b); List<float> x = new List<float>(); int j1 = CZ(b.Z);
            for (int j = CZ(a.Z); j <= j1; j++)
            {
                float z = min.Z + (j + 0.5f) * Lado; x.Clear();
                for (int i = 0, k = p.Count - 1; i < p.Count; k = i++) if (p[k].Z > z != p[i].Z > z) x.Add(p[k].X + (p[i].X - p[k].X) * (z - p[k].Z) / (p[i].Z - p[k].Z));
                x.Sort(); for (int i = 0; i + 1 < x.Count; i += 2) Fila(j, x[i], x[i + 1], saca, pone);
            }
        }
        void Fila(int j, float x0, float x1, int saca, int pone)
        {
            int a = Math.Max(0, (int)Math.Ceiling((x0 - min.X) / Lado - 0.5f)), b = Math.Min(NX - 1, (int)Math.Floor((x1 - min.X) / Lado - 0.5f)); byte q = (byte)~saca, s = (byte)pone;
            for (int c = j * NX + a, f = j * NX + b; c <= f; c++) C[c] = (byte)(C[c] & q | s);
        }

        /// <summary>Marca con Pueblo todo lo que se alcanza a pie desde semilla, con las rejas abiertas. Une tramos de fila: rápido.</summary>
        public void Conectar(V2 semilla, byte tapa = NoPasa)
        {
            List<int> ini = new List<int>(120000), fin = new List<int>(120000), padre = new List<int>(120000); int antes0 = 0, antes1 = 0, buscado = -1, cs = Celda(semilla);
            for (int j = 0; j < NZ; j++)
            {
                int c = j * NX, tope = c + NX, desde = ini.Count, k = antes0;
                while (c < tope)
                {
                    while (c < tope && (C[c] & tapa) != 0) c++; if (c >= tope) break; int a = c; while (c < tope && (C[c] & tapa) == 0) c++;
                    int yo = ini.Count; ini.Add(a); fin.Add(c); padre.Add(yo); if (cs >= a && cs < c) buscado = yo;
                    while (k < antes1 && fin[k] <= a - NX) k++;
                    for (int m = k; m < antes1 && ini[m] < c - NX; m++) { int p = Raiz(padre, m), q = Raiz(padre, yo); if (p != q) padre[Math.Max(p, q)] = Math.Min(p, q); }
                }
                antes0 = desde; antes1 = ini.Count;
            }
            if (buscado < 0) return; int r = Raiz(padre, buscado);
            for (int i = 0; i < ini.Count; i++) if (Raiz(padre, i) == r) for (int c = ini[i]; c < fin[i]; c++) C[c] |= Pueblo;
        }
        /// <summary>Cierra los sectores a la gente de a pie: el pueblo es lo que queda conectado sin pasar por ellos.</summary>
        public void Cercar(List<SectorMapa> sectores, V2 semilla)
        {
            if (sectores.Count == 0) return; foreach (SectorMapa s in sectores) Disco(s.Pos, s.Radio, 0, Sector);
            for (int c = 0; c < C.Length; c++) if ((C[c] & Sector) == 0) C[c] &= unchecked((byte)~Pueblo); Conectar(semilla, NoPasa | Sector);
        }
        /// <summary>Paso (0..3) que acerca a la calle más próxima caminando, desde cada celda que no es calle; más de 3 = no hay.</summary>
        byte[] salida;
        /// <summary>Onda desde todas las calles a la vez. Con esto, salir de un patio, un cerro o el canal es seguir flechas: no se busca nada.</summary>
        public void PrepararSalidas()
        {
            const byte falta = 255, calle = 254, nada = 253; byte[] q = C, s = new byte[q.Length], tipo = new byte[256]; int[] a = new int[65536], b = new int[65536]; int na = 0, nb, nx = NX;
            for (int v = 0; v < 256; v++) tipo[v] = (v & (NoPasa | Pueblo)) != Pueblo ? nada : EsCalle((byte)v) ? calle : falta;
            for (int c = 0; c < q.Length; c++) s[c] = tipo[q[c]];
            for (int c = nx; c < s.Length - nx; c++)
            {
                if (s[c] != falta) continue; int x = q[c] & Sector; byte k = s[c - 1] == calle && (q[c - 1] & Sector) == x ? (byte)0 : s[c + 1] == calle && (q[c + 1] & Sector) == x ? (byte)1 : s[c - nx] == calle && (q[c - nx] & Sector) == x ? (byte)2 : s[c + nx] == calle && (q[c + nx] & Sector) == x ? (byte)3 : falta; if (k == falta) continue;
                s[c] = k; if (na == a.Length) Array.Resize(ref a, na * 2); a[na++] = c;
            }
            while (na > 0)
            {
                nb = 0; if (b.Length < na * 4) b = new int[na * 4];
                for (int i = 0; i < na; i++)
                {
                    int c = a[i], x = q[c] & Sector; if (s[c + 1] == falta && (q[c + 1] & Sector) == x) { s[c + 1] = 0; b[nb++] = c + 1; } if (s[c - 1] == falta && (q[c - 1] & Sector) == x) { s[c - 1] = 1; b[nb++] = c - 1; } if (s[c + nx] == falta && (q[c + nx] & Sector) == x) { s[c + nx] = 2; b[nb++] = c + nx; } if (s[c - nx] == falta && (q[c - nx] & Sector) == x) { s[c - nx] = 3; b[nb++] = c - nx; }
                }
                int[] t = a; a = b; b = t; na = nb;
            }
            salida = s;
        }
        /// <summary>Celdas desde c hasta la calle siguiendo las flechas. false si está encerrado o hay una reja cerrada de por medio.</summary>
        public bool Salir(int c, List<V2> sale)
        {
            sale.Clear(); while (Sirve(c)) { sale.Add(Centro(c)); if (EsCalle(C[c])) return true; int k = salida[c]; if (k > 3) return false; c -= k == 0 ? 1 : k == 1 ? -1 : k == 2 ? NX : -NX; }
            return false;
        }
        static int Raiz(List<int> p, int i) { while (p[i] != i) { p[i] = p[p[i]]; i = p[i]; } return i; }

        // ---------- preguntas ----------
        public bool Pasa(int c) { byte b = C[c]; return (b & NoPasa) == 0 && ((b & Reja) == 0 || !Cerrada(c)) && ((b & Sector) == 0 || !Vedada(c)); }
        /// <summary>Se puede estar ahí y desde ahí se llega a todo el pueblo.</summary>
        public bool Sirve(int c) { return (C[c] & Pueblo) != 0 && Pasa(c); }
        /// <summary>Celda buena más cercana a p, o -1. enCanal = además dentro del canal y a la altura de p, para no saltar del fondo a la rampa o al puente.</summary>
        public int Cercana(V2 p, float radio, bool enCanal = false)
        {
            float h = enCanal ? ch.T.Altura(p.X, p.Z) : 0f;
            int i = CX(p.X), j = CZ(p.Z), mejor = -1, tope = (int)(radio / Lado); float md = 1e18f;
            for (int r = 0; r <= tope; r++)
            {
                for (int b = Math.Max(0, j - r); b <= Math.Min(NZ - 1, j + r); b++)
                {
                    bool orilla = b == j - r || b == j + r; int salto = orilla || r == 0 ? 1 : 2 * r;
                    for (int a = i - r; a <= i + r; a += salto) { if (a < 0 || a >= NX) continue; int c = b * NX + a; if (!Sirve(c) || enCanal && (Clase(C[c]) != Canal || Math.Abs(ch.T.Altura(Centro(c).X, Centro(c).Z) - h) > Reglas.Escalon)) continue; float d = V2.Dist2(Centro(c), p); if (d < md) { md = d; mejor = c; } }
                }
                if (mejor >= 0 && r * Lado * r * Lado >= md) break;
            }
            return mejor;
        }
        /// <summary>Se puede ir derecho caminando. calle = además sin salirse de calles y veredas.</summary>
        public bool Derecho(V2 a, V2 b, bool calle)
        {
            float x = (a.X - min.X) / Lado, z = (a.Z - min.Z) / Lado, dx = (b.X - a.X) / Lado, dz = (b.Z - a.Z) / Lado; int n = (int)(Math.Max(Math.Abs(dx), Math.Abs(dz)) * 1.1f) + 1; dx /= n; dz /= n;
            for (int i = 0; i <= n; i++, x += dx, z += dz)
            {
                int cc = (int)z * NX + (int)x; byte c = C[cc]; if ((c & Barrera) != 0 || (c & Sector) != 0 && Vedada(cc)) return false; int k = c >> 4 & 7;
                if (calle && (k < Calzada || k > Paso) || k == Canal && (c & Dura) != 0) return false;
            }
            return ch.Pasa(a, b, Holgura - 0.01f);
        }

        // ---------- A* corto, en una ventana ----------
        const int V = 256, Max = 5000; readonly int[] sello = new int[V * V]; readonly float[] g = new float[V * V]; readonly byte[] viene = new byte[V * V]; readonly Monton cola = new Monton(1024); int turno;
        static readonly int[] DX = { 1, -1, 0, 0, 1, 1, -1, -1 }, DZ = { 0, 0, 1, -1, 1, -1, 1, -1 };
        readonly List<V2> vuelta = new List<V2>();

        /// <summary>Camino de celdas desde de hasta a, cuando están cerca. Deja los puntos en sale (con ambos extremos).</summary>
        public bool Corto(int de, int a, List<V2> sale)
        {
            sale.Clear(); int di = de % NX, dj = de / NX, ai = a % NX, aj = a / NX, ox = (di + ai) / 2 - V / 2, oz = (dj + aj) / 2 - V / 2;
            if (Math.Abs(di - ai) >= V - 8 || Math.Abs(dj - aj) >= V - 8) return false;
            float k0 = 1.1f * Math.Min(costo[Clase(C[de])], costo[Clase(C[a])]);     // apuro parejo en cerro o vereda: explora poco
            turno += 2; if (turno > int.MaxValue - 4) { Array.Clear(sello, 0, sello.Length); turno = 2; }     // sello: turno = abierta, turno + 1 = cerrada
            cola.Limpiar(); int s0 = (dj - oz) * V + di - ox; sello[s0] = turno; g[s0] = 0f; viene[s0] = 255; cola.Meter(k0 * Falta(di - ai, dj - aj), s0); int vistas = 0;
            while (cola.Cuenta > 0)
            {
                int v = cola.Sacar(); if (sello[v] == turno + 1) continue; sello[v] = turno + 1; int i = v % V + ox, j = v / V + oz, c = j * NX + i;
                if (c == a)
                {
                    vuelta.Clear(); while (true) { vuelta.Add(Centro((v / V + oz) * NX + v % V + ox)); int q = viene[v]; if (q == 255) break; v -= DZ[q] * V + DX[q]; }
                    for (int k = vuelta.Count - 1; k >= 0; k--) sale.Add(vuelta[k]); return true;
                }
                if (++vistas > Max) return false; int libres = 0;
                for (int k = 0; k < 8; k++)
                {
                    int ni = i + DX[k], nj = j + DZ[k], w = v + DZ[k] * V + DX[k]; if (ni < 0 || nj < 0 || ni >= NX || nj >= NZ || ni - ox < 0 || nj - oz < 0 || ni - ox >= V || nj - oz >= V) continue;
                    if (k >= 4 && ((libres & (DX[k] > 0 ? 1 : 2)) == 0 || (libres & (DZ[k] > 0 ? 4 : 8)) == 0)) continue;
                    int nc = nj * NX + ni; if (!Pasa(nc)) continue; byte b = C[nc]; if (k < 4) libres |= 1 << k;
                    if (sello[w] == turno + 1) continue; float ng = g[v] + (k < 4 ? 1f : 1.4142f) * costo[b >> 4 & 7];
                    if (sello[w] == turno && g[w] <= ng) continue; sello[w] = turno; g[w] = ng; viene[w] = (byte)k; cola.Meter(ng + k0 * Falta(ni - ai, nj - aj), w);
                }
            }
            return false;
        }
        static float Falta(int x, int z) { x = Math.Abs(x); z = Math.Abs(z); return x > z ? x + 0.4142f * z : z + 0.4142f * x; }
    }

    /// <summary>Cola de prioridad mínima, reutilizable.</summary>
    internal sealed class Monton
    {
        float[] f; int[] v; int n;
        public Monton(int cap) { f = new float[cap]; v = new int[cap]; }
        public int Cuenta { get { return n; } }
        public void Limpiar() { n = 0; }
        public void Meter(float k, int x)
        {
            if (n == f.Length) { Array.Resize(ref f, n * 2); Array.Resize(ref v, n * 2); }
            int i = n++; while (i > 0) { int p = (i - 1) >> 1; if (f[p] <= k) break; f[i] = f[p]; v[i] = v[p]; i = p; }
            f[i] = k; v[i] = x;
        }
        public int Sacar() { float k; return Sacar(out k); }
        public int Sacar(out float clave)
        {
            int r = v[0]; clave = f[0]; float k = f[--n]; int x = v[n], i = 0;
            while (true) { int h = 2 * i + 1; if (h >= n) break; if (h + 1 < n && f[h + 1] < f[h]) h++; if (f[h] >= k) break; f[i] = f[h]; v[i] = v[h]; i = h; }
            f[i] = k; v[i] = x; return r;
        }
    }
}
