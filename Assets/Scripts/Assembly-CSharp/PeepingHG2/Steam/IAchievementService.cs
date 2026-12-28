namespace PeepingHG2.Steam
{
	public interface IAchievementService
	{
		bool IsAvailable { get; }

		bool Unlock(string apiName);

		bool IsUnlocked(string apiName);

		bool SetProgress(string statName, int value);

		bool ResetAll();
	}
}
