using UnityEngine;
using ToolKit.Easing;
using System.Collections;
using System.Collections.Generic;
using SurvivorGame.Abilities;
using ToolKit.Audio;
using ToolKit.InputKit;
using Toolkit.UIFramework;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace SurvivorGame
{
    public class ChestPanel : UIBase
    {

        private static readonly int ChestWindowPopupHash = "Chest Window Popup".GetHashCode();
        private static readonly int ChestInProgressHash = "Chest In Progress".GetHashCode();

        [Header("窗口组件")]
        [SerializeField] RectTransform windowRect;
        [SerializeField] ChestCoinsParticleBehavior coinsParticle;
        [SerializeField] UIAmountIndicator coinsLabel;
        [SerializeField] private Image chestImage;
        [SerializeField] private Sprite closeChestSprite;
        [SerializeField] private Sprite openChestSprite;

        [Header("")]
        [SerializeField] Vector2 openedPosition;
        [SerializeField] Vector2 closedPosition;
        

        [Header("")]
        [SerializeField] Button backgroundButton;
        [SerializeField] Button takeButton;
        [SerializeField] CanvasGroup takeButtonCanvasGroup;

        [Header("Gold Reward")]
        [SerializeField] int baseRewardAmount = 100;
        [SerializeField] int tierRewardAmount = 50;
        [SerializeField] int randomRewardAmount = 50;

        [Header("Timings")]
        [SerializeField] float linesAnimationDuration = 5;
        [SerializeField] float abilityAppearDelay = 0.5f;
        

        private Coroutine coinsCoroutine;
        private IEasingCoroutine takeButtonCoroutine;

        public bool IsAnimationPlaying { get; private set;}
        private int coinsReward;
        

        private float cacheMusicVolume;
        private AudioSource chestSound;

        public event UnityAction OnClosed;

        protected override void OnAwake()
        {
            base.OnAwake();
            takeButton.onClick.AddListener(TakeButton);
            backgroundButton.onClick.AddListener(SkipAnimationButton);
        }
        protected override void OnStart()
        {
            takeButton.interactable = false;
        }

        protected override void OnShow()
        {
            OpenWindow();
        }
        public int tierId;
        public List<AbilityData> abilities;
        public List<AbilityData> selectedAbilities;
        public void CacheData(int tierId, List<AbilityData> abilities, List<AbilityData> selectedAbilities)
        {
            this.tierId = tierId;
            this.abilities = abilities;
            this.selectedAbilities = selectedAbilities;
        }
        private void OpenWindow()
        {
            cacheMusicVolume = GameController.Music.volume;
            GameController.Music.DoVolume(0, 0.3f).SetUnscaledTime(true);

            backgroundButton.gameObject.SetActive(true);
            EventSystem.current.SetSelectedGameObject(backgroundButton.gameObject);

            windowRect.anchoredPosition = closedPosition;

            windowRect.DoAnchorPosition(openedPosition, 0.3f).SetUnscaledTime(true).SetEasing(EasingType.SineOut).SetOnFinish(() => 
            {
                chestImage.sprite = closeChestSprite;
            });
            
            coinsReward = baseRewardAmount + tierId * tierRewardAmount + Random.Range(0, randomRewardAmount);
            coinsCoroutine = StartCoroutine(CoinsCoroutine(coinsReward, linesAnimationDuration + abilityAppearDelay * (selectedAbilities.Count - 2)));

            IsAnimationPlaying = true;

            takeButton.gameObject.SetActive(false);
            takeButton.interactable = false;

            GameController.InputManager.onInputChanged += OnInputChanged;

            GameController.AudioManager.PlaySound(ChestWindowPopupHash);
        }
        private IEnumerator CoinsCoroutine(int coinsAmount, float duration)
        {
            coinsLabel.SetAmount(0);

            coinsParticle.Show();

            yield return new WaitForSecondsRealtime(0.8f);

            chestSound = GameController.AudioManager.PlaySound(ChestInProgressHash);

            coinsParticle.PlayParticle();

            float time = 0;

            float soundTime = 0;

            while (time < duration)
            {
                yield return null;
                time += Time.unscaledDeltaTime;

                var t = time / duration;

                coinsLabel.SetAmount(Mathf.CeilToInt(coinsAmount * t));

                if(Time.unscaledTime - soundTime > 0.1f)
                {
                    soundTime = Time.unscaledTime;
                }
            }
            coinsLabel.SetAmount(coinsAmount);

            coinsParticle.StopParticle();

            IsAnimationPlaying = false;

            takeButton.gameObject.SetActive(true);
            takeButtonCanvasGroup.alpha = 0;
            takeButtonCoroutine = takeButtonCanvasGroup.DoAlpha(1, 0.3f).SetUnscaledTime(true).SetOnFinish(() => 
            { 
                takeButton.interactable = true;
                EventSystem.current.SetSelectedGameObject(takeButton.gameObject);
            });
        }

        private void SkipAnimationButton()
        {
            if (IsAnimationPlaying)
            {
                IsAnimationPlaying = false;

                StopCoroutine(coinsCoroutine);

                coinsParticle.StopParticle();

                coinsLabel.SetAmount(coinsReward);

                chestImage.sprite = openChestSprite;
                

                takeButtonCoroutine.StopIfExists();

                takeButton.gameObject.SetActive(true);
                takeButtonCanvasGroup.alpha = 1;
                takeButton.interactable = true;

                EventSystem.current.SetSelectedGameObject(takeButton.gameObject);

                if(chestSound != null) chestSound.DoVolume(0f, 0.2f).SetUnscaledTime(true).SetOnFinish(() => chestSound.Stop());
            }
        }

        private void TakeButton()
        {
            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);

            GameController.TempGold.Deposit(coinsReward);

            CloseWindow();
        }

        public void CloseWindow()
        {
            GameController.Music.DoVolume(cacheMusicVolume, 0.3f).SetUnscaledTime(true);

            windowRect.DoAnchorPosition(closedPosition, 0.3f).SetUnscaledTime(true).SetEasing(EasingType.SineIn).SetOnFinish(() =>
            {
                Time.timeScale = 1;
                backgroundButton.gameObject.SetActive(false);

                OnClosed?.Invoke();
            });

            GameController.InputManager.onInputChanged -= OnInputChanged;
        }

        private void OnInputChanged(InputType prevInput, InputType inputType)
        {
            if (prevInput == InputType.UIJoystick)
            {
                if (IsAnimationPlaying)
                {
                    EventSystem.current.SetSelectedGameObject(backgroundButton.gameObject);
                } else
                {
                    EventSystem.current.SetSelectedGameObject(takeButton.gameObject);
                }
                
            }
        }
    }
}