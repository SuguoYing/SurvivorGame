using ToolKit.Pool;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SurvivorGame.Abilities
{
    public class FlyingDaggerAbilityBehavior : AbilityBehavior<FlyingDaggerAbilityData, FlyingDaggerAbilityLevel>
    {
        [SerializeField] GameObject daggerPrefab;
        public GameObject DaggerPrefab => daggerPrefab;

        private PoolComponent<FlyingDaggerBulletBase> projectilePool;

        private Coroutine abilityCoroutine;
        private List<FlyingDaggerBulletBase> projectiles = new List<FlyingDaggerBulletBase>();

        private void Awake()
        {
            projectilePool = new PoolComponent<FlyingDaggerBulletBase>("Flying Dagger Ability Projectile", DaggerPrefab, 5);
        }

        protected override void SetAbilityLevel(int stageId)
        {
            base.SetAbilityLevel(stageId);

            Disable();

            abilityCoroutine = StartCoroutine(AbilityCoroutine());
        }

        private IEnumerator AbilityCoroutine()
        {
            while (true)
            {
                for (int i = 0; i < AbilityLevel.ProjectileCount; i++)
                {
                    var projectile = projectilePool.GetEntity();

                    projectile.transform.position = PlayerController.CenterPosition;

                    var deviation = AbilityLevel.Spread / 2f;
                    Vector3 direction = Quaternion.Euler(0, 0, Random.Range(-deviation, deviation)) * Vector2.up;

                    projectile.DamageMultiplier = AbilityLevel.Damage;
                    projectile.ProjectileLifetime = AbilityLevel.ProjectileLifetime;
                    projectile.Size = AbilityLevel.ProjectileSize;

                    projectile.onFinished += OnDaggerFinished;

                    projectile.Spawn(direction * AbilityLevel.ThrowingForce * PlayerController.Player.ProjectileSpeedMultiplier);

                    projectiles.Add(projectile);

                    yield return new WaitForSeconds(AbilityLevel.TimeBetweenProjectiles);
                }

                yield return new WaitForSeconds(AbilityLevel.AbilityCooldown * PlayerController.Player.CooldownMultiplier - AbilityLevel.TimeBetweenProjectiles * AbilityLevel.ProjectileCount);
            }
        }

        private void Disable()
        {
            if (abilityCoroutine != null) StopCoroutine(abilityCoroutine);

            for (int i = 0; i < projectiles.Count; i++)
            {
                var projectile = projectiles[i];

                projectile.onFinished -= OnDaggerFinished;

                projectile.Disable();
            }

            projectiles.Clear();
        }

        private void OnDaggerFinished(FlyingDaggerBulletBase dagger)
        {
            dagger.onFinished -= OnDaggerFinished;

            projectiles.Remove(dagger);
        }

        public override void Clear()
        {
            Disable();

            base.Clear();
        }
    }
}