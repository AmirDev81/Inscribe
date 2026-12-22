using System;
using System.Collections.Generic;
using UnityEngine;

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

        /// <summary>Clears static state when entering play mode with domain reload disabled.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            active.Clear();
            OnComboToggled = null;
        }
    }
}
