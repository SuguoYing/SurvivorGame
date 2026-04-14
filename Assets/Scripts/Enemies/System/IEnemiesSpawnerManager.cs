using ToolKit.Pool;
using System.Collections.Generic;
using ToolKit.Extensions;
using ToolKit.Singleton;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;
using ToolKit.Attributes;
using Unity.Collections;

namespace SurvivorGame
{
    public interface IEnemiesSpawnerManager
    {
        /// <summary>
        /// 初始化敌人生成器
        /// </summary>
        /// <param name="director">关卡导演，用于获取敌人波次信息</param>
        void Init(PlayableDirector director);
        

        /// <summary>
        /// 获取离指定点最近的敌人
        /// </summary>
        /// <param name="point">参考点</param>
        /// <returns>最近的敌人，如果没有则返回 null</returns>
        EnemyController GetClosestEnemy(Vector2 point);
        /// <summary>
        /// 生成单个敌人
        /// </summary>
        /// <param name="enemyType">敌人类型</param>
        /// <param name="position">生成位置</param>
        /// <param name="onEnemyDiedCallback">敌人死亡回调</param>
        /// <returns>生成的敌人实例</returns>
        EnemyController Spawn(EnemyType enemyType, Vector2 position, UnityAction<EnemyController> onEnemyDiedCallback = null);

        /// <summary>
        /// 生成多个敌人
        /// </summary>
        /// <param name="type">敌人类型</param>
        /// <param name="waveOverride">波次覆盖数据</param>
        /// <param name="circularSpawn">是否环形生成</param>
        /// <param name="amount">生成数量</param>
        /// <param name="onEnemyDiedCallback">敌人死亡回调</param>
        void Spawn(EnemyType type, WaveOverride waveOverride, bool circularSpawn = false, int amount = 1, UnityAction<EnemyController> onEnemyDiedCallback = null);

        /// <summary>
        /// 获取随机可见的敌人
        /// </summary>
        /// <returns>随机可见的敌人，如果没有则返回 null</returns>
        EnemyController GetRandomVisibleEnemy();
        

        /// <summary>
        /// 获取指定半径内的敌人
        /// </summary>
        /// <param name="position">中心位置</param>
        /// <param name="radius">半径</param>
        /// <returns>敌人列表</returns>
        List<EnemyController> GetEnemiesInRadius(Vector2 position, float radius);
        

        /// <summary>
        /// 杀死所有敌人
        /// </summary>
        void KillEveryEnemy();
        

        /// <summary>
        /// 对所有敌人造成伤害
        /// </summary>
        /// <param name="damage">伤害值</param>
        void DealDamageToAllEnemies(float damage);
        

        /// <summary>
        /// 敌人死亡回调
        /// </summary>
        /// <param name="enemy">死亡的敌人</param>
        void OnEnemyDied(EnemyController enemy);
        

        /// <summary>
        /// BossAsset 死亡回调
        /// </summary>
        /// <param name="boss">死亡的 boss</param>
        void OnBossDied(EnemyController boss);
        

        /// <summary>
        /// 生成 boss
        /// </summary>
        /// <param name="bossType">boss 类型</param>
        /// <param name="spawnPosition">生成位置</param>
        /// <param name="onBossDied">boss 死亡回调</param>
        /// <returns>生成的 boss 实例</returns>
        EnemyController SpawnBoss(BossType bossType, Vector2 spawnPosition, UnityAction<EnemyController> onBossDied = null);

        /// <summary>
        /// 获取 boss 数据
        /// </summary>
        /// <param name="bossType">boss 类型</param>
        /// <returns>boss 数据</returns>
        BossfightData GetBossData(BossType bossType);
    }
}