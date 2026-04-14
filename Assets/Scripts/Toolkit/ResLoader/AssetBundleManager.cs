using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace ToolKit.ResLoader
{
    /// <summary>
    /// AssetBundle管理器，负责管理所有加载的AssetBundle
    /// </summary>
    public class AssetBundleManager : MonoBehaviour
    {
        /// <summary>
        /// 单例实例
        /// </summary>
        private static AssetBundleManager instance;

        /// <summary>
        /// 获取单例实例
        /// </summary>
        public static AssetBundleManager Instance
        {
            get
            {
                if (instance == null)
                {
                    var go = new GameObject("AssetBundleManager");
                    instance = go.AddComponent<AssetBundleManager>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }

        /// <summary>
        /// AssetBundle缓存字典
        /// </summary>
        private Dictionary<string, AssetBundle> bundleCache = new Dictionary<string, AssetBundle>();

        /// <summary>
        /// AssetBundle引用计数字典
        /// </summary>
        private Dictionary<string, int> bundleRefCounts = new Dictionary<string, int>();

        /// <summary>
        /// AssetBundle依赖关系缓存
        /// </summary>
        private Dictionary<string, string[]> dependenciesCache = new Dictionary<string, string[]>();

        /// <summary>
        /// AssetBundle清单
        /// </summary>
        private AssetBundleManifest manifest;

        /// <summary>
        /// 资源根路径
        /// </summary>
        private string bundleRootPath;

        /// <summary>
        /// 是否已初始化
        /// </summary>
        private bool isInitialized = false;

        /// <summary>
        /// 初始化AssetBundle管理器
        /// </summary>
        /// <param characterName="bundleRootPath">AssetBundle根路径</param>
        public void Initialize(string bundleRootPath = null)
        {
            if (isInitialized) return;

            this.bundleRootPath = bundleRootPath ?? Application.streamingAssetsPath;
            LoadManifest();
            isInitialized = true;
        }

        /// <summary>
        /// 加载AssetBundle清单
        /// </summary>
        private void LoadManifest()
        {
            var manifestPath = System.IO.Path.Combine(bundleRootPath, "AssetBundles");
            
            if (!System.IO.File.Exists(manifestPath))
            {
                Debug.LogWarning($"AssetBundle manifest not found at: {manifestPath}. Please build AssetBundles first.");
                return;
            }

            var manifestBundle = AssetBundle.LoadFromFile(manifestPath);
            if (manifestBundle != null)
            {
                manifest = manifestBundle.LoadAsset<AssetBundleManifest>("AssetBundleManifest");
                manifestBundle.Unload(false);
            }
            else
            {
                Debug.LogWarning($"Failed to load AssetBundle manifest from: {manifestPath}");
            }
        }

        /// <summary>
        /// 同步加载AssetBundle
        /// </summary>
        /// <param characterName="bundleName">AssetBundle名称</param>
        /// <returns>AssetBundle对象</returns>
        public AssetBundle LoadBundle(string bundleName)
        {
            if (bundleCache.TryGetValue(bundleName, out var bundle))
            {
                AddBundleRef(bundleName);
                return bundle;
            }

            LoadDependencies(bundleName);

            var bundlePath = System.IO.Path.Combine(bundleRootPath, bundleName);
            
            if (!System.IO.File.Exists(bundlePath))
            {
                Debug.LogWarning($"AssetBundle not found: {bundlePath}");
                return null;
            }

            bundle = AssetBundle.LoadFromFile(bundlePath);

            if (bundle != null)
            {
                bundleCache[bundleName] = bundle;
                bundleRefCounts[bundleName] = 1;
            }

            return bundle;
        }

        /// <summary>
        /// 异步加载AssetBundle
        /// </summary>
        /// <param characterName="bundleName">AssetBundle名称</param>
        /// <param characterName="onComplete">加载完成回调</param>
        public void LoadBundleAsync(string bundleName, Action<AssetBundle> onComplete)
        {
            StartCoroutine(LoadBundleCoroutine(bundleName, onComplete));
        }

        /// <summary>
        /// 异步加载AssetBundle协程
        /// </summary>
        private IEnumerator LoadBundleCoroutine(string bundleName, Action<AssetBundle> onComplete)
        {
            if (bundleCache.TryGetValue(bundleName, out var bundle))
            {
                AddBundleRef(bundleName);
                onComplete?.Invoke(bundle);
                yield break;
            }

            yield return LoadDependenciesAsyncCoroutine(bundleName);

            var bundlePath = System.IO.Path.Combine(bundleRootPath, bundleName);
            
            if (!System.IO.File.Exists(bundlePath))
            {
                Debug.LogWarning($"AssetBundle not found: {bundlePath}");
                onComplete?.Invoke(null);
                yield break;
            }

            var request = AssetBundle.LoadFromFileAsync(bundlePath);

            yield return request;

            if (request.assetBundle != null)
            {
                bundleCache[bundleName] = request.assetBundle;
                bundleRefCounts[bundleName] = 1;
            }

            onComplete?.Invoke(request.assetBundle);
        }

        /// <summary>
        /// 加载依赖项
        /// </summary>
        private void LoadDependencies(string bundleName)
        {
            if (manifest == null) return;

            var dependencies = manifest.GetAllDependencies(bundleName);
            dependenciesCache[bundleName] = dependencies;

            foreach (var dep in dependencies)
            {
                if (!bundleCache.ContainsKey(dep))
                {
                    var depPath = System.IO.Path.Combine(bundleRootPath, dep);
                    
                    if (!System.IO.File.Exists(depPath))
                    {
                        Debug.LogWarning($"Dependency AssetBundle not found: {depPath}");
                        continue;
                    }

                    var depBundle = AssetBundle.LoadFromFile(depPath);
                    if (depBundle != null)
                    {
                        bundleCache[dep] = depBundle;
                        bundleRefCounts[dep] = 1;
                    }
                }
                else
                {
                    AddBundleRef(dep);
                }
            }
        }

        /// <summary>
        /// 异步加载依赖项协程
        /// </summary>
        private IEnumerator LoadDependenciesAsyncCoroutine(string bundleName)
        {
            if (manifest == null) yield break;

            var dependencies = manifest.GetAllDependencies(bundleName);
            dependenciesCache[bundleName] = dependencies;

            foreach (var dep in dependencies)
            {
                if (!bundleCache.ContainsKey(dep))
                {
                    var depPath = System.IO.Path.Combine(bundleRootPath, dep);
                    
                    if (!System.IO.File.Exists(depPath))
                    {
                        Debug.LogWarning($"Dependency AssetBundle not found: {depPath}");
                        continue;
                    }

                    var request = AssetBundle.LoadFromFileAsync(depPath);
                    yield return request;

                    if (request.assetBundle != null)
                    {
                        bundleCache[dep] = request.assetBundle;
                        bundleRefCounts[dep] = 1;
                    }
                }
                else
                {
                    AddBundleRef(dep);
                }
            }
        }

        /// <summary>
        /// 增加AssetBundle引用计数
        /// </summary>
        private void AddBundleRef(string bundleName)
        {
            if (bundleRefCounts.ContainsKey(bundleName))
            {
                bundleRefCounts[bundleName]++;
            }
            else
            {
                bundleRefCounts[bundleName] = 1;
            }
        }

        /// <summary>
        /// 卸载AssetBundle
        /// </summary>
        /// <param characterName="bundleName">AssetBundle名称</param>
        /// <param characterName="unloadAllLoadedObjects">是否卸载所有加载的对象</param>
        public void UnloadBundle(string bundleName, bool unloadAllLoadedObjects = false)
        {
            if (!bundleCache.TryGetValue(bundleName, out var bundle)) return;

            if (bundleRefCounts.ContainsKey(bundleName))
            {
                bundleRefCounts[bundleName]--;
                if (bundleRefCounts[bundleName] > 0) return;
            }

            UnloadDependencies(bundleName, unloadAllLoadedObjects);

            bundle.Unload(unloadAllLoadedObjects);
            bundleCache.Remove(bundleName);
            bundleRefCounts.Remove(bundleName);
            dependenciesCache.Remove(bundleName);
        }

        /// <summary>
        /// 卸载依赖项
        /// </summary>
        private void UnloadDependencies(string bundleName, bool unloadAllLoadedObjects)
        {
            if (!dependenciesCache.TryGetValue(bundleName, out var dependencies)) return;

            foreach (var dep in dependencies)
            {
                if (bundleRefCounts.ContainsKey(dep))
                {
                    bundleRefCounts[dep]--;
                    if (bundleRefCounts[dep] <= 0 && bundleCache.TryGetValue(dep, out var depBundle))
                    {
                        depBundle.Unload(unloadAllLoadedObjects);
                        bundleCache.Remove(dep);
                        bundleRefCounts.Remove(dep);
                    }
                }
            }
        }

        /// <summary>
        /// 卸载所有AssetBundle
        /// </summary>
        /// <param characterName="unloadAllLoadedObjects">是否卸载所有加载的对象</param>
        public void UnloadAllBundles(bool unloadAllLoadedObjects = false)
        {
            foreach (var bundle in bundleCache.Values)
            {
                bundle.Unload(unloadAllLoadedObjects);
            }

            bundleCache.Clear();
            bundleRefCounts.Clear();
            dependenciesCache.Clear();
        }

        /// <summary>
        /// 检查AssetBundle是否已加载
        /// </summary>
        public bool IsBundleLoaded(string bundleName)
        {
            return bundleCache.ContainsKey(bundleName);
        }

        /// <summary>
        /// 获取AssetBundle引用计数
        /// </summary>
        public int GetBundleRefCount(string bundleName)
        {
            return bundleRefCounts.TryGetValue(bundleName, out var count) ? count : 0;
        }

        private void OnDestroy()
        {
            UnloadAllBundles(true);
        }
    }
}
