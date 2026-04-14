using UnityEngine;
namespace SurvivorGame
{
    public static class GameConstant
    {
        public static class Scene
        {
            public const string StartScene = "Start Scene";
            public const string MainMenu = "Main Menu Scene";
            public const string Game = "Game Scene";
        }
        public static class SaveLoad
        {
            public const string UpgradesSaveName = "Upgrades Save";
        }
        public static class Audio
        {
            public const string MainMenuMusic = "Main Menu Music";
        }
        public static class Colors
        {
            public static readonly Color GrayColor = new Color(0.5f, 0.5f, 0.5f, 1f);
            public static readonly Color GreenColor = new Color(0.2f, 0.8f, 0.2f, 1f);
            public static readonly Color RedColor = new Color(0.8f, 0.2f, 0.2f, 1f);
        }
    }
    
}