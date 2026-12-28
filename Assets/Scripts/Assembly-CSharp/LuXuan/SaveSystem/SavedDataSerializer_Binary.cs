using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;

namespace LuXuan.SaveSystem
{
	[Serializable]
	[AddTypeMenu("Binary", 0)]
	public class SavedDataSerializer_Binary : ISavedDataSerializer
	{
		public string Serialize(object data)
		{
			if (data == null || !data.GetType().IsSerializable)
			{
				return string.Empty;
			}
			using MemoryStream memoryStream = new MemoryStream();
			CreateBinaryFormatter().Serialize(memoryStream, data);
			return Convert.ToBase64String(memoryStream.ToArray());
		}

		public T Deserialize<T>(string s)
		{
			if (string.IsNullOrEmpty(s))
			{
				return default;
			}
			using MemoryStream serializationStream = new MemoryStream(Convert.FromBase64String(s));
			return (T)CreateBinaryFormatter().Deserialize(serializationStream);
		}

		protected virtual BinaryFormatter CreateBinaryFormatter()
		{
			BinaryFormatter binaryFormatter = new BinaryFormatter();
			SurrogateSelector surrogateSelector = new SurrogateSelector();
			AddSurrogateSelectors(surrogateSelector);
			binaryFormatter.SurrogateSelector = surrogateSelector;
			return binaryFormatter;
		}

		protected virtual void AddSurrogateSelectors(SurrogateSelector surrogateSelector)
		{
		}
	}
}
