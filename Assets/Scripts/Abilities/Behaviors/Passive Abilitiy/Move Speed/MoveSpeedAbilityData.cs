using UnityEngine;

namespace SurvivorGame.Abilities
{
    [CreateAssetMenu(fileName = "Move CurMoveSpeed Ability Data", menuName = "SO/Abilities/Passive/Move CurMoveSpeed")]
    public class MoveSpeedAbilityData: GenericAbilityData<MoveSpeedAbilityLevel>
    {
        private void Awake()
        {
            type = AbilityType.MoveSpeed;
        }

        private void OnValidate()
        {
            type = AbilityType.MoveSpeed;
        }
    }

    [System.Serializable]
    public class MoveSpeedAbilityLevel : AbilityLevel
    {
        [SerializeField, Min(1f)] float speedMultiplier = 1f;
        public float SpeedMultiplier => speedMultiplier;
    }
}