using System;
using System.Collections.Generic;
using Cande.Minijuegos;
using UnityEngine;

namespace Cande.Vista
{
    /// <summary>Amasa las mallas del escenario de los minijuegos: formas redondas con color y brillo por vértice. Se encadena: new Masa().Con(color).En(0, 1, 0).Bola(0.2f).</summary>
    internal sealed class Masa
    {
        readonly List<Vector3> p = new List<Vector3>(), n = new List<Vector3>(); readonly List<Color32> c = new List<Color32>(); readonly List<Vector2> u = new List<Vector2>(); readonly List<int> t = new List<int>();
        Matrix4x4 m = Matrix4x4.identity; Color32 tinta = new Color32(255, 255, 255, 255); float brillo;
        public int Vertices { get { return p.Count; } }

        /// <summary>brillo: 0 = lo ilumina el escenario, 1 = se ve de su color aunque esté oscuro.</summary>
        public Masa Con(Tono t, float brilla = 0f) { tinta = new Color32(t.R, t.G, t.B, t.A); brillo = brilla; return this; }
        /// <summary>Dónde va lo que sigue: lugar, giro en grados y tamaño.</summary>
        public Masa En(float x, float y, float z, float gx = 0f, float gy = 0f, float gz = 0f, float e = 1f) { m = Matrix4x4.TRS(new Vector3(x, y, z), Quaternion.Euler(gx, gy, gz), Vector3.one * e); return this; }
        int V(Vector3 a, Vector3 b) { p.Add(m.MultiplyPoint3x4(a)); n.Add(m.MultiplyVector(b).normalized); c.Add(tinta); u.Add(new Vector2(brillo, 0f)); return p.Count - 1; }
        /// <summary>El triángulo sale mirando hacia donde miran sus normales.</summary>
        void Tri(int a, int b, int d) { Vector3 f = Vector3.Cross(p[b] - p[a], p[d] - p[a]); if (f.sqrMagnitude < 1e-14f) return; t.Add(a); if (Vector3.Dot(f, n[a] + n[b] + n[d]) >= 0f) { t.Add(b); t.Add(d); } else { t.Add(d); t.Add(b); } }
        void Red(int b, int f, int k) { for (int i = 0; i < f; i++) for (int j = 0; j < k; j++) { int a = b + i * (k + 1) + j, q = a + k + 1; Tri(a, q, q + 1); Tri(a, q + 1, a + 1); } }

