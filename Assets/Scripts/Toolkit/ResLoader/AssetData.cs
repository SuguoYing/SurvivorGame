 using UnityEngine;

namespace ToolKit.ResLoader
{
    /// <summary>
    /// 资源加载类型
    /// </summary>
    public enum AssetLoadType
    {
        /// <summary>
        /// 通过AssetBundle加载
        /// </summary>
        AssetBundle,
        /// <summary>
        /// 通过Resources加载
        /// </summary>
        Resources,
        /// <summary>
        /// 从网络加载
        /// </summary>
        Web,
        /// <summary>
        /// 从项目目录直接加载（仅编辑器模式）
        /// </summary>
        Editor
    }

    /// <summary>
    /// 资源数据类，用于存储资源的基本信息
    /// </summary>
    [System.Serializable]
    public class AssetData
    {
        /// <summary>
        /// 资源名称
        /// </summary>
        public string AssetName;

        /// <summary>
        /// 资源路径
        /// </summary>
        public string AssetPath;

        /// <summary>
        /// AssetBundle名称（仅AssetBundle加载方式使用）
        /// </summary>
        public string BundleName;

        /// <summary>
        /// 资源加载类型
        /// </summary>
        public AssetLoadType LoadType;

        /// <summary>
        /// 资源URL（仅Web加载方式使用）
        /// </summary>
        public string WebUrl;

        /// <summary>
        /// 构造函数
        /// </summary>
        public AssetData()
        {
            AssetName = string.Empty;
            AssetPath = string.Empty;
            BundleName = string.Empty;
            LoadType = AssetLoadType.AssetBundle;
            WebUrl = string.Empty;
        }

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param characterName="assetName">资源名称</param>
        /// <param characterName="assetPath">资源路径</param>
        /// <param characterName="loadType">加载类型</param>
        public AssetData(string assetName, string assetPath, AssetLoadType loadType = AssetLoadType.AssetBundle)
        {
            AssetName = assetName;
            AssetPath = assetPath;
            LoadType = loadType;
            BundleName = string.Empty;
            WebUrl = string.Empty;
        }

        /// <summary>
        /// 构造函数（AssetBundle加载方式）
        /// </summary>
        /// <param characterName="assetName">资源名称</param>
        /// <param characterName="bundleName">AssetBundle名称</param>
        /// <param characterName="assetPath">资源路径</param>
        public AssetData(string assetName, string bundleName, string assetPath)
        {
            AssetName = assetName;
            BundleName = bundleName;
            AssetPath = assetPath;
            LoadType = AssetLoadType.AssetBundle;
            WebUrl = string.Empty;
        }
    }
}
