using System;
using UnityEngine;

namespace ToolKit.EventSystem
{
    /// <summary>
    /// 事件系统扩展类，提供便捷的静态方法
    /// </summary>
    public static class EventExtensions
    {
        #region 订阅事件扩展方法

        /// <summary>
        /// 订阅事件
        /// </summary>
        /// <typeparam characterName="T">事件类型</typeparam>
        /// <param characterName="handler">事件处理器</param>
        public static void Subscribe<T>(this Action<T> handler) where T : IGameEvent
        {
            if (handler == null)
            {
                Debug.LogWarning("[EventSystem] 订阅失败：处理器不能为空");
                return;
            }

            if (EventManager.Instance == null)
            {
                Debug.LogError("[EventSystem] EventManager 实例不存在，无法订阅事件");
                return;
            }

            EventManager.Instance.Subscribe(handler);
        }

        /// <summary>
        /// 订阅事件（指定所有者）
        /// </summary>
        /// <typeparam characterName="T">事件类型</typeparam>
        /// <param characterName="handler">事件处理器</param>
        /// <param characterName="owner">所有者对象</param>
        /// <param characterName="priority">优先级</param>
        public static void Subscribe<T>(this Action<T> handler, object owner, int priority = 0) where T : IGameEvent
        {
            if (handler == null)
            {
                Debug.LogWarning("[EventSystem] 订阅失败：处理器不能为空");
                return;
            }

            if (EventManager.Instance == null)
            {
                Debug.LogError("[EventSystem] EventManager 实例不存在，无法订阅事件");
                return;
            }

            EventManager.Instance.Subscribe(owner, handler, priority);
        }

        #endregion

        #region 取消订阅扩展方法

        /// <summary>
        /// 取消订阅事件
        /// </summary>
        /// <typeparam characterName="T">事件类型</typeparam>
        /// <param characterName="handler">事件处理器</param>
        public static void Unsubscribe<T>(this Action<T> handler) where T : IGameEvent
        {
            if (handler == null) return;

            if (EventManager.Instance == null)
            {
                Debug.LogWarning("[EventSystem] EventManager 实例不存在，无法取消订阅");
                return;
            }

            EventManager.Instance.Unsubscribe(handler);
        }

        /// <summary>
        /// 取消某个所有者的所有事件订阅
        /// </summary>
        /// <param characterName="owner">所有者对象</param>
        public static void UnsubscribeAllEvents(this object owner)
        {
            if (owner == null) return;

            if (EventManager.Instance == null)
            {
                Debug.LogWarning("[EventSystem] EventManager 实例不存在，无法取消订阅");
                return;
            }

            EventManager.Instance.UnsubscribeAll(owner);
        }

        #endregion

        #region 发布事件扩展方法

        /// <summary>
        /// 发布事件
        /// </summary>
        /// <typeparam characterName="T">事件类型</typeparam>
        /// <param characterName="eventData">事件数据</param>
        public static void Publish<T>(this T eventData) where T : IGameEvent
        {
            if (eventData == null)
            {
                Debug.LogWarning("[EventSystem] 发布失败：事件数据不能为空");
                return;
            }

            if (EventManager.Instance == null)
            {
                Debug.LogError("[EventSystem] EventManager 实例不存在，无法发布事件");
                return;
            }

            EventManager.Instance.Publish(eventData);
        }

        /// <summary>
        /// 发布事件（下一帧执行）
        /// </summary>
        /// <typeparam characterName="T">事件类型</typeparam>
        /// <param characterName="eventData">事件数据</param>
        public static void PublishNextFrame<T>(this T eventData) where T : IGameEvent
        {
            if (eventData == null)
            {
                Debug.LogWarning("[EventSystem] 发布失败：事件数据不能为空");
                return;
            }

            if (EventManager.Instance == null)
            {
                Debug.LogError("[EventSystem] EventManager 实例不存在，无法发布事件");
                return;
            }

            EventManager.Instance.PublishNextFrame(eventData);
        }

        /// <summary>
        /// 发布事件（静态方法）
        /// </summary>
        /// <typeparam characterName="T">事件类型</typeparam>
        /// <param characterName="eventData">事件数据</param>
        public static void PublishEvent<T>(T eventData) where T : IGameEvent
        {
            if (eventData == null)
            {
                Debug.LogWarning("[EventSystem] 发布失败：事件数据不能为空");
                return;
            }

            if (EventManager.Instance == null)
            {
                Debug.LogError("[EventSystem] EventManager 实例不存在，无法发布事件");
                return;
            }

            EventManager.Instance.Publish(eventData);
        }

        #endregion

        #region 事件池扩展方法

        /// <summary>
        /// 从对象池获取事件实例
        /// </summary>
        /// <typeparam characterName="T">事件类型</typeparam>
        /// <returns>事件实例</returns>
        public static T GetFromPool<T>() where T : class, IGameEvent, new()
        {
            if (EventManager.Instance == null)
            {
                Debug.LogWarning("[EventSystem] EventManager 实例不存在，创建新实例");
                return new T();
            }

            return EventManager.Instance.GetEventFromPool<T>();
        }

        /// <summary>
        /// 将事件归还到对象池
        /// </summary>
        /// <typeparam characterName="T">事件类型</typeparam>
        /// <param characterName="eventInstance">事件实例</param>
        public static void ReturnToPool<T>(this T eventInstance) where T : class, IGameEvent
        {
            if (eventInstance == null) return;

            if (EventManager.Instance == null)
            {
                Debug.LogWarning("[EventSystem] EventManager 实例不存在，无法归还事件");
                return;
            }

            EventManager.Instance.ReturnEventToPool(eventInstance);
        }

        #endregion

        #region 工具方法

        /// <summary>
        /// 清理所有事件订阅
        /// </summary>
        public static void ClearAllEvents()
        {
            if (EventManager.Instance == null)
            {
                Debug.LogWarning("[EventSystem] EventManager 实例不存在，无法清理事件");
                return;
            }

            EventManager.Instance.ClearAll();
        }

        /// <summary>
        /// 清空事件对象池
        /// </summary>
        public static void ClearEventPool()
        {
            if (EventManager.Instance == null)
            {
                Debug.LogWarning("[EventSystem] EventManager 实例不存在，无法清空对象池");
                return;
            }

            EventManager.Instance.ClearEventPool();
        }

        /// <summary>
        /// 获取事件订阅统计
        /// </summary>
        /// <returns>事件统计字典</returns>
        public static System.Collections.Generic.Dictionary<string, int> GetEventStatistics()
        {
            if (EventManager.Instance == null)
            {
                Debug.LogWarning("[EventSystem] EventManager 实例不存在，无法获取统计");
                return new System.Collections.Generic.Dictionary<string, int>();
            }

            return EventManager.Instance.GetStatistics();
        }

        /// <summary>
        /// 设置日志级别
        /// </summary>
        /// <param characterName="level">日志级别</param>
        public static void SetEventLogLevel(EventLogLevel level)
        {
            if (EventManager.Instance == null)
            {
                Debug.LogWarning("[EventSystem] EventManager 实例不存在，无法设置日志级别");
                return;
            }

            EventManager.Instance.SetLogLevel(level);
        }

        /// <summary>
        /// 启用或禁用事件池
        /// </summary>
        /// <param characterName="enabled">是否启用</param>
        public static void SetEventPoolEnabled(bool enabled)
        {
            if (EventManager.Instance == null)
            {
                Debug.LogWarning("[EventSystem] EventManager 实例不存在，无法设置事件池");
                return;
            }

            EventManager.Instance.SetEventPoolEnabled(enabled);
        }

        #endregion
    }
}
