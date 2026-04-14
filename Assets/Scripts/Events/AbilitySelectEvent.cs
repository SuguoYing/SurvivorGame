using System.Collections.Generic;
using SurvivorGame.Abilities;
using ToolKit.EventSystem;

namespace SurvivorGame
{
    public class AbilitySelectEvent : GameEventBase
    {
        public List<AbilityData> Abilities { get; private set; }
        public bool IsLevelUp { get; private set; }

        public AbilitySelectEvent(List<AbilityData> abilities, bool isLevelUp)
        {
            this.Abilities = abilities;
            this.IsLevelUp = isLevelUp;
        }
    }
}