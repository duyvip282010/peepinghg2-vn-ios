namespace PeepingHG2.CG
{
	public interface ICGSettings
	{
		string Id { get; }

		string[] GetAudioBanks();

		string GetCGControllerPath();
	}
}
