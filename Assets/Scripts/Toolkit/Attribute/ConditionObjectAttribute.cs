using System;
using UnityEngine;

namespace ToolKit.Attributes
{
    /// <summary>
    /// 对象引用条件显示特性
    /// 根据指定对象引用字段的值（null 或非 null）决定是否显示目标字段
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class ConditionObjectAttribute : PropertyAttribute
    {
        /// <summary>
        /// 条件字段名称
        /// </summary>
        public string ConditionField { get; private set; }

        /// <summary>
        /// 是否反转条件（为 true 时，对象非 null 则隐藏，null 则显示）
        /// </summary>
        public bool Invert { get; private set; }

        /// <summary>
        /// 创建对象引用条件显示特性
        /// 当条件字段不为 null 时显示目标字段
        /// </summary>
        /// <param name="conditionField">条件字段名称</param>
        /// <param name="invert">是否反转条件（true=对象为 null 时显示）</param>
        public ConditionObjectAttribute(string conditionField, bool invert = false)
        {
            ConditionField = conditionField;
            Invert = invert;
        }
    }
}
