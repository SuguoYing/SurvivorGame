using ToolKit.Easing;
using ToolKit.Pool;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SurvivorGame.Abilities
{
    public class ScepterWeaponAvilityBehavior : AbilityBehavior<ScepterWeaponAbilityData, ScepterWeaponAbilityLevel>
    {
        public static readonly int SEPTER_PROJECTILE_LAUNCH_HASH = "Septer Projectile Launch".GetHashCode();

        [SerializeField] GameObject projectilePrefab;
        public GameObject ProjectilePrefab => projectilePrefab;

        private PoolComponent<SimplePlayerBullet> projectilePool;
        public List<SimplePlayerBullet> projectiles = new List<SimplePlayerBullet>();

        IEasingCoroutine projectileCoroutine;
        Coroutine abilityCoroutine;

        private float AbilityCooldown => AbilityLevel.AbilityCooldown * PlayerController.Player.CooldownMultiplier;

        private void Awake()
        {
            projectilePool = new PoolComponent<SimplePlayerBullet>("Scepter Projectile", ProjectilePrefab, 50);
        }

        protected override void SetAbilityLevel(int stageId)
        {
            base.SetAbilityLevel(stageId);

            if (abilityCoroutine != null) Disable();

            abilityCoroutine = StartCoroutine(AbilityCoroutine());
        }

        private IEnumerator AbilityCoroutine()
        {
            var lastTimeSpawned = Time.time - AbilityCooldown;

            while (true)
            {
                while (lastTimeSpawned + AbilityCooldown < Time.time)
                {
                    var spawnTime = lastTimeSpawned + AbilityCooldown;

                    var projectile = projectilePool.GetEntity();

                    var closestEnemy = StageController.EnemiesSpawnerSystem.GetClosestEnemy(PlayerController.CenterPosition);

                    var direction = Vector2.up;
                    if (closestEnemy != null)
                    {
                        direction = closestEnemy.Center - PlayerController.CenterPosition;
                        direction.Normalize();
                    }

                    var aliveDuration = Time.time - spawnTime;
                    var position = PlayerController.CenterPosition + direction * aliveDuration * AbilityLevel.ProjectileSpeed * PlayerController.Player.ProjectileSpeedMultiplier;

                    projectile.Init(position, direction);
                    projectile.Speed = AbilityLevel.ProjectileSpeed * PlayerController.Player.ProjectileSpeedMultiplier;
                    projectile.transform.localScale = Vector3.one * AbilityLevel.ProjectileSize * PlayerController.Player.SizeMultiplier;
                    projectile.LifeTime = AbilityLevel.ProjectileLifetime;
                    projectile.DamageMultiplier = AbilityLevel.Damage;

                    projectile.onFinished += OnProjectileFinished;
                    projectiles.Add(projectile);

                    lastTimeSpawned += AbilityCooldown;

                    GameController.AudioManager.PlaySound(SEPTER_PROJECTILE_LAUNCH_HASH);
                }

                yield return null;
            }
        }

        private void OnProjectileFinished(SimplePlayerBullet projectile)
        {
            projectile.onFinished -= OnProjectileFinished;

            projectiles.Remove(projectile);
        }

        private void Disable()
        {
            projectileCoroutine.StopIfExists();

            for (int i = 0; i < projectiles.Count; i++)
            {
                projectiles[i].gameObject.SetActive(false);
            }

            projectiles.Clear();

            StopCoroutine(abilityCoroutine);
        }

        public override void Clear()
        {
            Disable();

            base.Clear();
        }
    }
}