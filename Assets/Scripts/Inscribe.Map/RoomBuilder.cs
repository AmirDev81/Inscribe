
using System;
using UnityEngine;

namespace Inscribe.Map
{
    public class RoomBuilder : MonoBehaviour
    {
        [Header("Hexagon")]
        [SerializeField] private float radius = 12.12f;

        [Header("Wall Visuals")]
        [SerializeField] private Sprite wallSprite;
        [SerializeField] private float cornerCapSize = 0.9f;
        [SerializeField, ColorUsage(true, true)]
        private Color wallColor =
            new Color(85f / 255f, 221f / 255f, 235f / 255f, 1f);
        [SerializeField] private float wallThickness = 0.72f;
        [SerializeField] private int sortingOrder = 0;

        [Header("Wall Collision")]
        [SerializeField] private float collisionThickness = 0.72f;

        [Header("Doors")]
        [SerializeField] private float doorGapSize = 3f;

        private readonly Vector2[] vertices = new Vector2[6];
        private readonly bool[] connected = new bool[6];

        private readonly GameObject[] fullVisuals = new GameObject[6];
        private readonly GameObject[] fullColliders = new GameObject[6];

        private readonly GameObject[][] splitVisuals = new GameObject[6][];
        private readonly GameObject[][] splitColliders = new GameObject[6][];

        private Transform visualRoot;
        private Transform collisionRoot;

        private void Awake()
        {
            Build();
        }

        private void Build()
        {
            CalculateVertices();

            visualRoot = CreateRoot("WallVisuals");
            collisionRoot = CreateRoot("WallColliders");

            if (wallSprite == null)
                Debug.LogError("RoomBuilder requires a wall sprite.", this);

            for (int i = 0; i < 6; i++)
            {
                Vector2 start = vertices[i];
                Vector2 end = vertices[(i + 1) % 6];

                Vector2 edge = end - start;
                float edgeLength = edge.magnitude;
                Vector2 direction = edge.normalized;
                Vector2 middle = (start + end) * 0.5f;

                // Full wall segment.
                fullVisuals[i] = CreateVisualSegment(
                    $"Edge_{i}_Full",
                    start,
                    end);

                fullColliders[i] = CreateColliderSegment(
                    $"Edge_{i}_Full",
                    start,
                    end);

                // Two segments that will remain beside a doorway.
                float gap = Mathf.Clamp(
                    doorGapSize,
                    0f,
                    edgeLength * 0.9f);

                float halfSegmentLength = (edgeLength - gap) * 0.5f;

                Vector2 leftEnd =
                    middle - direction * (gap * 0.5f);

                Vector2 rightStart =
                    middle + direction * (gap * 0.5f);

                splitVisuals[i] = new GameObject[2];
                splitColliders[i] = new GameObject[2];

                splitVisuals[i][0] = CreateVisualSegment(
                    $"Edge_{i}_Left",
                    start,
                    leftEnd);

                splitVisuals[i][1] = CreateVisualSegment(
                    $"Edge_{i}_Right",
                    rightStart,
                    end);

                splitColliders[i][0] = CreateColliderSegment(
                    $"Edge_{i}_Left",
                    start,
                    leftEnd);

                splitColliders[i][1] = CreateColliderSegment(
                    $"Edge_{i}_Right",
                    rightStart,
                    end);

                // Start with a complete wall.
                splitVisuals[i][0].SetActive(false);
                splitVisuals[i][1].SetActive(false);

                splitColliders[i][0].SetActive(false);
                splitColliders[i][1].SetActive(false);
            }
        }

        private Transform CreateRoot(string rootName)
        {
            GameObject root = new GameObject(rootName);
            root.transform.SetParent(transform, false);
            return root.transform;
        }

        private GameObject CreateVisualSegment(string segmentName,Vector2 start,Vector2 end)
        {
            GameObject segment = CreateSegmentObject(segmentName,visualRoot,start,end);

            SpriteRenderer renderer =segment.AddComponent<SpriteRenderer>();

            renderer.sprite = wallSprite;
            renderer.color = wallColor;
            renderer.sortingOrder = sortingOrder;

            if (wallSprite != null)
            {
                Vector2 spriteSize = wallSprite.bounds.size;

                segment.transform.localScale = new Vector3(
                    (end - start).magnitude / spriteSize.x,
                    wallThickness / spriteSize.y,
                    1f);
            }

            return segment;
        }

        private GameObject CreateColliderSegment(string segmentName,Vector2 start,Vector2 end)
        {
            GameObject segment = CreateSegmentObject(segmentName,collisionRoot,start,end);

            segment.tag = "wall";

            BoxCollider2D box = segment.AddComponent<BoxCollider2D>();

            box.size = new Vector2(
                (end - start).magnitude,
                collisionThickness);

            return segment;
        }

        private GameObject CreateSegmentObject(string segmentName,Transform parent,Vector2 start,Vector2 end)
        {
            GameObject segment = new GameObject(segmentName);
            segment.transform.SetParent(parent, false);

            Vector2 direction = end - start;

            segment.transform.localPosition = (start + end) * 0.5f;
            segment.transform.localRotation = Quaternion.Euler(
                0f,
                0f,
                Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);

            return segment;
        }

        private void CalculateVertices()
        {
            vertices[0] = new Vector2(radius, 0f);
            vertices[1] = new Vector2(radius * 0.5f, radius * 0.8660254f);
            vertices[2] = new Vector2(-radius * 0.5f, radius * 0.8660254f);
            vertices[3] = new Vector2(-radius, 0f);
            vertices[4] = new Vector2(-radius * 0.5f, -radius * 0.8660254f);
            vertices[5] = new Vector2(radius * 0.5f, -radius * 0.8660254f);
        }

        private static void GetEdgeIndices(Direction direction,out int startIndex,out int endIndex)
        {
            switch (direction)
            {
                case Direction.North:
                    startIndex = 1;
                    endIndex = 2;
                    break;

                case Direction.NorthEast:
                    startIndex = 0;
                    endIndex = 1;
                    break;

                case Direction.SouthEast:
                    startIndex = 5;
                    endIndex = 0;
                    break;

                case Direction.South:
                    startIndex = 4;
                    endIndex = 5;
                    break;

                case Direction.SouthWest:
                    startIndex = 3;
                    endIndex = 4;
                    break;

                case Direction.NorthWest:
                    startIndex = 2;
                    endIndex = 3;
                    break;

                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(direction), direction, null);
            }
        }

        public void Connect(Direction direction)
        {
            GetEdgeIndices(direction, out int startIndex, out _);

            if (connected[(int)direction])
                return;

            connected[(int)direction] = true;

            // Remove the complete edge.
            fullVisuals[startIndex].SetActive(false);
            fullColliders[startIndex].SetActive(false);

            // Activate the two wall sections beside the doorway.
            for (int i = 0; i < 2; i++)
            {
                splitVisuals[startIndex][i].SetActive(true);
                splitColliders[startIndex][i].SetActive(true);
            }
        }
    }
}
