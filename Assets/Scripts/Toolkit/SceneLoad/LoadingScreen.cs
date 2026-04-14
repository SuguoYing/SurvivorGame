using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;
using ToolKit.EventSystem;
using ToolKit.SceneLoad;
using ToolKit.Fader;
using System.Collections;

namespace Tools
{
    /// <summary>
    /// LoadingScreen 场景控制器
    /// 作为独立的 Loading 场景使用，显示加载进度、提示文字等
    /// 通过 EventManager 和 SceneLoadManager 接收场景加载相关事件
    /// </summary>
    public class LoadingScreen : MonoBehaviour
    {
        [Header("UI 组件")]
        [SerializeField] private Image loadingProgressBar;      // 加载进度条
        [SerializeField] private TextMeshProUGUI loadingText;    // 加载文字
        [SerializeField] private GameObject loadingAnimation;    // 加载中动画对象
        [SerializeField] private GameObject loadingCompleteAnimation; // 加载完成动画对象
        [SerializeField] private Image fader;                    // 淡入淡出遮罩

        [Header("加载提示")]
        [SerializeField] private string[] loadingTips;           // 随机显示的加载提示

        [Header("动画设置")]
        [SerializeField] private float barSmoothSpeed = 5f;      // 进度条平滑速度
        [SerializeField] private float fadeDuration = 0.3f;      // 淡入淡出持续时间

        private float currentProgress = 0f;
        private float targetProgress = 0f;
        private string currentSceneName = "";
        private bool isLoadComplete = false;

        private void Awake()
        {
            // 初始化 UI 状态
            InitializeUI();
            
            // 随机显示一个提示
            ShowRandomTip();
        }

        /// <summary>
        /// 初始化 UI 状态
        /// </summary>
        private void InitializeUI()
        {
            if (loadingProgressBar != null)
            {
                
                // 确保 Slider 使用 Image 的 Filled 模式
                loadingProgressBar.type = Image.Type.Filled;
                loadingProgressBar.fillMethod = Image.FillMethod.Horizontal;
                loadingProgressBar.fillOrigin = (int)Image.OriginHorizontal.Left;
                loadingProgressBar.fillAmount = 0f;
                
            }

            if (loadingText != null)
            {
                loadingText.text = "Loading...";
            }

            if (loadingAnimation != null)
            {
                loadingAnimation.SetActive(true);
            }

            if (loadingCompleteAnimation != null)
            {
                loadingCompleteAnimation.SetActive(false);
            }

            if (fader != null)
            {
                var color = fader.color;
                color.a = 1f;
                fader.color = color;
            }

            currentProgress = 0f;
            targetProgress = 0f;
            isLoadComplete = false;
        }

        private void OnEnable()
        {
            // 订阅场景加载事件
            if (EventManager.HasInstance)
            {
                EventManager.Instance.Subscribe<SceneLoadEvent>(OnSceneLoadEvent);
                EventManager.Instance.Subscribe<FadeOutEvent>(OnFadeOutEvent);
                EventManager.Instance.Subscribe<FadeInEvent>(OnFadeInEvent);
            }

            // 订阅 SceneLoadManager 的事件
            if (SceneLoadManager.HasInstance)
            {
                SceneLoadManager.Instance.OnSceneLoadStart += OnSceneLoadStart;
                SceneLoadManager.Instance.OnSceneLoadProgress += OnSceneLoadProgress;
                SceneLoadManager.Instance.OnSceneLoadComplete += OnSceneLoadComplete;
            }
        }

        private void OnDisable()
        {
            // 取消订阅
            if (EventManager.HasInstance)
            {
                EventManager.Instance.Unsubscribe<SceneLoadEvent>(OnSceneLoadEvent);
                EventManager.Instance.Unsubscribe<FadeOutEvent>(OnFadeOutEvent);
                EventManager.Instance.Unsubscribe<FadeInEvent>(OnFadeInEvent);
            }

            if (SceneLoadManager.HasInstance)
            {
                SceneLoadManager.Instance.OnSceneLoadStart -= OnSceneLoadStart;
                SceneLoadManager.Instance.OnSceneLoadProgress -= OnSceneLoadProgress;
                SceneLoadManager.Instance.OnSceneLoadComplete -= OnSceneLoadComplete;
            }
        }

        private void Update()
        {
            // 平滑更新进度条
            if (loadingProgressBar != null && !isLoadComplete)
            {
                currentProgress = Mathf.Lerp(currentProgress, targetProgress, Time.unscaledDeltaTime * barSmoothSpeed);
                loadingProgressBar.fillAmount = currentProgress;
            }

            // 更新进度文字
            if (loadingText != null && !isLoadComplete)
            {
                loadingText.text = $"{Mathf.RoundToInt(currentProgress * 100)}%";
            }
        }

        #region EventManager 事件处理

