namespace SurvivorGame.Abilities
{
    public class DamageAbilityBehavior : AbilityBehavior<DamageAbilityData, DamageAbilityLevel>
    {
        protected override void SetAbilityLevel(int stageId)
        {
            base.SetAbilityLevel(stageId);

            PlayerController.Player.RecalculateDamage(AbilityLevel.DamageMultiplier);
        }

        public override void Clear()
        {
            base.Clear();

            PlayerController.Player.RecalculateDamage(1);
        }
    }
}