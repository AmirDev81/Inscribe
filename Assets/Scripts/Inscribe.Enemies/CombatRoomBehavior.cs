using Inscribe.Core;
using Inscribe.Map;
using UnityEngine;

namespace Inscribe.Enemies
{
    /// <summary>
    /// Makes a room a combat encounter: starts the room's RoomEnemySpawner when the player
    /// enters and pauses it when the player leaves. Add this to a RoomData's behaviors list.
    /// </summary>
    [CreateAssetMenu(menuName = "Inscribe/Combat Room Behavior")]
    public class CombatRoomBehavior : RoomBehavior
    {
        [Range(1, 5)] public int roomTier = 1;

        public override void OnEnter(Room room)
        {
            var spawner = room.GetComponent<RoomEnemySpawner>();
            if (spawner == null)
            {
                Debug.LogWarning($"[CombatRoomBehavior] Room '{room.name}' has no RoomEnemySpawner component.", room);
                return;
            }

            spawner.SetRoomTier(roomTier);
            EnemyCounter.Current = spawner;
            spawner.StartSpawn();
        }

        public override void OnExit(Room room)
        {
            var spawner = room.GetComponent<RoomEnemySpawner>();
            if (spawner == null) return;

            spawner.StopSpawn();
            if (ReferenceEquals(EnemyCounter.Current, spawner))
                EnemyCounter.Current = null;
        }
    }
}
