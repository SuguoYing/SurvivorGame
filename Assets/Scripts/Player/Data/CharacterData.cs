using System.Collections;
using System.Collections.Generic;
using SurvivorGame.Abilities;
using UnityEngine;

namespace SurvivorGame
{
    [CreateAssetMenu( fileName = "CharacterData",menuName = "SO/Character/CharacterData")]
    public class CharacterData : ScriptableObject
    {
        [SerializeField] protected string characterName;
        public string CharacterName => characterName;

        [SerializeField] protected int cost;
        public int Cost => cost;

        [SerializeField] protected Sprite icon;
        public Sprite Icon => icon;

        [SerializeField] protected GameObject prefab;
        public GameObject Prefab => prefab;
        
        [SerializeField] protected bool hasStartingAbility = false;
        public bool HasStartingAbility => hasStartingAbility;

        [SerializeField] protected AbilityType startingAbility;
        public AbilityType StartingAbility => startingAbility;
        
        [SerializeField, Min(1)] protected float baseHP;
        public float BaseHP => baseHP;

        [SerializeField, Min(1f)] protected float baseDamage;
        public float BaseDamage => baseDamage;
    }
}