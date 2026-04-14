using ToolKit.Easing;
using System.Collections.Generic;
using ToolKit.Extensions;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using ToolKit.Attributes;

namespace SurvivorGame
{
    /// <summary>
    /// 敌人行为基类，定义了敌人的基本行为和属性
    /// </summary>
    public class EnemyController : MonoBehaviour
    {
        /// <summary>
        /// 材质覆盖颜色属性IDControll
        /// </summary>
        protected static readonly int _Overlay = Shader.PropertyToID("_Overlay");
        /// <summary>
        /// 溶解效果属性ID
        /// </summary>
        protected static readonly int _Disolve = Shader.PropertyToID("_Disolve");

        /// <summary>
        /// 受伤音效哈希值
        /// </summary>
        private static readonly int HIT_HASH = "Hit".GetHashCode();

        protected string moveParam = "IsMoving";

        /// <summary>
        /// 敌人移动速度
        /// </summary>
        [Header("Settings")]
        [SerializeField] protected float speed;
        /// <summary>
        /// 当前敌人速度
        /// </summary>
        public float CurMoveSpeed { get; protected set; }

        /// <summary>
        /// 敌人伤害系数，与关卡敌人伤害值相乘
        /// </summary>
        [SerializeField] protected float damage = 1f;

        /// <summary>
        /// 敌人生命值系数，与关卡敌人生命值相乘
        /// </summary>
        [Tooltip("The LevelData's 'Enemy CurHp' is multiplied by this value to determine the CurHp of the enemy on each level")]
        [SerializeField] protected float hp;

        /// <summary>
        /// 是否可以被击退
        /// </summary>
        [FormerlySerializedAs("canBekickedBack")]
        [SerializeField] protected bool canBeKickedBack = true;

        /// <summary>
        /// 是否在生成时淡入
        /// </summary>
        [SerializeField] protected bool shouldFadeIn;

        /// <summary>
        /// 刚体组件
        /// </summary>
        [Header("References")]
        [SerializeField] protected Rigidbody2D rb;
        [SerializeField] protected Animator animator;
        /// <summary>
        /// 精灵渲染器
        /// </summary>
        [SerializeField] protected SpriteRenderer spriteRenderer;
        /// <summary>
        /// 溶解效果设置
        /// </summary>
        [SerializeField] protected DissolveSettings dissolveSettings;
        /// <summary>
        /// 阴影精灵
        /// </summary>
        [SerializeField] protected SpriteRenderer shadowSprite;
        /// <summary>
        /// 敌人碰撞器
        /// </summary>
        [SerializeField] protected Collider2D enemyCollider;

        /// <summary>
        /// 敌人中心点
        /// </summary>
        public Vector2 Center => enemyCollider.bounds.center;

        /// <summary>
        /// 受伤时的缩放幅度
        /// </summary>
        [Header("Hit")]
        [SerializeField] protected float hitScaleAmount = 0.2f;
        /// <summary>
        /// 受伤时的闪烁颜色
        /// </summary>
        [SerializeField] protected Color hitColor = Color.white;

        /// <summary>
        /// 敌人数据
        /// </summary>
        [ReadOnly] public EnemyData Data;
        /// <summary>
        /// 波次覆盖数据
        /// </summary>
        public WaveOverride WaveOverride { get; protected set; }

        /// <summary>
        /// 敌人是否可见
        /// </summary>
        public bool IsVisible => spriteRenderer.isVisible;
        /// <summary>
        /// 敌人是否存活
        /// </summary>
        public bool IsAlive => CurHp > 0;
        /// <summary>
        /// 敌人是否无敌
        /// </summary>
        // The enemy does not receive damage when this property is true
        public bool IsInvulnerable { get; protected set; }
        
        /// <summary>
        /// 敌人当前生命值
        /// </summary>
        public float CurHp { get; private set; }
        /// <summary>
        /// 敌人最大生命值
        /// </summary>
        public float MaxHP { get; private set; }

        /// <summary>
        /// 死亡时是否生成宝箱
        /// </summary>
        public bool ShouldSpawnChestOnDeath { get; set; }

        /// <summary>
        /// 击退协程
        /// </summary>
        IEasingCoroutine fallBackCoroutine;

        /// <summary>
        /// 应用的效果字典
        /// </summary>
        private readonly Dictionary<EffectType, List<Effect>> appliedEffects = new();

        /// <summary>
        /// 敌人是否正在移动
        /// </summary>
        protected bool IsMoving { get; set; }
        /// <summary>
        /// 敌人是否正在移动到自定义点
        /// </summary>
        public bool IsMovingToCustomPoint { get; protected set; }
        /// <summary>
        /// 自定义移动目标点
        /// </summary>
        public Vector2 CustomPoint { get; protected set; }

