namespace PeepingHG2.Manager
{
	public interface IPPInstallableView
	{
		string ID { get; }

		void SetInstalled(bool isInstalled, bool playAnimation);

		void InstallByDialogue();
	}
}
