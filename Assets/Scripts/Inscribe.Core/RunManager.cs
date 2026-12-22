using System;
using UnityEngine;

namespace Inscribe.Core
{
    /// <summary>
    /// Owns the lifecycle of a single run: reset run-scoped state when the scene loads and
    /// award meta progress exactly once when the run ends.
    /// </summary>
    public static class RunManager
    {
        public static bool IsRunActive { get; private set; }
        public static int RoomsClearedThisRun { get; private set; }

        public static event Action OnRunStarted;
        public static event Action<int> OnRunEnded;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void StartRunOnSceneLoad()
        {
            StartRun();
        }

        public static void StartRun()
        {
            IsRunActive = true;
            RoomsClearedThisRun = 0;
            PauseController.ReleaseAll();

            var stats = UnityEngine.Object.FindFirstObjectByType<PlayerStats>();
            if (stats != null) stats.ResetRun();

            OnRunStarted?.Invoke();
        }

        public static void EndRun()
        {
            if (!IsRunActive) return;
            IsRunActive = false;

            var stats = UnityEngine.Object.FindFirstObjectByType<PlayerStats>();
            RoomsClearedThisRun = stats != null ? stats.RoomCleared : 0;

            int reward = MetaProgress.AwardForRun(RoomsClearedThisRun);
            OnRunEnded?.Invoke(reward);
        }
    }
}
