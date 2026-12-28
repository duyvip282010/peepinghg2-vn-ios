using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class TagDictionary : ISerializationCallbackReceiver
	{
		[SerializeField]
		private List<string> m_keys = new List<string>();

		[SerializeField]
		private List<string> m_values = new List<string>();

		[NonSerialized]
		private Dictionary<string, string> m_dict = new Dictionary<string, string>();

		private List<string> keys => m_keys;

		private List<string> values => m_values;

		[XmlIgnore]
		public Dictionary<string, string> dict
		{
			get
			{
				return m_dict;
			}
			set
			{
				m_dict = value;
			}
		}

		public TagDictionary()
		{
		}

		public TagDictionary(TagDictionary source)
		{
			foreach (KeyValuePair<string, string> item in source.dict)
			{
				dict.Add(item.Key, item.Value);
			}
		}

		public bool ContainsTag(string tag)
		{
			return dict.ContainsKey(tag);
		}

		public string GetTagValue(string tag, string defaultValue)
		{
			if (!dict.ContainsKey(tag))
			{
				return defaultValue;
			}
			return dict[tag];
		}

		public void SetTag(string tag, string value)
		{
			if (dict.ContainsKey(tag))
			{
				dict[tag] = value;
			}
			else
			{
				dict.Add(tag, value);
			}
		}

		public void CopyInto(TagDictionary other)
		{
			foreach (KeyValuePair<string, string> item in dict)
			{
				other.dict[item.Key] = item.Value;
			}
		}

		public void SetTag(string tag, StringField value)
		{
			SetTag(tag, StringField.GetStringValue(value));
		}

		public void OnBeforeSerialize()
		{
			keys.Clear();
			values.Clear();
			foreach (KeyValuePair<string, string> item in dict)
			{
				keys.Add(item.Key);
				values.Add(item.Value);
			}
		}

		public void OnAfterDeserialize()
		{
			dict.Clear();
			for (int i = 0; i < Mathf.Min(keys.Count, values.Count); i++)
			{
				dict.Add(keys[i], values[i]);
			}
		}
	}
}
