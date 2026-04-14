using UnityEngine;

namespace SurvivorGame
{
    /// <summary>
    /// 抽象舞台场域行为类，实现了IFieldBehavior接口，提供基础功能
    /// </summary>
    [System.Serializable]
    public abstract class AbstractGroundBehavior:MonoBehaviour
    {
        /// <summary>
        /// 舞台场域数据
        /// </summary>
        public StageGroundData data;

        /// <summary>
        /// 清理舞台场域
        /// </summary>
        public abstract void Clear();
        
        /// <summary>
        /// 获取Boss生成位置
        /// </summary>
        /// <param name="fence">Boss围栏</param>
        /// <param name="offset">偏移量</param>
        /// <returns>Boss生成位置</returns>
        public abstract Vector2 GetBossSpawnPosition(BossFenceBehavior fence, Vector2 offset);
        
        /// <summary>
        /// 获取边界上的随机位置
        /// </summary>
        /// <returns>边界上的随机位置</returns>
        public abstract Vector2 GetRandomPositionOnBorder();
        
        /// <summary>
        /// 检查点是否在下边界外
        /// </summary>
        /// <param name="point">点</param>
        /// <param name="distance">距离</param>
        /// <returns>是否在下边界外</returns>
        public abstract bool IsPointOutsideBottom(Vector2 point, out float distance);
        
        /// <summary>
        /// 检查点是否在左边界外
        /// </summary>
        /// <param name="point">点</param>
        /// <param name="distance">距离</param>
        /// <returns>是否在左边界外</returns>
        public abstract bool IsPointOutsideLeft(Vector2 point, out float distance);
        
        /// <summary>
        /// 检查点是否在右边界外
        /// </summary>
        /// <param name="point">点</param>
        /// <param name="distance">距离</param>
        /// <returns>是否在右边界外</returns>
        public abstract bool IsPointOutsideRight(Vector2 point, out float distance);
        
        /// <summary>
        /// 检查点是否在上边界外
        /// </summary>
        /// <param name="point">点</param>
        /// <param name="distance">距离</param>
        /// <returns>是否在上边界外</returns>
        public abstract bool IsPointOutsideTop(Vector2 point, out float distance);
        
        /// <summary>
        /// 每帧更新
        /// </summary>
        public abstract void OnUpdate();
        
        /// <summary>
        /// 验证位置是否有效
        /// </summary>
        /// <param name="position">位置</param>
        /// <returns>位置是否有效</returns>
        public abstract bool ValidatePosition(Vector2 position);
        
        /// <summary>
        /// 获取交点
        /// </summary>
        /// <param name="start">起点</param>
        /// <param name="end">终点</param>
        /// <param name="offset">偏移量</param>
        /// <returns>交点</returns>
        public abstract Vector2 GetIntersectionPoint(Vector2 start, Vector2 end, float offset);

        /// <summary>
        /// 初始化舞台场域
        /// </summary>
        /// <param name="stageGroundData">舞台场域数据</param>
        public virtual void Init(StageGroundData stageGroundData)
        {
            data = stageGroundData;
        }
    }
}