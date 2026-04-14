using UnityEngine;
namespace SurvivorGame
{
    /// <summary>
    /// 敌人掉落数据
    /// </summary>
   [System.Serializable]
    public class EnemyDropData
    { 
        // 获取掉落类型
        public DropType dropType;
        // 获取掉落概率
        [Range(0, 100)] public float chance;
    }
}