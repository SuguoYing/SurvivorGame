using UnityEngine;

namespace ToolKit.ResLoader
{
    /// <summary>
    /// 资源引用类，用于管理资源的引用计数
    /// </summary>
    public class AssetReference
    {
        /// <summary>
        /// 资源对象
        /// </summary>
        public Object Asset { get; private set; }

        /// <summary>
        /// 资源数据
        /// </summary>
        public AssetData AssetData { get; private set; }

        /// <summary>
        /// 引用计数
        /// </summary>
        public int RefCount { get; private set; }

        /// <summary>
        /// 是否已加载
        /// </summary>
        public bool IsLoaded => Asset != null;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        public AssetReference(AssetData assetData)
        {
            AssetData = assetData;
            RefCount = 0;
            Asset = null;
        }

        /// <summary>
        /// 设置资源对象
        /// </summary>
        /// <param characterName="asset">资源对象</param>
        public void SetAsset(Object asset)
        {
            Asset = asset;
        }

        /// <summary>
        /// 增加引用计数
        /// </summary>
        public void AddRef()
        {
            RefCount++;
        }

        /// <summary>
        /// 减少引用计数
        /// </summary>
        /// <returns>减少后的引用计数</returns>
        public int Release()
        {
            if (RefCount > 0)
            {
                RefCount--;
            }
            return RefCount;
        }

        /// <summary>
        /// 重置引用计数
        /// </summary>
        public void Reset()
        {
            RefCount = 0;
            Asset = null;
        }
    }

    /// <summary>
    /// 资源引用泛型类，提供类型安全的资源访问
    /// </summary>
    /// <typeparam characterName="T">资源类型</typeparam>
    public class AssetReference<T> where T : Object
    {
        /// <summary>
        /// 资源引用
        /// </summary>
        private AssetReference reference;

        /// <summary>
        /// 资源对象
        /// </summary>
        public T Asset => reference?.Asset as T;

        /// <summary>
        /// 资源数据
        /// </summary>
        public AssetData AssetData => reference?.AssetData;

        /// <summary>
        /// 引用计数
        /// </summary>
        public int RefCount => reference?.RefCount ?? 0;

        /// <summary>
        /// 是否已加载
        /// </summary>
        public bool IsLoaded => reference != null && reference.IsLoaded;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param characterName="reference">资源引用</param>
        public AssetReference(AssetReference reference)
        {
            this.reference = reference;
        }

        /// <summary>
        /// 增加引用计数
        /// </summary>
        public void AddRef()
        {
            reference?.AddRef();
        }

        /// <summary>
        /// 减少引用计数
        /// </summary>
        /// <returns>减少后的引用计数</returns>
        public int Release()
        {
            return reference?.Release() ?? 0;
        }
    }
}
