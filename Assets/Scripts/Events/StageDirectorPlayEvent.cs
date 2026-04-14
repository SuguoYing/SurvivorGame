using ToolKit.EventSystem;
using UnityEngine.Playables;
namespace SurvivorGame
{
    public struct StageDirectorPlayEvent:IGameEvent
    {
        public PlayableDirector Director;

        public StageDirectorPlayEvent(PlayableDirector director)
        {
            this.Director = director;
        }
    }
}