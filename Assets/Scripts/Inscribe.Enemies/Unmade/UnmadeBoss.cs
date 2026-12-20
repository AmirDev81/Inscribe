using Inscribe.Core;
using Inscribe.Enemies.Unmade.Phases;
using Inscribe.Enemies.Unmade.Shapes;
using Inscribe.Enemies.Unmade.SpiralAttacks;
using UnityEngine;

namespace Inscribe.Enemies.Unmade
{
    public class UnmadeBoss : MonoBehaviour, IDamageable
    {
        [Header("Health Bars")]
        [SerializeField] private float _firstBarMaxHealth = 1000f;
        [SerializeField] private float _secondBarMaxHealth = 800f;

        [Header("UI")]
        [SerializeField] private UnmadeHealthBarUI _healthBarUI;

        [Header("Visuals")]
        [SerializeField] private GameObject _spiralVisual;
        [SerializeField] private GameObject _unmadeVisual;
        [Header("Phase 1 — Spiral")]
        [SerializeField] private GameObject _orbitingProjectilePrefab;
        [SerializeField] private Transform _attackContainer;

        [Header("Fake Phase 2 — Arms")]
        [SerializeField] private GameObject _armParent;
        public GameObject ArmPrefab => _armParent;

        [Header("Arena Shapes")]
        [SerializeField] private GameObject _arenaShapeTrianglePrefab;
        [SerializeField] private GameObject _arenaShapeSquarePrefab;
        [SerializeField] private GameObject _arenaShapeHexagonPrefab;

        [Header("Real Phase 3 — Hypnosis")]
        [SerializeField] private GameObject _hypnosisIllusionPrefab;

        public GameObject HypnosisIllusionPrefab => _hypnosisIllusionPrefab;
        public GameObject ArenaShapeTrianglePrefab => _arenaShapeTrianglePrefab;
        public GameObject ArenaShapeSquarePrefab => _arenaShapeSquarePrefab;
        public GameObject ArenaShapeHexagonPrefab => _arenaShapeHexagonPrefab;

        public GameObject OrbitingProjectilePrefab => _orbitingProjectilePrefab;
        public Transform AttackContainer => _attackContainer;

        public UnmadeHealthPool FirstBar { get; private set; }
        public UnmadeHealthPool SecondBar { get; private set; }

        public UnmadePhase CurrentPhase { get; private set; }
        public UnmadePhaseType CurrentPhaseType => CurrentPhase?.Type ?? UnmadePhaseType.Phase1;

        public UnmadeHealthBarUI HealthBarUI => _healthBarUI;
        public GameObject SpiralVisual => _spiralVisual;
        public GameObject UnmadeVisual => _unmadeVisual;

        public UnmadeArmParent ArmParent;

        // VFX: hook point for boss defeat effects.
        [HideInInspector] public System.Action OnDefeated;

        /// <summary>VFX/SFX hook: fires on every phase change. Args = (from, to).</summary>
        public event System.Action<UnmadePhaseType, UnmadePhaseType> OnPhaseChanged;

        private bool _initialized;

        private void Awake()
        {
            FirstBar = new UnmadeHealthPool(_firstBarMaxHealth);
            SecondBar = new UnmadeHealthPool(_secondBarMaxHealth);

            FirstBar.OnChanged += HandleBarChanged;
            SecondBar.OnChanged += HandleBarChanged;
            ArmParent = _armParent.GetComponent<UnmadeArmParent>();
        }

        private void Start()
        {
            _initialized = true;

            if (_unmadeVisual != null) _unmadeVisual.SetActive(false);
            if (_spiralVisual != null) _spiralVisual.SetActive(true);

            _healthBarUI?.ShowSpiral();
            _healthBarUI?.Tick(FirstBar, SecondBar);

            ChangePhase(UnmadePhaseType.FakePhase2);
        }

        private void Update()
        {
            if (!_initialized) return;
            CurrentPhase?.OnTick(Time.deltaTime);
            ShapeEffectManager.Tick(Time.deltaTime);
            _healthBarUI?.Tick(FirstBar, SecondBar);
        }
        public void ChangePhase(UnmadePhaseType type)
        {
            var previous = CurrentPhaseType;
            CurrentPhase?.OnExit();
            CurrentPhase = CreatePhase(type);
            CurrentPhase?.OnEnter();

            if (previous != type)
                OnPhaseChanged?.Invoke(previous, type);

            var bar = CurrentPhase?.ActiveBar;
            if (bar != null) CurrentPhase.OnHealthChanged(bar);
        }

        private UnmadePhase CreatePhase(UnmadePhaseType type)
        {
            return type switch
            {
                UnmadePhaseType.Phase1 => new SpiralPhaseOne(this),
                UnmadePhaseType.FakePhase2 => new SpiralFakePhaseTwo(this),
                UnmadePhaseType.IdentityReveal => new IdentityRevealPhase(this),
                UnmadePhaseType.RealPhase2 => new RealPhaseTwo(this),
                UnmadePhaseType.RealPhase3 => new RealPhaseThree(this),
                UnmadePhaseType.Defeated => new DefeatedPhase(this),
                _ => null
            };
        }
        public void TakeDamage(float damage)
        {
            if (CurrentPhase == null) return;

            CurrentPhase.OnTakeDamage(damage);

            var bar = CurrentPhase.ActiveBar;
            if (bar == null || bar.IsDepleted) return;

            bar.ApplyDamage(damage);
        }

        private void HandleBarChanged(UnmadeHealthPool pool)
        {
            CurrentPhase?.OnHealthChanged(pool);
        }

        private void OnDestroy()
        {
            if (FirstBar != null) FirstBar.OnChanged -= HandleBarChanged;
            if (SecondBar != null) SecondBar.OnChanged -= HandleBarChanged;

            ShapeEffectManager.ClearAll();
            GravitationalForce.ClearAll();
        }
    }
}