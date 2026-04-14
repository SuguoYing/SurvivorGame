namespace SurvivorGame.Abilities
{
    public class ProjectileSpeedAbilityBehavior : AbilityBehavior<ProjectileSpeedAbilityData, ProjectileSpeedAbilityLevel>
    {
        protected override void SetAbilityLevel(int stageId)
        {
            base.SetAbilityLevel(stageId);

            PlayerController.Player.RecalculateProjectileSpeedMultiplier(AbilityLevel.ProjectileSpeedMultiplier);
        }

        public override void Clear()
        {
            base.Clear();

            PlayerController.Player.RecalculateProjectileSpeedMultiplier(1);
        }
    }
}