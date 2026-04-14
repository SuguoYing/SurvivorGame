using UnityEngine;

namespace SurvivorGame.Abilities
{
    public class RollingStoneAbilityBehavior : AbilityBehavior<RollingStoneAbilityData, RollingStoneAbilityLevel>
    {
        private static readonly int ROLLING_STONE_LAUNCH_HASH = "Rolling Stone Launch".GetHashCode();

        [SerializeField] BoulderBulletBehavior boulderBulletBehavior;

        public override void Init(AbilityData data, int stageId)
        {
            base.Init(data, stageId);

            boulderBulletBehavior.transform.position = PlayerController.CenterPosition;
            boulderBulletBehavior.Direction = (Vector2.up + Vector2.right).normalized;

            GameController.AudioManager.PlaySound(ROLLING_STONE_LAUNCH_HASH);
        }

        protected override void SetAbilityLevel(int stageId)
        {
            base.SetAbilityLevel(stageId);

            boulderBulletBehavior.SetData(AbilityLevel.Size, AbilityLevel.Damage, AbilityLevel.Speed, AbilityLevel.AngularSpeed);
        }

        public override void Clear()
        {
            base.Clear();
        }
    }
}