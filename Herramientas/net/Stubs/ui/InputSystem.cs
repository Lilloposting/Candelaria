// Imitacion minima de com.unity.inputsystem para compilar sin Unity. Las firmas son las del paquete. No va al juego.
// Si otro modulo trae la suya, borrar esta: la interfaz solo usa Keyboard.current, Keyboard[Key], ButtonControl.wasPressedThisFrame/isPressed y Mouse.current.
namespace UnityEngine.InputSystem
{
    public enum Key { None = 0, Space = 1, Enter = 2, Tab = 3, A = 15, B = 16, C = 17, D = 18, E = 19, F = 20, G = 21, H = 22, I = 23, J = 24, K = 25, L = 26, M = 27, N = 28, O = 29, P = 30, Q = 31, R = 32, S = 33, T = 34, U = 35, V = 36, W = 37, X = 38, Y = 39, Z = 40, Digit1 = 41, Digit2 = 42, Digit3 = 43, Digit4 = 44, Digit5 = 45, Digit6 = 46, Digit7 = 47, Digit8 = 48, Digit9 = 49, Digit0 = 50, Escape = 60, NumpadEnter = 77 }
    public class InputDevice { }
    public class Keyboard : InputDevice { public static Keyboard current { get { return null; } } public Controls.KeyControl this[Key key] { get { return null; } } }
    public class Mouse : InputDevice { public static Mouse current { get { return null; } } public Controls.ButtonControl leftButton { get { return null; } } }
}
namespace UnityEngine.InputSystem.Controls
{
    public class ButtonControl { public bool isPressed { get { return false; } } public bool wasPressedThisFrame { get { return false; } } public bool wasReleasedThisFrame { get { return false; } } }
    public class KeyControl : ButtonControl { }
}
