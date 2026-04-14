using UnityEngine;
namespace SurvivorGame
{
    [CreateAssetMenu(fileName = "Bossfight Data", menuName = "SO/Bossfight/Bossfight Data")]
    public class BossfightData:ScriptableObject
    {
        public BossType bossType;
        public string displayName;
        public GameObject bossPrefab;
        public GameObject fencePrefab;
    }
}