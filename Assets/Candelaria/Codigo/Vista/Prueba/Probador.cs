#if UNITY_EDITOR || CANDE_PRUEBA
using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Text;
using Unity.Profiling;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.UIElements;
using Debug = UnityEngine.Debug;

namespace Cande.Vista
{
    /// <summary>
    /// Jugador automático para revisar el juego de verdad: aprieta los botones del menú, mueve al monito con un teclado y un mouse de mentira que entran por el Input System, saca fotos y anota lo que sale mal.
    /// Solo existe en el editor o con el símbolo CANDE_PRUEBA, y solo despierta con la variable de entorno CANDE_PROBAR = guiones separados por coma (están en Guiones.cs): noche, red, minis, poderes, lugares, gente, autos, clima.
    /// Otras variables: CANDE_FOTOS (carpeta), CANDE_FICHA (amigo), CANDE_SEMILLA. Al terminar cierra: código 0 si no hubo fallas, 1 si hubo. Todo lo suyo sale en el registro con [PRUEBA].
    /// </summary>
    [DefaultExecutionOrder(-1000)]
    public sealed partial class Probador : MonoBehaviour
    {
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Partir() { if (Var("CANDE_PROBAR", "") == "") return; GameObject g = new GameObject("Probador"); DontDestroyOnLoad(g); g.AddComponent<Probador>(); g.AddComponent<Cronometro.Primero>(); g.AddComponent<Cronometro.Ultimo>(); }
        static string Var(string k, string si) { string v = Environment.GetEnvironmentVariable(k); return string.IsNullOrEmpty(v) ? si : v; }

        Juego J { get { return Juego.Yo; } }
        SistemaUI UI { get { return SistemaUI.Yo; } }
        IPartida P { get { return J != null ? J.Partida : null; } }
        /// <summary>La sala de la partida propia (null de invitado): para preparar situaciones, no para jugar.</summary>
        Sala S { get { PartidaLocal p = P as PartidaLocal; return p != null ? p.Sala : null; } }
        Monito Yo { get { return S != null ? S.CuerpoDe(P.MiSlot) : null; } }
        EntidadVista Mia { get { return P != null ? P.Mia : null; } }
        int Semilla { get { int n; return int.TryParse(Var("CANDE_SEMILLA", "4107"), out n) ? n : 4107; } }

        void Start() { ConTextura = Application.isBatchMode; Application.logMessageReceivedThreaded += Anotar; Time.captureDeltaTime = 1f / 30f; Aparatos(); Contadores(true); StartCoroutine(Correr(Todo())); }
        void OnDestroy() { Application.logMessageReceivedThreaded -= Anotar; Contadores(false); }
        IEnumerator Todo()
        {
            foreach (string g in Var("CANDE_PROBAR", "noche").Split(',')) { IEnumerator q = Guion(g.Trim()); if (q == null) Mal("no existe el guion " + g); else { if (P != null) { Soltar(); cuida = false; J.CerrarPartida(); yield return Segundos(2f); } yield return Paso(g, q, 3000f); } }
            Informe(); Salir(fallas.Count == 0 ? 0 : 1);
        }
        static void Salir(int c)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.Exit(c);
#else
            Application.Quit(c);
#endif
        }

        // ---------- correr pasos sin que una falla corte lo demás ----------
        IEnumerator Correr(IEnumerator que) { yield return Paso("todo", que, 9000f); }
        /// <summary>Corre un paso con todo lo que lleve adentro. Si se cae o no termina a tiempo queda anotado y se sigue con el que viene.</summary>
        IEnumerator Paso(string nombre, IEnumerator que, float max)
        {
            float t0 = Time.time; Stack<IEnumerator> pila = new Stack<IEnumerator>(); pila.Push(que);
            while (pila.Count > 0)
            {
                if (Time.time - t0 > max) { Mal(nombre + ": no terminó en " + max.ToString("0") + " s" + Estado_()); Soltar(); yield break; }
                bool sigue; try { sigue = pila.Peek().MoveNext(); } catch (Exception e) { Mal(nombre + ": " + e); Soltar(); yield break; }
                if (!sigue) { pila.Pop(); continue; } object x = pila.Peek().Current; IEnumerator h = x as IEnumerator; if (h != null) { pila.Push(h); continue; } yield return x;
            }
            if (max < 900f) Decir(nombre + " (" + (Time.time - t0).ToString("0") + " s)");
        }
        static IEnumerator Cuadros(int n) { for (int i = 0; i < n; i++) yield return null; }
        static IEnumerator Segundos(float s) { for (float t = Time.time + s; Time.time < t;) yield return null; }
        /// <summary>Espera hasta que pase algo; si no pasa, queda como falla.</summary>
        IEnumerator Hasta(string que, Func<bool> ya, float max) { float t = Time.time + max; while (!ya()) { if (Time.time > t) { Mal("nunca pasó: " + que + Estado_()); yield break; } yield return null; } }
        string Estado_() { EstadoPropio y = P != null ? P.Yo : null; return P == null ? " [menú]" : " [" + P.Run.Fase + (Mia != null ? ", " + Mia.Pos + " " + Mia.Pose : ", sin cuerpo") + (y != null ? ", aviso \"" + y.Aviso + "\", mini \"" + y.Mini + "\", sueño " + y.Sueno.ToString("0") : "") + ", ocupado " + J.Ocupado + "]"; }

