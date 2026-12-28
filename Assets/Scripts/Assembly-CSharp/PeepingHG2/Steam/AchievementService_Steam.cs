using System.Collections.Generic;
using Cysharp.Threading.Tasks;
// iOS stub: Steam achievements removed; local no-op.
namespace PeepingHG2.Steam
{
    public class AchievementService_Steam : IAchievementService
    {
        public bool IsAvailable => false;
        public bool Unlock(string apiName) => false;
        public bool IsUnlocked(string apiName) => false;
        public bool SetProgress(string statName, int value) => false;
        public bool ResetAll() => false;
    }
}
