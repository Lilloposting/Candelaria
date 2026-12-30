using System.Collections.Generic;
using UnityEngine;

namespace Cande.Vista.Ola2
{
    /// <summary>Malla chica con color por vértice, y el material compartido de la ola 2.</summary>
    public sealed class MallaOla2
    {
        readonly List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(); readonly List<Color32> c = new List<Color32>(); readonly List<int> t = new List<int>();
        static Shader sombreador;
        /// <summary>suma: agrega luz (neón, haces). Si no, tapa: con profundidad si es sólida.</summary>
        public static Material Material(bool suma, bool solida, float brillo, float sol = 0f)
        {
            if (sombreador == null) { sombreador = Resources.Load<Shader>("Shaders/CandeOla2"); if (sombreador == null) sombreador = Shader.Find("Cande/Ola2"); if (sombreador == null || !sombreador.isSupported) { Debug.LogWarning("Cande/Ola2 no está soportado; se usa Sprites/Default"); sombreador = Shader.Find("Sprites/Default"); } }
            Material m = new Material(sombreador); m.name = "Ola 2"; m.SetFloat("_Suma", suma ? 1f : 0f); m.SetFloat("_Destino", suma ? 1f : 10f); m.SetFloat("_Profundo", solida ? 1f : 0f); m.SetFloat("_Brillo", brillo); m.SetFloat("_Sol", sol); if (solida) m.renderQueue = 2450; return m;
        }
        public static Color32 De(Tono x, float alfa = 1f) { return new Color32(x.R, x.G, x.B, (byte)Mathf.RoundToInt(x.A * Mathf.Clamp01(alfa))); }
        public int Punto(Vector3 p, Vector3 normal, Color32 color) { v.Add(p); n.Add(normal); c.Add(color); return v.Count - 1; }
        public void Tri(int a, int b, int d) { t.Add(a); t.Add(b); t.Add(d); }
        public void Cuadro(Vector3 a, Vector3 b, Vector3 d, Vector3 e, Color32 ca, Color32 cb, Color32 cd, Color32 ce) { Vector3 q = Vector3.Cross(b - a, d - a).normalized; int i = Punto(a, q, ca), j = Punto(b, q, cb), k = Punto(d, q, cd), l = Punto(e, q, ce); Tri(i, j, k); Tri(i, k, l); }
        public void Cuadro(Vector3 a, Vector3 b, Vector3 d, Vector3 e, Color32 x) { Cuadro(a, b, d, e, x, x, x, x); }
        public void Caja(Vector3 m, Vector3 tam, Color32 x)
        {
            Vector3 h = tam * 0.5f; Vector3[] p = new Vector3[8]; for (int i = 0; i < 8; i++) p[i] = m + new Vector3((i & 1) == 0 ? -h.x : h.x, (i & 2) == 0 ? -h.y : h.y, (i & 4) == 0 ? -h.z : h.z);
            Cuadro(p[0], p[2], p[3], p[1], x); Cuadro(p[5], p[7], p[6], p[4], x); Cuadro(p[4], p[6], p[2], p[0], x); Cuadro(p[1], p[3], p[7], p[5], x); Cuadro(p[2], p[6], p[7], p[3], x); Cuadro(p[4], p[0], p[1], p[5], x);
        }
        /// <summary>Disco en el piso con orilla dispareja y color que cambia del centro al borde.</summary>
        public void Disco(Vector3 m, float r, int lados, float disparejo, Color32 centro, Color32 borde)
        { int o = Punto(m, Vector3.up, centro), a = v.Count; for (int i = 0; i < lados; i++) { float g = i * Mathf.PI * 2f / lados, k = r * (1f + disparejo * Mathf.Sin(i * 2.7f) * Mathf.Cos(i * 1.3f)); Punto(m + new Vector3(Mathf.Sin(g) * k, 0f, Mathf.Cos(g) * k), Vector3.up, borde); } for (int i = 0; i < lados; i++) Tri(o, a + i, a + (i + 1) % lados); }
        public Mesh Hacer(string nombre) { Mesh m = new Mesh(); m.name = nombre; m.SetVertices(v); m.SetNormals(n); m.SetColors(c); m.SetTriangles(t, 0); m.RecalculateBounds(); return m; }
        public static GameObject Cosa(string nombre, Transform padre, Mesh m, Material mat)
        { GameObject g = new GameObject(nombre); g.transform.SetParent(padre, false); g.AddComponent<MeshFilter>().sharedMesh = m; MeshRenderer r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = mat; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.receiveShadows = false; return g; }
        public static void Botar(Object o) { if (o != null) Object.Destroy(o); }
    }
}
