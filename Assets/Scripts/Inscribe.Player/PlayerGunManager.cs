using Inscribe.ComboLogic;
using Inscribe.Core;
using Inscribe.Utility;
using System.Collections;
using UnityEngine;
namespace Inscribe.Player
{
    public class PlayerGunManager : Singleton<PlayerGunManager>
    {
        private Vector3 _mousePosition;
        [SerializeField] private Transform _gun;
        [SerializeField] private Camera _mCamera;
        [SerializeField] private GameObject _projectile;
        [SerializeField] private LineRenderer beamRenderer;

        private Timer fireRate = new Timer();
        private Timer burstTimer = new Timer();

        private int bullets;
        private bool isFiring = false;

        PlayerStats _stats => PlayerStats.Instance;
        RailShooting railshootin;

        private void Awake()
        {
            railshootin = new RailShooting(beamRenderer);
            railshootin.Awake();
        }

        private void Start()
        {
            var player = PlayerScript.Instance;
            if (player != null)
                player.Combos.Register(ComboType.RailShot, railshootin);
        }

        private void Update()
        {
            railshootin.Update();
            fireRate.UpdateTimer();
            burstTimer.UpdateTimer();

            _mousePosition = _mCamera.ScreenToWorldOnPlane(Input.mousePosition, _gun.position.z);
            _gun.transform.RotateTowardsObject2DLerp(_mousePosition, 0, 0);

            var combos = PlayerScript.Instance.Combos;
            if (Input.GetMouseButton(0) && fireRate.Done && !isFiring && !combos.BlocksDefaultFire)
            {
                Shoot(combos.ModifyBulletCount((int)PlayerStats.Instance.ProjectileCount.Value));
            }
        }
        private void Shoot(int count)
        {
            bullets = count;
            StartCoroutine(PartialShoot(bullets));
        }

        public IEnumerator PartialShoot(int number)
        {
            isFiring = true;
            var combos = PlayerScript.Instance.Combos;

            for (int i = number; i > 0; i--)
            {
                var bullet = Instantiate(_projectile, transform.position, _gun.rotation).gameObject.GetComponent<BulletScript>();
                int bulletIndex = i - 1;
                float baseMultiplier = _stats.GetProjectileDamageMultiplier(bulletIndex);
                bullet.SetDamageMultiplier(combos.ModifyBulletDamageMultiplier(bulletIndex, baseMultiplier));

                yield return new WaitForSeconds(0.09f);
            }
            fireRate.StartTimer(_stats.Firerate.Value);
            isFiring = false;
        }

    }
}
