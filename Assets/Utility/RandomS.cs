using UnityEngine;

namespace Inscribe.Utility
{
    public static class RandomS
    {
        public static T Select<T>(params T[] numbers)
        {
            var a = Random.Range(0, 10000);
            var c = a % numbers.Length;
            return numbers[c];
        }
    }
}
