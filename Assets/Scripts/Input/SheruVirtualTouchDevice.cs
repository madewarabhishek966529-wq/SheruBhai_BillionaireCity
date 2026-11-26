using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;
using UnityEngine.InputSystem.Layouts;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.InputSystem.Utilities;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace SheruBhai.Input
{
    [StructLayout(LayoutKind.Explicit, Size = 20)]
    public struct SheruVirtualTouchState : IInputStateTypeInfo
    {
        public FourCC format => new FourCC('S', 'V', 'T', 'D');

        [InputControl(name = "move", layout = "Stick", usage = "Primary2DMotion", offset = 0)]
        [FieldOffset(0)]
        public Vector2 move;

        [InputControl(name = "lookDelta", layout = "Vector2", offset = 8)]
        [FieldOffset(8)]
        public Vector2 lookDelta;

        [InputControl(name = "interact", layout = "Button", bit = 0, offset = 16)]
        [InputControl(name = "sprint", layout = "Button", bit = 1, offset = 16)]
        [InputControl(name = "pause", layout = "Button", bit = 2, offset = 16)]
        [FieldOffset(16)]
        public uint buttons;
    }

    /// <summary>
    /// Virtual InputDevice fed by mobile touch HUD OnScreenControls so gameplay systems read Input System actions uniformly.
    /// </summary>
    [InputControlLayout(stateType = typeof(SheruVirtualTouchState), displayName = "Sheru Virtual Touch")]
    public class SheruVirtualTouchDevice : InputDevice
    {
        public const string LayoutName = "SheruVirtualTouch";

        public StickControl move { get; private set; }
        public Vector2Control lookDelta { get; private set; }
        public ButtonControl interact { get; private set; }
        public ButtonControl sprint { get; private set; }
        public ButtonControl pause { get; private set; }

        static SheruVirtualTouchDevice()
        {
            EnsureLayoutRegistered();
        }

#if UNITY_EDITOR
        [InitializeOnLoadMethod]
#endif
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        public static void EnsureLayoutRegistered()
        {
            foreach (string layout in InputSystem.ListLayouts())
            {
                if (layout == LayoutName)
                    return;
            }

            InputSystem.RegisterLayout<SheruVirtualTouchDevice>(LayoutName);
        }

        protected override void FinishSetup()
        {
            base.FinishSetup();
            move = GetChildControl<StickControl>("move");
            lookDelta = GetChildControl<Vector2Control>("lookDelta");
            interact = GetChildControl<ButtonControl>("interact");
            sprint = GetChildControl<ButtonControl>("sprint");
            pause = GetChildControl<ButtonControl>("pause");
        }
    }
}
