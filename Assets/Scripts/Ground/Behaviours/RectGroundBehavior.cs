
using System.Collections.Generic;
using ToolKit.Extensions;
using UnityEngine;

namespace SurvivorGame
{
    /// <summary>
    /// 矩形舞台场域行为类，实现了固定大小的矩形舞台场域功能
    /// </summary>
    public class RectGroundBehavior : AbstractGroundBehavior
    {
        /// <summary>
        /// 舞台区块
        /// </summary>
        private StageSpriteChunk spriteChunk;

        /// <summary>
        /// 边界列表
        /// </summary>
        private List<Transform> borders = new();

        /// <summary>
        /// 初始化矩形舞台场域
        /// </summary>
        /// <param name="stageGroundData">舞台场域数据</param>
        public override void Init(StageGroundData stageGroundData)
        {
            base.Init(stageGroundData);

            // 实例化舞台区块
            spriteChunk = Object.Instantiate(stageGroundData.GetBackgroundPrefabs().Random()).GetComponent<StageSpriteChunk>();

            spriteChunk.transform.position = Vector3.zero;
            spriteChunk.transform.rotation = Quaternion.identity;
            spriteChunk.transform.localScale = Vector3.one;

            // 添加顶部边界
            if (stageGroundData.TopPrefab != null)
            {
                var topBorder = Object.Instantiate(stageGroundData.TopPrefab).GetComponent<Transform>();
                topBorder.transform.position = Vector3.up * spriteChunk.Size.y;
                borders.Add(topBorder);
            }

            // 添加底部边界
            if (stageGroundData.BottomPrefab != null)
            {
                var bottomBorder = Object.Instantiate(stageGroundData.BottomPrefab).GetComponent<Transform>();
                bottomBorder.transform.position = Vector3.down * spriteChunk.Size.y;
                borders.Add(bottomBorder);
            }

            // 添加左侧边界
            if (stageGroundData.LeftPrefab != null)
            {
                var leftBorder = Object.Instantiate(stageGroundData.LeftPrefab).GetComponent<Transform>();
                leftBorder.transform.position = Vector3.left * spriteChunk.Size.x;
                borders.Add(leftBorder);
            }

            // 添加右侧边界
            if (stageGroundData.RightPrefab != null)
            {
                var rightBorder = Object.Instantiate(stageGroundData.RightPrefab).GetComponent<Transform>();
                rightBorder.transform.position = Vector3.right * spriteChunk.Size.x;
                borders.Add(rightBorder);
            }

            // 添加左上角边界
            if (stageGroundData.TopLeftPrefab != null)
            {
                var topLeftCorner = Object.Instantiate(stageGroundData.TopLeftPrefab).GetComponent<Transform>();
                topLeftCorner.transform.position = new Vector2(-spriteChunk.Size.x, spriteChunk.Size.y);
                borders.Add(topLeftCorner);
            }

            // 添加右上角边界
            if (stageGroundData.TopRightPrefab != null)
            {
                var topRightCorner = Object.Instantiate(stageGroundData.TopRightPrefab).GetComponent<Transform>();
                topRightCorner.transform.position = new Vector2(spriteChunk.Size.x, spriteChunk.Size.y);
                borders.Add(topRightCorner);
            }

            // 添加左下角边界
            if (stageGroundData.BottomLeftPrefab != null)
            {
                var bottomLeftCorner = Object.Instantiate(stageGroundData.BottomLeftPrefab).GetComponent<Transform>();
                bottomLeftCorner.transform.position = new Vector2(-spriteChunk.Size.x, -spriteChunk.Size.y);
                borders.Add(bottomLeftCorner);
            }

            // 添加右下角边界
            if (stageGroundData.BottomRightPrefab != null)
            {
                var bottomRightCorner = Object.Instantiate(stageGroundData.BottomRightPrefab).GetComponent<Transform>();
                bottomRightCorner.transform.position = new Vector2(spriteChunk.Size.x, -spriteChunk.Size.y);
                borders.Add(bottomRightCorner);
            }
        }

        /// <summary>
        /// 每帧更新
        /// </summary>
        public override void OnUpdate()
        {

        }

        /// <summary>
        /// 验证位置是否有效
        /// </summary>
        /// <param name="position">位置</param>
        /// <returns>位置是否有效</returns>
        public override bool ValidatePosition(Vector2 position)
        {
            if (position.x > spriteChunk.transform.position.x + spriteChunk.Size.x / 2) return false;
            if (position.x < spriteChunk.transform.position.x - spriteChunk.Size.x / 2) return false;

            if (position.y > spriteChunk.transform.position.y + spriteChunk.Size.y / 2) return false;
            if (position.y < spriteChunk.transform.position.y - spriteChunk.Size.y / 2) return false;

            return true;
        }

