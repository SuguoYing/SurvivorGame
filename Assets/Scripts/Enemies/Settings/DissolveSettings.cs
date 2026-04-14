using UnityEngine;

namespace SurvivorGame
{
    /// <summary>
    /// 敌人溶解效果设置
    /// </summary>
    [CreateAssetMenu(fileName = "Enemy Dissolve Settings", menuName = "SO/Enemy/Dissolve Settings")]
    public class DissolveSettings : ScriptableObject
    {
        /// <summary>
        /// 溶解效果持续时间
        /// </summary>
        [SerializeField] private float duration = 0.5f;
        /// <summary>
        /// 获取溶解效果持续时间
        /// </summary>
        public float Duration => duration;

        /// <summary>
        /// 溶解效果颜色
        /// </summary>
        [SerializeField] private Color dissolveColor = Color.black;
        /// <summary>
        /// 获取溶解效果颜色
        /// </summary>
        public Color DissolveColor => dissolveColor;

        /// <summary>
        /// 溶解效果曲线
        /// </summary>
        [SerializeField] private AnimationCurve dissolveCurve;
        /// <summary>
        /// 获取溶解效果曲线
        /// </summary>
        public AnimationCurve DissolveCurve => dissolveCurve;
    }
}