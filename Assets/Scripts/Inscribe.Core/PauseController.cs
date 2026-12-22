using System.Collections.Generic;
using UnityEngine;

namespace Inscribe.Core
{
    /// <summary>
    /// Identifies who asked for the game to pause. Multiple systems can pause at once
    /// (ring menu + journal, for example); the game stays paused until every source releases.
    /// </summary>
    public enum PauseSource
    {
        Ring,
        Journal,
        Shop,
        Cutscene,
    }

    /// <summary>
    /// The only place in the project that writes Time.timeScale for pausing.
    /// </summary>
    public static class PauseController
    {
        private static readonly HashSet<PauseSource> sources = new();

        public static bool IsPaused => sources.Count > 0;

        public static void SetPaused(PauseSource source, bool paused)
        {
            bool changed = paused ? sources.Add(source) : sources.Remove(source);
            if (changed) Apply();
        }

        public static void ReleaseAll()
        {
            sources.Clear();
            Apply();
        }

        private static void Apply()
        {
            Time.timeScale = IsPaused ? 0f : 1f;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            sources.Clear();
            Time.timeScale = 1f;
        }
    }
}
