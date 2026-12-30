using UnityEngine;

namespace Cande.Vista.Ola2
{
    /// <summary>Círculo de luz en el suelo: hasta dónde vale la regla que alguien puso.</summary>
    public sealed class AroPiso
    {
        static Mesh molde; static Material mat; static readonly int Tinte = Shader.PropertyToID("_Tinte"); readonly GameObject g; readonly Renderer r; readonly MaterialPropertyBlock mp = new MaterialPropertyBlock();
        public AroPiso(Transform padre)
        {
            if (molde == null) Molde(); if (mat == null) mat = MallaOla2.Material(true, false, 1.5f); g = MallaOla2.Cosa("Aro de la regla", padre, molde, mat); r = g.GetComponent<Renderer>(); g.SetActive(false);
        }
        static void Molde()
        {
            MallaOla2 m = new MallaOla2(); const int n = 72; float[] radio = { 0.955f, 0.985f, 1f, 1.012f }; byte[] alfa = { 0, 120, 255, 0 };
            for (int j = 0; j < radio.Length; j++) for (int i = 0; i < n; i++) { float q = i * Mathf.PI * 2f / n; m.Punto(new Vector3(Mathf.Sin(q) * radio[j], 0f, Mathf.Cos(q) * radio[j]), Vector3.up, new Color32(255, 255, 255, alfa[j])); }
            for (int j = 0; j < radio.Length - 1; j++) for (int i = 0; i < n; i++) { int a = j * n + i, b = j * n + (i + 1) % n; m.Tri(a, a + n, b + n); m.Tri(a, b + n, b); } molde = m.Hacer("Aro de la regla");
        }
        /// <summary>radio 0 = escondido.</summary>
        public void Cuadro(Vector3 pos, float radio, Color c) { bool ver = radio > 0f; if (g.activeSelf != ver) g.SetActive(ver); if (!ver) return; g.transform.position = pos + Vector3.up * 0.06f; g.transform.localScale = new Vector3(radio, 1f, radio); mp.SetColor(Tinte, c); r.SetPropertyBlock(mp); }
    }
}
