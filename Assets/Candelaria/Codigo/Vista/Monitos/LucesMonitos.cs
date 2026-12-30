using UnityEngine;

namespace Cande.Vista
{
    /// <summary>Pocas luces reales repartidas entre muchas fuentes: cada cuadro se piden y ganan las mas cercanas a la camara.</summary>
    internal sealed class LucesMonitos
    {
        struct Pedido { public Vector3 Pos; public Quaternion Rot; public Color Color; public float Rango, Angulo, Fuerza, Peso; }
        readonly Pedido[] ped = new Pedido[48]; int n; readonly Light[] luz; int activas;
        public LucesMonitos(Transform padre, int maximo) { luz = new Light[maximo]; for (int i = 0; i < maximo; i++) { GameObject g = new GameObject("LuzMonito" + i); g.transform.SetParent(padre, false); Light l = g.AddComponent<Light>(); l.shadows = LightShadows.None; l.renderMode = LightRenderMode.Auto; l.enabled = false; luz[i] = l; } activas = maximo; }
        public void Tope(int cuantas) { activas = Mathf.Clamp(cuantas, 0, luz.Length); }
        /// <summary>angulo 0 = luz de punto.</summary>
        public void Pedir(Vector3 pos, Quaternion rot, Color c, float rango, float angulo, float fuerza, float distancia, float ventaja = 1f) { if (n >= ped.Length) return; ped[n++] = new Pedido { Pos = pos, Rot = rot, Color = c, Rango = rango, Angulo = angulo, Fuerza = fuerza, Peso = distancia / Mathf.Max(0.01f, ventaja) }; }
        public void Repartir()
        {
            for (int i = 0; i < luz.Length; i++)
            {
                Light l = luz[i]; int mejor = -1; if (i < activas) for (int k = 0; k < n; k++) if (ped[k].Peso < 1e8f && (mejor < 0 || ped[k].Peso < ped[mejor].Peso)) mejor = k;
                if (mejor < 0) { if (l.enabled) l.enabled = false; continue; } Pedido p = ped[mejor]; ped[mejor].Peso = 1e9f; l.transform.SetPositionAndRotation(p.Pos, p.Rot); LightType tipo = p.Angulo > 0f ? LightType.Spot : LightType.Point; if (l.type != tipo) l.type = tipo; l.color = p.Color; l.range = p.Rango; l.intensity = p.Fuerza; if (p.Angulo > 0f) { l.spotAngle = p.Angulo; l.innerSpotAngle = p.Angulo * 0.45f; } if (!l.enabled) l.enabled = true;
            }
            n = 0;
        }
        public void Apagar() { n = 0; for (int i = 0; i < luz.Length; i++) luz[i].enabled = false; }
    }
}
