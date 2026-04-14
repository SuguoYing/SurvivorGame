using System;
using System.Collections.Generic;
using ToolKit.Singleton;
using UnityEngine;
using Object = UnityEngine.Object;
#if UNITY_EDITOR
using UnityEditor;
#endif

namespace ToolKit.ResLoader
{
    /// <summary>
    /// 主资源加载器，统一管理所有资源加载方式
    /// </summary>
    public class ResLoader : PersistentSingleton<ResLoader>, IResLoader
    {
        /// <summary>
        /// 配置文件
        /// </summary>
        [SerializeField]
        private ResLoaderConfig config;

        /// <summary>
        /// AssetBundle加载器
        /// </summary>
        private AssetBundleLoader assetBundleLoader;

        /// <summary>
        /// Resources加载器
        /// </summary>
        private ResourcesLoader resourcesLoader;

        /// <summary>
        /// 网络资源加载器
        /// </summary>
        private WebResLoader webResLoader;

#if UNITY_EDITOR
        /// <summary>
        /// 编辑器资源加载器
        /// </summary>
        private EditorAssetLoader editorAssetLoader;
#endif

        /// <summary>
        /// 资源数据缓存字典
        /// </summary>
        private Dictionary<string, AssetData> assetDataCache = new Dictionary<string, AssetData>();

        /// <summary>
        /// 默认配置文件路径
        /// </summary>
        private const string DefaultConfigPath = "Assets/Scripts/ToolKit/ResLoader/ResLoaderConfig.asset";

        /// <summary>
        /// 当前加载方式
        /// </summary>
        public AssetLoadType CurrentLoadType => config?.GetCurrentLoadType() ?? AssetLoadType.AssetBundle;

        /// <summary>
        /// 初始化资源加载器
        /// </summary>
        public void Initialize()
        {
            LoadConfig();

            resourcesLoader = new ResourcesLoader();

            var enableWebCache = config?.enableWebCache ?? true;
            webResLoader = new WebResLoader(enableWebCache);

#if UNITY_EDITOR
            editorAssetLoader = new EditorAssetLoader();
#endif

            if (CurrentLoadType == AssetLoadType.AssetBundle)
            {
                InitializeAssetBundleLoader();
            }
        }

        /// <summary>
        /// 初始化AssetBundle加载器
        /// </summary>
        private void InitializeAssetBundleLoader()
        {
            if (assetBundleLoader != null) return;

            var bundleOutputPath = config?.GetBundleOutputPath() ?? Application.streamingAssetsPath;
            assetBundleLoader = new AssetBundleLoader();
            assetBundleLoader.Initialize(bundleOutputPath);
        }

        /// <summary>
        /// 加载配置文件
        /// </summary>
        private void LoadConfig()
        {
            if (config != null) return;

#if UNITY_EDITOR
            config = AssetDatabase.LoadAssetAtPath<ResLoaderConfig>(DefaultConfigPath);
#else
            config = Resources.Load<ResLoaderConfig>("ResLoaderConfig");
#endif

            if (config == null)
            {
                Debug.LogWarning("ResLoaderConfig not found. Using default settings.");
                config = ScriptableObject.CreateInstance<ResLoaderConfig>();
            }
        }

        protected override void Awake()
        {
            base.Awake();
            Initialize();
        }

        /// <summary>
        /// 同步加载资源
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        /// <returns>资源对象</returns>
        public Object LoadAsset(AssetData assetData)
        {
            return GetLoader(assetData.LoadType).LoadAsset(assetData);
        }

        /// <summary>
        /// 同步加载资源（泛型版本）
        /// </summary>
        /// <typeparam characterName="T">资源类型</typeparam>
        /// <param characterName="assetData">资源数据</param>
        /// <returns>资源对象</returns>
        public T LoadAsset<T>(AssetData assetData) where T : Object
        {
            return GetLoader(assetData.LoadType).LoadAsset<T>(assetData);
        }

        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        /// <param characterName="onComplete">加载完成回调</param>
        public void LoadAssetAsync(AssetData assetData, Action<Object> onComplete)
        {
            GetLoader(assetData.LoadType).LoadAssetAsync(assetData, onComplete);
        }

        /// <summary>
        /// 异步加载资源（泛型版本）
        /// </summary>
        /// <typeparam characterName="T">资源类型</typeparam>
        /// <param characterName="assetData">资源数据</param>
        /// <param characterName="onComplete">加载完成回调</param>
        public void LoadAssetAsync<T>(AssetData assetData, Action<T> onComplete) where T : Object
        {
            GetLoader(assetData.LoadType).LoadAssetAsync(assetData, onComplete);
        }

        /// <summary>
        /// 通过路径同步加载资源（默认使用AssetBundle）
        /// </summary>
        /// <typeparam characterName="T">资源类型</typeparam>
        /// <param characterName="assetPath">资源路径</param>
        /// <returns>资源对象</returns>
        public T LoadAsset<T>(string assetPath) where T : Object
        {
            var assetData = GetOrCreateAssetData(assetPath);
            return LoadAsset<T>(assetData);
        }

