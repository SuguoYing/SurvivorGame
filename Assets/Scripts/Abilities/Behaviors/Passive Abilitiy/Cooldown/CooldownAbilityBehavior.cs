namespace SurvivorGame.Abilities
{
    public class CooldownAbilityBehavior : AbilityBehavior<CooldownAbilityData, CooldownAbilityLevel>
    {
        protected override void SetAbilityLevel(int stageId)
        {
            base.SetAbilityLevel(stageId);

            PlayerController.Player.RecalculateCooldownMuliplier(AbilityLevel.CooldownMultiplier);
        }

        public override void Clear()
        {
            base.Clear();

            PlayerController.Player.RecalculateCooldownMuliplier(1);
        }
    }
}