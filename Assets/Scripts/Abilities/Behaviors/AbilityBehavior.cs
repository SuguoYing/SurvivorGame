using UnityEngine;

namespace SurvivorGame.Abilities
{
    /// <summary>
    /// 能力行为基类
    /// 所有能力行为都继承自此类
    /// </summary>
    /// <typeparam name="T">泛型能力数据类型</typeparam>
    /// <typeparam name="K">能力等级类型</typeparam>
    public abstract class AbilityBehavior<T, K> : MonoBehaviour, IAbilityBehavior where T: GenericAbilityData<K> where K : AbilityLevel
    {
        /// <summary>
        /// 能力数据
        /// </summary>
        public T Data { get; private set; }
        
        /// <summary>
        /// 能力数据（接口实现）
        /// </summary>
        public AbilityData AbilityData => Data;
        
        /// <summary>
        /// 能力类型
        /// </summary>
        public AbilityType AbilityType => Data.AbilityType;

        /// <summary>
        /// 当前能力等级
        /// </summary>
        public K AbilityLevel { get; private set; }
        
        /// <summary>
        /// 等级ID
        /// </summary>
        public int LevelId { get; private set; }

        /// <summary>
        /// 初始化能力
        /// </summary>
        /// <param name="data">能力数据</param>
        /// <param name="levelId">等级ID</param>
        public virtual void Init(AbilityData data, int levelId)
        {
            SetData(data as T);
            SetAbilityLevel(levelId);

            Data.onAbilityUpgraded += OnAbilityUpgraded;
        }

        /// <summary>
        /// 设置能力数据
        /// </summary>
        /// <param name="data">能力数据</param>
        protected virtual void SetData(T data)
        {
            Data = data;
        }

        /// <summary>
        /// 设置能力等级
        /// </summary>
        /// <param name="levelId">等级ID</param>
        protected virtual void SetAbilityLevel(int levelId)
        {
            LevelId = levelId;
            AbilityLevel = Data.GetLevel(levelId);
        }

        /// <summary>
        /// 能力升级时的回调
        /// </summary>
        /// <param name="levelId">新的等级ID</param>
        protected virtual void OnAbilityUpgraded(int levelId)
        {
            SetAbilityLevel(levelId);
        }

        /// <summary>
        /// 销毁时的清理
        /// </summary>
        private void OnDestroy()
        {
            Data.onAbilityUpgraded -= OnAbilityUpgraded;
        }

        /// <summary>
        /// 清理能力
        /// </summary>
        public virtual void Clear()
        {
            Destroy(gameObject);
        }
    }
}
