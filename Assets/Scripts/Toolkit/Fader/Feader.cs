using UnityEngine;
using ToolKit.EventSystem;
using UnityEngine.UI;
using System.Collections;

namespace ToolKit.Fader
{
    [RequireComponent(typeof(CanvasGroup))]
	[RequireComponent(typeof(Image))]
    [AddComponentMenu("Toolkit/Fader")]
    public class Fader:MonoBehaviour
    {
        public enum ForcedInitStates { None, Active, Inactive }
        public int ID;
        [Header("透明度")]
		/// Fader 非活动时的透明度
		[Tooltip("Fader 非活动时的透明度")]
		public float InactiveAlpha = 0f;
		/// Fader 活动时的透明度
		[Tooltip("Fader 活动时的透明度")]
		public float ActiveAlpha = 1f;
		/// 是否在初始化时强制设置状态
		[Tooltip("是否在初始化时强制设置状态")]
		public ForcedInitStates ForcedInitState = ForcedInitStates.Inactive;
        
		[Header("时间")]
		/// 淡入/淡出的默认持续时间
		[Tooltip("淡入/淡出的默认持续时间")]
		public float DefaultDuration = 0.2f;
		/// 淡入淡出是否在不缩放时间的情况下进行
		[Tooltip("淡入淡出是否在不缩放时间的情况下进行")] 
		public bool IgnoreTimescale = true;
		/// 如果请求的最终透明度与当前透明度相同，此 Fader 是否可以触发淡入淡出
		[Tooltip("如果请求的最终透明度与当前透明度相同，此 Fader 是否可以触发淡入淡出")] 
		public bool CanFadeToCurrentAlpha = true;

		[Header("交互")]
		/// Fader 可见时是否阻挡射线检测
		[Tooltip("Fader 可见时是否阻挡射线检测")]
		public bool ShouldBlockRaycasts = false;

		protected CanvasGroup _canvasGroup;
		protected Image _image;

		protected float _initialAlpha;
		protected float _currentTargetAlpha;

		protected Coroutine _currentFadeCoroutine;

		/// <summary>
		/// 由 Inspector 按钮触发的测试方法
		/// </summary>
		protected virtual void ResetFader()
		{
			_canvasGroup.alpha = InactiveAlpha;
		}

		/// <summary>
		/// 在 Awake 时初始化 Fader
		/// </summary>
		protected virtual void Awake()
		{
			Initialization();
		}

		/// <summary>
		/// 初始化时获取组件并禁用/隐藏所有内容
		/// </summary>
		protected virtual void Initialization()
		{
			_canvasGroup = GetComponent<CanvasGroup>();
			_image = GetComponent<Image>();

			if (ForcedInitState == ForcedInitStates.Inactive)
			{
				_canvasGroup.alpha = InactiveAlpha;    
				_image.enabled = false;
			}
			else if (ForcedInitState == ForcedInitStates.Active)
			{
				_canvasGroup.alpha = ActiveAlpha;    
				_image.enabled = true;
			}
		}



		/// <summary>
		/// 禁用 Fader
		/// </summary>
		protected virtual void DisableFader()
		{
			_image.enabled = false;
			if (ShouldBlockRaycasts)
			{
				_canvasGroup.blocksRaycasts = false;
			}
		}

		/// <summary>
		/// 启用 Fader
		/// </summary>
		protected virtual void EnableFader()
		{
			_image.enabled = true;
			if (ShouldBlockRaycasts)
			{
				_canvasGroup.blocksRaycasts = true;
			}
		}

		/// <summary>
		/// 开始将 Fader 从指定的初始透明度淡入到目标透明度
		/// </summary>
		/// <param name="initialAlpha">初始透明度值</param>
		/// <param name="endAlpha">目标透明度值</param>
		/// <param name="duration">淡入持续时间（秒）</param>
		/// <param name="id">要匹配的 Fader ID</param>
		/// <param name="ignoreTimeScale">是否忽略时间缩放</param>
		protected virtual void StartFading(float initialAlpha, float endAlpha, float duration, int id, bool ignoreTimeScale)
		{
			if (id != ID)
			{
				return;
			}

			if ((!CanFadeToCurrentAlpha) && (_canvasGroup.alpha == endAlpha))
			{
				return;
			}

			// 终止任何现有的动画
			if (_currentFadeCoroutine != null)
			{
				StopCoroutine(_currentFadeCoroutine);
			}

			IgnoreTimescale = ignoreTimeScale;
			EnableFader();
			_initialAlpha = initialAlpha;
			_currentTargetAlpha = endAlpha;

			// 立即设置初始透明度
			_canvasGroup.alpha = initialAlpha;

			// 启动协程淡入动画
			_currentFadeCoroutine = StartCoroutine(FadeCoroutine(initialAlpha, endAlpha, duration, ignoreTimeScale));
		}

		/// <summary>
		/// 淡入淡出协程
		/// </summary>
		/// <param name="from">起始透明度</param>
		/// <param name="to">目标透明度</param>
		/// <param name="duration">持续时间</param>
		/// <param name="ignoreTimeScale">是否忽略时间缩放</param>
		protected virtual IEnumerator FadeCoroutine(float from, float to, float duration, bool ignoreTimeScale)
		{
			float elapsedTime = 0f;

			while (elapsedTime < duration)
			{
				elapsedTime += ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime;
				float t = Mathf.Clamp01(elapsedTime / duration);
				
				// 使用线性插值，如需其他缓动曲线可在此修改
				_canvasGroup.alpha = Mathf.Lerp(from, to, t);
				
				yield return null;
			}

			// 确保最终值精确
			_canvasGroup.alpha = to;

			// 淡出完成后禁用 Fader
			if (_canvasGroup.alpha == InactiveAlpha)
			{
				DisableFader();
			}

			_currentFadeCoroutine = null;
		}


		/// <summary>
		/// 启用时开始监听事件
		/// </summary>
		protected virtual void OnEnable()
		{
			EventManager.Instance.Subscribe<FadeInEvent>(OnFadeInEvent);
			EventManager.Instance.Subscribe<FadeOutEvent>(OnFadeOutEvent);
		}

        private void OnFadeOutEvent(FadeOutEvent fadeEvent)
        {
            StartFading(ActiveAlpha, InactiveAlpha, fadeEvent.Duration, fadeEvent.ID, fadeEvent.IgnoreTimeScale);
        }

        private void OnFadeInEvent(FadeInEvent fadeEvent)
        {
            StartFading(InactiveAlpha, ActiveAlpha, fadeEvent.Duration, fadeEvent.ID, fadeEvent.IgnoreTimeScale);
        }

        /// <summary>
        /// 禁用时停止监听事件并终止任何活动的动画
        /// </summary>
        protected virtual void OnDisable()
		{
            EventManager.Instance.Unsubscribe<FadeInEvent>(OnFadeInEvent);
            EventManager.Instance.Unsubscribe<FadeOutEvent>(OnFadeOutEvent);

			// 终止任何活动的动画以防止对象被销毁时出错
			if (_currentFadeCoroutine != null)
			{
				StopCoroutine(_currentFadeCoroutine);
				_currentFadeCoroutine = null;
			}
		}
    }
}
