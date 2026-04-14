using System;
using System.Collections;
using ToolKit.Attributes;
using UnityEngine;

namespace Toolkit.UIFramework
{
    /// <summary>
    /// UI 基类
    /// 所有 UI 面板都必须继承此类，提供统一的生命周期、显示/隐藏动画和交互管理
    /// 使用 CanvasGroup 实现淡入淡出效果，使用 Coroutine 进行动画
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public abstract class UIBase : MonoBehaviour
    {
        #region 序列化字段

        [Header("UI 设置")]
        [SerializeField] protected UILayer layer = UILayer.Main;        // UI 所属层级
        [SerializeField] protected float fadeDuration = 0.2f;           // 淡入淡出动画时长
        public bool usePool = false;                                    // 是否使用对象池回收
        public bool showStart;
        #endregion

        #region 成员变量

        protected CanvasGroup canvasGroup;          // CanvasGroup 组件，用于控制透明度和交互
        protected RectTransform rectTransform;      // RectTransform 组件，用于控制布局
        protected bool isInit = false;              // 是否已初始化
        protected Coroutine fadeCoroutine;          // 淡入淡出协程
        [ReadOnly] public bool isShowing = false;
        [ReadOnly] public bool isDestroy = false;
        #endregion

        #region 公共属性

        /// <summary>
        /// UI 所属层级
        /// </summary>
        public UILayer Layer => layer;
        
        /// <summary>
        /// UI 是否可见（透明度大于 0）
        /// </summary>
        public bool IsVisible => canvasGroup.alpha > 0;
        
        /// <summary>
        /// UI 是否可交互
        /// </summary>
        public bool IsInteractable => canvasGroup.interactable;
        
        /// <summary>
        /// UI 的唯一标识（类名）
        /// </summary>
        public string UIID => GetType().Name;

        #endregion

        #region Unity 生命周期

        /// <summary>
        /// Unity MonoBehaviour 生命周期 - 唤醒时初始化组件
        /// </summary>
        protected virtual void Awake()
        {
            // 获取必需组件
            canvasGroup = GetComponent<CanvasGroup>();
            rectTransform = GetComponent<RectTransform>();

            // 确保锚点铺满整个父节点
            rectTransform.anchorMin = Vector2.zero;
            rectTransform.anchorMax = Vector2.one;
            rectTransform.offsetMin = Vector2.zero;
            rectTransform.offsetMax = Vector2.zero;
            isShowing = false;
            isDestroy = false;
            OnAwake();
        }

        protected void Start()
        {
            if (showStart)
            {
                Show( true);
            }
            else
            {
                Hide(true);
            }
            OnStart();
        }

        protected virtual void OnDestroy()
        {
            isDestroy = true;
        }

        #endregion

        #region 初始化方法

        /// <summary>
        /// 初始化（只调用一次）
        /// 在首次 Show 之前调用，用于初始化 UI 中的引用和数据
        /// </summary>
        public void Init()
        {
            if (isInit) return;
            isInit = true;
            OnInit();
        }

        #endregion

        #region 显示/隐藏方法

        /// <summary>
        /// 显示面板
        /// 支持立即显示或淡入动画
        /// </summary>
        /// <param name="immediate">是否立即显示（无动画）</param>
        public void Show(bool immediate = false)
        {
            if (isDestroy)
            {
                return;
            }
            if (isShowing)
            {
                return;
            }
            if (!gameObject.activeSelf)
            {
                gameObject.SetActive(true);
            }
            Init(); // 确保已初始化
            if (immediate)
            {
                // 立即显示
                ShowImmediate();
                OnShow();
            }
            else
            {
                PlayShowAnimation();
            }
            isShowing = true;
        }
        /// <summary>
        /// 隐藏面板
        /// 支持立即隐藏或淡出动画
        /// </summary>
        /// <param name="immediate">是否立即隐藏（无动画）</param>
        /// <param name="destroy">是否销毁，true 则销毁或回收到对象池</param>
        public void Hide(bool immediate = false)
        {
            if (isDestroy)
            {
                return;
            }
            if (isShowing == false)
            {
                return;
            }
            if (immediate)
            {
                // 立即隐藏
                HideImmediate();
                OnHide();
            }
            else
            {
                PlayHideAnimation();
            }

            isShowing = false;
        }
        protected virtual void PlayShowAnimation()
        {
            // 终止之前的淡入淡出动画
            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
            }
            
            // 启动淡入动画
            fadeCoroutine = StartCoroutine(FadeCoroutine(1f));
        }

