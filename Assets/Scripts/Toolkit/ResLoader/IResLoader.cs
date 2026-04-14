
using System;
using UnityEngine;
using Object = UnityEngine.Object;
namespace ToolKit.ResLoader
{
    /// <summary>
    /// 资源加载器接口，定义了资源加载的基本方法
    /// </summary>
    public interface IResLoader
    {
        /// <summary>
        /// 同步加载资源
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        /// <returns>资源对象</returns>
        Object LoadAsset(AssetData assetData);

        /// <summary>
        /// 同步加载资源（泛型版本）
        /// </summary>
        /// <typeparam characterName="T">资源类型</typeparam>
        /// <param characterName="assetData">资源数据</param>
        /// <returns>资源对象</returns>
        T LoadAsset<T>(AssetData assetData) where T : Object;

        /// <summary>
        /// 异步加载资源
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        /// <param characterName="onComplete">加载完成回调</param>
        void LoadAssetAsync(AssetData assetData, Action<Object> onComplete);

        /// <summary>
        /// 异步加载资源（泛型版本）
        /// </summary>
        /// <typeparam characterName="T">资源类型</typeparam>
        /// <param characterName="assetData">资源数据</param>
        /// <param characterName="onComplete">加载完成回调</param>
        void LoadAssetAsync<T>(AssetData assetData, Action<T> onComplete) where T : Object;

        /// <summary>
        /// 卸载资源
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        void UnloadAsset(AssetData assetData);

        /// <summary>
        /// 卸载所有资源
        /// </summary>
        void UnloadAll();

        /// <summary>
        /// 获取资源引用
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        /// <returns>资源引用</returns>
        AssetReference GetAssetReference(AssetData assetData);

        /// <summary>
        /// 检查资源是否已加载
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        /// <returns>是否已加载</returns>
        bool IsAssetLoaded(AssetData assetData);
    }
}
