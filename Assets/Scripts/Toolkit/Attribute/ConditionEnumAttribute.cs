using System;
using UnityEngine;

namespace ToolKit.Attributes
{
    /// <summary>
    /// 枚举条件显示特性
    /// 根据指定枚举字段的值决定是否显示目标字段
    /// 专门用于处理枚举类型的条件判断，避免与 object 类型的混淆
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class ConditionEnumAttribute : PropertyAttribute
    {
        /// <summary>
        /// 条件字段名称
        /// </summary>
        public string ConditionField { get; private set; }

        /// <summary>
        /// 期望的枚举值（以 int 形式存储）
        /// </summary>
        public int ExpectedValue { get; private set; }

        /// <summary>
        /// 是否反转条件（为 true 时，条件满足则隐藏，不满足则显示）
        /// </summary>
        public bool Invert { get; private set; }

        /// <summary>
        /// 创建枚举条件显示特性
        /// 当条件枚举字段等于期望值时显示目标字段
        /// </summary>
        /// <param name="conditionField">条件字段名称</param>
        /// <param name="expectedValue">期望的枚举值</param>
        /// <param name="invert">是否反转条件</param>
        public ConditionEnumAttribute(string conditionField, object expectedValue, bool invert = false)
        {
            ConditionField = conditionField;
            ExpectedValue = (int)expectedValue;
            Invert = invert;
        }
    }
}
