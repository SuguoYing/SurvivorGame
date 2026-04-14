using System.Collections.Generic;
using UnityEngine;

namespace SurvivorGame
{
    /// <summary>
    /// 升级数据类，存储单个升级的所有信息
    /// </summary>
    [CreateAssetMenu(fileName = "Upgrades", menuName = "SO/Upgrades/Upgrade")]
    public class UpgradeData : ScriptableObject
    {
        /// <summary>
        /// 升级类型
        /// </summary>
        [SerializeField] UpgradeType upgradeType;
        /// <summary>
        /// 升级图标
        /// </summary>
        [SerializeField] Sprite icon;
        /// <summary>
        /// 升级标题
        /// </summary>
        [SerializeField] string title;
        /// <summary>
        /// 开发模式起始等级
        /// </summary>
        [SerializeField] int devStartLevel = 0;

        /// <summary>
        /// 获取升级类型
        /// </summary>
        public UpgradeType UpgradeType => upgradeType;
        /// <summary>
        /// 获取升级图标
        /// </summary>
        public Sprite Icon => icon;
        /// <summary>
        /// 获取升级标题
        /// </summary>
        public string Title => title;

        /// <summary>
        /// 获取开发模式起始等级
        /// </summary>
        public int DevStartLevel => devStartLevel;

        /// <summary>
        /// 升级等级列表
        /// </summary>
        [SerializeField] List<UpgradeLevel> levels;

        /// <summary>
        /// 获取升级等级数量
        /// </summary>
        public int LevelsCount => levels.Count;

        /// <summary>
        /// 获取指定等级的升级数据
        /// </summary>
        /// <param name="id">等级索引</param>
        /// <returns>升级等级数据</returns>
        public UpgradeLevel GetLevel(int id)
        {
            return levels[id];
        }
    }

    /// <summary>
    /// 升级等级类，存储单个等级的成本和价值
    /// </summary>
    [System.Serializable] 
    public class UpgradeLevel
    {
        /// <summary>
        /// 升级成本
        /// </summary>
        [SerializeField] int cost;
        /// <summary>
        /// 升级价值
        /// </summary>
        [SerializeField] float value;

        /// <summary>
        /// 获取升级成本
        /// </summary>
        public int Cost => cost;
        /// <summary>
        /// 获取升级价值
        /// </summary>
        public float Value => value;
    }
}