using ToolKit.Easing;
using ToolKit.Extensions;
using System.Collections;
using UnityEngine;
using UnityEngine.Events;

namespace SurvivorGame.Abilities
{
    public class SunRayProjectileBehavior : MonoBehaviour
    {
        public UnityAction<SunRayProjectileBehavior> onFinished;

        public float Lifetime { get; set; }

        public float DamagePerSecond { get; set; }
        public float DamageInterval { get; set; }
        public float AdditionalDamagePerSecond { get; set; }
        public float AdditionalDamageRadius { get; set; }

        public float Speed { get; set; }

        public EnemyController Target { get; private set; }
        public bool IsTargetLocked { get; private set; }

        private IEasingCoroutine movementCoroutine;
        private Coroutine waitingCoroutine;

        private float spawnTime;
        private float lastDamageTime;

        private Vector3 offset;

        public void Spawn(EnemyController target)
        {
            Target = target;

            if(Target != null)
            {
                transform.position = Target.transform.position;
                IsTargetLocked = true;

                Target.onEnemyDied += OnEnemyDied;
            } else
            {
                IsTargetLocked = false;

                transform.position = PlayerController.Player.transform.position + new Vector3(-1, 1, 0);

                waitingCoroutine = StartCoroutine(WaitingForTarget());
            }

            spawnTime = Time.time;
            lastDamageTime = Time.time - 100000;

            offset = Random.onUnitSphere.XY().normalized * 0.075f;
        }

        private IEnumerator WaitingForTarget()
        {
            while(Target == null)
            {
                yield return null;

                Target = StageController.EnemiesSpawnerSystem.GetClosestEnemy(transform.position);
            }

            MoveToTarget();
        }

        private void Update()
        {
            if (IsTargetLocked && Target != null)
            {
                transform.position = Target.transform.position + offset;
            }

            if (Time.time > lastDamageTime + DamageInterval)
            {
                if (IsTargetLocked && Target != null)
                {
                    Target.TakeDamage(DamagePerSecond * PlayerController.Player.Damage * DamageInterval);
                }

                var closeEnemies = StageController.EnemiesSpawnerSystem.GetEnemiesInRadius(transform.position, AdditionalDamageRadius);

                foreach(var enemy in closeEnemies)
                {
                    if(enemy != Target)
                    {
                        enemy.TakeDamage(AdditionalDamagePerSecond * PlayerController.Player.Damage * DamageInterval);
                    }
                }

                lastDamageTime = Time.time;
            }

            if(Time.time > spawnTime + Lifetime)
            {
                onFinished?.Invoke(this);
                Disable();
            }
        }

        private void MoveToTarget()
        {
            Target.onEnemyDied += OnEnemyDied;

            var distanve = Vector2.Distance(transform.position, Target.transform.position);
            var time = distanve / (Speed * PlayerController.Player.ProjectileSpeedMultiplier);

            movementCoroutine.StopIfExists();
            movementCoroutine = transform.DoPosition(Target.transform, time).SetEasing(EasingType.SineIn).SetOnFinish(() => IsTargetLocked = true);
        }

        private void OnEnemyDied(EnemyController enemy)
        {
            Target.onEnemyDied -= OnEnemyDied;
            IsTargetLocked = false;

            Target = StageController.EnemiesSpawnerSystem.GetClosestEnemy(transform.position);

            if(Target != null)
            {
                MoveToTarget();
            } else
            {
                waitingCoroutine = StartCoroutine(WaitingForTarget());
            }
        }

        public void Disable()
        {
            if(Target != null)
            {
                Target.onEnemyDied -= OnEnemyDied;
            }
            
            movementCoroutine.StopIfExists();

            IsTargetLocked = false;

            if (waitingCoroutine != null) StopCoroutine(waitingCoroutine);

            gameObject.SetActive(false);
        }
    }
}