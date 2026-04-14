using UnityEngine;
using UnityEngine.Playables;

namespace SurvivorGame
{
    public class ContinuousWaveAsset : WaveAsset
    {
        [Header("Continuous Settings")]
        [SerializeField, Min(0.01f)] float continuousSpawnPerSecond = 1;

        public override int EnemiesCount => (int)(continuousSpawnPerSecond * duration / 2);

        public ContinuousWaveBehavior template;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var wavePlayable = ScriptPlayable<ContinuousWaveBehavior>.Create(graph, template);
            ContinuousWaveBehavior continuousWaveBehavior = wavePlayable.GetBehaviour();

            continuousWaveBehavior.EnemyType = EnemyType;
            continuousWaveBehavior.ContinuousSpawnPerSecond = continuousSpawnPerSecond;

            continuousWaveBehavior.WaveOverride = waveOverride;
            continuousWaveBehavior.CircularSpawn = circularSpawn;

            return wavePlayable;
        }
    }
}