using Inscribe.Player;
using Inscribe.Utility;
using UnityEngine;

namespace Inscribe.Enemies.Unmade
{
    public class HypnosisIllusionSpawner
    {
        private readonly GameObject _prefab;
        private readonly Transform  _boss;
        private readonly Transform  _parent;

        private readonly Timer _spawnTimer = new Timer();
        private readonly Timer _windowTimer = new Timer();

        private readonly float _spawnInterval;
        private readonly float _illusionLifetime;
        private readonly float _spawnRadius;

        public bool IsRunning { get; private set; }

        public HypnosisIllusionSpawner(GameObject prefab, Transform boss, Transform parent, float spawnInterval = 0.7f, float illusionLifetime = 2.5f, float spawnRadius = 2.5f)
        {
            _prefab = prefab;
            _boss = boss;
            _parent = parent;
            _spawnInterval = spawnInterval;
            _illusionLifetime = illusionLifetime;
            _spawnRadius = spawnRadius;
        }

        public void Begin(float duration)
        {
            IsRunning = true;
            _windowTimer.StartTimer(duration);
            _spawnTimer.StartTimer(0f);
        }

        public void Tick(float dt)
        {
            if (!IsRunning) return;

            _windowTimer.UpdateTimer();
            _spawnTimer.UpdateTimer();

            if (_spawnTimer.Done)
            {
                SpawnOne();
                _spawnTimer.StartTimer(_spawnInterval);
            }

            if (_windowTimer.Done) End();
        }

        public void End() { IsRunning = false; }

        private void SpawnOne()
        {
            if (_prefab == null || _boss == null) return;

            Vector2 origin = (Vector2)_boss.position
                             + Random.insideUnitCircle * _spawnRadius;

            Vector2 target = PlayerScript.Instance != null
                ? (Vector2)PlayerScript.Instance.transform.position
                : origin;

            var go = Object.Instantiate(_prefab, origin, Quaternion.identity, _parent);
            var illusion = go.GetComponent<HypnosisIllusion>();
            if (illusion == null)
            {
                Debug.LogWarning("[HypnosisIllusionSpawner] Prefab missing HypnosisIllusion component.");
                Object.Destroy(go);
                return;
            }

            illusion.Init(origin, target, _illusionLifetime);
        }
    }
}