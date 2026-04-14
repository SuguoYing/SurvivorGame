using ToolKit.EventSystem;
using UnityEngine.Playables;

namespace SurvivorGame
{
    public struct DirectorPlayedEvent : IGameEvent
    {
        public PlayableDirector Director;

        public DirectorPlayedEvent(PlayableDirector director)
        {
            this.Director = director;
        }
    }
    public struct DirectorStoppedEvent:IGameEvent
    {
        public PlayableDirector Director;

        public DirectorStoppedEvent(PlayableDirector director)
        {
            this.Director = director;
        }
    }
    public struct DirectorPausedEvent:IGameEvent
    {
        public PlayableDirector Director;
        public DirectorPausedEvent(PlayableDirector director)
        {
            this.Director = director;
        }
    }

}