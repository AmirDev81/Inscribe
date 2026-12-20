using Inscribe.ComboLogic;
using Inscribe.Core;
using UnityEngine;
namespace Inscribe.Enemies.Unmade.Phases
{
    public class DefeatedPhase : UnmadePhase
    {
        private const float DefeatDelay = 2f; // TUNE: delay before boss object is destroyed.

        private float _timer;

        public DefeatedPhase(UnmadeBoss boss) : base(boss) { }

        public override UnmadePhaseType Type => UnmadePhaseType.Defeated;
        public override UnmadeHealthPool ActiveBar => null;

        public override void OnEnter()
        {
            _timer = DefeatDelay;

            // Stop the boss from taking further hits.
            var col = boss.GetComponent<Collider2D>();
            if (col != null) col.enabled = false;

            boss.HealthBarUI?.HideBoth();

            // VFX: hook point for boss death VFX/SFX.
            Debug.Log("[UnmadeBoss] Defeated.");
            boss.OnDefeated?.Invoke();

            var revealedCombo = RecipeJournal.TryGrantFirstBossCombo();
            if (revealedCombo.HasValue)
                Debug.Log($"[UnmadeBoss] Boss defeat revealed combo: {revealedCombo.Value}");

            MetaProgress.AwardForRun(PlayerStats.Instance.RoomCleared);
        }

        public override void OnTick(float dt)
        {
            _timer -= dt;
            if (_timer <= 0f)
                UnityEngine.Object.Destroy(boss.gameObject);
        }
    }
}