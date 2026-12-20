using Inscribe.Enemies.Unmade.SpiralAttacks;
using Inscribe.Player;
using Inscribe.Utility;
using UnityEngine;

namespace Inscribe.Enemies.Unmade.Phases
{
    public class SpiralFakePhaseTwo : UnmadePhase
    {
        // TUNE:
        private const float RotationSpeed = 90f;
        private const float ArmContactDamage = 10f;

        private const float ThrustDamage = 12f;
        private const float ThrustHoldDuration = 1f;
        private const float ThrustCooldown = 3f;

        private const float PullInterval = 6f;
        private const float PullStrength = 4f;   // m/s velocity offset
        private const float PullDuration = 0.7f;

        private ArmRotationAttack _armRotation;
        private Timer _madFrenzyTimer = new Timer();
        private bool _madFrenzyOnCD = false;
        private const float _madFrenzyDuration = 4;
        private const float _madFrenzyCooldown = 2;
        private TargetedArmThrust _armThrust;

        private readonly Timer _thrustCooldown = new Timer();
        private readonly Timer _pullTimer = new Timer();

        public SpiralFakePhaseTwo(UnmadeBoss boss) : base(boss) { }

        public override UnmadePhaseType Type => UnmadePhaseType.FakePhase2;
        public override UnmadeHealthPool ActiveBar => boss.FirstBar;

        private PassiveMovement _movementManager;

        public override void OnEnter()
        {
            _thrustCooldown.StartTimer(ThrustCooldown * 0.3f);
            _pullTimer.StartTimer(PullInterval * 0.5f);
            _armRotation = null;
            _armThrust = null;

            _movementManager = new PassiveMovement(boss.transform);
            _movementManager.SetMovementType(Type);
            _armThrust = new TargetedArmThrust(boss.ArmPrefab, boss.transform, ThrustDamage, ThrustHoldDuration);
            _movementManager.StartMovement(1.4f);
            _armRotation = new ArmRotationAttack(boss.ArmPrefab, boss.transform, RotationSpeed, ArmContactDamage);
            boss.ArmParent.ResetAllArms();
            _madFrenzyTimer.StartTimer(_madFrenzyDuration);
        }

        public override void OnTick(float dt)
        {
            _thrustCooldown.UpdateTimer();
            _pullTimer.UpdateTimer();
            _madFrenzyTimer.UpdateTimer();

            if (_madFrenzyTimer.Done)
            {
                if (_madFrenzyOnCD)  _madFrenzyTimer.StartTimer(_madFrenzyDuration);    else      _madFrenzyTimer.StartTimer(_madFrenzyCooldown);
                    _madFrenzyOnCD = !_madFrenzyOnCD;
            }

            _movementManager.StartMovement(!_madFrenzyOnCD ? 1.4f : 0);
            TickArmRotation(!_madFrenzyOnCD ? dt : 0);
            
            TickArmThrust(dt);
            TickPull();
        }

        public override void OnExit()
        {
            _armRotation = null;
            _armThrust?.End();
            _armThrust = null;
            GravitationalForce.ClearAll();
            _movementManager.StopMovement();
        }

        public override void OnHealthChanged(UnmadeHealthPool pool)
        {
            if (pool == null || pool != ActiveBar) return;
            if (pool.Value01 <= 0.10f)
                TransitionTo(UnmadePhaseType.IdentityReveal);
        }

        private void TickArmRotation(float dt)
        {
            _armRotation.PassiveRotation(dt);
        }
        
        private void TickArmThrust(float dt)
        {
            if (!_madFrenzyOnCD)
                return;
            _armThrust.Tick(dt);

            if (_thrustCooldown.Done && boss.ArmPrefab != null && PlayerScript.Instance != null)
            {
                _armRotation.PassiveRotation(0);
                _armThrust.Begin(PlayerScript.Instance.transform.position);
                _thrustCooldown.StartTimer(ThrustCooldown + ThrustHoldDuration);
            }
        }

        private void TickPull()
        {
            if (!_pullTimer.Done) return;
            GravitationalForce.Spawn(boss.transform.position, PullStrength, isPull: true, duration: PullDuration);
            _pullTimer.StartTimer(PullInterval);
        }
    }
}