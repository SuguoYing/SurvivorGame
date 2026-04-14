using UnityEngine;

namespace SurvivorGame.Currency
{
    [CreateAssetMenu(fileName = "Currency Data", menuName = "SO/Currency/Currency Data")]
    public class CurrencyData:ScriptableObject
    {
        public string id;
        public string currencyName;
        public Sprite icon;
    }
}