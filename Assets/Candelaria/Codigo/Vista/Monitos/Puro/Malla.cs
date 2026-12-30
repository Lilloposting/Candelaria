using System;
using System.Collections.Generic;

namespace Cande.Puro
{
    public struct UV4 { public float U, V, S, T; public UV4(float u, float v, float s = 0f, float t = 0f) { U = u; V = v; S = s; T = t; } }

    /// <summary>Malla en arreglos simples, con hasta tres huesos por vertice y dos partes: Liso (ojos, ropa, objetos) y Pelo (lo que lleva capas).
    /// Color.A y UV4 significan: Liso -> A = cuanto brilla sola, UV = atlas, S = lustre. Pelo -> A = largo del pelo 0..1, UV = textura de mechones, S = cuanto se peina hacia T (tangente), T = sombra.</summary>
    public sealed class Malla
    {
        public readonly List<V3> P = new List<V3>(), N = new List<V3>(), Tan = new List<V3>();
        public readonly List<Tinte> C = new List<Tinte>(); public readonly List<UV4> U = new List<UV4>();
        public readonly List<byte> B0 = new List<byte>(), B1 = new List<byte>(), B2 = new List<byte>(); public readonly List<float> W = new List<float>(), W2 = new List<float>();
        public readonly List<int> Liso = new List<int>(), Pelo = new List<int>();
        public int Vertices { get { return P.Count; } }

        // ---- pincel: lo que se aplica a cada vertice nuevo ----
        public bool EsPelo; public Tinte Color = new Tinte(1f, 1f, 1f, 0f); public float Brillo, Lustre; public UV4 Celda = Atlas.Blanco;
        public float Largo = 1f, Peine = 0.35f, Sombra = 1f; public V3 HaciaPeine = new V3(0f, -1f, 0f);
        public int Hueso; public Func<V3, Peso> Pesar; public Func<V3, V3, Tinte> Pintar;   // posicion y normal en el modelo -> color (A incluido)
        public V3 Pos = new V3(0f, 0f, 0f), Esc = new V3(1f, 1f, 1f); public Q4 Rot = Q4.Id;
        /// <summary>Metros que cubre una vuelta de la textura de mechones.</summary>
        public const float Azulejo = 0.24f;
        /// <summary>Divide la cantidad de lados y subdivisiones: 1 cerca, 0.55 lejos.</summary>
        public float Detalle = 1f;
        public int Div(int n, int min = 3) { return Math.Max(min, (int)Math.Round(n * Detalle)); }

        public Malla Liza(Tinte c, int hueso, float brillo = 0f, float lustre = 0f) { EsPelo = false; Color = c; Hueso = hueso; Pesar = null; Pintar = null; Brillo = brillo; Lustre = lustre; Celda = Atlas.Blanco; Pos = new V3(0f, 0f, 0f); Rot = Q4.Id; Esc = new V3(1f, 1f, 1f); return this; }
        public Malla Peluda(Tinte c, int hueso, float largo = 1f, float peine = 0.35f) { EsPelo = true; Color = c; Hueso = hueso; Pesar = null; Pintar = null; Largo = largo; Peine = peine; Sombra = 1f; HaciaPeine = new V3(0f, -1f, 0f); Pos = new V3(0f, 0f, 0f); Rot = Q4.Id; Esc = new V3(1f, 1f, 1f); return this; }
        public Malla En(V3 p) { Pos = p; return this; }
        public Malla En(float x, float y, float z) { Pos = new V3(x, y, z); return this; }
        public Malla Girada(Q4 q) { Rot = q; return this; }
        public Malla Girada(float gx, float gy, float gz) { Rot = Q4.Euler(gx * G.Rad, gy * G.Rad, gz * G.Rad); return this; }

