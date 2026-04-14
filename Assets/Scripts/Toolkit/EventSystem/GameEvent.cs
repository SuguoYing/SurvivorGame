using UnityEngine;

namespace ToolKit.EventSystem
{
    /// <summary>
    /// 事件基类标记接口
    /// </summary>
    public interface IGameEvent { }

    /// <summary>
    /// 游戏事件基类，提供通用的事件功能
    /// </summary>
    public abstract class GameEventBase : IGameEvent
    {
        #region 元数据属性

        /// <summary>
        /// 事件发生的时间戳（Unity游戏时间）
        /// </summary>
        public float Timestamp { get; private set; }

        /// <summary>
        /// 事件来源对象（可选）
        /// </summary>
        public object Source { get; set; }

        /// <summary>
        /// 事件来源的GameObject（如果是Unity对象）
        /// </summary>
        public GameObject SourceGameObject { get; set; }

        /// <summary>
        /// 事件ID（用于追踪和调试）
        /// </summary>
        public int EventId { get; private set; }

        /// <summary>
        /// 事件是否已被处理
        /// </summary>
        public bool IsHandled { get; set; }

        /// <summary>
        /// 事件是否已被取消
        /// </summary>
        public bool IsCancelled { get; set; }

        /// <summary>
        /// 事件优先级（数值越大优先级越高）
        /// </summary>
        public int Priority { get; set; }

        #endregion

        #region 静态字段

        /// <summary>
        /// 全局事件ID计数器
        /// </summary>
        private static int _globalEventIdCounter = 0;

        #endregion

        #region 构造函数

        /// <summary>
        /// 构造函数，自动设置时间戳和事件ID
        /// </summary>
        protected GameEventBase()
        {
            Initialize();
        }

        /// <summary>
        /// 构造函数，指定事件来源
        /// </summary>
        /// <param characterName="source">事件来源对象</param>
        protected GameEventBase(object source) : this()
        {
            Source = source;
            if (source is Component component)
            {
                SourceGameObject = component.gameObject;
            }
            else if (source is GameObject go)
            {
                SourceGameObject = go;
            }
        }

        #endregion

        #region 初始化方法

        /// <summary>
        /// 初始化事件元数据
        /// </summary>
        private void Initialize()
        {
            Timestamp = Time.time;
            EventId = System.Threading.Interlocked.Increment(ref _globalEventIdCounter);
            IsHandled = false;
            IsCancelled = false;
            Priority = 0;
        }

        /// <summary>
        /// 重置事件状态（用于对象池复用）
        /// </summary>
        public virtual void Reset()
        {
            Initialize();
            Source = null;
            SourceGameObject = null;
        }

        #endregion

        #region 事件控制方法

        /// <summary>
        /// 取消事件传播
        /// </summary>
        public virtual void Cancel()
        {
            IsCancelled = true;
        }

        /// <summary>
        /// 标记事件为已处理
        /// </summary>
        public virtual void MarkAsHandled()
        {
            IsHandled = true;
        }

        #endregion

        #region 重写方法

        /// <summary>
        /// 返回事件的字符串表示
        /// </summary>
        public override string ToString()
        {
            return $"[{GetType().Name}] ID:{EventId} Time:{Timestamp:F2} Source:{Source?.GetType().Name ?? "None"}";
        }

        #endregion
    }

    /// <summary>
    /// 空事件（用于无参数通知）
    /// </summary>
    public struct EmptyEvent : IGameEvent { }

    /// <summary>
    /// 事件处理器包装
    /// </summary>
    public class EventHandler<T> where T : IGameEvent
    {
        public System.Action<T> Handler { get; }
        public int Priority { get; }
        public object Owner { get; }
        
        public EventHandler(System.Action<T> handler, int priority, object owner)
        {
            Handler = handler;
            Priority = priority;
            Owner = owner;
        }
    }

    #region 常用事件类型

    /// <summary>
    /// 游戏状态改变事件
    /// </summary>
    public class GameStateChangedEvent : GameEventBase
    {
        /// <summary>
        /// 旧状态
        /// </summary>
        public string OldState { get; set; }

        /// <summary>
        /// 新状态
        /// </summary>
        public string NewState { get; set; }

        public GameStateChangedEvent() { }
        public GameStateChangedEvent(object source) : base(source) { }
    }

    /// <summary>
    /// 玩家数据改变事件
    /// </summary>
    public class PlayerDataChangedEvent : GameEventBase
    {
        /// <summary>
        /// 数据类型
        /// </summary>
        public string DataType { get; set; }

        /// <summary>
        /// 旧值
        /// </summary>
        public object OldValue { get; set; }

        /// <summary>
        /// 新值
        /// </summary>
        public object NewValue { get; set; }

        public PlayerDataChangedEvent() { }
        public PlayerDataChangedEvent(object source) : base(source) { }
    }

    /// <summary>
    /// 关卡完成事件
    /// </summary>
    public class LevelCompletedEvent : GameEventBase
    {
        /// <summary>
        /// 关卡ID
        /// </summary>
        public int LevelId { get; set; }

        /// <summary>
        /// 完成时间（秒）
        /// </summary>
        public float CompletionTime { get; set; }

        /// <summary>
        /// 获得的分数
        /// </summary>
        public int Score { get; set; }

        /// <summary>
        /// 获得的星级
        /// </summary>
        public int Stars { get; set; }

        public LevelCompletedEvent() { }
        public LevelCompletedEvent(object source) : base(source) { }
    }

    /// <summary>
    /// 资源加载完成事件
    /// </summary>
    public class AssetLoadedEvent : GameEventBase
    {
        /// <summary>
        /// 资源名称
        /// </summary>
        public string AssetName { get; set; }

        /// <summary>
        /// 资源类型
        /// </summary>
        public string AssetType { get; set; }

        /// <summary>
        /// 加载是否成功
        /// </summary>
        public bool IsSuccess { get; set; }

        /// <summary>
        /// 错误信息（如果加载失败）
        /// </summary>
        public string ErrorMessage { get; set; }

        public AssetLoadedEvent() { }
        public AssetLoadedEvent(object source) : base(source) { }
    }

    #endregion
}
