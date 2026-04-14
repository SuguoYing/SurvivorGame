using System;
using UnityEngine;

namespace ToolKit.Attributes
{
    /// <summary>
    /// 数值条件显示特性
    /// 根据指定数值字段的值决定是否显示目标字段
    /// 支持 int 和 float 类型的比较操作
    /// </summary>
    [AttributeUsage(AttributeTargets.Field | AttributeTargets.Property)]
    public class ConditionValueAttribute : PropertyAttribute
    {
        /// <summary>
        /// 条件字段名称
        /// </summary>
        public string ConditionField { get; private set; }

        /// <summary>
        /// 期望的数值（以 float 形式存储，兼容 int 和 float）
        /// </summary>
        public float ExpectedValue { get; private set; }

        /// <summary>
        /// 比较操作符
        /// </summary>
        public CompareOperator Operator { get; private set; }

        /// <summary>
        /// 是否反转条件（为 true 时，条件满足则隐藏，不满足则显示）
        /// </summary>
        public bool Invert { get; private set; }

        /// <summary>
        /// 创建数值条件显示特性（整数版本）
        /// </summary>
        /// <param name="conditionField">条件字段名称</param>
        /// <param name="expectedValue">期望的整数值</param>
        /// <param name="invert">是否反转条件</param>
        public ConditionValueAttribute(string conditionField, int expectedValue, bool invert = false)
            : this(conditionField, expectedValue, CompareOperator.Equal, invert) { }

        /// <summary>
        /// 创建数值条件显示特性（整数版本，带比较操作符）
        /// </summary>
        /// <param name="conditionField">条件字段名称</param>
        /// <param name="expectedValue">期望的整数值</param>
        /// <param name="op">比较操作符</param>
        /// <param name="invert">是否反转条件</param>
        public ConditionValueAttribute(string conditionField, int expectedValue, CompareOperator op, bool invert = false)
        {
            ConditionField = conditionField;
            ExpectedValue = expectedValue;
            Operator = op;
            Invert = invert;
        }

        /// <summary>
        /// 创建数值条件显示特性（浮点数版本）
        /// </summary>
        /// <param name="conditionField">条件字段名称</param>
        /// <param name="expectedValue">期望的浮点数值</param>
        /// <param name="invert">是否反转条件</param>
        public ConditionValueAttribute(string conditionField, float expectedValue, bool invert = false)
            : this(conditionField, expectedValue, CompareOperator.Equal, invert) { }

        /// <summary>
        /// 创建数值条件显示特性（浮点数版本，带比较操作符）
        /// </summary>
        /// <param name="conditionField">条件字段名称</param>
        /// <param name="expectedValue">期望的浮点数值</param>
        /// <param name="op">比较操作符</param>
        /// <param name="invert">是否反转条件</param>
        public ConditionValueAttribute(string conditionField, float expectedValue, CompareOperator op, bool invert = false)
        {
            ConditionField = conditionField;
            ExpectedValue = expectedValue;
            Operator = op;
            Invert = invert;
        }
    }

    /// <summary>
    /// 比较操作符
    /// </summary>
    public enum CompareOperator
    {
        /// <summary>等于</summary>
        Equal,
        /// <summary>不等于</summary>
        NotEqual,
        /// <summary>大于</summary>
        Greater,
        /// <summary>大于等于</summary>
        GreaterOrEqual,
        /// <summary>小于</summary>
        Less,
        /// <summary>小于等于</summary>
        LessOrEqual
    }
}
