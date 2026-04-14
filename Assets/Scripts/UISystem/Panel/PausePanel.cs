using ToolKit.Easing;
using System.Collections.Generic;
using ToolKit.Audio;
using ToolKit.InputKit;
using Toolkit.UIFramework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
namespace SurvivorGame
{
    public class PausePanel : UIBase
    {
        [Header("组件设置")]
        [SerializeField] List<UIAbilityListIndicator> pauseAbilitiesLists;
        
        [Header("Settings")]
        [SerializeField] private UIToggle soundUIToggle;
        [SerializeField] private UIToggle musicUIToggle;
        [SerializeField] Button continueButton;
        [SerializeField] Button exitButton;
        
        public event UnityAction OnStartedClosing;
        public event UnityAction OnClosed;

        private StageSave stageSave;


        protected override void OnStart()
        {
            base.OnStart();
            continueButton.onClick.AddListener(ContinueButtonClick);
            exitButton.onClick.AddListener(ExitButtonClick);
            soundUIToggle.SetToggle(GameController.AudioManager.SoundVolume != 0);
            musicUIToggle.SetToggle(GameController.AudioManager.MusicVolume != 0);

            soundUIToggle.onChanged += (soundEnabled) => GameController.AudioManager.SoundVolume = soundEnabled ? 1 : 0;
            musicUIToggle.onChanged += (musicEnabled) => GameController.AudioManager.MusicVolume = musicEnabled ? 1 : 0;

            stageSave = GameController.SaveManager.GetSave<StageSave>("Stage");
        }
        

        protected override void OnShow()
        {
            base.OnShow();

            Time.timeScale = 0f;

            for (int i = 0; i < pauseAbilitiesLists.Count; i++)
            {
                var abilityList = pauseAbilitiesLists[i];

                abilityList.Show();
                abilityList.Refresh();
            }
            EventSystem.current.SetSelectedGameObject(null);
            soundUIToggle.Select();
            GameController.InputManager.onInputChanged += OnInputChanged;
        }

        public void Close()
        {
            
            canvasGroup.DoAlpha(0, 0.3f).SetUnscaledTime(true).SetOnFinish(() => {
                gameObject.SetActive(false);
                Time.timeScale = 1f;
                GameController.InputManager.onInputChanged -= OnInputChanged;
                OnClosed?.Invoke();
            });

            OnStartedClosing?.Invoke();
        }

        private void OnInputChanged(InputType prevInput, InputType inputType)
        {
            if (prevInput == InputType.UIJoystick)
            {
                EasingManager.DoNextFrame(soundUIToggle.Select);
            }
        }

        private void ContinueButtonClick()
        {
            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);
            Close();
        }

        private void ExitButtonClick()
        {
            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);
            Time.timeScale = 1f;

            stageSave.IsPlaying = false;

            StageController.ReturnToMainMenu();
        }

        protected override void OnDestroy()
        {
            base.OnDestroy();
            GameController.InputManager.onInputChanged -= OnInputChanged;
        }
    }
}