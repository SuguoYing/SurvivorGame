namespace SurvivorGame
{
    /// <summary>
    /// 敌人类型枚举
    /// 定义游戏中所有可用的敌人类型
    /// 用于敌人数据配置、生成系统和行为控制
    /// </summary>
    public enum EnemyType
    {
        // ==================== 天使类敌人 ====================
        /// <summary>天使 - 飞行敌人，通常具有治疗或辅助能力</summary>
        Angel = 0,
        
        // ==================== 恶魔类敌人 ====================
        /// <summary>小恶魔 - 快速移动的近战敌人</summary>
        Chort = 1,
        
        /// <summary>医生 - 具有治疗能力的特殊敌人</summary>
        Doc = 2,
        
        /// <summary>小鬼 - 小型恶魔，群体出现</summary>
        Imp = 5,
        
        /// <summary>死灵法师 - 远程魔法攻击，可召唤骷髅</summary>
        Necromancer = 9,
        
        /// <summary>恶魔领主 - 强大的近战敌人</summary>
        Wogol = 17,
        
        // ==================== 哥布林类敌人 ====================
        /// <summary>哥布林 - 基础近战敌人</summary>
        Goblin = 3,
        
        /// <summary>蒙面兽人 - 中等强度的近战敌人</summary>
        Masked_Orc = 8,
        
        /// <summary>兽人萨满 - 远程魔法攻击，可施放法术</summary>
        Orc_Shaman = 10,
        
        /// <summary>兽人战士 - 高血量近战敌人</summary>
        Orc_Warrior = 11,
        
        // ==================== 蜥蜴类敌人 ====================
        /// <summary>蜥蜴人（雌性）- 敏捷的近战敌人</summary>
        Lizard_F = 6,
        
        /// <summary>蜥蜴人（雄性）- 强壮的近战敌人</summary>
        Lizard_M = 7,
        
        // ==================== 亡灵类敌人 ====================
        /// <summary>骷髅 - 基础亡灵敌人</summary>
        Skelet = 13,
        
        /// <summary>僵尸 - 缓慢但血量较高的敌人</summary>
        Zombie = 18,
        
        /// <summary>寒冰僵尸 - 具有冰冻攻击的特殊僵尸</summary>
        Ice_Zombie = 4,
        
        /// <summary>小僵尸 - 弱小的僵尸，群体出现</summary>
        Tiny_Zombie = 16,
        
        // ==================== 植物类敌人 ====================
        /// <summary>南瓜怪 - 植物类敌人，可能具有特殊攻击</summary>
        Pumpkin_Dude = 12,
        
        /// <summary>沼泽怪 - 水生/沼泽环境的敌人</summary>
        Swampy = 14,
        
        /// <summary>史莱姆 - 凝胶状敌人，可能分裂</summary>
        Slime = 19,
        
        // ==================== 昆虫/小型敌人 ====================
        /// <summary>小鼻涕虫 - 极弱的小型敌人</summary>
        Tiny_Slug = 15,
        
        // ==================== 暗影类敌人 ====================
        /// <summary>暗影 - 暗影类敌人，可能具有隐身或瞬移能力</summary>
        Shade = 20,
    }
}