using UnityEngine;
using ToolKit.EventSystem;

namespace ToolKit.Fader
{
    public struct FadeOutEvent:IGameEvent
    {
        /// 必须与 Fader 上的 ID 匹配
        public int ID;
        /// 淡出持续时间（秒）
        public float Duration;
        /// 是否忽略时间缩放
        public bool IgnoreTimeScale;
        /// 目标对象的世界位置。对于普通淡出无用，但对替代实现（如圆形淡出）可能有用
        public Vector3 WorldPosition;

        /// <summary>
        /// 初始化 FadeOutEvent 结构体的新实例
        /// </summary>
        /// <param name="duration">持续时间</param>
        /// <param name="id">Fader ID</param>
        /// <param name="ignoreTimeScale">是否忽略时间缩放</param>
        /// <param name="worldPosition">世界位置</param>
        public FadeOutEvent(float duration, int id = 0, 
            bool ignoreTimeScale = true, Vector3 worldPosition = new Vector3())
        {
            ID = id;
            Duration = duration;
            IgnoreTimeScale = ignoreTimeScale;
            WorldPosition = worldPosition;
        }
    }
}