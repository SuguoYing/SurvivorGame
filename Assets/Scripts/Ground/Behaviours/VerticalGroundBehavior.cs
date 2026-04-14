using ToolKit.Easing;
using ToolKit.Pool;
using System.Collections.Generic;
using ToolKit.Extensions;
using UnityEngine;

namespace SurvivorGame
{
    /// <summary>
    /// 垂直舞台场域行为类，实现了垂直滚动的舞台场域功能
    /// </summary>
    public class VerticalGroundBehavior : AbstractGroundBehavior
    {
        /// <summary>
        /// 背景区块对象池列表
        /// </summary>
        protected List<PoolComponent<StageSpriteChunk>> backgroundPools;
        /// <summary>
        /// 左侧边界对象池
        /// </summary>
        protected PoolComponent<Transform> leftPool;
        /// <summary>
        /// 右侧边界对象池
        /// </summary>
        protected PoolComponent<Transform> rightPool;

        /// <summary>
        /// 舞台区块列表
        /// </summary>
        protected List<StageSpriteChunk> chunks = new List<StageSpriteChunk>();

        /// <summary>
        /// 是否等待初始化完成
        /// </summary>
        protected bool wait = false;

        /// <summary>
        /// 初始化垂直舞台场域
        /// </summary>
        /// <param name="stageGroundData">舞台场域数据</param>
        public override void Init(StageGroundData stageGroundData)
        {
            base.Init(stageGroundData);

            // 初始化背景区块对象池
            backgroundPools = new List<PoolComponent<StageSpriteChunk>>();
            foreach (var background in stageGroundData.GetBackgroundPrefabs())
            {
                var pool = new PoolComponent<StageSpriteChunk>(background, 3);
                backgroundPools.Add(pool);
            }

            // 初始化左侧边界对象池
            if(stageGroundData.LeftPrefab != null )
            {
                leftPool = new PoolComponent<Transform>("Field Left Border", stageGroundData.LeftPrefab, 4);
            }

            // 初始化右侧边界对象池
            if (stageGroundData.RightPrefab != null)
            {
                rightPool = new PoolComponent<Transform>("Field Right Border", stageGroundData.RightPrefab, 4);
            }

            // 创建初始舞台区块
            var chunk = backgroundPools.Random().GetEntity();

            chunk.transform.position = Vector3.zero;
            chunk.transform.rotation = Quaternion.identity;
            chunk.transform.localScale = Vector3.one;

            // 添加边界
            AddBordersToChunk(chunk);

            chunks.Add(chunk);

            // 等待一帧后开始更新
            wait = false;
            EasingManager.DoNextFrame().SetOnFinish(() => wait = true);
        }

        /// <summary>
        /// 每帧更新
        /// </summary>
        public override void OnUpdate()
        {
            if (!wait) return;

            // 移除不可见的区块
            RemoveInvisibleChunks();
            // 检查并添加新的区块
            CheckForNewChunks();
        }

        #region Add New Chunks

        /// <summary>
        /// 检查并添加新的舞台区块
        /// </summary>
        protected virtual void CheckForNewChunks()
        {
            TryAddTopRow();
            TryAddBottomRow();
        }

        /// <summary>
        /// 尝试添加顶部行
        /// </summary>
        protected virtual void TryAddTopRow()
        {
            if (chunks[0].HasEmptyTop)
            {
                var chunk = backgroundPools.Random().GetEntity();
                var chunkBellow = chunks[0];

                chunk.transform.position = chunkBellow.transform.position + Vector3.up * chunk.Size.y;
                chunk.transform.rotation = Quaternion.identity;
                chunk.transform.localScale = Vector3.one;

                AddBordersToChunk(chunk);

                chunks.Insert(0, chunk);
            }
        }

