using ToolKit.Singleton;
using UnityEngine;

namespace SurvivorGame.Currency
{
    public class CurrenciesManager : PersistentSingleton<CurrenciesManager>
    {

        [SerializeField] private CurrenciesDatabase database;

        public void Init()
        {
            if (database == null)
            {
                database = GameHelper.Instance.CurrenciesDatabase;
            }
        }

        public Sprite GetIcon(string currencyId)
        {
            var data = database.GetCurrency(currencyId);

            if(data == null) return null;

            return data.icon;
        }

        public string GetName(string currencyId)
        {
            var data = database.GetCurrency(currencyId);

            if (data == null) return null;

            return data.currencyName;
        }
    }
}