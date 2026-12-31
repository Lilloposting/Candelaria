using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cande.Amanecer
{
    /// <summary>Hornea la sombra de contacto y la sombra del sol en los vértices, tirando rayos contra las mallas. Es todo CPU y se puede correr fuera del hilo principal.</summary>
    public sealed class Horno
    {
        /// <summary>Valores de Barro.Tapa.</summary>
        public const byte TapaTodo = 0, SoloContacto = 1, Nada = 2;
        struct Tr { public V3 A, U, V; public byte Tapa; }
        struct Nodo { public V3 Min, Max; public int Izq, Cuantos; }     // Cuantos > 0: hoja que parte en Izq
        readonly List<Tr> t = new List<Tr>(); Tr[] tr; Nodo[] nodos; int nn; V3[] centros; int[] orden;

        public void Sumar(Barro b, Marco m) { for (int i = 0; i < b.Ni; i += 3) { byte k = b.Tapa[i / 3]; if (k == Nada) continue; V3 a = m.Punto(b.Pos(b.I[i])), c = m.Punto(b.Pos(b.I[i + 1])), d = m.Punto(b.Pos(b.I[i + 2])); t.Add(new Tr { A = a, U = c - a, V = d - a, Tapa = k }); } }
        public void Armar()
        {
            int n = t.Count; Tr[] src = t.ToArray(); centros = new V3[n]; orden = new int[n]; for (int i = 0; i < n; i++) { centros[i] = src[i].A + (src[i].U + src[i].V) * (1f / 3f); orden[i] = i; } nodos = new Nodo[Math.Max(1, n * 2)]; nn = 1; tr = src; if (n > 0) Partir(0, 0, n);
            Tr[] o = new Tr[n]; for (int i = 0; i < n; i++) o[i] = src[orden[i]]; tr = o;
        }
        static V3 Menor(V3 a, V3 b) { return new V3(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Min(a.Z, b.Z)); }
        static V3 Mayor(V3 a, V3 b) { return new V3(Math.Max(a.X, b.X), Math.Max(a.Y, b.Y), Math.Max(a.Z, b.Z)); }
        static float Eje(V3 v, int e) { return e == 0 ? v.X : e == 1 ? v.Y : v.Z; }
        void Partir(int k, int de, int n)
        {
            V3 a = new V3(1e9f, 1e9f, 1e9f), b = a * -1f, ca = a, cb = b; for (int i = de; i < de + n; i++) { Tr x = tr[orden[i]]; V3 p = x.A, q = p + x.U, r = p + x.V; a = Menor(a, Menor(p, Menor(q, r))); b = Mayor(b, Mayor(p, Mayor(q, r))); ca = Menor(ca, centros[orden[i]]); cb = Mayor(cb, centros[orden[i]]); }
            nodos[k].Min = a; nodos[k].Max = b; V3 d = cb - ca; int e = d.X > d.Y && d.X > d.Z ? 0 : d.Y > d.Z ? 1 : 2; if (n <= 4 || Eje(d, e) < 1e-6f) { nodos[k].Izq = de; nodos[k].Cuantos = n; return; }
            float medio = (Eje(ca, e) + Eje(cb, e)) * 0.5f; int m = de; for (int i = de; i < de + n; i++) if (Eje(centros[orden[i]], e) < medio) { int s = orden[i]; orden[i] = orden[m]; orden[m++] = s; } if (m == de || m == de + n) { m = de + n / 2; Array.Sort(orden, de, n, Comparer<int>.Create((x, y) => Eje(centros[x], e).CompareTo(Eje(centros[y], e)))); }
            int h = nn; nn += 2; nodos[k].Izq = h; nodos[k].Cuantos = 0; Partir(h, de, m - de); Partir(h + 1, m, de + n - m);
        }
        /// <summary>Hay algo en el camino antes de largo. sol: ignora lo que solo da sombra de contacto. Va con números sueltos y sin copiar structs: en el Mono de Unity eso lo hace varias veces más rápido.</summary>
        public bool Choca(V3 o, V3 d, float largo, bool sol) { return Choca(o.X, o.Y, o.Z, d.X, d.Y, d.Z, largo, sol, new int[64]); }
        bool Choca(float ox, float oy, float oz, float dx, float dy, float dz, float largo, bool sol, int[] pila)
        {
            Tr[] tr = this.tr; Nodo[] nodos = this.nodos; if (tr.Length == 0) return false;
            float ix = 1f / (dx < 1e-7f && dx > -1e-7f ? 1e-7f : dx), iy = 1f / (dy < 1e-7f && dy > -1e-7f ? 1e-7f : dy), iz = 1f / (dz < 1e-7f && dz > -1e-7f ? 1e-7f : dz); int s = 0; pila[s++] = 0;
            while (s > 0)
            {
                ref Nodo n = ref nodos[pila[--s]]; float a0 = (n.Min.X - ox) * ix, a1 = (n.Max.X - ox) * ix, t, cerca, lejos; if (a0 > a1) { t = a0; a0 = a1; a1 = t; } cerca = a0; lejos = a1;
                a0 = (n.Min.Y - oy) * iy; a1 = (n.Max.Y - oy) * iy; if (a0 > a1) { t = a0; a0 = a1; a1 = t; } if (a0 > cerca) cerca = a0; if (a1 < lejos) lejos = a1; if (lejos < cerca || lejos < 0f || cerca > largo) continue;
                a0 = (n.Min.Z - oz) * iz; a1 = (n.Max.Z - oz) * iz; if (a0 > a1) { t = a0; a0 = a1; a1 = t; } if (a0 > cerca) cerca = a0; if (a1 < lejos) lejos = a1; if (lejos < cerca || lejos < 0f || cerca > largo) continue;
                int izq = n.Izq, fin = izq + n.Cuantos; if (fin == izq) { if (s < 62) { pila[s++] = izq; pila[s++] = izq + 1; } continue; }
                for (int i = izq; i < fin; i++)
                {
                    ref Tr x = ref tr[i]; if (sol && x.Tapa != TapaTodo) continue; float ux = x.U.X, uy = x.U.Y, uz = x.U.Z, vx = x.V.X, vy = x.V.Y, vz = x.V.Z;
                    float px = dy * vz - dz * vy, py = dz * vx - dx * vz, pz = dx * vy - dy * vx, det = ux * px + uy * py + uz * pz; if (det < 1e-10f && det > -1e-10f) continue; float id = 1f / det;
                    float wx = ox - x.A.X, wy = oy - x.A.Y, wz = oz - x.A.Z, a = (wx * px + wy * py + wz * pz) * id; if (a < 0f || a > 1f) continue;
                    float qx = wy * uz - wz * uy, qy = wz * ux - wx * uz, qz = wx * uy - wy * ux, b = (dx * qx + dy * qy + dz * qz) * id; if (b < 0f || a + b > 1f) continue; float k = (vx * qx + vy * qy + vz * qz) * id; if (k > 0f && k < largo) return true;
                }
            }
            return false;
        }

        static readonly V3[] cupula = Cupula(28);
        static V3[] Cupula(int n) { V3[] r = new V3[n]; for (int i = 0; i < n; i++) { float u = (i + 0.5f) / n, a = i * 2.39996323f, s = (float)Math.Sqrt(u); r[i] = new V3(s * Mate.Cos(a), (float)Math.Sqrt(1f - u), s * Mate.Sen(a)); } return r; }
        /// <summary>Escribe la sombra de contacto (normal.w) y la del sol (material.y) de cada vértice de b, puesto en m.</summary>
        public void Hornear(Barro b, Marco m, V3 haciaSol, float alcance = 1.1f)
        {
            V3 su = Barro.Cruz(haciaSol, new V3(0.31f, 0.2f, 0.93f)).Normal, sv = Barro.Cruz(haciaSol, su); int tandas = Math.Max(1, b.Nv / 256 + 1);
            Parallel.For(0, tandas, k =>
            {
                int[] pila = new int[64];
                for (int i = k * 256; i < Math.Min(b.Nv, (k + 1) * 256); i++)
                {
                    int mat = (int)(b.V[i].M & 255); if (mat == Mat.Cielo) continue; V3 n = m.Dir(b.Nor(i)).Normal, p = m.Punto(b.Pos(i)) + n * 0.006f; V3 x = Barro.Cruz(Math.Abs(n.Y) > 0.9f ? new V3(1, 0, 0) : new V3(0, 1, 0), n).Normal, z = Barro.Cruz(x, n);
                    float libre = 0f; for (int r = 0; r < cupula.Length; r++) { V3 d = cupula[r]; if (!Choca(p.X, p.Y, p.Z, x.X * d.X + n.X * d.Y + z.X * d.Z, x.Y * d.X + n.Y * d.Y + z.Y * d.Z, x.Z * d.X + n.Z * d.Y + z.Z * d.Z, alcance, false, pila)) libre += 1f; } float ao = libre / cupula.Length; ao = 0.12f + 0.88f * ao;
                    float sol = 0f; if (Barro.Punto(n, haciaSol) > -0.05f) { if (!Choca(p.X, p.Y, p.Z, haciaSol.X, haciaSol.Y, haciaSol.Z, 12f, true, pila)) sol += 0.4f; for (int r = 0; r < 4; r++) { float a = r * 1.571f + 0.6f; V3 h = haciaSol + su * (0.022f * Mate.Cos(a)) + sv * (0.022f * Mate.Sen(a)); if (!Choca(p.X, p.Y, p.Z, h.X, h.Y, h.Z, 12f, true, pila)) sol += 0.15f; } }
                    b.V[i].N = b.V[i].N & 0xFFFFFFu | (uint)(byte)(sbyte)Mate.Limitar((int)(ao * 127f + 0.5f), 0, 127) << 24; b.V[i].M = b.V[i].M & 0xFFFF00FFu | (uint)Mate.Limitar((int)(sol * 255f + 0.5f), 0, 255) << 8;
                }
            });
        }
    }
}
