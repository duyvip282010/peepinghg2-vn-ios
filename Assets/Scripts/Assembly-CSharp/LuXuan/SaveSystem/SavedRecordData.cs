using System.Collections.Generic;

namespace LuXuan.SaveSystem
{
	public abstract class SavedRecordData : ISavedData
	{
		public int Version { get; set; }

		public Dictionary<string, string> Datas { get; } = new Dictionary<string, string>();

		public SavedRecordData()
		{
		}

		public bool IsEmpty()
		{
			return Datas.Count == 0;
		}

		public bool HasData(string key)
		{
			return Datas.ContainsKey(key);
		}

		public void SetData(string key, string serializedData)
		{
			if (Datas.ContainsKey(key))
			{
				Datas[key] = serializedData;
			}
			else
			{
				Datas.Add(key, serializedData);
			}
		}

		public string GetData(string key)
		{
			if (!Datas.ContainsKey(key))
			{
				return null;
			}
			return Datas[key];
		}

		public void DeleteData(string key)
		{
			if (Datas.ContainsKey(key))
			{
				Datas.Remove(key);
			}
		}

		public virtual void Clear()
		{
			Datas.Clear();
		}

		public override string ToString()
		{
			string text = $"Version: {Version}\n";
			text += "Datas:\n";
			foreach (KeyValuePair<string, string> data in Datas)
			{
				text += $"Key: {data.Key}, Value: {data.Value}\n";
			}
			return text;
		}
	}
}
