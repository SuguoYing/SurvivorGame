namespace SurvivorGame.Abilities
{
    public class MaxHPAbilityBehavior : AbilityBehavior<MaxHPAbilityData, MaxHPAbilityLevel>
    {
        protected override void SetAbilityLevel(int stageId)
        {
            base.SetAbilityLevel(stageId);

            PlayerController.Player.RecalculateMaxHP(AbilityLevel.MaxHPMultiplier);
        }

        public override void Clear()
        {
            base.Clear();

            PlayerController.Player.RecalculateMaxHP(1);
        }
    }
}