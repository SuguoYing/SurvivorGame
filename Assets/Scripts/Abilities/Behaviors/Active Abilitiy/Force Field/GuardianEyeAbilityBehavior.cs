using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SurvivorGame.Abilities
{
    public class GuardianEyeAbilityBehavior : AbilityBehavior<GuardianEyeAbilityData, GuardianEyeAbilityLevel>
    {
        private static readonly int GUARDIAN_EYE_HASH = "Guardian Eye".GetHashCode();

        [SerializeField] CircleCollider2D abilityCollider;
        [SerializeField] Transform visuals;

        private Dictionary<EnemyController, float> enemies = new Dictionary<EnemyController, float>();

        private float lastTimeSound;

        private void Awake()
        {
            lastTimeSound = -100;
        }

        private void LateUpdate()
        {
            transform.position = PlayerController.CenterPosition;

            visuals.localScale = Vector2.one * AbilityLevel.FieldRadius * 2 * PlayerController.Player.SizeMultiplier;
            abilityCollider.radius = AbilityLevel.FieldRadius * PlayerController.Player.SizeMultiplier;
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            EnemyController enemy = collision.GetComponent<EnemyController>();

            if (!enemies.ContainsKey(enemy))
            {
                enemies.Add(enemy, Time.time);

                enemy.TakeDamage(AbilityLevel.Damage * PlayerController.Player.Damage);
            }
        }

        private void Update()
        {
            foreach (var enemy in enemies.Keys.ToList())
            {
                float time = enemies[enemy];

                if(Time.time - time > AbilityLevel.DamageCooldown * PlayerController.Player.CooldownMultiplier)
                {
                    enemies[enemy] = Time.time;

                    enemy.TakeDamage(AbilityLevel.Damage * PlayerController.Player.Damage);
                }
            }

            if(Time.time - lastTimeSound > 5f)
            {
                lastTimeSound = Time.time;

                GameController.AudioManager.PlaySound(GUARDIAN_EYE_HASH);
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            EnemyController enemy = collision.GetComponent<EnemyController>();

            if (enemies.ContainsKey(enemy))
            {
                enemies.Remove(enemy);
            }
        }
    }
}