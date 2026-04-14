using UnityEngine;

namespace SurvivorGame
{
    public class FoodDropBehavior : DropBehavior
    {
        [SerializeField] float hp;

        public override void OnPickedUp()
        {
            base.OnPickedUp();

            PlayerController.Player.Heal(hp);

            gameObject.SetActive(false);
        }
    }
}