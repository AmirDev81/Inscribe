using UnityEngine;

namespace Inscribe.Core
{
    public class Singleton<T> : MonoBehaviour where T : MonoBehaviour
    {
        private static T _instance;

        /// <summary>
        /// Returns the scene instance of T. Never creates one: if it is missing, that is a
        /// setup error and is logged instead of being hidden by a half-configured object.
        /// </summary>
        public static T Instance
        {
            get
            {
                if (_instance == null)
                {
                    _instance = FindFirstObjectByType<T>();
                    if (_instance == null)
                        Debug.LogError($"[Singleton] No instance of {typeof(T).Name} found in the scene.");
                }
                return _instance;
            }
        }
    }
}
