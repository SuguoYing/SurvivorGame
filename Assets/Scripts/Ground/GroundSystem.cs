
using System.Collections.Generic;
using ToolKit.Attributes;
using ToolKit.Extensions;
using ToolKit.Singleton;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Playables;

namespace SurvivorGame
{
    /// <summary>
    /// 舞台场域管理器类，负责管理舞台场域的创建和更新
    /// </summary>
    public class GroundSystem : MonoSingleton<GroundSystem>
    {
        // Boss战斗数据库
        [SerializeField] BossfightDatabase bossfightDatabase;
        
        public Transform groundTransform;
        // 当前Boss围栏
        [ReadOnly] public BossFenceBehavior curBossFence;
        
        // 舞台场域行为
        [ReadOnly] public AbstractGroundBehavior groundBehaviour;
        
        /// <summary>
        /// Boss围栏字典
        /// </summary>
        private Dictionary<BossType, BossFenceBehavior> fences;
        
        /// <summary>
        /// 初始化舞台场域管理器
        /// </summary>
        /// <param name="stageData">舞台数据</param>
        /// <param name="director"> playable director</param>
        public void Init(StageData stageData, PlayableDirector director)
        {
            if (groundTransform == null)
            {
                groundTransform = new GameObject("Ground").transform;
                groundTransform.SetParent(null);
            }
            // 根据舞台类型创建相应的场域行为
            switch (stageData.stageGroundType)
            {
                case StageGroundType.Endless: groundBehaviour = groundTransform .AddComponent<EndlessGroundBehavior>(); break;
                case StageGroundType.VerticalEndless: groundBehaviour = groundTransform.AddComponent<VerticalGroundBehavior>(); break;
                case StageGroundType.HorizontalEndless: groundBehaviour = groundTransform.AddComponent<HorizontalGroundBehavior>(); break;
                case StageGroundType.Rect: groundBehaviour = groundTransform.AddComponent<RectGroundBehavior>(); break;
            }
            var chunkComponent = stageData.stageGroundData.GetBackgroundPrefabs()[0].GetComponent<AbstractStageChunk>();
            if (chunkComponent is StageTilemapChunk)
            {
                var grid = this.groundTransform.AddComponent<Grid>();
                grid.cellLayout = GridLayout.CellLayout.Rectangle;
                grid.cellSwizzle = GridLayout.CellSwizzle.XYZ;
                grid.cellSize = new Vector3(1, 1, 0);
                grid.cellGap = Vector3.zero;
            }
            // 初始化场域
            groundBehaviour.Init(stageData.stageGroundData);

            // 初始化Boss围栏字典
            fences = new Dictionary<BossType, BossFenceBehavior>();

            // 获取所有Boss资产
            var bossAssets = director.GetAssets<BossTrack, BossAsset>();

            // 为每个Boss创建围栏
            for(int i = 0; i < bossAssets.Count; i++)
            {
                var bossAsset = bossAssets[i];
                var bossData = bossfightDatabase.GetBossfight(bossAsset.BossType);

                if (!fences.ContainsKey(bossData.bossType))
                {
                    var fence = Instantiate(bossData.fencePrefab).GetComponent<BossFenceBehavior>();
                    fence.gameObject.SetActive(false);
                    fence.Init();

                    fences.Add(bossData.bossType, fence);
                }
            }
        }

        /// <summary>
        /// 生成Boss围栏
        /// </summary>
        /// <param name="bossType">Boss类型</param>
        /// <param name="offset">偏移量</param>
        /// <returns>围栏中心位置</returns>
        public Vector2 SpawnFence(BossType bossType, Vector2 offset)
        {
            curBossFence = fences[bossType];

            var center = groundBehaviour.GetBossSpawnPosition(curBossFence, offset);

            curBossFence.SpawnFence(center);

            return center;
        }

        /// <summary>
        /// 移除Boss围栏
        /// </summary>
        public void RemoveFence()
        {
            curBossFence.RemoveFence();
            curBossFence = null;
        }
        
        /// <summary>
        /// 每帧更新
        /// </summary>
        private void Update()
        {
            groundBehaviour?.OnUpdate();
        }

        /// <summary>
        /// 验证位置是否有效
        /// </summary>
        /// <param name="position">位置</param>
        /// <param name="offset">偏移量</param>
        /// <param name="withFence">是否考虑围栏</param>
        /// <returns>位置是否有效</returns>
        public bool ValidatePosition(Vector2 position, Vector2 offset, bool withFence = true)
        {
            var isFenceValid = true;
            if(curBossFence != null && withFence)
            {
                isFenceValid = curBossFence.ValidatePosition(position, offset);
            }
            return Instance.groundBehaviour.ValidatePosition(position) && isFenceValid;
        }

        /// <summary>
        /// 获取交点
        /// </summary>
        /// <param name="start">起点</param>
        /// <param name="end">终点</param>
        /// <param name="offset">偏移量</param>
        /// <param name="withFence">是否考虑围栏</param>
        /// <returns>交点</returns>
        public virtual Vector2 GetIntersectionPoint(Vector2 start, Vector2 end, float offset, bool withFence)
        {
            if(curBossFence != null && withFence)
            {
                return curBossFence.GetIntersectionPoint(start, end, offset);
            }
            return Instance.groundBehaviour.GetIntersectionPoint(start, end, offset);
        }

        /// <summary>
        /// 获取边界上的随机位置
        /// </summary>
        /// <returns>边界上的随机位置</returns>
        public Vector2 GetRandomPositionOnBorder()
        {
            return Instance.groundBehaviour.GetRandomPositionOnBorder();
        }

        /// <summary>
        /// 检查点是否在右边界外
        /// </summary>
        /// <param name="point">点</param>
        /// <param name="distance">距离</param>
        /// <returns>是否在右边界外</returns>
        public bool IsPointOutsideFieldRight(Vector2 point, out float distance)
        {
            return groundBehaviour.IsPointOutsideRight(point, out distance);
        }

        /// <summary>
        /// 检查点是否在左边界外
        /// </summary>
        /// <param name="point">点</param>
        /// <param name="distance">距离</param>
        /// <returns>是否在左边界外</returns>
        public bool IsPointOutsideFieldLeft(Vector2 point, out float distance)
        {
            return groundBehaviour.IsPointOutsideLeft(point, out distance);
        }

        /// <summary>
        /// 检查点是否在上边界外
        /// </summary>
        /// <param name="point">点</param>
        /// <param name="distance">距离</param>
        /// <returns>是否在上边界外</returns>
        public bool IsPointOutsideFieldTop(Vector2 point, out float distance)
        {
            return groundBehaviour.IsPointOutsideTop(point, out distance);
        }

        /// <summary>
        /// 检查点是否在下边界外
        /// </summary>
        /// <param name="point">点</param>
        /// <param name="distance">距离</param>
        /// <returns>是否在下边界外</returns>
        public bool IsPointOutsideFieldBottom(Vector2 point, out float distance)
        {
            return groundBehaviour.IsPointOutsideBottom(point, out distance);
        }
    }
}