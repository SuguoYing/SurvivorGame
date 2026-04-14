using UnityEngine;
using UnityEngine.Timeline;
using ToolKit.Attributes;

namespace SurvivorGame
{
    [CreateAssetMenu(fileName = "Stage Data", menuName = "SO/Stage/Stage Data")]
    public class StageData : ScriptableObject
    {
        [Header("展示数据")]
        public Sprite icon; 
        public string displayName;

        [Header("Time;ine数据")]
        public TimelineAsset timeline;
        
        [Header("关卡设置")]
        public StageGroundType stageGroundType;
        public StageGroundData stageGroundData;
        public float EnemyDamage;
        public float EnemyHP;
        public bool UseCustomMusic;
        
        [Header("后处理设置")]
        public Color SpotlightColor;
        public Color SpotlightShadowColor;
        
        [Header("音乐设置")]
        
        [Condition("UseCustomMusic")]
        public string MusicName;
    }


}