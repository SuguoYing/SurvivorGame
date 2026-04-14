using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;
namespace ToolKit.ResLoader
{
    /// <summary>
    /// AssetBundle加载器，通过AssetBundle加载资源
    /// </summary>
    public class AssetBundleLoader : IResLoader
    {
        /// <summary>
        /// 资源缓存字典
        /// </summary>
        private Dictionary<string, AssetReference> assetCache = new Dictionary<string, AssetReference>();

        /// <summary>
        /// AssetBundle管理器
        /// </summary>
        private AssetBundleManager bundleManager;

        /// <summary>
        /// 构造函数
        /// </summary>
        public AssetBundleLoader()
        {
            bundleManager = AssetBundleManager.Instance;
        }

        /// <summary>
        /// 初始化加载器
        /// </summary>
        /// <param characterName="bundleRootPath">AssetBundle根路径</param>
        public void Initialize(string bundleRootPath = null)
        {
            bundleManager.Initialize(bundleRootPath);
        }

        /// <summary>
        /// 同步加载资源
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        /// <returns>资源对象</returns>
        public Object LoadAsset(AssetData assetData)
        {
            var key = GetCacheKey(assetData);

            if (assetCache.TryGetValue(key, out var reference))
            {
                reference.AddRef();
                return reference.Asset;
            }

            var bundle = bundleManager.LoadBundle(assetData.BundleName);
            if (bundle == null)
            {
                Debug.LogError($"Failed to load AssetBundle: {assetData.BundleName}");
                return null;
            }

            var asset = bundle.LoadAsset(assetData.AssetName);
            if (asset != null)
            {
                reference = new AssetReference(assetData);
                reference.SetAsset(asset);
                reference.AddRef();
                assetCache[key] = reference;
            }

            return asset;
        }

        /// <summary>
        /// 同步加载资源（泛型版本）
        /// </summary>
        /// <typeparam characterName="T">资源类型</typeparam>
        /// <param characterName="assetData">资源数据</param>
        /// <returns>资源对象</returns>
        public T LoadAsset<T>(AssetData assetData) where T : Object
        {
            return LoadAsset(assetData) as T;
        }

        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        /// <param characterName="onComplete">加载完成回调</param>
        public void LoadAssetAsync(AssetData assetData, Action<Object> onComplete)
        {
            var key = GetCacheKey(assetData);

            if (assetCache.TryGetValue(key, out var reference))
            {
                reference.AddRef();
                onComplete?.Invoke(reference.Asset);
                return;
            }

            bundleManager.LoadBundleAsync(assetData.BundleName, (bundle) =>
            {
                if (bundle == null)
                {
                    Debug.LogError($"Failed to load AssetBundle: {assetData.BundleName}");
                    onComplete?.Invoke(null);
                    return;
                }

                var request = bundle.LoadAssetAsync(assetData.AssetName);
                request.completed += (op) =>
                {
                    if (request.asset != null)
                    {
                        reference = new AssetReference(assetData);
                        reference.SetAsset(request.asset);
                        reference.AddRef();
                        assetCache[key] = reference;
                    }
                    onComplete?.Invoke(request.asset);
                };
            });
        }

        /// <summary>
        /// 异步加载资源（泛型版本）
        /// </summary>
        /// <typeparam characterName="T">资源类型</typeparam>
        /// <param characterName="assetData">资源数据</param>
        /// <param characterName="onComplete">加载完成回调</param>
        public void LoadAssetAsync<T>(AssetData assetData, Action<T> onComplete) where T : Object
        {
            LoadAssetAsync(assetData, (obj) =>
            {
                onComplete?.Invoke(obj as T);
            });
        }

        /// <summary>
        /// 卸载资源
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        public void UnloadAsset(AssetData assetData)
        {
            var key = GetCacheKey(assetData);

            if (assetCache.TryGetValue(key, out var reference))
            {
                if (reference.Release() <= 0)
                {
                    assetCache.Remove(key);
                    bundleManager.UnloadBundle(assetData.BundleName);
                }
            }
        }

        /// <summary>
        /// 卸载所有资源
        /// </summary>
        public void UnloadAll()
        {
            assetCache.Clear();
            bundleManager.UnloadAllBundles();
        }

        /// <summary>
        /// 获取资源引用
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        /// <returns>资源引用</returns>
        public AssetReference GetAssetReference(AssetData assetData)
        {
            var key = GetCacheKey(assetData);
            return assetCache.TryGetValue(key, out var reference) ? reference : null;
        }

        /// <summary>
        /// 检查资源是否已加载
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        /// <returns>是否已加载</returns>
        public bool IsAssetLoaded(AssetData assetData)
        {
            var key = GetCacheKey(assetData);
            return assetCache.ContainsKey(key);
        }

        /// <summary>
        /// 获取缓存键
        /// </summary>
        private string GetCacheKey(AssetData assetData)
        {
            return $"{assetData.BundleName}/{assetData.AssetName}";
        }
    }
}
