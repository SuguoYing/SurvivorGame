using System;
using SurvivorGame.Abilities;
using SurvivorGame.Currency;
using ToolKit.Singleton;
using UnityEngine;

namespace SurvivorGame
{
    public class GameHelper:PersistentSingleton<GameHelper>
    {
        [Header("升级数据库")]
        [SerializeField] private UpgradesDatabase upgradesDatabase;
        public UpgradesDatabase UpgradesDatabase => upgradesDatabase;
        
        [Header("角色数据库")]
        [SerializeField] private CharactersDatabase charactersDatabase;
        public CharactersDatabase CharactersDatabase => charactersDatabase;
        
        [Header("货币数据库")]
        [SerializeField] private CurrenciesDatabase currenciesDatabase;
        public CurrenciesDatabase CurrenciesDatabase => currenciesDatabase;
        [Header("技能数据库")]
        [SerializeField] private AbilitiesDatabase abilitiesDatabase;
        public AbilitiesDatabase AbilitiesDatabase => abilitiesDatabase;
        
        [Header("关卡数据库")]
        [SerializeField] private StagesDatabase stagesDatabase;
        public StagesDatabase StagesDatabase => stagesDatabase;
        
        // [Header("商店数据库")]
        // [SerializeField] private ShopDatabase shopDatabase;
        // public ShopDatabase ShopDatabase => shopDatabase;
        
        [Header("敌人数据库")]
        [SerializeField] private EnemiesDatabase enemiesDatabase;
        public EnemiesDatabase EnemiesDatabase => enemiesDatabase;
        
        [Header("Boss数据库")]
        [SerializeField] private BossfightDatabase bossesDatabase;
        public BossfightDatabase BossesDatabase => bossesDatabase;
    }
}