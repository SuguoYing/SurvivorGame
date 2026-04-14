using SurvivorGame.Currency;
using UnityEngine;
using ToolKit.Attributes;
namespace SurvivorGame
{
    public class UIGoldIndicator : UIAmountIndicator
    {
        [Tooltip("The unique identificator of the currency that is attached to this ui. There must be an entry with the same id in the Currencies Database")]
        [SerializeField] private string currencyID;

        [ReadOnly] public CurrencySave Currency;

        private void Start()
        {
            Currency = GameController.SaveManager.GetSave<CurrencySave>(currencyID);

            SetAmount(Currency.Amount);

            icon.sprite = GameController.CurrenciesManager.GetIcon(currencyID);

            Currency.onGoldAmountChanged += SetAmount;
        }

        private void OnDestroy()
        {
            Currency.onGoldAmountChanged -= SetAmount;
        }
    }
}