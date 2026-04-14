using System.Collections.Generic;
using UnityEngine;

namespace SurvivorGame
{
    /// <summary>
    /// 敌人数据库，存储所有敌人类型的数据
    /// </summary>
    [CreateAssetMenu(fileName = "Enemies Database",menuName = "SO/Enemies Database")]
    public class EnemiesDatabase : ScriptableObject
    {
        /// <summary>
        /// 敌人数据列表
        /// </summary>
        [SerializeField] List<EnemyData> enemies;

        /// <summary>
        /// 获取敌人数量
        /// </summary>
        public int EnemiesCount => enemies.Count;

        /// <summary>
        /// 通过索引获取敌人数据
        /// </summary>
        /// <param name="index">索引</param>
        /// <returns>敌人数据</returns>
        public EnemyData GetEnemyData(int index)
        {
            return enemies[index];
        }

        /// <summary>
        /// 通过敌人类型获取敌人数据
        /// </summary>
        /// <param name="type">敌人类型</param>
        /// <returns>敌人数据，如果未找到则返回 null</returns>
        public EnemyData GetEnemyData(EnemyType type)
        {
            for(int i = 0; i < enemies.Count; i++)
            {
                if (enemies[i].enemyType == type) return enemies[i];
            }

            return null;
        }

        /// <summary>
        /// 获取敌人数据字典
        /// </summary>
        /// <returns>敌人类型到敌人数据的字典</returns>
        public Dictionary<EnemyType, EnemyData> GetEnemyDataDictionary()
        {
            var dictionary = new Dictionary<EnemyType, EnemyData>();

            for(int i = 0; i < enemies.Count; i++)
            {
                if (!dictionary.ContainsKey(enemies[i].enemyType))
                {
                    dictionary.Add(enemies[i].enemyType, enemies[i]);
                }
            }

            return dictionary;
        }
    }
}