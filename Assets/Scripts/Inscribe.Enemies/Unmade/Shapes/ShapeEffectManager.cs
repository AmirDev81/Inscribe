using Inscribe.Player;
using System.Collections.Generic;

namespace Inscribe.Enemies.Unmade.Shapes
{
    public static class ShapeEffectManager
    {
        private static readonly List<ArenaShape> _active = new();

        public static void Register(ArenaShape shape)
        {
            if (shape != null && !_active.Contains(shape))
                _active.Add(shape);
        }

        public static void Unregister(ArenaShape shape)
        {
            if (shape != null) _active.Remove(shape);
        }

        /// <summary>
        /// Force-ends all active effects. Guarantees inversion resets and every
        /// active ArenaShape is destroyed — used on phase exit, boss death, and any
        /// interrupt. Safe to call mid-tick.
        /// </summary>
        public static void ClearAll()
        {
            var snapshot = _active.ToArray();
            _active.Clear();

            foreach (var shape in snapshot)
                if (shape != null) shape.ForceDeactivate();

            PlayerMovementModifier.Reset();
        }

        /// <summary>Maintenance — prunes destroyed entries. Shapes self-Update.</summary>
        public static void Tick(float dt)
        {
            for (int i = _active.Count - 1; i >= 0; i--)
                if (_active[i] == null) _active.RemoveAt(i);
        }
    }
}