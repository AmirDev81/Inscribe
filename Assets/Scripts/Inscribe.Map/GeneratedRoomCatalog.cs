
using UnityEngine;

namespace Inscribe.Map
{
    [CreateAssetMenu(
        menuName = "Inscribe/Map/Generated Room Catalog")]
    public class GeneratedRoomCatalog : ScriptableObject
    {
        [Header("Phase Structure")]
        public RoomData startRoom;
        public RoomData phaseEntranceRoom;
        public RoomData bossRoom;

        [Header("Branch Room Types")]
        public RoomData combatRoom;
        public RoomData eliteRoom;
        public RoomData shopRoom;
        public RoomData rewardRoom;

        [Header("Map Construction")]
        public DoorControl doorPrefab;

        public RoomData Resolve(GeneratedRoomNode node)
        {
            if (node == null)
                return null;

            if (node.role == GeneratedRoomRole.Boss)
                return bossRoom;

            if (node.role == GeneratedRoomRole.PhaseEntrance)
            {
                return node.phase == 1
                    ? startRoom
                    : phaseEntranceRoom;
            }

            return node.roomType switch
            {
                GeneratedRoomType.Combat => combatRoom,
                GeneratedRoomType.Elite => eliteRoom,
                GeneratedRoomType.Shop => shopRoom,
                GeneratedRoomType.Reward => rewardRoom,
                GeneratedRoomType.Boss => bossRoom,
                _ => null
            };
        }
    }
}
