namespace SurvivorGame.Abilities
{
    /// <summary>
    /// 能力行为接口
    /// 所有能力行为类都必须实现此接口
    /// </summary>
    public interface IAbilityBehavior
    {
        /// <summary>
        /// 能力类型
        /// </summary>
        AbilityType AbilityType { get; }
        
        /// <summary>
        /// 能力数据
        /// </summary>
        AbilityData AbilityData { get; }
        
        /// <summary>
        /// 初始化能力
        /// </summary>
        /// <param name="data">能力数据</param>
        /// <param name="stageId">阶段ID</param>
        void Init(AbilityData data, int stageId);
        
        /// <summary>
        /// 清理能力
        /// </summary>
        void Clear();
    }
}
