using Inscribe.Core;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Inscribe.Map
{
    [CreateAssetMenu(menuName = "Escape/Lock")]
    public class LockData : ScriptableObject
    {
        public List<KeyData> requiredKeys = new();
        public bool requireAll = true;   // true = AND, false = OR
        public bool consumesKeys = false;
        public bool unlockWhenNoEnemies = true;

        public bool CanUnlock(IReadOnlyCollection<KeyData> held)
        {
            if (unlockWhenNoEnemies)
            {
                return EnemyCounter.Current == null || EnemyCounter.Current.AliveEnemies == 0;
            }

            if (requiredKeys.Count == 0) return true;
            if (held == null) return false;
            return requireAll
                ? requiredKeys.All(held.Contains)
                : requiredKeys.Any(held.Contains);
        }
    }
}
