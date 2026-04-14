using System;
using System.Collections;
using DG.Tweening;
using ToolKit.EventSystem;
using ToolKit.Singleton;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ToolKit.SceneLoad
{
    /// <summary>
    /// 场景加载模式
    /// </summary>
    public enum SceneLoadMode
    {
        Single,         // 替换当前场景
        Additive,       // 叠加场景
        AdditiveAsync   // 异步叠加场景
    }

    /// <summary>
    /// 场景加载事件数据
    /// </summary>
    public class SceneLoadEvent : GameEventBase
    {
        public string SceneName { get; set; }
        public int SceneIndex { get; set; }
        public SceneLoadMode LoadMode { get; set; }
        public float Progress { get; set; }
        public bool IsSuccess { get; set; }
        public string ErrorMessage { get; set; }

        public SceneLoadEvent(string sceneName, SceneLoadMode mode)
        {
            SceneName = sceneName;
            LoadMode = mode;
        }
    }

    /// <summary>
    /// 场景加载超时事件
    /// </summary>
    public class SceneLoadTimeoutEvent : GameEventBase
    {
        public string SceneName { get; set; }
        public float Timeout { get; set; }

        public SceneLoadTimeoutEvent(string sceneName, float timeout)
        {
            SceneName = sceneName;
            Timeout = timeout;
        }
    }
/// <summary>
    /// 轻量级场景加载管理器
    /// 支持单场景/多场景加载、LoadingScreen 显示、异步加载进度
    /// 配合 EventManager 发布场景加载相关事件
    /// </summary>
    public class SceneLoadManager : PersistentSingleton<SceneLoadManager>
    {
        #region 事件定义

        /// <summary>
        /// 场景加载开始事件
        /// </summary>
        public event Action<string, SceneLoadMode> OnSceneLoadStart;

        /// <summary>
        /// 场景加载进度更新事件
        /// </summary>
        public event Action<string, float> OnSceneLoadProgress;

        /// <summary>
        /// 场景加载完成事件
        /// </summary>
        public event Action<string, bool, string> OnSceneLoadComplete;

        #endregion

        #region 序列化字段

        [Header("Loading Screen 设置")]
        [SerializeField] private string loadingSceneName = "Loading Screen";  // Loading 场景名称
        [SerializeField] private float minLoadingTime = 2f;                // 最小 Loading 显示时间（避免闪烁）

        [Header("超时设置")]
        [SerializeField] private float loadTimeout = 30f;                   // 加载超时时间（秒）
        [SerializeField] private bool enableTimeout = true;                 // 是否启用超时

        #endregion

        #region 私有字段

        private bool isLoading = false;
        private bool isLoadingSceneActive = false;
        private int currentSceneCount = 0;

        #endregion

        #region Unity 生命周期

        protected override void Awake()
        {
            base.Awake();
            InitializeLoadingScreen();
        }

        #endregion

        #region 初始化方法

        /// <summary>
        /// 初始化（可选：预加载 Loading 场景）
        /// </summary>
        private void InitializeLoadingScreen()
        {
            // Loading 场景会在需要时动态加载
            // 不需要在初始化时加载
        }

        #endregion

        #region 核心加载方法

        /// <summary>
        /// 加载场景（单场景模式）
        /// </summary>
        /// <param name="sceneName">场景名称</param>
        /// <param name="useLoadingScreen">是否显示 Loading 界面</param>
        /// <param name="withFade">是否使用淡入淡出效果</param>
        public void LoadScene(string sceneName, bool useLoadingScreen = true, bool withFade = true)
        {
            StartCoroutine(LoadSceneCoroutine(sceneName, SceneLoadMode.Single, useLoadingScreen, withFade));
        }

        /// <summary>
        /// 加载场景（异步）
        /// </summary>
        /// <param name="sceneName">场景名称</param>
        /// <param name="onComplete">加载完成回调</param>
        /// <param name="useLoadingScreen">是否显示 Loading 界面</param>
        /// <param name="withFade">是否使用淡入淡出效果</param>
        public void LoadSceneAsync(string sceneName, Action<bool> onComplete = null, bool useLoadingScreen = true, bool withFade = true)
        {
            StartCoroutine(LoadSceneAsyncCoroutine(sceneName, SceneLoadMode.Single, useLoadingScreen, withFade, onComplete));
        }

        /// <summary>
        /// 叠加场景
        /// </summary>
        /// <param name="sceneName">场景名称</param>
        /// <param name="useLoadingScreen">是否显示 Loading 界面</param>
        public void AddScene(string sceneName, bool useLoadingScreen = false)
        {
            StartCoroutine(LoadSceneCoroutine(sceneName, SceneLoadMode.Additive, useLoadingScreen, false));
        }

        /// <summary>
        /// 叠加场景（异步）
        /// </summary>
        /// <param name="sceneName">场景名称</param>
        /// <param name="onComplete">加载完成回调</param>
        public void AddSceneAsync(string sceneName, Action<bool> onComplete = null)
        {
            StartCoroutine(LoadSceneAsyncCoroutine(sceneName, SceneLoadMode.Additive, false, false, onComplete));
        }

        /// <summary>
        /// 卸载场景
        /// </summary>
        /// <param name="sceneName">场景名称</param>
        public void UnloadScene(string sceneName)
        {
            StartCoroutine(UnloadSceneCoroutine(sceneName));
        }

        /// <summary>
        /// 卸载所有叠加场景（保留第一个场景）
        /// </summary>
        public void UnloadAllAdditiveScenes()
        {
            StartCoroutine(UnloadAllAdditiveScenesCoroutine());
        }

        #endregion

        #region 协程方法

        /// <summary>
        /// 加载场景协程
        /// </summary>
        private IEnumerator LoadSceneCoroutine(string sceneName, SceneLoadMode mode, bool useLoadingScreen, bool withFade)
        {
            yield return StartLoadSceneInternal(sceneName, mode, useLoadingScreen, withFade);
        }

        /// <summary>
        /// 异步加载场景协程
        /// </summary>
        private IEnumerator LoadSceneAsyncCoroutine(string sceneName, SceneLoadMode mode, bool useLoadingScreen, bool withFade, Action<bool> onComplete)
        {
            yield return StartLoadSceneInternal(sceneName, mode, useLoadingScreen, withFade);
            // onComplete?.Invoke(success);
        }

        /// <summary>
        /// 加载场景核心逻辑
        /// </summary>
        private IEnumerator StartLoadSceneInternal(string sceneName, SceneLoadMode mode, bool useLoadingScreen, bool withFade)
        {
            if (isLoading)
            {
                Debug.LogWarning($"[SceneLoadManager] 正在加载场景，请等待：{sceneName}");
                yield break;
            }

            isLoading = true;
            float startTime = Time.time;
            bool success = false;
            string errorMessage = null;

            // 发布事件：加载开始
            PublishSceneLoadEvent(sceneName, mode, 0f, true, null);
            OnSceneLoadStart?.Invoke(sceneName, mode);

            // 显示 Loading 场景
            if (useLoadingScreen && !string.IsNullOrEmpty(loadingSceneName))
            {
                yield return ShowLoadingScene();
            }

            // 执行加载（将协程拆分为多个步骤，避免 try-catch 中包含 yield return）
            AsyncOperation asyncLoad = null;

            // 步骤 1：准备加载
            if (mode == SceneLoadMode.Single)
            {
                // 单场景模式：先卸载所有场景（除了 Loading 场景）
                yield return UnloadAllScenesExcept(loadingSceneName);
                Resources.UnloadUnusedAssets();
            }

            // 步骤 2：开始加载（在 try 块外创建 AsyncOperation）
            try
            {
                if (mode == SceneLoadMode.Single)
                {
                    asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Single);
                    asyncLoad.allowSceneActivation = true;
                }
                else if (mode == SceneLoadMode.Additive || mode == SceneLoadMode.AdditiveAsync)
                {
                    asyncLoad = SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
                }
            }
            catch (Exception ex)
            {
                errorMessage = ex.Message;
                success = false;
            }

            // 步骤 3：等待加载完成（带超时检查）
            if (asyncLoad != null && string.IsNullOrEmpty(errorMessage))
            {
                float loadStartTime = Time.time;
                bool loadError = false;
                string loadErrorMessage = null;

                while (!asyncLoad.isDone)
                {
                    // 检查超时
                    if (enableTimeout && (Time.time - loadStartTime) > loadTimeout)
                    {
                        loadError = true;
                        loadErrorMessage = $"场景加载超时：{sceneName}, 超时时间：{loadTimeout}秒";
                        
                        // 发布超时事件
                        if (EventManager.HasInstance)
                        {
                            EventManager.Instance.Publish(new SceneLoadTimeoutEvent(sceneName, loadTimeout));
                        }
                        break;
                    }

                    float progress = Mathf.Clamp01(asyncLoad.progress / 0.9f);
                    
                    // 更新 Loading 进度（通过 EventManager 通知 Loading 场景）
                    if (useLoadingScreen)
                    {
                        UpdateLoadingProgress(progress);
                    }

                    // 发布进度事件
                    OnSceneLoadProgress?.Invoke(sceneName, progress);
                    PublishSceneLoadEvent(sceneName, mode, progress, true, null);

                    if (asyncLoad.progress >= 0.9f)
                    {
                        yield return new WaitForSeconds(0.1f);
                        break;
                    }
                    yield return null;
                }

                if (!loadError)
                {
                    success = true;
                    currentSceneCount = SceneManager.sceneCount;
                }
                else
                {
                    errorMessage = loadErrorMessage;
                    success = false;
                }
            }
            else if (!string.IsNullOrEmpty(errorMessage))
            {
                success = false;
            }

            // 如果加载失败，清理并返回
            if (!success)
            {
                Debug.LogError($"[SceneLoadManager] 加载场景失败：{sceneName}, 错误：{errorMessage}");
                
                // 发布失败事件
                PublishSceneLoadEvent(sceneName, mode, 0f, false, errorMessage);
                OnSceneLoadComplete?.Invoke(sceneName, false, errorMessage);
                
                // 清理 Loading 场景
                if (useLoadingScreen && isLoadingSceneActive)
                {
                    yield return HideLoadingScene();
                }
                
                isLoading = false;
                yield break;
            }

            // 确保最小 Loading 时间
            float elapsedTime = Time.time - startTime;
            if (useLoadingScreen && elapsedTime < minLoadingTime)
            {
                yield return new WaitForSeconds(minLoadingTime - elapsedTime);
            }

            // 隐藏 Loading 场景
            if (useLoadingScreen && !string.IsNullOrEmpty(loadingSceneName))
            {
                yield return HideLoadingScene();
            }
            // 发布事件：加载完成
            PublishSceneLoadEvent(sceneName, mode, 1f, success, errorMessage);
            OnSceneLoadComplete?.Invoke(sceneName, success, errorMessage);

            isLoading = false;
        }

        /// <summary>
        /// 卸载场景协程
        /// </summary>
        private IEnumerator UnloadSceneCoroutine(string sceneName)
        {
            AsyncOperation asyncUnload = SceneManager.UnloadSceneAsync(sceneName);
            
            if (asyncUnload != null)
            {
                while (!asyncUnload.isDone)
                {
                    yield return null;
                }
            }

            Resources.UnloadUnusedAssets();
            currentSceneCount = SceneManager.sceneCount;
        }

        /// <summary>
        /// 卸载所有叠加场景协程
        /// </summary>
        private IEnumerator UnloadAllAdditiveScenesCoroutine()
        {
            for (int i = SceneManager.sceneCount - 1; i > 0; i--)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.IsValid() && scene.isLoaded)
                {
                    yield return SceneManager.UnloadSceneAsync(scene);
                }
            }

            Resources.UnloadUnusedAssets();
            currentSceneCount = SceneManager.sceneCount;
        }

        #endregion

        #region Loading 场景管理

        /// <summary>
        /// 显示 Loading 场景
        /// </summary>
        private IEnumerator ShowLoadingScene()
        {
            if (isLoadingSceneActive)
            {
                yield break;
            }

            // 异步加载 Loading 场景
            if (!string.IsNullOrEmpty(loadingSceneName))
            {
                AsyncOperation loadOp = SceneManager.LoadSceneAsync(loadingSceneName, LoadSceneMode.Additive);
                
                while (!loadOp.isDone)
                {
                    yield return null;
                }

                isLoadingSceneActive = true;
                
                // 设置 Loading 场景为激活场景
                Scene loadingScene = SceneManager.GetSceneByName(loadingSceneName);
                if (loadingScene.IsValid())
                {
                    SceneManager.SetActiveScene(loadingScene);
                }
            }
        }

        /// <summary>
        /// 隐藏 Loading 场景
        /// </summary>
        private IEnumerator HideLoadingScene()
        {
            if (!isLoadingSceneActive)
            {
                yield break;
            }

            // 卸载 Loading 场景
            if (!string.IsNullOrEmpty(loadingSceneName))
            {
                Scene loadingScene = SceneManager.GetSceneByName(loadingSceneName);
                if (loadingScene.IsValid())
                {
                    AsyncOperation unloadOp = SceneManager.UnloadSceneAsync(loadingSceneName);
                    
                    while (!unloadOp.isDone)
                    {
                        yield return null;
                    }
                }

                isLoadingSceneActive = false;
            }
        }

        /// <summary>
        /// 卸载所有场景（除了指定场景）
        /// </summary>
        private IEnumerator UnloadAllScenesExcept(string exceptSceneName)
        {
            for (int i = SceneManager.sceneCount - 1; i >= 0; i--)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (scene.IsValid() && !string.Equals(scene.name, exceptSceneName, System.StringComparison.OrdinalIgnoreCase))
                {
                    yield return SceneManager.UnloadSceneAsync(scene);
                }
            }
        }

        #endregion

        #region 工具方法

        /// <summary>
        /// 更新 Loading 进度
        /// </summary>
        private void UpdateLoadingProgress(float progress)
        {
            // 子类或外部可以通过重写此方法更新 UI
        }

        /// <summary>
        /// 发布场景加载事件
        /// </summary>
        private void PublishSceneLoadEvent(string sceneName, SceneLoadMode mode, float progress, bool isSuccess, string errorMessage)
        {
            if (EventManager.HasInstance)
            {
                var sceneEvent = new SceneLoadEvent(sceneName, mode)
                {
                    Progress = progress,
                    IsSuccess = isSuccess,
                    ErrorMessage = errorMessage
                };
                EventManager.Instance.Publish(sceneEvent);
            }
        }

        /// <summary>
        /// 获取当前场景数量
        /// </summary>
        public int GetCurrentSceneCount() => currentSceneCount;

        /// <summary>
        /// 检查是否正在加载
        /// </summary>
        public bool IsLoading() => isLoading;

        /// <summary>
        /// 获取当前激活的场景
        /// </summary>
        public Scene GetActiveScene() => SceneManager.GetActiveScene();

        #endregion
    }
}