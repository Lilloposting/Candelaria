using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Pv = Cande.Previa;

namespace Cande.Vista
{
    /// <summary>Elemento que se dibuja con PincelHub (íconos, barras, velos). El arte de las pantallas de la disco pasa por aquí.</summary>
    internal sealed class DibujoHub : VisualElement
    {
        static readonly Pv.PincelHub P = new Pv.PincelHub(); static bool aviso; readonly Action<Pv.PincelHub, float, float> pinta;
        public DibujoHub(Action<Pv.PincelHub, float, float> pinta, string clases = "") { this.pinta = pinta; pickingMode = PickingMode.Ignore; KitHub.Clases(this, clases); generateVisualContent += Generar; }
        void Generar(MeshGenerationContext m)
        {
            Rect r = contentRect; if (!(r.width >= 1f) || !(r.height >= 1f)) return; P.Limpiar(); P.Orilla = KitHub.Pixel; try { pinta(P, r.width, r.height); } catch (Exception e) { if (!aviso) { aviso = true; Debug.LogException(e); } return; }
            if (P.Ni == 0) return; MeshWriteData d = m.Allocate(P.Nv, P.Ni); Vertex v = new Vertex(); for (int i = 0; i < P.Nv; i++) { uint c = P.C[i]; v.position = new Vector3(P.X[i] + r.x, P.Y[i] + r.y, Vertex.nearZ); v.tint = KitHub.Tinte(c & 0xFFFFFFu, (byte)(c >> 24)); d.SetNextVertex(v); }
            for (int i = 0; i < P.Ni; i++) d.SetNextIndex(P.I[i]);
        }
    }

    /// <summary>Un pedazo de textura con las puntas redondas: retratos en 3D y fotos del muro.</summary>
    internal sealed class FotoHub : VisualElement
    {
        readonly Func<Texture> cual; readonly float radio; Texture puesta; Rect uv = new Rect(0f, 0f, 1f, 1f); uint tinte = 0xFFFFFF, fondo = 0x2C2A32;
        /// <summary>cual: la textura, o null mientras no esté (se ve un color liso).</summary>
        public FotoHub(Func<Texture> cual, float radio, string clases = "") { this.cual = cual; this.radio = radio; pickingMode = PickingMode.Ignore; KitHub.Clases(this, clases); generateVisualContent += Generar; }
        public FotoHub Pedazo(float[] q) { Rect r = q != null ? new Rect(q[0], q[1], q[2] - q[0], q[3] - q[1]) : new Rect(0f, 0f, 1f, 1f); if (r.x != uv.x || r.y != uv.y || r.width != uv.width) { uv = r; MarkDirtyRepaint(); } return this; }
        public FotoHub Tinte(uint c) { if (c != tinte) { tinte = c; MarkDirtyRepaint(); } return this; }
        public FotoHub Fondo(uint c) { if (c != fondo) { fondo = c; MarkDirtyRepaint(); } return this; }
        /// <summary>Llamar de vez en cuando: si la foto llegó o cambió, se vuelve a dibujar.</summary>
        public void Mirar() { Texture t = cual != null ? cual() : null; if (t != puesta) { puesta = t; MarkDirtyRepaint(); } }
        public bool Puesta { get { return puesta != null; } }
        void Generar(MeshGenerationContext m)
        {
            Rect r = contentRect; if (!(r.width >= 2f) || !(r.height >= 2f)) return; const int k = 6; float rr = Mathf.Min(radio, Mathf.Min(r.width, r.height) * 0.5f), ex = Mathf.Max(r.width, r.height), mx = (1f - r.width / ex) * 0.5f, my = (1f - r.height / ex) * 0.5f; int n = 4 * (k + 1); MeshWriteData d = m.Allocate(n + 1, n * 3, puesta); Vertex v = new Vertex(); v.tint = puesta != null ? KitHub.Tinte(tinte, 255) : KitHub.Tinte(fondo, 255);
            for (int i = -1; i < n; i++)
            {
                float x = r.width * 0.5f, y = r.height * 0.5f; if (i >= 0) { int q = i / (k + 1); float a = (q + (i % (k + 1)) / (float)k) * Mathf.PI * 0.5f; x = (q == 0 || q == 3 ? r.width - rr : rr) + Mathf.Cos(a) * rr; y = (q < 2 ? r.height - rr : rr) + Mathf.Sin(a) * rr; }
                v.position = new Vector3(r.x + x, r.y + y, Vertex.nearZ); float u = mx + x / ex, w = 1f - (my + y / ex); v.uv = new Vector2(uv.x + uv.width * u, uv.y + uv.height * w); d.SetNextVertex(v);          // se recorta al medio, sin estirar
            }
            for (int i = 0; i < n; i++) { d.SetNextIndex(0); d.SetNextIndex((ushort)(1 + i)); d.SetNextIndex((ushort)(1 + (i + 1) % n)); }
        }
    }

