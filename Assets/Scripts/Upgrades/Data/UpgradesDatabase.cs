using System.Collections.Generic;
using UnityEngine;

namespace SurvivorGame
{
    /// <summary>
    /// 升级数据库类，存储所有升级数据
    /// </summary>
    [CreateAssetMenu(fileName = "Upgrades", menuName = "SO/Upgrades/Upgrades Database")]
    public class UpgradesDatabase : ScriptableObject
    {
        /// <summary>
        /// 升级数据列表
        /// </summary>
        [SerializeField] List<UpgradeData> upgrades;

        /// <summary>
        /// 获取升级数据数量
        /// </summary>
        public int UpgradesCount => upgrades.Count;

        /// <summary>
        /// 通过索引获取升级数据
        /// </summary>
        /// <param name="index">升级索引</param>
        /// <returns>升级数据</returns>
        public UpgradeData GetUpgrade(int index)
        {
            return upgrades[index];
        }

        /// <summary>
        /// 通过升级类型获取升级数据
        /// </summary>
        /// <param name="upgradeType">升级类型</param>
        /// <returns>升级数据，如果未找到则返回null</returns>
        public UpgradeData GetUpgrade(UpgradeType upgradeType)
        {
            foreach(var upgrade in upgrades)
            {
                if(upgrade.UpgradeType == upgradeType)
                {
                    return upgrade;
                }
            }

            return null;
        }
    }
}