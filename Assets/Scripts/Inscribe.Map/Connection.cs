using System.Collections.Generic;

namespace Inscribe.Map
{
    public class Connection
    {
        public Room room;
        public LockData lockData;
        public bool isUnlocked;

        public bool IsPassable => lockData == null || isUnlocked;

        public bool TryUnlock(IReadOnlyCollection<KeyData> held)
        {
            if (IsPassable) return true;
            if (!lockData.CanUnlock(held)) return false;
            isUnlocked = true;
            return true;
        }
    }
}
