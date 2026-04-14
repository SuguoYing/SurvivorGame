using UnityEngine;
using UnityEngine.Playables;

namespace SurvivorGame
{
    public class BurstWaveAsset : WaveAsset
    {
        [Header("Burst Settings")]
        [SerializeField, Min(1)] private int enemiesCount = 1;
        [SerializeField, Min(1)] private int burstCount = 1;

        public override int EnemiesCount => (int)(enemiesCount * 1.2f);

        public BurstWaveBehavior Template;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var wavePlayable = ScriptPlayable<BurstWaveBehavior>.Create(graph, Template);
            BurstWaveBehavior burstWaveBehavior = wavePlayable.GetBehaviour();

            burstWaveBehavior.EnemyType = EnemyType;
            
            burstWaveBehavior.BurstCount = burstCount;
            burstWaveBehavior.EnemiesCount = enemiesCount;

            burstWaveBehavior.WaveOverride = waveOverride;
            burstWaveBehavior.CircularSpawn = circularSpawn;

            return wavePlayable;
        }
    }
}