        static readonly Vector3[] ejes = { Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back };
        /// <summary>Caja con los cantos redondos.</summary>
        public Masa Caja(float w, float h, float d, float r = 0.02f)
        {
            Vector3 s = new Vector3(w, h, d) * 0.5f; r = Mathf.Min(r, Mathf.Min(s.x, Mathf.Min(s.y, s.z))); float[] g = r < 0.0005f ? new[] { -1f, 1f } : null;
            for (int k = 0; k < 6; k++)
            {
                Vector3 a = ejes[k], b = k < 2 ? Vector3.forward : Vector3.right, q = Vector3.Cross(a, b); float sb = Mathf.Abs(Vector3.Dot(s, b)), sq = Mathf.Abs(Vector3.Dot(s, new Vector3(Mathf.Abs(q.x), Mathf.Abs(q.y), Mathf.Abs(q.z)))), sa = Mathf.Abs(Vector3.Dot(s, new Vector3(Mathf.Abs(a.x), Mathf.Abs(a.y), Mathf.Abs(a.z))));
                float[] gb = g != null ? new[] { -sb, sb } : new[] { -sb, -sb + r * 0.4f, -sb + r, sb - r, sb - r * 0.4f, sb }, gq = g != null ? new[] { -sq, sq } : new[] { -sq, -sq + r * 0.4f, -sq + r, sq - r, sq - r * 0.4f, sq }; int i0 = p.Count, l = gb.Length;
                for (int i = 0; i < l; i++) for (int j = 0; j < l; j++) { Vector3 z = a * sa + b * gb[i] + q * gq[j]; if (g != null) { V(z, a); continue; } Vector3 c0 = new Vector3(Mathf.Clamp(z.x, -s.x + r, s.x - r), Mathf.Clamp(z.y, -s.y + r, s.y - r), Mathf.Clamp(z.z, -s.z + r, s.z - r)), no = (z - c0).normalized; V(c0 + no * r, no); }
                Red(i0, l - 1, l - 1);
            }
            return this;
        }
        public Masa Bola(float rx, float ry, float rz, int k = 12) { int b = p.Count, l = k * 2; for (int i = 0; i <= k; i++) for (int j = 0; j <= l; j++) { float a = Mathf.PI * i / k, q = 2f * Mathf.PI * j / l; Vector3 d = new Vector3(Mathf.Sin(a) * Mathf.Cos(q), Mathf.Cos(a), Mathf.Sin(a) * Mathf.Sin(q)); V(new Vector3(d.x * rx, d.y * ry, d.z * rz), new Vector3(d.x / rx, d.y / ry, d.z / rz)); } Red(b, k, l); return this; }
        public Masa Bola(float r, int k = 12) { return Bola(r, r, r, k); }
        /// <summary>Perfil que da la vuelta en torno a Y: radio, alto, radio, alto... Cada tramo lleva su propia normal, así los cantos se ven.</summary>
        public Masa Torno(int lados, params float[] ry)
        {
            for (int i = 0; i + 3 < ry.Length; i += 2) { float r0 = ry[i], y0 = ry[i + 1], r1 = ry[i + 2], y1 = ry[i + 3]; Vector2 q = new Vector2(y1 - y0, r0 - r1).normalized; int b = p.Count; for (int k = 0; k < 2; k++) for (int j = 0; j <= lados; j++) { float a = 2f * Mathf.PI * j / lados, co = Mathf.Cos(a), se = Mathf.Sin(a); float r = k == 0 ? r0 : r1; V(new Vector3(co * r, k == 0 ? y0 : y1, se * r), new Vector3(co * q.x, q.y, se * q.x)); } Red(b, 1, lados); } return this;
        }
        /// <summary>Cilindro parado sobre y = 0, con tapas.</summary>
        public Masa Rodillo(float r, float alto, int lados = 20) { return Torno(lados, 0f, 0f, r, 0f, r, alto, 0f, alto); }
        /// <summary>Salchicha de a hasta b: dedos, brazos, mangas, cables.</summary>
        public Masa Tubo(Vector3 a, Vector3 b, float ra, float rb, int k = 10)
        {
            Vector3 d = b - a; float l = d.magnitude; if (l < 1e-5f) return this; Quaternion q = Quaternion.FromToRotation(Vector3.up, d / l); int b0 = p.Count, h = 5, la = k; for (int s = 0; s < 2; s++) for (int i = 0; i <= h; i++) { float w = s == 0 ? -Mathf.PI * 0.5f + Mathf.PI * 0.5f * i / h : Mathf.PI * 0.5f * i / h, r = s == 0 ? ra : rb; for (int j = 0; j <= la; j++) { float g = 2f * Mathf.PI * j / la; Vector3 z = new Vector3(Mathf.Cos(w) * Mathf.Cos(g), Mathf.Sin(w), Mathf.Cos(w) * Mathf.Sin(g)); V((s == 0 ? a : b) + q * (z * r), q * z); } } Red(b0, h * 2 + 1, la); return this;
        }
        /// <summary>Rosca acostada en el piso.</summary>
        public Masa Rosca(float grande, float chico, int k = 28, float vuelta = 360f) { int b = p.Count; for (int i = 0; i <= k; i++) for (int j = 0; j <= 10; j++) { float a = vuelta * Mathf.Deg2Rad * i / k, q = 2f * Mathf.PI * j / 10f; Vector3 e = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)), no = e * Mathf.Cos(q) + Vector3.up * Mathf.Sin(q); V(e * grande + no * chico, no); } Red(b, k, 10); return this; }
        /// <summary>Lámina en el piso, mirando hacia arriba.</summary>
        public Masa Piso(float w, float d) { int b = p.Count; for (int i = 0; i < 2; i++) for (int j = 0; j < 2; j++) V(new Vector3((i - 0.5f) * w, 0f, (j - 0.5f) * d), Vector3.up); Red(b, 1, 1); return this; }
        /// <summary>Disco que se apaga hacia la orilla: sombras y pozos de luz.</summary>
        public Masa Mancha(float rx, float rz) { int ce = V(Vector3.zero, Vector3.up), b = p.Count; Color32 k = tinta; for (int a = 0; a < 2; a++) { tinta = new Color32(k.r, k.g, k.b, a == 0 ? (byte)(k.a * 0.45f) : (byte)0); for (int j = 0; j <= 28; j++) { float q = 2f * Mathf.PI * j / 28f, r = a == 0 ? 0.5f : 1f; V(new Vector3(Mathf.Cos(q) * rx * r, 0f, Mathf.Sin(q) * rz * r), Vector3.up); } } tinta = k; for (int j = 0; j < 28; j++) Tri(ce, b + j, b + j + 1); Red(b, 1, 28); return this; }
        /// <summary>Haz de luz: nace en el origen y se abre hacia +Z apagándose. Se ve por los dos lados.</summary>
        public Masa Haz(float r0, float r1, float largo) { Color32 k = tinta; for (int s = -1; s <= 1; s += 2) { int b = p.Count; for (int i = 0; i < 2; i++) for (int j = 0; j <= 24; j++) { float a = 2f * Mathf.PI * j / 24f, r = i == 0 ? r0 : r1; tinta = new Color32(k.r, k.g, k.b, i == 0 ? k.a : (byte)0); Vector3 d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0f); V(d * r + Vector3.forward * (i * largo), d * s); } Red(b, 1, 24); } tinta = k; return this; }
        /// <summary>El cielo visto desde adentro: arriba un color, en el horizonte otro, y estrellas.</summary>
        public Masa Boveda(float r, Tono arriba, Tono horizonte, int estrellas, int semilla)
        {
            int b = p.Count, k = 14, l = 28; brillo = 1f; for (int i = 0; i <= k; i++) { float w = Mathf.Lerp(-0.25f, 1f, i / (float)k) * Mathf.PI * 0.5f; Con(Tono.Mezcla(horizonte, arriba, Mathf.Pow(Mathf.Max(0f, Mathf.Sin(w)), 0.55f)), 1f); for (int j = 0; j <= l; j++) { float a = 2f * Mathf.PI * j / l; Vector3 d = new Vector3(Mathf.Cos(w) * Mathf.Cos(a), Mathf.Sin(w), Mathf.Cos(w) * Mathf.Sin(a)); V(d * r, -d); } } Red(b, k, l);
            Azar z = new Azar(semilla); for (int i = 0; i < estrellas; i++) { float a = z.F() * 6.283f, w = 0.12f + z.F() * 1.2f, e = r * (0.0016f + 0.0026f * z.F() * z.F()); Vector3 d = new Vector3(Mathf.Cos(w) * Mathf.Cos(a), Mathf.Sin(w), Mathf.Cos(w) * Mathf.Sin(a)), x = Vector3.Cross(Vector3.up, d).normalized, y = Vector3.Cross(d, x); Con(Pal.Crema.Con(1f), 0.7f + 0.3f * z.F()); int q = V(d * r * 0.98f + x * e, -d); V(d * r * 0.98f + y * e, -d); V(d * r * 0.98f - x * e, -d); V(d * r * 0.98f - y * e, -d); Tri(q, q + 1, q + 2); Tri(q, q + 2, q + 3); } return this;
        }

        public Mesh Cuajar(string nombre, Mesh m0 = null)
        {
            Mesh me = m0 != null ? m0 : new Mesh(); me.Clear(); me.name = nombre; if (p.Count > 65000) me.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; me.SetVertices(p); me.SetNormals(n); me.SetColors(c); me.SetUVs(0, u); me.SetTriangles(t, 0); me.RecalculateBounds(); return me;
        }
    }
}
