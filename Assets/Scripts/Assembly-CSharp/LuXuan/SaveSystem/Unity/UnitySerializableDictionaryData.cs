using System;
using System.Collections.Generic;
using System.Linq;

namespace LuXuan.SaveSystem.Unity
{
	public class UnitySerializableDictionaryData<TData> where TData : class
	{
		[Serializable]
		public class SDictionary : UnitySerializableDictionary<string, TData>, ISavedData
		{
			public bool IsEmpty()
			{
				return Count == 0;
			}
		}

		public delegate void DataEventHandler(string ID, TData data);

		private SDictionary _datas = new SDictionary();

		public int Total => _datas.Count;

		public event DataEventHandler OnAddSaveData;

		public event DataEventHandler OnRemoveSaveData;

		public UnitySerializableDictionaryData()
		{
		}

		public UnitySerializableDictionaryData(ISavedData serializedData)
		{
			ApplySerializedData(serializedData);
		}

		public virtual void Add(string ID, TData data)
		{
			if (!_datas.ContainsKey(ID))
			{
				_datas.Add(ID, data);
				OnAddSaveData?.Invoke(ID, data);
			}
		}

		public virtual bool Remove(string ID)
		{
			if (_datas.Remove(ID, out var value))
			{
				OnRemoveSaveData?.Invoke(ID, value);
				return true;
			}
			return false;
		}

		public virtual void Set(string ID, TData data)
		{
			if (!_datas.ContainsKey(ID))
			{
				throw new KeyNotFoundException(ID);
			}
			_datas[ID] = data;
		}

		public virtual TData GetData(string ID)
		{
			_datas.TryGetValue(ID, out var value);
			return value;
		}

		public virtual KeyValuePair<string, TData> GetDataElement(int i)
		{
			return _datas.ElementAt(i);
		}

		public virtual bool Contain(string ID)
		{
			return _datas.ContainsKey(ID);
		}

		public virtual void Clear()
		{
			_datas.Clear();
		}

		public virtual ISavedData GetSerializedData()
		{
			return _datas;
		}

		public virtual void ApplySerializedData(ISavedData serializedData)
		{
			if (serializedData is SDictionary datas)
			{
				_datas = datas;
			}
		}
	}
}
