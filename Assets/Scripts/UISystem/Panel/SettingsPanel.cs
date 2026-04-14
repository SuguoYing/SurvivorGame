using ToolKit.Audio;
using ToolKit.Easing;
using ToolKit.InputKit;
using Toolkit.UIFramework;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
namespace SurvivorGame
{
    public class SettingsPanel : UIBase
    {
        [Header("组件设置")]
        [SerializeField] private UIToggle soundUIToggle;
        [SerializeField] private UIToggle musicUIToggle;
        
        [Header("按钮设置")]
        [SerializeField] private Button backButton;
        [SerializeField] private Button exitButton;

        protected override void OnStart()
        {
            base.OnStart();
            EasingManager.DoNextFrame().SetOnFinish(InitToggles);
        }

        private void InitToggles()
        {
            soundUIToggle.SetToggle(GameController.AudioManager.SoundVolume != 0);
            musicUIToggle.SetToggle(GameController.AudioManager.MusicVolume != 0);

            soundUIToggle.onChanged += (soundEnabled) => GameController.AudioManager.SoundVolume = soundEnabled ? 1 : 0;
            musicUIToggle.onChanged += (musicEnabled) => GameController.AudioManager.MusicVolume = musicEnabled ? 1 : 0;
        }

        protected override void OnInit()
        {
            backButton.onClick.AddListener(OnBackButtonClicked);
            exitButton.onClick.AddListener(OnExitButtonClicked);
        }

        private void OnBackButtonClicked()
        {
            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);
            UIManager.Instance.Hide<SettingsPanel>();
            UIManager.Instance.Show<LobbyPanel>();
        }

        protected override void OnShow()
        {
            base.OnShow();
            
            EasingManager.DoNextFrame(() => {
                soundUIToggle.Select();
                GameController.InputManager.InputAsset.UI.Back.performed += OnBackInputClicked;
            });
            GameController.InputManager.onInputChanged += OnInputChanged;
        }

        protected override void OnHide()
        {
            base.Hide();
            GameController.InputManager.InputAsset.UI.Back.performed -= OnBackInputClicked;
            GameController.InputManager.onInputChanged -= OnInputChanged;
        }

        private void OnBackInputClicked(InputAction.CallbackContext context)
        {
            backButton.onClick?.Invoke();
        }

        private void OnInputChanged(InputType prevInput, InputType inputType)
        {
            if (prevInput == InputType.UIJoystick)
            {
                EasingManager.DoNextFrame(soundUIToggle.Select);
            }
        }

        private void OnExitButtonClicked()
        {
#if UNITY_EDITOR
            EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}