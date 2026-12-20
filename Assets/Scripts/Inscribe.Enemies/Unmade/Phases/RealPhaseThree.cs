using Inscribe.Enemies.Unmade.Shapes;
using Inscribe.Player;
using Inscribe.Utility;
using UnityEngine;

namespace Inscribe.Enemies.Unmade.Phases
{
    public class RealPhaseThree : UnmadePhase
    {
        // TUNE:
        private const int PairsPerSequence = 1;
        private const float DrawDuration = 1.6f;
        private const float PairLifetime = 3.5f;
        private const float BetweenPairs = 2f;
        private const float BetweenSequences = 2.5f;
        private const float SpiralReturnDuration = 4.5f;
        private const float InitialDelay = 2.5f;
        private const float ShapeRadius = 10f;

        private enum State { DrawingPairs, BetweenSequences, SpiralReturn }

        private ShapeDrawingController _drawer;
        private SpiralReturnSequence _spiralReturn;
        private HypnosisIllusionSpawner _hypnosis;

        private State _state;
        private int _pairsDrawnThisSequence;

        private readonly Timer _pairPauseTimer = new Timer();
        private readonly Timer _sequencePauseTimer = new Timer();

        public RealPhaseThree(UnmadeBoss boss) : base(boss) { }

        public override UnmadePhaseType Type => UnmadePhaseType.RealPhase3;
        public override UnmadeHealthPool ActiveBar => boss.SecondBar;

        public override void OnEnter()
        {
            _drawer = new ShapeDrawingController(boss);
            _spiralReturn = new SpiralReturnSequence(boss);
            _hypnosis = new HypnosisIllusionSpawner(
                boss.HypnosisIllusionPrefab,
                boss.transform,
                boss.AttackContainer != null ? boss.AttackContainer : boss.transform);

            _state = State.DrawingPairs;
            _pairsDrawnThisSequence = 0;

            HideBossVisuals();
            _pairPauseTimer.StartTimer(InitialDelay);
        }

        public override void OnTick(float dt)
        {
            _drawer.Tick(dt);
            _spiralReturn.Tick(dt);
            _hypnosis.Tick(dt);

            _pairPauseTimer.UpdateTimer();
            _sequencePauseTimer.UpdateTimer();

            switch (_state)
            {
                case State.DrawingPairs: TickDrawingPairs(); break;
                case State.BetweenSequences: TickBetweenSequences(); break;
                case State.SpiralReturn: TickSpiralReturn(); break;
            }
        }

        public override void OnExit()
        {
            _drawer?.ClearAll();
            _drawer = null;

            _spiralReturn?.End();
            _spiralReturn = null;

            _hypnosis?.End();
            _hypnosis = null;

            ShapeEffectManager.ClearAll();

            if (boss.SpiralVisual != null) boss.SpiralVisual.SetActive(false);
            if (boss.UnmadeVisual != null) boss.UnmadeVisual.SetActive(true);
        }

        public override void OnHealthChanged(UnmadeHealthPool pool)
        {
            if (pool == null || pool != ActiveBar) return;
            if (pool.IsDepleted)
                TransitionTo(UnmadePhaseType.Defeated);
        }

        // ---- state ticks ----

        private void TickDrawingPairs()
        {
            if (_drawer.IsDrawing) return;
            if (!_pairPauseTimer.Done) return;

            if (_pairsDrawnThisSequence >= PairsPerSequence)
            {
                _state = State.BetweenSequences;
                _sequencePauseTimer.StartTimer(BetweenSequences);
                return;
            }

             DrawRandomPair();
            _pairsDrawnThisSequence++;
            _pairPauseTimer.StartTimer(BetweenPairs);
        }

        private void TickBetweenSequences()
        {
            if (!_sequencePauseTimer.Done) return;

            _pairsDrawnThisSequence = 0;
            _spiralReturn.Begin(SpiralReturnDuration);
            _hypnosis.Begin(SpiralReturnDuration);
            _state = State.SpiralReturn;
        }

        private void TickSpiralReturn()
        {
            if (!_spiralReturn.IsDone) return;

            _spiralReturn.End();
            _hypnosis.End();
            HideBossVisuals();

            _state = State.DrawingPairs;
            _pairPauseTimer.StartTimer(InitialDelay);
        }

        // ---- helpers ----

        private void DrawRandomPair()
        {
            // Spec: three possible combinations, each two distinct shapes.
            int pick = Random.Range(0, 3);
            GeometricShapeType a, b;
            switch (pick)
            {
                case 0: a = GeometricShapeType.Triangle; b = GeometricShapeType.Square; break;
                case 1: a = GeometricShapeType.Triangle; b = GeometricShapeType.Hexagon; break;
                default: a = GeometricShapeType.Square; b = GeometricShapeType.Hexagon; break;
            }
            Debug.Log(a + " " + b);
            _drawer.DrawPair(a, b, PlayerScript.Instance.transform.position, ShapeRadius, DrawDuration, PairLifetime);
        }

        private void HideBossVisuals()
        {
            if (boss.SpiralVisual != null) boss.SpiralVisual.SetActive(false);
            if (boss.UnmadeVisual != null) boss.UnmadeVisual.SetActive(false);
        }
    }
}