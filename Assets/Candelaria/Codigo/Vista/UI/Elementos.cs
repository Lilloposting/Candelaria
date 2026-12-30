using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Cande.Vista
{
    /// <summary>Elemento que se dibuja con Trazos. Todo el arte de la interfaz pasa por aquí; no usa texturas.</summary>
    public sealed class Lienzo : VisualElement
    {
        static readonly Trazos T = new Trazos(); static bool aviso;
        // El proyecto dibuja en espacio lineal: ahí un blanco al 10% se ve como al 35% y un negro al 60% casi no oscurece. La tabla corrige el alfa
        // (según la luz del color y un fondo típico) para que las transparencias se vean como en el diseño. Los USS ya vienen corregidos.
        static byte[] corrige; static bool lineal;
        static float L(float x) { return Mathf.Pow(Mathf.Clamp01(x), 2.2f); }
        internal static float AlfaLineal(float luz, float a) { float f = luz > 0.42f ? 0.13f : 0.36f, d = L(luz) - L(f); return Mathf.Abs(d) < 0.02f ? a : Mathf.Clamp01((L(luz * a + f * (1f - a)) - L(f)) / d); }
        internal static void ElegirEspacio() { lineal = QualitySettings.activeColorSpace == ColorSpace.Linear; if (!lineal || corrige != null) return; corrige = new byte[32 * 256]; for (int i = 0; i < 32; i++) for (int a = 0; a < 256; a++) corrige[i * 256 + a] = (byte)Mathf.RoundToInt(AlfaLineal(i / 31f, a / 255f) * 255f); }
        /// <summary>Unidades del panel que mide un pixel de pantalla; lo pone SistemaUI.</summary>
        public static float Pluma = 1f;
        readonly Action<Trazos, float, float> pinta;
        public Lienzo(Action<Trazos, float, float> pinta, string clases = "") { this.pinta = pinta; pickingMode = PickingMode.Ignore; Ui.Clases(this, clases); generateVisualContent += Generar; }
        public void Repintar() { MarkDirtyRepaint(); }
        void Generar(MeshGenerationContext m)
        {
            Rect r = contentRect; if (!(r.width >= 1f) || !(r.height >= 1f)) return;
            T.Limpiar(); T.Pluma = Pluma; try { pinta(T, r.width, r.height); } catch (Exception e) { if (!aviso) { aviso = true; Debug.LogException(e); } return; }
            if (Retrato.Espera) { Retrato.Espera = false; if (!esperan.Contains(this)) esperan.Add(this); }
            if (T.Ni == 0) return; if (T.Nc == 0) { Subir(m, r, 0, T.Nv, 0, T.Ni, null); return; }
            for (int c = 0; c < T.Nc; c++) { int v1 = c + 1 < T.Nc ? T.CorteV[c + 1] : T.Nv, i1 = c + 1 < T.Nc ? T.CorteI[c + 1] : T.Ni; Texture t = null; if (T.CorteF[c] >= 0) { t = TexturaDe != null ? TexturaDe(T.CorteF[c]) : null; if (t == null) continue; } if (i1 > T.CorteI[c]) Subir(m, r, T.CorteV[c], v1, T.CorteI[c], i1, t); }
        }
        void Subir(MeshGenerationContext m, Rect r, int v0, int v1, int i0, int i1, Texture t)
        {
            MeshWriteData d = m.Allocate(v1 - v0, i1 - i0, t); Vertex v = new Vertex();        // las fotos son RenderTexture grandes: nunca entran al atlas del panel, así que la UV va directa
            for (int i = v0; i < v1; i++) { Tinta c = T.C[i]; v.position = new Vector3(T.X[i] + r.x, T.Y[i] + r.y, Vertex.nearZ); if (t != null) v.uv = new Vector2(T.U[i], T.Vt[i]); v.tint = new Color32(c.R, c.G, c.B, lineal && c.A > 0 && c.A < 255 ? corrige[((c.R * 77 + c.G * 150 + c.B * 29) >> 11) * 256 + c.A] : c.A); d.SetNextVertex(v); }
            for (int i = i0; i < i1; i++) d.SetNextIndex((ushort)(T.I[i] - v0));
        }
        /// <summary>Número de foto → textura. Lo pone Fotos.</summary>
        internal static Func<int, Texture> TexturaDe;
        // los que dibujaron una cara de respaldo porque su foto todavía no estaba
        static readonly System.Collections.Generic.List<Lienzo> esperan = new System.Collections.Generic.List<Lienzo>();
        internal static void LlegoFoto() { for (int i = 0; i < esperan.Count; i++) esperan[i].MarkDirtyRepaint(); esperan.Clear(); }
        internal static void OlvidarFotos() { esperan.Clear(); TexturaDe = null; }
    }

    /// <summary>Botón sin el estilo de Unity. Sirve con mouse, teclado y mando.</summary>
    public sealed class Boton : Button
    {
        public Boton(string texto, Action hacer, string clases = "") : base(() => { Ui.Sonar("clic"); if (hacer != null) hacer(); })
        { RemoveFromClassList("unity-button"); AddToClassList("t"); AddToClassList("b"); Ui.Clases(this, clases); text = texto ?? ""; enableRichText = false; focusable = true; RegisterCallback<PointerEnterEvent>(e => { if (enabledInHierarchy) Ui.Sonar("pasar"); }); }
    }

    /// <summary>Texto que se escribe. Mientras alguno tiene el foco, SistemaUI no lee atajos.</summary>
    public sealed class Campo : TextField
    {
        static Campo activo;
        public static bool Escribiendo { get { return activo != null && activo.panel != null; } }
        public static void Olvidar() { activo = null; }
        public static void Soltar() { if (activo != null) { Campo c = activo; activo = null; c.Blur(); } }
        public Campo(int largo, string clases = "") { maxLength = largo; isDelayed = false; AddToClassList("campo"); Ui.Clases(this, clases); RegisterCallback<FocusInEvent>(e => activo = this); RegisterCallback<FocusOutEvent>(e => { if (activo == this) activo = null; }); }
    }

    /// <summary>Barra para elegir un valor, con mouse o flechas.</summary>
    public sealed class Deslizador : VisualElement
    {
        readonly float min, max, paso; readonly Action<float> cambio; readonly Lienzo dibujo; float v; bool toma;
        public Deslizador(float min, float max, float paso, float valor, Action<float> cambio)
        {
            this.min = min; this.max = max; this.paso = paso; this.cambio = cambio; v = valor; AddToClassList("desliza"); focusable = true;
            dibujo = new Lienzo((t, w, h) => { float k = Mathf.InverseLerp(min, max, v), y = h * 0.5f, x = 14f + k * (w - 28f); t.RectRedondo(6f, y - 5f, w - 12f, 10f, 5f, new Tinta(16, 14, 20)); t.RectRedondo(6f, y - 5f, x - 6f, 10f, 5f, new Tinta(253, 180, 58)); t.Circulo(x, y + 1.5f, 13f, new Tinta(0, 0, 0, 90)); t.Circulo(x, y, 13f, new Tinta(253, 243, 214)); t.Circulo(x, y, 6f, new Tinta(224, 142, 34)); }, "todo");
            Add(dibujo);
            RegisterCallback<PointerDownEvent>(e => { toma = true; this.CapturePointer(e.pointerId); Poner(e.localPosition.x); e.StopPropagation(); });
            RegisterCallback<PointerMoveEvent>(e => { if (toma) Poner(e.localPosition.x); });
            RegisterCallback<PointerUpEvent>(e => { if (toma) { toma = false; this.ReleasePointer(e.pointerId); } });
            RegisterCallback<PointerCaptureOutEvent>(e => toma = false);
            RegisterCallback<NavigationMoveEvent>(e => { if (e.direction == NavigationMoveEvent.Direction.Left) Valor(v - paso); else if (e.direction == NavigationMoveEvent.Direction.Right) Valor(v + paso); else return; e.StopPropagation(); });
        }
        void Poner(float x) { Valor(Mathf.Lerp(min, max, Mathf.Clamp01((x - 14f) / Mathf.Max(1f, contentRect.width - 28f)))); }
        void Valor(float n) { n = Mathf.Clamp(Mathf.Round((n - min) / paso) * paso + min, min, max); if (Mathf.Abs(n - v) < 0.0001f) return; v = n; dibujo.Repintar(); if (cambio != null) cambio(v); }
    }

    /// <summary>Atajos para armar pantallas.</summary>
    public static class Ui
    {
        /// <summary>Aviso de sonido de interfaz: pasar, clic, abrir, cerrar, mensaje, acierto, fallo, gano, tic. Lo conecta el integrador.</summary>
        public static Action<string> AlSonar;
        public static void Sonar(string clave) { if (AlSonar != null) AlSonar(clave); }
        public static void Clases(VisualElement v, string clases) { if (string.IsNullOrEmpty(clases)) return; if (clases.IndexOf(' ') < 0) { v.AddToClassList(clases); return; } foreach (string c in clases.Split(' ')) if (c != "") v.AddToClassList(c); }
        public static VisualElement Caja(string clases, params VisualElement[] hijos) { VisualElement v = new VisualElement(); v.pickingMode = PickingMode.Ignore; Clases(v, clases); foreach (VisualElement h in hijos) if (h != null) v.Add(h); return v; }
        /// <summary>Caja que recibe el mouse (tapa lo de atrás).</summary>
        public static VisualElement Panel(string clases, params VisualElement[] hijos) { VisualElement v = Caja(clases, hijos); v.pickingMode = PickingMode.Position; return v; }
        public static Label Texto(string s, string clases = "") { Label l = new Label(s ?? ""); l.enableRichText = false; l.pickingMode = PickingMode.Ignore; l.AddToClassList("t"); Clases(l, clases); return l; }
        public static Lienzo Icono(string clave, float tam, string clases = "", Tinta? c = null) { Lienzo l = new Lienzo((t, w, h) => Iconos.Dibujar(t, clave, w * 0.5f, h * 0.5f, Mathf.Min(w, h), c), clases); l.style.width = tam; l.style.height = tam; l.style.flexShrink = 0f; return l; }
        public static Lienzo Icono(Func<string> clave, float tam, string clases = "", Func<Tinta> c = null) { Lienzo l = new Lienzo((t, w, h) => { string k = clave(); if (!string.IsNullOrEmpty(k)) Iconos.Dibujar(t, k, w * 0.5f, h * 0.5f, Mathf.Min(w, h), c != null ? c() : (Tinta?)null); }, clases); l.style.width = tam; l.style.height = tam; l.style.flexShrink = 0f; return l; }
        public static Lienzo Cara(Func<FichaJugable> f, float tam, Func<Retrato.Gesto> g = null, Func<float> tiempo = null, string clases = "", bool cuerpo = true)
        { Lienzo l = new Lienzo((t, w, h) => Retrato.Dibujar(t, f(), w * 0.5f, h * (cuerpo ? 0.47f : 0.54f), Mathf.Min(w, h) * (cuerpo ? 0.39f : 0.42f), tiempo != null ? tiempo() : 0f, g != null ? g() : Retrato.Gesto.Normal, cuerpo), clases); l.style.width = tam; l.style.height = tam; l.style.flexShrink = 0f; return l; }
        /// <summary>El amigo de cuerpo casi entero, en 3D y moviéndose. Mientras no esté el modelo se ve su foto. La caja de atrás conviene que tenga el mismo color: Retrato.Fondo.</summary>
        public static Lienzo Vivo(Func<FichaJugable> f, Func<Retrato.Gesto> g, Func<float> tiempo, string clases = "")
        { return new Lienzo((t, w, h) => { FichaJugable x = f(); int k = Retrato.VivoDe != null ? Retrato.VivoDe(x) : -1; if (k >= 0) t.Foto(k, 0f, 0f, w, h, 16f, new Tinta(255, 255, 255)); else if (!Retrato.Tarjeta(t, x, w, h, 16f, new Tinta(255, 255, 255))) Retrato.Dibujar(t, x, w * 0.5f, h * 0.52f, h * 0.36f, tiempo(), g()); }, clases); }
        public static void Ver(VisualElement v, bool si) { DisplayStyle d = si ? DisplayStyle.Flex : DisplayStyle.None; if (v.style.display != d) v.style.display = d; }
        public static bool SeVe(VisualElement v) { return v.style.display != DisplayStyle.None; }
        /// <summary>Cambia el texto solo si es otro (cambiarlo obliga a rehacer la malla).</summary>
        public static void Poner(TextElement l, string s) { if (s == null) s = ""; if (l.text != s) l.text = s; }
        public static void Clase(VisualElement v, string c, bool si) { if (v.ClassListContains(c) != si) v.EnableInClassList(c, si); }
        public static void Mover(VisualElement v, float x, float y) { v.style.translate = new Translate(new Length(x), new Length(y)); }
        /// <summary>Para lo que se mueve en cada cuadro: el panel lo traslada sin rehacer sus vértices.</summary>
        public static T Movil<T>(T v) where T : VisualElement { v.usageHints = UsageHints.DynamicTransform; return v; }
        public static void Alfa(VisualElement v, float a) { v.style.opacity = a; }
        public static void Escala(VisualElement v, float s) { v.style.scale = new Scale(new Vector3(s, s, 1f)); }
        public static ScrollView Rollo(string clases = "") { ScrollView s = new ScrollView(ScrollViewMode.Vertical); s.horizontalScrollerVisibility = ScrollerVisibility.Hidden; s.AddToClassList("rollo"); Clases(s, clases); return s; }
        public static Color C(Tinta t) { return new Color32(t.R, t.G, t.B, t.A); }
        /// <summary>Una teclita dibujada.</summary>
        public static VisualElement Tecla(string s, string clases = "") { return Caja("tecla " + clases, Texto(s, "tecla-t")); }
    }
}
