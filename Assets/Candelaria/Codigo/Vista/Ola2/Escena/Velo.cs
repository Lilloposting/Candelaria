using UnityEngine;

namespace Cande.Vista.Ola2
{
    /// <summary>Un velo delante de la cámara: oscurece (o entibia) el mundo sin tapar la interfaz. Más fuerte en las orillas.</summary>
    public sealed class Velo
    {
        readonly GameObject g; readonly Renderer r; readonly Mesh malla; readonly Material mat; readonly MaterialPropertyBlock mp = new MaterialPropertyBlock(); static readonly int Tinte = Shader.PropertyToID("_Tinte");
        /// <summary>suma: agrega luz. Si no, tapa.</summary>
        public Velo(Transform padre, bool suma)
        {
            MallaOla2 m = new MallaOla2(); const int n = 10; for (int y = 0; y <= n; y++) for (int x = 0; x <= n; x++) { float a = x * 2f / n - 1f, b = y * 2f / n - 1f, k = Mathf.Clamp01(Mathf.Sqrt(a * a + b * b * 0.9f) / 1.25f); m.Punto(new Vector3(a, b, 0f), Vector3.back, new Color32(255, 255, 255, (byte)(255f * (suma ? 1f - 0.4f * k : 0.52f + 0.48f * k * k)))); }
            for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { int i = y * (n + 1) + x; m.Tri(i, i + n + 1, i + n + 2); m.Tri(i, i + n + 2, i + 1); } malla = m.Hacer("Velo"); mat = MallaOla2.Material(suma, false, 1f); mat.SetFloat("_Prueba", (float)UnityEngine.Rendering.CompareFunction.Always); mat.renderQueue = 3900; g = MallaOla2.Cosa("Velo", padre, malla, mat); r = g.GetComponent<Renderer>(); g.SetActive(false);
        }
        /// <summary>Llamar después de mover la cámara. alfa 0 = no hay velo.</summary>
        public void Cuadro(Camera c, Color color, float alfa)
        {
            bool ver = alfa > 0.004f; if (g.activeSelf != ver) g.SetActive(ver); if (!ver) return; float d = c.nearClipPlane * 1.6f + 0.02f, h = d * Mathf.Tan(c.fieldOfView * 0.5f * Mathf.Deg2Rad) * 1.06f; Transform t = c.transform; g.transform.SetPositionAndRotation(t.position + t.forward * d, t.rotation); g.transform.localScale = new Vector3(h * c.aspect, h, 1f); color.a = alfa; mp.SetColor(Tinte, color); r.SetPropertyBlock(mp);
        }
        public void Quitar() { MallaOla2.Botar(g); MallaOla2.Botar(malla); MallaOla2.Botar(mat); }
    }
}
