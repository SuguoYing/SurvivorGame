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
    /// <summary>
    /// 敌人生成器类，负责管理敌人的生成、池化和生命周期
    /// </summary>
    [DefaultExecutionOrder(-10)]
    public class EnemiesSpawnerSystem : MonoSingleton<EnemiesSpawnerSystem>, IEnemiesSpawnerManager
    {
        /// <summary>
        /// 当前活跃的敌人列表
        /// </summary>
        protected List<EnemyController> enemies = new List<EnemyController>();

        /// <summary>
        /// 敌人数据库，存储所有敌人类型的数据
        /// </summary>
        [Header("数据配置")]
        [SerializeField] protected EnemiesDatabase database;
        /// <summary>
        ///  boss战数据库，存储所有boss的数据
        /// </summary>
        [SerializeField] protected BossfightDatabase bossfightDatabase;

        /// <summary>
        /// 显示敌人死亡数量的UI指示器
        /// </summary>
        [Header("UI配置")]
        [SerializeField] protected UIAmountIndicator enemiesDiedLabel;

        /// <summary>
        /// 同时存在的最大敌人数量
        /// </summary>
        [SerializeField] protected int enemiesCap = 2000;

        /// <summary>
        /// 是否启用屏幕外敌人 teleport 功能
        /// </summary>
        [Header("Teleport配置参数")]

        [SerializeField] protected bool isOffscreenTeleportEnabled = true;
        /// <summary>
        /// 距离玩家的距离倍数，1表示相机对角线长度
        /// </summary>
        [SerializeField] protected float diagonalDistanceMultiplier = 1.3f;
        /// <summary>
        /// Teleport 锥形区域大小
        /// </summary>
        [SerializeField, Range(0, 1f)] protected float teleportConeSize = 0.8f;

        /// <summary>
        /// 当敌人数量超过此值时，停止 teleport
        /// </summary>
        [SerializeField] protected int enemiesTeleportCap = 100;

        /// <summary>
        /// 敌人死亡计数器
        /// </summary>
        [ToolKit.Attributes.ReadOnly] public int enemiesDiedCounter;

        /// <summary>
        /// 敌人对象池字典
        /// </summary>
        protected Dictionary<EnemyType, PoolComponent<EnemyController>> enemyPools;
        /// <summary>
        /// 敌人数据字典
        /// </summary>
        protected Dictionary<EnemyType, EnemyData> enemyDataDictionary;

        /// <summary>
        /// 关卡存档数据
        /// </summary>
        protected StageSave stageSave;

        /// <summary>
        /// 是否正在进行 boss 战
        /// </summary>
        [ToolKit.Attributes.ReadOnly] public bool IsBossfightActive;

        /// <summary>
        /// 主相机引用
        /// </summary>
        protected Camera mainCamera;

        /// <summary>
        /// 初始化组件
        /// </summary>
        protected override void Awake()
        {
            base.Awake();
            mainCamera = Camera.main;
        }

        /// <summary>
        /// 初始化敌人生成器
        /// </summary>
        /// <param name="director">关卡导演，用于获取敌人波次信息</param>
        public virtual void Init(PlayableDirector director)
        {
            // 获取敌人数据字典
            enemyDataDictionary = database.GetEnemyDataDictionary();

            // 获取关卡存档
            stageSave = GameController.SaveManager.GetSave<StageSave>("Stage");

            // 统计关卡中出现的敌人类型和最大数量
            Dictionary<EnemyType, int> enemiesOnLevel = new Dictionary<EnemyType, int>();

            var waves = director.GetAssets<WaveTrack, WaveAsset>();

            for(int i = 0; i < waves.Count; i++)
            {
                var wave = waves[i];
                var enemyType = wave.EnemyType;
                var enemiesCount = wave.EnemiesCount;

                if (enemiesOnLevel.ContainsKey(enemyType))
                {
                    if (enemiesOnLevel[enemyType] < enemiesCount)
                    {
                        enemiesOnLevel[enemyType] = enemiesCount;
                    }
                }
                else
                {
                    enemiesOnLevel.Add(enemyType, enemiesCount);
                }
            }

            // 获取所有在轨道中出现的敌人类型
            var trackEnemies = new List<EnemyType>();
            foreach (var output in director.playableAsset.outputs)
            {
                if(output.sourceObject is WaveTrack waveTrack)
                {
                    if (!trackEnemies.Contains(waveTrack.EnemyType))
                    {
                        trackEnemies.Add(waveTrack.EnemyType);
                    }
                }
            }

            // 初始化敌人对象池
            enemyPools = new Dictionary<EnemyType, PoolComponent<EnemyController>>();

            // 为每种敌人类型创建对象池
            foreach(var enemyType in enemiesOnLevel.Keys)
            {
                var data = database.GetEnemyData(enemyType);

                var amount = enemiesOnLevel[enemyType];
                if (amount > 100) amount = 100; // 限制最大池大小
                if (amount < 0) amount = 1; // 确保至少有一个

                var pool = new PoolComponent<EnemyController>($"Enemy {enemyType}", data.prefab, amount);

                enemyPools.Add(data.enemyType, pool);
            }

            // 确保所有在轨道中出现的敌人类型都有对象池
            foreach(var enemyType in trackEnemies)
            {
                if (!enemyPools.ContainsKey(enemyType))
                {
                    var data = database.GetEnemyData(enemyType);
                    var pool = new PoolComponent<EnemyController>($"Enemy {enemyType}", data.prefab, 1);

                    enemyPools.Add(data.enemyType, pool);
                }
            }

            // 初始化敌人死亡计数器
            enemiesDiedCounter = 0;
            if (!stageSave.ResetStageData)
            {
                enemiesDiedCounter = stageSave.EnemiesKilled;
            }
            
            // 更新UI显示
            enemiesDiedLabel.SetAmount(enemiesDiedCounter);
        }

        /// <summary>
        /// 每帧更新，处理屏幕外敌人 teleport
        /// </summary>
        protected virtual void Update()
        {
            // 检查是否启用 teleport 功能
            if (!isOffscreenTeleportEnabled || IsBossfightActive || enemies.Count > enemiesTeleportCap) return;

            // 计算相机对角线距离的平方
            var diagonalSqr = (CameraManager.HalfWidth * CameraManager.HalfWidth + CameraManager.HalfHeight * CameraManager.HalfHeight) * diagonalDistanceMultiplier;
            var diagonal = Mathf.Sqrt(diagonalSqr);

            // 计算 teleport 条件
            var dotValue = teleportConeSize - 1;
            var modValue = Mathf.Clamp(enemies.Count / 20, 1, 100);
            int frame = Time.frameCount % modValue;
            
            // 遍历敌人，检查是否需要 teleport
            for(int i = frame; i < enemies.Count; i += modValue)
            {
                var enemy = enemies[i];

                // 检查是否禁用了 teleport
                if (enemy.WaveOverride != null && enemy.WaveOverride.DisableOffscreenTeleport) continue;

                // 计算敌人到玩家的方向和距离
                var enemyToPlayer = enemy.transform.position - PlayerController.Player.transform.position;
                var direction = enemyToPlayer.normalized;
                var dot = Vector2.Dot(direction, PlayerController.Player.LookDirection);

                // 检查是否满足 teleport 条件
                if(diagonalSqr < enemyToPlayer.sqrMagnitude && dot < dotValue)
                {
                    // 计算 teleport 位置
                    var teleportPosition = PlayerController.Player.transform.position + Quaternion.Euler(0, 0, Random.Range(-45, 45)) * PlayerController.Player.LookDirection * diagonal;
                    enemy.transform.position = teleportPosition;
                }
            }
        }

        /// <summary>
        /// 获取离指定点最近的敌人
        /// </summary>
        /// <param name="point">参考点</param>
        /// <returns>最近的敌人，如果没有则返回 null</returns>
        public virtual EnemyController GetClosestEnemy(Vector2 point)
        {
            EnemyController closestEnemy = null;
            float closestDistance = float.MaxValue;

            for(int i = 0; i < enemies.Count; i++)
            {
                // 移除空引用
                if (enemies[i] == null)
                {
                    enemies.RemoveAt(i);
                    i--;
                    continue;
                }

                // 计算距离
                float distance = (point - enemies[i].transform.position.XY()).sqrMagnitude;

                // 更新最近敌人
                if(distance < closestDistance)
                {
                    closestEnemy = enemies[i];
                    closestDistance = distance;
                }
            }

            return closestEnemy;
        }

        /// <summary>
        /// 生成单个敌人
        /// </summary>
        /// <param name="enemyType">敌人类型</param>
        /// <param name="position">生成位置</param>
        /// <param name="onEnemyDiedCallback">敌人死亡回调</param>
        /// <returns>生成的敌人实例</returns>
        public virtual EnemyController Spawn(EnemyType enemyType, Vector2 position, UnityAction<EnemyController> onEnemyDiedCallback = null)
        {
            // 检查是否达到敌人上限
            if (enemies.Count >= enemiesCap) return null;

            var enemyData = enemyDataDictionary[enemyType];

            // 如果没有对应的对象池，创建一个
            if (!enemyPools.ContainsKey(enemyType))
            {
                var pool = new PoolComponent<EnemyController>($"Enemy {enemyType}", enemyData.prefab, 10);
                enemyPools.Add(enemyData.enemyType, pool);
            }

            // 从对象池获取敌人
            var enemy = enemyPools[enemyType].GetEntity();

            // 设置敌人数据
            enemy.SetData(enemyData);

            // 设置位置
            enemy.transform.position = position;

            // 注册回调
            enemy.onEnemyDied += OnEnemyDied;
            if (onEnemyDiedCallback != null) enemy.onEnemyDied += onEnemyDiedCallback;

            // 激活敌人
            enemy.Play();

            // 添加到敌人列表
            enemies.Add(enemy);

            return enemy;
        }

        /// <summary>
        /// 生成多个敌人
        /// </summary>
        /// <param name="type">敌人类型</param>
        /// <param name="waveOverride">波次覆盖数据</param>
        /// <param name="circularSpawn">是否环形生成</param>
        /// <param name="amount">生成数量</param>
        /// <param name="onEnemyDiedCallback">敌人死亡回调</param>
        public virtual void Spawn(EnemyType type, WaveOverride waveOverride, bool circularSpawn = false, int amount = 1, UnityAction<EnemyController> onEnemyDiedCallback = null)
        {
            // 计算相机尺寸
            var cameraHeight = mainCamera.orthographicSize;
            var cameraWidth = cameraHeight * mainCamera.aspect;
            var cameraDiagonal = Mathf.Sqrt(cameraWidth * cameraWidth + cameraHeight * cameraHeight);

            for (int i = 0; i < amount; i++)
            {
                // 检查是否达到敌人上限
                if (enemies.Count >= enemiesCap) return;

                // 从对象池获取敌人
                var enemy = enemyPools[type].GetEntity();

                // 设置敌人数据和波次覆盖
                enemy.SetData(enemyDataDictionary[type]);
                enemy.SetWaveOverride(waveOverride);

                // 尝试找到合适的生成位置
                var triesCount = 0;
                var maxTriesCount = 10;

                var position = Vector3.zero;
                var foundPosition = false;

                while(triesCount < maxTriesCount)
                {
                    triesCount++;

                    // 当生成大量敌人时，增加额外距离以避免物理计算过载
                    var additionalDistance = amount > 100 ? Mathf.Sqrt(enemies.Count) * 0.1f : 0;
                    if (circularSpawn)
                    {
                        // 环形生成
                        position = PlayerController.Player.transform.position + Random.onUnitSphere.SetZ(0).normalized * (cameraDiagonal * 1.05f + Random.value * 0.2f + additionalDistance);
                    } else
                    {
                        // 屏幕外随机位置生成
                        position = CameraManager.GetRandomPointOutsideCamera(0.5f + Random.value * 0.2f + additionalDistance);
                    }
                    
                    // 验证位置是否有效
                    if(StageController.FieldManager.ValidatePosition(position, Vector2.zero))
                    {
                        foundPosition = true;
                        break;
                    }
                }

                // 如果没有找到合适位置，尝试向玩家方向靠近
                if (!foundPosition)
                {
                    for (int j = 1; j < 10; j++)
                    {
                        var middlePosition = Vector3.Lerp(position, PlayerController.Player.transform.position, 1 - j / 10f);

                        if (StageController.FieldManager.ValidatePosition(middlePosition, Vector2.zero))
                        {
                            foundPosition = true;
                            position = middlePosition;
                            break;
                        }
                    }
                }

                // 如果仍然没有找到合适位置，使用边界随机位置
                if (!foundPosition)
                {
                    position = StageController.FieldManager.GetRandomPositionOnBorder();
                }

                // 设置敌人位置
                enemy.transform.position = position;

                // 注册回调
                enemy.onEnemyDied += OnEnemyDied;
                if (onEnemyDiedCallback != null) enemy.onEnemyDied += onEnemyDiedCallback;

                // 激活敌人
                enemy.Play();

                // 添加到敌人列表
                enemies.Add(enemy);
            }
        }

        /// <summary>
        /// 获取随机可见的敌人
        /// </summary>
        /// <returns>随机可见的敌人，如果没有则返回 null</returns>
        public virtual EnemyController GetRandomVisibleEnemy()
        {
            if (enemies.Count == 0) return null;

            // 尝试10次随机查找可见敌人
            for(int i = 0; i < 10; i++)
            {
                var randomIndex = Random.Range(0, enemies.Count);
                var enemy = enemies[randomIndex];
                if (enemy.IsVisible) return enemy;
            }

            // 如果没有找到，遍历所有敌人
            for(int i = 0; i < enemies.Count; i++)
            {
                var enemy = enemies[i];
                if (enemy.IsVisible) return enemy;
            }

            return null;
        }

        /// <summary>
        /// 获取指定半径内的敌人
        /// </summary>
        /// <param name="position">中心位置</param>
        /// <param name="radius">半径</param>
        /// <returns>敌人列表</returns>
        public virtual List<EnemyController> GetEnemiesInRadius(Vector2 position, float radius)
        {
            var result = new List<EnemyController>();
            float radiusSqr = radius * radius;

            for(int i = 0; i < enemies.Count; i++)
            {
                if ((enemies[i].transform.position.XY() - position).sqrMagnitude <= radiusSqr)
                {
                    result.Add(enemies[i]);
                }
            }

            return result;
        }

        /// <summary>
        /// 杀死所有敌人
        /// </summary>
        public virtual void KillEveryEnemy()
        {
            foreach(var enemy in enemies)
            {
                enemy.onEnemyDied -= OnEnemyDied;
                enemy.Kill();
            }

            // 更新敌人死亡计数
            enemiesDiedCounter += enemies.Count;
            stageSave.EnemiesKilled = enemiesDiedCounter;

            // 更新UI显示
            enemiesDiedLabel.SetAmount(enemiesDiedCounter);

            // 清空敌人列表
            enemies.Clear();
        }

        /// <summary>
        /// 对所有敌人造成伤害
        /// </summary>
        /// <param name="damage">伤害值</param>
        public virtual void DealDamageToAllEnemies(float damage)
        {
            var aliveEnemies = new List<EnemyController>();

            foreach(var enemy in enemies)
            {
                if(enemy.CurHp <= damage)
                {
                    // 如果敌人不是 boss
                    if(enemy.Data != null)
                    {
                        enemy.onEnemyDied -= OnEnemyDied;
                        enemy.Kill();

                        // 处理掉落
                        foreach (var dropData in enemy.GetDropData())
                        {
                            if (dropData.chance == 0) continue;
                            if (Random.value * 100 <= dropData.chance && StageController.DropSystem.CheckDropCooldown(dropData.dropType))
                            {
                                StageController.DropSystem.Drop(dropData.dropType, enemy.transform.position.XY() + Random.insideUnitCircle * 0.2f);
                            }
                        }
                    } else
                    {
                        // BossAsset 存活
                        aliveEnemies.Add(enemy);
                    }
                }
                else
                {
                    // 如果敌人不是 boss，造成伤害
                    if (enemy.Data != null)
                    {
                        enemy.TakeDamage(damage);
                    }
                    aliveEnemies.Add(enemy);
                }
            }

            // 更新敌人死亡计数
            enemiesDiedCounter += enemies.Count - aliveEnemies.Count;
            stageSave.EnemiesKilled = enemiesDiedCounter;
            enemiesDiedLabel.SetAmount(enemiesDiedCounter);

            // 更新敌人列表
            enemies.Clear();
            enemies.AddRange(aliveEnemies);
        }

        /// <summary>
        /// 敌人死亡回调
        /// </summary>
        /// <param name="enemy">死亡的敌人</param>
        public virtual void OnEnemyDied(EnemyController enemy)
        {
            // 从列表中移除敌人
            enemies.RemoveSwapBack(enemy);
            enemy.onEnemyDied -= OnEnemyDied;

            // 处理掉落
            foreach(var dropData in enemy.GetDropData())
            {
                if(dropData.chance == 0) continue;
                if(Random.value * 100 <= dropData.chance && StageController.DropSystem.CheckDropCooldown(dropData.dropType))
                {
                    StageController.DropSystem.Drop(dropData.dropType, enemy.transform.position.XY() + Random.insideUnitCircle * 0.2f);
                }
            }

            // 更新敌人死亡计数
            enemiesDiedCounter++;
            stageSave.EnemiesKilled = enemiesDiedCounter;
            enemiesDiedLabel.SetAmount(enemiesDiedCounter);
        }

        /// <summary>
        /// BossAsset 死亡回调
        /// </summary>
        /// <param name="boss">死亡的 boss</param>
        public virtual void OnBossDied(EnemyController boss)
        {
            // 从列表中移除 boss
            enemies.RemoveSwapBack(boss);
            boss.onEnemyDied -= OnBossDied;

            // 处理 boss 掉落
            if (boss.ShouldSpawnChestOnDeath && StageController.AbilityManager.HasAvailableAbilities()) 
                StageController.DropSystem.Drop(DropType.Chest, boss.transform.position.XY() + Random.insideUnitCircle);
            StageController.DropSystem.Drop(DropType.Magnet, boss.transform.position.XY() + Random.insideUnitCircle);
            StageController.DropSystem.Drop(DropType.Food, boss.transform.position.XY() + Random.insideUnitCircle);

            // 更新敌人死亡计数
            enemiesDiedCounter++;
            stageSave.EnemiesKilled = enemiesDiedCounter;
            enemiesDiedLabel.SetAmount(enemiesDiedCounter);
        }

        /// <summary>
        /// 生成 boss
        /// </summary>
        /// <param name="bossType">boss 类型</param>
        /// <param name="spawnPosition">生成位置</param>
        /// <param name="onBossDied">boss 死亡回调</param>
        /// <returns>生成的 boss 实例</returns>
        public virtual EnemyController SpawnBoss(BossType bossType, Vector2 spawnPosition, UnityAction<EnemyController> onBossDied = null)
        {
            var bossData = bossfightDatabase.GetBossfight(bossType);
            var boss = Instantiate(bossData.bossPrefab).GetComponent<EnemyController>();
            boss.transform.position = spawnPosition;
            boss.Play();

            // 注册回调
            boss.onEnemyDied += OnBossDied;
            boss.onEnemyDied += onBossDied;

            // 添加到敌人列表
            enemies.Add(boss);

            return boss;
        }

        /// <summary>
        /// 获取 boss 数据
        /// </summary>
        /// <param name="bossType">boss 类型</param>
        /// <returns>boss 数据</returns>
        public virtual BossfightData GetBossData(BossType bossType)
        {
            return bossfightDatabase.GetBossfight(bossType);
        }
    }
}