using UnityEngine;

namespace SurvivorGame.Abilities
{
    [CreateAssetMenu(fileName = "Damage Reduction Ability Data", menuName = "SO/Abilities/Passive/Damage Reduction")]
    public class DamageReductionAbilityData : GenericAbilityData<DamageReductionAbilityLevel>
    {
        private void Awake()
        {
            type = AbilityType.DamageReduction;
        }

        private void OnValidate()
        {
            type = AbilityType.DamageReduction;
        }
    }

    [System.Serializable]
    public class DamageReductionAbilityLevel : AbilityLevel
    {
        [SerializeField, Range(1, 99)] int damageReductionPercent = 10;
        public int DamageReductionPercent => damageReductionPercent;
    }
}