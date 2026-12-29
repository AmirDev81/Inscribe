using UnityEngine;

namespace Inscribe.Map
{
    public static class DirectionExtensions
    {
        public static Direction Opposite(this Direction direction)
        {
            return (Direction)(((int)direction + 3) % 6);
        }

        public static Vector2 ToVector(this Direction direction)
        {
            const float diagonalX = 0.8660254f;

            return direction switch
            {
                Direction.North => new Vector2(0f, 1f),
                Direction.NorthEast => new Vector2(diagonalX, 0.5f),
                Direction.SouthEast => new Vector2(diagonalX, -0.5f),
                Direction.South => new Vector2(0f, -1f),
                Direction.SouthWest => new Vector2(-diagonalX, -0.5f),
                Direction.NorthWest => new Vector2(-diagonalX, 0.5f),
                _ => Vector2.zero
            };
        }
    }
}