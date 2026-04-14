using ToolKit.Easing;
using System;
using UnityEngine;

namespace SurvivorGame
{
    /// <summary>
    /// 警告圆圈行为类，用于显示敌人攻击范围或其他警告区域
    /// </summary>
    public class WarningCircleBehavior : MonoBehaviour
    {
        /// <summary>
        /// 圆圈精灵渲染器
        /// </summary>
        [SerializeField] SpriteRenderer sprite;

        /// <summary>
        /// 缓动协程
        /// </summary>
        private IEasingCoroutine coroutine;

        /// <summary>
        /// 是否正在跟随目标
        /// </summary>
        private bool isFollowing;
        /// <summary>
        /// 跟随目标
        /// </summary>
        private Transform followTarget;
        /// <summary>
        /// 跟随偏移量
        /// </summary>
        private Vector3 followOffset;
        /// <summary>
        /// 跟随拖拽系数
        /// </summary>
        private float followDrag;

        /// <summary>
        /// 播放警告圆圈动画
        /// </summary>
        /// <param name="size">圆圈大小</param>
        /// <param name="spawnDuration">生成动画持续时间</param>
        /// <param name="stayDuration">停留时间</param>
        /// <param name="onFinished">完成回调</param>
        public void Play(float size, float spawnDuration, float stayDuration, Action onFinished)
        {
            // 停止之前的协程
            coroutine.StopIfExists();

            // 重置大小
            sprite.size = Vector2.zero;
            
            // 播放生成动画
            coroutine = EasingManager.DoFloat(0, size, spawnDuration, SetSize).SetEasing(EasingType.SineOut).SetOnFinish(() => DelayBeforeDisable(stayDuration, onFinished));
        }

        /// <summary>
        /// 跟随目标
        /// </summary>
        /// <param name="target">目标 transform</param>
        /// <param name="offset">偏移量</param>
        /// <param name="drag">拖拽系数</param>
        public void Follow(Transform target, Vector3 offset, float drag)
        {
            isFollowing = true;
            followTarget = target;
            followOffset = offset;
            followDrag = drag;
        }

        /// <summary>
        /// 停止跟随
        /// </summary>
        public void StopFollowing()
        {
            isFollowing = false;
        }

        /// <summary>
        /// 设置圆圈大小
        /// </summary>
        /// <param name="size">大小</param>
        private void SetSize(float size)
        {
            sprite.size = new Vector2(size, size / 2f);
        }

        /// <summary>
        /// 每帧更新（晚于Update）
        /// </summary>
        private void LateUpdate()
        {
            if (isFollowing)
            {
                // 平滑跟随目标
                transform.position = Vector3.Lerp(transform.position, followTarget.position + followOffset, followDrag);
            }
        }

        /// <summary>
        /// 延迟后禁用
        /// </summary>
        /// <param name="duration">延迟时间</param>
        /// <param name="onFinished">完成回调</param>
        private void DelayBeforeDisable(float duration, Action onFinished)
        {
            coroutine = EasingManager.DoAfter(duration, () => {
                onFinished?.Invoke();
                gameObject.SetActive(false);
            });
        }

        /// <summary>
        /// 禁用时清理
        /// </summary>
        private void OnDisable()
        {
            coroutine.StopIfExists();
            isFollowing = false;
        }
    }
}