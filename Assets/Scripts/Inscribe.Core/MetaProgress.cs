using UnityEngine;

namespace Inscribe.Core
{
    public static class MetaProgress
    {
        private const string EssenceKey = "Geomering_Essence";
        private const string UnlockStepKey = "Geomering_UnlockStep";

        private static readonly int[] unlockCosts = { 50, 75, 100, 125, 150, 175, 200, 225, 250 };
        private const int EssencePerRoom = 5;

        public static int Essence { get; private set; }
        public static int UnlockedStep { get; private set; }

        static MetaProgress()
        {
            Load();
        }

        public static bool IsUnlocked(int step) => step <= UnlockedStep;

        public static int NextUnlockCost()
        {
            int nextStep = UnlockedStep + 1;
            if (nextStep - 1 >= unlockCosts.Length) return -1;
            return unlockCosts[nextStep - 1];
        }

        public static bool TryUnlockNext()
        {
            int cost = NextUnlockCost();
            if (cost < 0 || Essence < cost) return false;

            Essence -= cost;
            UnlockedStep++;
            Save();
            return true;
        }

        public static void AddEssence(int amount)
        {
            Essence += amount;
            Save();
        }

        public static int AwardForRun(int roomsCleared)
        {
            int reward = roomsCleared * EssencePerRoom;
            AddEssence(reward);
            return reward;
        }

        private static void Save()
        {
            SaveService.SetInt(EssenceKey, Essence);
            SaveService.SetInt(UnlockStepKey, UnlockedStep);
            SaveService.Flush();
        }

        private static void Load()
        {
            Essence = SaveService.GetInt(EssenceKey, 0);
            UnlockedStep = SaveService.GetInt(UnlockStepKey, 0);
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ReloadStatics() => Load();
    }
}
