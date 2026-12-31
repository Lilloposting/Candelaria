// Copia de Herramientas/ui/Simulador/UnityFalso.cs con lo que ademas usa Vista/Ola2.
// Lo minimo de UnityEngine para correr la interfaz sin Unity. Solo lo que usa Vista/UI y Vista/Base.
using System;
using System.Collections.Generic;
using System.Globalization;

namespace UnityEngine
{
    public class Object { public string name = ""; public static void DontDestroyOnLoad(Object o) { } public static void Destroy(Object o) { } public static T Instantiate<T>(T o) where T : Object { return o; } public static implicit operator bool(Object o) { return o != null; } }
    public class Component : Object { public GameObject gameObject; public Transform transform { get { return gameObject.transform; } } public T[] GetComponentsInChildren<T>() where T : Component { List<T> r = new List<T>(); foreach (Component c in gameObject.partes) if (c is T) r.Add((T)c); return r.ToArray(); } }
    public class Behaviour : Component { public bool enabled = true; }
    public class MonoBehaviour : Behaviour { }
    public class Transform : Component { public Vector3 eulerAngles, position; public Quaternion rotation { get { return new Quaternion { e = eulerAngles }; } set { eulerAngles = value.e; } } public Vector3 forward { get { float y = eulerAngles.y * Mathf.Deg2Rad, x = eulerAngles.x * Mathf.Deg2Rad; return new Vector3(Mathf.Sin(y) * Mathf.Cos(x), -Mathf.Sin(x), Mathf.Cos(y) * Mathf.Cos(x)); } } public Vector3 right { get { float y = eulerAngles.y * Mathf.Deg2Rad; return new Vector3(Mathf.Cos(y), 0f, -Mathf.Sin(y)); } } public void SetParent(Transform t, bool b) { } public void SetPositionAndRotation(Vector3 p, Quaternion q) { position = p; rotation = q; } public void LookAt(Vector3 p) { Vector3 d = p - position; eulerAngles = new Vector3(-Mathf.Atan2(d.y, Mathf.Sqrt(d.x * d.x + d.z * d.z)) * Mathf.Rad2Deg, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 0f); } }
    public class SkinnedMeshRenderer : Behaviour { public Object sharedMesh; }
    public enum LightType { Spot, Directional, Point } public enum LightShadows { None, Hard, Soft } public class Light : Behaviour { public LightType type; public Color color; public float intensity; public LightShadows shadows; }
    public static class RenderSettings { public static Light sun; public static Rendering.AmbientMode ambientMode; public static Color ambientLight; }
    namespace Rendering { public enum AmbientMode { Skybox, Trilight, Flat = 3, Custom } }
    public class GameObject : Object
    {
        public readonly List<Component> partes = new List<Component>(); public readonly Transform transform = new Transform(); public string tag = ""; public GameObject(string n = "") { name = n; transform.gameObject = this; } public void SetActive(bool b) { }
        public T AddComponent<T>() where T : Component, new() { T c = new T(); c.gameObject = this; partes.Add(c); System.Reflection.MethodInfo m = typeof(T).GetMethod("Awake", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance); if (m != null) m.Invoke(c, null); return c; }
    }
    public class Camera : Behaviour
    {
        public static Camera main; public float fov = 62f, aspect = 16f / 9f, nearClipPlane, farClipPlane, depth; public CameraClearFlags clearFlags; public Color backgroundColor; public int cullingMask = -1; public bool allowHDR, allowMSAA; public RenderTexture targetTexture; public float fieldOfView { get { return fov; } set { fov = value; } }
        /// <summary>Lo pone el simulador: que sale en la foto.</summary>
        public static Action<Camera> AlSacar; public void Render() { if (AlSacar != null) AlSacar(this); }
        public Vector3 WorldToViewportPoint(Vector3 p) { Vector3 d = p - transform.position; float y = transform.eulerAngles.y * Mathf.Deg2Rad, x = transform.eulerAngles.x * Mathf.Deg2Rad; float rx = d.x * Mathf.Cos(y) - d.z * Mathf.Sin(y), rz = d.x * Mathf.Sin(y) + d.z * Mathf.Cos(y), ry = d.y * Mathf.Cos(x) + rz * Mathf.Sin(x), z = -d.y * Mathf.Sin(x) + rz * Mathf.Cos(x); float t = Mathf.Tan(fov * 0.5f * Mathf.Deg2Rad), q = z == 0f ? 0.001f : z; return new Vector3(0.5f + rx / (q * t * aspect) * 0.5f, 0.5f + ry / (q * t) * 0.5f, z); }
    }
    public class AudioListener : Behaviour { public static float volume; }
    public class ScriptableObject : Object { public static T CreateInstance<T>() where T : ScriptableObject, new() { return new T(); } }
    public class TextAsset : Object { public string text = ""; }
    public class Font : Object { }
    public class Texture : Object { public int width, height; public TextureWrapMode wrapMode; public FilterMode filterMode; }
    public enum CameraClearFlags { Skybox = 1, SolidColor } public enum RenderTextureFormat { ARGB32 } public enum RenderTextureReadWrite { Default, Linear, sRGB }
    public class RenderTexture : Texture { public static RenderTexture active; public Color32[] datos; public bool useMipMap, autoGenerateMips; bool hecha; public RenderTexture(int w, int h, int d, RenderTextureFormat f, RenderTextureReadWrite e) { width = w; height = h; datos = new Color32[w * h]; } public bool Create() { return hecha = true; } public bool IsCreated() { return hecha; } }
    public class Texture2D : Texture { public Color32[] datos; public void ReadPixels(Rect r, int x, int y, bool m) { RenderTexture t = RenderTexture.active; datos = new[] { t.datos[(int)r.y * t.width + (int)r.x] }; } public Color GetPixel(int x, int y) { return datos[0]; } public Texture2D(int w, int h, TextureFormat f, bool m) { width = w; height = h; } public void SetPixelData<T>(T[] d, int nivel) { } public void SetPixels32(Color32[] c) { datos = c; } public void Apply(bool a, bool b) { } }
    public enum TextureFormat { RGBA32 = 4 } public enum TextureWrapMode { Repeat, Clamp } public enum FilterMode { Point, Bilinear, Trilinear } public enum ScaleMode { StretchToFill, ScaleAndCrop, ScaleToFit }
    public enum KeyCode { None, Return = 13 }
    public struct Vector2 { public float magnitude { get { return MathF.Sqrt(x * x + y * y); } } public float sqrMagnitude { get { return x * x + y * y; } } public static Vector2 up { get { return new Vector2(0f, 1f); } } public static Vector2 operator -(Vector2 a) { return new Vector2(-a.x, -a.y); } public float x, y; public Vector2(float x, float y) { this.x = x; this.y = y; } public static Vector2 zero { get { return new Vector2(); } } public static Vector2 operator +(Vector2 a, Vector2 b) { return new Vector2(a.x + b.x, a.y + b.y); } public static Vector2 operator -(Vector2 a, Vector2 b) { return new Vector2(a.x - b.x, a.y - b.y); } public static Vector2 operator *(Vector2 a, float k) { return new Vector2(a.x * k, a.y * k); } }
    public struct Vector2Int { public int x, y; public Vector2Int(int x, int y) { this.x = x; this.y = y; } }
    public struct Vector3 { public float x, y, z; public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; } public static Vector3 operator +(Vector3 a, Vector3 b) { return new Vector3(a.x + b.x, a.y + b.y, a.z + b.z); } public static Vector3 operator -(Vector3 a, Vector3 b) { return new Vector3(a.x - b.x, a.y - b.y, a.z - b.z); } public static Vector3 up { get { return new Vector3(0, 1, 0); } } public static Vector3 down { get { return new Vector3(0, -1, 0); } } public static Vector3 operator *(Vector3 a, float k) { return new Vector3(a.x * k, a.y * k, a.z * k); } public static Vector3 zero { get { return new Vector3(); } } public static Vector3 one { get { return new Vector3(1, 1, 1); } } public static Vector3 right { get { return new Vector3(1, 0, 0); } } public static Vector3 forward { get { return new Vector3(0, 0, 1); } } public float sqrMagnitude { get { return x * x + y * y + z * z; } } public float magnitude { get { return Mathf.Sqrt(sqrMagnitude); } } public Vector3 normalized { get { float m = magnitude; return m > 1e-5f ? this * (1f / m) : new Vector3(); } } public static Vector3 operator /(Vector3 a, float k) { return a * (1f / k); } public static Vector3 operator -(Vector3 a) { return a * -1f; } public static float Dot(Vector3 a, Vector3 b) { return a.x * b.x + a.y * b.y + a.z * b.z; } public static Vector3 Cross(Vector3 a, Vector3 b) { return new Vector3(a.y * b.z - a.z * b.y, a.z * b.x - a.x * b.z, a.x * b.y - a.y * b.x); } public static float Distance(Vector3 a, Vector3 b) { Vector3 d = a - b; return Mathf.Sqrt(d.x * d.x + d.y * d.y + d.z * d.z); } }
    public struct Quaternion { public Vector3 e; public static Quaternion operator *(Quaternion a, Quaternion b) { return a; } public static Quaternion Euler(float x, float y, float z) { return new Quaternion { e = new Vector3(x, y, z) }; } public static Quaternion Euler(Vector3 v) { return new Quaternion { e = v }; } public static Quaternion LookRotation(Vector3 d, Vector3 u) { return new Quaternion { e = new Vector3(-Mathf.Atan2(d.y, Mathf.Sqrt(d.x * d.x + d.z * d.z)) * Mathf.Rad2Deg, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg, 0f) }; } }
    public struct Rect { public float x, y, width, height; public Rect(float x, float y, float w, float h) { this.x = x; this.y = y; width = w; height = h; } }
    public struct Color { public static Color Lerp(Color a, Color b, float t) { t = t < 0f ? 0f : t > 1f ? 1f : t; return new Color(a.r + (b.r - a.r) * t, a.g + (b.g - a.g) * t, a.b + (b.b - a.b) * t, a.a + (b.a - a.a) * t); } public float r, g, b, a; public Color(float r, float g, float b, float a = 1f) { this.r = r; this.g = g; this.b = b; this.a = a; } public static Color black { get { return new Color(0, 0, 0); } } public static Color magenta { get { return new Color(1, 0, 1); } } public static Color operator *(Color c, float k) { return new Color(c.r * k, c.g * k, c.b * k, c.a * k); } }
    public struct Color32 { public byte r, g, b, a; public Color32(byte r, byte g, byte b, byte a) { this.r = r; this.g = g; this.b = b; this.a = a; } public static implicit operator Color(Color32 c) { return new Color(c.r / 255f, c.g / 255f, c.b / 255f, c.a / 255f); } }
    public static class ColorUtility { public static bool TryParseHtmlString(string s, out Color c) { c = new Color(1, 1, 1); return true; } }
    public static class Random { static readonly System.Random z = new System.Random(3); public static int Range(int a, int b) { return z.Next(a, b); } }
    public static class Mathf
    {
        public const float PI = 3.14159265f, Deg2Rad = PI / 180f, Rad2Deg = 180f / PI; public static float Sin(float a) { return MathF.Sin(a); } public static float Cos(float a) { return MathF.Cos(a); } public static float Tan(float a) { return MathF.Tan(a); } public static int FloorToInt(float a) { return (int)MathF.Floor(a); } public static float Sign(float a) { return a < 0f ? -1f : 1f; } public static float Atan(float a) { return MathF.Atan(a); } public static float Exp(float a) { return MathF.Exp(a); } public static float Log(float a) { return MathF.Log(a); } public static float Atan2(float a, float b) { return MathF.Atan2(a, b); } public static float Pow(float a, float b) { return MathF.Pow(a, b); } public static float Sqrt(float a) { return MathF.Sqrt(a); } public static float Abs(float a) { return MathF.Abs(a); } public static int Abs(int a) { return Math.Abs(a); }
        public static float Min(float a, float b) { return a < b ? a : b; } public static float Max(float a, float b) { return a > b ? a : b; } public static int Min(int a, int b) { return a < b ? a : b; } public static int Max(int a, int b) { return a > b ? a : b; } public static float Clamp(float v, float a, float b) { return v < a ? a : v > b ? b : v; } public static int Clamp(int v, int a, int b) { return v < a ? a : v > b ? b : v; } public static float Clamp01(float v) { return Clamp(v, 0f, 1f); }
        public static float Lerp(float a, float b, float t) { return a + (b - a) * Clamp01(t); } public static float InverseLerp(float a, float b, float v) { return a != b ? Clamp01((v - a) / (b - a)) : 0f; } public static float SmoothStep(float a, float b, float t) { t = Clamp01(t); t = -2f * t * t * t + 3f * t * t; return b * t + a * (1f - t); } public static float MoveTowards(float a, float b, float d) { return Abs(b - a) <= d ? b : a + Math.Sign(b - a) * d; } public static float Repeat(float t, float l) { return Clamp(t - MathF.Floor(t / l) * l, 0f, l); }
        public static int CeilToInt(float a) { return (int)MathF.Ceiling(a); } public static int RoundToInt(float a) { return (int)MathF.Round(a); } public static float Round(float a) { return MathF.Round(a); } public static float PerlinNoise(float x, float y) { return 0.5f + 0.5f * MathF.Sin(x * 1.7f + y * 2.3f) * MathF.Cos(x * 0.9f - y); }
    }
    public static class Time { public static float time { get { return frameCount / 60f; } } public static int frameCount; public static float realtimeSinceStartup { get { return (float)(DateTime.UtcNow - Process0).TotalSeconds; } } static readonly DateTime Process0 = DateTime.UtcNow; public static float deltaTime = 1f / 60f; }
    public static class Screen { public static int width = 1600, height = 900; public static bool fullScreen; }
    public enum ColorSpace { Gamma, Linear } public static class QualitySettings { public static ColorSpace activeColorSpace; }
    public static class Application { public static bool runInBackground; public static void Quit() { } }
    public static class Debug { public static int Errores; public static void Log(object o) { Console.Error.WriteLine("log: " + o); } public static void LogWarning(object o) { Console.Error.WriteLine("aviso: " + o); } public static void LogError(object o) { Errores++; Console.Error.WriteLine("ERROR: " + o); } public static void LogException(Exception e) { Errores++; Console.Error.WriteLine("EXCEPCION: " + e); } }
    public static class GUIUtility { public static string systemCopyBuffer; }
    public static class PlayerPrefs { static readonly Dictionary<string, object> d = new Dictionary<string, object>(); public static string GetString(string k, string v) { return v; } public static float GetFloat(string k, float v) { return v; } public static int GetInt(string k, int v) { return v; } public static void SetString(string k, string v) { d[k] = v; } public static void SetFloat(string k, float v) { d[k] = v; } public static void SetInt(string k, int v) { d[k] = v; } public static void Save() { } }
    public enum RuntimeInitializeLoadType { AfterSceneLoad } public class RuntimeInitializeOnLoadMethodAttribute : Attribute { public RuntimeInitializeOnLoadMethodAttribute(RuntimeInitializeLoadType t) { } }
    public static class Resources
    { public static T GetBuiltinResource<T>(string n) where T : Object, new() { return new T(); }
        public static readonly Dictionary<string, Object> Cosas = new Dictionary<string, Object>();
        public static T Load<T>(string r) where T : Object { Object o; return Cosas.TryGetValue(typeof(T).Name + ":" + r, out o) ? (T)o : null; }
    }
}

