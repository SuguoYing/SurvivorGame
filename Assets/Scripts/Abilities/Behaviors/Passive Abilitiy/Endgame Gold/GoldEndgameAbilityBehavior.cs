using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SurvivorGame.Abilities
{
    public class GoldEndgameAbilityBehavior : AbilityBehavior<GoldEndgameAbilityData, GoldEndgameAbilityLevel>
    {
        protected override void SetAbilityLevel(int levelId)
        {
            base.SetAbilityLevel(levelId);

            var gold = AbilityLevel.GoldAmount * PlayerController.Player.GoldMultiplier;
            var clampedGold = Mathf.RoundToInt(gold);

            GameController.TempGold.Deposit(clampedGold);
        }
    }
}

