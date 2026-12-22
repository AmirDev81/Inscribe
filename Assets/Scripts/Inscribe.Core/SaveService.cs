using UnityEngine;

namespace Inscribe.Core
{
    /// <summary>
    /// Single entry point for persisted data. Swap the PlayerPrefs implementation for a
    /// file/JSON store here later without touching any gameplay or meta-progress code.
    /// </summary>
    public static class SaveService
    {
        public static int GetInt(string key, int defaultValue = 0) => PlayerPrefs.GetInt(key, defaultValue);
        public static void SetInt(string key, int value) => PlayerPrefs.SetInt(key, value);

        public static float GetFloat(string key, float defaultValue = 0f) => PlayerPrefs.GetFloat(key, defaultValue);
        public static void SetFloat(string key, float value) => PlayerPrefs.SetFloat(key, value);

        public static string GetString(string key, string defaultValue = "") => PlayerPrefs.GetString(key, defaultValue);
        public static void SetString(string key, string value) => PlayerPrefs.SetString(key, value);

        public static bool HasKey(string key) => PlayerPrefs.HasKey(key);
        public static void DeleteKey(string key) => PlayerPrefs.DeleteKey(key);
        public static void DeleteAll() => PlayerPrefs.DeleteAll();

        public static void Flush() => PlayerPrefs.Save();
    }
}
