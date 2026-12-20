using Inscribe.Utility;
using UnityEngine;

namespace Inscribe.Enemies.Unmade.SpiralAttacks
{
    public class TargetedArmThrust
    {
        private readonly GameObject _armPrefab;
        private readonly Transform _boss;
        private readonly float _damage;
        private readonly float _holdDuration;

        private readonly Timer _holdTimer = new Timer();

        public TargetedArmThrust(GameObject armPrefab, Transform boss, float damage, float holdDuration)
        {
            _armPrefab = armPrefab;
            _boss = boss;
            _damage = damage;
            _holdDuration = holdDuration;
        }

        public void Begin(Vector2 target)
        {
            _holdTimer.StartTimer(_holdDuration);
            _boss.GetComponent<UnmadeBoss>().ArmParent.ExtendArmsTwordsPlayer(1);
        }

        public void Tick(float dt)
        {
            //_boss.GetComponent<UnmadeBoss>().ArmParent.ExtendArmsTwordsPlayer(2);
            _holdTimer.UpdateTimer();
            if (_holdTimer.Done) End();
        }



        public void End() => _boss.GetComponent<UnmadeBoss>().ArmParent.ResetAllArms();
    }
}