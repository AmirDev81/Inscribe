using Inscribe.Utility;
using System.Collections.Generic;
using UnityEngine;
using Inscribe.Enemies.Unmade;
namespace Inscribe.Enemies.Unmade.Shapes
{
    /// <summary>
    /// Owns the drawing animation. Each call to DrawSingle / DrawPair spawns
    /// ArenaShape prefabs and drives Draw(progress) over drawDuration.
    /// When drawing completes, each shape activates and starts its own lifetime.
    /// </summary>
    public class ShapeDrawingController
    {
        /// <summary>VFX/SFX hook: fires when a drawn shape finishes animating and activates.</summary>
        public event System.Action<ArenaShape> OnShapeActivated;
        private class Pending
        {
            public ArenaShape Shape;
            public Timer DrawTimer;
            public float TotalDuration;
        }

        private readonly UnmadeBoss _boss;
        private readonly List<Pending> _pending = new();

        public bool IsDrawing => _pending.Count > 0;

        public ShapeDrawingController(UnmadeBoss boss) { _boss = boss; }

        public ArenaShape DrawSingle(GeometricShapeType type, Vector2 center, float radius, float drawDuration, float lifetime)
        {
            var shape = Spawn(type, center, radius, lifetime);
            Queue(shape, drawDuration);
            return shape;
        }

        public void DrawPair(GeometricShapeType a, GeometricShapeType b, Vector2 center, float radius, float drawDuration, float lifetime)
        {
            var shapeA = Spawn(a, center, radius, lifetime);
            var shapeB = Spawn(b, center, radius, lifetime);
            Queue(shapeA, drawDuration);
            Queue(shapeB, drawDuration);
        }

        public void Tick(float dt)
        {
            for (int i = _pending.Count - 1; i >= 0; i--)
            {
                var p = _pending[i];
                p.DrawTimer.UpdateTimer();

                if (p.Shape != null) p.Shape.Draw(p.DrawTimer.Value01);

                if (p.DrawTimer.Done)
                {
                    if (p.Shape != null)
                    {
                        p.Shape.Activate();
                        OnShapeActivated?.Invoke(p.Shape);
                    }
                    _pending.RemoveAt(i);
                }
            }
        }

        public void ClearAll()
        {
            foreach (var p in _pending)
                if (p.Shape != null && p.Shape.gameObject != null)
                    Object.Destroy(p.Shape.gameObject);
            _pending.Clear();
        }

        private void Queue(ArenaShape shape, float drawDuration)
        {
            if (shape == null) return;
            var t = new Timer();
            t.StartTimer(drawDuration);
            _pending.Add(new Pending { Shape = shape, DrawTimer = t, TotalDuration = drawDuration });
        }

        private ArenaShape Spawn(GeometricShapeType type, Vector2 center, float radius, float lifetime)
        {
            GameObject prefab = type switch
            {
                GeometricShapeType.Triangle => _boss.ArenaShapeTrianglePrefab,
                GeometricShapeType.Square   => _boss.ArenaShapeSquarePrefab,
                GeometricShapeType.Hexagon  => _boss.ArenaShapeHexagonPrefab,
                _ => null
            };

            if (prefab == null)
            {
                Debug.LogWarning($"[ShapeDrawingController] Missing prefab for {type}.");
                return null;
            }

            var parent = _boss.AttackContainer != null ? _boss.AttackContainer : _boss.transform;
            var go = Object.Instantiate(prefab, center, Quaternion.identity, parent);
            var shape = go.GetComponent<ArenaShape>();
            if (shape == null)
            {
                Debug.LogWarning($"[ShapeDrawingController] Prefab for {type} missing ArenaShape component.");
                Object.Destroy(go);
                return null;
            }

            shape.Initialize(type, center, radius, DefaultRotFor(type), lifetime);
            return shape;
        }

        private static float DefaultRotFor(GeometricShapeType t) => t switch
        {
            GeometricShapeType.Triangle => 0f,
            GeometricShapeType.Square   => -45f,  // axis-aligned square
            GeometricShapeType.Hexagon  => 0f,    // pointy-top hexagon
            _ => 0f
        };
    }
}