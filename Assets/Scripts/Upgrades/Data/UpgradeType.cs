namespace SurvivorGame
{
    /// <summary>
    /// 升级类型枚举，定义游戏中所有可升级的属性类型
    /// </summary>
    public enum UpgradeType
    {
        /// <summary>
        /// 护甲升级
        /// </summary>
        Armor = 0,
        /// <summary>
        /// 生命值升级
        /// </summary>
        Health = 1,
        /// <summary>
        /// 治疗效果升级
        /// </summary>
        Healing = 2, 
        /// <summary>
        /// 伤害升级
        /// </summary>
        Damage = 3, 
        /// <summary>
        /// 复活能力升级
        /// </summary>
        Revive = 4,
    }
}