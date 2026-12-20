using Inscribe.Enemies.Unmade.Shapes;
using Inscribe.Enemies.Unmade.SpiralAttacks; // (unused here, kept for future shape-adjacent attacks)
using Inscribe.Utility;
using UnityEngine;

namespace Inscribe.Enemies.Unmade.Phases
{
    public class RealPhaseTwo : UnmadePhase
    {
        // TUNE:
        private const int ShapesPerSequence = 1;
        private const float DrawDuration = 1.2f;
        private const float ShapeLifetime = 3.0f;
        private const float BetweenShapes = 0.4f;
        private const float BetweenSequences = 1.0f;
        private const float SpiralReturnDuration = 5.0f;
        private const float InitialDelay = 0.6f;
        private const float ShapeRadius = 8f;

        private enum State { DrawingShapes, BetweenSequences, SpiralReturn }

        private ShapeDrawingController _drawer;
        private SpiralReturnSequence _spiralReturn;

        private State _state;
        private int _shapesDrawnThisSequence;

        private readonly Timer _shapePauseTimer = new Timer();
        private readonly Timer _sequencePauseTimer = new Timer();

        public RealPhaseTwo(UnmadeBoss boss) : base(boss) { }

        public override UnmadePhaseType Type => UnmadePhaseType.RealPhase2;
        public override UnmadeHealthPool ActiveBar => boss.SecondBar;

        public override void OnEnter()
        {
            _drawer = new ShapeDrawingController(boss);
            _spiralReturn = new SpiralReturnSequence(boss);

            _state = State.DrawingShapes;
            _shapesDrawnThisSequence = 0;

            HideBossVisuals();
            _shapePauseTimer.StartTimer(InitialDelay);
        }

        public override void OnTick(float dt)
        {
            _drawer.Tick(dt);
            _spiralReturn.Tick(dt);
            _shapePauseTimer.UpdateTimer();
            _sequencePauseTimer.UpdateTimer();

            switch (_state)
            {
                case State.DrawingShapes: TickDrawing(); break;
                case State.BetweenSequences: TickBetweenSequences(); break;
                case State.SpiralReturn: TickSpiralReturn(); break;
            }
        }

        public override void OnExit()
        {
            // Order matters: pending (drawing) shapes are not in ShapeEffectManager yet,
            // so we clear them first, then the activated ones.
            _drawer?.ClearAll();
            _drawer = null;

            _spiralReturn?.End();
            _spiralReturn = null;

            ShapeEffectManager.ClearAll();

            RestoreBossVisualsToDefault();
        }

        public override void OnHealthChanged(UnmadeHealthPool pool)
        {
            if (pool == null || pool != ActiveBar) return;
            if (pool.Value01 <= 0.20f) // TUNE: Real Phase 2 -> Real Phase 3 threshold
                TransitionTo(UnmadePhaseType.RealPhase3);
        }

        // ---- state ticks ----

        private void TickDrawing()
        {
            if (_drawer.IsDrawing) return;
            if (!_shapePauseTimer.Done) return;

            if (_shapesDrawnThisSequence >= ShapesPerSequence)
            {
                _state = State.BetweenSequences;
                _sequencePauseTimer.StartTimer(BetweenSequences);
                return;
            }

            DrawOneRandomShape();
            _shapesDrawnThisSequence++;
            _shapePauseTimer.StartTimer(BetweenShapes);
        }

        private void TickBetweenSequences()
        {
            if (!_sequencePauseTimer.Done) return;

            _shapesDrawnThisSequence = 0;
            _spiralReturn.Begin(SpiralReturnDuration);
            _state = State.SpiralReturn;
        }

        private void TickSpiralReturn()
        {
            if (!_spiralReturn.IsDone) return;

            _spiralReturn.End();
            HideBossVisuals();

            _state = State.DrawingShapes;
            _shapePauseTimer.StartTimer(InitialDelay);
        }

        // ---- helpers ----

        private void DrawOneRandomShape()
        {
            // VFX: the "arm" is implied by the shape's LineRenderer during Draw().
            // A dedicated arm renderer could be spawned here for polish.
            var type = (GeometricShapeType)Random.Range(0, 3);
            _drawer.DrawSingle(type, boss.transform.position, ShapeRadius, DrawDuration, ShapeLifetime);
        }

        private void HideBossVisuals()
        {
            if (boss.SpiralVisual != null) boss.SpiralVisual.SetActive(false);
            if (boss.UnmadeVisual != null) boss.UnmadeVisual.SetActive(false);
        }

        private void RestoreBossVisualsToDefault()
        {
            if (boss.SpiralVisual != null) boss.SpiralVisual.SetActive(false);
            if (boss.UnmadeVisual != null) boss.UnmadeVisual.SetActive(true);
        }
    }
}