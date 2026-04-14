namespace SurvivorGame.Abilities
{
    public class DurationAbilityBehavior : AbilityBehavior<DurationAbilityData, DurationAbilityLevel>
    {
        protected override void SetAbilityLevel(int stageId)
        {
            base.SetAbilityLevel(stageId);

            PlayerController.Player.RecalculateDurationMultiplier(AbilityLevel.DurationMultiplier);
        }

        public override void Clear()
        {
            base.Clear();

            PlayerController.Player.RecalculateDurationMultiplier(1);
        }
    }
}