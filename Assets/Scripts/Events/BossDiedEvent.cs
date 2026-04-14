using ToolKit.EventSystem;

namespace SurvivorGame
{
    public class BossDiedEvent:GameEventBase
    {
        public EnemyController Boss { get; set; }
        public BossType BossType { get; set; }

        public BossDiedEvent(EnemyController boss, BossType bossType)
        {
            this.Boss = boss;
            this.BossType = bossType;
        }
    }
}