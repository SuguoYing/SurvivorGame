using ToolKit.Audio;
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SurvivorGame.Abilities
{
    public class UIAbilityCard : MonoBehaviour
    {
        [Header("能力图标")]
        [SerializeField] Image abilityIcon;

        [Space]
        [SerializeField] TMP_Text titleText;
        [SerializeField] TMP_Text descriptionText;

        [Header("Level Text")]
        [SerializeField] TMP_Text levelText;
        [SerializeField] Image levelBackgroundImage;
        [SerializeField] Color levelBackgroundColor;
        [SerializeField] Color levelBackgroundNewColor;
        [SerializeField] Color levelBackgroundEvoColor;

        [Space]
        [SerializeField] GameObject evolutionBlock;
        [SerializeField] Image evolutionIcon;

        [Space]
        [SerializeField] Button button;
        public Selectable Selectable => button;

        [Header("Icon Background")]
        [SerializeField] Image iconBackgroundImage;
        [SerializeField] Color iconBackgroundColor;
        [SerializeField] Color iconBackgroundEvoColor;

        public AbilityData Data { get; private set; }

        private Action<AbilityData> onAbilitySelected;

        private void Awake()
        {
            button.onClick.AddListener(OnAbilitySelected);
        }

        public void Init(Action<AbilityData> onAbilitySelected)
        {
            this.onAbilitySelected = onAbilitySelected;
        }

        public void SetData(AbilityData abilityData, int level)
        {
            Data = abilityData;

            abilityIcon.sprite = abilityData.Icon;

            titleText.text = abilityData.Title;
            descriptionText.text = abilityData.Description;

            if (abilityData.IsEvolution)
            {
                levelBackgroundImage.color = levelBackgroundEvoColor;
                levelText.text = $"EVO";
            }
            else if(level == -1 || abilityData.IsEndgameAbility)
            {
                levelBackgroundImage.color = levelBackgroundNewColor;
                levelText.text = $"NEW!";
            }
            else
            {
                levelBackgroundImage.color = levelBackgroundColor;
                levelText.text = $"LVL {level + 2}";
            }

            iconBackgroundImage.color = abilityData.IsEvolution ? iconBackgroundEvoColor : iconBackgroundColor;

            if(StageController.AbilityManager.HasEvolution(Data.AbilityType, out var otherType))
            {
                var otherData = StageController.AbilityManager.GetAbilityData(otherType);
                var otherIcon = otherData.Icon;

                evolutionBlock.SetActive(true);
                evolutionIcon.sprite = otherIcon;
            } 
            else
            {
                evolutionBlock.SetActive(false);
            }
        }

        private void OnAbilitySelected()
        {
            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);
            onAbilitySelected?.Invoke(Data);
        }
    }
}