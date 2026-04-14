namespace SurvivorGame.Abilities
{
    public class GoldAbilityBehavior : AbilityBehavior<GoldAbilityData, GoldAbilityLevel>
    {
        protected override void SetAbilityLevel(int stageId)
        {
            base.SetAbilityLevel(stageId);

            PlayerController.Player.RecalculateGoldMultiplier(AbilityLevel.GoldMultiplier);
        }

        public override void Clear()
        {
            base.Clear();

            PlayerController.Player.RecalculateGoldMultiplier(1);
        }
    }
}