namespace UnityEngine.InputSystem
{
    public enum Key { None = 0, Space = 1, Enter = 2, Tab = 3, A = 15, B = 16, C = 17, D = 18, E = 19, F = 20, G = 21, H = 22, M = 27, N = 28, P = 30, Q = 31, R = 32, S = 33, T = 34, V = 36, W = 37, X = 38, Y = 39, Digit1 = 41, Digit9 = 49, Digit0 = 50, Escape = 60, NumpadEnter = 77 }
    public class Keyboard { public static Keyboard current = new Keyboard(); public static readonly HashSet<Key> Bajas = new HashSet<Key>(); readonly Controls.KeyControl c = new Controls.KeyControl(); public Controls.KeyControl this[Key k] { get { c.K = k; return c; } } }
    public class Mouse { public static Mouse current = new Mouse(); public Controls.ButtonControl leftButton = new Controls.ButtonControl(); }
}
namespace UnityEngine.InputSystem.Controls
{
    public class ButtonControl { public virtual bool isPressed { get { return false; } } public virtual bool wasPressedThisFrame { get { return false; } } }
    public class KeyControl : ButtonControl { public Key K; public override bool isPressed { get { return Keyboard.Bajas.Contains(K); } } public override bool wasPressedThisFrame { get { return Keyboard.Bajas.Contains(K); } } }
}

