using System.Collections.Generic;
using Cande.Minijuegos;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>
    /// Sube un nivel del Pincel a UI Toolkit: los triángulos por generateVisualContent y los textos con etiquetas que se reusan.
    /// Usa MeshGenerationContext.Allocate, que existe en 2021.3 y en 6000.7 (Painter2D no está en 2021.3).
    /// </summary>
    internal sealed class LaminaMini : VisualElement
    {
        sealed class Ficha { public Label L; public string S = ""; public float Tam = -1f; public int Alinea = 9; public Color32 C, Filo; public bool ConFilo, Se = true, Primera = true; }
        const float AnchoTexto = 1800f; readonly Capa capa; readonly Font letra; readonly List<Ficha> fichas = new List<Ficha>(); static bool aviso;

        public LaminaMini(Capa capa, Font letra, float esquinas)
        {
            this.capa = capa; this.letra = letra; pickingMode = PickingMode.Ignore; style.position = Position.Absolute; style.left = 0f; style.top = 0f; style.right = 0f; style.bottom = 0f;
            if (esquinas > 0f) { style.overflow = Overflow.Hidden; style.borderTopLeftRadius = esquinas; style.borderTopRightRadius = esquinas; style.borderBottomLeftRadius = esquinas; style.borderBottomRightRadius = esquinas; }
            generateVisualContent += Generar;
        }

        void Generar(MeshGenerationContext m)
        {
            if (capa.Ni == 0 || capa.Nv == 0) return; MeshWriteData d = m.Allocate(capa.Nv, capa.Ni); if (d == null || d.vertexCount < capa.Nv) { if (!aviso) { aviso = true; Debug.LogWarning("Minijuegos: UI Toolkit no entregó la malla"); } return; }
            Vertex v = new Vertex(); for (int i = 0; i < capa.Nv; i++) { Tono t = capa.C[i]; v.position = new Vector3(capa.X[i], capa.Y[i], Vertex.nearZ); v.tint = new Color32(t.R, t.G, t.B, t.A); d.SetNextVertex(v); } for (int i = 0; i < capa.Ni; i++) d.SetNextIndex(capa.I[i]);
        }

        /// <summary>Después de dibujar en el Pincel. Los estilos se tocan aquí y nunca dentro de Generar.</summary>
        public void Refrescar()
        {
            MarkDirtyRepaint(); int n = capa.Textos.Count; while (fichas.Count < n) fichas.Add(Nueva());
            for (int i = 0; i < fichas.Count; i++)
            {
                Ficha f = fichas[i]; bool se = i < n; if (f.Se != se) { f.Se = se; f.L.style.display = se ? DisplayStyle.Flex : DisplayStyle.None; } if (!se) continue; Letrero q = capa.Textos[i]; IStyle s = f.L.style;
                if (f.S != q.S) { f.S = q.S; f.L.text = q.S; }
                if (f.Tam != q.Tam) { f.Tam = q.Tam; s.fontSize = q.Tam; s.height = q.Tam * 2f; s.top = -q.Tam; f.Primera = true; }
                if (f.Alinea != q.Alinea) { f.Alinea = q.Alinea; s.unityTextAlign = q.Alinea < 0 ? TextAnchor.MiddleLeft : q.Alinea > 0 ? TextAnchor.MiddleRight : TextAnchor.MiddleCenter; s.left = q.Alinea < 0 ? 0f : q.Alinea > 0 ? -AnchoTexto : -AnchoTexto * 0.5f; s.transformOrigin = new StyleTransformOrigin(new TransformOrigin(new Length(q.Alinea < 0 ? 0f : q.Alinea > 0 ? 100f : 50f, LengthUnit.Percent), new Length(50f, LengthUnit.Percent), 0f)); }
                Color32 c = De(q.C, q.Alfa), o = De(q.Filo, q.Alfa); if (f.Primera || !Igual(c, f.C)) { f.C = c; s.color = (Color)c; }
                bool con = q.Filo.A > 0; if (f.Primera || con != f.ConFilo || con && !Igual(o, f.Filo)) { f.ConFilo = con; f.Filo = o; s.unityTextOutlineColor = (Color)o; s.unityTextOutlineWidth = con ? Mathf.Clamp(q.Tam * 0.055f, 1f, 6f) : 0f; s.textShadow = new StyleTextShadow(new TextShadow { offset = new Vector2(0f, con ? q.Tam * 0.07f : 0f), blurRadius = 0f, color = con ? (Color)o : Color.clear }); }
                f.Primera = false; s.translate = new StyleTranslate(new Translate(new Length(q.X), new Length(q.Y), 0f)); s.rotate = new StyleRotate(new Rotate(new Angle(q.Giro * Mathf.Rad2Deg))); s.scale = new StyleScale(new Scale(new Vector3(q.Esc, q.Esc, 1f)));
            }
        }
        static Color32 De(Tono t, float alfa) { return new Color32(t.R, t.G, t.B, (byte)Mathf.Clamp(t.A * alfa, 0f, 255f)); }
        static bool Igual(Color32 a, Color32 b) { return a.r == b.r && a.g == b.g && a.b == b.b && a.a == b.a; }
        Ficha Nueva()
        {
            Label l = new Label { pickingMode = PickingMode.Ignore, enableRichText = false }; IStyle s = l.style; s.position = Position.Absolute; s.width = AnchoTexto; s.marginLeft = 0f; s.marginRight = 0f; s.marginTop = 0f; s.marginBottom = 0f; s.paddingLeft = 0f; s.paddingRight = 0f; s.paddingTop = 0f; s.paddingBottom = 0f; s.whiteSpace = WhiteSpace.NoWrap; s.overflow = Overflow.Visible;
            if (letra != null) { s.unityFontDefinition = new StyleFontDefinition(letra); s.unityFontStyleAndWeight = FontStyle.Normal; } else s.unityFontStyleAndWeight = FontStyle.Bold; Add(l); return new Ficha { L = l };
        }
    }
}
