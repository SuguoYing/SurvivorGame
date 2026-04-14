using UnityEngine;

namespace SurvivorGame
{
    
    public class MegaSlimeEventsHandler : MonoBehaviour
    {
        [SerializeField] EnemyMegaSlimeController megaSlime;

        public void SwordsAttack()
        {
            megaSlime.SwordsAttack();
        }
    }
}