        /// <summary>
        /// 尝试添加底部行
        /// </summary>
        protected virtual void TryAddBottomRow()
        {
            if (chunks[^1].HasEmptyBottom)
            {
                var chunk = backgroundPools.Random().GetEntity();
                var chunkOnTop = chunks[^1];

                chunk.transform.position = chunkOnTop.transform.position + Vector3.down * chunk.Size.y;
                chunk.transform.rotation = Quaternion.identity;
                chunk.transform.localScale = Vector3.one;

                AddBordersToChunk(chunk);

                chunks.Add(chunk);
            }
        }

        /// <summary>
        /// 为舞台区块添加边界
        /// </summary>
        /// <param name="spriteChunk">舞台区块</param>
        protected virtual void AddBordersToChunk(StageSpriteChunk spriteChunk)
        {
            if (leftPool != null)
            {
                var leftBorder = leftPool.GetEntity();
                leftBorder.transform.position = spriteChunk.transform.position + Vector3.left * spriteChunk.Size.x;

                spriteChunk.AddBorder(leftBorder);
            }

            if (rightPool != null)
            {
                var rightBorder = rightPool.GetEntity();
                rightBorder.transform.position = spriteChunk.transform.position + Vector3.right * spriteChunk.Size.x;

                spriteChunk.AddBorder(rightBorder);
            }
        }

        #endregion

        #region Remove Invisible Chunks

        /// <summary>
        /// 移除不可见的舞台区块
        /// </summary>
        protected virtual void RemoveInvisibleChunks()
        {
            if (chunks.Count == 0) return;

            CheckTopRow();
            CheckBottomRow();
        }

        /// <summary>
        /// 检查顶部行是否可见
        /// </summary>
        protected virtual void CheckTopRow()
        {
            if (!chunks[0].IsVisible)
            {
                RemoveTopRow(); 
            }
        }

        /// <summary>
        /// 检查底部行是否可见
        /// </summary>
        protected virtual void CheckBottomRow()
        {
            if (!chunks[^1].IsVisible)
            {
                RemoveBottomRow();
            }
        }

        /// <summary>
        /// 移除顶部行
        /// </summary>
        protected virtual void RemoveTopRow()
        {
            chunks[0].Clear();
            chunks.RemoveAt(0);
        }

        /// <summary>
        /// 移除底部行
        /// </summary>
        protected virtual void RemoveBottomRow()
        {
            chunks[^1].Clear();
            chunks.RemoveAt(chunks.Count - 1);
        }

        #endregion

        /// <summary>
        /// 验证位置是否有效
        /// </summary>
        /// <param name="position">位置</param>
        /// <returns>位置是否有效</returns>
        public override bool ValidatePosition(Vector2 position)
        {
            if (position.x > chunks[0].transform.position.x + chunks[0].Size.x / 2) return false;
            if (position.x < chunks[0].transform.position.x - chunks[0].Size.x / 2) return false;

            return true;
        }

        /// <summary>
        /// 获取交点
        /// </summary>
        /// <param name="start">起点</param>
        /// <param name="end">终点</param>
        /// <param name="offset">偏移量</param>
        /// <returns>交点</returns>
        public override Vector2 GetIntersectionPoint(Vector2 start, Vector2 end, float offset)
        {
            var path = end - start;
            var distance = path.magnitude;

            // start == end
            if (distance < Mathf.Epsilon) return start;

            var direction = path.normalized;

            float tx1, tx2;

            // Create rectangle with offset
            var rect = new Rect(chunks[0].LeftBound + offset, chunks[0].BottomBound + offset, (chunks[0].Size.x - offset) * 2, (chunks[0].Size.y - offset) * 2);

            // X axis
            if (Mathf.Abs(path.x) > Mathf.Epsilon)
            {
                // Calculate intersection points
                tx1 = (rect.xMin - start.x) / path.x;
                tx2 = (rect.xMax - start.x) / path.x;

                // Swapping if needed
                if (tx1 > tx2) (tx1, tx2) = (tx2, tx1);
            }
            else
            {
                // No intersection
                tx1 = float.NegativeInfinity;
                tx2 = float.PositiveInfinity;
            }

            var tEnter = tx1;
            var tExit = tx2;

            // No intersection
            if (tExit < 0f || tEnter > tExit) return start;

            return start + path * tExit;
        }

