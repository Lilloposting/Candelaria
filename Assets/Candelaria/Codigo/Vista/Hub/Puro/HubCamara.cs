using System;

namespace Cande.Previa
{
    /// <summary>Cómo se alumbra una foto. Colores 0xRRGGBB; la luz principal hace sombra.</summary>
    public struct LuzFoto
    {
        public V3 Desde; public uint Sol, Cielo, Piso; public float Fuerza, Relleno;
        public static LuzFoto De(float x, float y, float z, uint sol, float fuerza, uint cielo, uint piso, float relleno) { return new LuzFoto { Desde = new V3(x, y, z).Normal, Sol = sol, Fuerza = fuerza, Cielo = cielo, Piso = piso, Relleno = relleno }; }
    }

    /// <summary>
    /// Una cámara de fotos en CPU: dibuja una MallaHub con sombra y profundidad y la deja en un pedazo del atlas. Así las fotos del muro son escenas en 3D
    /// sin gastar una cámara de Unity, y se ven igual en el visor. Sirve en otro hilo.
    /// </summary>
    public sealed class CamaraHub
    {
        const int Finas = 2, LadoSombra = 320; readonly float[] sombra = new float[LadoSombra * LadoSombra]; float[] prof = new float[0], sx = new float[0], sy = new float[0], sw = new float[0]; int[] cual = new int[0]; readonly byte[][] capas; static readonly float[] lin = Tabla();
        /// <summary>capas: las mismas de TexturasHub, o null para colores lisos.</summary>
        public CamaraHub(byte[][] capas) { this.capas = capas; }
        static float[] Tabla() { float[] t = new float[256]; for (int i = 0; i < 256; i++) { float c = i / 255f; t[i] = c <= 0.04045f ? c / 12.92f : (float)Math.Pow((c + 0.055f) / 1.055f, 2.4f); } return t; }
        static V3 Lin(uint rgb) { return new V3(lin[rgb >> 16 & 255], lin[rgb >> 8 & 255], lin[rgb & 255]); }
        static byte Gama(float v) { v = v <= 0f ? 0f : v >= 1f ? 1f : v <= 0.0031308f ? v * 12.92f : 1.055f * (float)Math.Pow(v, 1f / 2.4f) - 0.055f; return (byte)(v * 255f + 0.5f); }
        static V3 Nor(uint n) { return new V3((sbyte)(n & 255), (sbyte)(n >> 8 & 255), (sbyte)(n >> 16 & 255)) * (1f / 127f); }
        static float Punto(V3 a, V3 b) { return a.X * b.X + a.Y * b.Y + a.Z * b.Z; }

