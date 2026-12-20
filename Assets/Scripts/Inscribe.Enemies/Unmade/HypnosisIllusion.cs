using UnityEngine;

namespace Inscribe.Enemies.Unmade
{
    /// <summary>
    /// Non-damaging visual decoy. Spawns at origin, drifts toward a captured
    /// target position (the player's prior position), and fades out over lifetime.
    /// No collider, no damage, no player interaction — pure distraction.
    /// </summary>
    public class HypnosisIllusion : MonoBehaviour
    {
        [SerializeField] private float _moveSpeed = 1.5f;
        [SerializeField] private float _lifetime  = 2.5f;

        private Vector2 _target;
        private SpriteRenderer _sr;
        private Color _baseColor;
        private float _timer;

        public void Init(Vector2 origin, Vector2 target, float lifetime)
        {
            transform.position = origin;
            _target = target;
            _lifetime = lifetime;
            _timer = lifetime;

            _sr = GetComponent<SpriteRenderer>();
            if (_sr != null) _baseColor = _sr.color;
        }

        private void Update()
        {
            float dt = Time.deltaTime;
            _timer -= dt;

            if (_timer <= 0f)
            {
                Destroy(gameObject);
                return;
            }

            transform.position = Vector2.MoveTowards(transform.position, _target, _moveSpeed * dt);

            if (_sr != null)
            {
                float t = Mathf.Clamp01(_timer / _lifetime);
                var c = _baseColor;
                c.a = _baseColor.a * t;
                _sr.color = c;
            }
        }
    }
}