using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.Networking;
using Object = UnityEngine.Object;
namespace ToolKit.ResLoader
{
    /// <summary>
    /// 网络资源加载器，从网络环境加载资源
    /// </summary>
    public class WebResLoader : IResLoader
    {
        /// <summary>
        /// 资源缓存字典
        /// </summary>
        private Dictionary<string, AssetReference> assetCache = new Dictionary<string, AssetReference>();

        /// <summary>
        /// 本地缓存路径
        /// </summary>
        private string cachePath;

        /// <summary>
        /// 是否使用本地缓存
        /// </summary>
        private bool useCache;

        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param characterName="useCache">是否使用本地缓存</param>
        public WebResLoader(bool useCache = true)
        {
            this.useCache = useCache;
            cachePath = Path.Combine(Application.persistentDataPath, "WebCache");
            if (!Directory.Exists(cachePath))
            {
                Directory.CreateDirectory(cachePath);
            }
        }

        /// <summary>
        /// 同步加载资源（网络资源不支持同步加载）
        /// </summary>
        /// <param characterName="assetData">资源数据</param>
        /// <returns>资源对象</returns>
        public Object LoadAsset(AssetData assetData)
        {
            Debug.LogWarning("WebResLoader does not support synchronous loading. Use LoadAssetAsync instead.");
            return null;
        }

        /// <summary>
        /// 同步加载资源（泛型版本，网络资源不支持同步加载）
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

            if (useCache && TryLoadFromCache(assetData, out var cachedAsset))
            {
                reference = new AssetReference(assetData);
                reference.SetAsset(cachedAsset);
                reference.AddRef();
                assetCache[key] = reference;
                onComplete?.Invoke(cachedAsset);
                return;
            }

            LoadFromWeb(assetData, onComplete);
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
        /// 从网络加载资源
        /// </summary>
        private void LoadFromWeb(AssetData assetData, Action<Object> onComplete)
        {
            var key = GetCacheKey(assetData);
            var url = string.IsNullOrEmpty(assetData.WebUrl) ? assetData.AssetPath : assetData.WebUrl;

            var mono = WebResLoaderMono.Instance;
            mono.StartCoroutine(LoadFromWebCoroutine(url, assetData, onComplete));
        }

        /// <summary>
        /// 从网络加载资源协程
        /// </summary>
        private IEnumerator LoadFromWebCoroutine(string url, AssetData assetData, Action<Object> onComplete)
        {
            using (var request = UnityWebRequest.Get(url))
            {
                yield return request.SendWebRequest();

                if (request.result == UnityWebRequest.Result.Success)
                {
                    var data = request.downloadHandler.data;
                    var asset = ProcessDownloadedData(assetData, data);

                    if (asset != null)
                    {
                        var key = GetCacheKey(assetData);
                        var reference = new AssetReference(assetData);
                        reference.SetAsset(asset);
                        reference.AddRef();
                        assetCache[key] = reference;

                        if (useCache)
                        {
                            SaveToCache(assetData, data);
                        }
                    }

                    onComplete?.Invoke(asset);
                }
                else
                {
                    Debug.LogError($"Failed to load asset from web: {url}, Error: {request.error}");
                    onComplete?.Invoke(null);
                }
            }
        }

        /// <summary>
        /// 处理下载的数据
        /// </summary>
        private Object ProcessDownloadedData(AssetData assetData, byte[] data)
        {
            var extension = Path.GetExtension(assetData.AssetName).ToLower();

            switch (extension)
            {
                case ".png":
                case ".jpg":
                case ".jpeg":
                    return LoadTexture(data);
                case ".txt":
                case ".json":
                case ".xml":
                    return LoadTextAsset(data);
                case ".mp3":
                case ".wav":
                case ".ogg":
                    return LoadAudioClip(data, assetData.AssetName);
                case ".assetbundle":
                    return LoadAssetBundle(data, assetData.AssetName);
                default:
                    return LoadRawData(data, assetData.AssetName);
            }
        }

        /// <summary>
        /// 加载纹理
        /// </summary>
        private Texture2D LoadTexture(byte[] data)
        {
            var texture = new Texture2D(2, 2);
            texture.LoadImage(data);
            return texture;
        }

        /// <summary>
        /// 加载文本资源
        /// </summary>
        private TextAsset LoadTextAsset(byte[] data)
        {
            var text = System.Text.Encoding.UTF8.GetString(data);
            return new TextAsset(text);
        }

