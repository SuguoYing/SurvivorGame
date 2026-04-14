using UnityEngine;

namespace SurvivorGame.Abilities
{
    /// <summary>
    /// 泛型能力数据类
    /// 用于创建特定类型的能力数据
    /// </summary>
    /// <typeparam name="T">能力等级类型</typeparam>
    public class GenericAbilityData<T>: AbilityData where T : AbilityLevel
    {
        [SerializeField] T[] levels;
        /// <summary>
        /// 能力等级数组
        /// </summary>
        public override AbilityLevel[] Levels => levels;

        /// <summary>
        /// 获取指定等级的能力数据（泛型版本）
        /// </summary>
        /// <param name="index">等级索引</param>
        /// <returns>指定等级的能力数据</returns>
        public new T GetLevel(int index)
        {
            return levels[index];
        }
    }
}
