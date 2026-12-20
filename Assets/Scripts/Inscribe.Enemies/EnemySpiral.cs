using log4net.Util;
using UnityEngine;

namespace Inscribe.Enemies
{
    public class EnemySpiral : Enemy
    {
        [Header("Orbit")]
        public float startRadius = 6f;
        public float minRadius = 1f;
        public float radiusShrinkPerSecond = 0.5f;

        [Header("Speed")]
        public float baseAngularSpeed = 60f;
        public float maxAngularSpeed = 180f;
        public float selfRotationSpeed = 1;

        private float currentRadius;
        private float angle;
        private int direction;

        private void Awake()
        {
            SetInitialStats();
            spriteRenderer = GetComponent<SpriteRenderer>();

            currentRadius = startRadius;
            direction = Random.value < 0.5f ? 1 : -1;

            Vector2 toSelf = (Vector2)transform.position - (Vector2)playerPosition;
            angle = Mathf.Atan2(toSelf.y, toSelf.x) * Mathf.Rad2Deg;
        }

        private new void FixedUpdate()
        {
            selfRotationSpeed += Time.fixedDeltaTime / 1.4f;
            transform.Rotate(new Vector3(0, 0, selfRotationSpeed));
            currentRadius = Mathf.Max(minRadius, currentRadius - radiusShrinkPerSecond * Time.fixedDeltaTime);

            float tightness = 1f - Mathf.InverseLerp(minRadius, startRadius, currentRadius);
            float angularSpeed = Mathf.Lerp(baseAngularSpeed, maxAngularSpeed, tightness);

            angle += direction * angularSpeed * Time.fixedDeltaTime;

            Vector2 offset = new Vector2(Mathf.Cos(angle * Mathf.Deg2Rad), Mathf.Sin(angle * Mathf.Deg2Rad)) * currentRadius;
            Vector2 targetPosition = (Vector2)playerPosition + offset;

            rb.MovePosition(targetPosition);
        }
    }
}