        /// <summary>
        /// 最后一次伤害玩家的时间
        /// </summary>
        public float LastTimeDamagedPlayer { get; set; }

        /// <summary>
        /// 共享材质
        /// </summary>
        private Material sharedMaterial;
        /// <summary>
        /// 特效材质
        /// </summary>
        private Material effectsMaterial;

        /// <summary>
        /// 阴影透明度
        /// </summary>
        private float shadowAlpha;

        /// <summary>
        /// 敌人死亡事件
        /// </summary>
        public event UnityAction<EnemyController> onEnemyDied;
        /// <summary>
        /// 生命值变化事件
        /// </summary>
        public event UnityAction<float, float> onHealthChanged;

        /// <summary>
        /// 最后一次切换方向的时间
        /// </summary>
        private float lastTimeSwitchedDirection = 0;

        /// <summary>
        /// 伤害闪烁协程
        /// </summary>
        IEasingCoroutine damageCoroutine;
        /// <summary>
        /// 缩放协程
        /// </summary>
        protected IEasingCoroutine scaleCoroutine;
        /// <summary>
        /// 淡入协程
        /// </summary>
        IEasingCoroutine fadeInCoroutine;

        /// <summary>
        /// 伤害文本值
        /// </summary>
        private float damageTextValue;
        /// <summary>
        /// 最后一次显示伤害文本的时间
        /// </summary>
        private float lastTimeDamageText;

        /// <summary>
        /// 最后一次播放受伤音效的帧
        /// </summary>
        private static int lastFrameHitSound;
        /// <summary>
        /// 最后一次播放受伤音效的时间
        /// </summary>
        private float lastTimeHitSound;

        /// <summary>
        /// 初始化组件
        /// </summary>
        protected virtual void Awake()
        {
            if (spriteRenderer == null)
            {
                spriteRenderer = GetComponent<SpriteRenderer>();
            }
            rb = GetComponent<Rigidbody2D>();
            enemyCollider = GetComponent<Collider2D>();
            if (animator == null)
            {
                animator = GetComponent<Animator>();
            }

            if (shadowSprite == null)
            {
                shadowSprite = this.transform.GetComponentFromFistChild<SpriteRenderer>();
            }
            sharedMaterial = spriteRenderer.sharedMaterial;
            effectsMaterial = Instantiate(sharedMaterial);

            shadowAlpha = shadowSprite.color.a;
        }

        /// <summary>
        /// 设置敌人数据
        /// </summary>
        /// <param name="data">敌人数据</param>
        public void SetData(EnemyData data)
        {
            Data = data;
        }

        /// <summary>
        /// 设置波次覆盖数据
        /// </summary>
        /// <param name="waveOverride">波次覆盖数据</param>
        public void SetWaveOverride(WaveOverride waveOverride)
        {
            WaveOverride = waveOverride;
        }

        /// <summary>
        /// 激活敌人
        /// </summary>
        public virtual void Play()
        {
            // 计算最大生命值和速度
            MaxHP = StageController.Stage.EnemyHP * hp;
            CurMoveSpeed = speed;
            if (WaveOverride != null)
            {
                MaxHP = WaveOverride.ApplyHPOverride(MaxHP);
                CurMoveSpeed = WaveOverride.ApplySpeedOverride(CurMoveSpeed);
            }

            if (this.animator.HasParameterOfType(moveParam, AnimatorControllerParameterType.Bool))
            {
                this.animator.SetBool(moveParam, true);
            }


            // 初始化生命值和移动状态
            CurHp = MaxHP;
            IsMoving = true;

            // 恢复阴影透明度
            shadowSprite.SetAlpha(shadowAlpha);

            // 启用碰撞器
            enemyCollider.enabled = true;
            
            // 淡入效果
            if (shouldFadeIn)
            {
                spriteRenderer.SetAlpha(0);
                fadeInCoroutine = spriteRenderer.DoAlpha(1, 0.2f);
            }
        }

