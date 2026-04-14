using ToolKit.Pool;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SurvivorGame
{
    /// <summary>
    /// 远程敌人行为类，继承自EnemyBehavior
    /// </summary>
    public class RangedEnemyController : EnemyController
    {
        /// <summary>
        /// 远程攻击动画触发器哈希值
        /// </summary>
        private static readonly int RANGED_ATTACK_TRIGGER = Animator.StringToHash("Ranged Attack");

        /// <summary>
        /// 动画控制器
        /// </summary>
        [Header("远程敌人数据")]
        /// <summary>
        /// 攻击类型
        /// </summary>
        [SerializeField] AttackType attackType = AttackType.AtPlayer;

        /// <summary>
        /// 每次攻击的最小子弹数量
        /// </summary>
        [Header("伤害数据")]
        [SerializeField, Min(1)] int minProjectilesPerAttack = 1;
        /// <summary>
        /// 每次攻击的最大子弹数量
        /// </summary>
        [SerializeField, Min(1)] int maxProjectilesPerAttack = 1;
        /// <summary>
        /// 子弹之间的时间间隔
        /// </summary>
        [SerializeField] float timeBetweenProjectiles = 0f;
        /// <summary>
        /// 子弹伤害
        /// </summary>
        [SerializeField] float projectileDamage = 1f;
        /// <summary>
        /// 子弹散布角度
        /// </summary>
        [SerializeField, Range(0, 90f)] float projectileSpread = 0f;

        [Header("子弹数据")]
        /// <summary>
        /// 是否覆盖子弹速度
        /// </summary>
        [SerializeField] bool overrideProjectileSpeed = false;
        /// <summary>
        /// 子弹速度
        /// </summary>
        [SerializeField, Min(0.01f)] float projectileSpeed = 1f;
        /// <summary>
        /// 是否覆盖子弹生命周期
        /// </summary>
        [SerializeField] bool overrideProjectileLifetime = false;
        /// <summary>
        /// 子弹生命周期
        /// </summary>
        [SerializeField, Min(0.01f)] float projectileLifetime = 1f;

        [Header("子弹预制件")]
        /// <summary>
        /// 子弹预制体
        /// </summary>
        [SerializeField] GameObject projectilePrefab;

        [Header("射击行为")]
        /// <summary>
        /// 远程攻击冷却时间
        /// </summary>
        [SerializeField, Min(0)] float rangedAttackCooldown = 3;
        /// <summary>
        /// 是否使用攻击动画
        /// </summary>
        [SerializeField] bool useAttackAnimation = false;
        /// <summary>
        /// 攻击玩家的最小距离
        /// </summary>
        [SerializeField, Min(0)] float minDistanceToPlayerForAttacking = 5f;
        /// <summary>
        /// 攻击玩家的最小距离平方（用于优化距离计算）
        /// </summary>
        private float minDistanceToPlayerForAttackingSqr;

        [Header("动画配置")]
        /// <summary>
        /// 攻击动画期间是否改变速度
        /// </summary>
        [SerializeField] bool changeSpeedDuringAttackAnimation = false;
        /// <summary>
        /// 攻击动画期间的速度
        /// </summary>
        [SerializeField, Min(0)] float speedDuringAttackAnimation = 1f;

        /// <summary>
        /// 子弹对象池字典
        /// </summary>
        private static Dictionary<GameObject, PoolComponent<SimpleEnemyProjectileBehavior>> projectilePools = new Dictionary<GameObject, PoolComponent<SimpleEnemyProjectileBehavior>>();

        /// <summary>
        /// 最后一次攻击的时间
        /// </summary>
        private float lastTimeAttacked = 0;

        /// <summary>
        /// 初始化组件
        /// </summary>
        protected override void Awake()
        {
            base.Awake();

            // 初始化子弹对象池
            if (!projectilePools.ContainsKey(projectilePrefab))
            {
                var pool = new PoolComponent<SimpleEnemyProjectileBehavior>(projectilePrefab, maxProjectilesPerAttack * 2);
                projectilePools.Add(projectilePrefab, pool);
            }

            // 计算最小攻击距离的平方
            minDistanceToPlayerForAttackingSqr = minDistanceToPlayerForAttacking * 2;
        }

        /// <summary>
        /// 激活敌人
        /// </summary>
        public override void Play()
        {
            base.Play();

            // 初始化最后一次攻击时间
            lastTimeAttacked = Time.time;
        }

        /// <summary>
        /// 每帧更新
        /// </summary>
        protected override void Update()
        {
            base.Update();

            // 计算到玩家的距离
            var distanceToPlayer = (Center - PlayerController.CenterPosition).sqrMagnitude;

            // 检查是否可以攻击
            if(distanceToPlayer < minDistanceToPlayerForAttackingSqr && lastTimeAttacked + rangedAttackCooldown < Time.time)
            {
                if (useAttackAnimation)
                {
                    // 触发攻击动画
                    animator.SetTrigger(RANGED_ATTACK_TRIGGER);
                    if (changeSpeedDuringAttackAnimation)
                    {
                        CurMoveSpeed = speedDuringAttackAnimation;
                    }
                } else
                {
                    // 直接攻击
                    Attack();
                }

                // 更新最后一次攻击时间
                lastTimeAttacked = Time.time;
            }
        }

        /// <summary>
        /// 执行攻击
        /// </summary>
        public virtual void Attack()
        {
            if (!IsAlive) return;

            // 随机确定子弹数量
            var projectilesCount = Random.Range(minProjectilesPerAttack, maxProjectilesPerAttack + 1);

            // 根据攻击类型执行不同的攻击
            if(attackType == AttackType.Circular)
            {
                StartCoroutine(CircularAttack(projectilesCount));
            } else
            {
                StartCoroutine(AtPlayerAttack(projectilesCount));
            }
        }

        /// <summary>
        /// 环形攻击
        /// </summary>
        /// <param name="projectilesCount">子弹数量</param>
        protected virtual IEnumerator CircularAttack(int projectilesCount)
        {
            var wait = new WaitForSeconds(timeBetweenProjectiles);

            // 计算到玩家的方向
            var enemyToPlayerDirection = (PlayerController.CenterPosition - Center).normalized;
            
            // 计算每个子弹的角度间隔
            var step = 360f / projectilesCount;

            for (int i = 0; i < projectilesCount; i++)
            {
                // 计算子弹方向
                var projectileDirection = Quaternion.Euler(0, 0, i * step + Random.Range(-projectileSpread, projectileSpread)) * enemyToPlayerDirection;

                // 发射子弹
                LaunchProjectile(projectileDirection);

                // 等待间隔
                if (timeBetweenProjectiles > 0) yield return wait;
            }
        }

        /// <summary>
        /// 向玩家方向攻击
        /// </summary>
        /// <param name="projectilesCount">子弹数量</param>
        protected virtual IEnumerator AtPlayerAttack(int projectilesCount)
        {
            var wait = new WaitForSeconds(timeBetweenProjectiles);

            // 计算到玩家的方向
            var enemyToPlayerDirection = (PlayerController.CenterPosition - Center).normalized;

            for (int i = 0; i < projectilesCount; i++)
            {
                // 计算子弹方向（添加散布）
                var projectileDirection = Quaternion.Euler(0, 0, Random.Range(-projectileSpread, projectileSpread)) * enemyToPlayerDirection;

                // 发射子弹
                LaunchProjectile(projectileDirection);

                // 等待间隔
                if (timeBetweenProjectiles > 0) yield return wait;
            }
        }

        /// <summary>
        /// 发射子弹
        /// </summary>
        /// <param name="direction">子弹方向</param>
        protected virtual void LaunchProjectile(Vector2 direction)
        {
            // 从对象池获取子弹
            var projectile = projectilePools[projectilePrefab].GetEntity();

            // 设置子弹属性
            if (overrideProjectileLifetime) projectile.LifeTime = projectileLifetime;
            if (overrideProjectileSpeed) projectile.Speed = projectileSpeed;

            projectile.Damage = projectileDamage;
            projectile.Init(Center, direction);
        }

        /// <summary>
        /// 攻击动画结束回调
        /// </summary>
        public void OnAttackAnimationEnded()
        {
            if (changeSpeedDuringAttackAnimation)
            {
                // 恢复原始速度
                CurMoveSpeed = speed;
            }
        }

        /// <summary>
        /// 攻击类型枚举
        /// </summary>
        public enum AttackType
        {
            AtPlayer = 0,  // 向玩家方向攻击
            Circular = 1,  // 环形攻击
        }

        /// <summary>
        /// 销毁时清理资源
        /// </summary>
        protected virtual void OnDestroy()
        {
            // 清理子弹对象池
            if (projectilePools.ContainsKey(projectilePrefab))
            {
                projectilePools[projectilePrefab].Destroy();
                projectilePools.Remove(projectilePrefab);
            }
        }
    }
}