using Inscribe.Enemies.Unmade.Shapes;
using Inscribe.Player;
using Inscribe.Utility;
using UnityEngine;

namespace Inscribe.Enemies.Unmade.Shapes
{
    [RequireComponent(typeof(LineRenderer))]
    public abstract class ArenaShape : MonoBehaviour
    {
        [SerializeField] protected LineRenderer _lineRenderer;
        [SerializeField] protected Collider2D _collider;
        [SerializeField] protected EdgeCollider2D edgeCollider;

        public GeometricShapeType Type { get; protected set; }
        public Vector2[] Vertices { get; protected set; }
        public Vector2 Center => transform.position;
        public float Radius { get; protected set; }
        public bool IsActive => _isActive;

        protected float _lifetime;
        protected bool _isActive;
        protected readonly Timer _lifeTimer = new Timer();

        [SerializeField] private float lineDamage = 10f;
        [SerializeField] private float lineDamageInterval = 0.75f;
        private readonly Timer lineDamageTimer = new Timer();

        public virtual void Initialize(GeometricShapeType type, Vector2 center, float radius, float rotDeg, float lifetime)
        {
            Type = type;
            Radius = radius;
            _lifetime = lifetime;
            transform.position = center;

            int sides = SidesFor(type);
            Vertices = BuildPolygon(sides, Vector2.zero, radius, rotDeg);
            _lineRenderer.startWidth = 0.2f;
            _lineRenderer.endWidth = 0.2f;
            SetupRenderer();
            SetupCollider();
        }

        public virtual void Draw(float progress01)
        {
            if (_lineRenderer == null || Vertices == null) return;

            if (progress01 <= 0.001f)
            {
                _lineRenderer.positionCount = 0;
                return;
            }

            int total = Vertices.Length;
            int drawCount = Mathf.Clamp(Mathf.CeilToInt(progress01 * (total + 1)), 2, total + 1);
            _lineRenderer.positionCount = drawCount;
            for (int i = 0; i < drawCount; i++)
            {
                _lineRenderer.SetPosition(i, Vertices[i % total]);
                UpdateEdgeCollider();
            }

        }

        public virtual void Activate()
        {
            if (_isActive) return;
            _isActive = true;
            _lifeTimer.StartTimer(_lifetime);

            var player = PlayerScript.Instance;
            ApplyEffect(player);
            ShapeEffectManager.Register(this);
        }

        public virtual void Deactivate()
        {
            if (!_isActive) return;
            _isActive = false;
            RemoveEffect(PlayerScript.Instance);
            ShapeEffectManager.Unregister(this);
        }

        public void ForceDeactivate()
        {
            Deactivate();
            if (gameObject != null) Destroy(gameObject);
        }

        protected virtual void Update()
        {
            if (!_isActive) return;
            _lifeTimer.UpdateTimer();
            lineDamageTimer.UpdateTimer();
            if (_lifeTimer.Done)
            {
                Deactivate();
                Destroy(gameObject);
            }
        }

        public virtual bool IsPlayerInside(Vector2 worldPos)
            => PointInPolygon(worldPos - (Vector2)transform.position, Vertices);

        public abstract void ApplyEffect(PlayerScript player);
        public abstract void RemoveEffect(PlayerScript player);

        // ---- helpers ----

        protected static int SidesFor(GeometricShapeType type) => type switch
        {
            GeometricShapeType.Triangle => 3,
            GeometricShapeType.Square   => 4,
            GeometricShapeType.Hexagon  => 6,
            _ => 3
        };

        public static Vector2[] BuildPolygon(int sides, Vector2 center, float radius, float rotDeg)
        {
            var verts = new Vector2[sides];
            float offset = rotDeg * Mathf.Deg2Rad;
            float step = Mathf.PI * 2f / sides;
            for (int i = 0; i < sides; i++)
            {
                float ang = offset + Mathf.PI * 0.5f + step * i;
                verts[i] = center + new Vector2(Mathf.Cos(ang), Mathf.Sin(ang)) * radius;
            }
            return verts;
        }

        protected static bool PointInPolygon(Vector2 p, Vector2[] poly)
        {
            if (poly == null || poly.Length < 3) return false;
            bool inside = false;
            int n = poly.Length;
            int j = n - 1;
            for (int i = 0; i < n; i++)
            {
                if (((poly[i].y > p.y) != (poly[j].y > p.y)) &&
                    (p.x < (poly[j].x - poly[i].x) * (p.y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x))
                    inside = !inside;
                j = i;
            }
            return inside;
        }

        protected virtual void SetupRenderer()
        {
            if (_lineRenderer == null) _lineRenderer = GetComponent<LineRenderer>();
            if (_lineRenderer == null) return;
            _lineRenderer.useWorldSpace = false;
            _lineRenderer.loop = false;
            _lineRenderer.positionCount = 0;
        }

        protected virtual void SetupCollider()
        {
            if (_collider == null) _collider = GetComponent<Collider2D>();
            if (_collider == null) return;
            _collider.isTrigger = true;

            if (_collider is PolygonCollider2D pc && Vertices != null)
                pc.SetPath(0, Vertices);
        }

        protected void SetOutlineColor(Color c)
        {
            if (_lineRenderer == null) return;
            _lineRenderer.startColor = c;
            _lineRenderer.endColor   = c;
        }

        private void UpdateEdgeCollider()
        {
            int pointCount = _lineRenderer.positionCount;
            Vector2[] points = new Vector2[pointCount];
            for (int i = 0; i < pointCount; i++)
            {
                points[i] = _lineRenderer.GetPosition(i);
            }
            edgeCollider.points = points;
        }


        protected virtual void OnTriggerStay2D(Collider2D collision)
        {
            if(collision.IsTouching(edgeCollider) && collision.CompareTag("Player"))
            {
                Debug.Log("fuckTheLine");
                if (!lineDamageTimer.Done) return;

                lineDamageTimer.StartTimer(lineDamageInterval);
  
                PlayerScript.Instance?.TakeDamage(lineDamage);
            }
        }
    }
}