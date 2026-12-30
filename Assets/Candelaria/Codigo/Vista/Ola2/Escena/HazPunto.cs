using UnityEngine;

namespace Cande.Vista.Ola2
{
    /// <summary>Columna de luz sobre un punto del mapa, con un aro que late en el suelo. Siempre mira a la cámara, no se adelgaza de lejos y detrás de los edificios se ve tenue, para ubicarla desde la otra punta del pueblo.</summary>
    public sealed class HazPunto
    {
        static Mesh columna, aro; static Material mat, matDetras; static readonly int Tinte = Shader.PropertyToID("_Tinte"); readonly GameObject raiz; readonly Transform tCol, tAro; readonly Renderer rCol, rAro, rDetras; readonly MaterialPropertyBlock mp = new MaterialPropertyBlock(); float alfa;
        public HazPunto(Transform padre)
        {
            if (columna == null) Moldes(); if (mat == null) { mat = MallaOla2.Material(true, false, 1.9f); matDetras = MallaOla2.Material(true, false, 0.6f); matDetras.SetFloat("_Prueba", (float)UnityEngine.Rendering.CompareFunction.Greater); } raiz = new GameObject("Punto"); raiz.transform.SetParent(padre, false);
            GameObject a = MallaOla2.Cosa("Columna", raiz.transform, columna, mat), b = MallaOla2.Cosa("Aro", raiz.transform, aro, mat); tCol = a.transform; tAro = b.transform; rCol = a.GetComponent<Renderer>(); rDetras = MallaOla2.Cosa("Detras", tCol, columna, matDetras).GetComponent<Renderer>(); rAro = b.GetComponent<Renderer>();
        }
        static void Moldes()
        {
            // cinta de 1 m de ancho y 1 de alto: brillo al centro, nada en las orillas, se apaga hacia arriba
            MallaOla2 m = new MallaOla2(); float[] x = { -0.5f, -0.25f, -0.1f, 0.1f, 0.25f, 0.5f }, ax = { 0f, 0.3f, 1f, 1f, 0.3f, 0f }, y = { 0f, 0.05f, 0.25f, 0.6f, 1f }, ay = { 0.75f, 0.9f, 0.7f, 0.38f, 0f };
            for (int j = 0; j < y.Length; j++) for (int i = 0; i < x.Length; i++) m.Punto(new Vector3(x[i], y[j], 0f), Vector3.back, new Color32(255, 255, 255, (byte)(255f * ax[i] * ay[j]))); for (int j = 0; j < y.Length - 1; j++) for (int i = 0; i < x.Length - 1; i++) { int a = j * x.Length + i, b = a + x.Length; m.Tri(a, b, b + 1); m.Tri(a, b + 1, a + 1); }
            columna = m.Hacer("Columna"); columna.bounds = new Bounds(new Vector3(0, 0.5f, 0), new Vector3(2, 2, 2)); m = new MallaOla2(); const int n = 40; float[] r = { 0.55f, 0.88f, 1f, 1.12f }, ar = { 0f, 0.35f, 0.9f, 0f };
            for (int j = 0; j < r.Length; j++) for (int i = 0; i < n; i++) { float g = i * Mathf.PI * 2f / n; m.Punto(new Vector3(Mathf.Sin(g) * r[j], 0f, Mathf.Cos(g) * r[j]), Vector3.up, new Color32(255, 255, 255, (byte)(255f * ar[j]))); } for (int j = 0; j < r.Length - 1; j++) for (int i = 0; i < n; i++) { int a = j * n + i, b = j * n + (i + 1) % n; m.Tri(a, a + n, b + n); m.Tri(a, b + n, b); } aro = m.Hacer("Aro");
        }
        /// <summary>vida: 0..1, cuánto se ve. fuerte: el plan del grupo (más ancho y alto).</summary>
        public void Cuadro(Vector3 pos, Vector3 camara, Color c, float vida, bool fuerte, float t, float dt)
        {
            alfa = Mathf.MoveTowards(alfa, vida, dt * 2.5f); Vector3 d = camara - pos; d.y = 0f; float l = d.magnitude, cerca = Mathf.Clamp01((l - 5f) / 12f), ancho = Mathf.Max(fuerte ? 2.4f : 1.5f, l * (fuerte ? 0.024f : 0.015f)), alto = (fuerte ? 70f : 42f) + l * 0.12f; bool ver = alfa > 0.01f; if (raiz.activeSelf != ver) raiz.SetActive(ver); if (!ver) return;
            raiz.transform.position = pos + Vector3.up * 0.08f; tCol.rotation = l > 0.1f ? Quaternion.LookRotation(-d, Vector3.up) : Quaternion.identity; tCol.localScale = new Vector3(ancho, alto * Mathf.Lerp(0.3f, 1f, alfa), 1f); float k = Mathf.Repeat(t * 0.7f, 1f), s = (fuerte ? 3.4f : 2.2f) * (0.35f + 0.65f * Kit.Frena(k)); tAro.localScale = new Vector3(s, 1f, s);
            Color a = c; a.a = alfa * (0.25f + 0.75f * cerca) * (fuerte ? 0.95f : 0.75f); mp.SetColor(Tinte, a); rCol.SetPropertyBlock(mp); rDetras.SetPropertyBlock(mp); a.a = alfa * (1f - k) * 0.9f; mp.SetColor(Tinte, a); rAro.SetPropertyBlock(mp);
        }
        public void Quitar() { MallaOla2.Botar(raiz); }
    }
}
