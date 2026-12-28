namespace LuXuan.SaveSystem
{
	public abstract class Saver<T> : ISaver where T : ISavedData
	{
		public abstract string Key { get; }

		public string RecordData(ISavedDataSerializer serializer)
		{
			return serializer.Serialize(RecordData());
		}

		public abstract T RecordData();

		public void ApplyData(string serializedData, ISavedDataSerializer serializer)
		{
			if (!string.IsNullOrEmpty(serializedData))
			{
				ApplyData(serializer.Deserialize<T>(serializedData));
			}
		}

		public abstract void ApplyData(T data);
	}
}
