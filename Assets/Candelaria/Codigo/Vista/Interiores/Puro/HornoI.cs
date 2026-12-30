using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Cande.Interiores
{
    /// <summary>Una fuente de luz del horneado: rectángulo que alumbra hacia Cruz(V, U)… o bolita si U y V son cero. Color lineal.</summary>
    public struct FocoI
    {
        public V3 C, U, V, N; public float R, G, B; public bool Bolita; /// <summary>0 = luz normal; 1 = segundo circuito (su color lo pone el shader: disco, neón, emergencia).</summary>
        public int Circuito; public float Radio;
        static float Lin(uint c) { float v = (c & 255) / 255f; return v <= 0.04045f ? v / 12.92f : (float)Math.Pow((v + 0.055f) / 1.055f, 2.4); }
        public static void Lineal(uint rgb, out float r, out float g, out float b) { r = Lin(rgb >> 16); g = Lin(rgb >> 8); b = Lin(rgb); }
        /// <summary>Panel de medio ancho u, medio alto v; alumbra hacia n.</summary>
        public static FocoI Panel(V3 c, V3 u, V3 v, V3 n, uint rgb, float fuerza, int circuito = 0) { FocoI f = new FocoI { C = c, U = u, V = v, N = n.Normal, Circuito = circuito }; Lineal(rgb, out f.R, out f.G, out f.B); f.R *= fuerza; f.G *= fuerza; f.B *= fuerza; return f; }
        /// <summary>Ampolleta: fuerza = luz que deja a un metro.</summary>
        public static FocoI Bola(V3 c, uint rgb, float fuerza, float radio = 0.12f, int circuito = 0) { FocoI f = new FocoI { C = c, Bolita = true, Radio = radio, Circuito = circuito, N = new V3(0, -1, 0) }; Lineal(rgb, out f.R, out f.G, out f.B); f.R *= fuerza; f.G *= fuerza; f.B *= fuerza; return f; }
    }

    /// <summary>
    /// Cocina la luz de un interior: directa con sombra suave más dos rebotes, en un mapa de luz para los paños y por vértice para lo demás.
    /// Es lento: se hace una vez en Herramientas/net/VerInteriores y el resultado viaja en Resources/Interiores. Si las medidas cambian, SistemaInteriores lo repite en otro hilo con calidad baja.
    /// </summary>
    public sealed class HornoI
    {
        /// <summary>El mapa guarda raíz(luz / Rango).</summary>
        public const float Rango = 4f; public const int Version = 5;
        public int Ancho = 512, Alto; public byte[] Mapa; public byte[] Vertices;
        /// <summary>Sondas: rejilla de luz ambiente (6 lados por 4 canales) para lo chico y para los monitos.</summary>
        public int Sx, Sy, Sz; public V3 Smin; public const float PasoSonda = 0.6f; public byte[] Sondas;
        readonly MallaI m; readonly IList<FocoI> focos; readonly V3 ambiente; readonly int rebotes, muestras; readonly bool paralelo;

        // geometría que tapa
        int nt; float[] ta, tb, tc; int[] tid; int[] nodos; float[] cajas; int nn; int[] orden;
        int[] panoDe; float[][] mapaF; float[] luzV;

        public HornoI(MallaI m, IList<FocoI> focos, V3 ambiente, V3 min, V3 max, int calidad, bool paralelo = true)
        {
            this.m = m; this.focos = focos; this.ambiente = ambiente; rebotes = calidad >= 2 ? 2 : 1; muestras = calidad >= 2 ? 96 : calidad == 1 ? 24 : 8; this.paralelo = paralelo; Smin = min + new V3(0.1f, 0.12f, 0.1f); V3 t = max - min; Sx = Math.Max(2, (int)(t.X / PasoSonda + 0.63f) + 1); Sy = Math.Max(2, (int)(t.Y / PasoSonda + 0.63f) + 1); Sz = Math.Max(2, (int)(t.Z / PasoSonda + 0.63f) + 1); Empacar(m, out Ancho, out Alto);
        }

        // ---------- mapa de luz: sitio de cada paño ----------
        /// <summary>Reparte los paños en el mapa y escribe sus uv en los vértices. Siempre da lo mismo para la misma malla.</summary>
        public static void Empacar(MallaI m, out int ancho, out int alto)
        {
            ancho = 512; List<PanoI> l = new List<PanoI>(m.Panos); int[] o = new int[l.Count]; for (int i = 0; i < o.Length; i++) o[i] = i; Array.Sort(o, (a, b) => { int d = l[b].Th.CompareTo(l[a].Th); if (d == 0) d = l[b].Tw.CompareTo(l[a].Tw); return d != 0 ? d : a.CompareTo(b); });
            int x = 4, y = 0, fila = 4; foreach (int i in o) { PanoI p = l[i]; if (p.Tw > ancho - 2) p.Tw = ancho - 2; int w = p.Tw + 2, h = p.Th + 2; if (x + w > ancho) { x = 0; y += fila; fila = 0; } p.Tx = x + 1; p.Ty = y + 1; x += w; fila = Math.Max(fila, h); } y += fila; alto = 64; while (alto < y) alto += 64;
            foreach (PanoI p in l)
            {
                if (p.Nu == 0) { Uv(m, p.V0, p, 0f, 0f, ancho, alto); Uv(m, p.V0 + 1, p, 0f, 1f, ancho, alto); Uv(m, p.V0 + 2, p, 1f, 1f, ancho, alto); Uv(m, p.V0 + 3, p, 1f, 0f, ancho, alto); }
                else for (int j = 0; j <= p.Nv; j++) for (int i = 0; i <= p.Nu; i++) Uv(m, p.V0 + j * (p.Nu + 1) + i, p, i / (float)p.Nu, j / (float)p.Nv, ancho, alto);
            }
        }
        static void Uv(MallaI m, int v, PanoI p, float a, float b, int w, int h) { m.V[v].Lu = (ushort)((p.Tx + 0.5f + a * (p.Tw - 1)) / w * 65535f + 0.5f); m.V[v].Lv = (ushort)((p.Ty + 0.5f + b * (p.Th - 1)) / h * 65535f + 0.5f); m.V[v].L = 0u; }

        // ---------- geometría ----------
        void Geometria()
        {
            nt = 0; for (int i = 0; i < m.Tapa.Count; i++) if (m.Tapa[i]) nt++; ta = new float[nt * 3]; tb = new float[nt * 3]; tc = new float[nt * 3]; tid = new int[nt]; int k = 0;
            for (int i = 0; i < m.Tapa.Count; i++) if (m.Tapa[i]) { VertI a = m.V[m.I[i * 3]], b = m.V[m.I[i * 3 + 1]], c = m.V[m.I[i * 3 + 2]]; ta[k * 3] = a.X; ta[k * 3 + 1] = a.Y; ta[k * 3 + 2] = a.Z; tb[k * 3] = b.X - a.X; tb[k * 3 + 1] = b.Y - a.Y; tb[k * 3 + 2] = b.Z - a.Z; tc[k * 3] = c.X - a.X; tc[k * 3 + 1] = c.Y - a.Y; tc[k * 3 + 2] = c.Z - a.Z; tid[k++] = i; }
            orden = new int[nt]; float[] cx = new float[nt * 3]; for (int i = 0; i < nt; i++) { orden[i] = i; for (int d = 0; d < 3; d++) cx[i * 3 + d] = ta[i * 3 + d] + (tb[i * 3 + d] + tc[i * 3 + d]) / 3f; }
            nodos = new int[Math.Max(4, nt * 4 + 8)]; cajas = new float[nodos.Length * 3 + 12]; nn = 0; if (nt > 0) Partir(0, nt, cx);
        }
        // nodo: cajas[n*6..], nodos[n*2] = primer triángulo o hijo derecho, nodos[n*2+1] = cantidad (0 = rama; hijo izquierdo = n + 1)
        int Partir(int de, int a, float[] cx)
        {
            int n = nn++; if (n * 6 + 6 > cajas.Length) Array.Resize(ref cajas, cajas.Length * 2); if (n * 2 + 2 > nodos.Length) Array.Resize(ref nodos, nodos.Length * 2); float[] b = { 1e9f, 1e9f, 1e9f, -1e9f, -1e9f, -1e9f }, q = { 1e9f, 1e9f, 1e9f, -1e9f, -1e9f, -1e9f };
            for (int i = de; i < a; i++) { int t = orden[i] * 3; for (int d = 0; d < 3; d++) { float p = ta[t + d], u = p + tb[t + d], v = p + tc[t + d]; b[d] = Math.Min(b[d], Math.Min(p, Math.Min(u, v))); b[d + 3] = Math.Max(b[d + 3], Math.Max(p, Math.Max(u, v))); q[d] = Math.Min(q[d], cx[t + d]); q[d + 3] = Math.Max(q[d + 3], cx[t + d]); } }
            for (int d = 0; d < 3; d++) { cajas[n * 6 + d] = b[d] - 1e-4f; cajas[n * 6 + 3 + d] = b[d + 3] + 1e-4f; } int eje = 0; for (int d = 1; d < 3; d++) if (q[d + 3] - q[d] > q[eje + 3] - q[eje]) eje = d;
            if (a - de <= 4 || q[eje + 3] - q[eje] < 1e-5f) { nodos[n * 2] = de; nodos[n * 2 + 1] = a - de; return n; }
            float corte = (q[eje] + q[eje + 3]) * 0.5f; int m0 = de; for (int i = de; i < a; i++) if (cx[orden[i] * 3 + eje] < corte) { int t = orden[i]; orden[i] = orden[m0]; orden[m0++] = t; } if (m0 == de || m0 == a) m0 = (de + a) / 2;
            Partir(de, m0, cx); int der = Partir(m0, a, cx); nodos[n * 2] = der; nodos[n * 2 + 1] = 0; return n;
        }
        /// <summary>Choque más cercano (o cualquiera antes de max si basta). Devuelve el triángulo de la malla o -1; atras = le pegó por atrás.</summary>
        int Rayo(float ox, float oy, float oz, float dx, float dy, float dz, float max, bool basta, out float dist, out float bu, out float bv, out bool atras, int[] pila)
        {
            dist = max; bu = bv = 0f; atras = false; if (nt == 0) return -1; int r = -1, sp = 0; pila[sp++] = 0; float ix = 1f / (Math.Abs(dx) < 1e-9f ? 1e-9f : dx), iy = 1f / (Math.Abs(dy) < 1e-9f ? 1e-9f : dy), iz = 1f / (Math.Abs(dz) < 1e-9f ? 1e-9f : dz);
            while (sp > 0)
            {
                int n = pila[--sp], c = n * 6; float x0 = (cajas[c] - ox) * ix, x1 = (cajas[c + 3] - ox) * ix, y0 = (cajas[c + 1] - oy) * iy, y1 = (cajas[c + 4] - oy) * iy, z0 = (cajas[c + 2] - oz) * iz, z1 = (cajas[c + 5] - oz) * iz; float t; if (x0 > x1) { t = x0; x0 = x1; x1 = t; } if (y0 > y1) { t = y0; y0 = y1; y1 = t; } if (z0 > z1) { t = z0; z0 = z1; z1 = t; }
                float cerca = x0 > y0 ? x0 : y0; if (z0 > cerca) cerca = z0; float lejos = x1 < y1 ? x1 : y1; if (z1 < lejos) lejos = z1; if (cerca > lejos || lejos < 0f || cerca > dist) continue; int cnt = nodos[n * 2 + 1]; if (cnt == 0) { pila[sp++] = nodos[n * 2]; pila[sp++] = n + 1; continue; }
                for (int i = nodos[n * 2], f = i + cnt; i < f; i++)
                {
                    int k = orden[i] * 3; float e1x = tb[k], e1y = tb[k + 1], e1z = tb[k + 2], e2x = tc[k], e2y = tc[k + 1], e2z = tc[k + 2], px = dy * e2z - dz * e2y, py = dz * e2x - dx * e2z, pz = dx * e2y - dy * e2x, det = e1x * px + e1y * py + e1z * pz; if (det > -1e-9f && det < 1e-9f) continue; float inv = 1f / det, sx = ox - ta[k], sy = oy - ta[k + 1], sz = oz - ta[k + 2], u = (sx * px + sy * py + sz * pz) * inv; if (u < 0f || u > 1f) continue; float qx = sy * e1z - sz * e1y, qy = sz * e1x - sx * e1z, qz = sx * e1y - sy * e1x, v = (dx * qx + dy * qy + dz * qz) * inv; if (v < 0f || u + v > 1f) continue; float d = (e2x * qx + e2y * qy + e2z * qz) * inv; if (d < 1e-4f || d >= dist) continue;
                    dist = d; bu = u; bv = v; r = tid[orden[i]]; atras = det < 0f; if (basta) return r;
                }
            }
            return r;
        }

        // ---------- luz ----------
        static uint Mez(uint s) { s ^= s << 13; s ^= s >> 17; s ^= s << 5; return s; }
        static float F(ref uint s) { s = Mez(s); return (s >> 8) * (1f / 16777216f); }
        /// <summary>Luz directa en un punto: r, g, b y segundo circuito.</summary>
        void Directa(V3 p, V3 n, int k, ref uint s, float[] o, int[] pila)
        {
            for (int f = 0; f < focos.Count; f++)
            {
                FocoI l = focos[f]; V3 d0 = l.C - p; float cn = MallaI.Punto(d0, n), alcance = l.Bolita ? l.Radio : l.U.Largo + l.V.Largo; if (cn < -alcance) continue; if (!l.Bolita && MallaI.Punto(d0, l.N) > alcance * 0.02f + 0.02f) continue; float max = Math.Max(l.R, Math.Max(l.G, l.B)), dist0 = d0.Largo, lu = l.U.Largo, lv = l.V.Largo; if (!l.Bolita) { float pu = Mate.Limitar(-MallaI.Punto(d0, l.U) / Math.Max(1e-6f, lu * lu), -1f, 1f), pv = Mate.Limitar(-MallaI.Punto(d0, l.V) / Math.Max(1e-6f, lv * lv), -1f, 1f); dist0 = (d0 + l.U * pu + l.V * pv).Largo; } float aprox = (l.Bolita ? max : max * l.U.Largo * l.V.Largo * 1.27f) / Math.Max(0.04f, dist0 * dist0); if (aprox < 0.006f) continue;
                int na = aprox < 0.03f ? 1 : aprox < 0.12f ? Math.Min(2, k) : k, nu = na, nv = na, hechas = 0; if (!l.Bolita && (lu > lv * 2f || lv > lu * 2f)) { int t = Math.Max(2, na * na); if (lu > lv) { nu = Math.Min(t, Math.Max(na, (int)Math.Sqrt(t * lu / Math.Max(0.01f, lv)))); nv = Math.Max(1, t / nu); } else { nv = Math.Min(t, Math.Max(na, (int)Math.Sqrt(t * lv / Math.Max(0.01f, lu)))); nu = Math.Max(1, t / nv); } } float suma = 0f; float ju = F(ref s), jv = F(ref s);
                for (int i = 0; i < nu; i++) for (int j = 0; j < nv; j++)
                    {
                        V3 q; float cl; if (l.Bolita) { float a = Mate.DosPI * (i + ju) / nu, z = 1f - 2f * (j + jv) / nv, w = (float)Math.Sqrt(Math.Max(0f, 1f - z * z)); q = l.C + new V3(Mate.Cos(a) * w, z, Mate.Sen(a) * w) * l.Radio; } else q = l.C + l.U * (2f * (i + ju) / nu - 1f) + l.V * (2f * (j + jv) / nv - 1f);
                        hechas++; V3 d = q - p; float r2 = d.X * d.X + d.Y * d.Y + d.Z * d.Z, r = (float)Math.Sqrt(r2); d = d * (1f / Math.Max(1e-4f, r)); float c = MallaI.Punto(d, n); if (c <= 0f) continue; if (l.Bolita) cl = 1f; else { cl = -MallaI.Punto(d, l.N); if (cl <= 0f) continue; }
                        float t, bu, bv; bool at; if (Rayo(p.X, p.Y, p.Z, d.X, d.Y, d.Z, r - 0.03f, true, out t, out bu, out bv, out at, pila) >= 0) continue; suma += l.Bolita ? c / Math.Max(0.05f, r2) : c * cl * 4f * l.U.Largo * l.V.Largo / (Mate.PI * Math.Max(0.05f, r2));
                    }
                suma /= Math.Max(1, hechas); if (suma <= 0f) continue; if (l.Circuito == 1) o[3] += suma * (l.R + l.G + l.B) / 3f; else { o[0] += suma * l.R; o[1] += suma * l.G; o[2] += suma * l.B; }
            }
        }
        /// <summary>Luz que llega rebotada, mirando lo ya cocinado.</summary>
        void Rebote(V3 p, V3 n, int rayos, ref uint s, float[] o, int[] pila)
        {
            V3 t = MallaI.Cruz(Math.Abs(n.Y) > 0.9f ? new V3(1, 0, 0) : new V3(0, 1, 0), n).Normal, b = MallaI.Cruz(n, t); float r = 0, g = 0, z = 0, w = 0; float giro = F(ref s), salto = F(ref s);
            for (int i = 0; i < rayos; i++)
            {
                float u1 = (i + salto) / rayos, a = Mate.DosPI * (i * 0.61803399f + giro), q = (float)Math.Sqrt(u1); V3 d = t * (q * Mate.Cos(a)) + b * (q * Mate.Sen(a)) + n * (float)Math.Sqrt(Math.Max(0f, 1f - u1)); float dist, bu, bv; bool at; int k = Rayo(p.X, p.Y, p.Z, d.X, d.Y, d.Z, 60f, false, out dist, out bu, out bv, out at, pila);
                if (k < 0) { r += ambiente.X; g += ambiente.Y; z += ambiente.Z; continue; } if (at) continue; int i0 = m.I[k * 3], i1 = m.I[k * 3 + 1], i2 = m.I[k * 3 + 2]; uint c = m.V[i0].C; float lr, lg, lb, l4; int pi = panoDe[k];
                if (pi >= 0) { PanoI pa = m.Panos[pi]; V3 h = p + d * dist - pa.A; float fu = Mate.Uno(MallaI.Punto(h, pa.U) / Math.Max(1e-6f, MallaI.Punto(pa.U, pa.U))), fv = Mate.Uno(MallaI.Punto(h, pa.V) / Math.Max(1e-6f, MallaI.Punto(pa.V, pa.V))); int tx = (int)(fu * (pa.Tw - 1) + 0.5f), ty = (int)(fv * (pa.Th - 1) + 0.5f), j = (ty * pa.Tw + tx) * 4; float[] mp = mapaF[pi]; lr = mp[j]; lg = mp[j + 1]; lb = mp[j + 2]; l4 = mp[j + 3]; }
                else { float b0 = 1f - bu - bv; i0 *= 4; i1 *= 4; i2 *= 4; lr = luzV[i0] * b0 + luzV[i1] * bu + luzV[i2] * bv; lg = luzV[i0 + 1] * b0 + luzV[i1 + 1] * bu + luzV[i2 + 1] * bv; lb = luzV[i0 + 2] * b0 + luzV[i1 + 2] * bu + luzV[i2 + 2] * bv; l4 = luzV[i0 + 3] * b0 + luzV[i1 + 3] * bu + luzV[i2 + 3] * bv; }
                float ar = tablaLin[c & 255], ag = tablaLin[c >> 8 & 255], ab = tablaLin[c >> 16 & 255]; r += lr * ar; g += lg * ag; z += lb * ab; w += l4 * (ar + ag + ab) * 0.3333f;
            }
            float inv = 1f / rayos; o[0] += r * inv; o[1] += g * inv; o[2] += z * inv; o[3] += w * inv;
        }
        static readonly float[] tablaLin = Tabla(); static float[] Tabla() { float[] t = new float[256]; for (int i = 0; i < 256; i++) { float v = i / 255f; t[i] = v <= 0.04045f ? v / 12.92f : (float)Math.Pow((v + 0.055f) / 1.055f, 2.4); } return t; }

        void Cada(int n, Action<int> a) { if (paralelo) Parallel.For(0, n, new ParallelOptions { MaxDegreeOfParallelism = Math.Max(1, Environment.ProcessorCount - 1) }, a); else for (int i = 0; i < n; i++) a(i); }
        [ThreadStatic] static int[] pilaH;
        static int[] Pila() { return pilaH ?? (pilaH = new int[128]); }

        /// <summary>Todo el trabajo. avance va de 0 a 1.</summary>
        public void Cocinar(Action<float> avance = null)
        {
            Geometria(); int np = m.Panos.Count, nv = m.Nv; panoDe = new int[m.Tapa.Count]; for (int i = 0; i < panoDe.Length; i++) panoDe[i] = -1; int[] deV = new int[nv]; for (int i = 0; i < nv; i++) deV[i] = -1; for (int i = 0; i < np; i++) { PanoI p = m.Panos[i]; int c = p.Nu == 0 ? 4 : (p.Nu + 1) * (p.Nv + 1); for (int k = 0; k < c; k++) deV[p.V0 + k] = i; } for (int i = 0; i < panoDe.Length; i++) panoDe[i] = deV[m.I[i * 3]];
            bool[] chico = new bool[nv]; for (int i = 0; i + 1 < m.Sondas.Count; i += 2) for (int v = m.Sondas[i]; v < m.Sondas[i + 1]; v++) chico[v] = true;
            mapaF = new float[np][]; float[][] directo = new float[np][]; luzV = new float[nv * 4]; float[] dirV = new float[nv * 4]; float pasos = 1f + rebotes;
            Cada(np, i => { PanoI p = m.Panos[i]; float[] f = new float[p.Tw * p.Th * 4], o = new float[4]; for (int y = 0; y < p.Th; y++) for (int x = 0; x < p.Tw; x++) { uint s = (uint)(i * 73856093 ^ (y * p.Tw + x) * 19349663) | 1u; s = Mez(Mez(s)); V3 q = Punto(p, x, y); Array.Clear(o, 0, 4); Directa(q, p.N, muestras >= 64 ? 4 : 3, ref s, o, Pila()); int j = (y * p.Tw + x) * 4; f[j] = o[0]; f[j + 1] = o[1]; f[j + 2] = o[2]; f[j + 3] = o[3]; } if (muestras >= 24) Suavizar(f, p.Tw, p.Th, 1); directo[i] = f; mapaF[i] = (float[])f.Clone(); });
            Cada(nv, v => { if (deV[v] >= 0 || chico[v] || m.V[v].C >> 24 > 12) return; uint s = Mez(Mez((uint)v * 2654435761u | 1u)); float[] o = new float[4]; VertI q = m.V[v]; V3 n = MallaI.Nor(q.N).Normal; Directa(new V3(q.X, q.Y, q.Z) + n * 0.012f, n, 3, ref s, o, Pila()); for (int c = 0; c < 4; c++) dirV[v * 4 + c] = luzV[v * 4 + c] = o[c]; }); if (avance != null) avance(1f / pasos);
            for (int b = 0; b < rebotes; b++)
            {
                float[][] nuevo = new float[np][]; float[] nv2 = new float[nv * 4]; int rayos = b == rebotes - 1 ? muestras : Math.Max(8, muestras / 3);
                Cada(np, i => { PanoI p = m.Panos[i]; float[] f = new float[p.Tw * p.Th * 4], o = new float[4]; for (int y = 0; y < p.Th; y++) for (int x = 0; x < p.Tw; x++) { uint s = Mez(Mez((uint)(i * 83492791 ^ (y * p.Tw + x) * 19349663) | 1u)); Array.Clear(o, 0, 4); Rebote(Punto(p, x, y), p.N, rayos, ref s, o, Pila()); int j = (y * p.Tw + x) * 4; f[j] = o[0]; f[j + 1] = o[1]; f[j + 2] = o[2]; f[j + 3] = o[3]; } Suavizar(f, p.Tw, p.Th, 2); for (int j = 0; j < f.Length; j++) f[j] += directo[i][j]; nuevo[i] = f; });
                Cada(nv, v => { if (deV[v] >= 0 || chico[v] || m.V[v].C >> 24 > 12) return; uint s = Mez(Mez((uint)v * 2246822519u | 1u)); float[] o = new float[4]; VertI q = m.V[v]; V3 n = MallaI.Nor(q.N).Normal; Rebote(new V3(q.X, q.Y, q.Z) + n * 0.012f, n, rayos, ref s, o, Pila()); for (int c = 0; c < 4; c++) nv2[v * 4 + c] = dirV[v * 4 + c] + o[c]; });
                mapaF = nuevo; luzV = nv2; if (avance != null) avance((2f + b) / pasos);
            }
            HacerSondas(); for (int v = 0; v < nv; v++) if (chico[v]) { VertI q = m.V[v]; V3 n = MallaI.Nor(q.N).Normal; float r, g, z, w; Sonda(Sondas, Sx, Sy, Sz, Smin, new V3(q.X, q.Y, q.Z) + n * 0.12f, n, out r, out g, out z, out w); luzV[v * 4] = r; luzV[v * 4 + 1] = g; luzV[v * 4 + 2] = z; luzV[v * 4 + 3] = w; }
            Mapa = new byte[Ancho * Alto * 4]; for (int i = 0; i < np; i++) { PanoI p = m.Panos[i]; for (int y = -1; y <= p.Th; y++) for (int x = -1; x <= p.Tw; x++) { int j = (Mate.Limitar(y, 0, p.Th - 1) * p.Tw + Mate.Limitar(x, 0, p.Tw - 1)) * 4, k = ((p.Ty + y) * Ancho + p.Tx + x) * 4; for (int c = 0; c < 4; c++) Mapa[k + c] = Cod(mapaF[i][j + c]); } }
            Vertices = new byte[nv * 4]; for (int v = 0; v < nv; v++) if (deV[v] < 0) for (int c = 0; c < 4; c++) Vertices[v * 4 + c] = Cod(luzV[v * 4 + c]);
        }
        /// <summary>Pega la luz por vértice en la malla.</summary>
        public static void Poner(MallaI m, byte[] vertices) { for (int v = 0; v < m.Nv; v++) { int j = v * 4; m.V[v].L = vertices[j] | (uint)vertices[j + 1] << 8 | (uint)vertices[j + 2] << 16 | (uint)vertices[j + 3] << 24; } }
        static byte Cod(float v) { return (byte)Mate.Limitar((int)(Math.Sqrt(Mate.Uno(v / Rango)) * 255f + 0.5f), 0, 255); }
        static V3 Punto(PanoI p, int x, int y) { float a = Mate.Limitar(x / (float)Math.Max(1, p.Tw - 1), 0.012f / Math.Max(0.05f, p.U.Largo), 1f - 0.012f / Math.Max(0.05f, p.U.Largo)), b = Mate.Limitar(y / (float)Math.Max(1, p.Th - 1), 0.012f / Math.Max(0.05f, p.V.Largo), 1f - 0.012f / Math.Max(0.05f, p.V.Largo)); return p.A + p.U * a + p.V * b + p.N * 0.012f; }
        static void Suavizar(float[] f, int w, int h, int veces)
        {
            float[] g = new float[f.Length]; for (int k = 0; k < veces; k++)
            {
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) for (int c = 0; c < 4; c++) { int j = (y * w + x) * 4 + c, a = (y * w + Math.Max(0, x - 1)) * 4 + c, b = (y * w + Math.Min(w - 1, x + 1)) * 4 + c; g[j] = f[j] * 0.5f + (f[a] + f[b]) * 0.25f; }
                for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) for (int c = 0; c < 4; c++) { int j = (y * w + x) * 4 + c, a = (Math.Max(0, y - 1) * w + x) * 4 + c, b = (Math.Min(h - 1, y + 1) * w + x) * 4 + c; f[j] = g[j] * 0.5f + (g[a] + g[b]) * 0.25f; }
            }
        }

        // ---------- sondas ----------
        static readonly V3[] Lados = { new V3(1, 0, 0), new V3(-1, 0, 0), new V3(0, 1, 0), new V3(0, -1, 0), new V3(0, 0, 1), new V3(0, 0, -1) };
        void HacerSondas()
        {
            int n = Sx * Sy * Sz; float[] f = new float[n * 24]; bool[] mala = new bool[n];
            Cada(n, i =>
            {
                int x = i % Sx, y = i / Sx % Sy, z = i / Sx / Sy; V3 p = Smin + new V3(x, y, z) * PasoSonda; int[] pila = Pila(); int atras = 0; for (int k = 0; k < 14; k++) { float d, u, v; bool at; V2 h = Mate.Dir(k * 2.4f); float yy = 1f - (k + 0.5f) / 7f, w = (float)Math.Sqrt(Math.Max(0f, 1f - yy * yy)); if (Rayo(p.X, p.Y, p.Z, h.X * w, yy, h.Z * w, 60f, false, out d, out u, out v, out at, pila) >= 0 && at) atras++; } if (atras > 4) { mala[i] = true; return; }
                float[] o = new float[4]; for (int l = 0; l < 6; l++) { uint s = Mez(Mez((uint)(i * 6 + l) * 2654435761u | 1u)); Array.Clear(o, 0, 4); Directa(p, Lados[l], 2, ref s, o, pila); Rebote(p, Lados[l], Math.Max(16, muestras / 2), ref s, o, pila); for (int c = 0; c < 4; c++) f[i * 24 + l * 4 + c] = o[c]; }
            });
            for (int v = 0; v < 3; v++) { bool[] antes = (bool[])mala.Clone(); for (int i = 0; i < n; i++) if (antes[i]) { int x = i % Sx, y = i / Sx % Sy, z = i / Sx / Sy, c = 0; float[] t = new float[24]; for (int a = -1; a <= 1; a++) for (int b = -1; b <= 1; b++) for (int d = -1; d <= 1; d++) { int xx = x + a, yy = y + b, zz = z + d; if (xx < 0 || yy < 0 || zz < 0 || xx >= Sx || yy >= Sy || zz >= Sz) continue; int j = (zz * Sy + yy) * Sx + xx; if (antes[j]) continue; c++; for (int k = 0; k < 24; k++) t[k] += f[j * 24 + k]; } if (c > 0) { for (int k = 0; k < 24; k++) f[i * 24 + k] = t[k] / c; mala[i] = false; } } }
            Sondas = new byte[n * 24]; for (int i = 0; i < f.Length; i++) Sondas[i] = Cod(f[i]);
        }
        /// <summary>Luz (lineal) en un punto cualquiera mirando hacia n, sacada de las sondas. w = segundo circuito.</summary>
        public static void Sonda(byte[] s, int sx, int sy, int sz, V3 min, V3 p, V3 n, out float r, out float g, out float b, out float w)
        {
            float fx = Mate.Limitar((p.X - min.X) / PasoSonda, 0f, sx - 1.001f), fy = Mate.Limitar((p.Y - min.Y) / PasoSonda, 0f, sy - 1.001f), fz = Mate.Limitar((p.Z - min.Z) / PasoSonda, 0f, sz - 1.001f); int x = (int)fx, y = (int)fy, z = (int)fz; fx -= x; fy -= y; fz -= z; r = g = b = w = 0f; float ax = n.X * n.X, ay = n.Y * n.Y, az = n.Z * n.Z; int lx = n.X >= 0f ? 0 : 1, ly = n.Y >= 0f ? 2 : 3, lz = n.Z >= 0f ? 4 : 5;
            for (int k = 0; k < 8; k++) { int a = k & 1, c = k >> 1 & 1, d = k >> 2; float q = (a == 1 ? fx : 1f - fx) * (c == 1 ? fy : 1f - fy) * (d == 1 ? fz : 1f - fz); if (q <= 0f) continue; int i = (((z + d) * sy + y + c) * sx + x + a) * 24; Suma(s, i + lx * 4, q * ax, ref r, ref g, ref b, ref w); Suma(s, i + ly * 4, q * ay, ref r, ref g, ref b, ref w); Suma(s, i + lz * 4, q * az, ref r, ref g, ref b, ref w); }
        }
        static void Suma(byte[] s, int i, float q, ref float r, ref float g, ref float b, ref float w) { float k = Rango / 65025f * q; r += s[i] * s[i] * k; g += s[i + 1] * s[i + 1] * k; b += s[i + 2] * s[i + 2] * k; w += s[i + 3] * s[i + 3] * k; }
    }
}
