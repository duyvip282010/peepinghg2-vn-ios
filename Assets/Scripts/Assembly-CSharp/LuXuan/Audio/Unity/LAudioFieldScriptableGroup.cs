using System;
using System.Collections.Generic;
using UnityEngine;

namespace LuXuan.Audio.Unity
{
	[CreateAssetMenu(fileName = "LAudioFieldGroup", menuName = "LuXuan/Audio/Core/LAudioFieldGroup")]
	public class LAudioFieldScriptableGroup : ScriptableObject
	{
		[Serializable]
		public class Field
		{
			[Tooltip("用來識別的 ID。")]
			public string Id = "";

			[Tooltip("音訊欄位。")]
			public LAudioField AudioField;

			public Field(string id, LAudioField audioField)
			{
				Id = id;
				AudioField = audioField;
			}

			public Field(Field field)
			{
				Id = field.Id;
				AudioField = field.AudioField;
			}

			public Field DeepCopy()
			{
				return new Field(this);
			}
		}

		[Tooltip("所有存放的音訊欄位。")]
		[SerializeField]
		private List<Field> _fields = new List<Field>();

		public int Count => _fields.Count;

		public List<Field> GetFieldList()
		{
			return new List<Field>(_fields);
		}

		public Field GetField(int index)
		{
			return _fields[index].DeepCopy();
		}

		public LAudioField FindAudioField(string ID)
		{
			return _fields.Find((Field field) => field.Id == ID)?.AudioField;
		}

		public Dictionary<string, LAudioField> ToDictionary()
		{
			Dictionary<string, LAudioField> dictionary = new Dictionary<string, LAudioField>();
			foreach (Field field in _fields)
			{
				dictionary.Add(field.Id, field.AudioField);
			}
			return dictionary;
		}
	}
}
