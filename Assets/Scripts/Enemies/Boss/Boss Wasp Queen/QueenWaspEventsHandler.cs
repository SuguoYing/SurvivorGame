using UnityEngine;

namespace SurvivorGame
{
    public class QueenWaspEventsHandler : MonoBehaviour
    {
        [SerializeField] QueenWaspController queenWasp;

        public void Shoot()
        {
            queenWasp.Shoot();
        }
    }
}