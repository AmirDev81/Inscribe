using Inscribe.ComboLogic;
using Inscribe.Core;
using Inscribe.Utility;
using UnityEngine;
namespace Inscribe.Player
{
    public class RailShooting : IGunFireEffect
    {
        private bool _active;
        public bool railShotActive => _active;

        public float railShotRange => PlayerStats.Instance.Range.Value;
        public float railShotCooldownMultiplier = 1.7f;
        public float railShotDamage => PlayerStats.Instance.AttackDamage.Value;
        public LineRenderer beamRenderer;
        public float beamVisualDuration = 0.08f;
        public Timer beamVisualTimer;

        private float _cooldownTimer;
        private Camera _cam;

        private Vector3 origin;
        private Vector3 aimDir;

        public bool BlocksDefaultFire => _active;

        public RailShooting(LineRenderer beamRenderer)
        {
            this.beamRenderer = beamRenderer;
        }

        public void OnEquip() => _active = true;

        public void OnUnequip()
        {
            _active = false;
            if (beamRenderer != null) beamRenderer.enabled = false;
        }

        public int ModifyBulletCount(int count) => count;
        public float ModifyDamageMultiplier(int bulletIndex, float currentMultiplier) => currentMultiplier;

        public void Awake()
        {
            if (beamRenderer != null)
            {
                beamRenderer.enabled = false;
                beamRenderer.positionCount = 2;
            }
            beamVisualTimer = new Timer();
            _cam = Camera.main;
            origin = PlayerScript.Instance.transform.position;
        }

        public void Update()
        {
            if (!_active)
                return;

            origin = PlayerScript.Instance.transform.position;
            aimDir = GetAimDirection();

            beamVisualTimer.UpdateTimer();
            _cooldownTimer -= Time.deltaTime;

            if (Input.GetMouseButton(0) && _cooldownTimer <= 0f)
            {
                FireRailShot();
            }
            if (beamVisualTimer.Done && beamRenderer != null)
            {
                beamRenderer.enabled = false;
            }
        }

        private Vector3 GetAimDirection()
        {
            Vector3 mouseWorld = _cam.ScreenToWorldOnPlane(
                Input.mousePosition,
                origin.z
            );

            Vector3 dir = mouseWorld - origin;
            dir.z = 0f;

            return dir.normalized;
        }

        private void FireRailShot()
        {
            _cooldownTimer = PlayerStats.Instance.Firerate.Value * railShotCooldownMultiplier;

            var hits = Physics2D.RaycastAll(origin, aimDir, railShotRange);

            foreach (var hit in hits)
            {
                if (hit.collider.TryGetComponent<IDamageable>(out var damageable))
                {
                    if (damageable is PlayerScript)
                        continue;
                    damageable.TakeDamage(railShotDamage);
                }
            }

            if (beamRenderer != null)
                FlashBeam();
        }

        private void FlashBeam()
        {
            beamRenderer.SetPosition(0, origin);
            beamRenderer.SetPosition(1, origin + aimDir * railShotRange);
            beamRenderer.enabled = true;
            beamVisualTimer.StartTimer(beamVisualDuration);
        }
    }
}
