using System;
using System.Collections.Generic;
using System.Reflection;
using ToolKit.Singleton;
using UnityEngine;

namespace ToolKit.EventSystem
{
    /// <summary>
    /// 日志级别枚举
    /// </summary>
    public enum EventLogLevel
    {
        None = 0,
        Error = 1,
        Warning = 2,
        Info = 3,
        Verbose = 4
    }

    /// <summary>
    /// 事件管理器，用于管理事件的注册、取消注册和触发
    /// </summary>
    public class EventManager : PersistentSingleton<EventManager>
    {
        
        #region 配置字段

        /// <summary>
        /// 当前日志级别
        /// </summary>
        [SerializeField] private EventLogLevel _logLevel = EventLogLevel.Info;

        /// <summary>
        /// 是否启用事件池
        /// </summary>
        [SerializeField] private bool _enableEventPool = true;

        /// <summary>
        /// 事件池最大容量
        /// </summary>
        [SerializeField] private int _eventPoolMaxSize = 100;

        #endregion

        #region 私有字段

        /// <summary>
        /// 事件字典：存储所有事件类型的处理器
        /// </summary>
        private readonly Dictionary<Type, object> _handlers = new();

        /// <summary>
        /// 待移除的处理器队列（延迟执行，避免遍历时修改）
        /// </summary>
        private readonly List<(Type eventType, object handler)> _pendingRemovals = new();

        /// <summary>
        /// 是否正在处理事件
        /// </summary>
        private bool _isProcessingEvents = false;

        /// <summary>
        /// 事件对象池
        /// </summary>
        private readonly Dictionary<Type, Queue<object>> _eventPool = new();

        /// <summary>
        /// 缓存的 RemoveAll 方法信息
        /// </summary>
        private static readonly MethodInfo _removeAllMethod;

        /// <summary>
        /// 缓存的 FindAll 方法信息
        /// </summary>
        private static readonly MethodInfo _findAllMethod;

        #endregion

        #region 静态构造函数

        /// <summary>
        /// 静态构造函数，缓存反射方法
        /// </summary>
        static EventManager()
        {
            _removeAllMethod = typeof(List<>).GetMethod("RemoveAll", new[] { typeof(Predicate<>) });
            _findAllMethod = typeof(List<>).GetMethod("FindAll", new[] { typeof(Predicate<>) });
        }

        #endregion

        #region 日志方法

        /// <summary>
        /// 输出日志
        /// </summary>
        private void Log(EventLogLevel level, string message)
        {
            if (level > _logLevel) return;

            switch (level)
            {
                case EventLogLevel.Error:
                    Debug.LogError($"[EventSystem] {message}");
                    break;
                case EventLogLevel.Warning:
                    Debug.LogWarning($"[EventSystem] {message}");
                    break;
                case EventLogLevel.Info:
                case EventLogLevel.Verbose:
                    Debug.Log($"[EventSystem] {message}");
                    break;
            }
        }

        #endregion

        #region 订阅事件

        /// <summary>
        /// 订阅事件（无指定所有者）
        /// </summary>
        /// <typeparam characterName="T">事件类型</typeparam>
        /// <param characterName="handler">事件处理器</param>
        /// <param characterName="priority">优先级（数值越大优先级越高）</param>
        public void Subscribe<T>(Action<T> handler, int priority = 0) where T : IGameEvent
        {
            if (handler == null)
            {
                Log(EventLogLevel.Warning, "订阅失败：处理器不能为空");
                return;
            }

            SubscribeInternal(handler, priority, null);
        }

        /// <summary>
        /// 订阅事件（指定所有者，便于批量取消订阅）
        /// </summary>
        /// <typeparam characterName="T">事件类型</typeparam>
        /// <param characterName="owner">所有者对象</param>
        /// <param characterName="handler">事件处理器</param>
        /// <param characterName="priority">优先级（数值越大优先级越高）</param>
        public void Subscribe<T>(object owner, Action<T> handler, int priority = 0) where T : IGameEvent
        {
            if (handler == null)
            {
                Log(EventLogLevel.Warning, "订阅失败：处理器不能为空");
                return;
            }

            if (owner == null)
            {
                Log(EventLogLevel.Warning, "订阅时所有者不能为空，请使用无owner重载");
                SubscribeInternal(handler, priority, null);
                return;
            }

            SubscribeInternal(handler, priority, owner);
        }