    internal sealed class BotonHub : Button
    {
        public BotonHub(string texto, Action hacer, string clases = "") : base(() => { KitHub.Suena("clic"); if (hacer != null) hacer(); }) { RemoveFromClassList("unity-button"); AddToClassList("hb-t"); AddToClassList("hb-b"); KitHub.Clases(this, clases); text = texto ?? ""; enableRichText = false; RegisterCallback<PointerEnterEvent>(e => { if (enabledInHierarchy) KitHub.Suena("pasar"); }); }
    }

    /// <summary>Atajos para armar las pantallas de la disco. Los estilos están en Resources/UI/Hub.uss (se escriben en Herramientas/net/VerHub/Hub.uss).</summary>
    internal static class KitHub
    {
        public static void Suena(string clave) { if (SistemaHub.Sonar != null) SistemaHub.Sonar(clave); }
        public static void Clases(VisualElement v, string clases) { if (string.IsNullOrEmpty(clases)) return; foreach (string c in clases.Split(' ')) if (c != "") v.AddToClassList(c); }
        public static VisualElement Caja(string clases, params VisualElement[] hijos) { VisualElement v = new VisualElement(); v.pickingMode = PickingMode.Ignore; Clases(v, clases); foreach (VisualElement h in hijos) if (h != null) v.Add(h); return v; }
        /// <summary>Caja que recibe el mouse.</summary>
        public static VisualElement Panel(string clases, params VisualElement[] hijos) { VisualElement v = Caja(clases, hijos); v.pickingMode = PickingMode.Position; return v; }
        public static Label Texto(string s, string clases = "") { Label l = new Label(s ?? ""); l.enableRichText = false; l.pickingMode = PickingMode.Ignore; l.AddToClassList("hb-t"); Clases(l, clases); return l; }
        /// <summary>Ícono de EstampasHub: recuerdos por el id de su final, y celular, billetera, llaves, bolsillo, mano, puerta, candado, ojo.</summary>
        public static DibujoHub Icono(Func<string> clave, float tam, string clases = "", float alfa = 1f) { DibujoHub d = new DibujoHub((p, w, h) => { string k = clave(); if (string.IsNullOrEmpty(k)) return; float s = Mathf.Min(w, h) / 100f; p.Alfa = alfa; p.Mover((w - 100f * s) * 0.5f, (h - 100f * s) * 0.5f, 0f, s); p.Orilla = Pixel; Pv.EstampasHub.Icono(p, k); }, clases); Cuadrado(d, tam); return d; }
        public static DibujoHub Icono(string clave, float tam, string clases = "", float alfa = 1f) { return Icono(() => clave, tam, clases, alfa); }
        public static T Cuadrado<T>(T v, float t) where T : VisualElement { v.style.width = t; v.style.height = t; v.style.flexShrink = 0f; return v; }
        /// <summary>Retrato del monito, en 3D. pide: ficha de ahora.</summary>
        public static FotoHub Cara(Func<string> ficha, float tam, float radio, string clases = "") { FotoHub f = new FotoHub(() => { string k = ficha(); return string.IsNullOrEmpty(k) || SistemaHub.RetratoDe == null ? null : SistemaHub.RetratoDe(k); }, radio, clases); if (tam > 0f) Cuadrado(f, tam); return f; }
        public static VisualElement Tecla(string s, string clases = "") { return Caja("hb-tecla " + clases, Texto(s, "hb-tecla-t")); }
        public static ScrollView Rollo(string clases = "") { ScrollView s = new ScrollView(ScrollViewMode.Vertical); s.horizontalScrollerVisibility = ScrollerVisibility.Hidden; Clases(s, "hb-rollo " + clases); return s; }

