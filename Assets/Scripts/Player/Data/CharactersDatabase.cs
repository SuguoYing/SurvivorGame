using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace SurvivorGame
{
    [CreateAssetMenu(menuName = "SO/Characters Database",fileName = "Characters Database")]
    public sealed class CharactersDatabase : ScriptableObject
    {
        [SerializeField] private List<CharacterData> characters = new List<CharacterData>();
        public int CharactersCount => characters.Count;
        
        public CharacterData GetCharacterData(int index)
        {
            return characters[index];
        }
    }
}