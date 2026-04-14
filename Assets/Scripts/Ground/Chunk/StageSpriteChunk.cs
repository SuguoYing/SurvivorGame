using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace SurvivorGame
{
    /// <summary>
    /// 舞台区块行为类，管理舞台区块的边界、可见性和道具
    /// </summary>
    public class StageSpriteChunk : AbstractStageChunk
    {
        /// <summary>
        /// 区块的精灵渲染器
        /// </summary>
        [SerializeField] private SpriteRenderer sprite;

        /// <summary>
        /// 区块的大小
        /// </summary>
        public override Vector2 Size => sprite.size;
        
        /// <summary>
        /// 区块是否可见
        /// </summary>
        public override bool IsVisible => sprite.isVisible;
    }
}