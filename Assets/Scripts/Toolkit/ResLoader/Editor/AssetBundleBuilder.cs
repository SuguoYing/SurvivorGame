#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace ToolKit.ResLoader.Editor
{
    /// <summary>
    /// AssetBundle自动打包工具
    /// </summary>
    public static class AssetBundleBuilder
    {
        /// <summary>
        /// 默认资源根路径
        /// </summary>
        private const string DefaultBundlePath = "Assets/Bundles";

        /// <summary>
        /// 输出路径
        /// </summary>
        public static string OutputPath => Path.Combine(Application.streamingAssetsPath, "AssetBundles");

        /// <summary>
        /// 打包所有AssetBundle
        /// </summary>
        [MenuItem("Tools/AssetBundle/Build All AssetBundles")]
        public static void BuildAllAssetBundles()
        {
            BuildAssetBundles(DefaultBundlePath);
        }

        /// <summary>
        /// 打包指定路径下的AssetBundle
        /// </summary>
        /// <param name="sourcePath">源路径</param>
        /// <param name="targetPlatform">目标平台</param>
        public static void BuildAssetBundles(string sourcePath, BuildTarget targetPlatform = BuildTarget.StandaloneWindows64)
        {
            if (!Directory.Exists(sourcePath))
            {
                Debug.LogError($"Source path does not exist: {sourcePath}");
                return;
            }

            if (!Directory.Exists(OutputPath))
            {
                Directory.CreateDirectory(OutputPath);
            }

            ClearAssetBundleNames();
            SetAssetBundleNames(sourcePath);

            var builds = GetBuildMap();
            if (builds.Length == 0)
            {
                Debug.LogWarning("No AssetBundles to build.");
                return;
            }

            var manifest = BuildPipeline.BuildAssetBundles(
                OutputPath,
                builds,
                BuildAssetBundleOptions.ChunkBasedCompression,
                targetPlatform
            );

            if (manifest != null)
            {
                Debug.Log($"Successfully built {builds.Length} AssetBundles to {OutputPath}");
                AssetDatabase.Refresh();
            }
            else
            {
                Debug.LogError("Failed to build AssetBundles.");
            }
        }

        /// <summary>
        /// 清除所有AssetBundle名称
        /// </summary>
        [MenuItem("Tools/AssetBundle/Clear AssetBundle Names")]
        public static void ClearAssetBundleNames()
        {
            var assetBundleNames = AssetDatabase.GetAllAssetBundleNames();
            foreach (var name in assetBundleNames)
            {
                AssetDatabase.RemoveAssetBundleName(name, true);
            }
        }

        /// <summary>
        /// 设置AssetBundle名称
        /// </summary>
        /// <param name="sourcePath">源路径</param>
        public static void SetAssetBundleNames(string sourcePath)
        {
            var allFiles = Directory.GetFiles(sourcePath, "*.*", SearchOption.AllDirectories)
                .Where(f => !f.EndsWith(".meta"))
                .ToList();

            foreach (var filePath in allFiles)
            {
                var assetPath = filePath.Replace("\\", "/");
                var importer = AssetImporter.GetAtPath(assetPath);

                if (importer == null) continue;

                var relativePath = assetPath.Replace(sourcePath + "/", "");
                var bundleName = GetBundleName(relativePath);

                importer.assetBundleName = bundleName;
                importer.assetBundleVariant = "";
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }

        /// <summary>
        /// 获取Bundle名称
        /// </summary>
        private static string GetBundleName(string relativePath)
        {
            var directory = Path.GetDirectoryName(relativePath);
            if (string.IsNullOrEmpty(directory))
            {
                return relativePath.ToLower();
            }

            return directory.Replace("\\", "/").ToLower();
        }

        /// <summary>
        /// 获取构建映射
        /// </summary>
        private static AssetBundleBuild[] GetBuildMap()
        {
            var assetBundleNames = AssetDatabase.GetAllAssetBundleNames();
            var builds = new List<AssetBundleBuild>();

            foreach (var bundleName in assetBundleNames)
            {
                var assetPaths = AssetDatabase.GetAssetPathsFromAssetBundle(bundleName);
                if (assetPaths.Length == 0) continue;

                var build = new AssetBundleBuild
                {
                    assetBundleName = bundleName,
                    assetNames = assetPaths
                };

                builds.Add(build);
            }

            return builds.ToArray();
        }

        /// <summary>
        /// 打包场景
        /// </summary>
        [MenuItem("Tools/AssetBundle/Build Scene AssetBundles")]
        public static void BuildSceneAssetBundles()
        {
            BuildSceneAssetBundles(DefaultBundlePath);
        }

        /// <summary>
        /// 打包指定路径下的场景
        /// </summary>
        /// <param name="sourcePath">源路径</param>
        /// <param name="targetPlatform">目标平台</param>
        public static void BuildSceneAssetBundles(string sourcePath, BuildTarget targetPlatform = BuildTarget.StandaloneWindows64)
        {
            if (!Directory.Exists(sourcePath))
            {
                Debug.LogError($"Source path does not exist: {sourcePath}");
                return;
            }

            if (!Directory.Exists(OutputPath))
            {
                Directory.CreateDirectory(OutputPath);
            }

            var sceneFiles = Directory.GetFiles(sourcePath, "*.unity", SearchOption.AllDirectories);
            var scenePaths = new List<string>();

            foreach (var sceneFile in sceneFiles)
            {
                var assetPath = sceneFile.Replace("\\", "/");
                scenePaths.Add(assetPath);

                var relativePath = assetPath.Replace(sourcePath + "/", "");
                var bundleName = GetBundleName(relativePath) + ".scene";

                var importer = AssetImporter.GetAtPath(assetPath);
                if (importer != null)
                {
                    importer.assetBundleName = bundleName;
                }
            }

            if (scenePaths.Count == 0)
            {
                Debug.LogWarning("No scenes found to build.");
                return;
            }

            foreach (var scenePath in scenePaths)
            {
                var bundleName = AssetImporter.GetAtPath(scenePath)?.assetBundleName;
                if (string.IsNullOrEmpty(bundleName)) continue;

                var outputPath = Path.Combine(OutputPath, bundleName);
                var sceneBuilds = new[] { new AssetBundleBuild
                {
                    assetBundleName = bundleName,
                    assetNames = new[] { scenePath }
                }};

                BuildPipeline.BuildAssetBundles(
                    OutputPath,
                    sceneBuilds,
                    BuildAssetBundleOptions.ChunkBasedCompression,
                    targetPlatform
                );
            }

            Debug.Log($"Successfully built {scenePaths.Count} scene AssetBundles.");
            AssetDatabase.Refresh();
        }

        /// <summary>
        /// 清理输出目录
        /// </summary>
        [MenuItem("Tools/AssetBundle/Clear Output Directory")]
        public static void ClearOutputDirectory()
        {
            if (Directory.Exists(OutputPath))
            {
                Directory.Delete(OutputPath, true);
                Directory.CreateDirectory(OutputPath);
                Debug.Log("Output directory cleared.");
            }
        }

        /// <summary>
        /// 获取所有AssetBundle信息
        /// </summary>
        [MenuItem("Tools/AssetBundle/List All AssetBundles")]
        public static void ListAllAssetBundles()
        {
            var assetBundleNames = AssetDatabase.GetAllAssetBundleNames();
            Debug.Log($"Total AssetBundles: {assetBundleNames.Length}");

            foreach (var name in assetBundleNames)
            {
                var assetPaths = AssetDatabase.GetAssetPathsFromAssetBundle(name);
                Debug.Log($"Bundle: {name}, Assets: {assetPaths.Length}");
                foreach (var path in assetPaths)
                {
                    Debug.Log($"  - {path}");
                }
            }
        }

        /// <summary>
        /// 自动设置单个资源的AssetBundle名称
        /// </summary>
        /// <param name="assetPath">资源路径</param>
        /// <param name="bundleName">Bundle名称</param>
        public static void SetAssetBundleName(string assetPath, string bundleName)
        {
            var importer = AssetImporter.GetAtPath(assetPath);
            if (importer != null)
            {
                importer.assetBundleName = bundleName;
                importer.SaveAndReimport();
            }
        }

        /// <summary>
        /// 检查AssetBundle是否存在
        /// </summary>
        /// <param name="bundleName">Bundle名称</param>
        /// <returns>是否存在</returns>
        public static bool AssetBundleExists(string bundleName)
        {
            var bundlePath = Path.Combine(OutputPath, bundleName);
            return File.Exists(bundlePath);
        }

        /// <summary>
        /// 获取AssetBundle大小
        /// </summary>
        /// <param name="bundleName">Bundle名称</param>
        /// <returns>大小（字节）</returns>
        public static long GetAssetBundleSize(string bundleName)
        {
            var bundlePath = Path.Combine(OutputPath, bundleName);
            if (File.Exists(bundlePath))
            {
                var fileInfo = new FileInfo(bundlePath);
                return fileInfo.Length;
            }
            return 0;
        }
    }
}
#endif
