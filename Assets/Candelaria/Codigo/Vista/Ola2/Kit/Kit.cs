using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista.Ola2
{
    /// <summary>Elemento que se dibuja con Pluma.</summary>
    public sealed class Dibujo : VisualElement
    {
        static readonly Pluma P = new Pluma(); static bool aviso; readonly Action<Pluma, float, float> pinta;
        public Dibujo(Action<Pluma, float, float> pinta, string clases = "") { this.pinta = pinta; pickingMode = PickingMode.Ignore; Kit.Clases(this, clases); generateVisualContent += Generar; }
        public void Repintar() { MarkDirtyRepaint(); }
        void Generar(MeshGenerationContext m)
        {
            Rect r = contentRect; if (!(r.width >= 1f) || !(r.height >= 1f)) return; P.Limpiar(); P.Pixel = Kit.Pixel;
            try { pinta(P, r.width, r.height); } catch (Exception e) { if (!aviso) { aviso = true; Debug.LogException(e); } return; }
            if (P.Ni == 0) return; MeshWriteData d = m.Allocate(P.Nv, P.Ni); Vertex v = new Vertex(); bool lineal = Kit.Lineal;
            for (int i = 0; i < P.Nv; i++) { Tono c = P.C[i]; v.position = new Vector3(P.X[i] + r.x, P.Y[i] + r.y, Vertex.nearZ); v.tint = new Color32(c.R, c.G, c.B, lineal && c.A > 0 && c.A < 255 ? Kit.Corregir(c) : c.A); d.SetNextVertex(v); }
            for (int i = 0; i < P.Ni; i++) d.SetNextIndex(P.I[i]);
        }
    }

    /// <summary>Botón sin el estilo de Unity.</summary>
    public sealed class Toca : Button
    {
        public Toca(string texto, Action hacer, string clases = "") : base(() => { Kit.Suena("clic"); if (hacer != null) hacer(); }) { RemoveFromClassList("unity-button"); AddToClassList("o2-t"); AddToClassList("o2-b"); Kit.Clases(this, clases); text = texto ?? ""; enableRichText = false; }
    }

    /// <summary>Atajos para armar pantallas de la ola 2, y los enchufes con la interfaz: con ellos usa sus retratos, sonidos y letra; sin ellos dibuja los propios.</summary>
    public static class Kit
    {
        /// <summary>Retrato de una ficha (jugable o npc) con ese tamaño. Sin enchufe se dibuja una cara simple.</summary>
        public static Func<string, float, VisualElement> CaraDe;
        /// <summary>Sonido de interfaz: clic, abrir, cerrar, mensaje, acierto, fallo, gano, tic.</summary>
        public static Action<string> Sonar;
        public static void Suena(string clave) { if (Sonar != null) Sonar(clave); }

        /// <summary>Dibujo de un item con ese tamaño, o null si la interfaz no lo conoce. Sin enchufe se usan los de Dibujos.</summary>
        public static Func<string, float, VisualElement> ItemDe;
        /// <summary>Dónde está la cabeza de esa entidad. Sin enchufe se calcula desde los pies.</summary>
        public static Func<int, Vector3> CabezaDe;
        public static Vector3 Cabeza(EntidadVista e)
        { Vector3 pies = e.Pos.U(); if (CabezaDe != null) { Vector3 c = CabezaDe(e.Id); if ((c - pies).sqrMagnitude < 9f) return c; } bool echado = e.Pose == Estado.Durmiendo || e.Pose == Estado.Muerto || e.Pose == Estado.Caido || e.Pose == Estado.Flop; return pies + Vector3.up * (echado ? 0.5f : 1.65f); }
        public static VisualElement Item(string clave, float tam, Tono? tinta = null)
        { string k = Cosas.Tipo(clave); VisualElement v = ItemDe != null && Dibujos.Propio(k) == "" ? ItemDe(k, tam) : null; return v ?? Icono(Dibujos.DeCosa(k), tam, tinta ?? Dibujos.Tinte(k)); }

        // ---------- elementos ----------
        public static void Clases(VisualElement v, string clases) { if (string.IsNullOrEmpty(clases)) return; foreach (string c in clases.Split(' ')) if (c != "") v.AddToClassList(c); }
        public static VisualElement Caja(string clases, params VisualElement[] hijos) { VisualElement v = new VisualElement(); v.pickingMode = PickingMode.Ignore; Clases(v, clases); foreach (VisualElement h in hijos) if (h != null) v.Add(h); return v; }
        /// <summary>Caja que recibe el mouse.</summary>
        public static VisualElement Panel(string clases, params VisualElement[] hijos) { VisualElement v = Caja(clases, hijos); v.pickingMode = PickingMode.Position; return v; }
        public static Label Texto(string s, string clases = "") { Label l = new Label(s ?? ""); l.enableRichText = false; l.pickingMode = PickingMode.Ignore; l.AddToClassList("o2-t"); Clases(l, clases); return l; }
        public static VisualElement Icono(string clave, float tam, Tono? c = null, string clases = "")
        { VisualElement v = new Dibujo((p, w, h) => Dibujos.Pintar(p, clave, w * 0.5f, h * 0.5f, Mathf.Min(w, h), c)); Clases(v, clases); Cuadrado(v, tam); return v; }
        public static VisualElement Cara(FichaJugable f, float tam, string clases = "")
        { VisualElement v = f != null && CaraDe != null ? CaraDe(f.Id, tam) : null; if (v == null) v = new Dibujo((p, w, h) => Dibujos.Cara(p, f != null ? Tono.Hex(f.ColorPelaje) : Tono.Crema, f != null ? Tono.Hex(f.ColorSecundario) : Tono.Crema, w * 0.5f, h * 0.54f, Mathf.Min(w, h) * 0.4f)); Clases(v, clases); Cuadrado(v, tam); return v; }
        static void Cuadrado(VisualElement v, float t) { v.style.width = t; v.style.height = t; v.style.flexShrink = 0f; }
        public static VisualElement Tecla(string s) { return Caja("o2-tecla", Texto(s, "o2-tecla-t")); }
        public static ScrollView Rollo(string clases = "") { ScrollView s = new ScrollView(ScrollViewMode.Vertical); s.horizontalScrollerVisibility = ScrollerVisibility.Hidden; s.AddToClassList("rollo"); Clases(s, clases); return s; }

        // ---------- estilos en vivo ----------
        public static void Ver(VisualElement v, bool si) { DisplayStyle d = si ? DisplayStyle.Flex : DisplayStyle.None; if (v.style.display != d) v.style.display = d; }
        public static bool SeVe(VisualElement v) { return v.style.display != DisplayStyle.None; }
        public static void Poner(TextElement l, string s) { if (s == null) s = ""; if (l.text != s) l.text = s; }
        public static void Clase(VisualElement v, string c, bool si) { if (v.ClassListContains(c) != si) v.EnableInClassList(c, si); }
        public static void Mover(VisualElement v, float x, float y) { v.style.translate = new Translate(new Length(x), new Length(y)); }
        public static void Alfa(VisualElement v, float a) { v.style.opacity = Mathf.Clamp01(a); }
        public static void Escala(VisualElement v, float s) { v.style.scale = new Scale(new Vector3(s, s, 1f)); }
        public static void Giro(VisualElement v, float grados) { v.style.rotate = new Rotate(new Angle(grados)); }
        public static Color C(Tono t) { return new Color32(t.R, t.G, t.B, t.A); }
        public static T Movil<T>(T v) where T : VisualElement { v.usageHints = UsageHints.DynamicTransform; return v; }

        // ---------- hoja de estilos y letra ----------
        static StyleSheet hoja; static Font texto, titulo; static bool leyo;
        static void Leer()
        {
            if (leyo) return; leyo = true; hoja = Resources.Load<StyleSheet>("UI/Ola2"); texto = Resources.Load<Font>("UI/CandeTexto"); titulo = Resources.Load<Font>("UI/CandeTitulo"); if (hoja == null) Debug.LogWarning("Falta Resources/UI/Ola2.uss");
            Lineal = QualitySettings.activeColorSpace == ColorSpace.Linear;
        }
        /// <summary>Le pone la hoja de estilos y la letra a una pantalla armada aparte (una app del celular, por ejemplo).</summary>
        public static T Vestir<T>(T v) where T : VisualElement { Leer(); if (hoja != null) v.styleSheets.Add(hoja); if (texto != null) v.style.unityFontDefinition = FontDefinition.FromFont(texto); Titulos(v); return v; }
        /// <summary>Letra gorda para todo lo que tenga la clase "tt". Llamarlo sobre lo que se arme después.</summary>
        public static void Titulos(VisualElement v) { if (titulo == null) return; if (v.ClassListContains("tt")) v.style.unityFontDefinition = FontDefinition.FromFont(titulo); int n = v.childCount; for (int i = 0; i < n; i++) Titulos(v[i]); }

        // ---------- panel ----------
        /// <summary>Capa donde se cuelgan las pantallas. Con la interfaz enchufada es SistemaUI.CapaAjena; sin ella se arma un panel propio.</summary>
        public static Func<VisualElement> CapaDe;
        /// <summary>Los lugares de la interfaz donde se apilan los avisos sin taparse: "arriba", "medio", "derecha" y "abajo" (SistemaUI.Sitio).</summary>
        public static Func<string, VisualElement> SitioDe;
        /// <summary>Hasta dónde bajan los avisos del medio de la pantalla (SistemaUI.FondoAvisos).</summary>
        public static Func<float> FondoDe;
        /// <summary>Pone un aviso en su lugar de la interfaz. Sin interfaz queda en la capa, dentro de una caja con esa clase.</summary>
        public static void EnSitio(string cual, VisualElement capa, string caja, VisualElement v) { VisualElement l = SitioDe != null ? SitioDe(cual) : null; if (l == null) { capa.Add(caja == "" ? v : Caja(caja, v)); return; } v.AddToClassList("o2-sitio"); l.Add(Vestir(v)); }
        static UIDocument doc; static VisualElement propia; static int alto;
        /// <summary>Unidades del panel que mide un pixel de pantalla.</summary>
        public static float Pixel = 1f; public static bool Lineal;
        public static float Ancho = 1600f, Alto = 900f;
        /// <summary>Crea una capa que tapa toda la pantalla sin estorbar al mouse.</summary>
        public static VisualElement Capa(string nombre) { VisualElement v = Caja("o2-capa"); v.name = nombre; return Vestir(v); }
        /// <summary>Cuelga la capa si todavía no está puesta. Llamar en cada cuadro: el enchufe puede llegar después.</summary>
        public static void Colgar(VisualElement capa)
        {
            VisualElement m = CapaDe != null ? CapaDe() : null; if (m == null) m = Propia(); if (m != null && capa.parent != m) { capa.RemoveFromHierarchy(); m.Add(capa); }
            float w = capa.layout.width, h = capa.layout.height; if (w > 1f && h > 1f) { Ancho = w; Alto = h; } if (Screen.height != alto) { alto = Screen.height; Pixel = Mathf.Clamp(900f / Mathf.Max(200f, Mathf.Min(Screen.height, Screen.width * 9f / 16f)), 0.25f, 3f); }
        }
        static VisualElement Propia()
        {
            if (propia != null) return propia; PanelSettings a = Resources.Load<PanelSettings>("UI/Panel"), p = a != null ? UnityEngine.Object.Instantiate(a) : ScriptableObject.CreateInstance<PanelSettings>(); ThemeStyleSheet t = Resources.Load<ThemeStyleSheet>("UI/Tema"); if (t != null) p.themeStyleSheet = t;
            p.scaleMode = PanelScaleMode.ScaleWithScreenSize; p.referenceResolution = new Vector2Int(1600, 900); p.screenMatchMode = PanelScreenMatchMode.Expand; p.sortingOrder = 11f; GameObject g = new GameObject("Interfaz ola 2"); UnityEngine.Object.DontDestroyOnLoad(g); doc = g.AddComponent<UIDocument>(); doc.panelSettings = p;
            VisualElement r = doc.rootVisualElement; if (r == null) return null; r.pickingMode = PickingMode.Ignore; propia = Caja("o2-capa"); Vestir(propia); r.Add(propia); return propia;
        }
        /// <summary>Punto del mundo a unidades del panel. false si quedó detrás de la cámara (el punto sale al otro lado).</summary>
        public static bool APantalla(Camera c, Vector3 m, out Vector2 p)
        { p = new Vector2(Ancho * 0.5f, Alto * 0.5f); if (c == null) return false; Vector3 v = c.WorldToViewportPoint(m); p = new Vector2(v.x * Ancho, (1f - v.y) * Alto); if (v.z > 0.05f) return true; p = new Vector2(Ancho - p.x, Alto - p.y); return false; }

        // El proyecto mezcla en espacio lineal: ahí un blanco al 10% se ve como al 35% y un negro al 60% casi no oscurece. Se corrige la opacidad según la luz del color (misma cuenta que la interfaz).
        static byte[] tabla;
        static float L(float x) { return Mathf.Pow(Mathf.Clamp01(x), 2.2f); }
        internal static byte Corregir(Tono c)
        {
            if (tabla == null) { tabla = new byte[32 * 256]; for (int i = 0; i < 32; i++) for (int a = 0; a < 256; a++) { float luz = i / 31f, x = a / 255f, f = luz > 0.42f ? 0.13f : 0.36f, d = L(luz) - L(f); tabla[i * 256 + a] = (byte)Mathf.RoundToInt((Mathf.Abs(d) < 0.02f ? x : Mathf.Clamp01((L(luz * x + f * (1f - x)) - L(f)) / d)) * 255f); } }
            return tabla[((c.R * 77 + c.G * 150 + c.B * 29) >> 11) * 256 + c.A];
        }

        // ---------- texto ----------
        public static string Dolares(int n) { string s = Math.Abs(n).ToString(System.Globalization.CultureInfo.InvariantCulture); for (int i = s.Length - 3; i > 0; i -= 3) s = s.Insert(i, "."); return (n < 0 ? "−US$ " : "US$ ") + s; }
        public static string Metros(float m) { return m >= 995f ? (m / 1000f).ToString("0.0", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ',') + " km" : ((int)(m / 5f + 0.5f) * 5) + " m"; }
        public static string Veces(float x) { return "×" + x.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture).Replace('.', ','); }
        public static string Primera(string s) { return string.IsNullOrEmpty(s) ? "" : char.ToUpperInvariant(s[0]) + s.Substring(1); }
        /// <summary>Parte "a|b|c" en n pedazos; los que falten quedan vacíos y el último se lleva lo que sobre.</summary>
        public static string[] Partes(string s, int n, char sep = '|')
        { string[] r = new string[n]; for (int i = 0; i < n; i++) r[i] = ""; if (s == null) return r; int a = 0; for (int i = 0; i < n; i++) { int b = i == n - 1 ? -1 : s.IndexOf(sep, a); if (b < 0) { r[i] = s.Substring(a).Trim(); break; } r[i] = s.Substring(a, b - a).Trim(); a = b + 1; } return r; }
        /// <summary>Salida con rebote: 0..1 pasando un poco de largo.</summary>
        public static float Rebote(float t) { t = Mathf.Clamp01(t) - 1f; return 1f + t * t * (2.7f * t + 1.7f); }
        public static float Frena(float t) { t = 1f - Mathf.Clamp01(t); return 1f - t * t * t; }
    }
}
