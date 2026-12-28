using System.Collections.Generic;
using System.Linq;
using Common.Utilities;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LuXuan.Extensions;
using PeepingHG2.Keyword;
using PeepingHG2.Manager;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2
{
	public static class PPExtension
	{
		public static List<string> ToTrimmedList(this string raw, char separator = ',')
		{
			if (string.IsNullOrEmpty(raw))
			{
				return new List<string>();
			}
			return (from s in raw.Split(separator)
				select s.Trim()).ToList();
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> DOMoveXY(this Transform target, Vector2 endValue, float duration, bool snapping = false)
		{
			return target.DOMove(new Vector3(endValue.x, endValue.y, target.position.z), duration, snapping);
		}

		public static TweenerCore<Vector3, Vector3, VectorOptions> DOMoveLocalXY(this Transform target, Vector2 endValue, float duration, bool snapping = false)
		{
			Vector3 endValue2 = new Vector3(endValue.x, endValue.y, target.localPosition.z);
			return target.DOLocalMove(endValue2, duration, snapping);
		}

		private static LocalizedString CreateLocalizedString(string tableReference, string key, Dictionary<string, string> parameters = null)
		{
			LocalizedString localizedString = new LocalizedString();
			localizedString.TableReference = tableReference;
			localizedString.TableEntryReference = key;
			if (parameters != null)
			{
				localizedString.Arguments = new object[1] { parameters };
			}
			return localizedString;
		}

		public static string GetLocalizedText(string tableReference, string key, string defaultValue = "", Dictionary<string, string> parameters = null)
		{
			LocalizedString localizedString = CreateLocalizedString(tableReference, key, parameters);
			string text = Singleton<PPCoreApplication>.Instance.DialogueTextFormatter.FormatLocalizedString(localizedString);
			if (IsMissingLocalizedText(text))
			{
				return defaultValue;
			}
			return text;
		}

		public static LocalizedString GetTableEntryFromKeyword(string keyword)
		{
			return new LocalizedString
			{
				TableReference = "Keyword",
				TableEntryReference = keyword
			};
		}

		public static string GetUILocalizedText(string key, string defaultValue = "", Dictionary<string, string> parameters = null)
		{
			return GetLocalizedText("UI", key, defaultValue, parameters);
		}

		public static string GetMessengerLocalizedText(string key, string defaultValue = "", Dictionary<string, string> parameters = null)
		{
			return GetLocalizedText("Messenger", key, defaultValue, parameters);
		}

		public static string GetKeywordLocalizedText(string key, string defaultValue = "", Dictionary<string, string> parameters = null)
		{
			return GetLocalizedText("Keyword", key, defaultValue, parameters);
		}

		public static string GetKeywordHighlightText(string key, Dictionary<string, string> parameters = null)
		{
			string keywordLocalizedText = GetKeywordLocalizedText(key, string.Empty, parameters);
			if (string.IsNullOrEmpty(keywordLocalizedText))
			{
				return string.Empty;
			}
			return keywordLocalizedText.ExtractSegmentFromStyleTag("iKey");
		}

		public static string GetKeywordPasswordMask(string key)
		{
			string text = KeywordCollectUtil.StripRichTextTags(GetKeywordHighlightText(key));
			if (!string.IsNullOrEmpty(text))
			{
				return new string('*', text.Length);
			}
			return string.Empty;
		}

		public static string GetQuestTipLocalizedText(string key, string defaultValue = "", Dictionary<string, string> parameters = null)
		{
			return GetLocalizedText("QuestTip", key, defaultValue, parameters);
		}

		public static string GetItemLocalizedText(string key, string defaultValue = "", Dictionary<string, string> parameters = null)
		{
			return GetLocalizedText("Item", key, defaultValue, parameters);
		}

		public static bool IsMissingLocalizedText(string value)
		{
			if (!string.IsNullOrEmpty(value))
			{
				return value.Contains("No translation");
			}
			return true;
		}

		public static LocalizedString GetItemLocalizedString(string key, Dictionary<string, string> parameters = null)
		{
			return CreateLocalizedString("Item", key, parameters);
		}

		public static LocalizedString GetItemUnknownLocalizedString(Dictionary<string, string> parameters = null)
		{
			return CreateLocalizedString("Item", "item_unknown", parameters);
		}

		public static LocalizedString GetUILocalizedString(string key, Dictionary<string, string> parameters = null)
		{
			return CreateLocalizedString("UI", key, parameters);
		}

		public static string GetSkillLocalizedText(string key, string defaultValue = "", Dictionary<string, string> parameters = null)
		{
			return GetLocalizedText("Skill", key, defaultValue, parameters);
		}

		public static LocalizedString GetSkillLocalizedString(string key, Dictionary<string, string> parameters = null)
		{
			return CreateLocalizedString("Skill", key, parameters);
		}
	}
}
