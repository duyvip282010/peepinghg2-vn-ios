// iOS stub: Steam removed (Stage C+D). No-op, locale falls through to EN/VN slot.
namespace PeepingHG2.Steam
{
    public static class SteamManager
    {
        public static bool Initialized => false;
        public static void Initialize() { }
        public static string GetCurrentGameLanguage() => null;
        public static string ToLocaleCode(string steamLanguage) => null;
    }
}
