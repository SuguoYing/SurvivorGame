namespace SurvivorGame.Abilities
{
    public class XPAbilityBehavior : AbilityBehavior<XPAbilityData, XPAbilityLevel>
    {
        protected override void SetAbilityLevel(int stageId)
        {
            base.SetAbilityLevel(stageId);

            PlayerController.Player.RecalculateXPMuliplier(AbilityLevel.XPMultiplier);
        }

        public override void Clear()
        {
            base.Clear();

            PlayerController.Player.RecalculateXPMuliplier(1);
        }
    }
}