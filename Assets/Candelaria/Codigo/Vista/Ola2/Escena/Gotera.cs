using System.Collections.Generic;
using UnityEngine;

namespace Cande.Vista.Ola2
{
    /// <summary>Una gota, una hoja, una chispa: bolita blanda que se estira hacia donde va.</summary>
    public struct Gota
    {
        public Vector3 Pos, Vel; public Color32 Color; public float Edad, Dura, Tam0, Tam1, Cae, Roce, Estira, Piso, Giro, Gira;
        /// <summary>Hoja: cuadradito que da vueltas en vez de bolita.</summary>
        public bool Hoja;
        /// <summary>Al tocar el piso se aplasta y dura un poco más.</summary>
        public bool Salpica;
    }

    /// <summary>Partículas propias de la ola 2 en una sola malla: las gotas del Regador, el viento y la antorcha. No asigna memoria por cuadro.</summary>
    public sealed class Gotera
    {
        const int Max = 620, Lados = 7; readonly Gota[] g = new Gota[Max]; int n; readonly GameObject raiz; readonly Mesh malla; readonly MeshRenderer dibujo; readonly Material mat;
        readonly List<Vector3> v = new List<Vector3>(Max * (Lados + 1)); readonly List<Color32> c = new List<Color32>(Max * (Lados + 1)); readonly List<int> t = new List<int>(Max * Lados * 3); static readonly Vector2[] orilla = Orilla();
        public int Cuantas { get { return n; } }
        static Vector2[] Orilla() { Vector2[] r = new Vector2[Lados]; for (int i = 0; i < Lados; i++) { float a = i * Mathf.PI * 2f / Lados; r[i] = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); } return r; }
        /// <summary>suma: brilla (fuego). Si no, tapa (agua, hojas).</summary>
        public Gotera(string nombre, Transform padre, bool suma, float brillo)
        {
            malla = new Mesh(); malla.name = nombre; malla.MarkDynamic(); mat = MallaOla2.Material(suma, false, brillo); raiz = MallaOla2.Cosa(nombre, padre, malla, mat); dibujo = raiz.GetComponent<MeshRenderer>(); dibujo.enabled = false;
        }
        public void Agregar(in Gota x) { if (n < Max) g[n++] = x; }
        public void Vaciar() { n = 0; dibujo.enabled = false; }
        public void Avanzar(float dt)
        {
            for (int i = n - 1; i >= 0; i--)
            {
                Gota x = g[i]; x.Edad += dt; if (x.Edad >= x.Dura) { g[i] = g[--n]; continue; } x.Vel.y -= x.Cae * dt; if (x.Roce > 0f) x.Vel *= Mathf.Exp(-x.Roce * dt); x.Pos += x.Vel * dt; x.Giro += x.Gira * dt;
                if (x.Salpica && x.Pos.y <= x.Piso) { x.Pos.y = x.Piso + 0.02f; x.Vel = Vector3.zero; x.Cae = 0f; x.Salpica = false; x.Estira = -1f; x.Edad = 0f; x.Dura = 0.28f; x.Tam0 = x.Tam1 * 1.2f; x.Tam1 *= 3.2f; } g[i] = x;
            }
        }
        /// <summary>Arma la malla mirando a la cámara. Después de moverla.</summary>
        public void Dibujar(Transform cam)
        {
            bool hay = n > 0; if (dibujo.enabled != hay) dibujo.enabled = hay; if (!hay) return; v.Clear(); c.Clear(); t.Clear(); Vector3 der = cam.right, arr = cam.up, ade = cam.forward;
            for (int i = 0; i < n; i++)
            {
                Gota x = g[i]; float k = x.Edad / x.Dura, tam = Mathf.Lerp(x.Tam0, x.Tam1, k), alfa = Mathf.Clamp01((1f - k) * 3f) * Mathf.Clamp01(x.Edad * 14f + 0.35f); Color32 m = x.Color; m.a = (byte)(m.a * alfa); Color32 b = m; b.a = 0; Vector3 a, d; int o = v.Count;
                if (x.Hoja) { float co = Mathf.Cos(x.Giro), se = Mathf.Sin(x.Giro), plano = 0.25f + 0.75f * Mathf.Abs(Mathf.Sin(x.Giro * 1.7f)); a = (der * co + arr * se) * tam; d = (arr * co - der * se) * (tam * plano); v.Add(x.Pos - a - d); v.Add(x.Pos + a - d); v.Add(x.Pos + a + d); v.Add(x.Pos - a + d); for (int q = 0; q < 4; q++) c.Add(m); t.Add(o); t.Add(o + 1); t.Add(o + 2); t.Add(o); t.Add(o + 2); t.Add(o + 3); continue; }
                if (x.Estira < 0f) { a = Vector3.right * tam; d = Vector3.forward * tam; }            // aplastada en el piso
                else { Vector3 e = x.Vel - ade * Vector3.Dot(x.Vel, ade); float l = e.magnitude; if (l < 0.05f || x.Estira == 0f) { a = der * tam; d = arr * tam; } else { a = e / l; d = Vector3.Cross(ade, a) * tam; a *= tam * (1f + Mathf.Min(6f, l * x.Estira)); } }
                v.Add(x.Pos); c.Add(m); for (int q = 0; q < Lados; q++) { v.Add(x.Pos + a * orilla[q].x + d * orilla[q].y); c.Add(b); t.Add(o); t.Add(o + 1 + q); t.Add(o + 1 + (q + 1) % Lados); }
            }
            malla.Clear(); malla.SetVertices(v); malla.SetColors(c); malla.SetTriangles(t, 0, false); malla.bounds = new Bounds(cam.position, Vector3.one * 400f);
        }
        public void Quitar() { MallaOla2.Botar(raiz); MallaOla2.Botar(malla); MallaOla2.Botar(mat); }
    }
}
