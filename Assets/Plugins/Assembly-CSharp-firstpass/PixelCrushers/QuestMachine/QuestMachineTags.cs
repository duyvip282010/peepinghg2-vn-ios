using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public static class QuestMachineTags
	{
		private enum CounterTagType
		{
			Current = 0,
			Min = 1,
			Max = 2,
			AsTime = 3
		}

		public const string TagPrefix = "{";

		public const string CounterValueTagPrefix = "{#";

		public const string CounterMinValueTagPrefix = "{<#";

		public const string CounterMaxValueTagPrefix = "{>#";

		public const string CounterTimeValueTagPrefix = "{:";

		public const string CounterTagQuestNameSeparator = ":";

		public const string QUESTID = "{QUESTID}";

		public const string QUEST = "{QUEST}";

		public const string QUESTGIVER = "{QUESTGIVER}";

		public const string QUESTGIVERID = "{QUESTGIVERID}";

		public const string QUESTER = "{QUESTER}";

		public const string QUESTERID = "{QUESTERID}";

		public const string GREETERID = "{GREETERID}";

		public const string GREETER = "{GREETER}";

		public const string DOMAIN = "{DOMAIN}";

		public const string ACTION = "{ACTION}";

		public const string TARGETDESCRIPTOR = "{TARGETDESCRIPTOR}";

		public const string TARGET = "{TARGET}";

		public const string TARGETS = "{TARGETS}";

		public const string COUNTERGOAL = "{COUNTERGOAL}";

		public const string REWARD = "{REWARD}";

		public static StringField QuestGiverIDStringField = new StringField("{QUESTGIVERID}");

		public static StringField QuesterIDStringField = new StringField("{QUESTERID}");

		private static TextTable m_fallbackTextTable = null;

		private static Quest currentQuest { get; set; }

		private static TextTable currentTextTable { get; set; }

		private static TagDictionary questTagDictionary { get; set; }

		private static TagDictionary nodeTagDictionary { get; set; }

		public static TextTable fallbackTextTable
		{
			get
			{
				return m_fallbackTextTable;
			}
			set
			{
				m_fallbackTextTable = value;
			}
		}

		private static bool ContainsAnyTag(StringField stringField)
		{
			return ContainsAnyTag(StringField.GetStringValue(stringField));
		}

		private static bool ContainsAnyTag(string s)
		{
			if (!string.IsNullOrEmpty(s))
			{
				return s.Contains("{");
			}
			return false;
		}

		private static bool IsDynamicTag(string s)
		{
			if (!string.IsNullOrEmpty(s))
			{
				if (!s.StartsWith("{#") && !s.StartsWith("{<#") && !s.StartsWith("{>#"))
				{
					return s.StartsWith("{:");
				}
				return true;
			}
			return false;
		}

		private static bool IsIDTag(string s)
		{
			if (!string.IsNullOrEmpty(s))
			{
				if (!s.Equals("{QUESTERID}") && !s.Equals("{QUESTER}") && !s.Equals("{QUESTGIVERID}") && !s.Equals("{QUESTGIVER}") && !s.Equals("{DOMAIN}") && !s.Equals("{ACTION}") && !s.Equals("{TARGETDESCRIPTOR}") && !s.Equals("{TARGET}") && !s.Equals("{TARGETS}") && !s.Equals("{COUNTERGOAL}"))
				{
					return s.Equals("{REWARD}");
				}
				return true;
			}
			return false;
		}

		public static StringField GetIDBySpecifier(QuestMessageParticipant specifier, StringField id)
		{
			return specifier switch
			{
				QuestMessageParticipant.Any => StringField.empty, 
				QuestMessageParticipant.Quester => QuesterIDStringField, 
				QuestMessageParticipant.QuestGiver => QuestGiverIDStringField, 
				_ => id, 
			};
		}

		public static void AddTagsToDictionary(TagDictionary staticTags, StringField stringField)
		{
			AddTagsToDictionary(staticTags, StringField.GetStringValue(stringField));
		}

		public static void AddTagsToDictionary(TagDictionary staticTags, string s)
		{
			if (!ContainsAnyTag(s) || staticTags == null)
			{
				return;
			}
			foreach (Match item in Regex.Matches(s, "\\{[^\\}]+\\}"))
			{
				string value = item.Value;
				if (!IsDynamicTag(value) && !staticTags.ContainsTag(value))
				{
					staticTags.SetTag(value, string.Empty);
				}
			}
		}

		public static void AddTagValuesToDictionary(TagDictionary tagDictionary, TextTable textTable)
		{
			if (tagDictionary == null)
			{
				return;
			}
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			foreach (KeyValuePair<string, string> item in tagDictionary.dict)
			{
				string key = item.Key;
				if (string.IsNullOrEmpty(key) || key.Length <= 2)
				{
					continue;
				}
				if (IsIDTag(key))
				{
					dictionary.Add(key, item.Value);
					continue;
				}
				string fieldName = key.Substring(1, key.Length - 2).Trim();
				if (textTable != null && textTable.HasField(fieldName))
				{
					dictionary.Add(key, PrepareFieldText(textTable.GetFieldText(fieldName)));
				}
				else if (QuestMachine.textTable != null && QuestMachine.textTable.HasField(fieldName))
				{
					dictionary.Add(key, PrepareFieldText(QuestMachine.textTable.GetFieldText(fieldName)));
				}
				else
				{
					dictionary.Add(key, item.Value);
				}
			}
			tagDictionary.dict = dictionary;
		}

		private static string PrepareFieldText(string s)
		{
			if (string.IsNullOrEmpty(s) || !s.Contains("|"))
			{
				return s;
			}
			string[] array = s.Split('|');
			return array[UnityEngine.Random.Range(0, array.Length)];
		}

		public static string ReplaceTags(StringField stringField, Quest quest)
		{
			return ReplaceTags(StringField.GetStringValue(stringField), quest);
		}

		public static string ReplaceTags(string s, Quest quest)
		{
			if (!ContainsAnyTag(s))
			{
				return s;
			}
			currentQuest = quest;
			currentTextTable = ((quest != null && quest.currentSpeaker != null) ? quest.currentSpeaker.textTable : fallbackTextTable);
			questTagDictionary = ((quest != null) ? quest.tagDictionary : null);
			nodeTagDictionary = GetActiveNodeTagDictionary(quest);
			return new Regex("\\{[^\\}]+\\}").Replace(s, ReplaceTag);
		}

		private static TagDictionary GetActiveNodeTagDictionary(Quest quest)
		{
			if (quest == null || quest.GetState() != QuestState.Active)
			{
				return null;
			}
			TagDictionary result = null;
			for (int i = 0; i < quest.nodeList.Count; i++)
			{
				QuestNode questNode = quest.nodeList[i];
				if (questNode != null && questNode.GetState() == QuestNodeState.Active)
				{
					result = questNode.tagDictionary;
				}
			}
			return result;
		}

		private static string ReplaceTag(Match m)
		{
			string text = m.ToString();
			if (text.Equals("{QUEST}"))
			{
				return StringField.GetStringValue(currentQuest.title);
			}
			if (text.Equals("{QUESTID}"))
			{
				return StringField.GetStringValue(currentQuest.id);
			}
			if (text.StartsWith("{#"))
			{
				return ReplaceCounterTag(text, CounterTagType.Current);
			}
			if (text.StartsWith("{<#"))
			{
				return ReplaceCounterTag(text, CounterTagType.Min);
			}
			if (text.StartsWith("{>#"))
			{
				return ReplaceCounterTag(text, CounterTagType.Max);
			}
			if (text.StartsWith("{:"))
			{
				return ReplaceCounterTag(text, CounterTagType.AsTime);
			}
			if (nodeTagDictionary != null && nodeTagDictionary.ContainsTag(text))
			{
				return nodeTagDictionary.dict[text];
			}
			if (questTagDictionary != null && questTagDictionary.ContainsTag(text))
			{
				return questTagDictionary.dict[text];
			}
			string text2 = text.Substring(1, text.Length - 2).Trim();
			if (currentTextTable != null && currentTextTable.HasField(text2))
			{
				return currentTextTable.GetFieldText(text2);
			}
			if (QuestMachine.textTable != null && QuestMachine.textTable.HasField(text2))
			{
				return QuestMachine.textTable.GetFieldText(text2);
			}
			return text2;
		}

		private static string ReplaceCounterTag(string s, CounterTagType tagType)
		{
			if (string.IsNullOrEmpty(s) || currentQuest == null)
			{
				return s;
			}
			string text = ((tagType == CounterTagType.Current || tagType == CounterTagType.AsTime) ? s.Substring(2, s.Length - 3).Trim() : s.Substring(3, s.Length - 4).Trim());
			QuestCounter counter = currentQuest.GetCounter(text);
			if (counter != null)
			{
				return GetCounterTagValue(counter, tagType);
			}
			int num = text.IndexOf(":");
			if (num > 0)
			{
				string id = text.Substring(0, num);
				text = text.Substring(num + 1);
				Quest questInstance = QuestMachine.GetQuestInstance(id);
				counter = ((questInstance != null) ? questInstance.GetCounter(text) : null);
				if (counter != null)
				{
					return GetCounterTagValue(counter, tagType);
				}
			}
			return s;
		}

		private static string GetCounterTagValue(QuestCounter counter, CounterTagType tagType)
		{
			if (counter == null)
			{
				return string.Empty;
			}
			return tagType switch
			{
				CounterTagType.Min => counter.minValue.ToString(), 
				CounterTagType.Max => counter.maxValue.ToString(), 
				CounterTagType.AsTime => SecondsToTimeString(counter.currentValue), 
				_ => counter.currentValue.ToString(), 
			};
		}

		public static string SecondsToTimeString(int seconds)
		{
			if (seconds < 60)
			{
				return seconds.ToString();
			}
			TimeSpan timeSpan = TimeSpan.FromSeconds(seconds);
			if (timeSpan.Days > 0)
			{
				return $"{timeSpan.Days}d, {timeSpan.Hours:D2}:{timeSpan.Minutes:D2}:{timeSpan.Seconds:D2}";
			}
			if (timeSpan.Hours > 0)
			{
				return string.Format("{0:D2}:{1:D2}:{2:D2}", new object[3] { timeSpan.Hours, timeSpan.Minutes, timeSpan.Seconds });
			}
			return string.Format("{0:D2}:{1:D2}", new object[2] { timeSpan.Minutes, timeSpan.Seconds });
		}

		public static void AddQuestTagsToTextTable(Quest quest, TextTable textTable)
		{
			if (!(quest == null) && !(textTable == null))
			{
				AddQuestTagsToTextTable(quest.offerContentList, textTable);
				AddQuestTagsToTextTable(quest.stateInfoList, textTable);
				AddQuestTagsToTextTable(quest.nodeList, textTable);
			}
		}

		public static void AddQuestTagsToTextTable(List<QuestNode> nodeList, TextTable textTable)
		{
			if (nodeList != null)
			{
				for (int i = 0; i < nodeList.Count; i++)
				{
					AddQuestTagsToTextTable(nodeList[i], textTable);
				}
			}
		}

		public static void AddQuestTagsToTextTable(QuestNode node, TextTable textTable)
		{
			if (node != null)
			{
				AddQuestTagsToTextTable(node.stateInfoList, textTable);
			}
		}

		public static void AddQuestTagsToTextTable(List<QuestStateInfo> stateInfoList, TextTable textTable)
		{
			if (stateInfoList != null)
			{
				for (int i = 0; i < stateInfoList.Count; i++)
				{
					AddQuestTagsToTextTable(stateInfoList[i], textTable);
				}
			}
		}

		public static void AddQuestTagsToTextTable(QuestStateInfo stateInfo, TextTable textTable)
		{
			if (stateInfo != null && stateInfo.categorizedContentList != null)
			{
				for (int i = 0; i < stateInfo.categorizedContentList.Count; i++)
				{
					AddQuestTagsToTextTable(stateInfo.categorizedContentList[i].contentList, textTable);
				}
			}
		}

		public static void AddQuestTagsToTextTable(QuestContentSet contentSet, TextTable textTable)
		{
			if (contentSet != null)
			{
				AddQuestTagsToTextTable(contentSet.contentList, textTable);
			}
		}

		public static void AddQuestTagsToTextTable(List<QuestContent> contentList, TextTable textTable)
		{
			if (contentList != null)
			{
				for (int i = 0; i < contentList.Count; i++)
				{
					AddQuestTagsToTextTable(contentList[i], textTable);
				}
			}
		}

		public static void AddQuestTagsToTextTable(QuestContent content, TextTable textTable)
		{
			if (!(content == null))
			{
				AddQuestTagsToTextTable(content.originalText, textTable);
			}
		}

		public static void AddQuestTagsToTextTable(StringField stringField, TextTable textTable)
		{
			if (!(stringField == null))
			{
				AddQuestTagsToTextTable(stringField.text, textTable);
			}
		}

		public static void AddQuestTagsToTextTable(string s, TextTable textTable)
		{
			if (textTable == null || !ContainsAnyTag(s))
			{
				return;
			}
			foreach (Match item in Regex.Matches(s, "\\{[^\\}]+\\}"))
			{
				string value = item.Value;
				if (!IsDynamicTag(value) && !IsIDTag(value) && value.Length >= 2)
				{
					string fieldName = value.Substring(1, value.Length - 2);
					if (!textTable.HasField(fieldName))
					{
						textTable.AddField(fieldName);
					}
				}
			}
		}
	}
}