namespace UnityEngine.UIElements
{
    public enum PickingMode { Position, Ignore } public enum DisplayStyle { Flex, None } public enum Position { Relative, Absolute } public enum Align { Auto, FlexStart, Center, FlexEnd, Stretch } public enum Justify { FlexStart, Center, FlexEnd, SpaceBetween } public enum FlexDirection { Column, ColumnReverse, Row, RowReverse } public enum Wrap { NoWrap, Wrap } public enum Overflow { Visible, Hidden } public enum WhiteSpace { Normal, NoWrap } public enum LengthUnit { Pixel, Percent } public enum ScrollViewMode { Vertical } public enum ScrollerVisibility { Auto, AlwaysVisible, Hidden } public enum PanelScaleMode { ConstantPixelSize, ConstantPhysicalSize, ScaleWithScreenSize } public enum PanelScreenMatchMode { MatchWidthOrHeight, Shrink, Expand }
    public struct Length { public float value; public LengthUnit unit; public Length(float v) { value = v; unit = LengthUnit.Pixel; } public Length(float v, LengthUnit u) { value = v; unit = u; } public static Length Percent(float v) { return new Length(v, LengthUnit.Percent); } public static implicit operator Length(float f) { return new Length(f); } public override string ToString() { return value.ToString("0.###", CultureInfo.InvariantCulture) + (unit == LengthUnit.Percent ? "%" : "px"); } }
    public struct StyleLength { public Length value; public static implicit operator StyleLength(float f) { return new StyleLength { value = f }; } public static implicit operator StyleLength(Length f) { return new StyleLength { value = f }; } }
    public struct StyleFloat { public float value; public static implicit operator StyleFloat(float f) { return new StyleFloat { value = f }; } }
    public struct StyleColor { public Color value; public static implicit operator StyleColor(Color c) { return new StyleColor { value = c }; } }
    public struct StyleEnum<T> where T : struct { public T value; public static implicit operator StyleEnum<T>(T v) { return new StyleEnum<T> { value = v }; } public static bool operator ==(StyleEnum<T> a, StyleEnum<T> b) { return a.value.Equals(b.value); } public static bool operator !=(StyleEnum<T> a, StyleEnum<T> b) { return !(a == b); } }
    public struct Angle { public float value; public Angle(float g) { value = g; } }
    public struct Rotate { public Angle angle; public Rotate(Angle a) { angle = a; } } public struct StyleRotate { public Rotate value; public static implicit operator StyleRotate(Rotate r) { return new StyleRotate { value = r }; } }
    public struct Scale { public Vector3 value; public Scale(Vector3 v) { value = v; } } public struct StyleScale { public Scale value; public static implicit operator StyleScale(Scale r) { return new StyleScale { value = r }; } }
    public struct Translate { public Length x, y; public Translate(Length x, Length y) { this.x = x; this.y = y; } } public struct StyleTranslate { public Translate value; public static implicit operator StyleTranslate(Translate r) { return new StyleTranslate { value = r }; } }
    public struct TransformOrigin { public Length x, y; public TransformOrigin(Length x, Length y, float z) { this.x = x; this.y = y; } } public struct StyleTransformOrigin { public TransformOrigin value; public static implicit operator StyleTransformOrigin(TransformOrigin r) { return new StyleTransformOrigin { value = r }; } }
    public struct FontDefinition { public Font font; public static FontDefinition FromFont(Font f) { return new FontDefinition { font = f }; } } public struct StyleFontDefinition { public FontDefinition value; public static implicit operator StyleFontDefinition(FontDefinition r) { return new StyleFontDefinition { value = r }; } }

