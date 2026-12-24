using Inscribe.Player;
using Inscribe.Utility;
using UnityEngine;


namespace Inscribe.Enemies.Unmade.Shapes
{
    public class ArenaShapeSquare : ArenaShape
    {
        [SerializeField] private float _minDisplacement = 2f;
        private const float DISPLACEMENTINTERVAL = 1.4f;
        private Timer _displacementIntervalTimer = new Timer(DISPLACEMENTINTERVAL);



        public override void ApplyEffect(PlayerScript player)
        {
            if (player == null) return;

            Vector2 current = player.transform.position;
            Vector2 target = PickRandomInsideAwayFrom(current);
            player.DisplaceTo(target);
        }

        public override void RemoveEffect(PlayerScript player) { }


        protected override void Update()
        {
            if (!_isActive) return;
            _lifeTimer.UpdateTimer();
            _displacementIntervalTimer.UpdateTimer();
            if (_displacementIntervalTimer.Done)
            {
                ApplyEffect(PlayerScript.Instance);
                _displacementIntervalTimer.StartTimer(DISPLACEMENTINTERVAL);
            }



            if (_lifeTimer.Done)
            {
                Deactivate();
                Destroy(gameObject);
            }
        }


        private Vector2 PickRandomInsideAwayFrom(Vector2 avoid)
        {
            Vector2 center = Center;
            float sampleRadius = Radius * 0.95f;

            for (int attempt = 0; attempt < 24; attempt++)
            {
                Vector2 candidate = center + Random.insideUnitCircle * sampleRadius;
                if (Vector2.Distance(candidate, avoid) < _minDisplacement) continue;
                if (!IsPlayerInside(candidate)) continue;
                return candidate;
            }

            Vector2 opposite = 2f * center - avoid;
            return IsPlayerInside(opposite) ? opposite : center;
        }
    }
}