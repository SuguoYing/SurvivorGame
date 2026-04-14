using System.Collections.Generic;
using UnityEngine;

namespace SurvivorGame.Currency
{
    [CreateAssetMenu(fileName = "Currencies Database", menuName = "SO/Database/Currencies Database")]
    public class CurrenciesDatabase : ScriptableObject
    {
        [SerializeField] private List<CurrencyData> currencies;

        public CurrencyData GetCurrency(string id)
        {
            for(int i = 0; i < currencies.Count; i++)
            {
                if (currencies[i].id == id) return currencies[i];
            }

            return null;
        }
    }
}