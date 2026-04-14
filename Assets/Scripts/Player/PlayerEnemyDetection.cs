using UnityEngine;

namespace SurvivorGame
{
    public sealed class PlayerEnemyDetection : MonoBehaviour
    {
        private void OnTriggerEnter2D(Collider2D collision)
        {
            PlayerController.Player.CheckTriggerEnter2D(collision);
        }

        private void OnTriggerExit2D(Collider2D collision)
        {
            PlayerController.Player.CheckTriggerExit2D(collision);
        }
    }
}