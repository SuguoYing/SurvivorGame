using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

namespace SurvivorGame
{
    /// <summary>
    /// 轮播图组件
    /// 用于实现水平滚动的卡片选择界面，支持按钮控制和平滑移动动画
    /// </summary>
    public class UICarousel : MonoBehaviour
    {
        #region 序列化字段

        [Header("绑定设置")]
        [Tooltip("内容容器，包含所有轮播项的 HorizontalLayoutGroup")]
        public HorizontalLayoutGroup Content;

        [Tooltip("用于计算屏幕位置的 UI 相机")]
        public Camera UICamera;

        [Header("可选按钮绑定")]
        [Tooltip("向左移动按钮")]
        public Button LeftButton;
        
        [Tooltip("向右移动按钮")]
        public Button RightButton;

        [Header("轮播图配置")]
        [Tooltip("当前选中的索引")]
        public int CurrentIndex = 0;
        
        [Tooltip("每次移动的项数")]
        public int Pagination = 1;
        
        [Tooltip("停止移动的阈值百分比")]
        public float ThresholdInPercent = 1f;

        [Header("移动速度")]
        [Tooltip("移动动画持续时间（秒）")]
        public float MoveDuration = 0.05f;

        [Header("焦点设置")]
        [Tooltip("初始聚焦的游戏对象")]
        public GameObject InitialFocus;

        [Tooltip("是否强制显示鼠标光标")]
        public bool ForceMouseVisible = true;

        #endregion

        #region 成员变量

        // 元素宽度
        protected float _elementWidth;
        // 内容项数量
        protected int _contentLength = 0;
        // 元素间距
        protected float _spacing;
        // 初始位置
        protected Vector2 _initialPosition;
        // 内容的 RectTransform
        protected RectTransform _rectTransform;

        // 是否正在平滑移动
        protected bool _lerping = false;
        // 移动开始时间戳
        protected float _lerpStartedTimestamp;
        // 起始位置
        protected Vector2 _startPosition;
        // 目标位置
        protected Vector2 _targetPosition;

        #endregion

        #region Unity 生命周期

        /// <summary>
        /// Unity MonoBehaviour 生命周期 - 启动时初始化
        /// </summary>
        protected virtual void Start()
        {
            Initialization();
        }

        #endregion

        #region 初始化方法

        /// <summary>
        /// 初始化轮播图
        /// 获取 RectTransform，计算元素尺寸，设置初始位置
        /// </summary>
        protected virtual void Initialization()
        {
            // 获取内容的 RectTransform
            _rectTransform = Content.gameObject.GetComponent<RectTransform>();
            _initialPosition = _rectTransform.anchoredPosition;

            // 计算内容项的宽度和数量
            _contentLength = 0;
            foreach (Transform tr in Content.transform)
            {
                _elementWidth = tr.gameObject.GetComponent<RectTransform>().sizeDelta.x;
                _contentLength++;
            }
            _spacing = Content.spacing;

            // 设置初始位置
            _rectTransform.anchoredPosition = DeterminePosition();

            // 设置初始焦点
            if (InitialFocus != null)
            {
                EventSystem.current.SetSelectedGameObject(InitialFocus, null);
            }

            // 强制显示鼠标光标
            if (ForceMouseVisible)
            {
                Cursor.visible = true;
            }

            // 如果未指定 UI 相机，使用主相机
            if (UICamera == null)
            {
                UICamera = Camera.main;
            }
        }

        #endregion

        #region 移动控制

        /// <summary>
        /// 向左移动轮播图
        /// </summary>
        public virtual void MoveLeft()
        {
            // 检查是否可以向左移动
            if (!CanMoveLeft())
            {
                return;
            }

            // 减少当前索引
            CurrentIndex -= Pagination;
            // 移动到目标位置
            MoveToCurrentIndex();
        }

        /// <summary>
        /// 向右移动轮播图
        /// </summary>
        public virtual void MoveRight()
        {
            // 检查是否可以向右移动
            if (!CanMoveRight())
            {
                return;
            }

            // 增加当前索引
            CurrentIndex += Pagination;
            // 移动到目标位置
            MoveToCurrentIndex();
        }

        /// <summary>
        /// 启动移动到当前索引的动画
        /// </summary>
        protected virtual void MoveToCurrentIndex()
        {
            _startPosition = _rectTransform.anchoredPosition;
            _targetPosition = DeterminePosition();
            _lerping = true;
            _lerpStartedTimestamp = Time.time;
        }

        /// <summary>
        /// 根据当前索引计算目标位置
        /// </summary>
        /// <returns>目标锚点位置</returns>
        protected virtual Vector2 DeterminePosition()
        {
            return _initialPosition - (Vector2.right * (CurrentIndex * (_elementWidth + _spacing)));
        }

        /// <summary>
        /// 检查是否可以向左移动
        /// </summary>
        /// <returns>是否可以向左移动</returns>
        public virtual bool CanMoveLeft()
        {
            return (CurrentIndex - Pagination >= 0);
        }

        /// <summary>
        /// 检查是否可以向右移动
        /// </summary>
        /// <returns>是否可以向右移动</returns>
        public virtual bool CanMoveRight()
        {
            return (CurrentIndex + Pagination < _contentLength);
        }

        #endregion

        #region Unity 生命周期 - Update

        /// <summary>
        /// Unity MonoBehaviour 生命周期 - 每帧更新
        /// 处理平滑移动和按钮状态
        /// </summary>
        protected virtual void Update()
        {
            // 如果正在平滑移动，更新位置
            if (_lerping)
            {
                LerpPosition();
            }
            
            // 更新按钮状态
            HandleButtons();
        }

        #endregion

        #region 按钮管理

        /// <summary>
        /// 处理按钮状态，根据是否可以移动来启用/禁用按钮
        /// </summary>
        protected virtual void HandleButtons()
        {
            // 更新左按钮状态
            if (LeftButton != null)
            {
                if (CanMoveLeft())
                {
                    LeftButton.interactable = true;
                }
                else
                {
                    LeftButton.interactable = false;
                }
            }

            // 更新右按钮状态
            if (RightButton != null)
            {
                if (CanMoveRight())
                {
                    RightButton.interactable = true;
                }
                else
                {
                    RightButton.interactable = false;
                }
            }
        }

        #endregion

        #region 平滑移动

        /// <summary>
        /// 使用线性插值平滑移动轮播图到目标位置
        /// </summary>
        protected virtual void LerpPosition()
        {
            // 计算已经过去的时间
            float timeSinceStarted = Time.time - _lerpStartedTimestamp;
            // 计算完成的百分比
            float percentageComplete = timeSinceStarted / MoveDuration;

            // 线性插值位置
            _rectTransform.anchoredPosition = Vector2.Lerp(_startPosition, _targetPosition, percentageComplete);

            // 当移动完成时，停止插值
            if (percentageComplete >= ThresholdInPercent)
            {
                _lerping = false;
            }
        }

        #endregion
    }
}