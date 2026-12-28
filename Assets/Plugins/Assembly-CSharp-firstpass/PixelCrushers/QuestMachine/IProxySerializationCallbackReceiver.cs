namespace PixelCrushers.QuestMachine
{
	public interface IProxySerializationCallbackReceiver
	{
		void OnBeforeProxySerialization();

		void OnAfterProxyDeserialization();
	}
}
