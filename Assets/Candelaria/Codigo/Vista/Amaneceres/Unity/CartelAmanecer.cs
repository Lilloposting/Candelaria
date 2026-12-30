using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>Lo que va en 2D encima de la maqueta: franjas de cine, hora, título, bajada, quiénes amanecieron ahí y el negro de los cortes.</summary>
    internal sealed class CartelAmanecer
    {
        readonly VisualElement raiz, izq, arriba, abajo, caja, negro; readonly Label hora, titulo, bajada, quien, seguir, cuenta; readonly GameObject objeto;
        static readonly Color Crema = new Color32(0xfd, 0xf3, 0xd6, 255), Suave = new Color32(0xcf, 0xc4, 0xac, 255);

        public CartelAmanecer(Transform padre)
        {
            PanelSettings a = Resources.Load<PanelSettings>("UI/Panel"), p = a != null ? Object.Instantiate(a) : ScriptableObject.CreateInstance<PanelSettings>(); p.name = "Panel del amanecer"; ThemeStyleSheet t = Resources.Load<ThemeStyleSheet>("UI/Tema"); if (t != null) p.themeStyleSheet = t;
            p.scaleMode = PanelScaleMode.ScaleWithScreenSize; p.referenceResolution = new Vector2Int(1600, 900); p.screenMatchMode = PanelScreenMatchMode.Expand; p.sortingOrder = 40f;
            objeto = new GameObject("Cartel del amanecer"); objeto.SetActive(false); objeto.transform.SetParent(padre, false); UIDocument d = objeto.AddComponent<UIDocument>(); d.panelSettings = p; objeto.SetActive(true); Font fx = Resources.Load<Font>("UI/CandeTexto"), ft = Resources.Load<Font>("UI/CandeTitulo"); if (ft == null) ft = fx;
            raiz = Lleno(new VisualElement()); raiz.style.color = Crema; if (fx != null) raiz.style.unityFontDefinition = FontDefinition.FromFont(fx);
            izq = new VisualElement(); izq.pickingMode = PickingMode.Ignore; izq.style.position = Position.Absolute; izq.style.left = 0; izq.style.top = 0; izq.style.bottom = 0; izq.style.width = 900; izq.generateVisualContent += Degrade; raiz.Add(izq);
            arriba = Franja(true); abajo = Franja(false); caja = new VisualElement(); caja.style.position = Position.Absolute; caja.style.left = 84; caja.style.bottom = 128; caja.style.width = 510; caja.style.alignItems = Align.FlexStart; raiz.Add(caja);
            hora = Texto(21, new Color32(0x3a, 0x1f, 0x0c, 255), ft); hora.style.backgroundColor = (Color)new Color32(0xfd, 0xb4, 0x3a, 255); hora.style.borderTopLeftRadius = hora.style.borderTopRightRadius = hora.style.borderBottomLeftRadius = hora.style.borderBottomRightRadius = 11; hora.style.paddingLeft = hora.style.paddingRight = 14; hora.style.paddingTop = 4; hora.style.paddingBottom = 5;
            titulo = Texto(60, new Color32(0xff, 0xe9, 0xb8, 255), ft); titulo.style.marginTop = 12; titulo.style.marginBottom = 10; titulo.style.textShadow = new TextShadow { offset = new Vector2(0f, 5f), blurRadius = 0f, color = new Color32(0x7a, 0x2c, 0x4a, 255) }; bajada = Texto(24, new Color32(0xf3, 0xe3, 0xbd, 255), null); quien = Texto(19, Suave, null); quien.style.marginTop = 20;
            caja.Add(hora); caja.Add(titulo); caja.Add(bajada); caja.Add(quien); seguir = Texto(17, Suave, null); seguir.style.position = Position.Absolute; seguir.style.right = 40; seguir.style.bottom = 15; raiz.Add(seguir); cuenta = Texto(17, Suave, ft); cuenta.style.position = Position.Absolute; cuenta.style.left = 84; cuenta.style.bottom = 15; raiz.Add(cuenta);
            negro = Lleno(new VisualElement()); negro.style.backgroundColor = new Color(0.02f, 0.016f, 0.035f, 1f); raiz.Add(negro); VisualElement r = d.rootVisualElement; if (r == null) Debug.LogError("UI Toolkit no entregó la raíz del amanecer"); else { r.pickingMode = PickingMode.Ignore; Lleno(r); r.Add(raiz); raiz.pickingMode = PickingMode.Position; }     // tapada: los clics no llegan a lo de abajo
            raiz.style.display = DisplayStyle.None;
        }
        /// <summary>El oscuro de la izquierda, que deja leer el título encima de la maqueta.</summary>
        static void Degrade(MeshGenerationContext c)
        {
            const int n = 12; float w = c.visualElement.layout.width, h = c.visualElement.layout.height; if (!(w > 1f) || !(h > 1f)) return; MeshWriteData m = c.Allocate(n * 2 + 2, n * 6); for (int i = 0; i <= n; i++) { float k = 1f - i / (float)n; Color32 q = new Color32(4, 4, 9, (byte)(196f * k * k * (3f - 2f * k))); m.SetNextVertex(new Vertex { position = new Vector3(w * i / n, 0f, Vertex.nearZ), tint = q }); m.SetNextVertex(new Vertex { position = new Vector3(w * i / n, h, Vertex.nearZ), tint = q }); }
            for (int i = 0; i < n; i++) { ushort a = (ushort)(i * 2); m.SetNextIndex(a); m.SetNextIndex((ushort)(a + 2)); m.SetNextIndex((ushort)(a + 3)); m.SetNextIndex(a); m.SetNextIndex((ushort)(a + 3)); m.SetNextIndex((ushort)(a + 1)); }
        }
        static VisualElement Lleno(VisualElement v) { v.style.position = Position.Absolute; v.style.left = 0; v.style.top = 0; v.style.right = 0; v.style.bottom = 0; v.pickingMode = PickingMode.Ignore; return v; }
        VisualElement Franja(bool alto) { VisualElement v = new VisualElement(); v.pickingMode = PickingMode.Ignore; v.style.position = Position.Absolute; v.style.left = 0; v.style.right = 0; v.style.height = 54; if (alto) v.style.top = 0; else v.style.bottom = 0; v.style.backgroundColor = new Color(0.031f, 0.027f, 0.05f, 1f); raiz.Add(v); return v; }
        static Label Texto(float tam, Color c, Font f) { Label l = new Label(); l.pickingMode = PickingMode.Ignore; l.style.fontSize = tam; l.style.color = c; l.style.whiteSpace = WhiteSpace.Normal; l.style.marginLeft = l.style.marginRight = l.style.marginTop = l.style.marginBottom = 0; l.style.paddingLeft = l.style.paddingRight = l.style.paddingTop = l.style.paddingBottom = 0; if (f != null) l.style.unityFontDefinition = FontDefinition.FromFont(f); return l; }

        public void Escribir(string h, string t, string b, string q, string n) { hora.text = h; titulo.text = t; titulo.style.fontSize = t.Length > 26 ? 50 : 60; bajada.text = b; quien.text = q; cuenta.text = n; seguir.text = "Clic para seguir"; }
        public void Ver(bool si) { raiz.style.display = si ? DisplayStyle.Flex : DisplayStyle.None; }
        /// <summary>tapa: cuánto negro. t: segundos desde que se ve la maqueta (los textos entran de a uno). fuera: 0..1 mientras se van. Con t negativo solo queda el negro.</summary>
        public void Cuadro(float tapa, float t, float fuera)
        {
            negro.style.opacity = Mathf.Clamp01(tapa); negro.style.display = tapa > 0.001f ? DisplayStyle.Flex : DisplayStyle.None; bool hay = t >= 0f; DisplayStyle s = hay ? DisplayStyle.Flex : DisplayStyle.None; izq.style.display = caja.style.display = arriba.style.display = abajo.style.display = seguir.style.display = cuenta.style.display = s; if (!hay) return;
            Entra(hora, t - 0.55f, fuera); Entra(titulo, t - 0.75f, fuera); Entra(bajada, t - 1.25f, fuera); Entra(quien, t - 1.75f, fuera); seguir.style.opacity = Mathf.Clamp01((t - 1.6f) * 1.5f) * (1f - fuera) * 0.8f;
        }
        static void Entra(VisualElement v, float t, float fuera) { float k = Mathf.Clamp01(t / 0.45f), r = 1f - k; k = 1f - r * r * r; v.style.opacity = k * (1f - fuera); v.style.translate = new Translate(-46f * (1f - k), 0f, 0f); }
    }
}
