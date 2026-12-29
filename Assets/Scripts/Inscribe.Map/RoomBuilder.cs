
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Inscribe.Map
{
    public class RoomBuilder : MonoBehaviour
    {
        [Header("Hexagon")]
        [SerializeField] private float radius = 12.12f;

        [Header("Walls")]
        [SerializeField] private float wallThickness = 0.72f;
        [SerializeField] private float doorGapSize = 3f;
        [SerializeField] private TileBase wallTile;
        [SerializeField] private Tilemap tilemap;

        private const int CellRange = 14;

        private readonly Vector2[] vertices = new Vector2[6];

        private void Awake()
        {
            if (tilemap == null)
                tilemap = GetComponent<Tilemap>();

            Build();
        }

        private void Build()
        {
            CalculateVertices();
            tilemap.ClearAllTiles();

            for (int i = 0; i < 6; i++)
            {
                Vector2 start = vertices[i];
                Vector2 end = vertices[(i + 1) % 6];

                for (int x = -CellRange; x <= CellRange; x++)
                {
                    for (int y = -CellRange; y <= CellRange; y++)
                    {
                        Vector3Int cell = new Vector3Int(x, y, 0);
                        Vector3 center = tilemap.GetCellCenterLocal(cell);

                        if (IsNearEdge(center, start, end, out _))
                            tilemap.SetTile(cell, wallTile);
                    }
                }
            }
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
                    throw new System.ArgumentOutOfRangeException(
                        nameof(direction), direction, null);
            }
        }
        public void Connect(Direction direction)
        {
            GetEdgeIndices(direction, out int startIndex, out int endIndex);
            Vector2 start = vertices[startIndex];
            Vector2 end = vertices[endIndex];

            for (int x = -CellRange; x <= CellRange; x++)
            {
                for (int y = -CellRange; y <= CellRange; y++)
                {
                    Vector3Int cell = new Vector3Int(x, y, 0);
                    Vector3 center = tilemap.GetCellCenterLocal(cell);

                    if (!IsNearEdge(center, start, end, out float distanceAlongEdge))
                        continue;

                    if (Mathf.Abs(distanceAlongEdge) <= doorGapSize * 0.5f)
                        tilemap.SetTile(cell, null);
                }
            }
        }

        private bool IsNearEdge(
            Vector3 point,
            Vector2 start,
            Vector2 end,
            out float distanceAlongEdge)
        {
            Vector2 edge = end - start;
            float length = edge.magnitude;
            Vector2 direction = edge / length;

            Vector2 relative = new Vector2(point.x, point.y) - start;
            float projection = Vector2.Dot(relative, direction);

            distanceAlongEdge = projection - length * 0.5f;

            float clampedProjection = Mathf.Clamp(projection, 0f, length);
            Vector2 closestPoint = start + direction * clampedProjection;

            float distance = Vector2.Distance(
                new Vector2(point.x, point.y),
                closestPoint);

            return distance <= wallThickness;
        }
    }
}
