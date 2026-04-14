using UnityEngine;

namespace SurvivorGame
{
    public class FollowPlayer : MonoBehaviour
    {
        [SerializeField] protected Vector3 offset;

        protected virtual void Update()
        {
            if(PlayerController.Player != null)
            {
                transform.position = PlayerController.Player.transform.position + offset;
            }
        }
    }
}