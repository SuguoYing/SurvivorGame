namespace SurvivorGame.Abilities
{
    public class MagnetAbilityBehavior : AbilityBehavior<MagnetAbilityData, MagnetAbilityLevel>
    {
        protected override void SetAbilityLevel(int stageId)
        {
            base.SetAbilityLevel(stageId);

            PlayerController.Player.RecalculateMagnetRadius(AbilityLevel.RadiusMultiplier);
        }

        public override void Clear()
        {
            base.Clear();

            PlayerController.Player.RecalculateMagnetRadius(1);
        }
    }
}