        public void Sacar(MallaHub m, V3 ojo, V3 mira, float fov, LuzFoto l, byte[] r, int rx, int ry, int w, int h, int ancho, int alto)
        {
            Sombrear(m, l.Desde, mira); int W = w * Finas, H = h * Finas, n = W * H; if (prof.Length < n) { prof = new float[n]; cual = new int[n]; } for (int i = 0; i < n; i++) { prof[i] = 0f; cual[i] = -1; }
            V3 ade = (mira - ojo).Normal, der = MallaHub.Cruz(new V3(0, 1, 0), ade).Normal, arr = MallaHub.Cruz(ade, der); float f = H * 0.5f / (float)Math.Tan(fov * Mate.PI / 360f); if (sx.Length < m.Nv) { sx = new float[m.Nv]; sy = new float[m.Nv]; sw = new float[m.Nv]; }
            for (int i = 0; i < m.Nv; i++) { V3 d = new V3(m.V[i].X, m.V[i].Y, m.V[i].Z) - ojo; float z = Punto(d, ade); sw[i] = z; if (z < 0.05f) continue; sx[i] = W * 0.5f + Punto(d, der) * f / z; sy[i] = H * 0.5f - Punto(d, arr) * f / z; }
            for (int t = 0; t < m.Ni; t += 3)
            {
                int a = m.I[t], b = m.I[t + 1], c = m.I[t + 2]; if (sw[a] < 0.05f || sw[b] < 0.05f || sw[c] < 0.05f) continue; float ar = (sx[b] - sx[a]) * (sy[c] - sy[a]) - (sy[b] - sy[a]) * (sx[c] - sx[a]); if (Math.Abs(ar) < 1e-4f) continue; ar = 1f / ar; float za = 1f / sw[a], zb = 1f / sw[b], zc = 1f / sw[c];
                int x0 = Math.Max(0, (int)Math.Min(sx[a], Math.Min(sx[b], sx[c]))), x1 = Math.Min(W - 1, (int)Math.Max(sx[a], Math.Max(sx[b], sx[c]))), y0 = Math.Max(0, (int)Math.Min(sy[a], Math.Min(sy[b], sy[c]))), y1 = Math.Min(H - 1, (int)Math.Max(sy[a], Math.Max(sy[b], sy[c])));
                for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
                    { float qx = x + 0.5f - sx[a], qy = y + 0.5f - sy[a], u = (qx * (sy[c] - sy[a]) - qy * (sx[c] - sx[a])) * ar, v = ((sx[b] - sx[a]) * qy - (sy[b] - sy[a]) * qx) * ar; if (u < 0f || v < 0f || u + v > 1f) continue; float z = za + (zb - za) * u + (zc - za) * v; int k = y * W + x; if (z > prof[k]) { prof[k] = z; cual[k] = t; } }
            }
            V3 sol = Lin(l.Sol) * l.Fuerza, cielo = Lin(l.Cielo) * l.Relleno, piso = Lin(l.Piso) * l.Relleno;
            for (int y = 0; y < h; y++) for (int x = 0; x < w; x++)
                {
                    V3 s = new V3(0, 0, 0); for (int j = 0; j < Finas; j++) for (int i = 0; i < Finas; i++) s = s + Color(m, ojo, l.Desde, sol, cielo, piso, x * Finas + i, y * Finas + j, W); s = s * (1f / (Finas * Finas)); float vx = (x + 0.5f) / w - 0.5f, vy = (y + 0.5f) / h - 0.5f, vi = 1f - 0.55f * (vx * vx + vy * vy);
                    s = s * vi; s = new V3(s.X * (1f + s.X * 0.12f) / (1f + s.X * 0.5f), s.Y * (1f + s.Y * 0.12f) / (1f + s.Y * 0.5f), s.Z * (1f + s.Z * 0.12f) / (1f + s.Z * 0.5f)) * 1.25f; int k = ((alto - 1 - ry - y) * ancho + rx + x) * 4; r[k] = Gama(s.X); r[k + 1] = Gama(s.Y); r[k + 2] = Gama(s.Z); r[k + 3] = 255;
                }
        }
        V3 Color(MallaHub m, V3 ojo, V3 desde, V3 sol, V3 cielo, V3 piso, int x, int y, int W)
        {
            int t = cual[y * W + x]; if (t < 0) return new V3(0.01f, 0.01f, 0.02f); int a = m.I[t], b = m.I[t + 1], c = m.I[t + 2]; float ar = 1f / ((sx[b] - sx[a]) * (sy[c] - sy[a]) - (sy[b] - sy[a]) * (sx[c] - sx[a])), qx = x + 0.5f - sx[a], qy = y + 0.5f - sy[a], u = (qx * (sy[c] - sy[a]) - qy * (sx[c] - sx[a])) * ar, v = ((sx[b] - sx[a]) * qy - (sy[b] - sy[a]) * qx) * ar;
            float pa = (1f - u - v) / sw[a], pb = u / sw[b], pc = v / sw[c], s = 1f / (pa + pb + pc); pa *= s; pb *= s; pc *= s; VertHub A = m.V[a], B = m.V[b], C = m.V[c]; V3 p = new V3(A.X, A.Y, A.Z) * pa + new V3(B.X, B.Y, B.Z) * pb + new V3(C.X, C.Y, C.Z) * pc, n = (Nor(A.N) * pa + Nor(B.N) * pb + Nor(C.N) * pc).Normal, al = Lin3(A.C) * pa + Lin3(B.C) * pb + Lin3(C.C) * pc, ve = (ojo - p).Normal; if (Punto(n, ve) < 0f) n = n * -1f;
            float luz = (A.C >> 24) / 255f, bri = 0.25f; int capa = (int)(A.K + 0.5f); if (capas != null && capa > 0 && capa < CapaHub.Total) { int ix = (int)((A.U * pa + B.U * pb + C.U * pc) * TexturasHub.Lado) & 255, iy = (int)((A.V * pa + B.V * pb + C.V * pc) * TexturasHub.Lado) & 255, k = (iy * TexturasHub.Lado + ix) * 4; al = al * (capas[capa][k] / 127.5f); bri = capas[capa][k + 1] / 255f; }
            if (luz > 0.01f) return al * (luz * 1.8f); float nd = Mate.Uno((Punto(n, desde) + 0.12f) / 1.12f), so = nd > 0.001f ? Alumbrado(p, n) : 0f, ab = 1f - 0.45f * (float)Math.Exp(-Math.Max(0f, p.Y) * 5f) * (n.Y > 0.6f ? 0f : 1f);
            V3 am = V3.Mezcla(piso, cielo, n.Y * 0.5f + 0.5f) * ab, h = (desde + ve).Normal; float es = (float)Math.Pow(Mate.Uno(Punto(n, h)), 10f + 60f * bri) * bri * 0.35f * so, bo = (float)Math.Pow(1f - Mate.Uno(Punto(n, ve)), 3f);
            V3 lz = am * (1f + bo * 0.9f) + sol * (nd * so); return new V3(al.X * lz.X, al.Y * lz.Y, al.Z * lz.Z) + sol * es;
        }
        static V3 Lin3(uint c) { return new V3(lin[c & 255], lin[c >> 8 & 255], lin[c >> 16 & 255]); }

