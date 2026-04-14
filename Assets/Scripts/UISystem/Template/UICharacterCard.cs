
using SurvivorGame.Abilities;
using SurvivorGame.Currency;
using TMPro;
using ToolKit.Attributes;
using ToolKit.Audio;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SurvivorGame
{
    public class UICharacterCard : MonoBehaviour
    {
        [SerializeField] RectTransform rect;
        public RectTransform Rect => rect;

        [Header("Info")]
        [SerializeField]private Image iconImage;
        [SerializeField]private TMP_Text titleLabel;
        [SerializeField]private GameObject startingAbilityObject;
        [SerializeField]private Image startingAbilityImage;

        [Header("Button")]
        [SerializeField]private Button upgradeButton;
        [SerializeField]private Color enabledButtonColor;
        [SerializeField]private Color disabledButtonColor;
        [SerializeField]private Color selectedButtonColor;

        [Header("Stats")]
        [SerializeField]private  TMP_Text hpText;
        [SerializeField]private  TMP_Text damageText;
        [SerializeField]private UIAmountIndicator costLabel;
        [SerializeField]private TMP_Text buttonText;
        [SerializeField]private string selectedButtonText = "Selected";
        [SerializeField]private string unselectedButtonText = "Select";
        public CurrencySave GoldCurrency { get; private set; }
        private CharactersSave charactersSave;

        public Selectable Selectable => upgradeButton;

        public CharacterData Data { get; private set; }
        public int CharacterId { get; private set; }

        public bool IsSelected { get; private set; }

        private void Start()
        {
            upgradeButton.onClick.AddListener(SelectButtonClick);
        }

        public void Init(int id, CharacterData characterData, AbilitiesDatabase database)
        {
            if(charactersSave == null)
            {
                charactersSave = GameController.SaveManager.GetSave<CharactersSave>("Characters");
                charactersSave.onSelectedCharacterChanged += RedrawVisuals;
            }

            if (GoldCurrency == null)
            {
                GoldCurrency = GameController.SaveManager.GetSave<CurrencySave>("gold");
                GoldCurrency.onGoldAmountChanged += OnGoldAmountChanged;
            }

            startingAbilityObject.SetActive(characterData.HasStartingAbility);

            if(characterData.HasStartingAbility)
            {
                var abilityData = database.GetAbility(characterData.StartingAbility);
                startingAbilityImage.sprite = abilityData.Icon;
            }

            Data = characterData;
            CharacterId = id;

            RedrawVisuals();
        }

        private void RedrawVisuals()
        {
            titleLabel.text = Data.CharacterName;
            iconImage.sprite = Data.Icon;

            hpText.text = $"CurHp: {Data.BaseHP}";
            damageText.text = $"Damage: {Data.BaseDamage}";

            RedrawButton();
        }

        private void RedrawButton()
        {
            if (charactersSave.HasCharacterBeenBought(CharacterId))
            {
                costLabel.gameObject.SetActive(false);
                buttonText.gameObject.SetActive(true);

                if(charactersSave.SelectedCharacterId == CharacterId)
                {
                    upgradeButton.interactable = false;
                    upgradeButton.image.color = selectedButtonColor;

                    buttonText.text = selectedButtonText;

                } 
                else
                {
                    upgradeButton.interactable = true;
                    upgradeButton.image.color = enabledButtonColor;

                    buttonText.text = unselectedButtonText;
                }
            }
            else
            {
                costLabel.gameObject.SetActive(true);
                buttonText.gameObject.SetActive(false);

                costLabel.SetAmount(Data.Cost);

                if (GoldCurrency.CanAfford(Data.Cost))
                {
                    upgradeButton.interactable = true;
                    upgradeButton.image.color = enabledButtonColor;
                }
                else
                {
                    upgradeButton.interactable = false;
                    upgradeButton.image.color = disabledButtonColor;
                }
            }
        }

        private void SelectButtonClick()
        {
            if (!charactersSave.HasCharacterBeenBought(CharacterId))
            {
                GoldCurrency.Withdraw(Data.Cost);
                charactersSave.AddBoughtCharacter(CharacterId);
            }

            charactersSave.SetSelectedCharacterId(CharacterId);

            GameController.AudioManager.PlaySound(AudioManager.BUTTON_CLICK_HASH);

            EventSystem.current.SetSelectedGameObject(upgradeButton.gameObject);
        }

        private void OnGoldAmountChanged(int amount)
        {
            RedrawButton();
        }

        public void Select()
        {
            EventSystem.current.SetSelectedGameObject(upgradeButton.gameObject);
        }

        public void Clear()
        {
            if (GoldCurrency != null)
            {
                GoldCurrency.onGoldAmountChanged -= OnGoldAmountChanged;
            }

            if (charactersSave != null)
            {
                charactersSave.onSelectedCharacterChanged -= RedrawVisuals;
            }
        }
    }
}