using System;
using System.Collections;
using ToolKit.Easing;
using ToolKit.Audio;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using System.Collections.Generic;
using ToolKit.Attributes;
using ToolKit.EventSystem;
using Toolkit.UIFramework;

namespace SurvivorGame
{
    public class LobbyPanel : UIBase
    {
        [Header("关卡数据")] 
        [SerializeField] private StagesDatabase stagesDatabase;
        [SerializeField] private Transform stageCardParent;
        [SerializeField] private GameObject stageCardPrefab;
        [SerializeField] private List<UIStageCard> stageCards;

        [Header("按钮")] [SerializeField] private Button upgradesButton;
        [SerializeField] private Button settingsButton;
        [SerializeField] private Button charactersButton;

        [Header("继续界面")] 
        [SerializeField] private ContinuePanel continuePanel;
        [SerializeField] private Image continueBackgroundImage;
        [SerializeField] private RectTransform contituePopupRect;
        [SerializeField] private Button leftButton;
        [SerializeField] private Button rightButton;
        [ReadOnly] public StageSave save;

        protected override void OnAwake()
        {
            stageCardParent.GetComponentsInChildren<UIStageCard>(stageCards);
            
            if (stagesDatabase == null)
            {
                stagesDatabase = GameHelper.Instance.StagesDatabase;
            }
            
            InitStageCards();
        }

        private void InitStageCards()
        {
            if (stageCards.Count == stagesDatabase.StagesCount)
            {
                return;
            }

            Debug.Log(
                $"<color=yellow>[LobbyWidget]</color> : need :{stagesDatabase.StagesCount},has :{stageCards.Count} ");
            int needCount = stagesDatabase.StagesCount - stageCards.Count;
            for (int i = 0; i < needCount; i++)
            {
                var stageCard = Instantiate(stageCardPrefab, stageCardParent);
                var uiStageCard = stageCard.GetComponent<UIStageCard>();
                stageCards.Add(uiStageCard);
            }
        }

        private void OnEnable()
        {
            EventManager.Instance.Subscribe<PlayStageEvent>(OnPlayStageEventHandler);
        }


        private void OnDisable()
        {
            EventManager.Instance.Unsubscribe<PlayStageEvent>(OnPlayStageEventHandler);
        }

        protected override void OnStart()
        {
            save = GameController.SaveManager.GetSave<StageSave>("Stage");

            CheckIsPlaying();

            GameController.InputManager.InputAsset.UI.Settings.performed += OnSettingsInputClicked;
            

            for (int i = 0; i < stagesDatabase.StagesCount; i++)
            {
                stageCards[i].Init(stagesDatabase.GetStage(i), i);
                stageCards[i].Refresh(false);
            }

            if (continuePanel != null)
            {
                continuePanel.Init(this);
            }

            upgradesButton.onClick.AddListener(OnUpgradesButtonClicked);
            settingsButton.onClick.AddListener(OnSettingsButtonClicked);
            charactersButton.onClick.AddListener(OnCharactersButtonClicked);
        }

        private void CheckIsPlaying()
        {
            if (save.IsPlaying && GameController.HasInstance)
            {
                continueBackgroundImage.gameObject.SetActive(true);

                contituePopupRect.gameObject.SetActive(true);
            }
            else
            {
                save.SetSelectedStageId(save.MaxReachedStageId);
            }
        }
        protected void OnApplicationQuit()
        {
            upgradesButton.onClick.RemoveListener(OnUpgradesButtonClicked);
            settingsButton.onClick.RemoveListener(OnSettingsButtonClicked);
            charactersButton.onClick.RemoveListener(OnCharactersButtonClicked);
        }

        private void OnSettingsButtonClicked()
        {
            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);
            UIManager.Instance.Show<SettingsPanel>();
            UIManager.Instance.Hide<LobbyPanel>();
        }

        private void OnCharactersButtonClicked()
        {
            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);
            UIManager.Instance.Show<CharactersSelectPanel>();
            UIManager.Instance.Hide<LobbyPanel>();
        }

        private void OnUpgradesButtonClicked()
        {
            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);
            UIManager.Instance.Show<UpgradesPanel>();
            UIManager.Instance.Hide<LobbyPanel>();
        }


        protected override void OnShow()
        {
            base.OnShow();
            GameController.InputManager.InputAsset.UI.Settings.performed += OnSettingsInputClicked;
        }

        protected override void OnHide()
        {
            base.Hide();
            GameController.InputManager.InputAsset.UI.Settings.performed -= OnSettingsInputClicked;
        }

        public void OnPlayButtonClicked(int index)
        {

        }

        private void IncremenSelectedStageId()
        {
            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);
        }

        private void DecrementSelectedStageId()
        {
            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);
        }

        private void OnSettingsInputClicked(InputAction.CallbackContext context)
        {
            settingsButton.onClick?.Invoke();
        }

        public void ConfirmButtonClicked()
        {
            save.ResetStageData = false;

            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);
            GameController.Instance.LoadStage();
        }

        public void CancelButtonClicked()
        {
            save.IsPlaying = false;

            continueBackgroundImage.DoAlpha(0, 0.3f)
                .SetOnFinish(() => continueBackgroundImage.gameObject.SetActive(false));
            contituePopupRect.DoAnchorPosition(Vector2.down * 2500, 0.3f).SetEasing(EasingType.SineIn)
                .SetOnFinish(() => contituePopupRect.gameObject.SetActive(false));
        }
        
        private void OnPlayStageEventHandler(PlayStageEvent obj)
        {
            int index = obj.StageIndex;
            Debug.Log($"Playing stage {index}");
            if (index < 0 || index >= stagesDatabase.StagesCount)
            {
                index = save.SelectedStageId;
            }

            save.SetSelectedStageId(index);
            save.IsPlaying = true;
            save.ResetStageData = true;
            save.Time = 0f;
            save.XP = 0f;
            save.XPLEVEL = 0;

            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);
            GameController.Instance.LoadStage();
        }
    }
}