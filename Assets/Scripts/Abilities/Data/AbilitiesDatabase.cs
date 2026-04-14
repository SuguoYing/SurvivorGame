using System.Collections.Generic;
using UnityEngine;

namespace SurvivorGame.Abilities
{
    /// <summary>
    /// 能力数据库
    /// 管理游戏中所有可用的能力
    /// </summary>
    [CreateAssetMenu(fileName = "Abilities Database", menuName = "SO/Abilities/Database")]
    public class AbilitiesDatabase : ScriptableObject
    {
        [SerializeField] int activeAbilitiesCapacity = 5;
        [SerializeField] int passiveAbilitiesCapacity = 5;

        /// <summary>
        /// 主动能力容量
        /// </summary>
        public int ActiveAbilitiesCapacity => activeAbilitiesCapacity;
        
        /// <summary>
        /// 被动能力容量
        /// </summary>
        public int PassiveAbilitiesCapacity => passiveAbilitiesCapacity;

        [Header("能力权重乘数")]
        [SerializeField] float firstLevelsActiveAbilityWeightMultiplier = 1.2f;
        [SerializeField] float aquiredAbilityWeightMultiplier = 1.2f;
        [SerializeField] float lessAbilitiesOfTypeWeightMultiplier = 1.2f;
        [SerializeField] float evolutionAbilityWeightMultiplier = 10f;
        [SerializeField] float requiredForEvolutionWeightMultiplier = 1.2f;

        /// <summary>
        /// 前几级主动能力的权重乘数
        /// </summary>
        public float FirstLevelsActiveAbilityWeightMultiplier => firstLevelsActiveAbilityWeightMultiplier;
        
        /// <summary>
        /// 已获取能力的权重乘数
        /// </summary>
        public float AquiredAbilityWeightMultiplier => aquiredAbilityWeightMultiplier;
        
        /// <summary>
        /// 同类型能力较少时的权重乘数
        /// </summary>
        public float LessAbilitiesOfTypeWeightMultiplier => lessAbilitiesOfTypeWeightMultiplier;
        
        /// <summary>
        /// 进化能力的权重乘数
        /// </summary>
        public float EvolutionAbilityWeightMultiplier => evolutionAbilityWeightMultiplier;
        
        /// <summary>
        /// 进化所需能力的权重乘数
        /// </summary>
        public float RequiredForEvolutionWeightMultiplier => requiredForEvolutionWeightMultiplier;


        [SerializeField] List<AbilityData> abilities;

        /// <summary>
        /// 能力数量
        /// </summary>
        public int AbilitiesCount => abilities.Count;

        /// <summary>
        /// 根据索引获取能力
        /// </summary>
        /// <param name="index">能力索引</param>
        /// <returns>能力数据</returns>
        public AbilityData GetAbility(int index)
        {
            return abilities[index];
        }

        /// <summary>
        /// 根据类型获取能力
        /// </summary>
        /// <param name="type">能力类型</param>
        /// <returns>能力数据</returns>
        public AbilityData GetAbility(AbilityType type)
        {
            for(int i = 0; i < abilities.Count; i++)
            {
                AbilityData ability = abilities[i];

                if(ability.AbilityType == type) return ability;
            }

            return null;
        }
    }
}
