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

        public bool CanUnlock(IReadOnlyCollection<KeyData> held)
        {
            if (requiredKeys.Count == 0) return true;
            if (held == null) return false;
            return requireAll
                ? requiredKeys.All(held.Contains)
                : requiredKeys.Any(held.Contains);
        }
    }
}
