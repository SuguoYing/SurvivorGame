using UnityEngine;

namespace SurvivorGame
{
    public class CrabEventsHandler : MonoBehaviour
    {
        [SerializeField] CrabController crab;

        public void ClawHit()
        {
            crab.PlayClawHitParticle();
        }
    }
}