using Inscribe.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace Inscribe.ComboLogic
{
    public static class RecipeJournal
    {
        private const string DiscoveredKey = "Inscribe_DiscoveredCombos";
        private const string FirstBossRewardKey = "Inscribe_FirstBossRewardGrandted";

        private static readonly HashSet<ComboType> discovered = new HashSet<ComboType>();

        static RecipeJournal()
        {
            Load();
        }

        public static bool IsDiscovered(ComboType type) => discovered.Contains(type);

        public static bool Discover(ComboType type)
        {
            bool newlyDiscovered = discovered.Add(type);
            if (newlyDiscovered) Save();
            return newlyDiscovered;
        }
        public static ComboType? TryGrantFirstBossCombo()
        {
            if (SaveService.GetInt(FirstBossRewardKey, 0) == 1) return null;

            var undiscovered = Enum.GetValues(typeof(ComboType))
                .Cast<ComboType>()
                .Where(t => !discovered.Contains(t))
                .ToList();

            if (undiscovered.Count == 0) return null;

            var reward = undiscovered[UnityEngine.Random.Range(0, undiscovered.Count)];
            Discover(reward);

            SaveService.SetInt(FirstBossRewardKey, 1);
            SaveService.Flush();

            return reward;
        }

        private static void Save()
        {
            SaveService.SetString(DiscoveredKey, string.Join(",", discovered));
            SaveService.Flush();
        }

        private static void Load()
        {
            discovered.Clear();

            string raw = SaveService.GetString(DiscoveredKey, "");
            if (string.IsNullOrEmpty(raw)) return;
            foreach (var token in raw.Split(','))
            {
                if (Enum.TryParse<ComboType>(token, out var type))
                    discovered.Add(type);
            }

            //only for debugging
            SaveService.DeleteAll();

        }

        /// <summary>Reloads persisted state when entering play mode with domain reload disabled.</summary>
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ReloadStatics()
        {
            Load();
        }
    }
}