        /// <summary>
        /// 通过路径异步加载资源（默认使用AssetBundle）
        /// </summary>
        /// <typeparam characterName="T">资源类型</typeparam>
        /// <param characterName="assetPath">资源路径</param>
        /// <param characterName="onComplete">加载完成回调</param>
        public void LoadAssetAsync<T>(string assetPath, Action<T> onComplete) where T : Object
        {
            var assetData = GetOrCreateAssetData(assetPath);
            LoadAssetAsync(assetData, onComplete);
        }

        /// <summary>
        /// 通过AssetBundle名称和资源名称同步加载资源
        /// </summary>
        /// <typeparam characterName="T">资源类型</typeparam>
        /// <param characterName="bundleName">AssetBundle名称</param>
        /// <param characterName="assetName">资源名称</param>
        /// <returns>资源对象</returns>
        public T LoadAsset<T>(string bundleName, string assetName) where T : Object
        {
            var assetData = new AssetData(assetName, bundleName, assetName);
            return LoadAsset<T>(assetData);
        }

        /// <summary>
        /// 通过AssetBundle名称和资源名称异步加载资源
        /// </summary>
        /// <typeparam characterName="T">资源类型</typeparam>
        /// <param characterName="bundleName">AssetBundle名称</param>
        /// <param characterName="assetName">资源名称</param>
        /// <param characterName="onComplete">加载完成回调</param>
        public void LoadAssetAsync<T>(string bundleName, string assetName, Action<T> onComplete) where T : Object
        {
            var assetData = new AssetData(assetName, bundleName, assetName);
            LoadAssetAsync(assetData, onComplete);
        }

        /// <summary>
        /// 从网络加载资源
        /// </summary>
        /// <typeparam characterName="T">资源类型</typeparam>
        /// <param characterName="url">资源URL</param>
        /// <param characterName="onComplete">加载完成回调</param>
        public void LoadAssetFromWeb<T>(string url, Action<T> onComplete) where T : Object
        {
            var assetData = new AssetData
            {
                WebUrl = url,
                AssetPath = url,
                LoadType = AssetLoadType.Web
            };
            LoadAssetAsync(assetData, onComplete);
        }

        /// <summary>
        /// 从Resources同步加载资源
        /// </summary>
        /// <typeparam characterName="T">资源类型</typeparam>
        /// <param characterName="resourcesPath">Resources路径（不含Assets/Resources和扩展名）</param>
        /// <returns>资源对象</returns>
        public T LoadAssetFromResources<T>(string resourcesPath) where T : Object
        {
            var assetData = new AssetData(resourcesPath, resourcesPath, AssetLoadType.Resources);
            return LoadAsset<T>(assetData);
        }

        /// <summary>
        /// 从Resources异步加载资源
        /// </summary>
        /// <typeparam characterName="T">资源类型</typeparam>
        /// <param characterName="resourcesPath">Resources路径（不含Assets/Resources和扩展名）</param>
        /// <param characterName="onComplete">加载完成回调</param>
        public void LoadAssetFromResourcesAsync<T>(string resourcesPath, Action<T> onComplete) where T : Object
        {
            var assetData = new AssetData(resourcesPath, resourcesPath, AssetLoadType.Resources);
            LoadAssetAsync(assetData, onComplete);
        }

        /// <summary>
        /// 从项目目录同步加载资源（仅编辑器模式）
        /// </summary>
        /// <typeparam characterName="T">资源类型</typeparam>
        /// <param characterName="assetPath">资源完整路径（如：Assets/Bundles/Prefabs/Player.prefab）</param>
        /// <returns>资源对象</returns>
        public T LoadAssetFromProject<T>(string assetPath) where T : Object
        {
#if UNITY_EDITOR
            var assetData = new AssetData
            {
                AssetPath = assetPath,
                AssetName = GetAssetNameFromPath(assetPath),
                LoadType = AssetLoadType.Editor
            };
            return LoadAsset<T>(assetData);
#else
            Debug.LogWarning("LoadAssetFromProject is only available in editor mode. Use LoadAsset instead.");
            return null;
#endif
        }

        /// <summary>
        /// 从项目目录异步加载资源（仅编辑器模式）
        /// </summary>
        /// <typeparam characterName="T">资源类型</typeparam>
        /// <param characterName="assetPath">资源完整路径（如：Assets/Bundles/Prefabs/Player.prefab）</param>
        /// <param characterName="onComplete">加载完成回调</param>
        public void LoadAssetFromProjectAsync<T>(string assetPath, Action<T> onComplete) where T : Object
        {
#if UNITY_EDITOR
            var assetData = new AssetData
            {
                AssetPath = assetPath,
                AssetName = GetAssetNameFromPath(assetPath),
                LoadType = AssetLoadType.Editor
            };
            LoadAssetAsync(assetData, onComplete);
#else
            Debug.LogWarning("LoadAssetFromProjectAsync is only available in editor mode. Use LoadAssetAsync instead.");
            onComplete?.Invoke(null);
#endif
        }

        /// <summary>
        /// 卸载资源
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        public void UnloadAsset(AssetData assetData)
        {
            GetLoader(assetData.LoadType).UnloadAsset(assetData);
        }