    public sealed partial class IStyle
    {
        public readonly SortedDictionary<string, string> css = new SortedDictionary<string, string>(); static string F(float f) { return f.ToString("0.####", CultureInfo.InvariantCulture); }
        StyleEnum<DisplayStyle> d; public StyleEnum<DisplayStyle> display { get { return d; } set { d = value; css["display"] = value.value == DisplayStyle.None ? "none" : "flex"; } }
        public StyleEnum<Position> position { set { css["position"] = value.value == Position.Absolute ? "absolute" : "relative"; } }
        public StyleLength left { set { css["left"] = value.value.ToString(); } } public StyleLength right { set { css["right"] = value.value.ToString(); } } public StyleLength top { set { css["top"] = value.value.ToString(); } } public StyleLength bottom { set { css["bottom"] = value.value.ToString(); } } public StyleLength width { set { css["width"] = value.value.ToString(); } } public StyleLength height { set { css["height"] = value.value.ToString(); } }
        public StyleFloat flexShrink { set { css["flex-shrink"] = F(value.value); } } public StyleFloat opacity { set { css["opacity"] = F(value.value); } } public StyleColor color { set { css["color"] = C(value.value); } } public StyleColor borderBottomColor { set { css["border-bottom-color"] = C(value.value); } } public StyleColor backgroundColor { set { css["background-color"] = C(value.value); } }
        static string C(Color c) { return "rgba(" + (int)(c.r * 255f + .5f) + "," + (int)(c.g * 255f + .5f) + "," + (int)(c.b * 255f + .5f) + "," + F(c.a) + ")"; }
        public StyleTranslate translate { set { css["translate"] = value.value.x + " " + value.value.y; } } public StyleRotate rotate { set { css["rotate"] = F(value.value.angle.value) + "deg"; } } public StyleScale scale { set { css["scale"] = F(value.value.value.x) + " " + F(value.value.value.y); } } public StyleTransformOrigin transformOrigin { set { css["transform-origin"] = value.value.x + " " + value.value.y; } }
        public StyleFontDefinition unityFontDefinition { set { if (value.value.font != null) css["font-family"] = value.value.font.name; } }
    }
    public class StyleSheet : Object { } public class ThemeStyleSheet : StyleSheet { }
    public class Hojas { public void Add(StyleSheet s) { } }
    public class Focusable : EventoBase { public bool focusable; public static Focusable Actual; public void Focus() { Focusable a = Actual; if (a == this) return; if (a != null) a.Blur(); Actual = this; Sonar(new FocusInEvent()); } public void Blur() { if (Actual != this) return; Actual = null; Sonar(new FocusOutEvent()); } }
    public class FocusController { public Focusable focusedElement { get { return Focusable.Actual; } } }
    public class IPanelFalso { }
    public class Planificado { public void ExecuteLater(long ms) { } } public class Agenda { public Planificado Execute(Action a) { a(); return new Planificado(); } }
    public class EventoBase
    {
        readonly Dictionary<Type, List<Delegate>> oyen = new Dictionary<Type, List<Delegate>>(); public void RegisterCallback<T>(Action<T> a) { List<Delegate> l; if (!oyen.TryGetValue(typeof(T), out l)) oyen[typeof(T)] = l = new List<Delegate>(); l.Add(a); }
        public void Sonar<T>(T e) { VisualElement v = this as VisualElement; while (v != null) { List<Delegate> l; if (((EventoBase)v).oyen.TryGetValue(typeof(T), out l)) foreach (Delegate d in l.ToArray()) ((Action<T>)d)(e); v = v.parent; } }
    }
    public class Evento1 { public int pointerId, button; public Vector3 localPosition, delta; public void StopPropagation() { } }
    public class ClickEvent : Evento1 { } public class PointerEnterEvent : Evento1 { } public class PointerLeaveEvent : Evento1 { } public class PointerDownEvent : Evento1 { } public class PointerMoveEvent : Evento1 { } public class PointerUpEvent : Evento1 { } public class PointerCaptureOutEvent : Evento1 { } public class WheelEvent : Evento1 { } public class FocusInEvent : Evento1 { } public class FocusOutEvent : Evento1 { }
    public class NavigationMoveEvent : Evento1 { public enum Direction { None, Left, Up, Right, Down } public Direction direction; }
    public class ChangeEvent<T> : Evento1 { public T newValue, previousValue; }

