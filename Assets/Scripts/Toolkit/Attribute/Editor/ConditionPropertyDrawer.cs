using UnityEngine;
using UnityEditor;
using System.Reflection;

namespace ToolKit.Attributes
{
    /// <summary>
    /// Condition 特性的属性绘制器
    /// 根据布尔条件字段的值决定是否绘制目标字段
    /// </summary>
    [CustomPropertyDrawer(typeof(ConditionAttribute))]
    public class ConditionPropertyDrawer : PropertyDrawer
    {
        public override void OnGUI(Rect position, SerializedProperty property, GUIContent label)
        {
            var conditionAttr = attribute as ConditionAttribute;

            // 检查是否应该显示此字段
            if (!ShouldShow(property, conditionAttr))
            {
                return;
            }

            // 绘制字段
            EditorGUI.PropertyField(position, property, label, true);
        }

        public override float GetPropertyHeight(SerializedProperty property, GUIContent label)
        {
            var conditionAttr = attribute as ConditionAttribute;

            // 如果不应该显示，返回高度为 0（减去间距）
            if (!ShouldShow(property, conditionAttr))
            {
                return -EditorGUIUtility.standardVerticalSpacing;
            }

            // 否则返回正常高度
            return EditorGUI.GetPropertyHeight(property, label, true);
        }

        /// <summary>
        /// 检查是否应该显示字段
        /// </summary>
        private bool ShouldShow(SerializedProperty property, ConditionAttribute conditionAttr)
        {
            // 获取条件字段
            var conditionProperty = FindConditionProperty(property, conditionAttr.ConditionField);

            if (conditionProperty == null)
            {
                // 如果找不到条件字段，尝试通过反射获取
                return CheckConditionByReflection(property, conditionAttr);
            }

            // 检查布尔值
            bool conditionMet = false;

            if (conditionProperty.propertyType == SerializedPropertyType.Boolean)
            {
                conditionMet = conditionProperty.boolValue;
            }
            else
            {
                // 如果不是布尔类型，默认显示
                return true;
            }

            // 应用反转
            return conditionAttr.Invert ? !conditionMet : conditionMet;
        }

        /// <summary>
        /// 查找条件字段
        /// </summary>
        private SerializedProperty FindConditionProperty(SerializedProperty property, string conditionFieldName)
        {
            // 获取父路径
            string parentPath = property.propertyPath;
            int lastDotIndex = parentPath.LastIndexOf('.');

            if (lastDotIndex > 0)
            {
                // 处理数组或嵌套对象的情况
                parentPath = parentPath.Substring(0, lastDotIndex);

                // 检查是否是数组元素
                if (parentPath.EndsWith("]"))
                {
                    // 数组元素，条件字段应该在同一级别
                    int arrayStartIndex = parentPath.LastIndexOf('[');
                    if (arrayStartIndex > 0)
                    {
                        parentPath = parentPath.Substring(0, arrayStartIndex);
                    }
                }

                string conditionPath = parentPath + "." + conditionFieldName;
                return property.serializedObject.FindProperty(conditionPath);
            }
            else
            {
                // 根级别字段
                return property.serializedObject.FindProperty(conditionFieldName);
            }
        }

        /// <summary>
        /// 通过反射检查条件（备用方案）
        /// </summary>
        private bool CheckConditionByReflection(SerializedProperty property, ConditionAttribute conditionAttr)
        {
            var targetObject = property.serializedObject.targetObject;
            if (targetObject == null) return true;

            var targetType = targetObject.GetType();

            // 尝试获取字段
            var field = targetType.GetField(conditionAttr.ConditionField,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            if (field != null)
            {
                var value = field.GetValue(targetObject);
                bool conditionMet = value is bool b && b;
                return conditionAttr.Invert ? !conditionMet : conditionMet;
            }

            // 尝试获取属性
            var prop = targetType.GetProperty(conditionAttr.ConditionField,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);

            if (prop != null && prop.CanRead)
            {
                var value = prop.GetValue(targetObject);
                bool conditionMet = value is bool b && b;
                return conditionAttr.Invert ? !conditionMet : conditionMet;
            }

            // 如果都找不到，默认显示
            return true;
        }
    }
}