        // ---------- lo que se anota ----------
        readonly List<string> fallas = new List<string>(); readonly Dictionary<string, int> avisos = new Dictionary<string, int>(); readonly object llave = new object();
        static void Decir(string s) { Debug.Log("[PRUEBA] " + s); }
        void Mal(string s) { lock (llave) fallas.Add(s); Console.WriteLine("[PRUEBA] MAL " + s); }
        void Bien(string que, bool bien) { if (bien) Decir("bien: " + que); else Mal(que + Estado_()); }
        void Anotar(string que, string pila, LogType t)
        {
            if (t == LogType.Log || pila.Contains("UnityEditor.Search") || que.Contains("UnityEditor.Search")) return;
            lock (llave) { if (t == LogType.Warning) { string k = que.Length > 160 ? que.Substring(0, 160) : que; int n; avisos.TryGetValue(k, out n); avisos[k] = n + 1; } else if (fallas.Count < 80) { fallas.Add(t + ": " + que); Console.WriteLine("[PRUEBA] MAL " + t + ": " + que + "\n" + pila); } }
        }
        void Informe()
        {
            Tramo("final"); foreach (KeyValuePair<string, int> a in avisos) Console.WriteLine("[PRUEBA] aviso ×" + a.Value + " " + a.Key.Replace('\n', ' '));
            foreach (string f in fallas) Console.WriteLine("[PRUEBA] FALLA " + f); Decir("TERMINÓ con " + fallas.Count + " fallas, " + avisos.Count + " avisos distintos, " + nFoto + " fotos");
        }

