namespace PeepingHG2.Camera
{
	public interface ICinemachineCameraControl
	{
		string Name { get; }

		bool IsLive { get; }

		bool TryForceBakeConfiner2D();
	}
}
