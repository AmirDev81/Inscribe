namespace Inscribe.Enemies.Unmade.Phases
{
    public class IdentityRevealPhase : UnmadePhase
    {
        private const float RevealDuration = 2f; // TUNE: reveal animation length.

        private float _timer;

        public IdentityRevealPhase(UnmadeBoss boss) : base(boss) { }

        public override UnmadePhaseType Type => UnmadePhaseType.IdentityReveal;
        public override UnmadeHealthPool ActiveBar => null; // invulnerable during reveal

        public override void OnEnter()
        {
            _timer = RevealDuration;

            if (boss.SpiralVisual != null) boss.SpiralVisual.SetActive(false);
            if (boss.UnmadeVisual != null) boss.UnmadeVisual.SetActive(true);

            boss.HealthBarUI?.ShowUnmade();
            boss.SecondBar.Reset(0.5f);
        }

        public override void OnTick(float dt)
        {
            _timer -= dt;
            if (_timer <= 0f) TransitionTo(UnmadePhaseType.RealPhase2);
        }
    }
}