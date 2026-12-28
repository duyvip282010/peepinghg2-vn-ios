using System;
using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.SaveSystem.Unity
{
	[Serializable]
	public class UnitySerializableDictionary<TKey, TValue> : Dictionary<TKey, TValue>, ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<TKey> _keys = new List<TKey>();

		[SerializeField]
		private List<TValue> _values = new List<TValue>();

		public void OnBeforeSerialize()
		{
			_keys.Clear();
			_values.Clear();
			using Enumerator enumerator = GetEnumerator();
			while (enumerator.MoveNext())
			{
				KeyValuePair<TKey, TValue> current = enumerator.Current;
				_keys.Add(current.Key);
				_values.Add(current.Value);
			}
		}

		public void OnAfterDeserialize()
		{
			Clear();
			if (_keys.Count != _values.Count)
			{
				throw new Exception(string.Format("there are {0} keys and {1} values after deserialization. Make sure that both key and value types are serializable."));
			}
			for (int i = 0; i < _keys.Count; i++)
			{
				Add(_keys[i], _values[i]);
			}
		}
	}
}
