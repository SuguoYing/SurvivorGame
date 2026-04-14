using System;
using System.Reflection;
using UnityEngine;
using UnityEditor;

namespace ToolKit.Attributes
{
    [CustomEditor(typeof(MonoBehaviour), true)]
    [CanEditMultipleObjects]
    public class InspectorButtonDrawer : Editor
    {
        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            var targetObject = target;
            if (targetObject == null) return;

            var type = targetObject.GetType();
            var methods = type.GetMethods(
                BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);

            foreach (var method in methods)
            {
                var attr = method.GetCustomAttribute<InspectorButtonAttribute>();
                if (attr == null) continue;

                if (method.GetParameters().Length > 0)
                {
                    EditorGUILayout.HelpBox(
                        $"[InspectorButton] 方法 {method.Name} 含有参数，不支持调用",
                        MessageType.Warning);
                    continue;
                }

                string buttonLabel = attr.ButtonName ?? ObjectNames.NicifyVariableName(method.Name);

                EditorGUI.BeginDisabledGroup(!Application.isPlaying && !method.IsStatic);
                if (GUILayout.Button(buttonLabel, GUILayout.Height(30)))
                {
                    foreach (var t in targets)
                    {
                        method.Invoke(t, null);
                    }
                }
                EditorGUI.EndDisabledGroup();

                GUILayout.Space(4);
            }
        }
    }
}
