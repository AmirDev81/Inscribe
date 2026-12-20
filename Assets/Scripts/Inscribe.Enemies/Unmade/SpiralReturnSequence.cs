using Inscribe.Utility;

namespace Inscribe.Enemies.Unmade
{
    /// <summary>
    /// Brief window where the Spiral form reappears. Only swaps boss visuals
    /// and tracks a duration — damage remains routed to whatever the current
    /// phase's ActiveBar is. Hypnosis illusions (Real Phase 3) are ticked
    /// separately alongside this sequence, not inside it.
    /// </summary>
    public class SpiralReturnSequence
    {
        private readonly UnmadeBoss _boss;
        private readonly Timer _timer = new Timer();

        public bool IsRunning { get; private set; }
        public bool IsDone => IsRunning && _timer.Done;

        public SpiralReturnSequence(UnmadeBoss boss) { _boss = boss; }

        public void Begin(float duration)
        {
            IsRunning = true;
            _timer.StartTimer(duration);

            if (_boss.SpiralVisual != null) _boss.SpiralVisual.SetActive(false);
            if (_boss.UnmadeVisual != null) _boss.UnmadeVisual.SetActive(true);
        }

        public void Tick(float dt)
        {
            if (!IsRunning) return;
            _timer.UpdateTimer();
        }

        public void End()
        {
            if (!IsRunning) return;
            IsRunning = false;

            if (_boss.SpiralVisual != null) _boss.SpiralVisual.SetActive(false);
            if (_boss.UnmadeVisual != null) _boss.UnmadeVisual.SetActive(false);
        }
    }
}