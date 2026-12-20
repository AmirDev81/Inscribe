namespace Inscribe.Map
{
    public static class DirectionExtensions
    {
        public static Direction Opposite(this Direction d)
            => (Direction)(((int)d + 2) % 4);
    }
}
