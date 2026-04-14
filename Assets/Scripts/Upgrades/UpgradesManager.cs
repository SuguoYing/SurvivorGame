using ToolKit.Singleton;
using UnityEngine;

namespace SurvivorGame
{
    /// <summary>
    /// 升级管理器类，实现IUpgradesManager接口，负责管理游戏中的升级系统
    /// </summary>
    public class UpgradesManager : PersistentSingleton<UpgradesManager>, IUpgradesManager
    {
        /// <summary>
        /// 升级数据库
        /// </summary>
        [SerializeField] private UpgradesDatabase database;

        /// <summary>
        /// 升级保存数据
        /// </summary>
        private UpgradesSave save;

        /// <summary>
        /// 初始化升级管理器
        /// </summary>
        protected override void Awake()
        {
            base.Awake();

            // 获取升级保存数据
            save = GameController.SaveManager.GetSave<UpgradesSave>(GameConstant.SaveLoad.UpgradesSaveName);
            save.Init();

            // 初始化所有升级的开发模式起始等级
            for(int i = 0; i < database.UpgradesCount; i++)
            {
                var upgrade = database.GetUpgrade(i);

                if(GetUpgradeLevel(upgrade.UpgradeType) < upgrade.DevStartLevel)
                {
                    save.SetUpgradeLevel(upgrade.UpgradeType, upgrade.DevStartLevel);
                }
            }
        }

        /// <summary>
        /// 增加升级等级
        /// </summary>
        /// <param name="upgradeType">升级类型</param>
        public void IncrementUpgradeLevel(UpgradeType upgradeType)
        {
            var level = save.GetUpgradeLevel(upgradeType);
            save.SetUpgradeLevel(upgradeType, level + 1);
        }

        /// <summary>
        /// 获取升级等级
        /// </summary>
        /// <param name="upgradeType">升级类型</param>
        /// <returns>升级等级</returns>
        public int GetUpgradeLevel(UpgradeType upgradeType)
        {
            return save.GetUpgradeLevel(upgradeType);
        }

        /// <summary>
        /// 检查升级是否已获取
        /// </summary>
        /// <param name="upgradeType">升级类型</param>
        /// <returns>是否已获取</returns>
        public bool IsUpgradeAquired(UpgradeType upgradeType)
        {
            var level = save.GetUpgradeLevel(upgradeType);

            return level != -1;
        }

        /// <summary>
        /// 获取升级数据
        /// </summary>
        /// <param name="upgradeType">升级类型</param>
        /// <returns>升级数据</returns>
        public UpgradeData GetUpgradeData(UpgradeType upgradeType)
        {
            return database.GetUpgrade(upgradeType);
        }

        /// <summary>
        /// 获取升级值
        /// </summary>
        /// <param name="upgradeType">升级类型</param>
        /// <returns>升级值</returns>
        public float GetUpgadeValue(UpgradeType upgradeType)
        {
            var data = GetUpgradeData(upgradeType);
            var level = GetUpgradeLevel(upgradeType);

            if(level >= 0)
            {
                return data.GetLevel(level).Value;
            }

            return 0;
        }
    }
}