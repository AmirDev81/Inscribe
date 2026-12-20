using Inscribe.Player;
using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.Enemies.Unmade.SpiralAttacks
{
    public class OrbitingProjectileManager
    {
        private readonly List<OrbitingProjectile> _active = new();
        private readonly GameObject _prefab;
        private readonly Transform _parent;

        public int ActiveCount => _active.Count;
        public int AbsorbedCount { get; private set; }

        public event System.Action OnProjectileAbsorbed;

        public OrbitingProjectileManager(GameObject prefab, Transform parent)
        {
            _prefab = prefab;
            _parent = parent;
        }

        public void SpawnRing(Transform boss, PlayerScript player, int count, float radius, float angularSpeed, float damage)
        {
            if (_prefab == null || boss == null)
            {
                Debug.LogWarning("[OrbitingProjectileManager] Missing prefab or boss.");
                return;
            }

            float baseAngle = 0f;
            if (player != null)
            {
                Vector2 toPlayer = (Vector2)player.transform.position - (Vector2)boss.position;
                baseAngle = Mathf.Atan2(toPlayer.y, toPlayer.x) * Mathf.Rad2Deg;
            }

            float step = count > 0 ? 360f / count : 0f;
            for (int i = 0; i < count; i++)
            {
                var go = UnityEngine.Object.Instantiate(_prefab, boss.position, Quaternion.identity, _parent);
                var proj = go.GetComponent<OrbitingProjectile>();
                if (proj == null)
                {
                    Debug.LogWarning("[OrbitingProjectileManager] Prefab missing OrbitingProjectile component.");
                    UnityEngine.Object.Destroy(go);
                    continue;
                }
                proj.Init(boss, baseAngle + step * i, radius, angularSpeed, damage);
                proj.OnAbsorbed += HandleAbsorbed;
                _active.Add(proj);
            }
        }

        public void RecallAll()
        {
            foreach (var p in _active)
                if (p != null) p.Recall();
        }

        public void ClearAll()
        {
            foreach (var p in _active)
            {
                if (p == null) continue;
                p.OnAbsorbed -= HandleAbsorbed;
                if (p.gameObject != null) UnityEngine.Object.Destroy(p.gameObject);
            }
            _active.Clear();
        }

        private void HandleAbsorbed(OrbitingProjectile proj)
        {
            if (proj == null) return;
            proj.OnAbsorbed -= HandleAbsorbed;
            _active.Remove(proj);
            AbsorbedCount++;
            OnProjectileAbsorbed?.Invoke();
            if (proj.gameObject != null) UnityEngine.Object.Destroy(proj.gameObject);
        }
    }
}