        /// <summary>
        /// 获取边界上的随机位置
        /// </summary>
        /// <returns>边界上的随机位置</returns>
        public override Vector2 GetRandomPositionOnBorder()
        {
            Vector2 randomPoint = Random.insideUnitCircle.normalized * Mathf.Max(spriteChunk.Size.x, spriteChunk.Size.y);

            if (randomPoint.x > spriteChunk.Size.x / 2) randomPoint.x = spriteChunk.Size.x / 2;
            if (randomPoint.x < -spriteChunk.Size.x / 2) randomPoint.x = -spriteChunk.Size.x / 2;

            if (randomPoint.y > spriteChunk.Size.y / 2) randomPoint.y = spriteChunk.Size.y / 2;
            if (randomPoint.y < -spriteChunk.Size.y / 2) randomPoint.y = -spriteChunk.Size.y / 2;

            return randomPoint + spriteChunk.transform.position.XY();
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
            var desiredPosition = playerPosition + offset;

            if (fence is CircleFenceBehavior circleFence)
            {
                bool tooCloseToLeftBorder = desiredPosition.x - circleFence.Radius < -spriteChunk.Size.x / 2;
                bool tooCloseToRightBorder = desiredPosition.x + circleFence.Radius > spriteChunk.Size.x / 2;

                if (tooCloseToLeftBorder && tooCloseToRightBorder) 
                {
                    desiredPosition.x = 0;
                } else if (tooCloseToLeftBorder)
                {
                    desiredPosition.x = -spriteChunk.Size.x / 2 + circleFence.Radius;
                } else if (tooCloseToRightBorder)
                {
                    desiredPosition.x = spriteChunk.Size.x / 2 - circleFence.Radius;
                }

                bool tooCloseToTopBorder = desiredPosition.y + circleFence.Radius > spriteChunk.Size.y / 2;
                bool tooCloseToBottomBorder = desiredPosition.y - circleFence.Radius < -spriteChunk.Size.y / 2;

                if (tooCloseToTopBorder && tooCloseToBottomBorder)
                {
                    desiredPosition.y = 0;
                }
                else if (tooCloseToTopBorder)
                {
                    desiredPosition.y = spriteChunk.Size.y / 2 - circleFence.Radius;
                }
                else if (tooCloseToBottomBorder)
                {
                    desiredPosition.y = -spriteChunk.Size.y / 2 + circleFence.Radius;
                }
            }
            else if (fence is RectFenceBehavior rectFence)
            {
                bool tooCloseToLeftBorder = desiredPosition.x - rectFence.Width / 2 < -spriteChunk.Size.x / 2;
                bool tooCloseToRightBorder = desiredPosition.x + rectFence.Width / 2 > spriteChunk.Size.x / 2;

                if (tooCloseToLeftBorder && tooCloseToRightBorder)
                {
                    desiredPosition.x = 0;
                }
                else if (tooCloseToLeftBorder)
                {
                    desiredPosition.x = -spriteChunk.Size.x / 2 + rectFence.Width / 2;
                }
                else if (tooCloseToRightBorder)
                {
                    desiredPosition.x = spriteChunk.Size.x / 2 - rectFence.Width / 2;
                }

                bool tooCloseToTopBorder = desiredPosition.y + rectFence.Height / 2 > spriteChunk.Size.y / 2;
                bool tooCloseToBottomBorder = desiredPosition.y - rectFence.Height / 2 < -spriteChunk.Size.y / 2;

                if (tooCloseToTopBorder && tooCloseToBottomBorder)
                {
                    desiredPosition.y = 0;
                }
                else if (tooCloseToTopBorder)
                {
                    desiredPosition.y = spriteChunk.Size.y / 2 - rectFence.Height / 2;
                }
                else if (tooCloseToBottomBorder)
                {
                    desiredPosition.y = -spriteChunk.Size.y / 2 + rectFence.Height / 2;
                }
            }

            return desiredPosition;
        }

        /// <summary>
        /// 检查点是否在右边界外
        /// </summary>
        /// <param name="point">点</param>
        /// <param name="distance">距离</param>
        /// <returns>是否在右边界外</returns>
        public override bool IsPointOutsideRight(Vector2 point, out float distance)
        {
            bool result = point.x > spriteChunk.RightBound;
            distance = result ? point.x - spriteChunk.RightBound : 0;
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
            bool result = point.x < spriteChunk.LeftBound;
            distance = result ? spriteChunk.LeftBound - point.x : 0;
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
            bool result = point.y > spriteChunk.TopBound;
            distance = result ? point.y - spriteChunk.TopBound : 0;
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
            bool result = point.y < spriteChunk.BottomBound;
            distance = result ? spriteChunk.BottomBound - point.y : 0;
            return result;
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

            float tx1, tx2, ty1, ty2;

            // Create rectangle with offset
            var rect = new Rect(spriteChunk.LeftBound + offset, spriteChunk.BottomBound + offset, (spriteChunk.Size.x - offset) * 2, (spriteChunk.Size.y - offset) * 2);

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

            var tEnter = Mathf.Max(tx1, ty1);
            var tExit = Mathf.Min(tx2, ty2);

            // No intersection
            if (tExit < 0f || tEnter > tExit) return start;

            return start + path * tExit;
        }
        

        /// <summary>
        /// 清理舞台场域
        /// </summary>
        public override void Clear()
        {
            Object.Destroy(spriteChunk.gameObject);

            for(int i = 0; i < borders.Count; i++)
            {
                Object.Destroy(borders[i].gameObject);
            }

            borders.Clear();
        }
    }
}