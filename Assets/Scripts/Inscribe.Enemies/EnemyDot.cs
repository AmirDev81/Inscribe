using Inscribe.Player;
using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.Enemies
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class EnemyDot : Enemy
    {
        [Header("Separation")]
        [SerializeField] float separationRadius = 0.6f;
        [SerializeField] float separationStrength = 6f;

        [Header("Motion Feel")]
        [SerializeField] float jitterAmplitude = 0.35f;
        [SerializeField] float jitterFrequency = 6f;

        [Header("Refs")]
        [SerializeField] Transform visual;

        Transform target => PlayerScript.Instance.transform;
        float perDotJitterSeed, jitterTimer;
        Vector2 jitterOffset;

        static readonly List<EnemyDot> AllDots = new List<EnemyDot>(64);
        public static IReadOnlyList<EnemyDot> ActiveDots => AllDots;


        void Awake()
        {
            SetInitialStats();
            perDotJitterSeed = Random.value * 1000f;
            spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        }

        void OnEnable() => AllDots.Add(this);
        void OnDisable() => AllDots.Remove(this);
        protected override void FixedUpdate()
        {
            Vector2 toPlayer = ((Vector2)target.position - rb.position).normalized;
            Vector2 separation = ComputeSeparation();

            jitterTimer += Time.fixedDeltaTime;
            float jx = (Mathf.PerlinNoise(perDotJitterSeed, jitterTimer * jitterFrequency) - 0.5f) * 2f;
            float jy = (Mathf.PerlinNoise(perDotJitterSeed + 37f, jitterTimer * jitterFrequency) - 0.5f) * 2f;
            jitterOffset = new Vector2(jx, jy) * jitterAmplitude;

            Vector2 desired = toPlayer * _moveSpeed + separation + jitterOffset;
            rb.linearVelocity = desired;
        }

        Vector2 ComputeSeparation()
        {
            Vector2 push = Vector2.zero;
            var list = AllDots;
            Vector2 self = rb.position;
            float r2 = separationRadius * separationRadius;

            for (int i = 0; i < list.Count; i++)
            {
                var other = list[i];
                if (other == this) continue;
                Vector2 delta = self - (Vector2)other.transform.position;
                float d2 = delta.sqrMagnitude;
                if (d2 > 0.0001f && d2 < r2)
                {
                    float d = Mathf.Sqrt(d2);
                    push += delta / d * (1f - d / separationRadius);
                }
            }
            return push * separationStrength;
        }
    }
}