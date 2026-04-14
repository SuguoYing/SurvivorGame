using System.Collections.Generic;
using ToolKit.Pool;
using Unity.VisualScripting;
using UnityEngine;

namespace SurvivorGame
{
    public abstract class ChunkGroundBehaviour:AbstractGroundBehavior
    {
        /// <summary>
        /// 舞台区块对象池列表
        /// </summary>
        protected List<PoolComponent<AbstractStageChunk>> Pools;

        public override void Init(StageGroundData stageGroundData)
        {
            base.Init(stageGroundData);
            Pools = new List<PoolComponent<AbstractStageChunk>>();
            foreach (var background in stageGroundData.GetBackgroundPrefabs())
            {
                var pool = new PoolComponent<AbstractStageChunk>(background, 3,this.transform);
                Pools.Add(pool);
            }
            
        }

        public override void Clear()
        {
            for(int i = 0; i < Pools.Count; i++)
            {
                Pools[i].Destroy();
            }

            Pools.Clear();
        }
    }
}