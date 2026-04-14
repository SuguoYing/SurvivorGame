
using ToolKit.Easing;
using ToolKit.Audio;
using ToolKit.InputKit;
using Toolkit.UIFramework;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SurvivorGame
{
    public class StageCompletePanel : UIBase
    {
        [Header("组件设置")]
        [SerializeField] Button button;
        private static readonly int StageCompleteHash = "Stage Complete".GetHashCode();
        protected override void OnStart()
        {
            base.OnStart();
            button.onClick.AddListener(OnButtonClicked);
        }
        public void Show(UnityAction onFinish = null)
        {
            canvasGroup.alpha = 0;
            canvasGroup.DoAlpha(1f, 0.3f).SetUnscaledTime(true).SetOnFinish(onFinish);

            gameObject.SetActive(true);

            GameController.AudioManager.PlaySound(StageCompleteHash);

            EventSystem.current.SetSelectedGameObject(button.gameObject);

            GameController.InputManager.onInputChanged += OnInputChanged;
        }

        public void Hide(UnityAction onFinish = null)
        {
            canvasGroup.DoAlpha(0f, 0.3f).SetUnscaledTime(true).SetOnFinish(() => {
                gameObject.SetActive(false);
                onFinish?.Invoke();
            });

            GameController.InputManager.onInputChanged -= OnInputChanged;
        }

        private void OnButtonClicked()
        {
            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);
            Time.timeScale = 1;
            GameController.Instance.LoadMainMenu();

            GameController.InputManager.onInputChanged -= OnInputChanged;
        }

        private void OnInputChanged(InputType prevInput, InputType inputType)
        {
            if (prevInput == InputType.UIJoystick)
            {
                EventSystem.current.SetSelectedGameObject(button.gameObject);
            }
        }
    }
}