using System;
using System.Collections.Generic;
using DG.Tweening;
using SurvivorGame.Abilities;
using TMPro;
using Toolkit.UIFramework;
using ToolKit.Audio;
using UnityEngine;
using UnityEngine.UI;

namespace SurvivorGame
{
    public class GameHudPanel : UIBase
    {
        [Header("容器组件")]
        [SerializeField] private CanvasGroup topContainer;
        
        [Header("经验组件")]
        [SerializeField] private UIExpProgressBar uIExpProgressBar;
        [SerializeField] private TMP_Text levelText;
        
        [Header("计数组件")]
        [SerializeField] private UIAmountIndicator killedEnemyIndicator;
        [SerializeField] private UIGoldIndicator uIGoldIndicator;
        
        [Header("时间组件")]
        [SerializeField] private UITimerText uITimerText;
        
        [Header("Boss组件")]
        [SerializeField] private UIBossFightWarn uIBossFightWarn;
        [SerializeField] private UIBossHealthBar uIBossHealthBar;
        
        [Header("按钮组件")]
        [SerializeField] private Button pauseButton;
        
        [Header("能力组件")]
        [SerializeField] private UIAbilityListIndicator abilityActiveListIndicator;
        [SerializeField] private UIAbilityListIndicator abilityPassiveListIndicator;
        protected void OnEnable()
        {
            pauseButton.onClick.AddListener(OnPauseButtonClick);
        }

        protected void OnDisable()
        {
            pauseButton.onClick.RemoveListener(OnPauseButtonClick);
        }

        private void OnPauseButtonClick()
        {
            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);
            UIManager.Instance.Show<PausePanel>();
        }

        public void ShowBossFightWarn()=>uIBossFightWarn.Show();

        public void HideBossFightWarn()
        {
            uIBossFightWarn.Hide();
            topContainer.DOFade(0f, 0.3f);
        }

        public void ShowBossHealthBar(BossfightData data)
        {
            uIBossHealthBar.UpdateData(data);
            uIBossHealthBar.Show();
        }

        public void HideBossHealthBar()
        {
            uIBossHealthBar.Hide();
            topContainer.DOFade(1f, 0.3f);
        }
        public void LinkBossToHealthBar(EnemyController boss)=>uIBossHealthBar.SetBoss(boss);

        public void RefreshAbilities()
        {
            abilityActiveListIndicator.Refresh();
            abilityPassiveListIndicator.Refresh();
        }
    }
}