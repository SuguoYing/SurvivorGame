namespace SurvivorGame.Abilities
{
    /// <summary>
    /// 能力类型枚举
    /// 按功能分类：
    /// 0-99: 主动能力
    /// 100-199: 被动能力
    /// 200-299: 进化能力
    /// 1000-1099: 武器能力
    /// 1100-1199: 进化武器能力
    /// 2000+: 最终能力
    /// </summary>
    public enum AbilityType
    {
        // 主动能力 (0-99)
        ShootingStar = 0,       // 流星
        GuardianEye = 1,        // 守护之眼
        LightningAmulet = 2,    // 闪电护符
        RollingStone = 3,       // 滚石
        IceShard = 4,           // 冰碎片
        MagicRune = 5,          // 魔法符文
        Fireball = 6,           // 火球
        Boomerang = 7,          // 回旋镖
        FlyingDagger = 8,       // 飞刃
        SolarMagnifier = 9,     // 太阳放大镜

        // 被动能力 (100-199)
        Magnet = 100,           // 磁铁
        MoveSpeed = 101,        // 移动速度
        Damage = 102,           // 伤害
        MaxHP = 103,            // 最大生命值
        XP = 104,               // 经验值
        Cooldown = 105,         // 冷却时间
        RestoreHP = 106,        // 生命值恢复
        DamageReduction = 107,  // 伤害减免
        ProjectileSpeed = 108,  // 投射物速度
        Size = 109,             // 大小
        Duration = 110,         // 持续时间
        IncreasedGold = 111,    // 增加金币

        // 进化能力 (200-299)
        VoidStar = 200,         // 虚空星
        TimeGazer = 201,        // 时间凝视者
        ThunderRing = 202,      // 雷霆环
        MaceBall = 203,         // 狼牙球
        SilverStakes = 204,     // 银桩
        SpikyTrap = 205,        // 尖刺陷阱
        Meteor = 206,           // 流星
        Recoiler = 207,         // 反冲器
        TwinDagger = 208,       // 双匕首
        LunarProjector = 209,   // 月球投射器

        // 武器能力 (1000-1099)
        WoodenWand = 1000,      //  wooden wand
        SteelSword = 1001,      //  steel sword

        // 进化武器能力 (1100-1199)
        AncientScepter = 1100,  //  ancient scepter
        SacredBlade = 1101,     //  sacred blade

        // 最终能力 (2000+)
        HealEndgame = 2001,     // 最终治疗
        GoldEndgame = 2002,     // 最终金币
    }
}
