using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.Enemies.Unmade.SpiralAttacks
{
    public static class GravitationalForce
    {
        private static readonly List<GravitationalField> _active = new();

        public static GravitationalField Spawn(Vector2 source, float strength, bool isPull, float duration)
        {
            var go = new GameObject("GravitationalField");
            go.transform.position = source;
            var field = go.AddComponent<GravitationalField>();
            field.Init(source, strength, isPull, duration);

            _active.Add(field);
            field.OnExpired += () => _active.Remove(field);
            return field;
        }

        /// <summary>Destroys all active fields — called on phase exit / boss defeat.</summary>
        public static void ClearAll()
        {
            for (int i = _active.Count - 1; i >= 0; i--)
            {
                var f = _active[i];
                if (f != null && f.gameObject != null) Object.Destroy(f.gameObject);
            }
            _active.Clear();
        }
    }
}