        /// <summary>
        /// 加载音频片段
        /// </summary>
        private AudioClip LoadAudioClip(byte[] data, string name)
        {
            var extension = Path.GetExtension(name).ToLower();
            AudioType audioType = AudioType.UNKNOWN;

            switch (extension)
            {
                case ".mp3":
                    audioType = AudioType.MPEG;
                    break;
                case ".wav":
                    audioType = AudioType.WAV;
                    break;
                case ".ogg":
                    audioType = AudioType.OGGVORBIS;
                    break;
            }

            var tempPath = Path.Combine(cachePath, $"temp_{name}");
            File.WriteAllBytes(tempPath, data);

            var request = UnityWebRequestMultimedia.GetAudioClip($"file://{tempPath}", audioType);
            request.SendWebRequest();

            while (!request.isDone)
            {
                System.Threading.Thread.Sleep(10);
            }

            if (request.result == UnityWebRequest.Result.Success)
            {
                var clip = DownloadHandlerAudioClip.GetContent(request);
                File.Delete(tempPath);
                return clip;
            }

            File.Delete(tempPath);
            return null;
        }

        /// <summary>
        /// 加载AssetBundle
        /// </summary>
        private AssetBundle LoadAssetBundle(byte[] data, string name)
        {
            return AssetBundle.LoadFromMemory(data);
        }

        /// <summary>
        /// 加载原始数据
        /// </summary>
        private Object LoadRawData(byte[] data, string name)
        {
            return new TextAsset(System.Convert.ToBase64String(data));
        }

        /// <summary>
        /// 尝试从缓存加载
        /// </summary>
        private bool TryLoadFromCache(AssetData assetData, out Object asset)
        {
            asset = null;
            var cacheFilePath = GetCacheFilePath(assetData);

            if (!File.Exists(cacheFilePath)) return false;

            var data = File.ReadAllBytes(cacheFilePath);
            asset = ProcessDownloadedData(assetData, data);
            return asset != null;
        }

        /// <summary>
        /// 保存到缓存
        /// </summary>
        private void SaveToCache(AssetData assetData, byte[] data)
        {
            var cacheFilePath = GetCacheFilePath(assetData);
            File.WriteAllBytes(cacheFilePath, data);
        }

        /// <summary>
        /// 获取缓存文件路径
        /// </summary>
        private string GetCacheFilePath(AssetData assetData)
        {
            var key = GetCacheKey(assetData);
            var hash = key.GetHashCode().ToString("x");
            return Path.Combine(cachePath, hash);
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
                    if (reference.Asset != null)
                    {
                        if (reference.Asset is Texture2D texture)
                        {
                            UnityEngine.Object.Destroy(texture);
                        }
                        else if (reference.Asset is AudioClip clip)
                        {
                            UnityEngine.Object.Destroy(clip);
                        }
                        else if (reference.Asset is AssetBundle bundle)
                        {
                            bundle.Unload(true);
                        }
                    }
                    assetCache.Remove(key);
                }
            }
        }

        /// <summary>
        /// 卸载所有资源
        /// </summary>
        public void UnloadAll()
        {
            foreach (var reference in assetCache.Values)
            {
                if (reference.Asset != null)
                {
                    if (reference.Asset is Texture2D texture)
                    {
                        UnityEngine.Object.Destroy(texture);
                    }
                    else if (reference.Asset is AudioClip clip)
                    {
                        UnityEngine.Object.Destroy(clip);
                    }
                    else if (reference.Asset is AssetBundle bundle)
                    {
                        bundle.Unload(true);
                    }
                }
            }
            assetCache.Clear();
        }

        /// <summary>
        /// 清除本地缓存
        /// </summary>
        public void ClearCache()
        {
            if (Directory.Exists(cachePath))
            {
                Directory.Delete(cachePath, true);
                Directory.CreateDirectory(cachePath);
            }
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
            return string.IsNullOrEmpty(assetData.WebUrl) ? assetData.AssetPath : assetData.WebUrl;
        }
    }

    /// <summary>
    /// WebResLoader辅助MonoBehaviour
    /// </summary>
    internal class WebResLoaderMono : MonoBehaviour
    {
        private static WebResLoaderMono instance;

        public static WebResLoaderMono Instance
        {
            get
            {
                if (instance == null)
                {
                    var go = new GameObject("WebResLoaderMono");
                    instance = go.AddComponent<WebResLoaderMono>();
                    DontDestroyOnLoad(go);
                }
                return instance;
            }
        }
    }
}
