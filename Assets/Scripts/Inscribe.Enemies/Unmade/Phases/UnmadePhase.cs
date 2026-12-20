namespace Inscribe.Enemies.Unmade.Phases
{
    public abstract class UnmadePhase
    {
        protected readonly UnmadeBoss boss;

        protected UnmadePhase(UnmadeBoss boss)
        {
            this.boss = boss;
        }
        public abstract UnmadePhaseType Type { get; }

        /// <summary>Which health bar this phase routes damage into (null = invulnerable).</summary>
        public virtual UnmadeHealthPool ActiveBar => null;

        public virtual void OnEnter() { }
        public virtual void OnExit() { }
        public virtual void OnTick(float dt) { }
        public virtual void OnTakeDamage(float amount) { }
        public virtual void OnHealthChanged(UnmadeHealthPool pool) { }

        protected void TransitionTo(UnmadePhaseType type) => boss.ChangePhase(type);
    }
}