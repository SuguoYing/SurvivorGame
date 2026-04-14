using ToolKit.Easing;
using ToolKit.Pool;
using System.Collections.Generic;
using ToolKit.Extensions;
using UnityEngine;

namespace SurvivorGame
{
    /// <summary>
    /// 无尽舞台场域行为类，实现了无限生成舞台区块的功能
    /// </summary>
    public class EndlessGroundBehavior : ChunkGroundBehaviour
    {
        
        /// <summary>
        /// 舞台区块二维列表，存储所有活跃的舞台区块
        /// </summary>
        private readonly List<List<AbstractStageChunk>> chunks = new();

        /// <summary>
        /// 是否等待初始化完成
        /// </summary>
        private bool wait = false;

        /// <summary>
        /// 初始化无尽舞台场域
        /// </summary>
        /// <param name="stageGroundData">舞台场域数据</param>
        public override void Init(StageGroundData stageGroundData)
        {
            base.Init(stageGroundData);

            // 创建初始舞台区块
            var row = new List<AbstractStageChunk>();
            var chunk = base.Pools.Random().GetEntity();

            chunk.transform.position = Vector3.zero;
            chunk.transform.rotation = Quaternion.identity;
            chunk.transform.localScale = Vector3.one;
            row.Add(chunk);
            chunks.Add(row);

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
            CheckForEmptyField();
            TryAddTopRow();
            TryAddBottomRow();
            TryAddLeftColumn();
            TryAddRightColumn();
        }

        /// <summary>
        /// 尝试添加顶部行
        /// </summary>
        private void TryAddTopRow()
        {
            if (chunks[0][0].HasEmptyTop)
            {
                var newTopRow = new List<AbstractStageChunk>();

                var columnCounts = chunks[0].Count;

                for (int i = 0; i < columnCounts; i++)
                {
                    var chunk = base.Pools.Random().GetEntity();
                    var chunkBellow = chunks[0][i];

                    chunk.transform.position = chunkBellow.transform.position + Vector3.up * chunk.Size.y;
                    chunk.transform.rotation = Quaternion.identity;
                    chunk.transform.localScale = Vector3.one;

                    newTopRow.Add(chunk);
                }

                chunks.Insert(0, newTopRow);
            }
        }

        /// <summary>
        /// 尝试添加底部行
        /// </summary>
        private void TryAddBottomRow()
        {
            if (chunks[^1][^1].HasEmptyBottom)
            {
                var newBottomRow = new List<AbstractStageChunk>();

                var columnCounts = chunks[0].Count;

                for (int i = 0; i < columnCounts; i++)
                {
                    var chunk = base.Pools.Random().GetEntity();
                    var chunkOnTop = chunks[^1][i];

                    chunk.transform.position = chunkOnTop.transform.position + Vector3.down * chunk.Size.y;
                    chunk.transform.rotation = Quaternion.identity;
                    chunk.transform.localScale = Vector3.one;

                    newBottomRow.Add(chunk);
                }

                chunks.Add(newBottomRow);
            }
        }

        /// <summary>
        /// 尝试添加左侧列
        /// </summary>
        private void TryAddLeftColumn()
        {
            if (chunks[0][0].HasEmptyLeft)
            {
                for(int i = 0; i < chunks.Count; i++)
                {
                    var row = chunks[i];

                    var chunk = base.Pools.Random().GetEntity();
                    var chunkOnRight = chunks[i][0];

                    chunk.transform.position = chunkOnRight.transform.position + Vector3.left * chunk.Size.x;
                    chunk.transform.rotation = Quaternion.identity;
                    chunk.transform.localScale = Vector3.one;

                    row.Insert(0, chunk);
                }
            }
        }

