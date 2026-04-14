using ToolKit.Singleton;
using UnityEngine;
namespace SurvivorGame
{
    /// <summary>
    /// 升级管理器接口，定义升级系统的核心功能
    /// </summary>
    public interface IUpgradesManager
    {
        /// <summary>
        /// 增加升级等级
        /// </summary>
        /// <param name="upgradeType">升级类型</param>
        public void IncrementUpgradeLevel(UpgradeType upgradeType);

        /// <summary>
        /// 获取升级等级
        /// </summary>
        /// <param name="upgradeType">升级类型</param>
        /// <returns>升级等级</returns>
        public int GetUpgradeLevel(UpgradeType upgradeType);
        
        /// <summary>
        /// 检查升级是否已获取
        /// </summary>
        /// <param name="upgradeType">升级类型</param>
        /// <returns>是否已获取</returns>
        public bool IsUpgradeAquired(UpgradeType upgradeType);

        /// <summary>
        /// 获取升级数据
        /// </summary>
        /// <param name="upgradeType">升级类型</param>
        /// <returns>升级数据</returns>
        public UpgradeData GetUpgradeData(UpgradeType upgradeType);

        /// <summary>
        /// 获取升级值
        /// </summary>
        /// <param name="upgradeType">升级类型</param>
        /// <returns>升级值</returns>
        public float GetUpgadeValue(UpgradeType upgradeType);
    }
}
