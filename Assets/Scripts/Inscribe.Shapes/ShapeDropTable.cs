using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.Shapes
{
    using Inscribe.Core;
    using System.Collections.Generic;
    using System.Linq;
    using UnityEngine;
    using static UnityEngine.EventSystems.EventTrigger;

    [CreateAssetMenu(menuName = "Inscribe/Shape Drop Table")]
    public class ShapeDropTable : ScriptableObject
    {
        public List<ShapeEntry> entries;

        public List<ShapeStats> GetShapeStats(ShapeTypes type) 
        {
            return entries.First(e => e.shapeType == type)?.shapeStats;
        }

        public bool IsEnemyAvailable(ShapeEntry e) => 
            PhaseProgress.HasReached(EffectivePhase(e)) && MetaProgress.IsUnlocked(e.unlockStep);

        public bool IsShapeAvailable(ShapeEntry e) =>
            PhaseProgress.HasReached(EffectivePhase(e)) && MetaProgress.IsUnlocked(e.unlockStep);

        public int EffectivePhase(ShapeEntry e) => e.phase > 0 ? e.phase : e.unlockStep + 1;

        private ShapeEntry Find(ShapeTypes type) => entries.Find(x => x.shapeType == type);

        public GameObject GetPrefab(ShapeTypes type)
        {
            var entry = Find(type);
            return entry != null && IsShapeAvailable(entry) ? entry.pickupPrefab : null;
        }

        public GameObject GetEnemyPrefab(ShapeTypes type)
        {
            var entry = Find(type);
            return entry != null && IsEnemyAvailable(entry) ? entry.enemyPrefab : null;
        }

        public Texture2D GetIcon(ShapeTypes type)
        {
            return Find(type)?.icon;
        }

        public bool IsUnlocked(ShapeTypes type)
        {
            var entry = Find(type);
            return entry != null && IsShapeAvailable(entry);
        }

        public List<ShapeTypes> GetUnlockedTypes()
        {
            return entries.Where(x => IsShapeAvailable(x)).Select(x => x.shapeType).ToList();
        }

        public List<ShapeEntry> GetAvailableEnemyEntries()
        {
            return entries.Where(x => x.enemyPrefab != null && IsEnemyAvailable(x)).ToList();
        }

        public List<ShapeEntry> GetAllEnemyEntries()
        {
            return entries.Where(x => x.enemyPrefab != null).ToList();
        }


    }
}
