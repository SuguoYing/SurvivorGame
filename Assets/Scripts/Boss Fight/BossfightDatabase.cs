using System.Collections.Generic;
using UnityEngine;

namespace SurvivorGame
{
    [CreateAssetMenu(fileName = "Bossfight Database", menuName = "SO/Bossfight Database")]
    public class BossfightDatabase : ScriptableObject
    {
        [SerializeField] List<BossfightData> bossfights;

        public int BossfightsCount => bossfights.Count;

        public BossfightData GetBossfight(BossType bossType)
        {
            for(int i = 0; i < bossfights.Count; i++)
            {
                var bossfight = bossfights[i];

                if(bossfight.bossType == bossType) return bossfight;
            }

            return null;
        }
    }
}