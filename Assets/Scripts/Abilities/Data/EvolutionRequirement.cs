using UnityEngine;

namespace SurvivorGame.Abilities
{
    /// <summary>
    /// 进化要求
    /// </summary>
    [System.Serializable]
    public class EvolutionRequirement
    {
        [Tooltip("此能力应处于活动状态以触发进化")]
        [SerializeField] AbilityType abilityType;
        /// <summary>
        /// 能力类型
        /// </summary>
        public AbilityType AbilityType => abilityType;

        [Tooltip("触发进化所需的能力等级")]
        [SerializeField, Min(0)] int requiredAbilityLevel;
        /// <summary>
        /// 所需能力等级
        /// </summary>
        public int RequiredAbilityLevel => requiredAbilityLevel;

        [Tooltip("进化后是否应禁用此能力")]
        [SerializeField] bool shouldRemoveAfterEvolution;
        /// <summary>
        /// 进化后是否移除
        /// </summary>
        public bool ShouldRemoveAfterEvolution => shouldRemoveAfterEvolution;
    }
}