        protected virtual void PlayHideAnimation()
        {
            // 终止之前的淡入淡出动画
            if (fadeCoroutine != null)
            {
                StopCoroutine(fadeCoroutine);
            }
            
            // 启动淡出动画
            fadeCoroutine = StartCoroutine(FadeCoroutine(0f));
        }
        #endregion

        #region 交互控制

        /// <summary>
        /// 启用交互（用于动态更新期间禁用点击）
        /// </summary>
        public virtual void Enable()
        {
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
            OnUIEnable();
        }

        /// <summary>
        /// 禁用交互（保留显示）
        /// 适用于加载数据或等待响应时
        /// </summary>
        public virtual void Disable()
        {
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
            OnUIDisable();
        }
        
        public virtual void ShowImmediate()
        {
            canvasGroup.alpha = 1;
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        }
        public virtual void HideImmediate()
        {
            canvasGroup.alpha = 0;
            canvasGroup.interactable = false;
            canvasGroup.blocksRaycasts = false;
        }
        #endregion

        #region 销毁/回收

        /// <summary>
        /// 销毁或回收到对象池
        /// 根据 usePool 属性决定是销毁还是回收到对象池
        /// </summary>
        protected virtual void DestroyPanel()
        {
            if (usePool)
            {
                // 回收到对象池
                UIManager.Instance.RecycleUI(this);
            }
            else
            {
                // 直接销毁
                Destroy(gameObject);
            }
        }

        #endregion

        #region 生命周期钩子

        /// <summary>
        /// 初始化时调用（仅一次）
        /// 子类重写此方法进行初始化操作（如获取组件引用、绑定事件等）
        /// </summary>
        protected virtual void OnInit() { }
        
        /// <summary>
        /// 显示时调用（每次 Show 都会调用）
        /// 子类重写此方法进行显示时的逻辑（如刷新数据、重置状态等）
        /// </summary>
        protected virtual void OnShow() { }
        
        /// <summary>
        /// 隐藏时调用（每次 Hide 都会调用）
        /// 子类重写此方法进行隐藏时的逻辑（如清理数据、停止协程等）
        /// </summary>
        protected virtual void OnHide() { }
        
        /// <summary>
        /// 启用交互时调用
        /// </summary>
        protected virtual void OnUIEnable() { }
        
        /// <summary>
        /// 禁用交互时调用
        /// </summary>
        protected virtual void OnUIDisable() { }
        
        protected virtual void OnStart() { }
        protected virtual void OnAwake() { }
        #endregion

        #region 对象池相关

        /// <summary>
        /// 重置状态（对象池回收时调用）
        /// 子类重写此方法重置 UI 状态，以便下次复用时是干净的状态
        /// </summary>
        public virtual void ResetState() { }

        #endregion

        #region 淡入淡出协程

        /// <summary>
        /// 淡入淡出通用协程
        /// </summary>
        /// <param name="targetAlpha">目标透明度</param>
        protected virtual IEnumerator FadeCoroutine(float targetAlpha)
        {
            float startAlpha = canvasGroup.alpha;
            float elapsedTime = 0f;

            while (elapsedTime < fadeDuration)
            {
                elapsedTime += Time.unscaledDeltaTime;
                float t = Mathf.Clamp01(elapsedTime / fadeDuration);
                
                // 使用线性插值
                canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
                
                yield return null;
            }

            // 确保最终值精确
            canvasGroup.alpha = targetAlpha;

            // 动画完成后设置交互状态
            if (targetAlpha >= 1f)
            {
                // 显示完成
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
                OnShow();
            }
            else
            {
                // 隐藏完成
                canvasGroup.interactable = false;
                canvasGroup.blocksRaycasts = false;
                OnHide();
            }

            fadeCoroutine = null;
        }

        #endregion
    }
}