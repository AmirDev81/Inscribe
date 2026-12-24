using Inscribe.Utility;
using System.Collections;
using UnityEngine;

namespace Inscribe.Enemies
{
    public class EnemyPentagon : Enemy
    {
        Transform _gun;
        private bool isFiring = false;

        [SerializeField] private GameObject _projectile;
        [SerializeField] private float damage;
        [SerializeField] private float firerateValue;
        [SerializeField] private float minShootingDistance;

        private Timer fireRate = new Timer();
        private void Awake()
        {
            SetInitialStats();
            _gun = Instantiate(new GameObject("gun"), transform).transform;
            spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            fireRate.UpdateTimer();
            if (DistanceToTarget(playerPosition) > followStopDistance)
            {
                MoveTowards(playerPosition, _normalMoveSpeed);
            }
            _gun.RotateTowardsObject2DLerp(playerPosition, 0.07f);

            if (fireRate.Done && !isFiring && DistanceToTarget(playerPosition) < minShootingDistance)
            {
                Shoot(5);
            }
        }

        private void Shoot(int count)
        {
            StartCoroutine(PartialShoot(count));
        }

        public IEnumerator PartialShoot(int number)
        {
            isFiring = true;
            for (int i = number; i > 0; i--)
            {
                var bullet = Instantiate(_projectile, transform.position, _gun.rotation).gameObject.GetComponent<EnemyBullet>();
                bullet.SetDamage(damage);
                bullet.SetRange(7.5f);
                yield return new WaitForSeconds(0.09f);
            }
            fireRate.StartTimer(firerateValue);
            isFiring = false;
        }
    }
}