        // ---------- sombra ----------
        V3 lx, ly, lz0; float lu, lv;
        void Sombrear(MallaHub m, V3 desde, V3 centro)
        {
            lz0 = desde; lx = MallaHub.Cruz(Math.Abs(desde.Y) > 0.95f ? new V3(0, 0, 1) : new V3(0, 1, 0), desde).Normal; ly = MallaHub.Cruz(desde, lx); lu = Punto(centro, lx); lv = Punto(centro, ly); for (int i = 0; i < sombra.Length; i++) sombra[i] = -1e9f; const float e = LadoSombra / 7f;
            for (int t = 0; t < m.Ni; t += 3)
            {
                VertHub A = m.V[m.I[t]], B = m.V[m.I[t + 1]], C = m.V[m.I[t + 2]]; if (A.C >> 24 > 100) continue; V3 a = new V3(A.X, A.Y, A.Z), b = new V3(B.X, B.Y, B.Z), c = new V3(C.X, C.Y, C.Z); float ax = (Punto(a, lx) - lu) * e + LadoSombra / 2, ay = (Punto(a, ly) - lv) * e + LadoSombra / 2, bx = (Punto(b, lx) - lu) * e + LadoSombra / 2, by = (Punto(b, ly) - lv) * e + LadoSombra / 2, cx = (Punto(c, lx) - lu) * e + LadoSombra / 2, cy = (Punto(c, ly) - lv) * e + LadoSombra / 2; float ar = (bx - ax) * (cy - ay) - (by - ay) * (cx - ax); if (Math.Abs(ar) < 1e-5f) continue; ar = 1f / ar; float za = Punto(a, lz0), zb = Punto(b, lz0), zc = Punto(c, lz0);
                int x0 = Math.Max(0, (int)Math.Min(ax, Math.Min(bx, cx))), x1 = Math.Min(LadoSombra - 1, (int)Math.Max(ax, Math.Max(bx, cx))), y0 = Math.Max(0, (int)Math.Min(ay, Math.Min(by, cy))), y1 = Math.Min(LadoSombra - 1, (int)Math.Max(ay, Math.Max(by, cy)));
                for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float qx = x + 0.5f - ax, qy = y + 0.5f - ay, u = (qx * (cy - ay) - qy * (cx - ax)) * ar, v = ((bx - ax) * qy - (by - ay) * qx) * ar; if (u < 0f || v < 0f || u + v > 1f) continue; float z = za + (zb - za) * u + (zc - za) * v; int k = y * LadoSombra + x; if (z > sombra[k]) sombra[k] = z; }
            }
        }
        float Alumbrado(V3 p, V3 n)
        {
            p = p + n * 0.03f; const float e = LadoSombra / 7f; float x = (Punto(p, lx) - lu) * e + LadoSombra / 2 - 0.5f, y = (Punto(p, ly) - lv) * e + LadoSombra / 2 - 0.5f, z = Punto(p, lz0) + 0.03f, s = 0f; int ix = (int)Math.Floor(x), iy = (int)Math.Floor(y); float fx = x - ix, fy = y - iy;
            for (int j = 0; j < 3; j++) for (int i = 0; i < 3; i++) { int a = ix + i - 1 + (fx > 0.5f ? 1 : 0), b = iy + j - 1 + (fy > 0.5f ? 1 : 0); s += a < 0 || b < 0 || a >= LadoSombra || b >= LadoSombra || sombra[b * LadoSombra + a] < z ? 1f : 0f; } return s / 9f;
        }
    }
}
