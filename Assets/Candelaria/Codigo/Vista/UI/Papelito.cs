using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>El papelito que reparte el segurito: se te pega en la cara y tapa un tercio de la pantalla unos segundos (evento Efecto "papelito", N = segundos, solo para quien lo recibió). Siempre está abierta; sin papelito no dibuja.</summary>
    public sealed class Papelito : Pantalla
    {
        VisualElement hoja; float t, dura; int lado = 1;
        protected override void Armar()
        {
            Tinta tinta = new Tinta(52, 58, 92);
            Lienzo papel = new Lienzo((q, w, h) =>
            {
                q.Convexo(new Tinta(0, 0, 0, 70), 14f, 20f, w - 6f, 12f, w - 12f, h - 2f, 8f, h - 8f); q.Convexo(new Tinta(250, 246, 228), new Tinta(226, 218, 194), 6f, 10f, w - 12f, 4f, w - 18f, h - 12f, 0f, h - 18f);
                for (int i = 0; i < 5; i++) { float y = h * (0.62f + i * 0.065f); q.Linea(46f, y, w - (i == 4 ? w * 0.45f : 62f), y - 3f, 5f, tinta.Con(0.25f)); } q.Linea(8f, h * 0.40f, w - 16f, h * 0.36f, 3f, new Tinta(190, 180, 150, 150)); q.Linea(w * 0.52f, 8f, w * 0.49f, h - 14f, 3f, new Tinta(190, 180, 150, 110));
                q.Circulo(w * 0.5f, 26f, 11f, new Tinta(229, 83, 61)); q.Circulo(w * 0.5f - 3f, 23f, 4f, new Tinta(255, 190, 170));
            }, "todo");
            Label a = Ui.Texto("AVISO DE SEGURIDAD", "tt"), b = Ui.Texto("Le recomendamos\ncerrar bien sus puertas", "tt"); foreach (Label l in new[] { a, b }) { l.style.position = Position.Absolute; l.style.left = 30f; l.style.right = 40f; l.style.color = Ui.C(tinta); l.style.unityTextAlign = TextAnchor.MiddleCenter; l.style.whiteSpace = WhiteSpace.Normal; }
            a.style.top = 62f; a.style.fontSize = 30f; b.style.top = 128f; b.style.fontSize = 42f;
            hoja = Ui.Movil(Ui.Caja("", papel, a, b)); IStyle s = hoja.style; s.position = Position.Absolute; s.width = 560f; s.height = 640f; s.top = 130f; s.left = new Length(50f, LengthUnit.Percent); s.marginLeft = -280f; Raiz.Add(hoja); Ui.Ver(hoja, false);
        }
        public void Quitar() { dura = 0f; Ui.Ver(hoja, false); }
        public override void AlEvento(in Evento e)
        {
            if (e.Tipo != TipoEvento.Efecto || e.Txt != "papelito" || U.P == null || e.Para >= 0 && e.Para != U.P.MiSlot) return; if (e.Para < 0 && (U.Mio == null || e.A != U.Mio.MonitoId)) return;
            if (dura <= 0f) { t = 0f; lado = -lado; } else t = Mathf.Min(t, 0.4f); dura = e.N > 0.5f ? e.N : 8f; Ui.Ver(hoja, true); Ui.Sonar("abrir");
        }
        public override void Cuadro(float dt)
        {
            if (dura <= 0f) return; t += dt; if (t >= dura) { Quitar(); return; }
            float entra = 1f - Mathf.Pow(1f - Mathf.Clamp01(t * 3.2f), 3f), sale = Mathf.Clamp01((t - dura + 0.9f) / 0.9f); sale *= sale;        // llega de un manotazo y después se despega
            Ui.Mover(hoja, lado * (210f + (1f - entra) * 900f) + Mathf.Sin(t * 1.7f) * 6f, sale * 1100f + Mathf.Sin(t * 2.3f) * 4f); hoja.style.rotate = new Rotate(new Angle(lado * 5f + Mathf.Sin(t * 1.9f) * 1.6f + sale * lado * 35f));
        }
    }
}
