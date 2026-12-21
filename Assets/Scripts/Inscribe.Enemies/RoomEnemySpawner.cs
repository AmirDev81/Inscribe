using Inscribe.Utility;
using Inscribe.Core;
using Inscribe.Shapes;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Inscribe.Enemies
{
    public class RoomEnemySpawner : Singleton<RoomEnemySpawner>,IEnemyCounter
    {
        [Header("Room Difficulty")]
        [Range(1, 5)] public int roomTier = 1;

        [Header("Wave Scaling")]
        [Tooltip("Number of waves for room tiers 1..5 (first element = tier 1).")]
        public int[] wavesPerTier = { 2, 2, 3, 3, 4 };
        [Tooltip("Spawn slots per wave = base + round(waveCount * factor).")]
        public int enemiesPerWaveBase = 1;
        public float enemiesPerWaveCountFactor = 1f;

        [Header("Enemy Selection")]
        [Tooltip("Weight multiplier per tier below the room tier: same tier = 1, one below = falloff, two below = falloff squared...")]
        [Range(0.05f, 1f)] public float tierWeightFalloff = 0.5f;

        [Header("Spawning")]
        public Transform spawnPoint;
        public float spawnDelay = 10f;
        public float spawnScatter = 1f;

        [Header("Rewards")]
        public int shardsOnClear = 10;
        public ShapeDropTable dropTable;
        private const int MaxBonusDropsPerRoom = 3;

        [Header("Debug")]
        [Tooltip("Ignore phase and Essence progress and use every enemy in the drop table. For testing tiers only.")]
        public bool debugUseAllEnemies;

        private int waveIndex;
        private int aliveEnemies;
        public int AliveEnemies => aliveEnemies;
        private Timer spawnTimer = new Timer(0);

        private readonly HashSet<ShapeTypes> typesEncounteredThisRoom = new HashSet<ShapeTypes>();
        private int bonusDropsThisRoom;

        public int RoomTier => roomTier;
        /// <summary>Lets the map/room system assign the tier at runtime. Call it before the first Update.</summary>
        public void SetRoomTier(int tier) => roomTier = Mathf.Clamp(tier, 1, 5);
        public int WaveCount
        {
            get
            {
                if (wavesPerTier == null || wavesPerTier.Length == 0) return 1;
                int index = Mathf.Clamp(roomTier - 1, 0, wavesPerTier.Length - 1);
                return Mathf.Max(1, wavesPerTier[index]);
            }
        }

        private bool Spawning = false;

        public int EnemiesPerWave =>
            Mathf.Max(1, enemiesPerWaveBase + Mathf.RoundToInt(WaveCount * enemiesPerWaveCountFactor));


        private void Awake()
        {
            waveIndex = 0;
        }

        public void StartSpawn()
        {
            spawnTimer.StartTimer(2);
            waveIndex = 0;
            Spawning = true;
        }
        public void StopSpawn()
        {
            Spawning = false;
        }

        public void IncrementEnemiesDied()
        {
            aliveEnemies--;
        }

        public void NotifyEnemyDeath(ShapeTypes shapeType, float bonusChance, Vector3 position)
        {
            bool firstOfThisType = typesEncounteredThisRoom.Add(shapeType);
            if (!firstOfThisType) return;

            if (bonusDropsThisRoom >= MaxBonusDropsPerRoom) return;
            if (dropTable == null || !dropTable.IsUnlocked(shapeType)) return;

            if (Random.value <= bonusChance)
            {
                SpawnShapeDrop(shapeType, position);
                bonusDropsThisRoom++;
            }
        }

        private void SpawnShapeDrop(ShapeTypes shapeType, Vector3 position)
        {
            var prefab = dropTable != null ? dropTable.GetPrefab(shapeType) : null;
            if (prefab != null)
                Instantiate(prefab, position, Quaternion.identity);
        }

        private void Update()
        {
            if (!Spawning)
                return;

            spawnTimer.UpdateTimer();
            int totalWaves = WaveCount;

            if (waveIndex < totalWaves && (spawnTimer.TimeOut() || aliveEnemies == 0))
            {
                SpawnWave();
                spawnTimer.StartTimer(spawnDelay);
                waveIndex++;
            }

            if (waveIndex >= totalWaves && aliveEnemies == 0)
            {
                RoomClear();
            }
        }

        private void SpawnWave()
        {
            if (dropTable == null)
            {
                Debug.LogWarning("[RoomEnemySpawner] No dropTable assigned, nothing can spawn.", this);
                return;
            }

            var pool = GetEnemyPool();
            if (pool.Count == 0)
            {
                Debug.LogWarning("[RoomEnemySpawner] No available enemies (check the drop table, phase and unlock progress).", this);
                return;
            }

            var eligible = BuildEligible(pool, out var weights);

            int slots = EnemiesPerWave;
            for (int i = 0; i < slots; i++)
            {
                var entry = PickWeighted(eligible, weights);

                int min = Mathf.Max(1, entry.groupMin);
                int max = Mathf.Max(min, entry.groupMax);
                int group = Random.Range(min, max + 1);

                for (int g = 0; g < group; g++)
                    SpawnOne(entry);
            }
        }

        private void SpawnOne(ShapeEntry entry)
        {
            var point = spawnPoint.position + (Vector3)(Random.insideUnitCircle * spawnScatter);
            var e = Instantiate(entry.enemyPrefab, point, Quaternion.identity);
            e.GetComponent<Enemy>().SetSpawner(this);
            aliveEnemies++;
        }

        private List<ShapeEntry> GetEnemyPool()
        {
            return debugUseAllEnemies ? dropTable.GetAllEnemyEntries() : dropTable.GetAvailableEnemyEntries();
        }

        /// <summary>
        /// Only enemies at or below the room tier are eligible. Enemies of the room's own tier are the most likely,
        /// each tier below is less likely by tierWeightFalloff.
        /// </summary>
        private List<ShapeEntry> BuildEligible(List<ShapeEntry> pool, out float[] weights)
        {
            var eligible = pool.FindAll(x => x.enemyTier <= roomTier);

            // Nothing that easy is available yet: use the easiest available enemies so the room is never empty.
            if (eligible.Count == 0)
            {
                int lowest = int.MaxValue;
                foreach (var entry in pool) lowest = Mathf.Min(lowest, entry.enemyTier);
                eligible = pool.FindAll(x => x.enemyTier == lowest);
            }

            weights = new float[eligible.Count];
            for (int i = 0; i < eligible.Count; i++)
            {
                int gap = Mathf.Max(0, roomTier - eligible[i].enemyTier);
                weights[i] = Mathf.Pow(tierWeightFalloff, gap);
            }
            return eligible;
        }

        private static ShapeEntry PickWeighted(List<ShapeEntry> eligible, float[] weights)
        {
            float total = 0f;
            for (int i = 0; i < weights.Length; i++) total += weights[i];

            float roll = Random.value * total;
            for (int i = 0; i < eligible.Count; i++)
            {
                roll -= weights[i];
                if (roll <= 0f) return eligible[i];
            }
            return eligible[eligible.Count - 1];
        }

        private void RoomClear()
        {

            PlayerStats.Instance.ModifyRoomCleared(1);
            PlayerStats.Instance.ModifyShards(shardsOnClear);

            if (dropTable != null)
            {
                var unlockedTypes = typesEncounteredThisRoom.Where(t => dropTable.IsUnlocked(t)).ToList();
                if (unlockedTypes.Count > 0)
                {
                    var guaranteed = unlockedTypes[Random.Range(0, unlockedTypes.Count)];
                    SpawnShapeDrop(guaranteed, spawnPoint.position);
                }
            }

            this.enabled = false;
        }

        /// <summary>Right-click the component header and choose "Log Spawn Plan" to see the numbers for the current progress.</summary>
        [ContextMenu("Log Spawn Plan")]
        private void LogSpawnPlan()
        {
            if (dropTable == null) { Debug.Log("[RoomEnemySpawner] No dropTable assigned.", this); return; }

            var pool = GetEnemyPool();
            if (pool.Count == 0) { Debug.Log("[RoomEnemySpawner] No available enemies.", this); return; }

            var eligible = BuildEligible(pool, out var weights);
            float total = weights.Sum();

            var sb = new System.Text.StringBuilder();
            sb.AppendLine($"Tier {roomTier}: {WaveCount} waves x {EnemiesPerWave} spawn slots (a swarm type fills one slot with a whole group)");
            for (int i = 0; i < eligible.Count; i++)
                sb.AppendLine($"  {eligible[i].shapeType} (enemy tier {eligible[i].enemyTier}): {weights[i] / total:P0}");
            Debug.Log(sb.ToString(), this);
        }
    }
}