namespace LuXuan.Teleport
{
	public interface ITeleportPoint
	{
		string Id { get; }

		TeleportDetails Details { get; }
	}
}
