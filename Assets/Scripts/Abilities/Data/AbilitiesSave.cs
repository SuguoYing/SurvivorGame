using System.Collections.Generic;
using System.Linq;
using ToolKit.Save;
using UnityEngine;

namespace SurvivorGame.Abilities
{
    /// <summary>
    /// 能力存档类
    /// 实现ISave接口，用于保存和加载能力数据
    /// </summary>
    [System.Serializable]
    public class AbilitiesSave : ISave
    {
        [SerializeField] AbilitySave[] savedAbilities;

        private Dictionary<AbilityType, int> abilitiesLevels;

        /// <summary>
        /// 初始化存档数据
        /// </summary>
        public void Init()
        {
            abilitiesLevels = new Dictionary<AbilityType, int>();

            if(savedAbilities == null) savedAbilities = new AbilitySave[0];

            for(int i = 0; i < savedAbilities.Length; i++)
            {
                var save = savedAbilities[i];

                if (abilitiesLevels.ContainsKey(save.AbilityType))
                {
                    var savedLevel = abilitiesLevels[save.AbilityType];

                    if(save.Level > savedLevel)
                    {
                        abilitiesLevels[save.AbilityType] = save.Level;
                    }
                } else
                {
                    abilitiesLevels.Add(save.AbilityType, save.Level);
                }
            }
        }

        /// <summary>
        /// 获取已保存的能力列表
        /// </summary>
        /// <returns>能力类型列表</returns>
        public List<AbilityType> GetSavedAbilities()
        {
            return abilitiesLevels.Keys.ToList();
        }

        /// <summary>
        /// 获取能力等级
        /// </summary>
        /// <param name="ability">能力类型</param>
        /// <returns>能力等级，未找到返回-1</returns>
        public int GetAbilityLevel(AbilityType ability)
        {
            if (abilitiesLevels.ContainsKey(ability))
            {
                return abilitiesLevels[ability];
            } else
            {
                return -1;
            }
        }

        /// <summary>
        /// 设置能力等级
        /// </summary>
        /// <param name="ability">能力类型</param>
        /// <param name="level">能力等级</param>
        public void SetAbilityLevel(AbilityType ability, int level)
        {
            if (abilitiesLevels.ContainsKey(ability))
            {
                abilitiesLevels[ability] = level;
            } else
            {
                abilitiesLevels.Add(ability, level);
            }
        }

        /// <summary>
        /// 移除能力
        /// </summary>
        /// <param name="ability">能力类型</param>
        public void RemoveAbility(AbilityType ability)
        {
            if (abilitiesLevels.ContainsKey(ability))
            {
                abilitiesLevels.Remove(ability);
            }
        }

        /// <summary>
        /// 刷新存档数据
        /// 将内存中的数据写入序列化字段
        /// </summary>
        public void Flush()
        {
            savedAbilities = new AbilitySave[abilitiesLevels.Count];

            int i = 0;

            foreach(var ability in abilitiesLevels.Keys)
            {
                var abilitySave = new AbilitySave(ability, abilitiesLevels[ability]);
                savedAbilities[i++] = abilitySave;
            }
        }

        /// <summary>
        /// 清理存档数据
        /// </summary>
        public void Clear()
        {
            abilitiesLevels.Clear();
        }

        /// <summary>
        /// 能力存档内部类
        /// </summary>
        [System.Serializable]
        private class AbilitySave
        {
            [SerializeField] AbilityType abilityType;
            [SerializeField] int level;

            /// <summary>
            /// 能力类型
            /// </summary>
            public AbilityType AbilityType => abilityType; 
            
            /// <summary>
            /// 能力等级
            /// </summary>
            public int Level => level;

            /// <summary>
            /// 构造函数
            /// </summary>
            /// <param name="abilityType">能力类型</param>
            /// <param name="level">能力等级</param>
            public AbilitySave(AbilityType abilityType, int level)
            {
                this.abilityType = abilityType;
                this.level = level;
            }
        }
    }
}