        public static void Ver(VisualElement v, bool si) { DisplayStyle d = si ? DisplayStyle.Flex : DisplayStyle.None; if (v.style.display != d) v.style.display = d; }
        public static bool SeVe(VisualElement v) { return v.style.display != DisplayStyle.None; }
        public static void Poner(TextElement l, string s) { if (s == null) s = ""; if (l.text != s) l.text = s; }
        public static void Clase(VisualElement v, string c, bool si) { if (v.ClassListContains(c) != si) v.EnableInClassList(c, si); }
        public static void Mover(VisualElement v, float x, float y) { v.style.translate = new Translate(new Length(x), new Length(y)); }
        public static void Alfa(VisualElement v, float a) { v.style.opacity = Mathf.Clamp01(a); }
        public static void Escala(VisualElement v, float s) { v.style.scale = new Scale(new Vector3(s, s, 1f)); }
        public static float Rebote(float t) { t = Mathf.Clamp01(t) - 1f; return 1f + t * t * (2.7f * t + 1.7f); }
        public static float Frena(float t) { t = 1f - Mathf.Clamp01(t); return 1f - t * t * t; }
        public static uint Rgb(string hex, uint def) { string h = (hex ?? "").TrimStart('#'); uint v; return h.Length == 6 && uint.TryParse(h, System.Globalization.NumberStyles.HexNumber, System.Globalization.CultureInfo.InvariantCulture, out v) ? v : def; }
        public static uint Mezcla(uint a, uint b, float t) { return Pv.PintaHub.Mezcla(a, b, t); }
        /// <summary>Color de texto que se lea sobre lo oscuro.</summary>
        public static Color Legible(uint c) { for (int i = 0; i < 6 && ((c >> 16 & 255) * 0.299f + (c >> 8 & 255) * 0.587f + (c & 255) * 0.114f) / 255f < 0.52f; i++) c = Mezcla(c, 0xFFFFFFu, 0.18f); return new Color32((byte)(c >> 16), (byte)(c >> 8), (byte)c, 255); }

        // El proyecto mezcla en espacio lineal: se corrige la opacidad según la luz del color, igual que hace la interfaz (Lienzo.AlfaLineal).
        static bool lineal; static byte[] tabla; static float L(float x) { return Mathf.Pow(Mathf.Clamp01(x), 2.2f); }
        public static Color32 Tinte(uint c, byte a)
        {
            byte r = (byte)(c >> 16), g = (byte)(c >> 8), b = (byte)c; if (!lineal || a == 0 || a == 255) return new Color32(r, g, b, a);
            if (tabla == null) { tabla = new byte[32 * 256]; for (int i = 0; i < 32; i++) for (int k = 0; k < 256; k++) { float luz = i / 31f, x = k / 255f, f = luz > 0.42f ? 0.13f : 0.36f, d = L(luz) - L(f); tabla[i * 256 + k] = (byte)Mathf.RoundToInt((Mathf.Abs(d) < 0.02f ? x : Mathf.Clamp01((L(luz * x + f * (1f - x)) - L(f)) / d)) * 255f); } }
            return new Color32(r, g, b, tabla[((r * 77 + g * 150 + b * 29) >> 11) * 256 + a]);
        }

