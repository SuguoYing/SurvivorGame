using SurvivorGame.Abilities;
using System.Collections.Generic;
using UnityEngine;

namespace SurvivorGame
{
    [CreateAssetMenu(fileName = "Testing Preset",menuName = "SO/Testing/Preset")]
    public class PresetData : ScriptableObject
    {
        public float StartTime;
        public int XPLevel;
        public List<AbilityDev> Abilitiess;
    }
}