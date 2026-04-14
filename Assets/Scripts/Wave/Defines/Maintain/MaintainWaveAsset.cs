using UnityEngine;
using UnityEngine.Playables;

namespace SurvivorGame
{
    public class MaintainWaveAsset : WaveAsset
    {
        [Header("Maintain Settings")] 
        [SerializeField, Min(1)] private int enemiesCount = 1;

        public override int EnemiesCount => enemiesCount;

        public MaintainWaveBehavior template;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var wavePlayable = ScriptPlayable<MaintainWaveBehavior>.Create(graph, template);
            var waveData = wavePlayable.GetBehaviour();

            waveData.EnemyType = EnemyType;

            waveData.EnemiesCount = enemiesCount;
            waveData.WaveOverride = waveOverride;
            waveData.CircularSpawn = circularSpawn;

            return wavePlayable;
        }
    }
}