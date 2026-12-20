using Inscribe.Core;
using Inscribe.Utility;
using UnityEngine;

namespace Inscribe.Enemies.Unmade.SpiralAttacks
{

    public class ContactDamageDealer : MonoBehaviour
    {
        [SerializeField] private float _damage = 10f;
        [SerializeField] private float _cooldown = 0.75f;
        [SerializeField] private string _playerTag = "Player";

        private readonly Timer _timer = new Timer();
        private bool _armed = true;

        public void Configure(float damage, float cooldown)
        {
            _damage = damage;
            _cooldown = cooldown;
        }

        public void SetArmed(bool armed) => _armed = armed;

        private void Update() => _timer.UpdateTimer();

        public void TryHit(Collider2D other)
        {
            if (!_armed || !other.CompareTag(_playerTag)) return;
            if (!_timer.Done) return;

            _timer.StartTimer(_cooldown);
            var dmg = other.GetComponentInParent<IDamageable>();
            dmg?.TakeDamage(_damage);
        }

        private void OnTriggerStay2D(Collider2D other)
        {
            if (!_armed || !other.CompareTag(_playerTag)) return;
            if (!_timer.Done) return;

            _timer.StartTimer(_cooldown);
            var dmg = other.GetComponentInParent<IDamageable>();
            dmg?.TakeDamage(_damage);
        }
    }
}