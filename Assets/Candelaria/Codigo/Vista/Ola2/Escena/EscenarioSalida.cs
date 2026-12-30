using UnityEngine;

namespace Cande.Vista.Ola2
{
    /// <summary>Utilería de la salida: la puerta que se abre, la luz y el humo que salen de la disco, y el charco del Wajeado. Se arma delante de la fachada y se bota al terminar.</summary>
    public sealed class EscenarioSalida
    {
        readonly GameObject raiz; readonly Transform izq, der, haz, humo; readonly Material solido, luz, tapa; readonly Mesh[] mallas = new Mesh[6]; readonly Light foco; readonly MaterialPropertyBlock mp = new MaterialPropertyBlock(); readonly Renderer rHaz, rFondo; static readonly int Brillo = Shader.PropertyToID("_Brillo");
        const float Medio = 1.98f, Alto = 2.78f, Frente = 0.69f;       // calza sobre las puertas rojas de la ciudad

        public EscenarioSalida(Vector3 puerta, float rumbo, Vector3 charco)
        {
            raiz = new GameObject("Salida de Candelaria"); raiz.transform.SetPositionAndRotation(puerta, Ejes.Giro(rumbo)); solido = MallaOla2.Material(false, true, 0.55f, 1f); luz = MallaOla2.Material(true, false, 1.5f); tapa = MallaOla2.Material(false, false, 0.8f);
            // adentro: negro arriba, fucsia al medio y el piso encendido
            MallaOla2 m = new MallaOla2(); Color32 a = MallaOla2.De(new Tono(0x120616)), b = MallaOla2.De(new Tono(0xb0287a)), c = MallaOla2.De(new Tono(0xff8fc0)); float x = Medio, z = Frente - 0.03f;
            m.Cuadro(new Vector3(x, 1.7f, z), new Vector3(x, Alto, z), new Vector3(-x, Alto, z), new Vector3(-x, 1.7f, z), b, a, a, b); m.Cuadro(new Vector3(x, 0.03f, z), new Vector3(x, 1.7f, z), new Vector3(-x, 1.7f, z), new Vector3(-x, 0.03f, z), c, b, b, c); rFondo = MallaOla2.Cosa("Adentro", raiz.transform, mallas[0] = m.Hacer("Adentro"), solido).GetComponent<Renderer>();
            izq = Hoja(-1f, 1); der = Hoja(1f, 2);
            // la luz que se derrama en la vereda y el haz con humo
            m = new MallaOla2(); Color32 r1 = MallaOla2.De(Tono.Rosa, 0.34f), r0 = MallaOla2.De(Tono.Rosa, 0f); m.Cuadro(new Vector3(-x, 0.045f, 0.6f), new Vector3(-x * 2.1f, 0.045f, 6.2f), new Vector3(x * 2.1f, 0.045f, 6.2f), new Vector3(x, 0.045f, 0.6f), r1, r0, r0, r1);
            for (int i = 0; i < 5; i++) Halo(m, new Vector3(0f, 1.25f + i * 0.08f, 0.95f + i * 0.62f), 2.5f + i * 0.35f, 1.7f + i * 0.2f, i % 2 == 0 ? Tono.Rosa : new Tono(0xb46bff), 0.13f - i * 0.02f);
            GameObject g = MallaOla2.Cosa("Haz", raiz.transform, mallas[3] = m.Hacer("Haz"), luz); haz = g.transform; rHaz = g.GetComponent<Renderer>();
            m = new MallaOla2(); for (int i = 0; i < 7; i++) m.Disco(new Vector3(-1.6f + i * 0.55f, 0.06f + i % 3 * 0.02f, 1.2f + (i * 5 % 7) * 0.42f), 0.9f + i % 3 * 0.35f, 14, 0.12f, MallaOla2.De(new Tono(0xd9a8d8), 0.13f), MallaOla2.De(new Tono(0xd9a8d8), 0f)); humo = MallaOla2.Cosa("Humo", raiz.transform, mallas[4] = m.Hacer("Humo"), tapa).transform;
            m = new MallaOla2(); m.Disco(Vector3.zero, 1.05f, 26, 0.16f, MallaOla2.De(new Tono(0x9fae5a), 0.82f), MallaOla2.De(new Tono(0x74823c), 0.62f)); m.Disco(new Vector3(0.3f, 0.004f, -0.2f), 0.42f, 16, 0.2f, MallaOla2.De(new Tono(0xe2e6b4), 0.5f), MallaOla2.De(new Tono(0xe2e6b4), 0f)); g = MallaOla2.Cosa("Charco", raiz.transform, mallas[5] = m.Hacer("Charco"), tapa); g.transform.position = charco + Vector3.up * 0.05f;
            GameObject f = new GameObject("Foco"); f.transform.SetParent(raiz.transform, false); f.transform.localPosition = new Vector3(0f, 1.7f, 1.5f); foco = f.AddComponent<Light>(); foco.type = LightType.Point; foco.color = new Color(1f, 0.36f, 0.66f); foco.range = 9f; foco.intensity = 0f; foco.shadows = LightShadows.None;
        }
        // disco de luz paralelo a la fachada, fuerte al centro y nada en la orilla: varios seguidos parecen humo iluminado
        static void Halo(MallaOla2 m, Vector3 c, float rx, float ry, Tono t, float alfa)
        {
            const int n = 22; int o = m.Punto(c, Vector3.forward, MallaOla2.De(t, alfa)), a = 0; for (int i = 0; i < n; i++) { float g = i * Mathf.PI * 2f / n, x = Mathf.Cos(g), y = Mathf.Sin(g); int k = m.Punto(c + new Vector3(x * rx * 0.55f, y * ry * 0.55f, 0f), Vector3.forward, MallaOla2.De(t, alfa * 0.5f)); if (i == 0) a = k; m.Punto(c + new Vector3(x * rx, Mathf.Max(-c.y + 0.05f, y * ry), 0f), Vector3.forward, MallaOla2.De(t, 0f)); }
            for (int i = 0; i < n; i++) { int i0 = a + i * 2, j0 = a + (i + 1) % n * 2; m.Tri(o, i0, j0); m.Tri(i0, i0 + 1, j0 + 1); m.Tri(i0, j0 + 1, j0); }
        }
        Transform Hoja(float s, int k)
        {
            MallaOla2 m = new MallaOla2(); Color32 rojo = MallaOla2.De(new Tono(0xa82a3c)), rosa = MallaOla2.De(new Tono(0xff8fc0)), oro = MallaOla2.De(new Tono(0xe0b050)); m.Caja(new Vector3(-s * Medio * 0.5f, Alto * 0.5f + 0.02f, 0f), new Vector3(Medio - 0.03f, Alto, 0.07f), rojo);
            m.Caja(new Vector3(-s * Medio * 0.5f, 1.85f, 0f), new Vector3(0.8f, 0.8f, 0.09f), rosa); m.Caja(new Vector3(-s * (Medio - 0.28f), 1.35f, 0.02f), new Vector3(0.06f, 0.6f, 0.2f), oro); GameObject g = MallaOla2.Cosa("Hoja", raiz.transform, mallas[k] = m.Hacer("Hoja"), solido); g.transform.localPosition = new Vector3(s * Medio, 0f, Frente + 0.03f); return g.transform;
        }
        public void Cuadro(float t)
        {
            // las hojas se abren de un empujón, rebotan y se quedan meciendo cada vez que pasa alguien
            float k = Mathf.Clamp01((t - 0.12f) / 0.45f), abre = Kit.Rebote(k) * 104f, mece = t > 0.6f ? Mathf.Sin(t * 6.5f) * 5f * Mathf.Exp(-Mathf.Repeat(t, 0.55f) * 3f) * Mathf.Clamp01(4.6f - t) : 0f; izq.localRotation = Quaternion.Euler(0f, -abre - mece, 0f); der.localRotation = Quaternion.Euler(0f, abre - mece, 0f);
            float pulso = 0.78f + 0.22f * Mathf.Abs(Mathf.Sin(t * Mathf.PI * 1.6f)), v = k * pulso; mp.SetFloat(Brillo, 1.5f * v); rHaz.SetPropertyBlock(mp); mp.SetFloat(Brillo, 1.1f * v); rFondo.SetPropertyBlock(mp); foco.intensity = 5f * v; haz.localScale = new Vector3(1f, 1f, Mathf.Lerp(0.4f, 1f, k)); humo.localPosition = new Vector3(Mathf.Sin(t * 0.5f) * 0.2f, 0f, t * 0.22f);
        }
        public void Quitar() { MallaOla2.Botar(raiz); MallaOla2.Botar(solido); MallaOla2.Botar(luz); MallaOla2.Botar(tapa); foreach (Mesh m in mallas) MallaOla2.Botar(m); }
    }
}
