using UnityEngine;

namespace LuXuan.SaveSystem.Unity
{
	public abstract class SaverMono<T> : MonoBehaviour, ISaver where T : ISavedData
	{
		[Tooltip("儲存資料所用的關鍵字。")]
		[SerializeField]
		private string _key = "";

		public string Key => _key;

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
