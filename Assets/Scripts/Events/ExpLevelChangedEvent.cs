using ToolKit.EventSystem;

namespace SurvivorGame
{
    public class ExpLevelChangedEvent : GameEventBase
    {
        public int Level { get; private set; }

        public ExpLevelChangedEvent(int level)
        {
            Level = level;
        }
    }
}