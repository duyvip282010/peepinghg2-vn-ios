using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	public static class PPClozeNoteProgress
	{
		private static readonly HashSet<string> s_CompletedSentenceKeys = new HashSet<string>();

		private static readonly Dictionary<string, List<string>> s_BlankAnswers = new Dictionary<string, List<string>>();

		public static bool IsQuestionCompleted(string sentenceKey)
		{
			if (!string.IsNullOrEmpty(sentenceKey))
			{
				return s_CompletedSentenceKeys.Contains(sentenceKey);
			}
			return false;
		}

		public static bool MarkQuestionCompleted(string sentenceKey)
		{
			if (string.IsNullOrEmpty(sentenceKey))
			{
				return false;
			}
			return s_CompletedSentenceKeys.Add(sentenceKey);
		}

		public static List<string> GetCompletedSentenceKeys()
		{
			return new List<string>(s_CompletedSentenceKeys);
		}

		public static void SetBlankAnswer(string sentenceKey, int blankIndex, string keyword)
		{
			if (!string.IsNullOrEmpty(sentenceKey) && blankIndex >= 0 && !string.IsNullOrEmpty(keyword))
			{
				if (!s_BlankAnswers.TryGetValue(sentenceKey, out var value))
				{
					value = new List<string>();
					s_BlankAnswers[sentenceKey] = value;
				}
				while (value.Count <= blankIndex)
				{
					value.Add(string.Empty);
				}
				value[blankIndex] = keyword;
			}
		}

		public static string GetBlankAnswer(string sentenceKey, int blankIndex)
		{
			if (string.IsNullOrEmpty(sentenceKey) || blankIndex < 0)
			{
				return string.Empty;
			}
			if (!s_BlankAnswers.TryGetValue(sentenceKey, out var value) || blankIndex >= value.Count)
			{
				return string.Empty;
			}
			return value[blankIndex] ?? string.Empty;
		}

		public static Dictionary<string, List<string>> GetBlankAnswers()
		{
			return CopyBlankAnswers(s_BlankAnswers);
		}

		public static void LoadFrom(IEnumerable<string> completedSentenceKeys, Dictionary<string, List<string>> blankAnswers = null)
		{
			Reset();
			if (completedSentenceKeys != null)
			{
				foreach (string completedSentenceKey in completedSentenceKeys)
				{
					if (!string.IsNullOrEmpty(completedSentenceKey))
					{
						s_CompletedSentenceKeys.Add(completedSentenceKey);
					}
				}
			}
			if (blankAnswers == null)
			{
				return;
			}
			foreach (KeyValuePair<string, List<string>> item in CopyBlankAnswers(blankAnswers))
			{
				s_BlankAnswers[item.Key] = item.Value;
			}
		}

		private static Dictionary<string, List<string>> CopyBlankAnswers(Dictionary<string, List<string>> source)
		{
			Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
			foreach (KeyValuePair<string, List<string>> item in source)
			{
				if (!string.IsNullOrEmpty(item.Key) && item.Value != null)
				{
					dictionary[item.Key] = new List<string>(item.Value);
				}
			}
			return dictionary;
		}

		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
		private static void Reset()
		{
			s_CompletedSentenceKeys.Clear();
			s_BlankAnswers.Clear();
		}
	}
}
