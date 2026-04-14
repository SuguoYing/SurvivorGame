using System.Collections.Generic;
using ToolKit.Save;
using UnityEngine;

namespace SurvivorGame
{
    /// <summary>
    /// 升级保存类，处理升级数据的保存和加载
    /// </summary>
    [System.Serializable]
    public class UpgradesSave : ISave
    {
        /// <summary>
        /// 保存的升级数据数组
        /// </summary>
        [SerializeField] UpgradeSave[] savedUpgrades;

        /// <summary>
        /// 升级等级字典，用于快速访问升级等级
        /// </summary>
        private Dictionary<UpgradeType, int> upgradesLevels;

        /// <summary>
        /// 初始化升级保存数据
        /// </summary>
        public void Init()
        {
            upgradesLevels = new Dictionary<UpgradeType, int>();

            if (savedUpgrades == null) savedUpgrades = new UpgradeSave[0];

            for (int i = 0; i < savedUpgrades.Length; i++)
            {
                var save = savedUpgrades[i];

                if (upgradesLevels.ContainsKey(save.UpgradeType))
                {
                    var savedLevel = upgradesLevels[save.UpgradeType];

                    if (save.Level > savedLevel)
                    {
                        upgradesLevels[save.UpgradeType] = save.Level;
                    }
                }
                else
                {
                    upgradesLevels.Add(save.UpgradeType, save.Level);
                }
            }
        }

        /// <summary>
        /// 获取升级等级
        /// </summary>
        /// <param name="upgrade">升级类型</param>
        /// <returns>升级等级，未找到返回-1</returns>
        public int GetUpgradeLevel(UpgradeType upgrade)
        {
            if (upgradesLevels.ContainsKey(upgrade))
            {
                return upgradesLevels[upgrade];
            }
            else
            {
                return -1;
            }
        }

        /// <summary>
        /// 设置升级等级
        /// </summary>
        /// <param name="upgrade">升级类型</param>
        /// <param name="level">升级等级</param>
        public void SetUpgradeLevel(UpgradeType upgrade, int level)
        {
            if (upgradesLevels.ContainsKey(upgrade))
            {
                upgradesLevels[upgrade] = level;
            }
            else
            {
                upgradesLevels.Add(upgrade, level);
            }
        }

        /// <summary>
        /// 移除升级
        /// </summary>
        /// <param name="upgrade">升级类型</param>
        public void RemoveUpgrade(UpgradeType upgrade)
        {
            if (upgradesLevels.ContainsKey(upgrade))
            {
                upgradesLevels.Remove(upgrade);
            }
        }

        /// <summary>
        /// 刷新保存数据
        /// </summary>
        public void Flush()
        {
            savedUpgrades = new UpgradeSave[upgradesLevels.Count];

            int i = 0;

            foreach (var upgrade in upgradesLevels.Keys)
            {
                var upgradeSave = new UpgradeSave(upgrade, upgradesLevels[upgrade]);
                savedUpgrades[i++] = upgradeSave;
            }
        }

        /// <summary>
        /// 清空升级数据
        /// </summary>
        public void Clear()
        {
            upgradesLevels.Clear();
        }

        /// <summary>
        /// 单个升级的保存数据类
        /// </summary>
        [System.Serializable]
        private class UpgradeSave
        {
            /// <summary>
            /// 升级类型
            /// </summary>
            [SerializeField] UpgradeType upgradeType;
            /// <summary>
            /// 升级等级
            /// </summary>
            [SerializeField] int level;

            /// <summary>
            /// 获取升级类型
            /// </summary>
            public UpgradeType UpgradeType => upgradeType;
            /// <summary>
            /// 获取升级等级
            /// </summary>
            public int Level => level;

            /// <summary>
            /// 构造函数
            /// </summary>
            /// <param name="upgradeType">升级类型</param>
            /// <param name="level">升级等级</param>
            public UpgradeSave(UpgradeType upgradeType, int level)
            {
                this.upgradeType = upgradeType;
                this.level = level;
            }
        }
    }
}