        /// <summary>
        /// 通过路径卸载资源
        /// </summary>
        /// <param characterName="assetPath">资源路径</param>
        public void UnloadAsset(string assetPath)
        {
            if (assetDataCache.TryGetValue(assetPath, out var assetData))
            {
                UnloadAsset(assetData);
            }
        }

        /// <summary>
        /// 卸载所有资源
        /// </summary>
        public void UnloadAll()
        {
            assetBundleLoader?.UnloadAll();
            resourcesLoader?.UnloadAll();
            webResLoader?.UnloadAll();
#if UNITY_EDITOR
            editorAssetLoader?.UnloadAll();
#endif
            assetDataCache.Clear();
        }

        /// <summary>
        /// 获取资源引用
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        /// <returns>资源引用</returns>
        public AssetReference GetAssetReference(AssetData assetData)
        {
            return GetLoader(assetData.LoadType).GetAssetReference(assetData);
        }

        /// <summary>
        /// 通过路径获取资源引用
        /// </summary>
        /// <param characterName="assetPath">资源路径</param>
        /// <returns>资源引用</returns>
        public AssetReference GetAssetReference(string assetPath)
        {
            if (assetDataCache.TryGetValue(assetPath, out var assetData))
            {
                return GetAssetReference(assetData);
            }
            return null;
        }

        /// <summary>
        /// 检查资源是否已加载
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        /// <returns>是否已加载</returns>
        public bool IsAssetLoaded(AssetData assetData)
        {
            return GetLoader(assetData.LoadType).IsAssetLoaded(assetData);
        }

        /// <summary>
        /// 通过路径检查资源是否已加载
        /// </summary>
        /// <param characterName="assetPath">资源路径</param>
        /// <returns>是否已加载</returns>
        public bool IsAssetLoaded(string assetPath)
        {
            if (assetDataCache.TryGetValue(assetPath, out var assetData))
            {
                return IsAssetLoaded(assetData);
            }
            return false;
        }

        /// <summary>
        /// 注册资源数据
        /// </summary>
        /// <param characterName="assetPath">资源路径</param>
        /// <param characterName="assetData">资源数据</param>
        public void RegisterAssetData(string assetPath, AssetData assetData)
        {
            assetDataCache[assetPath] = assetData;
        }

        /// <summary>
        /// 获取或创建资源数据
        /// </summary>
        private AssetData GetOrCreateAssetData(string assetPath)
        {
            if (!assetDataCache.TryGetValue(assetPath, out var assetData))
            {
                var loadType = CurrentLoadType;
                var bundleName = GetBundleNameFromPath(assetPath);
                var assetName = GetAssetNameFromPath(assetPath);

                if (loadType == AssetLoadType.Resources)
                {
                    var resourcesPath = GetResourcesPath(assetPath);
                    assetData = new AssetData(assetName, resourcesPath, AssetLoadType.Resources);
                }
                else if (loadType == AssetLoadType.Editor)
                {
                    assetData = new AssetData
                    {
                        AssetName = assetName,
                        AssetPath = assetPath,
                        LoadType = AssetLoadType.Editor
                    };
                }
                else
                {
                    assetData = new AssetData(assetName, bundleName, assetPath);
                    assetData.LoadType = loadType;
                }

                assetDataCache[assetPath] = assetData;
            }
            return assetData;
        }

        /// <summary>
        /// 将AssetBundle路径转换为Resources路径
        /// </summary>
        private string GetResourcesPath(string assetPath)
        {
            var path = assetPath.Replace("Assets/Bundles/", "");
            var extension = System.IO.Path.GetExtension(path);
            if (!string.IsNullOrEmpty(extension))
            {
                path = path.Replace(extension, "");
            }
            return path;
        }

        /// <summary>
        /// 从路径获取Bundle名称
        /// </summary>
        private string GetBundleNameFromPath(string assetPath)
        {
            var path = assetPath.Replace("Assets/Bundles/", "");
            var lastIndex = path.LastIndexOf('/');
            if (lastIndex > 0)
            {
                return path.Substring(0, lastIndex).ToLower();
            }
            return path.ToLower();
        }

        /// <summary>
        /// 从路径获取资源名称
        /// </summary>
        private string GetAssetNameFromPath(string assetPath)
        {
            var lastIndex = assetPath.LastIndexOf('/');
            if (lastIndex > 0)
            {
                return assetPath.Substring(lastIndex + 1);
            }
            return assetPath;
        }

        /// <summary>
        /// 获取对应的加载器
        /// </summary>
        private IResLoader GetLoader(AssetLoadType loadType)
        {
            if (loadType == AssetLoadType.AssetBundle && assetBundleLoader == null)
            {
                InitializeAssetBundleLoader();
            }

            return loadType switch
            {
                AssetLoadType.AssetBundle => assetBundleLoader,
                AssetLoadType.Resources => resourcesLoader,
                AssetLoadType.Web => webResLoader,
#if UNITY_EDITOR
                AssetLoadType.Editor => editorAssetLoader,
#endif
                _ => assetBundleLoader
            };
        }

        private void OnDestroy()
        {
            UnloadAll();
        }
    }
}
