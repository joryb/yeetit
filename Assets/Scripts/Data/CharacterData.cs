using UnityEngine;

namespace YeetItSpaceEdition.Data
{
    [CreateAssetMenu(fileName = "NewCharacter", menuName = "YeetIt/Character Data")]
    public class CharacterData : ScriptableObject
    {
        [Header("Character Info")]
        public string characterName;
        public Sprite portrait;

        [Header("Traits (affect gameplay)")]
        [Tooltip("Launch power multiplier (0.8-1.4)")]
        [Range(0.8f, 1.4f)]
        public float strength = 1.0f;

        [Tooltip("Air time / drag resistance (0.7-1.2)")]
        [Range(0.7f, 1.2f)]
        public float stamina = 1.0f;

        [Tooltip("Wind resistance / control (0.6-1.3)")]
        [Range(0.6f, 1.3f)]
        public float intelligence = 1.0f;
    }
}
