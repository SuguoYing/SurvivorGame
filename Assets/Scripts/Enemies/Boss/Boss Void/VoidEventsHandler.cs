using UnityEngine;

namespace SurvivorGame
{
    public class VoidEventsHandler : MonoBehaviour
    {
        [SerializeField] VoidController boss;

        public void Teleport()
        {
            boss.Teleport();
        }
    }
}