        /// <summary>
        /// 内部订阅方法
        /// </summary>
        private void SubscribeInternal<T>(Action<T> handler, int priority, object owner) where T : IGameEvent
        {
            var type = typeof(T);

            if (!_handlers.TryGetValue(type, out var container))
            {
                container = new List<EventHandler<T>>();
                _handlers[type] = container;
            }

            var list = (List<EventHandler<T>>)container;
            var eventHandler = new EventHandler<T>(handler, priority, owner);

            // 按优先级插入（高优先级在前）
            int insertIndex = list.Count;
            for (int i = 0; i < list.Count; i++)
            {
                if (priority > list[i].Priority)
                {
                    insertIndex = i;
                    break;
                }
            }
            list.Insert(insertIndex, eventHandler);

            Log(EventLogLevel.Verbose, $"订阅事件 {type.Name}, 优先级: {priority}, 所有者: {owner?.GetType().Name ?? "None"}");
        }

        #endregion

        #region 取消订阅

        /// <summary>
        /// 取消特定事件的订阅
        /// </summary>
        /// <typeparam characterName="T">事件类型</typeparam>
        /// <param characterName="handler">要取消的处理器</param>
        public void Unsubscribe<T>(Action<T> handler) where T : IGameEvent
        {
            if (handler == null) return;

            var type = typeof(T);
            if (!_handlers.TryGetValue(type, out var container)) return;

            var list = (List<EventHandler<T>>)container;

            if (_isProcessingEvents)
            {
                // 延迟移除
                _pendingRemovals.Add((type, handler));
                Log(EventLogLevel.Verbose, $"延迟取消订阅事件 {type.Name}");
            }
            else
            {
                int removedCount = list.RemoveAll(h => h.Handler == handler);
                if (removedCount > 0)
                {
                    Log(EventLogLevel.Verbose, $"取消订阅事件 {type.Name}，移除 {removedCount} 个处理器");
                }
                if (list.Count == 0) _handlers.Remove(type);
            }
        }

        /// <summary>
        /// 取消某个所有者的所有事件订阅（推荐在OnDestroy中调用）
        /// </summary>
        /// <param characterName="owner">所有者对象</param>
        public void UnsubscribeAll(object owner)
        {
            if (owner == null) return;

            var typesToRemove = new List<Type>();

            foreach (var pair in _handlers)
            {
                var type = pair.Key;
                var container = pair.Value;

                // 使用反射安全地调用泛型方法
                var eventHandlerType = typeof(EventHandler<>).MakeGenericType(type);
                var listType = typeof(List<>).MakeGenericType(eventHandlerType);

                if (_isProcessingEvents)
                {
                    // 延迟移除：收集需要移除的处理器
                    var findAllGeneric = _findAllMethod.MakeGenericMethod(eventHandlerType);
                    var predicateType = typeof(Predicate<>).MakeGenericType(eventHandlerType);

                    // 创建谓词委托
                    var ownerProperty = eventHandlerType.GetProperty("Owner");
                    var predicate = Delegate.CreateDelegate(predicateType, this, 
                        GetType().GetMethod(nameof(MatchOwnerPredicate), BindingFlags.NonPublic | BindingFlags.Instance)
                        .MakeGenericMethod(type));

                    var itemsToRemove = findAllGeneric.Invoke(container, new object[] { predicate });

                    // 添加到待移除队列
                    var enumerator = ((System.Collections.IEnumerable)itemsToRemove).GetEnumerator();
                    while (enumerator.MoveNext())
                    {
                        var handlerProperty = eventHandlerType.GetProperty("Handler");
                        var handler = handlerProperty.GetValue(enumerator.Current);
                        _pendingRemovals.Add((type, handler));
                    }
                }
                else
                {
                    // 立即移除
                    var removeAllGeneric = _removeAllMethod.MakeGenericMethod(eventHandlerType);

                    // 创建谓词委托
                    var predicateType = typeof(Predicate<>).MakeGenericType(eventHandlerType);
                    var predicate = Delegate.CreateDelegate(predicateType, owner, 
                        GetType().GetMethod(nameof(MatchOwnerPredicate), BindingFlags.NonPublic | BindingFlags.Static)
                        .MakeGenericMethod(type));

                    removeAllGeneric.Invoke(container, new object[] { predicate });

                    // 检查列表是否为空
                    var countProperty = listType.GetProperty("Count");
                    var count = (int)countProperty.GetValue(container);
                    if (count == 0)
                    {
                        typesToRemove.Add(type);
                    }
                }
            }

            // 移除空的事件类型
            foreach (var type in typesToRemove)
            {
                _handlers.Remove(type);
            }

            Log(EventLogLevel.Info, $"取消所有者 {owner.GetType().Name} 的所有事件订阅");
        }

