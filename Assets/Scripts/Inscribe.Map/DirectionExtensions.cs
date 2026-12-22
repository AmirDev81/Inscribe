using UnityEngine;

namespace Inscribe.Map
{
    public static class DirectionExtensions
    {
        public static Direction Opposite(this Direction d)
            => (Direction)(((int)d + 2) % 4);

        public static Vector2 ToVector(this Direction d) => d switch
        {
            Direction.Up => Vector2.up,
            Direction.Right => Vector2.right,
            Direction.Down => Vector2.down,
            Direction.Left => Vector2.left,
            _ => Vector2.zero,
        };
    }
}
