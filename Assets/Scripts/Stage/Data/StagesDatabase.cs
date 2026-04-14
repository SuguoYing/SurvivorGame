using System.Collections.Generic;
using UnityEngine;

namespace SurvivorGame
{
    [CreateAssetMenu(fileName = "Stage Database", menuName = "SO/Stages Database")]
    public class StagesDatabase : ScriptableObject
    {
        [SerializeField] List<StageData> stages;

        public int StagesCount => stages.Count;

        public StageData GetStage(int stageId)
        {
            return stages[stageId];
        }
    }
}