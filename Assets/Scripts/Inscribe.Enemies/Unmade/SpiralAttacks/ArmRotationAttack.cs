using Inscribe.Utility;
using UnityEngine;

namespace Inscribe.Enemies.Unmade.SpiralAttacks
{
    public class ArmRotationAttack
    {
        private readonly GameObject _armPrefab;
        private readonly Transform _boss;
        private readonly float _rotationSpeed;
        private readonly float _damage;

        public ArmRotationAttack(GameObject armPrefab, Transform boss, float rotationSpeed, float damage)
        {
            _armPrefab = armPrefab;
            _boss = boss;
            _rotationSpeed = rotationSpeed;
            _damage = damage;
        }

        public void PassiveRotation(float dt)
        {
            _armPrefab.transform.Rotate(0f, 0f, _rotationSpeed * dt);
        }
    }
}