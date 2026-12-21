
namespace Inscribe.Core
{
    public interface IEnemyCounter
    {
        int AliveEnemies { get; }
    }
    public static class EnemyCounter
    {
        public static IEnemyCounter Current;
    }
}
