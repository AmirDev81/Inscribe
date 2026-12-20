using Inscribe.Player;
using Inscribe.Utility;
using UnityEngine;

namespace Inscribe.Enemies.Unmade.Shapes
{
    public class ArenaShapeHexagon : ArenaShape
    {
        [SerializeField] private float _damage = 10f;
        [SerializeField] private float _damageInterval = 0.75f;

        private bool _isSafe;
        private readonly Timer _damageTimer = new Timer();

        public bool IsSafe => _isSafe;

        public override void ApplyEffect(PlayerScript player)
        {
            _isSafe = Random.value < 0.5f;
            SetOutlineColor(_isSafe ? Color.green : Color.red);

            if (!_isSafe)
                _damageTimer.StartTimer(_damageInterval);
        }

        public override void RemoveEffect(PlayerScript player)
        {
            SetOutlineColor(Color.white);
        }

        protected override void Update()
        {
            base.Update();
            _damageTimer.UpdateTimer();
        }

        protected override void OnTriggerStay2D(Collider2D other)
        {
            base.OnTriggerStay2D(other);
            if (!_isActive || _isSafe) return;
            if (!other.CompareTag("Player")) return;
            if (!_damageTimer.Done) return;

            _damageTimer.StartTimer(_damageInterval);
            PlayerScript.Instance?.TakeDamage(_damage);
        }
    }
}