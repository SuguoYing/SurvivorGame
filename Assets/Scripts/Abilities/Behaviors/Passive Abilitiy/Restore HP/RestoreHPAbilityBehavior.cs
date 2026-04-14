using System.Collections;
using UnityEngine;

namespace SurvivorGame.Abilities
{
    public class RestoreHPAbilityBehavior : AbilityBehavior<RestoreHPAbilityData, RestoreHPAbilityLevel>
    {
        protected Coroutine coroutine;

        public override void Init(AbilityData data, int stageId)
        {
            base.Init(data, stageId);

            coroutine = StartCoroutine(AbilityCoroutine());
        }

        protected override void SetAbilityLevel(int stageId)
        {
            base.SetAbilityLevel(stageId);
        }

        private IEnumerator AbilityCoroutine()
        {
            while (true)
            {
                PlayerController.Player.RestoreHP(AbilityLevel.RestoredHPPercent);

                yield return new WaitForSeconds(AbilityLevel.Cooldown * PlayerController.Player.CooldownMultiplier);
            }
        }

        public override void Clear()
        {
            if(coroutine != null) StopCoroutine(coroutine);

            base.Clear();
        }
    }
}