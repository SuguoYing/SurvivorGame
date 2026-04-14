namespace SurvivorGame.Abilities
{
    public class SportShoesAbilityBehavior : AbilityBehavior<MoveSpeedAbilityData, MoveSpeedAbilityLevel>
    {
        protected override void SetAbilityLevel(int stageId)
        {
            base.SetAbilityLevel(stageId);

            PlayerController.Player.RecalculateMoveSpeed(AbilityLevel.SpeedMultiplier);
        }

        public override void Clear()
        {
            base.Clear();

            PlayerController.Player.RecalculateMoveSpeed(1);
        }
    }
}