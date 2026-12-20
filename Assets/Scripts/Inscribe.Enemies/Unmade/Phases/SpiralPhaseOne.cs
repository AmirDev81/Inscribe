using Inscribe.Enemies.Unmade.SpiralAttacks;
using Inscribe.Player;
using Inscribe.Utility;
using UnityEngine;

namespace Inscribe.Enemies.Unmade.Phases
{
    public class SpiralPhaseOne : UnmadePhase
    {
        private const int   ProjectileCount = 6;
        private const float OrbitRadius = 4f;
        private const float OrbitAngularSpeed = 90f;
        private const float ProjectileDamage = 8f;
        private const float PushInterval = 4f;
        private const float PushStrength = 7f;
        private const float PushDuration = 0.9f;
        private const float RecallInterval = 8f;
        private const float RecallRespawnDelay = 2f;

        private OrbitingProjectileManager _projectiles;
        private readonly Timer _pushTimer = new Timer();
        private readonly Timer _recallTimer = new Timer();
        private readonly Timer _respawnTimer = new Timer();
        private bool _awaitingRespawn;

        public SpiralPhaseOne(UnmadeBoss boss) : base(boss) { }

        public override UnmadePhaseType Type => UnmadePhaseType.Phase1;
        public override UnmadeHealthPool ActiveBar => boss.FirstBar;

        private PassiveMovement _movementManager;

        public override void OnEnter()
        {
            var parent = boss.AttackContainer != null ? boss.AttackContainer : boss.transform;
            _projectiles = new OrbitingProjectileManager(boss.OrbitingProjectilePrefab, parent);

            _pushTimer.StartTimer(PushInterval);
            _recallTimer.StartTimer(RecallInterval);
            _awaitingRespawn = false;

            _movementManager = new PassiveMovement(boss.transform);
            _movementManager.SetMovementType(Type);
            _movementManager.StartMovement(1.7f);
            SpawnProjectileRing();
        }

        public override void OnTick(float dt)
        {
            _movementManager.TickMovement();
            _pushTimer.UpdateTimer();
            _recallTimer.UpdateTimer();
            if (_awaitingRespawn) _respawnTimer.UpdateTimer();

            if (_pushTimer.Done && Vector2.Distance(PlayerScript.Instance.transform.position,boss.transform.position) < 4)
            {
                GravitationalForce.Spawn(boss.transform.position, PushStrength, isPull: false, duration: PushDuration);
                _pushTimer.StartTimer(PushInterval);
            }

            if (_recallTimer.Done && _projectiles != null && _projectiles.ActiveCount > 0)
            {
                _projectiles.RecallAll();
                _recallTimer.StartTimer(RecallInterval);
                _awaitingRespawn = true;
                _respawnTimer.StartTimer(RecallRespawnDelay);
            }

            if (_awaitingRespawn && _respawnTimer.Done)
            {
                SpawnProjectileRing();
                _awaitingRespawn = false;
            }
        }

        public override void OnExit()
        {
            _projectiles?.ClearAll();
            _projectiles = null;
            _awaitingRespawn = false;
            GravitationalForce.ClearAll();
            _movementManager.StopMovement();
        }

        public override void OnHealthChanged(UnmadeHealthPool pool)
        {
            if (pool == null || pool != ActiveBar) return;
            if (pool.Value01 <= 0.50f)   // TUNE: Phase 1 -> Fake Phase 2 threshold
                TransitionTo(UnmadePhaseType.FakePhase2);
        }

        private void SpawnProjectileRing()
        {
            if (_projectiles == null) return;
            _projectiles.SpawnRing(
                boss.transform,
                PlayerScript.Instance,
                ProjectileCount,
                OrbitRadius,
                OrbitAngularSpeed,
                ProjectileDamage);
        }
    }
}