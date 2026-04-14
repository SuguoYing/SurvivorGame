using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

namespace SurvivorGame
{
    /// <summary>
    /// 敌人数据类
    /// </summary>
    [CreateAssetMenu(fileName = "Enemy Data", menuName = "SO/Enemy/Enemy Data")]
    public class EnemyData:ScriptableObject
    {
        // 获取敌人类型
        public EnemyType enemyType;
        // 获取敌人预制体
        public GameObject prefab;
        // 获取敌人图标
        public Sprite icon;
        // 获取敌人掉落数据
        public List<EnemyDropData> enemyDropList;
    }
}