        // ---------- teclado y mouse de mentira ----------
        Keyboard kb; Mouse ms; readonly HashSet<Key> abajo = new HashSet<Key>(); Vector2 mirada, puntero = new Vector2(3f, 3f); bool izq, der;
        void Aparatos()
        {
            InputSystem.settings.backgroundBehavior = InputSettings.BackgroundBehavior.IgnoreFocus;
#if UNITY_EDITOR
            InputSystem.settings.editorInputBehaviorInPlayMode = InputSettings.EditorInputBehaviorInPlayMode.AllDeviceInputAlwaysGoesToGameView;
#endif
            kb = InputSystem.AddDevice<Keyboard>("Teclado de prueba"); ms = InputSystem.AddDevice<Mouse>("Mouse de prueba");
        }
        void Mandar()
        {
            Key[] k = new Key[abajo.Count]; abajo.CopyTo(k); InputSystem.QueueStateEvent(kb, new KeyboardState(k)); MouseState m = new MouseState { delta = mirada, position = puntero };
            if (izq) m = m.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Left); if (der) m = m.WithButton(UnityEngine.InputSystem.LowLevel.MouseButton.Right); InputSystem.QueueStateEvent(ms, m); mirada = Vector2.zero;
        }
        void Update() { Mandar(); }
        void Tener(Key k, bool si) { if (si) abajo.Add(k); else abajo.Remove(k); }
        void Soltar() { abajo.Clear(); izq = der = false; mirada = Vector2.zero; }
        IEnumerator Toque(Key k, int cuadros = 3) { abajo.Add(k); yield return Cuadros(cuadros); abajo.Remove(k); yield return Cuadros(2); }
        IEnumerator Clic(bool derecho = false) { if (derecho) der = true; else izq = true; yield return Cuadros(3); if (derecho) der = false; else izq = false; yield return Cuadros(2); }
        /// <summary>Mueve el mouse para que la cámara quede mirando hacia allá. Devuelve cuánto falta, en radianes.</summary>
        float Mirar(float rumbo, float cabeceo = 0.12f)
        {
            SistemaCamara c = SistemaCamara.Yo; if (c == null) return 0f; float d = Mate.DifAngulo(c.Guinada, rumbo), q = cabeceo - c.Cabeceo, k = Mathf.Rad2Deg * 0.22f / (0.095f * Mathf.Clamp(J.Opciones.Sensibilidad, 0.05f, 6f));
            mirada = new Vector2(Mathf.Clamp(d * k, -400f, 400f), Mathf.Clamp(-q * k * 0.5f, -200f, 200f)); return Mathf.Abs(d);
        }

        // ---------- apretar lo que hay en pantalla ----------
        bool ConTextura;
        IEnumerable<VisualElement> Raices() { foreach (UIDocument d in FindObjectsByType<UIDocument>()) if (d.rootVisualElement != null) yield return d.rootVisualElement; }
        static bool SeVe(VisualElement v) { for (; v != null; v = v.hierarchy.parent) if (v.resolvedStyle.display == DisplayStyle.None || v.resolvedStyle.visibility == Visibility.Hidden) return false; return true; }
        /// <summary>El botón que dice eso, o que lo lleva escrito adentro.</summary>
        Boton Busca(string dice)
        {
            foreach (VisualElement r in Raices()) foreach (Boton b in r.Query<Boton>().ToList()) { if (!SeVe(b) || !b.enabledInHierarchy) continue; if (b.text == dice) return b; foreach (Label l in b.Query<Label>().ToList()) if (l.text == dice) return b; }
            return null;
        }
        IEnumerator Apretar(string dice, float max = 5f)
        {
            Boton b = null; float t = Time.time + max; while ((b = Busca(dice)) == null && Time.time < t) yield return null; if (b == null) { Mal("no está el botón \"" + dice + "\"" + Estado_()); yield break; }
            if (ConTextura) { using (NavigationSubmitEvent e = NavigationSubmitEvent.GetPooled()) { e.target = b; b.SendEvent(e); } yield return Cuadros(3); yield break; }        // sin ventana el mouse no llega a los paneles
            bool llego = false; Action oye = () => llego = true; b.clicked += oye; Vector2 c = b.worldBound.center; VisualElement raiz = b.panel.visualTree; float k = Screen.height / Mathf.Max(1f, raiz.worldBound.height); puntero = new Vector2(c.x * k, Screen.height - c.y * k);
            yield return Cuadros(4); yield return Clic(); yield return Cuadros(3); b.clicked -= oye; Bien("clic del mouse en \"" + dice + "\"", llego); puntero = new Vector2(3f, 3f);
        }
        /// <summary>Textos que no caben en su caja o se salen de la pantalla. Se revisa en cada foto.</summary>
        void RevisarTextos(string foto)
        {
            foreach (VisualElement r in Raices())
            {
                if (r.Query<Boton>().First() == null) continue;        // los minijuegos ponen sus letras a mano sobre su propio lienzo
                Rect todo = r.panel.visualTree.worldBound; foreach (TextElement l in r.Query<TextElement>().ToList())
                {
                    if (string.IsNullOrEmpty(l.text) || !SeVe(l) || l.resolvedStyle.opacity < 0.05f) continue; Rect c = l.contentRect, w = l.worldBound; if (!(c.width > 0.5f) || !Alfa(l)) continue; bool dobla = l.resolvedStyle.whiteSpace == WhiteSpace.Normal || l.resolvedStyle.whiteSpace == WhiteSpace.PreWrap;
                    Vector2 m = l.MeasureTextSize(l.text, dobla ? c.width : 0f, dobla ? VisualElement.MeasureMode.Exactly : VisualElement.MeasureMode.Undefined, 0f, VisualElement.MeasureMode.Undefined); bool enRollo = l.GetFirstAncestorOfType<ScrollView>() != null; string que = null;
                    if (m.x > c.width + 2.5f && !dobla) que = "cortado a lo ancho (" + m.x.ToString("0") + " en " + c.width.ToString("0") + ")"; else if (m.y > c.height + 4f && c.height > 1f) que = "cortado a lo alto (" + m.y.ToString("0") + " en " + c.height.ToString("0") + ")"; else if (!enRollo && (w.xMin < todo.xMin - 1f || w.xMax > todo.xMax + 1f || w.yMin < todo.yMin - 1f || w.yMax > todo.yMax + 1f) && !Dentro(l, "mapa")) que = "se sale de la pantalla";
                    string clave = que == null ? null : l.text + "|" + que.Substring(0, 8); if (clave == null || vistos.Contains(clave)) continue; vistos.Add(clave); Decir("TEXTO " + que + " en " + foto + ": \"" + (l.text.Length > 70 ? l.text.Substring(0, 70) : l.text) + "\" (" + string.Join(" ", l.GetClasses()) + ")");
                }
            }
        }
        static bool Dentro(VisualElement v, string clase) { for (; v != null; v = v.hierarchy.parent) if (v.ClassListContains(clase)) return true; return false; }
        readonly HashSet<string> vistos = new HashSet<string>();
        static bool Alfa(VisualElement v) { float a = 1f; for (; v != null; v = v.hierarchy.parent) a *= v.resolvedStyle.opacity; return a > 0.05f; }

        // ---------- fotos ----------
        const int Ancho = 1280, Alto = 720; readonly List<UIDocument> con = new List<UIDocument>(); RenderTexture lienzo; int nFoto;
        /// <summary>Con ventana es la pantalla tal cual. Sin ventana, la cámara a una textura y los paneles encima (en -batchmode nada se dibuja solo).</summary>
        IEnumerator Foto(string nombre)
        {
            string dir = Var("CANDE_FOTOS", ""); if (dir == "" || J == null || J.Camara == null) yield break; nFoto++; nombre = nFoto.ToString("00") + "_" + nombre; Color32[] px;
            if (ConTextura)
            {
                List<UIDocument> hay = new List<UIDocument>(); foreach (UIDocument d in FindObjectsByType<UIDocument>()) if (d.panelSettings != null) hay.Add(d); hay.Sort((a, b) => a.panelSettings.sortingOrder.CompareTo(b.panelSettings.sortingOrder));
                foreach (UIDocument d in hay) if (d.panelSettings.targetTexture == null) { RenderTexture r = new RenderTexture(Ancho, Alto, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); r.name = d.name; r.Create(); d.panelSettings.targetTexture = r; d.panelSettings.clearColor = true; d.panelSettings.colorClearValue = Color.clear; con.Add(d); }
                yield return Cuadros(3); if (lienzo == null) lienzo = new RenderTexture(Ancho, Alto, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); Camera c = J.Camara; foreach (Camera q in Camera.allCameras) if (q.isActiveAndEnabled && q.targetTexture == null && q.depth > c.depth) c = q; RenderTexture antes = c.targetTexture; c.targetTexture = lienzo; c.Render(); c.targetTexture = antes; px = Leer(lienzo); Medir(nombre, px);
                foreach (UIDocument d in hay) { if (d == null || d.panelSettings == null || d.panelSettings.targetTexture == null) continue; Color32[] x = Leer(d.panelSettings.targetTexture); for (int i = 0; i < x.Length; i++) { int a = 255 - x[i].a; Color32 b = px[i]; px[i] = new Color32((byte)Mathf.Min(255, x[i].r + b.r * a / 255), (byte)Mathf.Min(255, x[i].g + b.g * a / 255), (byte)Mathf.Min(255, x[i].b + b.b * a / 255), 255); } }
                Guardar(dir, nombre, px, Ancho, Alto);
            }
            else { yield return new WaitForEndOfFrame(); Texture2D t = ScreenCapture.CaptureScreenshotAsTexture(); px = t.GetPixels32(); Medir(nombre, px); Guardar(dir, nombre, px, t.width, t.height); Destroy(t); }
            RevisarTextos(nombre); RevisarPisos(nombre); sucio = 6; yield return null; if (rDibujos.Valid) Decir("dibujo " + nombre + ": " + rDibujos.LastValue + " llamadas, " + rPases.LastValue + " pases, " + rTri.LastValue / 1000 + " mil triángulos");
        }
        static void Guardar(string dir, string nombre, Color32[] px, int w, int h) { Directory.CreateDirectory(dir); Texture2D t = new Texture2D(w, h, TextureFormat.RGB24, false); t.SetPixels32(px); t.Apply(); File.WriteAllBytes(Path.Combine(dir, nombre + ".png"), t.EncodeToPNG()); Destroy(t); }
        static Color32[] Leer(RenderTexture r) { RenderTexture antes = RenderTexture.active; RenderTexture.active = r; Texture2D t = new Texture2D(r.width, r.height, TextureFormat.RGBA32, false); t.ReadPixels(new Rect(0, 0, r.width, r.height), 0, 0); RenderTexture.active = antes; Color32[] c = t.GetPixels32(); Destroy(t); return c; }
        /// <summary>Cuánta luz tiene la imagen y si hay fucsia de shader roto o blanco quemado.</summary>
        void Medir(string nombre, Color32[] px)
        {
            long luz = 0; int fucsia = 0, quemado = 0, negro = 0; for (int i = 0; i < px.Length; i++) { Color32 c = px[i]; int l = (c.r * 77 + c.g * 150 + c.b * 29) >> 8; luz += l; if (c.r > 235 && c.g < 24 && c.b > 235) fucsia++; if (c.r > 250 && c.g > 250 && c.b > 250) quemado++; if (l < 6) negro++; }
            float n = px.Length; Decir("foto " + nombre + ": luz " + (luz / n).ToString("0.0") + ", negro " + (negro * 100f / n).ToString("0") + "%, quemado " + (quemado * 100f / n).ToString("0.0") + "%, fucsia " + (fucsia * 100f / n).ToString("0.00") + "%"); if (fucsia > n * 0.004f) Mal("fucsia en la foto " + nombre); if (quemado > n * 0.35f) Mal("foto quemada " + nombre); if (negro > n * 0.985f) Mal("foto negra " + nombre);
        }
        /// <summary>Cuerpos que están parados y no tocan el suelo que dice el mapa.</summary>
        void RevisarPisos(string foto)
        {
            if (P == null || P.Mundo == null || P.Run == null || P.Run.Fase != Fase.Run) return; foreach (EntidadVista e in P.Entidades) { if (e.Pose != Estado.DePie || e.Es(Marca.Fantasma) || e.Clase == Clase.Objeto) continue; float s = P.Mundo.Suelo(e.Pos.X, e.Pos.Z, e.Pos.Y + 0.4f), d = e.Pos.Y - s; if (Mathf.Abs(d) > 0.5f) Decir("PISO " + foto + ": " + e.Clase + " " + e.Modelo + " a " + d.ToString("0.00") + " m del suelo en " + e.Pos); }
        }

        // ---------- tiempos ----------
        readonly List<float> cs = new List<float>(4096), otros = new List<float>(4096); long basura; int nBasura, sucio; ProfilerRecorder rBasura, rDibujos, rTri, rPases, rMem, rGc, rInterfaz; long mDibujos, mTri, mPases;
        void Contadores(bool si)
        {
            if (!si) { rBasura.Dispose(); rDibujos.Dispose(); rTri.Dispose(); rPases.Dispose(); rMem.Dispose(); rGc.Dispose(); return; }
            rBasura = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Allocated In Frame"); rDibujos = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Draw Calls Count"); rTri = ProfilerRecorder.StartNew(ProfilerCategory.Render, "Triangles Count"); rPases = ProfilerRecorder.StartNew(ProfilerCategory.Render, "SetPass Calls Count"); rMem = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "Total Used Memory"); rGc = ProfilerRecorder.StartNew(ProfilerCategory.Memory, "GC Used Memory");
        }
        /// <summary>Lo llama el cronómetro al final de cada cuadro con lo que tomó el código del juego (Update + LateUpdate).</summary>
        internal void Cuadro(float ms)
        {
            Encuadre_(); if (sucio > 0) { sucio--; return; } if (P == null || P.Run == null || P.Run.Fase != Fase.Run) return; cs.Add(ms); if (rBasura.Valid) { basura += rBasura.LastValue; nBasura++; }
            if (rDibujos.Valid) mDibujos = Math.Max(mDibujos, rDibujos.LastValue); if (rTri.Valid) mTri = Math.Max(mTri, rTri.LastValue); if (rPases.Valid) mPases = Math.Max(mPases, rPases.LastValue);
        }
        int perdido, perdidos, vistos_;
        /// <summary>Cuántos cuadros seguidos el monito propio queda fuera de la pantalla o detrás de la cámara.</summary>
        void Encuadre_()
        {
            if (Mia == null || P.Run.Fase != Fase.Run || Mia.Pose == Estado.Adentro || SistemaCamara.Yo == null || !SistemaCamara.Yo.Siguiendo) { perdido = 0; return; } vistos_++; Vector3 v = J.Camara.WorldToViewportPoint(Mia.Pos.U() + Vector3.up * (Mia.Pose == Estado.DePie ? 1.2f : 0.5f));
            if (v.z > 0f && v.x > -0.02f && v.x < 1.02f && v.y > -0.05f && v.y < 1.05f) { perdido = 0; return; } perdidos++; if (++perdido == 12) Decir("CÁMARA: no se ve el monito, " + Mia.Pose + " en " + Mia.Pos + ", cámara " + J.Camara.transform.position.ToString("0.0") + ", punto " + v.ToString("0.00"));
        }
        void Tramo(string que)
        {
            if (vistos_ > 0) Decir("CÁMARA " + que + ": fuera de cuadro " + (perdidos * 100f / vistos_).ToString("0.0") + "% de " + vistos_ + " cuadros"); perdidos = vistos_ = 0;
            if (cs.Count < 30) { cs.Clear(); return; } cs.Sort(); float suma = 0f; foreach (float x in cs) suma += x;
            Decir("TIEMPOS " + que + ": C# medio " + (suma / cs.Count).ToString("0.00") + " ms, p95 " + cs[cs.Count * 95 / 100].ToString("0.00") + ", p99 " + cs[cs.Count * 99 / 100].ToString("0.00") + ", peor " + cs[cs.Count - 1].ToString("0.0") + " en " + cs.Count + " cuadros; basura " + (nBasura > 0 ? basura / nBasura / 1024f : 0f).ToString("0.0") + " KB/cuadro; llamadas " + mDibujos + ", pases " + mPases + ", triángulos " + mTri / 1000 + " mil; memoria " + (rMem.Valid ? rMem.LastValue >> 20 : 0) + " MB, C# " + (rGc.Valid ? rGc.LastValue >> 20 : 0) + " MB" + Cronometro.PorSistema());
            cs.Clear(); basura = 0; nBasura = 0; mDibujos = mTri = mPases = 0;
        }
    }

    /// <summary>Mide lo que toma el código entre el primer Update y el último, y lo mismo en LateUpdate.</summary>
    static class Cronometro
    {
        static long t0, suma;
        [DefaultExecutionOrder(-900)] internal sealed class Primero : MonoBehaviour { void Update() { t0 = Stopwatch.GetTimestamp(); } void LateUpdate() { t0 = Stopwatch.GetTimestamp(); } }
        [DefaultExecutionOrder(30000)] internal sealed class Ultimo : MonoBehaviour
        {
            Probador p; void Awake() { p = GetComponent<Probador>(); }
            void Update() { suma = Stopwatch.GetTimestamp() - t0; }
            void LateUpdate() { suma += Stopwatch.GetTimestamp() - t0; p.Cuadro(suma * 1000f / Stopwatch.Frequency); }
        }
        // cuánto se lleva cada sistema (lo suma Juego.Proteger)
        static readonly Dictionary<string, long> porSistema = new Dictionary<string, long>(); static int cuadros;
        internal static void Sumar(string cual, long ticks) { long n; porSistema.TryGetValue(cual, out n); porSistema[cual] = n + ticks; if (cual == "Partida") cuadros++; }
        internal static string PorSistema()
        {
            if (cuadros == 0) return ""; List<KeyValuePair<string, long>> l = new List<KeyValuePair<string, long>>(porSistema); l.Sort((a, b) => b.Value.CompareTo(a.Value)); StringBuilder s = new StringBuilder("; por sistema"); for (int i = 0; i < l.Count && i < 9; i++) s.Append(i == 0 ? " " : ", ").Append(l[i].Key.Replace("Sistema", "")).Append(' ').Append((l[i].Value * 1000f / Stopwatch.Frequency / cuadros).ToString("0.00", CultureInfo.InvariantCulture)); porSistema.Clear(); cuadros = 0; return s.ToString();
        }
    }
}
#endif
