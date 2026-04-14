using ToolKit.EventSystem;

namespace SurvivorGame
{
    public class PlayStageEvent:GameEventBase
    {
        public int StageIndex { get; set; }
        public PlayStageEvent(int stageIndex)
        {
            StageIndex = stageIndex;
        }
    }
}