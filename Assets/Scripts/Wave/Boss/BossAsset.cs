
using UnityEngine;
using UnityEngine.Playables;

namespace SurvivorGame
{
    public class BossAsset : PlayableAsset
    {
        [Header("Boss类别")]
        [SerializeField] BossType bossType;
        public BossType BossType => bossType;
        
        [Header("Boos UI 提示")]
        [SerializeField, Min(1f)] private float bossUIWarningDuration = 2f;
        
        [Header("Boss 红色圈圈")]
        [SerializeField, Min(1f)] private float bossRedCircleSpawnDuration = 1f;
        [SerializeField, Min(1f)] private float bossRedCircleStayDuration = 2f;

        [Header("Boss 位置")]
        [SerializeField] private Vector2 bossSpawnOffsetFromPlayer = Vector2.up * 1.5f;
        
        [Header("Boss 死亡掉落")]
        [SerializeField] private bool shouldSpawnChest;

        public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
        {
            var cameraPlayable = ScriptPlayable<BossBehavior>.Create(graph);

            BossBehavior bossBehavior = cameraPlayable.GetBehaviour();

            bossBehavior.BossType = bossType;
            bossBehavior.ShouldSpawnChest = shouldSpawnChest;
            bossBehavior.WarningDuration = bossUIWarningDuration;
            bossBehavior.BossSpawnOffset = bossSpawnOffsetFromPlayer;
            bossBehavior.BossRedCircleSpawnDuration = bossRedCircleSpawnDuration;
            bossBehavior.BossRedCircleStayDuration = bossRedCircleStayDuration;

            return cameraPlayable;
        }
    }
}