using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace SurvivorGame.Abilities
{
    public class TimeZoneAbilityBehavior : AbilityBehavior<TimeGazerAbilityData, TimeGazerAbilityLevel>
    {
        public static readonly int TIME_GAZER_HASH = "Time Gazer".GetHashCode();

        [SerializeField] CircleCollider2D abilityCollider;
        [SerializeField] Transform visuals;

        private Dictionary<EnemyController, float> enemies = new Dictionary<EnemyController, float>();

        private Effect slowDownEffect;

        private float lastTimeSound;

        private void Awake()
        {
            slowDownEffect = new Effect(EffectType.Speed, 1);
            lastTimeSound = -100;
        }

        public override void Init(AbilityData data, int stageId)
        {
            base.Init(data, stageId);

            slowDownEffect.SetModifier(AbilityLevel.SlowDownMultiplier);
        }

        private void LateUpdate()
        {
            transform.position = PlayerController.CenterPosition;

            visuals.localScale = Vector2.one * AbilityLevel.FieldRadius * 2 * PlayerController.Player.SizeMultiplier;
            abilityCollider.radius = AbilityLevel.FieldRadius * PlayerController.Player.SizeMultiplier;

            if(Time.time - lastTimeSound > 5)
            {
                lastTimeSound = Time.time;

                GameController.AudioManager.PlaySound(TIME_GAZER_HASH);
            }
        }

        private void OnTriggerEnter2D(Collider2D collision)
        {
            EnemyController enemy = collision.GetComponent<EnemyController>();

            if (!enemies.ContainsKey(enemy))
            {
                enemies.Add(enemy, Time.time);

                enemy.TakeDamage(AbilityLevel.Damage * PlayerController.Player.Damage);

                enemy.AddEffect(slowDownEffect);
            }
        }

        private void Update()
        {
            foreach (var enemy in enemies.Keys.ToList())
            {
                float time = enemies[enemy];

                if (Time.time - time > AbilityLevel.DamageCooldown * PlayerController.Player.CooldownMultiplier)
                {
                    enemies[enemy] = Time.time;

                    enemy.TakeDamage(AbilityLevel.Damage * PlayerController.Player.Damage);
                }
            }
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            EnemyController enemy = collision.GetComponent<EnemyController>();

            if (enemies.ContainsKey(enemy))
            {
                enemies.Remove(enemy);

                enemy.RemoveEffect(slowDownEffect);
            }
        }
    }
}