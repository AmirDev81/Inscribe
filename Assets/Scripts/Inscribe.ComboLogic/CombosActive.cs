using System;
using System.Collections.Generic;

namespace Inscribe.ComboLogic
{
    public static class CombosActive
    {
        private static readonly Dictionary<ComboType, bool> active = new();

        public static event Action<ComboType, bool> OnComboToggled;

        public static bool IsActive(ComboType type) =>
            active.TryGetValue(type, out var value) && value;

        public static void SetActive(ComboType type, bool toggle)
        {
            active[type] = toggle;

            OnComboToggled?.Invoke(type, toggle);
        }
    }
}