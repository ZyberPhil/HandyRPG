using UnityEngine;
using System.Collections.Generic;

namespace HandyRPG.Dungeon
{
    /// <summary>
    /// Prozeduraler Dungeon-Generator mit Room-Template-System.
    /// Nutzt Graph-basiertes Layout aus Raum-Typen.
    /// </summary>
    public class DungeonGenerator : MonoBehaviour
    {
        public static DungeonGenerator Instance { get; private set; }

        [Header("Config")]
        [SerializeField] private int roomsPerFloor = 8;
        [SerializeField] private float roomSpacing = 18f;
        [SerializeField] private int currentFloor = 1;

        [Header("Room Templates")]
        [SerializeField] private RoomTemplate[] combatSmall;
        [SerializeField] private RoomTemplate[] combatMedium;
        [SerializeField] private RoomTemplate[] eliteRooms;
        [SerializeField] private RoomTemplate[] treasureRooms;
        [SerializeField] private RoomTemplate[] shopRooms;
        [SerializeField] private RoomTemplate[] trapRooms;
        [SerializeField] private RoomTemplate[] bossRooms;
        [SerializeField] private RoomTemplate[] startRooms;

        private List<GeneratedRoom> rooms = new();

        void Awake()
        {
            if (Instance == null)
            {
                Instance = this;
                DontDestroyOnLoad(gameObject);
            }
            else if (Instance != this)
            {
                Destroy(gameObject);
            }
        }

        public void GenerateFloor(int floor)
        {
            currentFloor = floor;
            ClearFloor();

            var layout = BuildLayout(roomsPerFloor);
            InstantiateRooms(layout);
            ConnectDoors();
            TeleportPlayerToStart();
        }

        private List<(Vector2Int pos, RoomType type)> BuildLayout(int count)
        {
            var result = new List<(Vector2Int, RoomType)>();
            var occupied = new HashSet<Vector2Int>();
            var queue = new Queue<Vector2Int>();

            Vector2Int start = Vector2Int.zero;
            result.Add((start, RoomType.Start));
            occupied.Add(start);
            queue.Enqueue(start);

            int placed = 1;
            while (placed < count - 1 && queue.Count > 0)
            {
                Vector2Int cur = queue.Dequeue();
                Vector2Int[] dirs = {
                    Vector2Int.up, Vector2Int.down,
                    Vector2Int.left, Vector2Int.right
                };
                Shuffle(dirs);

                foreach (var d in dirs)
                {
                    if (placed >= count - 1) break;
                    Vector2Int next = cur + d;
                    if (!occupied.Contains(next) && Random.value > 0.35f)
                    {
                        occupied.Add(next);
                        result.Add((next, PickRandomType()));
                        queue.Enqueue(next);
                        placed++;
                    }
                }
            }

            // Letzter Raum = Boss
            var furthest = FindFurthest(result);
            result.Add((furthest + Vector2Int.up, RoomType.Boss));

            return result;
        }

        private RoomType PickRandomType()
        {
            float r = Random.value;
            if (r < 0.40f) return RoomType.CombatSmall;
            if (r < 0.65f) return RoomType.CombatMedium;
            if (r < 0.75f) return RoomType.Elite;
            if (r < 0.83f) return RoomType.Treasure;
            if (r < 0.88f) return RoomType.Shop;
            return RoomType.Trap;
        }

        private void InstantiateRooms(List<(Vector2Int pos, RoomType type)> layout)
        {
            foreach (var (pos, type) in layout)
            {
                RoomTemplate template = GetTemplate(type);
                if (template?.roomPrefab == null)
                {
                    Debug.LogWarning($"[DungeonGenerator] No template for {type}");
                    continue;
                }

                Vector3 worldPos = new Vector3(pos.x * roomSpacing, pos.y * roomSpacing, 0);
                GameObject go = Instantiate(template.roomPrefab, worldPos, Quaternion.identity);

                var genRoom = go.GetComponent<GeneratedRoom>() ?? go.AddComponent<GeneratedRoom>();
                genRoom.Initialize(pos, type, currentFloor);
                rooms.Add(genRoom);
            }
        }

        private void ConnectDoors()
        {
            var roomDict = new Dictionary<Vector2Int, GeneratedRoom>();
            foreach (var r in rooms)
                roomDict[r.GridPos] = r;

            Vector2Int[] dirs = {
                Vector2Int.up, Vector2Int.down,
                Vector2Int.left, Vector2Int.right
            };

            foreach (var room in rooms)
            {
                foreach (var d in dirs)
                {
                    Vector2Int neighbor = room.GridPos + d;
                    if (roomDict.ContainsKey(neighbor))
                    {
                        room.OpenExit(d);
                    }
                }
            }
        }

        private RoomTemplate GetTemplate(RoomType type) => type switch
        {
            RoomType.Start => combatSmall.Length > 0 ? startRooms[Random.Range(0, startRooms.Length)] : null,
            RoomType.CombatSmall => combatSmall.Length > 0 ? combatSmall[Random.Range(0, combatSmall.Length)] : null,
            RoomType.CombatMedium => combatMedium.Length > 0 ? combatMedium[Random.Range(0, combatMedium.Length)] : null,
            RoomType.Elite => eliteRooms.Length > 0 ? eliteRooms[Random.Range(0, eliteRooms.Length)] : null,
            RoomType.Treasure => treasureRooms.Length > 0 ? treasureRooms[Random.Range(0, treasureRooms.Length)] : null,
            RoomType.Shop => shopRooms.Length > 0 ? shopRooms[Random.Range(0, shopRooms.Length)] : null,
            RoomType.Trap => trapRooms.Length > 0 ? trapRooms[Random.Range(0, trapRooms.Length)] : null,
            RoomType.Boss => bossRooms.Length > 0 ? bossRooms[Random.Range(0, bossRooms.Length)] : null,
            _ => combatSmall.Length > 0 ? combatSmall[0] : null,
        };

        private void ClearFloor()
        {
            foreach (var r in rooms)
                if (r != null) Destroy(r.gameObject);
            rooms.Clear();
        }

        private void TeleportPlayerToStart()
        {
            var startRoom = rooms.Find(r => r.Type == RoomType.Start);
            var player = GameObject.FindGameObjectWithTag("Player");
            if (player != null && startRoom != null)
                player.transform.position = startRoom.transform.position;
        }

        private Vector2Int FindFurthest(List<(Vector2Int pos, RoomType)> list)
        {
            Vector2Int best = Vector2Int.zero;
            float bestDist = 0;
            foreach (var (pos, _) in list)
            {
                float d = pos.magnitude;
                if (d > bestDist) { bestDist = d; best = pos; }
            }
            return best;
        }

        private void Shuffle<T>(T[] arr)
        {
            for (int i = arr.Length - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (arr[i], arr[j]) = (arr[j], arr[i]);
            }
        }
    }
}
