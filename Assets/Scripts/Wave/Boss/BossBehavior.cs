using ToolKit.Easing;
using UnityEngine;
using UnityEngine.Playables;

namespace SurvivorGame
{
    public class BossBehavior : PlayableBehaviour
    {
        public BossType BossType { get; set; }
        public GameObject FencePrefab { get; set; }
        public bool ShouldSpawnChest { get; set; }

        public float WarningDuration { get; set; }
        public float BossRedCircleStayDuration { get; set; }
        public float BossRedCircleSpawnDuration { get; set; }
        public Vector2 BossSpawnOffset { get; set; }

        bool hasStarted = false;

        public override void OnBehaviourPlay(Playable playable, FrameData info)
        {
            if (hasStarted) return;

            hasStarted = true;

            StageController.Instance.GetGameHudPanel.ShowBossFightWarn();

            EasingManager.DoAfter(WarningDuration, () => {
                StageController.Director.Pause();

                StageController.Instance.GetGameHudPanel.HideBossFightWarn();

                // Doing it next frame because there still could be spawns during this one
                EasingManager.DoNextFrame().SetOnFinish(StageController.EnemiesSpawnerSystem.KillEveryEnemy);

                var bossSpawnPosition = StageController.FieldManager.SpawnFence(BossType, BossSpawnOffset);

                EasingManager.DoAfter(0.3f, () => 
                {
                    var data = StageController.EnemiesSpawnerSystem.GetBossData(BossType);
                    StageController.Instance.GetGameHudPanel.ShowBossHealthBar(data);
                });

                var warningPool = StageController.PoolsManager.GetPool("Warning Circle");
                var warning = warningPool.GetEntity<WarningCircleBehavior>();

                warning.transform.position = bossSpawnPosition;
                warning.Play(2, BossRedCircleSpawnDuration, BossRedCircleStayDuration, () => 
                {
                    var boss = StageController.EnemiesSpawnerSystem.SpawnBoss(BossType, bossSpawnPosition, OnBossDied);
                    boss.ShouldSpawnChestOnDeath = ShouldSpawnChest;
                    StageController.Instance.GetGameHudPanel.LinkBossToHealthBar(boss);
                });

                StageController.EnemiesSpawnerSystem.IsBossfightActive = true;
            });
        }

        private void OnBossDied(EnemyController boss)
        {
            boss.onEnemyDied -= OnBossDied;

            StageController.Instance.GetGameHudPanel.HideBossHealthBar();

            StageController.FieldManager.RemoveFence();
            StageController.Director.Play();

            StageController.EnemiesSpawnerSystem.IsBossfightActive = false;
        }
    }
}