        /// <summary>
        /// 每帧更新
        /// </summary>
        protected virtual void Update()
        {
            if(!IsAlive || !IsMoving || PlayerController.Player == null) return;

            // 确定移动目标
            Vector3 target = IsMovingToCustomPoint ? CustomPoint : PlayerController.Player.transform.position;

            // 计算移动方向
            Vector3 direction = (target - transform.position).normalized;

            // 计算实际移动速度（考虑效果影响）
            float speed = CurMoveSpeed;
            
            if (appliedEffects.TryGetValue(EffectType.Speed, out var speedEffects))
            {
                for(int i = 0; i < speedEffects.Count; i++)
                {
                    Effect effect = speedEffects[i];
                    speed *= effect.Modifier;
                }
            }

            // 移动敌人
            transform.position += direction * Time.deltaTime * speed;

            // 敌人朝向移动方向
            if (!scaleCoroutine.ExistsAndActive())
            {
                var scale = transform.localScale;

                if (direction.x > 0 && scale.x < 0 || direction.x < 0 && scale.x > 0)
                {
                    // 防止每帧翻转导致闪烁
                    if(Time.unscaledTime - lastTimeSwitchedDirection > 0.1f)
                    {
                        scale.x *= -1;
                        transform.localScale = scale;

                        lastTimeSwitchedDirection = Time.unscaledTime;
                    }
                }
            }
        }

        /// <summary>
        /// 碰撞检测
        /// </summary>
        /// <param name="other">碰撞对象</param>
        private void OnTriggerEnter2D(Collider2D other)
        {
            BulletBase projectile = other.GetComponent<BulletBase>();

            if(projectile != null)
            {
                // 受到伤害
                TakeDamage(PlayerController.Player.Damage * projectile.DamageMultiplier);

                if(CurHp > 0)
                {
                    // 击退效果
                    if (projectile.KickBack && canBeKickedBack)
                    {
                        KickBack(PlayerController.CenterPosition);
                    }

                    // 应用效果
                    if(projectile.Effects != null && projectile.Effects.Count > 0)
                    {
                        AddEffects(projectile.Effects);
                    }
                }
            }
        }

        /// <summary>
        /// 获取敌人伤害值
        /// </summary>
        /// <returns>伤害值</returns>
        public float GetDamage()
        {
            var damage = this.damage;
            if(WaveOverride != null) damage = WaveOverride.ApplyDamageOverride(damage);

            var baseDamage = StageController.Stage.EnemyDamage * damage;
            
            // 应用伤害效果
            if (!appliedEffects.TryGetValue(EffectType.Damage, out var damageEffects))
            {
                return baseDamage;
            }
            
            foreach (var effect in damageEffects)
            {
                baseDamage *= effect.Modifier;
            }

            return baseDamage;
        }

        /// <summary>
        /// 获取敌人掉落数据
        /// </summary>
        /// <returns>掉落数据列表</returns>
        public List<EnemyDropData> GetDropData()
        {
            if (WaveOverride != null) return WaveOverride.ApplyDropOverride(Data.enemyDropList);
            return Data.enemyDropList;
        }

        /// <summary>
        /// 处理敌人受伤
        /// </summary>
        /// <param name="damage">伤害值</param>
        public void TakeDamage(float damage)
        {
            if (!IsAlive) return;
            if (IsInvulnerable) return;

            // 减少生命值
            CurHp -= damage;

            // 触发生命值变化事件
            onHealthChanged?.Invoke(CurHp, MaxHP);

            // 显示伤害文本
            damageTextValue += damage;
            if (Time.unscaledTime - lastTimeDamageText > 0.2f && damageTextValue >= 1)
            {
                var damageText = Mathf.RoundToInt(damageTextValue).ToString();
                StageController.WorldSpaceTextPanel.SpawnText(transform.position + new Vector3(Random.Range(-0.1f, 0.1f), Random.value * 0.1f), damageText);

                damageTextValue = 0;
                lastTimeDamageText = Time.unscaledTime;
            } 
            else
            {
                damageTextValue += damage;
            }

            // 播放受伤音效
            if(Time.frameCount != lastFrameHitSound && Time.unscaledTime - lastTimeHitSound > 0.2f)
            {
                GameController.AudioManager.PlaySound(HIT_HASH);

                lastFrameHitSound = Time.frameCount;
                lastTimeHitSound = Time.unscaledTime;
            }   

            // 检查是否死亡
            if (CurHp <= 0)
            {
                Die(true);
            }
            else
            {
                // 受伤闪烁效果
                if (!damageCoroutine.ExistsAndActive())
                {
                    FlashHit(true);
                }

                // 受伤缩放效果
                if (!scaleCoroutine.ExistsAndActive())
                {
                    var x = transform.localScale.x;

                    scaleCoroutine = transform.DoLocalScale(new Vector3(x * (1 - hitScaleAmount), (1 + hitScaleAmount), 1), 0.07f).SetEasing(EasingType.SineOut).SetOnFinish(() =>
                    {
                        scaleCoroutine = transform.DoLocalScale(new Vector3(x, 1, 1), 0.07f).SetEasing(EasingType.SineInOut);
                    });
                }
            }
        }