        /// <summary>
        /// 获取Boss生成位置
        /// </summary>
        /// <param name="fence">Boss围栏</param>
        /// <param name="offset">偏移量</param>
        /// <returns>Boss生成位置</returns>
        public override Vector2 GetBossSpawnPosition(BossFenceBehavior fence, Vector2 offset)
        {
            var playerPosition = PlayerController.Player.transform.position.XY();

            if (fence is CircleFenceBehavior circleFence)
            {
                if (circleFence.Radius < chunks[0].Size.x / 2f)
                {
                    circleFence.SetRadiusOverride(chunks[0].Size.x / 2f * 1.1f);
                }

                var positionWithOffset = new Vector2(0, playerPosition.y + offset.y);
                if (Vector3.Distance(positionWithOffset, playerPosition) < circleFence.Radius)
                {
                    return positionWithOffset;
                }
                else
                {
                    return new Vector2(0, playerPosition.y);
                }
            }
            else if (fence is RectFenceBehavior rectFence)
            {
                if (rectFence.Width < chunks[0].Size.x)
                {
                    rectFence.SetSizeOverride(chunks[0].Size.x * 1.1f, rectFence.Height);
                }

                return new Vector2(0, playerPosition.y + offset.y);
            }

            return playerPosition + offset;
        }

        /// <summary>
        /// 获取边界上的随机位置
        /// </summary>
        /// <returns>边界上的随机位置</returns>
        public override Vector2 GetRandomPositionOnBorder()
        {
            float x = Random.Range(-chunks[0].Size.x / 2, chunks[0].Size.x / 2) + chunks[0].transform.position.x;

            float sign = Random.Range(0, 2) * 2 - 1;
            float y = PlayerController.Player.transform.position.y + CameraManager.HalfHeight * 1.05f * sign;

            return new Vector2(x, y);
        }

        /// <summary>
        /// 检查点是否在右边界外
        /// </summary>
        /// <param name="point">点</param>
        /// <param name="distance">距离</param>
        /// <returns>是否在右边界外</returns>
        public override bool IsPointOutsideRight(Vector2 point, out float distance)
        {
            bool result = point.x > chunks[0].RightBound;
            distance = result ? point.x - chunks[0].RightBound : 0;
            return result;
        }

        /// <summary>
        /// 检查点是否在左边界外
        /// </summary>
        /// <param name="point">点</param>
        /// <param name="distance">距离</param>
        /// <returns>是否在左边界外</returns>
        public override bool IsPointOutsideLeft(Vector2 point, out float distance)
        {
            bool result = point.x < chunks[0].LeftBound;
            distance = result ? chunks[0].LeftBound - point.x : 0;
            return result;
        }

        /// <summary>
        /// 检查点是否在上边界外
        /// </summary>
        /// <param name="point">点</param>
        /// <param name="distance">距离</param>
        /// <returns>是否在上边界外</returns>
        public override bool IsPointOutsideTop(Vector2 point, out float distance)
        {
            distance = 0;
            return false;
        }

        /// <summary>
        /// 检查点是否在下边界外
        /// </summary>
        /// <param name="point">点</param>
        /// <param name="distance">距离</param>
        /// <returns>是否在下边界外</returns>
        public override bool IsPointOutsideBottom(Vector2 point, out float distance)
        {
            distance = 0;
            return false;
        }
        

        /// <summary>
        /// 清理舞台场域
        /// </summary>
        public override void Clear()
        {
            for(int i = 0; i < backgroundPools.Count; i++)
            {
                backgroundPools[i].Destroy();
            }

            backgroundPools.Clear();
        }
    }
}