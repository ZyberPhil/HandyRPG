using UnityEngine;

namespace HandyRPG.Dungeon
{
    /// <summary>
    /// Runtime-Raum in der Dungeon.
    /// Speichert Grid-Position, Typ und verwaltet Exits (Türen).
    /// </summary>
    public class GeneratedRoom : MonoBehaviour
    {
        private Vector2Int gridPos;
        private RoomType type;
        private int floorNumber;

        // Exits zu Nachbar-Räumen (Nord, Süd, Ost, West)
        private bool[] exitsOpen = new bool[4];

        public Vector2Int GridPos => gridPos;
        public RoomType Type => type;

        public void Initialize(Vector2Int pos, RoomType roomType, int floor)
        {
            gridPos = pos;
            type = roomType;
            floorNumber = floor;
        }

        public void OpenExit(Vector2Int direction)
        {
            int index = -1;
            if (direction == Vector2Int.up) index = 0;      // Nord
            else if (direction == Vector2Int.down) index = 1;  // Süd
            else if (direction == Vector2Int.right) index = 2; // Ost
            else if (direction == Vector2Int.left) index = 3;  // West

            if (index >= 0) exitsOpen[index] = true;
        }

        public bool HasExit(Vector2Int direction)
        {
            int index = -1;
            if (direction == Vector2Int.up) index = 0;
            else if (direction == Vector2Int.down) index = 1;
            else if (direction == Vector2Int.right) index = 2;
            else if (direction == Vector2Int.left) index = 3;
            return index >= 0 && exitsOpen[index];
        }
    }
}
