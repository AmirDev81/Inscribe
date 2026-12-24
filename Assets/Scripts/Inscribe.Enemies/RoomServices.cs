using Inscribe.Core;
using Inscribe.Shapes;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Inscribe.Enemies
{
    /// <summary>
    /// Decides which shape pickups drop in a room. Spawning is delegated through a callback
    /// so this class stays independent of prefabs and Unity scene objects.
    /// </summary>
    public class RoomDropService
    {
        private readonly ShapeDropTable dropTable;
        private readonly int maxBonusDrops;
        private readonly Func<ShapeTypes, Vector3, bool> spawnDrop;
        private readonly HashSet<ShapeTypes> typesEncountered = new();
        private int bonusDrops;

        public RoomDropService(ShapeDropTable dropTable, int maxBonusDrops, Func<ShapeTypes, Vector3, bool> spawnDrop)
        {
            this.dropTable = dropTable;
            this.maxBonusDrops = maxBonusDrops;
            this.spawnDrop = spawnDrop;
        }

        public void ResetRoom()
        {
            typesEncountered.Clear();
            bonusDrops = 0;
        }

        public void OnEnemyDied(ShapeTypes shapeType, float bonusChance, Vector3 position)
        {
            if (!typesEncountered.Add(shapeType)) return;
            if (bonusDrops >= maxBonusDrops) return;
            if (dropTable == null || !dropTable.IsUnlocked(shapeType)) return;
            if (UnityEngine.Random.value > bonusChance) return;

            if (spawnDrop(shapeType, position))
                bonusDrops++;
        }

        public void RollRoomClearDrop(Vector3 position)
        {
            if (dropTable == null) return;

            var unlockedTypes = typesEncountered.Where(t => dropTable.IsUnlocked(t)).ToList();
            if (unlockedTypes.Count == 0) return;

            var guaranteed = unlockedTypes[UnityEngine.Random.Range(0, unlockedTypes.Count)];
            spawnDrop(guaranteed, position);
        }
    }

    /// <summary>Applies the rewards for clearing a room.</summary>
    public class RoomRewardService
    {
        private readonly int shardsOnClear;

        public RoomRewardService(int shardsOnClear)
        {
            this.shardsOnClear = shardsOnClear;
        }

        public void GrantClearReward()
        {
            var stats = PlayerStats.Instance;
            if (stats == null) return;

            stats.ModifyRoomCleared(1);
            stats.ModifyShards(shardsOnClear);
        }
    }
}
