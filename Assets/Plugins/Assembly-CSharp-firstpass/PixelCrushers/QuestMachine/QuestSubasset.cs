using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public abstract class QuestSubasset : ScriptableObject, IProxySerializationCallbackReceiver
	{
		public Quest quest { get; protected set; }

		public QuestNode questNode { get; protected set; }

		protected TagDictionary tagDictionary
		{
			get
			{
				if (!(quest != null))
				{
					return null;
				}
				return quest.tagDictionary;
			}
		}

		public virtual string GetEditorName()
		{
			return GetType().Name;
		}

		public virtual void SetRuntimeReferences(Quest quest, QuestNode questNode)
		{
			this.quest = quest;
			this.questNode = questNode;
			AddTagsToDictionary();
		}

		public virtual void AddTagsToDictionary()
		{
		}

		protected virtual void AddTagsToDictionary(StringField stringField)
		{
			AddTagsToDictionary(StringField.GetStringValue(stringField));
		}

		protected virtual void AddTagsToDictionary(string s)
		{
			QuestMachineTags.AddTagsToDictionary(tagDictionary, s);
		}

		public virtual Sprite[] GetImages()
		{
			return null;
		}

		public virtual AudioClip[] GetAudioClips()
		{
			return null;
		}

		public virtual void OnBeforeProxySerialization()
		{
		}

		public virtual void OnAfterProxyDeserialization()
		{
		}

		public virtual void CloneSubassetsInto(QuestSubasset copy)
		{
		}

		public virtual void DestroySubassets()
		{
		}

		public static List<T> CloneList<T>(List<T> original, Quest quest = null) where T : QuestSubasset
		{
			if (original == null)
			{
				return null;
			}
			List<T> list = ScriptableObjectUtility.CloneList(original, quest);
			for (int i = 0; i < original.Count; i++)
			{
				if (original[i] != null)
				{
					original[i].CloneSubassetsInto(list[i]);
				}
			}
			return list;
		}

		public static void DestroyList<T>(List<T> list) where T : QuestSubasset
		{
			if (list == null)
			{
				return;
			}
			for (int i = 0; i < list.Count; i++)
			{
				T val = list[i];
				if (!(val == null))
				{
					val.DestroySubassets();
					Object.Destroy(val);
				}
			}
		}
	}
}
