using System.Collections.Generic;
using System.Text.RegularExpressions;

namespace LuXuan.Extensions
{
	public static class StringExtensions
	{
		public static string ExtractStringFromBoldTag(this string s)
		{
			return s.ExtractStringFromRegex("<b[^>]*>(.*?)<\\/b>");
		}

		public static List<string> ExtractStringListFromBoldTags(this string s)
		{
			return s.ExtractStringListFromRegex("<b[^>]*>(.*?)<\\/b>");
		}

		public static string ExtractStringFromItalicTag(this string s)
		{
			return s.ExtractStringFromRegex("<i[^>]*>(.*?)<\\/i>");
		}

		public static List<string> ExtractStringListFromItalicTags(this string s)
		{
			return s.ExtractStringListFromRegex("<i[^>]*>(.*?)<\\/i>");
		}

		public static string ExtractStringFromColorTag(this string s)
		{
			return s.ExtractStringFromRegex("<color=[^>]*>(.*?)<\\/color>");
		}

		public static List<string> ExtractStringListFromColorTags(this string s)
		{
			return s.ExtractStringListFromRegex("<color=[^>]*>(.*?)<\\/color>");
		}

		public static string ExtractSegmentFromStyleTag(this string s, string styleName)
		{
			if (string.IsNullOrEmpty(s))
			{
				return s;
			}
			Match match = Regex.Match(s, "<style=\"" + Regex.Escape(styleName) + "\">.*?</style>");
			if (!match.Success)
			{
				return s;
			}
			return match.Value;
		}

		public static string ExtractStringFromRegex(this string s, string regexPattern)
		{
			if (string.IsNullOrEmpty(s))
			{
				PPLog.Warning($"[StringExtension] 嘗試用正則表達式（Regex）提取指定格式「{regexPattern}」 內的文字，但該字串為 Null 或空的。");
				return s;
			}
			Match match = Regex.Match(s, regexPattern);
			if (match.Success)
			{
				return match.Groups[1].Value;
			}
			return s;
		}

		public static List<string> ExtractStringListFromRegex(this string s, string regexPattern)
		{
			if (string.IsNullOrEmpty(s))
			{
				PPLog.Warning($"[StringExtension] 嘗試用正則表達式（Regex）提取指定格式「{regexPattern}」 內的文字，但該字串為 Null 或空的。");
				return null;
			}
			MatchCollection matchCollection = Regex.Matches(s, regexPattern);
			List<string> list = new List<string>();
			for (int i = 0; i < matchCollection.Count; i++)
			{
				list.Add(matchCollection[i].Groups[1].Value);
			}
			if (list.Count > 0)
			{
				return list;
			}
			return null;
		}
	}
}
