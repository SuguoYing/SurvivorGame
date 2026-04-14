using UnityEngine;

namespace SurvivorGame
{
    [CreateAssetMenu(fileName = "Drop Data", menuName = "SO/Drop/Drop Data")]
    public class DropData:ScriptableObject
    {
        public DropType dropType;
        public GameObject prefab;
        public bool affectedByMagnet;
        [Min(0)] public float dropCooldown;
    }
}