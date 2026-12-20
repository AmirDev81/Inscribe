using UnityEngine;

namespace Inscribe.Player
{
    public static class PlayerMovementModifier
    {
        private static int _inversionCount;

        public static bool IsInverted => _inversionCount > 0;

        public static void AddInversion() => _inversionCount++;
        public static void RemoveInversion() => _inversionCount = Mathf.Max(0, _inversionCount - 1);

        /// <summary>Hard reset — used by ShapeEffectManager.ClearAll as a safety net.</summary>
        public static void Reset() => _inversionCount = 0;
    }
}