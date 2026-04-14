using UnityEngine;

namespace SurvivorGame
{
    public class BlackHoleEventsHandler : MonoBehaviour
    {
        [SerializeField] VoidBlackHoleBehavior blackHole;

        public void Hidden()
        {
            blackHole.OnHidden();
        }
    }
}