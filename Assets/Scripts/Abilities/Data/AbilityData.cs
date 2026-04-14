using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace SurvivorGame.Abilities
{
    /// <summary>
    /// 能力数据抽象类
    /// 所有能力数据都继承自此类
    /// </summary>
    public abstract class AbilityData : ScriptableObject 
    {
        [Tooltip("能力的唯一标识符")]
        [SerializeField] protected AbilityType type;
        /// <summary>
        /// 能力类型
        /// </summary>
        public AbilityType AbilityType => type;

        [Tooltip("应该简短，不超过两个词")]
        [SerializeField] string title;
        /// <summary>
        /// 能力标题
        /// </summary>
        public string Title => title;

        [Tooltip("保持简短但信息丰富")]
        [SerializeField] string description;
        /// <summary>
        /// 能力描述
        /// </summary>
        public string Description => description;

        [Tooltip("将在UI上显示的图像")]
        [SerializeField] Sprite icon;
        /// <summary>
        /// 能力图标
        /// </summary>
        public Sprite Icon => icon;

        [Tooltip("带有能力实现的预制体")]
        [SerializeField] GameObject prefab;
        /// <summary>
        /// 能力预制体
        /// </summary>
        public GameObject Prefab => prefab;

        [SerializeField] protected bool isActiveAbility;
        /// <summary>
        /// 是否为主动能力
        /// </summary>
        public bool IsActiveAbility => isActiveAbility;

        [Tooltip("此能力是否与武器关联。只有当角色装备了关联武器时，才会向玩家显示")]
        [SerializeField] protected bool isWeaponAbility;
        /// <summary>
        /// 是否为武器能力
        /// </summary>
        public bool IsWeaponAbility => isWeaponAbility;

        [Tooltip("此能力仅在没有其他可用能力时显示。不能升级，始终应用其第一级")]
        [SerializeField] protected bool isEndgameAbility;
        /// <summary>
        /// 是否为最终能力
        /// </summary>
        public bool IsEndgameAbility => isEndgameAbility;

        [Tooltip("此能力是否是其他能力的进化。只有满足进化要求时才会向玩家显示")]
        [SerializeField] bool isEvolution;
        /// <summary>
        /// 是否为进化能力
        /// </summary>
        public bool IsEvolution => isEvolution;

        [Tooltip("此能力向玩家显示的要求。如果'isEvolution'字段为false，则忽略此字段")]
        [SerializeField] List<EvolutionRequirement> evolutionRequirements;
        /// <summary>
        /// 进化要求
        /// </summary>
        public List<EvolutionRequirement> EvolutionRequirements => evolutionRequirements;

        /// <summary>
        /// 能力等级数组
        /// </summary>
        public abstract AbilityLevel[] Levels { get; }
        
        /// <summary>
        /// 能力等级数量
        /// </summary>
        public int LevelsCount => Levels.Length;

        /// <summary>
        /// 能力升级事件
        /// </summary>
        public event UnityAction<int> onAbilityUpgraded;

        /// <summary>
        /// 升级能力
        /// </summary>
        /// <param name="level">升级到的等级</param>
        public void Upgrade(int level)
        {
            if(level < LevelsCount)
            {
                onAbilityUpgraded?.Invoke(level);
            }
        }

        /// <summary>
        /// 获取指定等级的能力数据
        /// </summary>
        /// <param name="index">等级索引</param>
        /// <returns>能力等级数据</returns>
        public AbilityLevel GetLevel(int index)
        {
            return Levels[index];
        }
    }


    
}
