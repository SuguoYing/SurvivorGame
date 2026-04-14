using SurvivorGame;
using ToolKit.Singleton;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace ToolKit.InputKit
{
    public class InputManager : PersistentSingleton<InputManager>, IInputManager
    {
        private InputAsset inputAsset;
        public InputAsset InputAsset => inputAsset;

        private InputSave save;

        public InputType ActiveInput { get => save.ActiveInput; private set => save.ActiveInput = value; }
        public Vector2 MovementValue { get; private set; }
        

        public event UnityAction<InputType, InputType> onInputChanged;

        protected override void Awake()
        {
            base.Awake();   

            GameController.RegisterInputManager(this);

            inputAsset = new InputAsset();

            Init();
        }

        private void OnEnable()
        {
            inputAsset.Enable();
        }

        private void OnDisable()
        {
            if(inputAsset != null) inputAsset.Disable();
        }

        public void Init()
        {
            save = GameController.SaveManager.GetSave<InputSave>("Input");

            if(Gamepad.current != null)
            {
                ActiveInput = InputType.Gamepad;
            } else
            {
                ActiveInput = InputType.UIJoystick;
            }

            inputAsset.GamepadDetection.Detection.performed += GamepadDetection;
        }

        private void Update()
        {
            if (ActiveInput != InputType.Keyboard && Keyboard.current != null && Keyboard.current.wasUpdatedThisFrame && !Keyboard.current.CheckStateIsAtDefaultIgnoringNoise())
            {
                Debug.Log("Switching To Keyboard");

                var prevInput = ActiveInput;
                ActiveInput = InputType.Keyboard;

                onInputChanged?.Invoke(prevInput, InputType.Keyboard);
            }

            if(ActiveInput != InputType.UIJoystick && 
                (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame ||
                ActiveInput == InputType.Gamepad && Gamepad.current == null || 
                Touchscreen.current != null && Touchscreen.current.wasUpdatedThisFrame))
            {
                Debug.Log("Switching To UI Joystick");

                var prevInput = ActiveInput;
                ActiveInput = InputType.UIJoystick;

                onInputChanged?.Invoke(prevInput, InputType.UIJoystick);
            }

            if (ActiveInput != InputType.UIJoystick)
            {
                MovementValue = inputAsset.Gameplay.Movement.ReadValue<Vector2>();
            } 
        }

        private void GamepadDetection(InputAction.CallbackContext obj)
        {
            if (ActiveInput != InputType.Gamepad)
            {
                Debug.Log("Switching To Gamepad");

                var prevInput = ActiveInput;
                ActiveInput = InputType.Gamepad;

                onInputChanged?.Invoke(prevInput, InputType.Gamepad);
            }
        }
    }

    public enum InputType
    {
        UIJoystick = 1,
        Keyboard = 2,
        Gamepad = 4,
    }
}