        // marco de base: permite dibujar una cosa completa (un vaso, un celular) en cualquier parte, pegada a un hueso
        V3 bp = new V3(0f, 0f, 0f); Q4 br = Q4.Id; float be = 1f; int fijo = -1;
        public void Base(V3 p, Q4 q, float escala = 1f, int hueso = -1) { bp = p; br = q; be = escala; fijo = hueso; }
        /// <summary>Un marco dentro del marco actual; Fuera vuelve al de antes.</summary>
        public void Dentro(V3 p, Q4 q, float escala = 1f) { ap = bp; ar = br; ae = be; bp = bp + br.Rotar(p * be); br = br * q; be *= escala; }
        public void Fuera() { bp = ap; br = ar; be = ae; }
        V3 ap; Q4 ar = Q4.Id; float ae = 1f;
        public void SinBase() { Base(new V3(0f, 0f, 0f), Q4.Id); }
        public V3 AlModelo(V3 p) { return bp + br.Rotar((Pos + Rot.Rotar(G.Por(p, Esc))) * be); }
        public int Vert(V3 p, V3 n, float u, float v)
        {
            V3 q = AlModelo(p), m = G.Uni(br.Rotar(Rot.Rotar(new V3(n.X / Esc.X, n.Y / Esc.Y, n.Z / Esc.Z))), new V3(0f, 1f, 0f));
            Tinte c = Pintar != null ? Pintar(q, m) : Color;
            P.Add(q); N.Add(m);
            if (EsPelo)
            {
                if (Pintar == null) c.A = Largo;
                V3 t = HaciaPeine - m * G.Punto(HaciaPeine, m); Tan.Add(t.Largo > 0.05f ? t.Normal : new V3(m.Y, -m.X, 0f) * 0.02f + new V3(0f, 0f, -1f) * 0.02f);
                U.Add(new UV4(u, v, Peine, Sombra));
            }
            else { if (Pintar == null) c.A = Brillo; Tan.Add(new V3(1f, 0f, 0f)); U.Add(new UV4(Celda.U + (Celda.S - Celda.U) * u, Celda.V + (Celda.T - Celda.V) * v, Lustre, 0f)); }
            C.Add(c);
            Peso w = fijo >= 0 ? new Peso(fijo) : Pesar != null ? Pesar(q) : new Peso(Hueso); B0.Add((byte)w.A); B1.Add((byte)w.B); W.Add(w.W); B2.Add((byte)w.C); W2.Add(w.WC);
            return P.Count - 1;
        }
        /// <summary>Agrega el triangulo orientado segun las normales de sus vertices (en Unity el frente es Cruz(b-a, c-a)).</summary>
        public void Tri(int a, int b, int c)
        {
            V3 f = G.Cruz(P[b] - P[a], P[c] - P[a]); if (G.Abs(f.X) + G.Abs(f.Y) + G.Abs(f.Z) < 1e-12f) return;
            List<int> l = EsPelo ? Pelo : Liso; if (G.Punto(f, N[a] + N[b] + N[c]) < 0f) { int t = b; b = c; c = t; }
            l.Add(a); l.Add(b); l.Add(c);
        }
        public void Cuad(int a, int b, int c, int d) { Tri(a, b, c); Tri(a, c, d); }