        /// <summary>
        /// 尝试添加右侧列
        /// </summary>
        private void TryAddRightColumn()
        {
            if (chunks[^1][^1].HasEmptyRight)
            {
                for (int i = 0; i < chunks.Count; i++)
                {
                    var row = chunks[i];

                    var chunk = base.Pools.Random().GetEntity();
                    var chunkOnLeft = chunks[i][^1];

                    chunk.transform.position = chunkOnLeft.transform.position + Vector3.right * chunk.Size.x;
                    chunk.transform.rotation = Quaternion.identity;
                    chunk.transform.localScale = Vector3.one;

                    row.Add(chunk);
                }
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

            CheckTopRow();
            CheckForEmptyField();
            CheckLeftColumn();
            CheckForEmptyField();
            CheckRightColumn();
            CheckForEmptyField();
            CheckBottomRow();
            CheckForEmptyField();
        }

        /// <summary>
        /// 检查舞台是否为空
        /// </summary>
        private void CheckForEmptyField()
        {
            if(chunks.Count > 0)
            {
                if (chunks[0].Count > 0) return;
            }

            // 清空并重新创建初始区块
            chunks.Clear();

            var row = new List<AbstractStageChunk>();
            var chunk = base.Pools.Random().GetEntity();

            chunk.transform.position = PlayerController.Player.transform.position.SetZ(0);
            chunk.transform.rotation = Quaternion.identity;
            chunk.transform.localScale = Vector3.one;

            row.Add(chunk);
            chunks.Add(row);
        }

        /// <summary>
        /// 检查顶部行是否可见
        /// </summary>
        private void CheckTopRow()
        {
            if (!chunks[0][0].IsVisible)
            {
                if (!chunks[0][^1].IsVisible)
                {
                    RemoveTopRow();
                }
            }
        }

        /// <summary>
        /// 检查左侧列是否可见
        /// </summary>
        private void CheckLeftColumn()
        {
            if (!chunks[0][0].IsVisible)
            {
                if (!chunks[^1][0].IsVisible)
                {
                    RemoveLeftColumn();
                }
            }
        }

        /// <summary>
        /// 检查右侧列是否可见
        /// </summary>
        private void CheckRightColumn()
        {
            if (!chunks[^1][^1].IsVisible)
            {
                if (!chunks[0][^1].IsVisible)
                {
                    RemoveRightColumn();
                }
            }
        }

        /// <summary>
        /// 检查底部行是否可见
        /// </summary>
        private void CheckBottomRow()
        {
            if (!chunks[^1][^1].IsVisible)
            {
                if (!chunks[^1][0].IsVisible)
                {
                    RemoveBottomRow();
                }
            }
        }

        /// <summary>
        /// 移除顶部行
        /// </summary>
        private void RemoveTopRow()
        {
            var topRow = chunks[0];

            for (int i = 0; i < topRow.Count; i++)
            {
                var chunk = topRow[i];
                chunk.Clear();
            }

            topRow.Clear();
            chunks.RemoveAt(0);
        }

        /// <summary>
        /// 移除左侧列
        /// </summary>
        private void RemoveLeftColumn()
        {
            for (int i = 0; i < chunks.Count; i++)
            {
                var row = chunks[i];

                row[0].Clear();
                row.RemoveAt(0);
            }
        }

        /// <summary>
        /// 移除右侧列
        /// </summary>
        private void RemoveRightColumn()
        {
            for (int i = 0; i < chunks.Count; i++)
            {
                var row = chunks[i];

                row[^1].Clear();
                row.RemoveAt(row.Count - 1);
            }
        }

        /// <summary>
        /// 移除底部行
        /// </summary>
        private void RemoveBottomRow()
        {
            var bottomRow = chunks[^1];

            for (int i = 0; i < bottomRow.Count; i++)
            {
                var chunk = bottomRow[i];
                chunk.Clear();
            }

            bottomRow.Clear();
            chunks.RemoveAt(chunks.Count - 1);
        }

        #endregion

        /// <summary>
        /// 验证位置是否有效
        /// </summary>
        /// <param name="position">位置</param>
        /// <returns>位置是否有效</returns>
        public override bool ValidatePosition(Vector2 position) => true;

        /// <summary>
        /// 获取边界上的随机位置
        /// </summary>
        /// <returns>边界上的随机位置</returns>
        public override Vector2 GetRandomPositionOnBorder() => Vector2.zero;

        /// <summary>
        /// 获取Boss生成位置
        /// </summary>
        /// <param name="fence">Boss围栏</param>
        /// <param name="offset">偏移量</param>
        /// <returns>Boss生成位置</returns>
        public override Vector2 GetBossSpawnPosition(BossFenceBehavior fence, Vector2 offset)
        {
            var playerPosition = PlayerController.Player.transform.position.XY();
            return playerPosition + offset;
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
        /// 获取交点
        /// </summary>
        /// <param name="start">起点</param>
        /// <param name="end">终点</param>
        /// <param name="offset">偏移量</param>
        /// <returns>交点</returns>
        public override Vector2 GetIntersectionPoint(Vector2 start, Vector2 end, float offset)
        {
            return end;
        }
    }
}