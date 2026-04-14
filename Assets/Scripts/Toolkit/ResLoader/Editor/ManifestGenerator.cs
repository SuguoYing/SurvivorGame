#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using UnityEditor;
using UnityEngine;

namespace ToolKit.ResLoader.Editor
{
    /// <summary>
    /// Manifest生成工具
    /// </summary>
    public static class ManifestGenerator
    {
        /// <summary>
        /// 生成AssetBundle的manifest文件
        /// </summary>
        [MenuItem("Tools/AssetBundle/Generate Manifest")]
        public static void GenerateAssetBundleManifest()
        {
            var bundlePath = AssetBundleBuilder.OutputPath;
            GenerateManifest(bundlePath, "manifest.json");
        }

        /// <summary>
        /// 生成指定目录的manifest文件
        /// </summary>
        /// <param characterName="directoryPath">目录路径</param>
        /// <param characterName="outputFileName">输出文件名</param>
        public static void GenerateManifest(string directoryPath, string outputFileName = "manifest.json")
        {
            if (!Directory.Exists(directoryPath))
            {
                Debug.LogError($"Directory not found: {directoryPath}");
                return;
            }

            var manifest = new AssetManifest
            {
                version = 1,
                timestamp = DateTimeOffset.UtcNow.ToUnixTimeSeconds(),
                baseUrl = ""
            };

            var files = Directory.GetFiles(directoryPath, "*.*", SearchOption.AllDirectories);

            int processedCount = 0;
            foreach (var filePath in files)
            {
                if (filePath.EndsWith(".meta") || filePath.EndsWith(".manifest"))
                {
                    continue;
                }

                var relativePath = filePath.Substring(directoryPath.Length + 1).Replace("\\", "/");
                var hash = CalculateFileHash(filePath);
                var fileInfo = new FileInfo(filePath);

                manifest.AddFile(relativePath, hash, fileInfo.Length);

                processedCount++;
                if (processedCount % 10 == 0)
                {
                    EditorUtility.DisplayProgressBar(
                        "Generating Manifest",
                        $"Processing: {relativePath}",
                        (float)processedCount / files.Length
                    );
                }
            }

            EditorUtility.ClearProgressBar();

            var outputPath = Path.Combine(directoryPath, outputFileName);
            manifest.SaveToFile(outputPath);

            Debug.Log($"Manifest generated: {outputPath}");
            Debug.Log($"Total files: {manifest.files.Count}");
            Debug.Log($"Total size: {FormatFileSize(manifest.GetTotalSize())}");

            AssetDatabase.Refresh();
        }

        /// <summary>
        /// 计算文件MD5哈希
        /// </summary>
        private static string CalculateFileHash(string filePath)
        {
            using (var md5 = MD5.Create())
            {
                using (var stream = File.OpenRead(filePath))
                {
                    var hashBytes = md5.ComputeHash(stream);
                    return BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
                }
            }
        }

        /// <summary>
        /// 格式化文件大小
        /// </summary>
        private static string FormatFileSize(long bytes)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            int order = 0;
            double size = bytes;

            while (size >= 1024 && order < sizes.Length - 1)
            {
                order++;
                size = size / 1024;
            }

            return $"{size:0.##} {sizes[order]}";
        }

        /// <summary>
        /// 对比两个manifest文件
        /// </summary>
        [MenuItem("Tools/AssetBundle/Compare Manifests")]
        public static void CompareManifests()
        {
            var path1 = EditorUtility.OpenFilePanel("Select First Manifest", "", "json");
            if (string.IsNullOrEmpty(path1)) return;

            var path2 = EditorUtility.OpenFilePanel("Select Second Manifest", "", "json");
            if (string.IsNullOrEmpty(path2)) return;

            var manifest1 = AssetManifest.LoadFromFile(path1);
            var manifest2 = AssetManifest.LoadFromFile(path2);

            if (manifest1 == null || manifest2 == null)
            {
                Debug.LogError("Failed to load manifests.");
                return;
            }

            AssetManifest.CompareManifests(manifest1, manifest2);

            var updateCount = manifest2.GetUpdateFileCount();
            var updateSize = manifest2.GetUpdateSize();

            Debug.Log($"Comparison Result:");
            Debug.Log($"- Manifest 1 Version: {manifest1.version}, Files: {manifest1.files.Count}");
            Debug.Log($"- Manifest 2 Version: {manifest2.version}, Files: {manifest2.files.Count}");
            Debug.Log($"- Need Update: {updateCount} files, {FormatFileSize(updateSize)}");

            foreach (var file in manifest2.files)
            {
                if (file.needUpdate)
                {
                    Debug.Log($"  - {file.path} ({FormatFileSize(file.size)})");
                }
            }
        }

        /// <summary>
        /// 上传manifest到服务器（示例）
        /// </summary>
        [MenuItem("Tools/AssetBundle/Upload Manifest (Example)")]
        public static void UploadManifestExample()
        {
            Debug.Log("Upload functionality needs to be implemented based on your server API.");
            Debug.Log("You can use UnityWebRequest or a custom FTP/S3 client to upload files.");
        }
    }
}
#endif
