using Inscribe.Core;
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.ComboLogic
{
    public static class CombosActive
    {
        private static readonly Dictionary<ComboType, bool> active = new();
        private static readonly HashSet<ComboType> unlocked = new();
        private static readonly HashSet<ComboType> discovered = new();
        public static event Action<ComboType, bool> OnComboToggled;

        public static bool IsActive(ComboType type) =>
            active.TryGetValue(type, out var value) && value;

        public static bool IsUnlocked(ComboType type) =>
            unlocked.Contains(type);

        public static bool TryUnlock(ComboType type) =>
            unlocked.Add(type);

        public static void SetActive(ComboType type, bool toggle)
        {
            active[type] = toggle;
            OnComboToggled?.Invoke(type, toggle);
        }
        public static bool IsDiscovered(ComboType type) => discovered.Contains(type);

        public static bool Discover(ComboType type) => discovered.Add(type);
        public static void ResetRun()
        {
            // Notify effect handlers before clearing the active state.
            foreach (var type in new List<ComboType>(active.Keys))
            {
                if (IsActive(type))
                    SetActive(type, false);
            }

            active.Clear();
            unlocked.Clear();
            discovered.Clear();
        }

        /// <summary>
        /// Clears static state when entering play mode with domain reload disabled.
        /// Also reconnects the run lifecycle event.
        /// </summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            active.Clear();
            unlocked.Clear();
            OnComboToggled = null;

            RunManager.OnRunStarted -= ResetRun;
            RunManager.OnRunStarted += ResetRun;
        }
    }
}