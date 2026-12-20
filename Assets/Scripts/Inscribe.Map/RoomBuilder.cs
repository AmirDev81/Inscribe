using UnityEngine;
using UnityEngine.Tilemaps;

namespace Inscribe.Map
{
    public class RoomBuilder : MonoBehaviour
    {
        [SerializeField] private int Size;
        [SerializeField] private int DoorGapSize;
        [SerializeField] private TileBase wallTile;

        [SerializeField] private Tilemap tilemap;
        private Vector3Int originalPosition;

        private void Awake()
        {
            tilemap = GetComponent<Tilemap>();
            originalPosition = Vector3Int.zero;
            Build();
        }
        public void Connect(Direction d)
        {
            for (int i = -DoorGapSize / 2; i <= DoorGapSize / 2; i++)
            {
                int x = ((int)d % 2 == 0) ? i : (int)d == 1 ? Size / 2 : -Size / 2;
                int y = ((int)d % 2 != 0) ? i : (int)d == 0 ? Size / 2 : -Size / 2;
                var pos = new Vector3Int(x, y) + originalPosition;
                if (tilemap.GetTile(pos) != null)
                {
                    tilemap.SetTile(pos, null);
                }
                else
                {
                    Debug.Log("wrong position");
                }
            }
        }
        private void Build()
        {
            for (int i = -Size / 2; i <= Size / 2; i++)
            {
                if (i == -Size / 2 || i == Size / 2)
                {
                    for (int j = -Size / 2; j <= Size / 2; j++)
                    {
                        var pos = originalPosition + new Vector3Int(i, j);
                        tilemap.SetTile(pos, wallTile);
                    }
                }
                else
                {
                    var pos = originalPosition + new Vector3Int(i, -Size / 2);
                    tilemap.SetTile(pos, wallTile);
                    pos = originalPosition + new Vector3Int(i, Size / 2);
                    tilemap.SetTile(pos, wallTile);
                }
            }
        }

    }
}