using Inscribe.Core;
using Inscribe.Player;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using Inscribe.Utility;
using Inscribe.ComboLogic;
namespace Inscribe.Enemies
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PolygonBoss : MonoBehaviour, IDamageable
    {
        public Slider HealthBar;
        public GameObject HealthBarObject;
        [Serializable]
        public class PhaseConfig
        {
            public string phaseName = "Phase";

            [Range(0f, 1f)] public float hpThreshold = 1f;

            [Header("Visual")]
            public int sideCount = 8;

            [Header("Movement")]
            public float moveSpeed = 1.2f;

            [Header("Shield")]
            public bool hasShield = true;
            [Range(0f, 360f)] public float shieldArc = 180f;
            public float shieldRotationSpeed = 60f;
            [Range(0f, 1f)] public float shieldDamageMultiplier = 0.1f;

            [Header("Ranged Burst")]
            public float rangedCooldown = 4f;
            public float rangedWindup = 0.9f;
            public int rangedProjectileCount = 5;
            public float rangedSpreadDegrees = 45f;
            public float rangedProjectileSpeed = 6f;
            public float rangedProjectileDamage = 10f;

            [Header("Dash Lunge")]
            public bool canDash = false;
            public float dashCooldown = 4f;
            public float dashWindup = 0.55f;
            public float dashSpeed = 14f;
            public float dashDuration = 0.3f;
            public float dashContactDamage = 20f;
        }

        [Header("Stats")]
        public float maxHealth = 1000f;

        [Header("Phases (listed in fight order; script sorts by threshold)")]
        public PhaseConfig[] phases;

        [Header("Transition")]
        public float fractureDuration = 0.9f;
        public float reformDuration = 0.9f;

        [Header("Contact Damage")]
        public float contactDamage = 12f;
        public float contactDamageInterval = 0.75f;

        [Header("References")]
        private Transform player => PlayerScript.Instance.transform;
        public Transform shieldVisual;
        public float shieldVisualAngleOffset = 0f;

        //public Transform sidesRoot;

        //public Animator animator;
        public GameObject projectilePrefab;
        public Transform firePoint;

        [Header("Feedback")]
        public SpriteRenderer bodyRenderer;
        public Color flashColor = Color.red;
        public float flashDuration = 0.08f;

        public enum State { Approach, RangedWindup, DashWindup, Dashing, Transitioning }

        Rigidbody2D rb;

        int currentPhaseIndex;
        PhaseConfig Current => phases[currentPhaseIndex];

        float currentHealth;
        float shieldAngle;

        Timer rangedTimer;
        Timer dashTimer;
        Timer stateTimer;
        Timer contactTimer;
        Timer flashTimer;

        float dashTimeRemaining;
        Vector2 dashDirection;

        Color baseColor;
        State state;

        bool invulnerable;
        bool transitioning;

        public float Health => currentHealth;
        public float HealthFraction => currentHealth / maxHealth;
        public int PhaseIndex => currentPhaseIndex;
        public State CurrentState => state;

        void Awake()
        {
            HealthBarObject.gameObject.SetActive(true);
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            if (bodyRenderer != null) baseColor = bodyRenderer.color;

            if (phases != null && phases.Length > 0)
                Array.Sort(phases, (a, b) => b.hpThreshold.CompareTo(a.hpThreshold));
        }
        void Start()
        {
            currentHealth = maxHealth;

            rangedTimer = new Timer(1.5f);
            dashTimer = new Timer(2);

            stateTimer = new Timer();
            contactTimer = new Timer();
            flashTimer = new Timer();

            shieldAngle = UnityEngine.Random.Range(0f, 360f);

            //ApplySideVisual(Current.sideCount);
            state = State.Approach;
        }
        void Update()
        {
            HealthBar.value = HealthFraction;
            if (transitioning) return;
            UpdateShield();
            UpdateFlash();
            rangedTimer.UpdateTimer();
            dashTimer.UpdateTimer();
            TickState();
        }
        void OnCollisionStay2D(Collision2D collision)
        {
            if (!collision.collider.CompareTag("Player")) return;

            contactTimer.UpdateTimer();
            if (!contactTimer.Done) return;
            contactTimer.StartTimer(contactDamageInterval);

            float dmg = state == State.Dashing && Current.canDash
                ? Current.dashContactDamage
                : contactDamage;

            PlayerScript.Instance.TakeDamage(dmg);
        }
        void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.collider.CompareTag("Player"))
                contactTimer.StartTimer(0);
        }
        void OnDrawGizmosSelected()
        {
            if (phases == null || phases.Length == 0) return;
            if (currentPhaseIndex < 0 || currentPhaseIndex >= phases.Length) return;

            float angle = Application.isPlaying ? shieldAngle : 0f;
            float arc = Current.shieldArc;
            float half = arc * 0.5f;
            Vector3 pos = transform.position;

            Gizmos.color = new Color(0.2f, 0.6f, 1f, 1f);
            Gizmos.DrawLine(pos, pos + Quaternion.Euler(0f, 0f, angle - half) * Vector3.right);
            Gizmos.DrawLine(pos, pos + Quaternion.Euler(0f, 0f, angle + half) * Vector3.right);

            int segments = 32;
            Vector3 prev = pos + Quaternion.Euler(0f, 0f, angle - half) * Vector3.right;
            for (int i = 1; i <= segments; i++)
            {
                float a = angle - half + arc * i / segments;
                Vector3 next = pos + Quaternion.Euler(0f, 0f, a) * Vector3.right;
                Gizmos.DrawLine(prev, next);
                prev = next;
            }
        }

        void UpdateShield()
        {
            if (Current.hasShield)
                shieldAngle = Mathf.Repeat(shieldAngle + Current.shieldRotationSpeed * Time.deltaTime, 360f);

            if (shieldVisual != null)
            {
                shieldVisual.gameObject.SetActive(Current.hasShield);
                shieldVisual.rotation = Quaternion.Euler(0f, 0f, shieldAngle + shieldVisualAngleOffset);
            }
        }
        void TickState()
        {
            switch (state)
            {
                case State.Approach: TickApproach(); break;
                case State.RangedWindup: TickRangedWindup(); break;
                case State.DashWindup: TickDashWindup(); break;
                case State.Dashing: TickDashing(); break;
            }
        }
        void TickApproach()
        {
            float dist = Vector2.Distance(transform.position, player.position);

            if (Current.canDash && dashTimer.Done && dist < 6f)
            {
                EnterDashWindup();
                return;
            }

            if (rangedTimer.Done)
            {
                EnterRangedWindup();
                return;
            }

            Vector2 dir = (Vector2)player.position - (Vector2)transform.position;
            if (dir.sqrMagnitude > 0.0001f)
                rb.linearVelocity = dir.normalized * Current.moveSpeed;
            else
                rb.linearVelocity = Vector2.zero;
        }
        void EnterRangedWindup()
        {
            state = State.RangedWindup;
            stateTimer.StartTimer(Current.rangedWindup);
            rb.linearVelocity = Vector2.zero;
            //if (animator != null) animator.SetTrigger("RangedWindup");
        }
        void TickRangedWindup()
        {
            rb.linearVelocity = Vector2.zero;
            stateTimer.UpdateTimer();
            if (stateTimer.Done)
            {
                FireRangedSpread();
                rangedTimer.StartTimer(Current.rangedCooldown);
                state = State.Approach;
            }
        }
        void FireRangedSpread()
        {
            if (projectilePrefab == null)
            {
                Debug.LogWarning("[PolygonBoss] No projectilePrefab assigned.");
                return;
            }

            Vector2 baseDir = ((Vector2)player.position - (Vector2)transform.position).normalized;
            float baseAngle = Mathf.Atan2(baseDir.y, baseDir.x) * Mathf.Rad2Deg;

            int n = Mathf.Max(1, Current.rangedProjectileCount);
            float spread = Current.rangedSpreadDegrees;

            Vector3 spawnPos = firePoint != null ? firePoint.position : transform.position;

            for (int i = 0; i < n; i++)
            {
                float t = n == 1 ? 0.5f : (float)i / (n - 1);
                float a = baseAngle - spread * 0.5f + spread * t;
                Vector2 dir = new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad));

                var go = Instantiate(projectilePrefab, spawnPos, Quaternion.identity);
                var proj = go.GetComponent<BossProjectile>();
                if (proj != null)
                    proj.Init(dir, Current.rangedProjectileSpeed, Current.rangedProjectileDamage);
            }
        }
        void EnterDashWindup()
        {
            state = State.DashWindup;
            stateTimer.StartTimer(Current.dashWindup);
            rb.linearVelocity = Vector2.zero;
            //f (animator != null) animator.SetTrigger("DashWindup");
        }
        void TickDashWindup()
        {
            rb.linearVelocity = Vector2.zero;

            Vector2 aim = ((Vector2)player.position - (Vector2)transform.position).normalized;
            dashDirection = aim;

            stateTimer.UpdateTimer();
            if (stateTimer.Done)
            {
                state = State.Dashing;
                dashTimeRemaining = Current.dashDuration;
                //if (animator != null) animator.SetTrigger("Dash");
            }
        }
        void TickDashing()
        {
            rb.linearVelocity = dashDirection * Current.dashSpeed;
            dashTimeRemaining -= Time.deltaTime;

            if (dashTimeRemaining <= 0f)
            {
                rb.linearVelocity = Vector2.zero;
                dashTimer.StartTimer(Current.dashCooldown);
                state = State.Approach;
            }
        }

        void ApplyDamage(float amount)
        {
            currentHealth -= amount;

            if (bodyRenderer != null)
            {
                flashTimer.StartTimer(flashDuration);
                bodyRenderer.color = Color.Lerp(baseColor, flashColor, 1f);
            }

            CheckPhaseTransition();
        }
        void UpdateFlash()
        {
            if (bodyRenderer == null || flashTimer.Done) return;
            flashTimer.UpdateTimer();
            if (flashTimer.Done) bodyRenderer.color = baseColor;
        }
        void CheckPhaseTransition()
        {
            if (currentHealth <= 0f)
            {
                Die();
                return;
            }

            int nextIndex = currentPhaseIndex + 1;
            if (nextIndex < phases.Length &&
                currentHealth <= phases[nextIndex].hpThreshold * maxHealth)
            {
                StartCoroutine(TransitionToPhase(nextIndex));
            }
        }
        IEnumerator TransitionToPhase(int newIndex)
        {
            transitioning = true;
            invulnerable = true;
            rb.linearVelocity = Vector2.zero;
            state = State.Transitioning;

            //if (animator != null) animator.SetTrigger("Fracture");

            // Brief pause � boss is frozen, player gets a breather
            yield return new WaitForSeconds(fractureDuration);

            // Swap phase parameters
            currentPhaseIndex = newIndex;
            //ApplySideVisual(Current.sideCount);

            if (Current.hasShield)
                shieldAngle = UnityEngine.Random.Range(0f, 360f);

            // If the new phase has no shield, visually hide it now
            if (shieldVisual != null)
                shieldVisual.gameObject.SetActive(Current.hasShield);

            //if (animator != null) animator.SetTrigger("Reform");

            yield return new WaitForSeconds(reformDuration);

            // Reset cooldowns so the new phase starts with its attacks available
            rangedTimer.StartTimer(0.6f);
            dashTimer.StartTimer(Current.canDash ? 1.2f : 0f);

            state = State.Approach;
            invulnerable = false;
            transitioning = false;
        }
        void Die()
        {
            // TODO: death VFX, loot, spawner notify, scene transition...


            HealthBarObject.gameObject.SetActive(false);

            var revealedCombo = RecipeJournal.TryGrantFirstBossCombo();
            if (revealedCombo.HasValue)
            Debug.Log($"[PolygonBoss] First boss kill revealed combo: {revealedCombo.Value}");

            MetaProgress.AwardForRun(PlayerStats.Instance.RoomCleared);

            Destroy(gameObject);
        }

        public void TakeDamage(float damage)
        {
            if (invulnerable || transitioning) return;
            ApplyDamage(damage);
        }
    }
}