        // ---------- formas ----------
        static readonly V3[] Cara = { new V3(1, 0, 0), new V3(-1, 0, 0), new V3(0, 1, 0), new V3(0, -1, 0), new V3(0, 0, 1), new V3(0, 0, -1) };
        /// <summary>Superficie cerrada hecha desde un cubo inflado (sin polos): f recibe una direccion unitaria y entrega el punto local. filtro descarta caras; abre deja una abertura vertical derecha por delante (0..1 del ancho).</summary>
        public void Superficie(int n, Func<V3, V3> f, float tam, Func<V3, bool> filtro = null, float abre = 0f)
        {
            n = Div(n, 2); int[] ids = new int[(n + 1) * (n + 1)];
            for (int k = 0; k < 6; k++)
            {
                V3 w = Cara[k], u = k < 2 ? new V3(0, 0, 1) : new V3(1, 0, 0), v = G.Cruz(w, u);
                float ou = G.Azar(k * 7 + 3), ov = G.Azar(k * 11 + 5), rep = tam * 1.5f / Azulejo;
                for (int i = 0; i <= n; i++) for (int j = 0; j <= n; j++)
                    {
                        // la tangente reparte mejor los puntos en la esfera
                        float a = (float)Math.Tan((i / (float)n * 2f - 1f) * Mate.PI * 0.25f), b = (float)Math.Tan((j / (float)n * 2f - 1f) * Mate.PI * 0.25f);
                        V3 d = (w + u * a + v * b).Normal, p = f(d); V3 t1 = (G.Abs(d.Y) < 0.9f ? G.Cruz(d, new V3(0, 1, 0)) : G.Cruz(d, new V3(1, 0, 0))).Normal, t2 = G.Cruz(d, t1); const float e = 0.012f;
                        V3 nn = G.Cruz(f((d + t1 * e).Normal) - f((d - t1 * e).Normal), f((d + t2 * e).Normal) - f((d - t2 * e).Normal)); nn = G.Uni(nn, d); if (G.Punto(nn, d) < 0f) nn = nn * -1f;
                        if (EsPelo) ids[i * (n + 1) + j] = Vert(p, nn, ou + i / (float)n * rep, ov + j / (float)n * rep); else ids[i * (n + 1) + j] = Vert(p, nn, k == 4 ? 1f - i / (float)n : i / (float)n, k == 5 ? 1f - j / (float)n : j / (float)n);   // el dibujo queda al derecho visto de frente y de atras
                    }
                for (int i = 0; i < n; i++) for (int j = 0; j < n; j++)
                    {
                        int a = ids[i * (n + 1) + j], b = ids[(i + 1) * (n + 1) + j], c = ids[(i + 1) * (n + 1) + j + 1], d = ids[i * (n + 1) + j + 1];
                        if (abre > 0f && k == 4 && G.Abs((i + 0.5f) / n * 2f - 1f) < abre) continue;
                        if (filtro != null && !(filtro(P[a]) && filtro(P[b]) && filtro(P[c]) && filtro(P[d]))) continue;
                        Cuad(a, b, c, d);
                    }
            }
        }
        public void Bola(int n, float rx, float ry, float rz) { Superficie(n, d => new V3(d.X * rx, d.Y * ry, d.Z * rz), Math.Max(rx, Math.Max(ry, rz))); }
        public void Bola(int n, float r) { Bola(n, r, r, r); }
        /// <summary>Caja de bordes redondos. k: 2 es una bola, 8 casi una caja.</summary>
        public void Caja(int n, float x, float y, float z, float k = 5f)
        {
            float hx = x * 0.5f, hy = y * 0.5f, hz = z * 0.5f;
            Superficie(n, d => { float m = G.Pot(G.Pot(G.Abs(d.X), k) + G.Pot(G.Abs(d.Y), k) + G.Pot(G.Abs(d.Z), k), -1f / k); return new V3(d.X * m * hx, d.Y * m * hy, d.Z * m * hz); }, Math.Max(hx, Math.Max(hy, hz)));
        }
        /// <summary>Caja de caras planas, 24 vertices. La cara +Z usa la celda del atlas; las demas quedan lisas.</summary>
        public void Bloque(float x, float y, float z, bool todas = false)
        {
            float hx = x * 0.5f, hy = y * 0.5f, hz = z * 0.5f; UV4 cel = Celda;
            for (int k = 0; k < 6; k++)
            {
                V3 w = Cara[k], arriba = k == 2 || k == 3 ? new V3(0, 0, k == 2 ? 1 : -1) : new V3(0, 1, 0), lado = G.Cruz(arriba, w); Celda = todas || k == 4 ? cel : Atlas.Blanco;
                V3 c = new V3(w.X * hx, w.Y * hy, w.Z * hz), a = new V3(lado.X * hx, lado.Y * hy, lado.Z * hz), b = new V3(arriba.X * hx, arriba.Y * hy, arriba.Z * hz);
                Cuad(Vert(c - a - b, w, 1f, 0f), Vert(c + a - b, w, 0f, 0f), Vert(c + a + b, w, 0f, 1f), Vert(c - a + b, w, 1f, 1f));
            }
            Celda = cel;
        }
        /// <summary>Perfil (radio, altura) girado en torno a Y.</summary>
        public void Torno(int lados, params float[] ry)
        {
            lados = Div(lados, 5); int n = ry.Length / 2; float largo = 0f; int[] antes = null;
            for (int i = 0; i < n - 1; i++)
            {
                float r0 = ry[i * 2], y0 = ry[i * 2 + 1], r1 = ry[i * 2 + 2], y1 = ry[i * 2 + 3], dr = r1 - r0, dy = y1 - y0, l = G.Raiz(dr * dr + dy * dy); if (l < 1e-6f) continue;
                int[] a = new int[lados + 1], b = new int[lados + 1]; float nr = dy / l, ny = -dr / l;
                for (int k = 0; k <= lados; k++)
                {
                    float ang = k / (float)lados * Mate.DosPI, s = Mate.Sen(ang), c = Mate.Cos(ang); V3 nn = new V3(s * nr, ny, c * nr);
                    float u = EsPelo ? k / (float)lados * Math.Max(1f, (float)Math.Round(Math.Max(r0, r1) * Mate.DosPI / Azulejo)) : k / (float)lados;
                    a[k] = Vert(new V3(s * r0, y0, c * r0), nn, u, EsPelo ? largo / Azulejo : i / (float)(n - 1)); b[k] = Vert(new V3(s * r1, y1, c * r1), nn, u, EsPelo ? (largo + l) / Azulejo : (i + 1) / (float)(n - 1));
                }
                for (int k = 0; k < lados; k++) Cuad(a[k], a[k + 1], b[k + 1], b[k]);
                // suaviza la union cuando el quiebre es leve
                if (antes != null) for (int k = 0; k <= lados; k++) { V3 x = N[antes[k]], y = N[a[k]]; if (G.Punto(x, y) > 0.6f) { V3 m = (x + y).Normal; N[antes[k]] = m; N[a[k]] = m; } }
                antes = b; largo += l;
            }
        }
        /// <summary>Tubo por puntos, con radio por punto y puntas redondas opcionales. aplasta: escala del radio en el eje lateral.</summary>
        public void Tubo(int lados, IList<V3> pts, Func<float, float> radio, bool puntas = true, float aplasta = 1f)
        {
            lados = Div(lados, 4); int n = pts.Count; float total = 0f; for (int i = 1; i < n; i++) total += V3.Dist(pts[i], pts[i - 1]);
            V3 tan = (pts[1] - pts[0]).Normal, lado = G.Abs(tan.Y) > 0.7f ? new V3(1f, 0f, 0f) : new V3(0f, 1f, 0f); lado = (lado - tan * G.Punto(lado, tan)).Normal;
            List<int[]> anillos = new List<int[]>(); float s = 0f, vuelta = Math.Max(1f, (float)Math.Round(radio(0.5f) * Mate.DosPI / Azulejo));
            int cap = puntas ? Div(3, 2) : 0; float r0 = radio(0f), r1 = radio(1f);
            for (int c = 0; c < cap; c++) { float a = (1f - c / (float)cap) * Mate.PI * 0.5f; anillos.Add(Anillo(lados, pts[0] - tan * (Mate.Sen(a) * r0), tan, lado, Mate.Cos(a) * r0 + 1e-4f, aplasta, -Mate.Sen(a), Mate.Cos(a), -Mate.Sen(a) * r0 / Azulejo, vuelta, 0f)); }
            for (int i = 0; i < n; i++)
            {
                if (i > 0) s += V3.Dist(pts[i], pts[i - 1]);
                V3 t = i == 0 ? tan : i == n - 1 ? (pts[i] - pts[i - 1]).Normal : ((pts[i + 1] - pts[i]).Normal + (pts[i] - pts[i - 1]).Normal).Normal; if (t.Largo < 0.5f) t = tan;
                lado = (lado - t * G.Punto(lado, t)).Normal; tan = t; float k = total > 0f ? s / total : 0f, d = (radio(Mate.Uno(k + 0.04f)) - radio(Mate.Uno(k - 0.04f))) / Math.Max(1e-4f, total * 0.08f);
                float nl = 1f / G.Raiz(1f + d * d); anillos.Add(Anillo(lados, pts[i], t, lado, radio(k), aplasta, -d * nl, nl, s / Azulejo, vuelta, k));
            }
            for (int c = 1; c <= cap; c++) { float a = c / (float)cap * Mate.PI * 0.5f; anillos.Add(Anillo(lados, pts[n - 1] + tan * (Mate.Sen(a) * r1), tan, lado, Mate.Cos(a) * r1 + 1e-4f, aplasta, Mate.Sen(a), Mate.Cos(a), (s + Mate.Sen(a) * r1) / Azulejo, vuelta, 1f)); }
            for (int i = 0; i < anillos.Count - 1; i++) for (int k = 0; k < lados; k++) Cuad(anillos[i][k], anillos[i][k + 1], anillos[i + 1][k + 1], anillos[i + 1][k]);
        }
        int[] Anillo(int lados, V3 c, V3 t, V3 lado, float r, float aplasta, float nt, float nr, float v, float vuelta, float k)
        {
            V3 b = G.Cruz(t, lado); int[] a = new int[lados + 1];
            for (int i = 0; i <= lados; i++) { float g = i / (float)lados * Mate.DosPI, x = Mate.Cos(g), y = Mate.Sen(g); V3 d = lado * (x * aplasta) + b * y; a[i] = Vert(c + d * r, (lado * (x / Math.Max(0.05f, aplasta)) + b * y).Normal * nr + t * nt, EsPelo ? i / (float)lados * vuelta : i / (float)lados, EsPelo ? v : k); }
            return a;
        }
        public void Tubo(int lados, V3 a, V3 b, float r0, float r1, bool puntas = true, int cortes = 2) { V3[] p = new V3[cortes]; for (int i = 0; i < cortes; i++) p[i] = V3.Mezcla(a, b, i / (float)(cortes - 1)); Tubo(lados, p, t => r0 + (r1 - r0) * t, puntas); }
        /// <summary>Curva suave por tres puntos.</summary>
        public static V3[] Arco(V3 a, V3 m, V3 b, int n) { V3[] p = new V3[n]; for (int i = 0; i < n; i++) { float t = i / (float)(n - 1), u = 1f - t; p[i] = a * (u * u) + m * (2f * u * t) + b * (t * t); } return p; }
        public void Toro(int lados, int gajos, float R, float r, float desde = 0f, float hasta = 1f)
        {
            gajos = Div(gajos, 6); int n = gajos + 1; V3[] p = new V3[n]; for (int i = 0; i < n; i++) { float a = (desde + (hasta - desde) * i / gajos) * Mate.DosPI; p[i] = new V3(Mate.Sen(a) * R, 0f, Mate.Cos(a) * R); }
            Tubo(lados, p, t => r, hasta - desde < 0.999f);
        }
        /// <summary>Casquete de esfera con el polo en +Z, desde a0 hasta a1 radianes. plano: la celda del atlas se proyecta de frente.</summary>
        public void Casquete(int anillos, int lados, float r, float a0, float a1, bool plano = false)
        {
            anillos = Div(anillos, 2); lados = Div(lados, 6); int[] id = new int[(anillos + 1) * (lados + 1)];
            for (int i = 0; i <= anillos; i++) for (int j = 0; j <= lados; j++)
                {
                    float a = a0 + (a1 - a0) * i / anillos, b = j / (float)lados * Mate.DosPI, s = Mate.Sen(a); V3 d = new V3(s * Mate.Cos(b), s * Mate.Sen(b), Mate.Cos(a));
                    float k = Math.Min(1f, s) * (a > Mate.PI * 0.5f ? 1f : 1f); id[i * (lados + 1) + j] = plano ? Vert(d * r, d, 0.5f - 0.5f * Mate.Cos(b) * k, 0.5f + 0.5f * Mate.Sen(b) * k) : Vert(d * r, d, j / (float)lados, i / (float)anillos);
                }
            for (int i = 0; i < anillos; i++) for (int j = 0; j < lados; j++) Cuad(id[i * (lados + 1) + j], id[i * (lados + 1) + j + 1], id[(i + 1) * (lados + 1) + j + 1], id[(i + 1) * (lados + 1) + j]);
        }
        /// <summary>Tela o lamina: rejilla f(u,v). Se ve por los dos lados porque el shader liso no descarta caras.</summary>
        public void Lamina(int nu, int nv, Func<float, float, V3> f, Func<float, float, bool> hay = null)
        {
            nu = Div(nu, 1); nv = Div(nv, 1); int[] id = new int[(nu + 1) * (nv + 1)];
            for (int i = 0; i <= nu; i++) for (int j = 0; j <= nv; j++)
                {
                    float u = i / (float)nu, v = j / (float)nv; const float e = 0.01f; V3 n = G.Cruz(f(u + e, v) - f(u - e, v), f(u, v + e) - f(u, v - e)); n = G.Uni(n, new V3(0, 1, 0));
                    id[i * (nv + 1) + j] = Vert(f(u, v), n, EsPelo ? u : u, v);
                }
            for (int i = 0; i < nu; i++) for (int j = 0; j < nv; j++) { if (hay != null && !hay((i + 0.5f) / nu, (j + 0.5f) / nv)) continue; Cuad(id[i * (nv + 1) + j], id[(i + 1) * (nv + 1) + j], id[(i + 1) * (nv + 1) + j + 1], id[i * (nv + 1) + j + 1]); }
        }
        /// <summary>Cartel plano mirando a +Z, con la celda del atlas al derecho.</summary>
        public void Cartel(float w, float h) { V3 n = new V3(0, 0, 1); Cuad(Vert(new V3(w * 0.5f, -h * 0.5f, 0), n, 0f, 0f), Vert(new V3(-w * 0.5f, -h * 0.5f, 0), n, 1f, 0f), Vert(new V3(-w * 0.5f, h * 0.5f, 0), n, 1f, 1f), Vert(new V3(w * 0.5f, h * 0.5f, 0), n, 0f, 1f)); }
        /// <summary>Contorno plano (x,y) con espesor en Z. Los puntos van en orden; sirve para siluetas convexas o en estrella respecto al centro.</summary>
        public void Perfil(float z, params float[] xy)
        {
            int n = xy.Length / 2; float h = z * 0.5f, cx = 0f, cy = 0f; for (int i = 0; i < n; i++) { cx += xy[i * 2]; cy += xy[i * 2 + 1]; } cx /= n; cy /= n;
            for (int s = -1; s <= 1; s += 2)
            {
                V3 nn = new V3(0, 0, s); int c = Vert(new V3(cx, cy, h * s), nn, 0.5f, 0.5f); int[] a = new int[n]; for (int i = 0; i < n; i++) a[i] = Vert(new V3(xy[i * 2], xy[i * 2 + 1], h * s), nn, 0.5f, 0.5f);
                for (int i = 0; i < n; i++) Tri(c, a[i], a[(i + 1) % n]);
            }
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n; V3 a = new V3(xy[i * 2], xy[i * 2 + 1], 0), b = new V3(xy[j * 2], xy[j * 2 + 1], 0), nn = G.Cruz(b - a, new V3(0, 0, 1)); nn = G.Uni(nn, new V3(0, 1, 0)); if (G.Punto(nn, (a + b) * 0.5f - new V3(cx, cy, 0)) < 0f) nn = nn * -1f;
                V3 q = new V3(0, 0, h); Cuad(Vert(a - q, nn, 0.5f, 0.5f), Vert(b - q, nn, 0.5f, 0.5f), Vert(b + q, nn, 0.5f, 0.5f), Vert(a + q, nn, 0.5f, 0.5f));
            }
        }

