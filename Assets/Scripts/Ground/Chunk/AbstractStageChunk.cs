using System.Collections.Generic;
using UnityEngine;

namespace SurvivorGame
{
    public abstract class AbstractStageChunk:MonoBehaviour
    {
        // 区块的大小
        public abstract Vector2 Size { get; }
        
        // 区块是否可见
        public abstract bool IsVisible { get; }
        // 左侧边界
        public float LeftBound => transform.position.x - Size.x / 2;
        
        // 右侧边界
        public float RightBound => transform.position.x + Size.x / 2;
        
        // 顶部边界
        public float TopBound => transform.position.y + Size.y / 2;
        
        // 底部边界
        public float BottomBound => transform.position.y - Size.y / 2;
        
        // 左侧是否有空隙
        public bool HasEmptyLeft => LeftBound > CameraManager.LeftBound;
        
        // 右侧是否有空隙
        public bool HasEmptyRight => RightBound < CameraManager.RightBound;
        
        // 顶部是否有空隙
        public bool HasEmptyTop => TopBound < CameraManager.TopBound;
        
        // 底部是否有空隙
        public bool HasEmptyBottom => BottomBound > CameraManager.BottomBound;
        
        // 边界列表
        protected readonly List<Transform> Borders = new ();

        /// <summary>
        /// 添加边界
        /// </summary>
        /// <param name="border">边界</param>
        public virtual void AddBorder(Transform border)
        {
            Borders.Add(border);
        }

        /// <summary>
        /// 清理舞台区块
        /// </summary>
        public virtual void Clear()
        {
            foreach (var t in Borders)
            {
                t.gameObject.SetActive(false);
            }
            // 清空列表
            Borders.Clear();
            // 禁用自身
            gameObject.SetActive(false);
        }
    }
}