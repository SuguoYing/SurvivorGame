#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.IO;

namespace ToolKit.ResLoader.Editor
{
    /// <summary>
    /// ResLoader配置文件编辑器工具
    /// </summary>
    public static class ResLoaderConfigEditor
    {
        /// <summary>
        /// 创建ResLoader配置文件
        /// </summary>
        [MenuItem("Tools/ResLoader/Create Config", false, 0)]
        public static void CreateResLoaderConfig()
        {
            var config = ScriptableObject.CreateInstance<ResLoaderConfig>();

            var directory = "Assets/Scripts/ToolKit/ResLoader";
            if (!Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var path = Path.Combine(directory, "ResLoaderConfig.asset");
            AssetDatabase.CreateAsset(config, path);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            EditorUtility.FocusProjectWindow();
            Selection.activeObject = config;

            Debug.Log($"ResLoaderConfig created at: {path}");
        }

        /// <summary>
        /// 选择ResLoader配置文件
        /// </summary>
        [MenuItem("Tools/ResLoader/Select Config", false, 1)]
        public static void SelectResLoaderConfig()
        {
            var config = AssetDatabase.LoadAssetAtPath<ResLoaderConfig>(
                "Assets/Scripts/ToolKit/ResLoader/ResLoaderConfig.asset");

            if (config != null)
            {
                Selection.activeObject = config;
                EditorUtility.FocusProjectWindow();
            }
            else
            {
                Debug.LogWarning("ResLoaderConfig not found. Please create one first.");
            }
        }

        /// <summary>
        /// 验证选择配置文件菜单是否可用
        /// </summary>
        [MenuItem("Tools/ResLoader/Select Config", true)]
        public static bool ValidateSelectResLoaderConfig()
        {
            return AssetDatabase.LoadAssetAtPath<ResLoaderConfig>(
                "Assets/Scripts/ToolKit/ResLoader/ResLoaderConfig.asset") != null;
        }

        /// <summary>
        /// 显示当前加载方式
        /// </summary>
        [MenuItem("Tools/ResLoader/Show Current Load enemyType", false, 2)]
        public static void ShowCurrentLoadType()
        {
            var config = AssetDatabase.LoadAssetAtPath<ResLoaderConfig>(
                "Assets/Scripts/ToolKit/ResLoader/ResLoaderConfig.asset");

            if (config != null)
            {
                var loadType = config.GetCurrentLoadType();
                Debug.Log($"Current Load enemyType: {loadType}");
                Debug.Log($"Editor Load enemyType: {config.editorLoadType}");
                Debug.Log($"Force AssetBundle in Editor: {config.forceAssetBundleInEditor}");
            }
            else
            {
                Debug.LogWarning("ResLoaderConfig not found. Default load type will be AssetBundle.");
            }
        }
    }
}
#endif
