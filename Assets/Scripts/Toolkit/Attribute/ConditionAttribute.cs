using System;
using UnityEngine;

namespace ToolKit.Attributes
{
    /// <summary>
    /// 布尔条件显示特性
    /// 根据指定布尔字段的值决定是否显示目标字段
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class ConditionAttribute : PropertyAttribute
    {
        /// <summary>
        /// 条件字段名称
        /// </summary>
        public string ConditionField { get; private set; }

        /// <summary>
        /// 是否反转条件（为 true 时，布尔为 false 则显示）
        /// </summary>
        public bool Invert { get; private set; }

        /// <summary>
        /// 创建布尔条件显示特性
        /// 当条件字段为 true 时显示目标字段
        /// </summary>
        /// <param name="conditionField">条件字段名称</param>
        /// <param name="invert">是否反转条件（true=布尔为 false 时显示）</param>
        public ConditionAttribute(string conditionField, bool invert = false)
        {
            ConditionField = conditionField;
            Invert = invert;
        }
    }
}