        // ---------- panel ----------
        /// <summary>Unidades del panel que mide un pixel de pantalla.</summary>
        public static float Pixel = 1f; static int alto; static Font titulo;
        /// <summary>Arma el panel propio, justo debajo del de la interfaz (que se esconde cuando algo de aquí tapa todo): así la pausa, el celular y los avisos quedan encima. Devuelve la capa donde se cuelgan las pantallas.</summary>
        public static VisualElement Panel()
        {
            lineal = QualitySettings.activeColorSpace == ColorSpace.Linear; PanelSettings a = Resources.Load<PanelSettings>("UI/Panel"), p = a != null ? UnityEngine.Object.Instantiate(a) : ScriptableObject.CreateInstance<PanelSettings>(); p.name = "Panel de la disco"; ThemeStyleSheet t = Resources.Load<ThemeStyleSheet>("UI/Tema"); if (t != null) p.themeStyleSheet = t; p.scaleMode = PanelScaleMode.ScaleWithScreenSize; p.referenceResolution = new Vector2Int(1600, 900); p.screenMatchMode = PanelScreenMatchMode.Expand; p.sortingOrder = 9.5f;
            GameObject g = new GameObject("Interfaz de la disco"); UnityEngine.Object.DontDestroyOnLoad(g); UIDocument d = g.AddComponent<UIDocument>(); d.panelSettings = p; VisualElement r = d.rootVisualElement, capa = Caja("hb-capa"); if (r == null) { Debug.LogError("UI Toolkit no entregó la raíz de la disco"); return capa; } r.pickingMode = PickingMode.Ignore; r.style.position = Position.Absolute; r.style.left = 0f; r.style.top = 0f; r.style.right = 0f; r.style.bottom = 0f;
            StyleSheet uss = Resources.Load<StyleSheet>("UI/Hub"); if (uss != null) capa.styleSheets.Add(uss); else Debug.LogWarning("Falta Resources/UI/Hub.uss"); Font f = Resources.Load<Font>("UI/CandeTexto"); titulo = Resources.Load<Font>("UI/CandeTitulo"); if (f != null) capa.style.unityFontDefinition = FontDefinition.FromFont(f); r.Add(capa); return capa;
        }
        /// <summary>Letra gorda para todo lo que tenga la clase "tt". Llamarlo sobre lo que se arme.</summary>
        public static T Titulos<T>(T v) where T : VisualElement { Gorda(v); return v; }
        static void Gorda(VisualElement v) { if (titulo == null) return; if (v.ClassListContains("tt")) v.style.unityFontDefinition = FontDefinition.FromFont(titulo); int n = v.childCount; for (int i = 0; i < n; i++) Gorda(v[i]); }
        public static void Medir() { if (Screen.height == alto) return; alto = Screen.height; Pixel = Mathf.Clamp(900f / Mathf.Max(200f, Mathf.Min(Screen.height, Screen.width * 9f / 16f)), 0.25f, 3f); }

        // ---------- texto ----------
        public static string[] Partes(string s, int n) { string[] r = new string[n]; for (int i = 0; i < n; i++) r[i] = ""; if (s == null) return r; int a = 0; for (int i = 0; i < n; i++) { int b = i == n - 1 ? -1 : s.IndexOf('|', a); if (b < 0) { r[i] = s.Substring(a).Trim(); break; } r[i] = s.Substring(a, b - a).Trim(); a = b + 1; } return r; }
        public static string Primera(string s) { return string.IsNullOrEmpty(s) ? "" : char.ToUpperInvariant(s[0]) + s.Substring(1); }
        /// <summary>"Tala", "Tala y Pepo", "Tala, Pepo y Abdo".</summary>
        public static string Juntar(IList<string> l) { string r = ""; for (int i = 0; i < l.Count; i++) r += (i == 0 ? "" : i < l.Count - 1 ? ", " : l[i].Length > 0 && "iIíÍ".IndexOf(l[i][0]) >= 0 ? " e " : " y ") + l[i]; return r; }
        public static string Cosa(string c) { string t = Cosas.Tipo(c); return t == Cosas.Llaves ? "Llaves" : t == Cosas.Billetera ? "Billetera" : t == Cosas.Celular ? "Celular" : Primera(t); }
    }
}
