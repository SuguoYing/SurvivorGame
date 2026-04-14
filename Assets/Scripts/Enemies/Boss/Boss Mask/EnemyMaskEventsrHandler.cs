using UnityEngine;

namespace SurvivorGame
{
    public class EnemyMaskEventsrHandler : MonoBehaviour
    {
        [SerializeField] EnemyMaskController mask;

        public void WaveAttack()
        {
            if(mask != null) mask.WaveAttack();
        }
    }
}