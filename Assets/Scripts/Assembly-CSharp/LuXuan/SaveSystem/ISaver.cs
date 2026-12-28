namespace LuXuan.SaveSystem
{
	public interface ISaver
	{
		string Key { get; }

		string RecordData(ISavedDataSerializer serializer);

		void ApplyData(string serializedData, ISavedDataSerializer serializer);
	}
}