        /// <summary>Devuelve el primer problema encontrado, o null si la malla esta sana.</summary>
        public string Revisar(int huesos)
        {
            int n = P.Count; if (n == 0) return "vacia"; if (n > 65000) return "demasiados vertices: " + n;
            if (N.Count != n || C.Count != n || U.Count != n || B0.Count != n || B1.Count != n || W.Count != n || Tan.Count != n) return "arreglos de distinto largo";
            for (int i = 0; i < n; i++)
            {
                if (!Bien(P[i]) || !Bien(N[i]) || !Bien(Tan[i])) return "numero invalido en el vertice " + i; if (P[i].Largo > 12f) return "vertice perdido: " + P[i];
                if (G.Abs(N[i].Largo - 1f) > 0.02f) return "normal sin largo 1 en " + i; if (B0[i] >= huesos || B1[i] >= huesos || B2[i] >= huesos) return "hueso fuera de rango"; if (!(W[i] >= 0f && W[i] <= 1f && W2[i] >= 0f && W2[i] <= 1f)) return "peso malo " + W[i];
            }
            foreach (int i in Liso) if (i < 0 || i >= n) return "indice malo"; foreach (int i in Pelo) if (i < 0 || i >= n) return "indice malo"; return null;
        }
        static bool Bien(V3 v) { return !(float.IsNaN(v.X + v.Y + v.Z) || float.IsInfinity(v.X + v.Y + v.Z)); }
    }

    /// <summary>A pesa W y B el resto; C (opcional) se lleva WC del total antes de repartir.</summary>
    public struct Peso
    {
        public int A, B, C; public float W, WC;
        public Peso(int a) { A = a; B = a; C = a; W = 1f; WC = 0f; }
        public Peso(int a, int b, float w) { A = a; B = b; C = a; W = Mate.Uno(w); WC = 0f; }
        public Peso(int a, int b, float w, int c, float wc) { A = a; B = b; C = c; W = Mate.Uno(w); WC = Mate.Uno(wc); }
    }
}
