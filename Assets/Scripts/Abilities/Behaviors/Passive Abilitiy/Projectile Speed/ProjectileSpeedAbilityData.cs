using UnityEngine;

namespace SurvivorGame.Abilities
{

    [CreateAssetMenu(fileName = "Projectile CurMoveSpeed Ability Data", menuName = "SO/Abilities/Passive/Projectile CurMoveSpeed")]
    public class ProjectileSpeedAbilityData : GenericAbilityData<ProjectileSpeedAbilityLevel>
    {
        private void Awake()
        {
            type = AbilityType.ProjectileSpeed;
        }

        private void OnValidate()
        {
            type = AbilityType.ProjectileSpeed;
        }
    }

    [System.Serializable]
    public class ProjectileSpeedAbilityLevel : AbilityLevel
    {
        [SerializeField, Min(1f)] float projectileSpeedMultiplier = 1f;
        public float ProjectileSpeedMultiplier => projectileSpeedMultiplier;
    }
}