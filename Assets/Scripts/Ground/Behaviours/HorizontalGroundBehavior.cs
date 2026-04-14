using ToolKit.Easing;
using ToolKit.Pool;
using System.Collections.Generic;
using ToolKit.Extensions;
using UnityEngine;

namespace SurvivorGame
{
    /// <summary>
    /// 水平舞台场域行为类，实现了水平滚动的舞台场域功能
    /// </summary>
    public class HorizontalGroundBehavior : AbstractGroundBehavior
    {
        /// <summary>
        /// 背景区块对象池列表
        /// </summary>
        private List<PoolComponent<StageSpriteChunk>> backgroundPools;
        /// <summary>
        /// 顶部边界对象池
        /// </summary>
        private PoolComponent<Transform> topPool;
        /// <summary>
        /// 底部边界对象池
        /// </summary>
        private PoolComponent<Transform> bottomPool;

        /// <summary>
        /// 舞台区块列表
        /// </summary>
        private List<StageSpriteChunk> chunks = new List<StageSpriteChunk>();

        /// <summary>
        /// 是否等待初始化完成
        /// </summary>
        private bool wait = false;

        /// <summary>
        /// 初始化水平舞台场域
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

            // 初始化顶部边界对象池
            if (stageGroundData.LeftPrefab != null)
            {
                topPool = new PoolComponent<Transform>("Field Top Border", stageGroundData.TopPrefab, 4);
            }

