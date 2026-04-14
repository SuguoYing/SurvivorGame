#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace ToolKit.ResLoader
{
    /// <summary>
    /// 编辑器资源加载器，直接从项目目录加载资源（仅编辑器模式）
    /// </summary>
    public class EditorAssetLoader : IResLoader
    {
        /// <summary>
        /// 资源缓存字典
        /// </summary>
        private Dictionary<string, AssetReference> assetCache = new Dictionary<string, AssetReference>();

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

            var asset = AssetDatabase.LoadAssetAtPath<Object>(assetData.AssetPath);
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
        /// 异步加载资源（编辑器模式下直接同步加载）
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        /// <param characterName="onComplete">加载完成回调</param>
        public void LoadAssetAsync(AssetData assetData, Action<Object> onComplete)
        {
            var asset = LoadAsset(assetData);
            onComplete?.Invoke(asset);
        }

        /// <summary>
        /// 异步加载资源（泛型版本）
        /// </summary>
        /// <typeparam characterName="T">资源类型</typeparam>
        /// <param characterName="assetData">资源数据</param>
        /// <param characterName="onComplete">加载完成回调</param>
        public void LoadAssetAsync<T>(AssetData assetData, Action<T> onComplete) where T : Object
        {
            var asset = LoadAsset<T>(assetData);
            onComplete?.Invoke(asset);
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
                }
            }
        }

        /// <summary>
        /// 卸载所有资源
        /// </summary>
        public void UnloadAll()
        {
            assetCache.Clear();
            Resources.UnloadUnusedAssets();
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
            return assetData.AssetPath;
        }
    }
}
#endif
