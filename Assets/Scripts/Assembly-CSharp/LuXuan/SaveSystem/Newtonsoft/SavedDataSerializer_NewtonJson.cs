using System;
using Newtonsoft.Json;

namespace LuXuan.SaveSystem.Newtonsoft
{
	[Serializable]
	[AddTypeMenu("Json/Newton Json", 0)]
	public class SavedDataSerializer_NewtonJson : ISavedDataSerializer
	{
		public bool PrettyPrint;

		private readonly JsonSerializerSettings _jsonSerializerSettings = new JsonSerializerSettings
		{
			TypeNameHandling = TypeNameHandling.None
		};

		public SavedDataSerializer_NewtonJson()
		{
		}

		public SavedDataSerializer_NewtonJson(bool prettyPrint)
		{
			PrettyPrint = prettyPrint;
		}

		public string Serialize(object data)
		{
			return JsonConvert.SerializeObject(data, PrettyPrint ? Formatting.Indented : Formatting.None, _jsonSerializerSettings);
		}

		public T Deserialize<T>(string s)
		{
			return JsonConvert.DeserializeObject<T>(s, _jsonSerializerSettings);
		}
	}
}
