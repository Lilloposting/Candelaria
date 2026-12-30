// Imitación mínima del mando de com.unity.inputsystem para Vista.csproj. No va al juego: el chequeo de verdad es VistaReal.csproj.
namespace UnityEngine.InputSystem
{
    public class Gamepad : InputDevice
    {
        public static Gamepad current { get { return null; } }
        public Controls.StickControl leftStick { get { return null; } } public Controls.StickControl rightStick { get { return null; } } public Controls.DpadControl dpad { get { return null; } }
        public Controls.ButtonControl buttonSouth { get { return null; } } public Controls.ButtonControl buttonEast { get { return null; } } public Controls.ButtonControl buttonWest { get { return null; } } public Controls.ButtonControl buttonNorth { get { return null; } }
        public Controls.ButtonControl leftTrigger { get { return null; } } public Controls.ButtonControl rightTrigger { get { return null; } } public Controls.ButtonControl leftShoulder { get { return null; } } public Controls.ButtonControl rightShoulder { get { return null; } }
        public Controls.ButtonControl leftStickButton { get { return null; } } public Controls.ButtonControl rightStickButton { get { return null; } } public Controls.ButtonControl startButton { get { return null; } } public Controls.ButtonControl selectButton { get { return null; } }
    }
}
namespace UnityEngine.InputSystem.Controls
{
    public class StickControl : Vector2Control { }
    public class DpadControl : Vector2Control { public ButtonControl up { get { return null; } } public ButtonControl down { get { return null; } } public ButtonControl left { get { return null; } } public ButtonControl right { get { return null; } } }
}