            // 初始化底部边界对象池
            if (stageGroundData.RightPrefab != null)
            {
                bottomPool = new PoolComponent<Transform>("Field Bottom Border", stageGroundData.BottomPrefab, 4);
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
        private void CheckForNewChunks()
        {
            TryAddRightRow();
            TryAddLeftRow();
        }

        /// <summary>
        /// 尝试添加右侧行
        /// </summary>
        private void TryAddRightRow()
        {
            if (chunks[0].HasEmptyRight)
            {
                var chunk = backgroundPools.Random().GetEntity();
                var chunkBellow = chunks[0];

                chunk.transform.position = chunkBellow.transform.position + Vector3.right * chunk.Size.y;
                chunk.transform.rotation = Quaternion.identity;
                chunk.transform.localScale = Vector3.one;

                AddBordersToChunk(chunk);
                chunks.Insert(0, chunk);
            }
        }

        /// <summary>
        /// 尝试添加左侧行
        /// </summary>
        private void TryAddLeftRow()
        {
            if (chunks[^1].HasEmptyLeft)
            {
                var chunk = backgroundPools.Random().GetEntity();
                var chunkOnTop = chunks[^1];

                chunk.transform.position = chunkOnTop.transform.position + Vector3.left * chunk.Size.y;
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
        private void AddBordersToChunk(StageSpriteChunk spriteChunk)
        {
            if (topPool != null)
            {
                var topBorder = topPool.GetEntity();
                topBorder.transform.position = spriteChunk.transform.position + Vector3.up * spriteChunk.Size.y;

                spriteChunk.AddBorder(topBorder);
            }

            if (bottomPool != null)
            {
                var bottomBorder = bottomPool.GetEntity();
                bottomBorder.transform.position = spriteChunk.transform.position + Vector3.down * spriteChunk.Size.y;

                spriteChunk.AddBorder(bottomBorder);
            }
        }

        #endregion

        #region Remove Invisible Chunks

        /// <summary>
        /// 移除不可见的舞台区块
        /// </summary>
        private void RemoveInvisibleChunks()
        {
            if (chunks.Count == 0) return;

            CheckRightRow();
            CheckLeftRow();
        }

        /// <summary>
        /// 检查右侧行是否可见
        /// </summary>
        private void CheckRightRow()
        {
            if (!chunks[0].IsVisible)
            {
                RemoveRightRow();
            }
        }

        /// <summary>
        /// 检查左侧行是否可见
        /// </summary>
        private void CheckLeftRow()
        {
            if (!chunks[^1].IsVisible)
            {
                RemoveLeftRow();
            }
        }

        /// <summary>
        /// 移除右侧行
        /// </summary>
        private void RemoveRightRow()
        {
            chunks[0].Clear();
            chunks.RemoveAt(0);
        }

        /// <summary>
        /// 移除左侧行
        /// </summary>
        private void RemoveLeftRow()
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
            if (position.y > chunks[0].transform.position.y + chunks[0].Size.y / 2) return false;
            if (position.y < chunks[0].transform.position.y - chunks[0].Size.y / 2) return false;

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

            float ty1, ty2;

            // Create rectangle with offset
            var rect = new Rect(chunks[0].LeftBound + offset, chunks[0].BottomBound + offset, (chunks[0].Size.x - offset) * 2, (chunks[0].Size.y - offset) * 2);

            // Y axis
            if (Mathf.Abs(path.y) > Mathf.Epsilon)
            {
                // Calculate intersection points
                ty1 = (rect.yMin - start.y) / path.y;
                ty2 = (rect.yMax - start.y) / path.y;

                // Swapping if needed
                if (ty1 > ty2) (ty1, ty2) = (ty2, ty1);
            }
            else
            {
                // No intersection
                ty1 = float.NegativeInfinity;
                ty2 = float.PositiveInfinity;
            }

            var tEnter = ty1;
            var tExit = ty2;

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
                if(circleFence.Radius < chunks[0].Size.y / 2f)
                {
                    circleFence.SetRadiusOverride(chunks[0].Size.y / 2f * 1.1f);
                }

                var positionWithOffset = new Vector2(playerPosition.x, offset.y);
                if(Vector3.Distance(positionWithOffset, playerPosition) < circleFence.Radius)
                {
                    return positionWithOffset;
                } else
                {
                    return new Vector2(playerPosition.x, 0);
                }
            }
            else if(fence is RectFenceBehavior rectFence)
            {
                if(rectFence.Height < chunks[0].Size.y)
                {
                    rectFence.SetSizeOverride(rectFence.Width, chunks[0].Size.x * 1.1f);
                }

                return new Vector2(playerPosition.x, 0);
            }

            return playerPosition + offset;
        }

        /// <summary>
        /// 获取边界上的随机位置
        /// </summary>
        /// <returns>边界上的随机位置</returns>
        public override Vector2 GetRandomPositionOnBorder()
        {
            float y = Random.Range(-chunks[0].Size.y / 2, chunks[0].Size.y / 2) + chunks[0].transform.position.y;

            float sign = Random.Range(0, 2) * 2 - 1;
            float x = PlayerController.Player.transform.position.x + CameraManager.HalfWidth * 1.05f * sign;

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
            distance = 0;
            return false;
        }

        /// <summary>
        /// 检查点是否在左边界外
        /// </summary>
        /// <param name="point">点</param>
        /// <param name="distance">距离</param>
        /// <returns>是否在左边界外</returns>
        public override bool IsPointOutsideLeft(Vector2 point, out float distance)
        {
            distance = 0;
            return false;
        }

        /// <summary>
        /// 检查点是否在上边界外
        /// </summary>
        /// <param name="point">点</param>
        /// <param name="distance">距离</param>
        /// <returns>是否在上边界外</returns>
        public override bool IsPointOutsideTop(Vector2 point, out float distance)
        {
            bool result = point.y > chunks[0].TopBound;
            distance = result ? point.y - chunks[0].TopBound : 0;
            return result;
        }

        /// <summary>
        /// 检查点是否在下边界外
        /// </summary>
        /// <param name="point">点</param>
        /// <param name="distance">距离</param>
        /// <returns>是否在下边界外</returns>
        public override bool IsPointOutsideBottom(Vector2 point, out float distance)
        {
            bool result = point.y < chunks[0].BottomBound;
            distance = result ? chunks[0].BottomBound - point.y : 0;
            return result;
        }
        

        /// <summary>
        /// 清理舞台场域
        /// </summary>
        public override void Clear()
        {
            for (int i = 0; i < backgroundPools.Count; i++)
            {
                backgroundPools[i].Destroy();
            }

            backgroundPools.Clear();
        }
    }
}