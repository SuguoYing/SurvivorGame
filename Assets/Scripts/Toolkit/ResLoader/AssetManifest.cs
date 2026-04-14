using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace ToolKit.ResLoader
{
    /// <summary>
    /// 资源清单文件信息
    /// </summary>
    [Serializable]
    public class AssetManifestFile
    {
        /// <summary>
        /// 文件相对路径
        /// </summary>
        public string path;

        /// <summary>
        /// 文件MD5哈希值
        /// </summary>
        public string hash;

        /// <summary>
        /// 文件大小（字节）
        /// </summary>
        public long size;

        /// <summary>
        /// 文件版本号
        /// </summary>
        public int version;

        /// <summary>
        /// 是否需要更新
        /// </summary>
        public bool needUpdate;
    }

    /// <summary>
    /// 资源清单
    /// </summary>
    [Serializable]
    public class AssetManifest
    {
        /// <summary>
        /// 清单版本号
        /// </summary>
        public int version;

        /// <summary>
        /// 清单生成时间
        /// </summary>
        public long timestamp;

        /// <summary>
        /// 文件列表
        /// </summary>
        public List<AssetManifestFile> files = new List<AssetManifestFile>();

        /// <summary>
        /// 资源基础URL
        /// </summary>
        public string baseUrl;

        /// <summary>
        /// 添加文件信息
        /// </summary>
        public void AddFile(string path, string hash, long size, int version = 1)
        {
            files.Add(new AssetManifestFile
            {
                path = path,
                hash = hash,
                size = size,
                version = version,
                needUpdate = false
            });
        }

        /// <summary>
        /// 获取文件信息
        /// </summary>
        public AssetManifestFile GetFile(string path)
        {
            return files.Find(f => f.path == path);
        }

        /// <summary>
        /// 获取总大小
        /// </summary>
        public long GetTotalSize()
        {
            long total = 0;
            foreach (var file in files)
            {
                total += file.size;
            }
            return total;
        }

        /// <summary>
        /// 获取需要更新的文件总大小
        /// </summary>
        public long GetUpdateSize()
        {
            long total = 0;
            foreach (var file in files)
            {
                if (file.needUpdate)
                {
                    total += file.size;
                }
            }
            return total;
        }

        /// <summary>
        /// 获取需要更新的文件数量
        /// </summary>
        public int GetUpdateFileCount()
        {
            int count = 0;
            foreach (var file in files)
            {
                if (file.needUpdate)
                {
                    count++;
                }
            }
            return count;
        }

        /// <summary>
        /// 序列化为JSON
        /// </summary>
        public string ToJson()
        {
            return JsonUtility.ToJson(this, true);
        }

        /// <summary>
        /// 从JSON反序列化
        /// </summary>
        public static AssetManifest FromJson(string json)
        {
            try
            {
                return JsonUtility.FromJson<AssetManifest>(json);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to parse manifest: {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// 保存到文件
        /// </summary>
        public void SaveToFile(string filePath)
        {
            var directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            File.WriteAllText(filePath, ToJson());
        }

        /// <summary>
        /// 从文件加载
        /// </summary>
        public static AssetManifest LoadFromFile(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return null;
            }

            try
            {
                var json = File.ReadAllText(filePath);
                return FromJson(json);
            }
            catch (Exception e)
            {
                Debug.LogError($"Failed to load manifest from {filePath}: {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// 对比两个清单，标记需要更新的文件
        /// </summary>
        public static void CompareManifests(AssetManifest local, AssetManifest remote)
        {
            if (local == null || remote == null)
            {
                return;
            }

            var localDict = new Dictionary<string, AssetManifestFile>();
            foreach (var file in local.files)
            {
                localDict[file.path] = file;
            }

            foreach (var remoteFile in remote.files)
            {
                if (localDict.TryGetValue(remoteFile.path, out var localFile))
                {
                    remoteFile.needUpdate = 
                        localFile.hash != remoteFile.hash || 
                        localFile.version < remoteFile.version;
                }
                else
                {
                    remoteFile.needUpdate = true;
                }
            }
        }
    }
}
