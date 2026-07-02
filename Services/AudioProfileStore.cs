using NewMagicDesk.JSON;
using NewMagicDesk.Models;

namespace NewMagicDesk.Services
{
    public static class AudioProfileStore
    {
        private const string FileName = "audio_profiles.json";

        public static Dictionary<string, AudioProfile> LoadAll() =>
            ConfigManager.Load<Dictionary<string, AudioProfile>>(FileName) ?? new();

        public static void SaveAll(Dictionary<string, AudioProfile> profiles) =>
            ConfigManager.Save(FileName, profiles);

        public static AudioProfile? Get(string name) =>
            LoadAll().TryGetValue(name.ToLowerInvariant(), out var profile) ? profile : null;

        public static void Save(AudioProfile profile)
        {
            var all = LoadAll();
            all[profile.Name.ToLowerInvariant()] = profile;
            SaveAll(all);
        }

        public static bool Delete(string name)
        {
            var all = LoadAll();
            var removed = all.Remove(name.ToLowerInvariant());
            if (removed) SaveAll(all);
            return removed;
        }
    }
}