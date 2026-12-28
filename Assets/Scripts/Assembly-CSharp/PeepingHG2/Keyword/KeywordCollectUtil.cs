using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;

namespace PeepingHG2.Keyword
{
	public static class KeywordCollectUtil
	{
		public const char KeywordIdSeparator = ';';

		private static readonly Dictionary<string, string[]> _splitCache = new Dictionary<string, string[]>();

		public static TMP_LinkFlowSettings GetLinkStyleSettings()
		{
			PPSceneFinder instance = Singleton<PPSceneFinder>.Instance;
			PPGameDesignConfig pPGameDesignConfig = ((instance != null) ? instance.DesignConfig : null);
			if (pPGameDesignConfig != null && pPGameDesignConfig.KeywordLinkFlow != null)
			{
				return pPGameDesignConfig.KeywordLinkFlow;
			}
			return TMP_LinkFlowSettings.Fallback;
		}

		public static string[] SplitKeywordIds(string rawKeywordId)
		{
			if (string.IsNullOrEmpty(rawKeywordId))
			{
				return Array.Empty<string>();
			}
			if (_splitCache.TryGetValue(rawKeywordId, out var value))
			{
				return value;
			}
			string[] array;
			if (rawKeywordId.IndexOf(';') < 0)
			{
				array = new string[1] { rawKeywordId };
			}
			else
			{
				List<string> list = new List<string>();
				string[] array2 = rawKeywordId.Split(';');
				for (int i = 0; i < array2.Length; i++)
				{
					string text = array2[i].Trim();
					if (!string.IsNullOrEmpty(text))
					{
						list.Add(text);
					}
				}
				array = list.ToArray();
			}
			_splitCache.Add(rawKeywordId, array);
			return array;
		}

		public static bool IsMultiKeyword(string rawKeywordId)
		{
			return SplitKeywordIds(rawKeywordId).Length > 1;
		}

		public static string GetCollectEffectText(string keywordId, string fallback)
		{
			if (Singleton<PPCoreApplication>.Instance == null || Singleton<PPCoreApplication>.Instance.DialogueTextFormatter == null)
			{
				return fallback;
			}
			return StripRichTextTags(PPExtension.GetKeywordLocalizedText(keywordId, fallback));
		}

		public static string StripRichTextTags(string text)
		{
			if (string.IsNullOrEmpty(text))
			{
				return text;
			}
			return Regex.Replace(text, "<.*?>", string.Empty);
		}
	}
}
