using UnityEngine;
using System;
using System.Collections.Generic;
using System.Linq;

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

        public static bool IsDiscovered (ComboType type) => discovered.Contains (type);

        public static bool Discover(ComboType type)
        {
            bool newlyDiscovered = discovered.Add(type);
            if (newlyDiscovered) Save();
            return newlyDiscovered;
        }
        public static ComboType? TryGrantFirstBossCombo()
        {
            if (PlayerPrefs.GetInt(FirstBossRewardKey, 0) == 1) return null;

            var undiscovered = Enum.GetValues(typeof(ComboType))
                .Cast<ComboType>()
                .Where(t => !discovered.Contains(t))
                .ToList();

            if (undiscovered.Count == 0) return null;

            var reward = undiscovered[UnityEngine.Random.Range(0, undiscovered.Count)];
            Discover(reward);

            PlayerPrefs.SetInt(FirstBossRewardKey, 1);
            PlayerPrefs.Save();

            return reward;
        }

        private static void Save()
        {
            PlayerPrefs.SetString(DiscoveredKey, string.Join(",", discovered));
            PlayerPrefs.Save();
        }

        private static void Load()
        {
            discovered.Clear();
            string raw = PlayerPrefs.GetString(DiscoveredKey, "");
            if (string.IsNullOrEmpty(raw)) return;
            foreach (var token in raw.Split(','))
            {
                if (Enum.TryParse<ComboType>(token, out var type))
                    discovered.Add(type);
            }
        }

    }
}
