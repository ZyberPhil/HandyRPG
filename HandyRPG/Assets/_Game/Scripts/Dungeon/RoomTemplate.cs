using UnityEngine;

namespace HandyRPG.Dungeon
{
    /// <summary>
    /// RoomTemplate ScriptableObject für Dungeon-Räume.
    /// Speichert Prefab-Referenz und Room-Typ.
    /// </summary>
    [CreateAssetMenu(fileName = "NewRoom", menuName = "DungeonRift/Room Template")]
    public class RoomTemplate : ScriptableObject
    {
        public RoomType roomType;
        public GameObject roomPrefab;
        [TextArea] public string description;
    }

    public enum RoomType
    {
        Start,
        CombatSmall,
        CombatMedium,
        Elite,
        Treasure,
        Shop,
        Trap,
        Boss
    }
}
