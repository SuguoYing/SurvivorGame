using UnityEngine;

namespace ToolKit.ResLoader
{
    /// <summary>
    /// 资源加载配置
    /// </summary>
    [CreateAssetMenu(fileName = "ResLoaderConfig", menuName = "SO/ResLoader Config")]
    public class ResLoaderConfig : ScriptableObject
    {
        /// <summary>
        /// 编辑器模式下的加载方式
        /// </summary>
        [Header("Load Settings")]
        [Tooltip("编辑器模式下的资源加载方式\n- AssetBundle: 从打包的AB包加载\n- Resources: 从Resources目录加载\n- Editor: 直接从项目目录加载（仅编辑器）")]
        public AssetLoadType editorLoadType = AssetLoadType.Editor;

        /// <summary>
        /// 是否在编辑器模式下强制使用AssetBundle
        /// </summary>
        [Tooltip("勾选后，即使在编辑器模式下也强制使用AssetBundle加载")]
        public bool forceAssetBundleInEditor = false;

        /// <summary>
        /// AssetBundle根路径（相对路径）
        /// </summary>
        [Header("AssetBundle Settings")]
        [Tooltip("AssetBundle资源根路径")]
        public string bundleRootPath = "Assets/Bundles";

        /// <summary>
        /// AssetBundle输出路径
        /// </summary>
        [Tooltip("AssetBundle输出路径，默认为StreamingAssets")]
        public string bundleOutputPath = "";

        /// <summary>
        /// 是否启用AssetBundle依赖自动加载
        /// </summary>
        [Tooltip("是否自动加载AssetBundle的依赖项")]
        public bool autoLoadDependencies = true;

        /// <summary>
        /// 是否启用网络资源本地缓存
        /// </summary>
        [Header("Web Load Settings")]
        [Tooltip("是否将从网络加载的资源缓存到本地")]
        public bool enableWebCache = true;

        /// <summary>
        /// 网络资源缓存路径
        /// </summary>
        [Tooltip("网络资源本地缓存路径")]
        public string webCachePath = "";

        /// <summary>
        /// 网络请求超时时间（秒）
        /// </summary>
        [Tooltip("网络请求超时时间（秒）")]
        public int webRequestTimeout = 30;

        /// <summary>
        /// 是否启用资源引用计数
        /// </summary>
        [Header("Memory Management")]
        [Tooltip("是否启用资源引用计数管理")]
        public bool enableReferenceCounting = true;

        /// <summary>
        /// 是否在场景切换时自动卸载未使用的资源
        /// </summary>
        [Tooltip("是否在场景切换时自动卸载未引用的资源")]
        public bool unloadUnusedAssetsOnSceneChange = true;

        /// <summary>
        /// 获取当前加载方式
        /// </summary>
        /// <returns>当前应该使用的加载方式</returns>
        public AssetLoadType GetCurrentLoadType()
        {
#if UNITY_EDITOR
            if (forceAssetBundleInEditor)
            {
                return AssetLoadType.AssetBundle;
            }
            return editorLoadType;
#else
            return AssetLoadType.AssetBundle;
#endif
        }

        /// <summary>
        /// 获取AssetBundle输出路径
        /// </summary>
        /// <returns>AssetBundle输出路径</returns>
        public string GetBundleOutputPath()
        {
            if (string.IsNullOrEmpty(bundleOutputPath))
            {
                return Application.streamingAssetsPath;
            }
            return bundleOutputPath;
        }

        /// <summary>
        /// 获取网络缓存路径
        /// </summary>
        /// <returns>网络缓存路径</returns>
        public string GetWebCachePath()
        {
            if (string.IsNullOrEmpty(webCachePath))
            {
                return System.IO.Path.Combine(Application.persistentDataPath, "WebCache");
            }
            return webCachePath;
        }
    }
}
