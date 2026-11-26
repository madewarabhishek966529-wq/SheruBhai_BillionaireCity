using UnityEngine;
using UnityEngine.InputSystem;

namespace SheruBhai.Input
{
    /// <summary>
    /// Creates the default InputActionAsset with OnFoot, Vehicle, UI and Menu action maps.
    /// </summary>
    public static class SheruInputActionsFactory
    {
        public static InputActionAsset CreateDefaultAsset()
        {
            SheruVirtualTouchDevice.EnsureLayoutRegistered();

            InputActionAsset asset = ScriptableObject.CreateInstance<InputActionAsset>();
            asset.name = "SheruInputActions";

            // OnFoot map
            InputActionMap onFoot = asset.AddActionMap("OnFoot");

            InputAction move = onFoot.AddAction("Move", InputActionType.Value, expectedControlLayout: "Vector2");
            move.AddBinding("<SheruVirtualTouch>/move");
            move.AddBinding("<Gamepad>/leftStick");
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/w")
                .With("Down", "<Keyboard>/s")
                .With("Left", "<Keyboard>/a")
                .With("Right", "<Keyboard>/d");
            move.AddCompositeBinding("2DVector")
                .With("Up", "<Keyboard>/upArrow")
                .With("Down", "<Keyboard>/downArrow")
                .With("Left", "<Keyboard>/leftArrow")
                .With("Right", "<Keyboard>/rightArrow");

            InputAction lookDelta = onFoot.AddAction("LookDelta", InputActionType.Value, expectedControlLayout: "Vector2");
            lookDelta.AddBinding("<SheruVirtualTouch>/lookDelta");

            InputAction lookStick = onFoot.AddAction("LookStick", InputActionType.Value, expectedControlLayout: "Vector2");
            lookStick.AddBinding("<Gamepad>/rightStick");

            InputAction interact = onFoot.AddAction("Interact", InputActionType.Button);
            interact.AddBinding("<SheruVirtualTouch>/interact");
            interact.AddBinding("<Gamepad>/buttonSouth");
            interact.AddBinding("<Keyboard>/e");

            InputAction sprint = onFoot.AddAction("Sprint", InputActionType.Button);
            sprint.AddBinding("<SheruVirtualTouch>/sprint");
            sprint.AddBinding("<Gamepad>/leftStickPress");
            sprint.AddBinding("<Keyboard>/leftShift");

            InputAction pause = onFoot.AddAction("Pause", InputActionType.Button);
            pause.AddBinding("<SheruVirtualTouch>/pause");
            pause.AddBinding("<Gamepad>/start");
            pause.AddBinding("<Keyboard>/escape");

            // Vehicle map (ready for Milestone 3)
            InputActionMap vehicle = asset.AddActionMap("Vehicle");
            InputAction throttle = vehicle.AddAction("Throttle", InputActionType.Value, expectedControlLayout: "Axis");
            throttle.AddBinding("<Gamepad>/rightTrigger");
            throttle.AddCompositeBinding("1DAxis")
                .With("Positive", "<Keyboard>/w")
                .With("Negative", "<Keyboard>/s");

            InputAction steer = vehicle.AddAction("Steer", InputActionType.Value, expectedControlLayout: "Axis");
            steer.AddBinding("<Gamepad>/leftStick/x");
            steer.AddCompositeBinding("1DAxis")
                .With("Positive", "<Keyboard>/d")
                .With("Negative", "<Keyboard>/a");

            vehicle.AddAction("Brake", InputActionType.Button).AddBinding("<Gamepad>/leftTrigger");
            vehicle.AddAction("ExitVehicle", InputActionType.Button).AddBinding("<Gamepad>/buttonNorth");
            vehicle.AddAction("LookDelta", InputActionType.Value, expectedControlLayout: "Vector2")
                   .AddBinding("<SheruVirtualTouch>/lookDelta");
            vehicle.AddAction("LookStick", InputActionType.Value, expectedControlLayout: "Vector2")
                   .AddBinding("<Gamepad>/rightStick");
            InputAction vehiclePause = vehicle.AddAction("Pause", InputActionType.Button);
            vehiclePause.AddBinding("<SheruVirtualTouch>/pause");
            vehiclePause.AddBinding("<Gamepad>/start");
            vehiclePause.AddBinding("<Keyboard>/escape");

            // UI map
            InputActionMap ui = asset.AddActionMap("UI");
            ui.AddAction("Point", InputActionType.PassThrough).AddBinding("<Pointer>/position");
            ui.AddAction("Click", InputActionType.PassThrough).AddBinding("<Pointer>/press");
            ui.AddAction("ScrollWheel", InputActionType.PassThrough).AddBinding("<Mouse>/scroll");
            ui.AddAction("Navigate", InputActionType.PassThrough).AddBinding("<Gamepad>/dpad");
            ui.AddAction("Submit", InputActionType.Button).AddBinding("<Gamepad>/buttonSouth");
            ui.AddAction("Cancel", InputActionType.Button).AddBinding("<Gamepad>/buttonEast");

            // Menu map
            InputActionMap menu = asset.AddActionMap("Menu");
            InputAction resume = menu.AddAction("Resume", InputActionType.Button);
            resume.AddBinding("<Keyboard>/escape");
            resume.AddBinding("<Gamepad>/start");
            resume.AddBinding("<Gamepad>/buttonEast");

            return asset;
        }
    }
}