        /// <summary>
        /// 匹配所有者的谓词方法
        /// </summary>
        private static bool MatchOwnerPredicate<T>(EventHandler<T> handler, object owner) where T : IGameEvent
        {
            return handler.Owner == owner;
        }

        #endregion

        #region 发布事件

        /// <summary>
        /// 发布事件（立即执行）
        /// </summary>
        /// <typeparam characterName="T">事件类型</typeparam>
        /// <param characterName="eventData">事件数据</param>
        public void Publish<T>(T eventData) where T : IGameEvent
        {
            if (eventData == null)
            {
                Log(EventLogLevel.Warning, "发布失败：事件数据不能为空");
                return;
            }

            // 检查实例是否存在
            if (Instance == null)
            {
                Log(EventLogLevel.Error, "EventManager 实例不存在，无法发布事件");
                return;
            }

            var type = typeof(T);
            if (!_handlers.TryGetValue(type, out var container))
            {
                Log(EventLogLevel.Verbose, $"发布事件 {type.Name}，但无订阅者");
                return;
            }

            var list = (List<EventHandler<T>>)container;
            if (list.Count == 0) return;

            _isProcessingEvents = true;

            try
            {
                // 创建副本防止遍历时修改
                var handlers = new List<EventHandler<T>>(list);

                Log(EventLogLevel.Verbose, $"发布事件 {type.Name}，订阅者数量: {handlers.Count}");

                foreach (var handler in handlers)
                {
                    try
                    {
                        handler.Handler?.Invoke(eventData);
                    }
                    catch (Exception e)
                    {
                        Log(EventLogLevel.Error, $"事件处理异常 [{type.Name}]: {e.Message}\n{e.StackTrace}");
                    }
                }
            }
            finally
            {
                _isProcessingEvents = false;
                ProcessPendingRemovals();
            }
        }

        /// <summary>
        /// 发布事件（下一帧执行，避免嵌套调用）
        /// </summary>
        /// <typeparam characterName="T">事件类型</typeparam>
        /// <param characterName="eventData">事件数据</param>
        public void PublishNextFrame<T>(T eventData) where T : IGameEvent
        {
            if (eventData == null)
            {
                Log(EventLogLevel.Warning, "发布失败：事件数据不能为空");
                return;
            }

            StartCoroutine(PublishNextFrameCoroutine(eventData));
        }

        /// <summary>
        /// 下一帧发布事件的协程
        /// </summary>
        private System.Collections.IEnumerator PublishNextFrameCoroutine<T>(T eventData) where T : IGameEvent
        {
            yield return null;
            Publish(eventData);
        }

        #endregion

        #region 事件池管理

        /// <summary>
        /// 从对象池获取事件实例
        /// </summary>
        public T GetEventFromPool<T>() where T : class, IGameEvent, new()
        {
            if (!_enableEventPool)
            {
                return new T();
            }

            var type = typeof(T);
            if (_eventPool.TryGetValue(type, out var pool) && pool.Count > 0)
            {
                var eventInstance = pool.Dequeue();
                if (eventInstance is T typedEvent)
                {
                    // 重置事件状态
                    if (typedEvent is GameEventBase gameEvent)
                    {
                        gameEvent.Reset();
                    }
                    Log(EventLogLevel.Verbose, $"从对象池获取事件 {type.Name}，剩余: {pool.Count}");
                    return typedEvent;
                }
            }

            return new T();
        }

