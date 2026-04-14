using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using UnityEngine;
using UnityEngine.Networking;

namespace ToolKit.ResLoader
{
    /// <summary>
    /// 资源下载管理器，支持manifest对比和事件通知
    /// </summary>
    public class AssetDownloader : MonoBehaviour
    {
        private static AssetDownloader instance;

        public static AssetDownloader Instance
        {
            get
            {
                if (instance == null)
                {
                    var go = new GameObject("AssetDownloader");
                    instance = go.AddComponent<AssetDownloader>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }

        /// <summary>
        /// 本地manifest文件路径
        /// </summary>
        private string localManifestPath;

        /// <summary>
        /// 本地资源保存路径
        /// </summary>
        private string localResourcePath;

        /// <summary>
        /// 当前下载状态
        /// </summary>
        public DownloadState CurrentState { get; private set; } = DownloadState.Idle;

        /// <summary>
        /// 是否正在下载
        /// </summary>
        public bool IsDownloading => CurrentState == DownloadState.Downloading;

        /// <summary>
        /// 当前下载的文件列表
        /// </summary>
        private List<AssetManifestFile> downloadFiles = new List<AssetManifestFile>();

        /// <summary>
        /// 当前下载文件索引
        /// </summary>
        private int currentFileIndex = 0;

        /// <summary>
        /// 总下载字节数
        /// </summary>
        private long totalDownloadBytes = 0;

        /// <summary>
        /// 已下载字节数
        /// </summary>
        private long downloadedBytes = 0;

        /// <summary>
        /// 下载开始时间
        /// </summary>
        private DateTime downloadStartTime;

        /// <summary>
        /// 上次进度更新时间
        /// </summary>
        private DateTime lastProgressTime;

        /// <summary>
        /// 上次已下载字节数
        /// </summary>
        private long lastDownloadedBytes = 0;

        #region 事件定义

        /// <summary>
        /// 开始检查版本事件
        /// </summary>
        public event EventHandler<DownloadProgressEventArgs> OnCheckVersionStart;

        /// <summary>
        /// 版本检查完成事件
        /// </summary>
        public event EventHandler<DownloadProgressEventArgs> OnCheckVersionComplete;

        /// <summary>
        /// 下载开始事件
        /// </summary>
        public event EventHandler<DownloadProgressEventArgs> OnDownloadStart;

        /// <summary>
        /// 下载进度更新事件
        /// </summary>
        public event EventHandler<DownloadProgressEventArgs> OnDownloadProgress;

        /// <summary>
        /// 单个文件下载完成事件
        /// </summary>
        public event EventHandler<DownloadProgressEventArgs> OnFileDownloadComplete;

        /// <summary>
        /// 下载完成事件
        /// </summary>
        public event EventHandler<DownloadProgressEventArgs> OnDownloadComplete;

        /// <summary>
        /// 下载错误事件
        /// </summary>
        public event EventHandler<DownloadProgressEventArgs> OnDownloadError;

        /// <summary>
        /// 下载取消事件
        /// </summary>
        public event EventHandler<DownloadProgressEventArgs> OnDownloadCancelled;

        #endregion

        /// <summary>
        /// 初始化下载器
        /// </summary>
        /// <param characterName="manifestPath">本地manifest保存路径</param>
        /// <param characterName="resourcePath">本地资源保存路径</param>
        public void Initialize(string manifestPath = null, string resourcePath = null)
        {
            localManifestPath = manifestPath ?? Path.Combine(Application.persistentDataPath, "manifest.json");
            localResourcePath = resourcePath ?? Path.Combine(Application.persistentDataPath, "DownloadedAssets");

            if (!Directory.Exists(localResourcePath))
            {
                Directory.CreateDirectory(localResourcePath);
            }
        }

        private void Awake()
        {
            if (instance == null)
            {
                instance = this;
                DontDestroyOnLoad(gameObject);
                Initialize();
            }
            else if (instance != this)
            {
                Destroy(gameObject);
            }
        }

        /// <summary>
        /// 检查更新
        /// </summary>
        /// <param characterName="manifestUrl">远程manifest URL</param>
        /// <param characterName="onComplete">检查完成回调</param>
        public void CheckUpdate(string manifestUrl, Action<AssetManifest, bool> onComplete = null)
        {
            StartCoroutine(CheckUpdateCoroutine(manifestUrl, onComplete));
        }

        /// <summary>
        /// 检查更新协程
        /// </summary>
        private IEnumerator CheckUpdateCoroutine(string manifestUrl, Action<AssetManifest, bool> onComplete)
        {
            CurrentState = DownloadState.CheckingVersion;
            OnCheckVersionStart?.Invoke(this, new DownloadProgressEventArgs { State = DownloadState.CheckingVersion });

            var localManifest = LoadLocalManifest();
            AssetManifest remoteManifest = null;

            using (var request = UnityWebRequest.Get(manifestUrl))
            {
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    remoteManifest = AssetManifest.FromJson(request.downloadHandler.text);
                }
                else
                {
                    var error = $"Failed to download manifest: {request.error}";
                    Debug.LogError(error);
                    OnDownloadError?.Invoke(this, DownloadProgressEventArgs.CreateErrorEvent(error));
                    onComplete?.Invoke(null, false);
                    yield break;
                }
            }

            if (remoteManifest != null)
            {
                AssetManifest.CompareManifests(localManifest, remoteManifest);
                var needUpdate = remoteManifest.GetUpdateFileCount() > 0;

                var eventArgs = new DownloadProgressEventArgs
                {
                    State = DownloadState.CheckingVersion,
                    NeedUpdate = needUpdate,
                    NeedUpdateFileCount = remoteManifest.GetUpdateFileCount(),
                    TotalBytes = remoteManifest.GetUpdateSize()
                };
                OnCheckVersionComplete?.Invoke(this, eventArgs);

                onComplete?.Invoke(remoteManifest, needUpdate);
            }
            else
            {
                onComplete?.Invoke(null, false);
            }

            CurrentState = DownloadState.Idle;
        }

        /// <summary>
        /// 开始下载
        /// </summary>
        /// <param characterName="manifest">资源清单</param>
        public void StartDownload(AssetManifest manifest)
        {
            if (IsDownloading)
            {
                Debug.LogWarning("Download is already in progress.");
                return;
            }

            StartCoroutine(DownloadCoroutine(manifest));
        }

        /// <summary>
        /// 下载协程
        /// </summary>
        private IEnumerator DownloadCoroutine(AssetManifest manifest)
        {
            CurrentState = DownloadState.Downloading;
            downloadStartTime = DateTime.Now;
            lastProgressTime = downloadStartTime;
            lastDownloadedBytes = 0;

            downloadFiles.Clear();
            foreach (var file in manifest.files)
            {
                if (file.needUpdate)
                {
                    downloadFiles.Add(file);
                }
            }

            if (downloadFiles.Count == 0)
            {
                var completeArgs = DownloadProgressEventArgs.CreateCompleteEvent(0, 0);
                OnDownloadComplete?.Invoke(this, completeArgs);
                CurrentState = DownloadState.Completed;
                yield break;
            }

            totalDownloadBytes = manifest.GetUpdateSize();
            downloadedBytes = 0;
            currentFileIndex = 0;

            var startArgs = DownloadProgressEventArgs.CreateStartEvent(downloadFiles.Count, totalDownloadBytes);
            OnDownloadStart?.Invoke(this, startArgs);

            for (int i = 0; i < downloadFiles.Count; i++)
            {
                if (CurrentState == DownloadState.Cancelled)
                {
                    OnDownloadCancelled?.Invoke(this, new DownloadProgressEventArgs { State = DownloadState.Cancelled });
                    yield break;
                }

                currentFileIndex = i;
                var file = downloadFiles[i];

                yield return DownloadFile(manifest.baseUrl, file);

                var fileCompleteArgs = new DownloadProgressEventArgs
                {
                    State = DownloadState.Downloading,
                    FileName = file.path,
                    CurrentFileIndex = i + 1,
                    TotalFileCount = downloadFiles.Count,
                    FileProgress = 1f,
                    TotalProgress = (float)(i + 1) / downloadFiles.Count,
                    DownloadedBytes = downloadedBytes,
                    TotalBytes = totalDownloadBytes
                };
                OnFileDownloadComplete?.Invoke(this, fileCompleteArgs);
            }

            SaveManifest(manifest);

            var completeArgs2 = DownloadProgressEventArgs.CreateCompleteEvent(downloadFiles.Count, totalDownloadBytes);
            OnDownloadComplete?.Invoke(this, completeArgs2);
            CurrentState = DownloadState.Completed;
        }

        /// <summary>
        /// 下载单个文件
        /// </summary>
        private IEnumerator DownloadFile(string baseUrl, AssetManifestFile file)
        {
            var url = $"{baseUrl}/{file.path}";
            var localPath = Path.Combine(localResourcePath, file.path);
            var directory = Path.GetDirectoryName(localPath);

            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            using (var request = UnityWebRequest.Get(url))
            {
                var downloadHandler = new DownloadHandlerFile(localPath);
                request.downloadHandler = downloadHandler;

                var operation = request.SendWebRequest();

                while (!operation.isDone)
                {
                    if (CurrentState == DownloadState.Cancelled)
                    {
                        request.Abort();
                        yield break;
                    }

                    var fileProgress = request.downloadProgress;
                    var fileDownloaded = (long)(file.size * fileProgress);

                    UpdateProgress(file.path, fileProgress, fileDownloaded);

                    yield return null;
                }

                if (request.result == UnityWebRequest.Result.Success)
                {
                    downloadedBytes += file.size;

                    if (!VerifyFile(localPath, file.hash))
                    {
                        Debug.LogWarning($"File hash mismatch: {file.path}");
                    }
                }
                else
                {
                    var error = $"Failed to download {file.path}: {request.error}";
                    Debug.LogError(error);
                    OnDownloadError?.Invoke(this, DownloadProgressEventArgs.CreateErrorEvent(error));
                }
            }
        }

        /// <summary>
        /// 更新下载进度
        /// </summary>
        private void UpdateProgress(string fileName, float fileProgress, long fileDownloaded)
        {
            var now = DateTime.Now;
            var timeDiff = (now - lastProgressTime).TotalSeconds;

            float speed = 0;
            if (timeDiff > 0.1)
            {
                var bytesDiff = downloadedBytes + fileDownloaded - lastDownloadedBytes;
                speed = (float)(bytesDiff / timeDiff);
                lastProgressTime = now;
                lastDownloadedBytes = downloadedBytes + fileDownloaded;
            }

            var progressArgs = DownloadProgressEventArgs.CreateProgressEvent(
                fileName,
                currentFileIndex,
                downloadFiles.Count,
                fileProgress,
                downloadedBytes + fileDownloaded,
                totalDownloadBytes,
                speed
            );

            OnDownloadProgress?.Invoke(this, progressArgs);
        }

        /// <summary>
        /// 取消下载
        /// </summary>
        public void CancelDownload()
        {
            if (IsDownloading)
            {
                CurrentState = DownloadState.Cancelled;
            }
        }

        /// <summary>
        /// 加载本地manifest
        /// </summary>
        private AssetManifest LoadLocalManifest()
        {
            return AssetManifest.LoadFromFile(localManifestPath);
        }

        /// <summary>
        /// 保存manifest
        /// </summary>
        private void SaveManifest(AssetManifest manifest)
        {
            manifest.SaveToFile(localManifestPath);
        }

        /// <summary>
        /// 验证文件哈希
        /// </summary>
        private bool VerifyFile(string filePath, string expectedHash)
        {
            if (!File.Exists(filePath))
            {
                return false;
            }

            using (var md5 = MD5.Create())
            {
                using (var stream = File.OpenRead(filePath))
                {
                    var hashBytes = md5.ComputeHash(stream);
                    var hash = BitConverter.ToString(hashBytes).Replace("-", "").ToLowerInvariant();
                    return hash == expectedHash.ToLowerInvariant();
                }
            }
        }

        /// <summary>
        /// 计算文件MD5哈希
        /// </summary>
        public static string CalculateFileHash(string filePath)
        {
            if (!File.Exists(filePath))
            {
                return string.Empty;
            }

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
        /// 获取本地资源路径
        /// </summary>
        public string GetLocalResourcePath()
        {
            return localResourcePath;
        }

        /// <summary>
        /// 清理下载缓存
        /// </summary>
        public void ClearCache()
        {
            if (Directory.Exists(localResourcePath))
            {
                Directory.Delete(localResourcePath, true);
                Directory.CreateDirectory(localResourcePath);
            }

            if (File.Exists(localManifestPath))
            {
                File.Delete(localManifestPath);
            }
        }
    }
}
