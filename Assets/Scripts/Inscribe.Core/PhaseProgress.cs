using UnityEngine;

namespace Inscribe.Core
{
    public static class PhaseProgress
    {
        public const int MaxPhase = 10;
        private const string PhaseKey = "Inscribe_CurrentPhase";

        public static int CurrentPhase { get; private set; }

        static PhaseProgress()
        {
            CurrentPhase = Mathf.Clamp(SaveService.GetInt(PhaseKey, 1), 1, MaxPhase);
        }

        public static bool HasReached(int phase) => phase <= CurrentPhase;

        /// <summary>Call when a phase's boss is defeated. Only advances if that boss belongs to the current phase.</summary>
        public static bool CompletePhase(int phase)
        {
            if (phase != CurrentPhase || CurrentPhase >= MaxPhase) return false;
            CurrentPhase++;
            Save();
            return true;
        }

        /// <summary>For testing only.</summary>
        public static void DebugSetPhase(int phase)
        {
            CurrentPhase = Mathf.Clamp(phase, 1, MaxPhase);
            Save();
        }

        private static void Save()
        {
            SaveService.SetInt(PhaseKey, CurrentPhase);
            SaveService.Flush();
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ReloadStatics()
        {
            CurrentPhase = Mathf.Clamp(SaveService.GetInt(PhaseKey, 1), 1, MaxPhase);
        }
    }
}
