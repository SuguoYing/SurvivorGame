using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace SurvivorGame
{
    public class UIAmountIndicator : MonoBehaviour
    {
        [SerializeField] protected TMP_Text label;
        [SerializeField] protected Image icon;
        protected virtual void Awake()
        {
            if(label == null)
            {
                label = GetComponentInChildren<TMP_Text>();
            }
            if(icon == null)
            {
                icon = GetComponentInChildren<Image>();
            }
        }

        public virtual void SetAmount(int amount)
        {
            label.text = amount.ToString();
        }
    }
}