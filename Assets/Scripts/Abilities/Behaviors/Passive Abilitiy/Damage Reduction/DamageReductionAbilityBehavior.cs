namespace SurvivorGame.Abilities
{
    public class DamageReductionAbilityBehavior : AbilityBehavior<DamageReductionAbilityData, DamageReductionAbilityLevel>
    {
        protected override void SetAbilityLevel(int stageId)
        {
            base.SetAbilityLevel(stageId);

            PlayerController.Player.RecalculateDamageReduction(AbilityLevel.DamageReductionPercent);
        }

        public override void Clear()
        {
            base.Clear();

            PlayerController.Player.RecalculateDamageReduction(0);
        }
    }
}