        /// <summary>
        /// 处理场景加载事件（通过 EventManager）
        /// </summary>
        private void OnSceneLoadEvent(SceneLoadEvent sceneEvent)
        {
            // 更新进度
            targetProgress = sceneEvent.Progress;
            currentSceneName = sceneEvent.SceneName;

            // 更新场景名称显示
            if (loadingText != null)
            {
                loadingText.text = $"Loading: {sceneEvent.SceneName}";
            }

            // 加载完成时
            if (sceneEvent.Progress >= 1f && sceneEvent.IsSuccess)
            {
                OnLoadComplete();
            }

            Debug.Log($"[LoadingScreen] {sceneEvent.SceneName}: {sceneEvent.Progress:P0} - {(sceneEvent.IsSuccess ? "成功" : "失败")}");
        }

        /// <summary>
        /// 处理淡出事件
        /// </summary>
        private void OnFadeOutEvent(FadeOutEvent fadeEvent)
        {
            StartCoroutine(FadeOutCoroutine(fadeEvent.Duration));
        }

        /// <summary>
        /// 处理淡入事件
        /// </summary>
        private void OnFadeInEvent(FadeInEvent fadeEvent)
        {
            StartCoroutine(FadeInCoroutine(fadeEvent.Duration));
        }

        #endregion

        #region SceneLoadManager 事件处理

        /// <summary>
        /// 处理场景加载开始事件
        /// </summary>
        private void OnSceneLoadStart(string sceneName, SceneLoadMode mode)
        {
            currentSceneName = sceneName;
            isLoadComplete = false;
            
            // 重置 UI 状态
            InitializeUI();
            
            // 更新场景名称显示
            if (loadingText != null)
            {
                loadingText.text = $"Loading: {sceneName}";
            }
        }

        /// <summary>
        /// 处理场景加载进度更新事件
        /// </summary>
        private void OnSceneLoadProgress(string sceneName, float progress)
        {
            targetProgress = Mathf.Clamp01(progress);
            currentSceneName = sceneName;
        }

        /// <summary>
        /// 处理场景加载完成事件
        /// </summary>
        private void OnSceneLoadComplete(string sceneName, bool isSuccess, string errorMessage)
        {
            if (isSuccess)
            {
                targetProgress = 1f;
                OnLoadComplete();
            }
            else
            {
                if (loadingText != null)
                {
                    loadingText.text = $"加载失败：{errorMessage}";
                }
            }
        }

        #endregion

        #region 加载完成处理

        /// <summary>
        /// 加载完成时的处理
        /// </summary>
        private void OnLoadComplete()
        {
            isLoadComplete = true;
            currentProgress = 1f;

            if (loadingProgressBar != null)
            {
                loadingProgressBar.fillAmount = 1f;
            }

            if (loadingText != null)
            {
                loadingText.text = "Complete!";
            }

            if (loadingAnimation != null)
            {
                loadingAnimation.SetActive(false);
            }

            if (loadingCompleteAnimation != null)
            {
                loadingCompleteAnimation.SetActive(true);
            }
        }

        #endregion

        #region 淡入淡出协程

        /// <summary>
        /// 淡出协程
        /// </summary>
        private System.Collections.IEnumerator FadeOutCoroutine(float duration)
        {
            if (fader == null) yield break;

            float elapsedTime = 0f;
            var color = fader.color;
            float startAlpha = color.a;
            float targetAlpha = 1f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsedTime / duration);
                color.a = Mathf.Lerp(startAlpha, targetAlpha, t);
                fader.color = color;
                yield return null;
            }

            color.a = targetAlpha;
            fader.color = color;
        }

        /// <summary>
        /// 淡入协程
        /// </summary>
        private System.Collections.IEnumerator FadeInCoroutine(float duration)
        {
            if (fader == null) yield break;

            float elapsedTime = 0f;
            var color = fader.color;
            float startAlpha = color.a;
            float targetAlpha = 0f;

            while (elapsedTime < duration)
            {
                elapsedTime += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsedTime / duration);
                color.a = Mathf.Lerp(startAlpha, targetAlpha, t);
                fader.color = color;
                yield return null;
            }

            color.a = targetAlpha;
            fader.color = color;
        }

        #endregion

        #region 工具方法

        /// <summary>
        /// 显示随机提示
        /// </summary>
        private void ShowRandomTip()
        {
            if (loadingTips != null && loadingTips.Length > 0)
            {
                string tip = loadingTips[Random.Range(0, loadingTips.Length)];
                if (loadingText != null)
                {
                    loadingText.text = tip;
                }
            }
        }

        /// <summary>
        /// 设置自定义提示
        /// </summary>
        public void SetTip(string tip)
        {
            if (loadingText != null && !string.IsNullOrEmpty(tip))
            {
                loadingText.text = tip;
            }
        }

        /// <summary>
        /// 设置场景名称
        /// </summary>
        public void SetSceneName(string name)
        {
            if (loadingText != null)
            {
                loadingText.text = $"Loading: {name}";
            }
        }

        /// <summary>
        /// 立即设置进度（无动画）
        /// </summary>
        public void SetProgress(float progress)
        {
            currentProgress = Mathf.Clamp01(progress);
            targetProgress = currentProgress;
            
            if (loadingProgressBar != null)
            {
                loadingProgressBar.fillAmount = currentProgress;
            }
            
            if (loadingText != null)
            {
                loadingText.text = $"{Mathf.RoundToInt(currentProgress * 100)}%";
            }
        }

        #endregion
    }
}