        /// <summary>
        /// 受伤闪烁效果
        /// </summary>
        /// <param name="resetMaterial">是否重置材质</param>
        /// <param name="onFinish">完成回调</param>
        private void FlashHit(bool resetMaterial, UnityAction onFinish = null)
        {
            spriteRenderer.material = effectsMaterial;

            var transparentColor = hitColor;
            transparentColor.a = 0;

            // 更改材质属性会创建新的材质实例
            // 我们在游戏开始时缓存材质，并在使用完毕后将其分配回去
            // 这样可以恢复批处理优化
            effectsMaterial.SetColor(_Overlay, transparentColor);

            damageCoroutine = effectsMaterial.DoColor(_Overlay, hitColor, 0.05f).SetOnFinish(() =>
            {
                damageCoroutine = effectsMaterial.DoColor(_Overlay, transparentColor, 0.05f).SetOnFinish(() =>
                {
                    if(resetMaterial) spriteRenderer.material = sharedMaterial;
                    onFinish?.Invoke();
                });
            });
        }

        /// <summary>
        /// 杀死敌人
        /// </summary>
        public void Kill()
        {
            CurHp = 0;
            Die(false);
        }

        /// <summary>
        /// 处理敌人死亡
        /// </summary>
        /// <param name="flash">是否显示闪烁效果</param>
        protected virtual void Die(bool flash)
        {
            // 禁用碰撞器
            enemyCollider.enabled = false;

            // 停止协程
            damageCoroutine.StopIfExists();

            // 触发死亡事件
            onEnemyDied?.Invoke(this);
            fallBackCoroutine.StopIfExists();
            rb.simulated = true;

            fadeInCoroutine.StopIfExists();

            // 更改材质属性会创建新的材质实例
            // 我们在游戏开始时缓存材质，并在使用完毕后将其分配回去
            // 这样可以恢复批处理优化

            spriteRenderer.material = effectsMaterial;

            // 闪烁效果
            if (flash)
            {
                FlashHit(false, () => {
                    effectsMaterial.SetColor(_Overlay, Color.clear);
                    effectsMaterial.DoColor(_Overlay, dissolveSettings.DissolveColor, dissolveSettings.Duration - 0.1f);
                });
            } else
            {
                effectsMaterial.SetColor(_Overlay, Color.clear);
                effectsMaterial.DoColor(_Overlay, dissolveSettings.DissolveColor, dissolveSettings.Duration);
            }

            // 溶解效果
            effectsMaterial.SetFloat(_Disolve, 0);
            effectsMaterial.DoFloat(_Disolve, 1, dissolveSettings.Duration + 0.02f).SetEasingCurve(dissolveSettings.DissolveCurve).SetOnFinish(() =>
            {
                effectsMaterial.SetColor(_Overlay, Color.clear);
                effectsMaterial.SetFloat(_Disolve, 0);

                // 禁用游戏对象
                gameObject.SetActive(false);
                spriteRenderer.material = sharedMaterial;
            });

            // 阴影淡出
            shadowSprite.DoAlpha(0, dissolveSettings.Duration);

            // 清除应用的效果
            appliedEffects.Clear();

            // 清除波次覆盖数据
            WaveOverride = null;
        }

        /// <summary>
        /// 击退敌人
        /// </summary>
        /// <param name="position">击退源位置</param>
        public void KickBack(Vector3 position)
        {
            var direction = (transform.position - position).normalized;
            rb.simulated = false;
            fallBackCoroutine.StopIfExists();
            fallBackCoroutine = transform.DoPosition(transform.position + direction * 0.6f, 0.15f).SetEasing(EasingType.ExpoOut).SetOnFinish(() => rb.simulated = true);
        }

        /// <summary>
        /// 添加多个效果
        /// </summary>
        /// <param name="effects">效果列表</param>
        public void AddEffects(List<Effect> effects)
        {
            for(int i = 0; i < effects.Count; i++)
            {
                AddEffect(effects[i]);
            }
        }

        /// <summary>
        /// 添加单个效果
        /// </summary>
        /// <param name="effect">效果</param>
        public void AddEffect(Effect effect)
        {
            if (!appliedEffects.ContainsKey(effect.EffectType))
            {
                appliedEffects.Add(effect.EffectType, new List<Effect>());
            }

            List<Effect> effects = appliedEffects[effect.EffectType];

            if (!effects.Contains(effect))
            {
                effects.Add(effect);
            }
        }

        /// <summary>
        /// 移除效果
        /// </summary>
        /// <param name="effect">要移除的效果</param>
        public void RemoveEffect(Effect effect)
        {
            if (!appliedEffects.ContainsKey(effect.EffectType)) return;

            List<Effect> effects = appliedEffects[effect.EffectType];

            if (effects.Contains(effect))
            {
                effects.Remove(effect);
            }
        }
    }
}