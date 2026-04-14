using UnityEngine;
using UnityEngine.Events;

namespace SurvivorGame
{
    /// <summary>
    /// 敌人子弹行为类
    /// </summary>
    public class SimpleEnemyProjectileBehavior : MonoBehaviour
    {
        /// <summary>
        /// 子弹速度
        /// </summary>
        [SerializeField] float speed;
        /// <summary>
        /// 子弹生命周期
        /// </summary>
        [Tooltip("After this amount of time the projectile will get disabled")]
        [SerializeField] float lifetime;
        /// <summary>
        /// 命中后是否隐藏子弹
        /// </summary>
        [Tooltip("Should the projectile pass through the player or hit him and get disabled")]
        [SerializeField] bool hideOnHit = true;

        [Space]
        /// <summary>
        /// 轨迹渲染器（用于清除轨迹）
        /// </summary>
        [Tooltip("Reference for clearing the trail on Disable. Can be null")]
        [SerializeField] TrailRenderer trail;

        /// <summary>
        /// 子弹飞行方向
        /// </summary>
        private Vector3 direction;
        /// <summary>
        /// 子弹结束时间
        /// </summary>
        private float endTime;

        /// <summary>
        /// 子弹是否激活
        /// </summary>
        public bool IsActive { get; protected set; }
        /// <summary>
        /// 子弹生命周期
        /// </summary>
        public float LifeTime { get; set; }
        /// <summary>
        /// 子弹伤害
        /// </summary>
        public float Damage { get; set; }
        /// <summary>
        /// 子弹速度
        /// </summary>
        public float Speed { get; set; }

        /// <summary>
        /// 子弹结束事件
        /// </summary>
        public event UnityAction<SimpleEnemyProjectileBehavior> onFinished;

        /// <summary>
        /// 初始化组件
        /// </summary>
        private void Awake()
        {
            LifeTime = lifetime;
            Speed = speed;
        }

        /// <summary>
        /// 初始化子弹
        /// </summary>
        /// <param name="position">初始位置</param>
        /// <param name="direction">飞行方向</param>
        public virtual void Init(Vector2 position, Vector2 direction)
        {
            transform.position = position;
            this.direction = direction;

            endTime = Time.time + LifeTime;

            IsActive = true;
        }

        /// <summary>
        /// 每帧更新
        /// </summary>
        protected virtual void Update()
        {
            if (!IsActive) return;

            // 检查是否达到生命周期
            if(Time.time > endTime)
            {
                Disable();
                return;
            }

            // 移动子弹
            if(Speed > 0)
            {
                transform.position += direction * Time.deltaTime * Speed;
            }
        }

        /// <summary>
        /// 碰撞检测
        /// </summary>
        /// <param name="collision">碰撞对象</param>
        protected virtual void OnTriggerEnter2D(Collider2D collision)
        {
            if (hideOnHit)
            {
                SuccessfulHit();
            }
        }

        /// <summary>
        /// 成功命中
        /// </summary>
        protected virtual void SuccessfulHit()
        {
            Disable();
        }

        /// <summary>
        /// 禁用子弹
        /// </summary>
        public virtual void Disable()
        {
            // 重置属性
            Speed = speed;
            LifeTime = lifetime;

            // 清除轨迹
            if(trail != null) trail.Clear();
            
            // 禁用游戏对象
            gameObject.SetActive(false);
            
            // 触发结束事件
            onFinished?.Invoke(this);
        }
    }
}