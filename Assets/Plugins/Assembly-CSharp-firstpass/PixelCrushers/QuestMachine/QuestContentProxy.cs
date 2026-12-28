using System;
using System.Collections.Generic;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[Serializable]
	public class QuestContentProxy
	{
		public string t;

		public string s;

		public const string HeadingTypeString = "Head";

		public const string BodyTypeString = "Body";

		public const string IconTypeString = "Icon";

		public const string ButtonTypeString = "Button";

		public QuestContentProxy()
		{
		}

		public QuestContentProxy(QuestContent content)
		{
			CopyFrom(content);
		}

		public void CopyFrom(QuestContent content)
		{
			if (content == null)
			{
				Debug.LogWarning("Quest Machine: QuestContentProxy.CopyFrom source is null.");
				return;
			}
			t = content.GetType().FullName;
			content.OnBeforeProxySerialization();
			if (content is HeadingTextQuestContent)
			{
				t = "Head";
				s = GetHeadingTextQuestContentProxyData(content as HeadingTextQuestContent);
			}
			else if (content is BodyTextQuestContent)
			{
				t = "Body";
				s = GetBodyTextQuestContentProxyData(content as BodyTextQuestContent);
			}
			else if (content is IconQuestContent)
			{
				t = "Icon";
				s = GetIconQuestContentProxyData(content as IconQuestContent);
			}
			else if (content is ButtonQuestContent)
			{
				t = "Button";
				s = GetButtonQuestContentProxyData(content as ButtonQuestContent);
			}
			else
			{
				s = JsonUtility.ToJson(content);
			}
		}

		public static QuestContentProxy[] NewArray(List<QuestContent> contentList)
		{
			if (contentList == null)
			{
				Debug.LogWarning("Quest Machine: QuestContentProxy.NewArray source is null.");
				return new QuestContentProxy[0];
			}
			QuestContentProxy[] array = new QuestContentProxy[contentList.Count];
			for (int i = 0; i < array.Length; i++)
			{
				array[i] = new QuestContentProxy(contentList[i]);
			}
			return array;
		}

		public static List<QuestContent> CreateList(QuestContentProxy[] contentListProxy)
		{
			List<QuestContent> list = new List<QuestContent>();
			if (contentListProxy == null)
			{
				Debug.LogWarning("Quest Machine: QuestContentProxy.CreateList source is null.");
				return list;
			}
			foreach (QuestContentProxy questContentProxy in contentListProxy)
			{
				if (questContentProxy == null || string.IsNullOrEmpty(questContentProxy.t) || string.IsNullOrEmpty(questContentProxy.s))
				{
					continue;
				}
				QuestContent questContent = null;
				if (string.Equals(questContentProxy.t, "Head"))
				{
					questContent = ScriptableObjectUtility.CreateScriptableObject(RuntimeTypeUtility.GetWrapperType(typeof(HeadingTextQuestContent))) as HeadingTextQuestContent;
					ApplyHeadingTextQuestContentProxyData(questContent as HeadingTextQuestContent, questContentProxy.s);
				}
				else if (string.Equals(questContentProxy.t, "Body"))
				{
					questContent = ScriptableObjectUtility.CreateScriptableObject(RuntimeTypeUtility.GetWrapperType(typeof(BodyTextQuestContent))) as BodyTextQuestContent;
					ApplyBodyTextQuestContentProxyData(questContent as BodyTextQuestContent, questContentProxy.s);
				}
				else if (string.Equals(questContentProxy.t, "Icon"))
				{
					questContent = ScriptableObjectUtility.CreateScriptableObject(RuntimeTypeUtility.GetWrapperType(typeof(IconQuestContent))) as IconQuestContent;
					ApplyIconQuestContentProxyData(questContent as IconQuestContent, questContentProxy.s);
				}
				else if (string.Equals(questContentProxy.t, "Button"))
				{
					questContent = ScriptableObjectUtility.CreateScriptableObject(RuntimeTypeUtility.GetWrapperType(typeof(ButtonQuestContent))) as ButtonQuestContent;
					ApplyButtonQuestContentProxyData(questContent as ButtonQuestContent, questContentProxy.s);
				}
				else
				{
					Type typeFromName = RuntimeTypeUtility.GetTypeFromName(questContentProxy.t);
					questContent = ScriptableObject.CreateInstance(RuntimeTypeUtility.GetWrapperType(typeFromName) ?? typeFromName) as QuestContent;
					if (questContent != null)
					{
						JsonUtility.FromJsonOverwrite(questContentProxy.s, questContent);
					}
				}
				if (questContent != null)
				{
					questContent.OnAfterProxyDeserialization();
					list.Add(questContent);
				}
			}
			return list;
		}

		public static QuestContentSet CreateContentSet(QuestContentProxy[] uiContentListProxy)
		{
			return new QuestContentSet
			{
				contentList = CreateList(uiContentListProxy)
			};
		}

		private static string GetHeadingTextQuestContentProxyData(HeadingTextQuestContent headingTextQuestContent)
		{
			return headingTextQuestContent.headingLevel + ";" + StringField.GetStringValue(headingTextQuestContent.originalText) + ";" + (headingTextQuestContent.useQuestTitle ? "1" : "0");
		}

		private static void ApplyHeadingTextQuestContentProxyData(HeadingTextQuestContent headingTextQuestContent, string s)
		{
			if (!(headingTextQuestContent == null) && s != null)
			{
				string[] array = s.Split(';');
				if (array.Length >= 2)
				{
					headingTextQuestContent.headingLevel = SafeConvert.ToInt(array[0]);
					headingTextQuestContent.originalText = new StringField(array[1]);
					headingTextQuestContent.useQuestTitle = array.Length == 3 && array[2] == "1";
				}
			}
		}

		private static string GetBodyTextQuestContentProxyData(BodyTextQuestContent bodyTextQuestContent)
		{
			return StringField.GetStringValue(bodyTextQuestContent.originalText);
		}

		private static void ApplyBodyTextQuestContentProxyData(BodyTextQuestContent bodyTextQuestContent, string s)
		{
			if (!(bodyTextQuestContent == null) && s != null)
			{
				bodyTextQuestContent.originalText = new StringField(s);
			}
		}

		private static string GetIconQuestContentProxyData(IconQuestContent iconQuestContent)
		{
			return iconQuestContent.count + ";" + ((iconQuestContent.image != null) ? iconQuestContent.image.name : string.Empty) + ";" + StringField.GetStringValue(iconQuestContent.originalText);
		}

		private static void ApplyIconQuestContentProxyData(IconQuestContent iconQuestContent, string s)
		{
			if (!(iconQuestContent == null) && s != null)
			{
				string[] array = s.Split(';');
				if (array.Length >= 3)
				{
					iconQuestContent.count = SafeConvert.ToInt(array[0]);
					iconQuestContent.image = (string.IsNullOrEmpty(array[1]) ? null : QuestMachine.GetImage(array[1]));
					iconQuestContent.color = Color.white;
					iconQuestContent.originalText = new StringField(array[2]);
				}
			}
		}

		private static string GetButtonQuestContentProxyData(ButtonQuestContent buttonQuestContent)
		{
			return buttonQuestContent.count + ";" + ((buttonQuestContent.image != null) ? buttonQuestContent.image.name : string.Empty) + ";" + StringField.GetStringValue(buttonQuestContent.originalText) + ";" + JsonUtility.ToJson(buttonQuestContent.m_actionsProxy);
		}

		private static void ApplyButtonQuestContentProxyData(ButtonQuestContent buttonQuestContent, string s)
		{
			if (!(buttonQuestContent == null) && s != null)
			{
				string[] array = s.Split(';');
				if (array.Length >= 4)
				{
					buttonQuestContent.count = SafeConvert.ToInt(array[0]);
					buttonQuestContent.image = (string.IsNullOrEmpty(array[1]) ? null : QuestMachine.GetImage(array[1]));
					buttonQuestContent.color = Color.white;
					buttonQuestContent.originalText = new StringField(array[2]);
					buttonQuestContent.m_actionsProxy = JsonUtility.FromJson<QuestActionProxyContainer>(array[3]);
				}
			}
		}
	}
}
