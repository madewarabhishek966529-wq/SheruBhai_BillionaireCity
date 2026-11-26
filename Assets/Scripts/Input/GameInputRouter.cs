using System;
using UnityEngine;
using UnityEngine.InputSystem;
using SheruBhai.Core;

namespace SheruBhai.Input
{
    public enum InputMode
    {
        OnFoot,
        Vehicle,
        Menu
    }

    /// <summary>
    /// Owns the active InputActionAsset, switches OnFoot/Vehicle/Menu action maps, and exposes normalized gameplay inputs.
    /// </summary>
    public class GameInputRouter : MonoBehaviour
    {
        [SerializeField] private InputActionAsset inputActionsAsset;

        private InputActionAsset runtimeAsset;
        private InputActionMap onFootMap;
        private InputActionMap vehicleMap;
        private InputActionMap uiMap;
        private InputActionMap menuMap;

        private InputAction moveAction;
        private InputAction lookDeltaAction;
        private InputAction lookStickAction;
        private InputAction interactAction;
        private InputAction sprintAction;
        private InputAction onFootPauseAction;
        private InputAction vehiclePauseAction;
        private InputAction menuResumeAction;

        public InputMode CurrentMode { get; private set; } = InputMode.OnFoot;
        public Vector2 MoveInput { get; private set; }
        public Vector2 LookDeltaInput { get; private set; }
        public Vector2 LookStickInput { get; private set; }
        public bool SprintHeld { get; private set; }

        public event Action InteractPressed;
        public event Action PauseTogglePressed;

        private void Awake()
        {
            SheruVirtualTouchDevice.EnsureLayoutRegistered();
            InitializeActions();
        }

        private void OnEnable()
        {
            BindCallbacks(true);
            uiMap?.Enable();
            ApplyMode(CurrentMode);

            if (AppLifecycleController.Instance != null)
                AppLifecycleController.Instance.InputResetRequested += ResetHeldInputs;
        }

        private void OnDisable()
        {
            if (AppLifecycleController.Instance != null)
                AppLifecycleController.Instance.InputResetRequested -= ResetHeldInputs;

            BindCallbacks(false);
            runtimeAsset?.Disable();
            ResetHeldInputs();
        }

        private void OnDestroy()
        {
            if (runtimeAsset != null && runtimeAsset != inputActionsAsset)
                Destroy(runtimeAsset);
        }

        private void Update()
        {
            if (CurrentMode != InputMode.OnFoot || onFootMap == null || !onFootMap.enabled)
            {
                ResetHeldInputs();
                return;
            }

            MoveInput = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
            LookDeltaInput = lookDeltaAction != null ? lookDeltaAction.ReadValue<Vector2>() : Vector2.zero;
            LookStickInput = lookStickAction != null ? lookStickAction.ReadValue<Vector2>() : Vector2.zero;
            SprintHeld = sprintAction != null && sprintAction.IsPressed();
        }

        public void SetMode(InputMode mode)
        {
            CurrentMode = mode;
            ApplyMode(mode);
            if (mode == InputMode.Menu)
                ResetHeldInputs();
        }

        public void ResetHeldInputs()
        {
            MoveInput = Vector2.zero;
            LookDeltaInput = Vector2.zero;
            LookStickInput = Vector2.zero;
            SprintHeld = false;
        }

        public InputActionAsset GetActiveAsset() => runtimeAsset;

        private void InitializeActions()
        {
            if (runtimeAsset != null) return;

            runtimeAsset = inputActionsAsset != null
                ? Instantiate(inputActionsAsset)
                : SheruInputActionsFactory.CreateDefaultAsset();

            onFootMap = runtimeAsset.FindActionMap("OnFoot", true);
            vehicleMap = runtimeAsset.FindActionMap("Vehicle", false);
            uiMap = runtimeAsset.FindActionMap("UI", false);
            menuMap = runtimeAsset.FindActionMap("Menu", false);

            moveAction = onFootMap.FindAction("Move", true);
            lookDeltaAction = onFootMap.FindAction("LookDelta", true);
            lookStickAction = onFootMap.FindAction("LookStick", false);
            interactAction = onFootMap.FindAction("Interact", true);
            sprintAction = onFootMap.FindAction("Sprint", false);
            onFootPauseAction = onFootMap.FindAction("Pause", false);
            vehiclePauseAction = vehicleMap?.FindAction("Pause", false);
            menuResumeAction = menuMap?.FindAction("Resume", false);
        }

        private void ApplyMode(InputMode mode)
        {
            if (runtimeAsset == null) return;

            onFootMap?.Disable();
            vehicleMap?.Disable();
            menuMap?.Disable();

            switch (mode)
            {
                case InputMode.OnFoot:
                    onFootMap?.Enable();
                    break;
                case InputMode.Vehicle:
                    vehicleMap?.Enable();
                    break;
                case InputMode.Menu:
                    menuMap?.Enable();
                    break;
            }
        }

        private void BindCallbacks(bool subscribe)
        {
            if (subscribe)
            {
                if (interactAction != null) interactAction.performed += OnInteractPerformed;
                if (onFootPauseAction != null) onFootPauseAction.performed += OnPausePerformed;
                if (vehiclePauseAction != null) vehiclePauseAction.performed += OnPausePerformed;
                if (menuResumeAction != null) menuResumeAction.performed += OnPausePerformed;
            }
            else
            {
                if (interactAction != null) interactAction.performed -= OnInteractPerformed;
                if (onFootPauseAction != null) onFootPauseAction.performed -= OnPausePerformed;
                if (vehiclePauseAction != null) vehiclePauseAction.performed -= OnPausePerformed;
                if (menuResumeAction != null) menuResumeAction.performed -= OnPausePerformed;
            }
        }

        private void OnInteractPerformed(InputAction.CallbackContext _)
        {
            if (CurrentMode == InputMode.OnFoot)
                InteractPressed?.Invoke();
        }

        private void OnPausePerformed(InputAction.CallbackContext _)
        {
            PauseTogglePressed?.Invoke();
        }
    }
}