    public enum UsageHints { None, DynamicTransform }
    public class VisualElement : Focusable
    {
        public UsageHints usageHints; public object userData; public int IndexOf(VisualElement v) { return Dentro.hijos.IndexOf(v); }
        public string name = "", tooltip = ""; public PickingMode pickingMode; public readonly IStyle style = new IStyle(); public readonly List<string> clases = new List<string>(); public readonly List<VisualElement> hijos = new List<VisualElement>(); public VisualElement parent; public object panel { get { return this; } } public readonly Hojas styleSheets = new Hojas(); public readonly FocusController focusController = new FocusController(); public readonly Agenda schedule = new Agenda();
        public Action<MeshGenerationContext> generateVisualContent; public Rect contentRect, layout; public bool enabledSelf = true; public bool enabledInHierarchy { get { return enabledSelf && (parent == null || parent.enabledInHierarchy); } }
        protected virtual VisualElement Dentro { get { return this; } }
        public int childCount { get { return Dentro.hijos.Count; } } public VisualElement this[int i] { get { return Dentro.hijos[i]; } }
        public void Add(VisualElement v) { Insert(Dentro.hijos.Count, v); } public void Insert(int i, VisualElement v) { v.RemoveFromHierarchy(); VisualElement d = Dentro; d.hijos.Insert(Math.Min(i, d.hijos.Count), v); v.parent = d; } public void RemoveAt(int i) { Dentro.hijos[i].RemoveFromHierarchy(); } public void Clear() { while (Dentro.hijos.Count > 0) Dentro.hijos[0].RemoveFromHierarchy(); }
        public void RemoveFromHierarchy() { if (parent == null) return; parent.hijos.Remove(this); parent = null; } public void BringToFront() { VisualElement p = parent; if (p == null) return; p.hijos.Remove(this); p.hijos.Add(this); }
        public void AddToClassList(string c) { if (!clases.Contains(c)) clases.Add(c); } public void RemoveFromClassList(string c) { clases.Remove(c); } public bool ClassListContains(string c) { return clases.Contains(c); } public void EnableInClassList(string c, bool b) { if (b) AddToClassList(c); else RemoveFromClassList(c); }
        public void SetEnabled(bool b) { enabledSelf = b; } public void MarkDirtyRepaint() { }
    }
    public static class PointerCaptureHelper { public static void CapturePointer(this VisualElement v, int i) { } public static void ReleasePointer(this VisualElement v, int i) { } }
    public class TextElement : VisualElement { public string text = ""; public bool enableRichText; public TextElement() { AddToClassList("unity-text-element"); } }
    public class Label : TextElement { public Label(string s = "") { text = s; AddToClassList("unity-label"); } }
    public class Button : TextElement { public Action clicked; public Button(Action a) { clicked = a; AddToClassList("unity-button"); } public void Clic() { if (enabledInHierarchy && clicked != null) clicked(); } }
    public class Image : VisualElement { public Texture image; public ScaleMode scaleMode; }
    public class TextField : VisualElement { public int maxLength; public bool isDelayed; public string value = ""; public TextField() { AddToClassList("unity-text-field"); } public void SetValueWithoutNotify(string s) { value = s ?? ""; } public void RegisterValueChangedCallback(Action<ChangeEvent<string>> a) { RegisterCallback(a); } }
    public class ScrollView : VisualElement { readonly VisualElement dentro = new VisualElement(); protected override VisualElement Dentro { get { return dentro; } } public Vector2 scrollOffset; public ScrollerVisibility horizontalScrollerVisibility; public VisualElement Contenido { get { return dentro; } } public ScrollView(ScrollViewMode m) { AddToClassList("unity-scroll-view"); dentro.parent = this; } }
    public class PanelSettings : ScriptableObject { public ThemeStyleSheet themeStyleSheet; public PanelScaleMode scaleMode; public Vector2Int referenceResolution; public PanelScreenMatchMode screenMatchMode; public float sortingOrder; }
    public class UIDocument : MonoBehaviour { public PanelSettings panelSettings; public VisualElement rootVisualElement = new VisualElement(); }
    public struct Vertex { public static readonly float nearZ = 0f; public Vector3 position; public Color32 tint; public Vector2 uv; }
    public class MeshWriteData { public Texture T; public readonly List<Vertex> V = new List<Vertex>(); public readonly List<ushort> I = new List<ushort>(); public void SetNextVertex(Vertex v) { V.Add(v); } public void SetNextIndex(ushort i) { I.Add(i); } }
    public class MeshGenerationContext { public readonly List<MeshWriteData> Todas = new List<MeshWriteData>(); public MeshWriteData Allocate(int v, int i, Texture t = null) { MeshWriteData d = new MeshWriteData { T = t }; Todas.Add(d); return d; } }
}
