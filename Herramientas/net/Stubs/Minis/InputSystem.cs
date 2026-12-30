// Imitacion minima de com.unity.inputsystem para compilar sin Unity. Firmas del paquete 1.x / 6.x. No va al juego.
// Trae todo lo que usan los minijuegos y la interfaz (Stubs/ui): si estan las dos, dejar esta y borrar la otra.
namespace UnityEngine.InputSystem
{
    public enum Key { None = 0, Space = 1, Enter = 2, Tab = 3, A = 15, B = 16, C = 17, D = 18, E = 19, F = 20, G = 21, H = 22, I = 23, J = 24, K = 25, L = 26, M = 27, N = 28, O = 29, P = 30, Q = 31, R = 32, S = 33, T = 34, U = 35, V = 36, W = 37, X = 38, Y = 39, Z = 40, Digit1 = 41, Digit2 = 42, Digit3 = 43, Digit4 = 44, Digit5 = 45, Digit6 = 46, Digit7 = 47, Digit8 = 48, Digit9 = 49, Digit0 = 50, LeftShift = 51, RightShift = 52, LeftCtrl = 55, Escape = 60, LeftArrow = 61, RightArrow = 62, UpArrow = 63, DownArrow = 64, NumpadEnter = 77 }
    public abstract class InputControl { }
    public abstract class InputControl<TValue> : InputControl where TValue : struct { public TValue ReadValue() { return default(TValue); } }
    public class InputDevice : InputControl { }
    public class Pointer : InputDevice { public Controls.Vector2Control position { get { return null; } } public Controls.DeltaControl delta { get { return null; } } }
    public class Keyboard : InputDevice { public static Keyboard current { get { return null; } } public Controls.KeyControl this[Key key] { get { return null; } } }
    public class Mouse : Pointer { public static Mouse current { get { return null; } } public Controls.ButtonControl leftButton { get { return null; } } public Controls.ButtonControl rightButton { get { return null; } } public Controls.DeltaControl scroll { get { return null; } } }
}
namespace UnityEngine.InputSystem.Controls
{
    public class AxisControl : InputControl<float> { }
    public class ButtonControl : AxisControl { public bool isPressed { get { return false; } } public bool wasPressedThisFrame { get { return false; } } public bool wasReleasedThisFrame { get { return false; } } }
    public class KeyControl : ButtonControl { }
    public class Vector2Control : InputControl<Vector2> { }
    public class DeltaControl : Vector2Control { }
}
