using UnityEngine;

namespace SurvivorGame.Abilities
{
    public class MaceBallAbilityBehavior : AbilityBehavior<MaceBallAbilityData, MaceBallAbilityLevel>
    {
        public static readonly int MACE_BALL_LAUNCH_HASH = "Mace Ball Launch".GetHashCode();

        [SerializeField] BoulderBulletBehavior boulderBulletBehavior;

        public override void Init(AbilityData data, int stageId)
        {
            base.Init(data, stageId);

            GameController.AudioManager.PlaySound(MACE_BALL_LAUNCH_HASH);

            boulderBulletBehavior.Direction = (Vector2.up + Vector2.right).normalized;
        }

        protected override void SetAbilityLevel(int stageId)
        {
            base.SetAbilityLevel(stageId);

            boulderBulletBehavior.SetData(AbilityLevel.Size, AbilityLevel.DamageMultiplier, AbilityLevel.Speed, AbilityLevel.AngularSpeed);
        }

        public override void Clear()
        {
            base.Clear();
        }
    }
}