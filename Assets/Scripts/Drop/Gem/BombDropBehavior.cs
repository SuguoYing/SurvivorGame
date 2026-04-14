using UnityEngine;

namespace SurvivorGame
{
    public class BombDropBehavior : DropBehavior
    {
        [SerializeField] float damageMultiplier = 100;

        public override void OnPickedUp()
        {
            base.OnPickedUp();
            
            StageController.EnemiesSpawnerSystem.DealDamageToAllEnemies(PlayerController.Player.Damage * damageMultiplier);

            gameObject.SetActive(false);
        }
    }
}

