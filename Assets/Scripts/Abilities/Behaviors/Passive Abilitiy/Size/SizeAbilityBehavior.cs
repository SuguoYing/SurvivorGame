namespace SurvivorGame.Abilities
{
    public class SizeAbilityBehavior : AbilityBehavior<SizeAbilityData, SizeAbilityLevel>
    {
        protected override void SetAbilityLevel(int stageId)
        {
            base.SetAbilityLevel(stageId);

            PlayerController.Player.RecalculateSizeMultiplier(AbilityLevel.SizeMultiplier);
        }

        public override void Clear()
        {
            base.Clear();

            PlayerController.Player.RecalculateSizeMultiplier(1);
        }
    }
}