        /// <summary>
        /// 将事件归还到对象池
        /// </summary>
        public void ReturnEventToPool<T>(T eventInstance) where T : class, IGameEvent
        {
            if (!_enableEventPool || eventInstance == null) return;

            var type = typeof(T);
            if (!_eventPool.TryGetValue(type, out var pool))
            {
                pool = new Queue<object>();
                _eventPool[type] = pool;
            }

            if (pool.Count < _eventPoolMaxSize)
            {
                pool.Enqueue(eventInstance);
                Log(EventLogLevel.Verbose, $"归还事件 {type.Name} 到对象池，当前数量: {pool.Count}");
            }
        }

        /// <summary>
        /// 清空事件对象池
        /// </summary>
        public void ClearEventPool()
        {
            _eventPool.Clear();
            Log(EventLogLevel.Info, "已清空事件对象池");
        }

        #endregion

        #region 工具方法

        /// <summary>
        /// 处理待移除的处理器
        /// </summary>
        private void ProcessPendingRemovals()
        {
            if (_pendingRemovals.Count == 0) return;

            foreach (var (eventType, handler) in _pendingRemovals)
            {
                if (!_handlers.TryGetValue(eventType, out var container)) continue;

                // 使用反射安全地移除处理器
                var eventHandlerType = typeof(EventHandler<>).MakeGenericType(eventType);
                var listType = typeof(List<>).MakeGenericType(eventHandlerType);
                var removeAllGeneric = _removeAllMethod.MakeGenericMethod(eventHandlerType);

                // 创建谓词委托
                var predicateType = typeof(Predicate<>).MakeGenericType(eventHandlerType);
                var handlerProperty = eventHandlerType.GetProperty("Handler");

                // 创建匹配处理器的谓词
                var matchHandlerMethod = GetType().GetMethod(nameof(MatchHandlerPredicate), BindingFlags.NonPublic | BindingFlags.Static);
                var matchHandlerGeneric = matchHandlerMethod.MakeGenericMethod(eventType);
                var predicate = Delegate.CreateDelegate(predicateType, handler, matchHandlerGeneric);

                removeAllGeneric.Invoke(container, new object[] { predicate });

                // 检查列表是否为空
                var countProperty = listType.GetProperty("Count");
                var count = (int)countProperty.GetValue(container);
                if (count == 0)
                {
                    _handlers.Remove(eventType);
                }

                Log(EventLogLevel.Verbose, $"延迟移除事件 {eventType.Name} 的处理器");
            }

            _pendingRemovals.Clear();
        }

        /// <summary>
        /// 匹配处理器的谓词方法
        /// </summary>
        private static bool MatchHandlerPredicate<T>(EventHandler<T> handler, object targetHandler) where T : IGameEvent
        {
            return handler.Handler == (Action<T>)targetHandler;
        }

        /// <summary>
        /// 清空所有事件订阅
        /// </summary>
        public void ClearAll()
        {
            _handlers.Clear();
            _pendingRemovals.Clear();
            Log(EventLogLevel.Info, "已清空所有事件订阅");
        }

        /// <summary>
        /// 获取事件订阅统计
        /// </summary>
        public Dictionary<string, int> GetStatistics()
        {
            var stats = new Dictionary<string, int>();
            foreach (var pair in _handlers)
            {
                var type = pair.Key;
                var container = pair.Value;

                // 使用反射获取列表数量
                var eventHandlerType = typeof(EventHandler<>).MakeGenericType(type);
                var listType = typeof(List<>).MakeGenericType(eventHandlerType);
                var countProperty = listType.GetProperty("Count");
                var count = (int)countProperty.GetValue(container);

                stats[type.Name] = count;
            }
            return stats;
        }

        /// <summary>
        /// 设置日志级别
        /// </summary>
        public void SetLogLevel(EventLogLevel level)
        {
            _logLevel = level;
            Log(EventLogLevel.Info, $"日志级别设置为: {level}");
        }

        /// <summary>
        /// 启用或禁用事件池
        /// </summary>
        public void SetEventPoolEnabled(bool enabled)
        {
            _enableEventPool = enabled;
            if (!enabled)
            {
                ClearEventPool();
            }
            Log(EventLogLevel.Info, $"事件池已{(enabled ? "启用" : "禁用")}");
        }

        #endregion

        #region Unity生命周期

        protected override void Awake()
        {
            base.Awake();
            DontDestroyOnLoad(this.gameObject);
        }

        protected void OnDestroy()
        {
            ClearAll();
            ClearEventPool();
        }

        #endregion
    }
}
