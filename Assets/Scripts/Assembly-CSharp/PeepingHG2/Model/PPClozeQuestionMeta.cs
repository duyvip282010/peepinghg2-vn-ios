using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPClozeQuestionMeta
	{
		public string SentenceKey;

		public List<string> AnswerKeywords = new List<string>();

		[Tooltip("與 AnswerKeywords 對齊的互換組別：0 = 只認自己那格；相同的非 0 數字 = 這幾格的答案可任意對調。自 sheet 的 swap_groups 欄同步。")]
		public List<int> AnswerGroups = new List<int>();

		[Tooltip("與 AnswerKeywords 對齊的備選答案（單格多解）：該格填這些關鍵字也算對。AnswerKeywords 是主答案（讀檔還原時顯示）。整題都沒有備選時此清單為空。自 sheet 答案欄的多選（逗號分隔）同步。")]
		public List<PPClozeAnswerAlternates> AnswerAlternatives = new List<PPClozeAnswerAlternates>();

		public int Ordinal;

		public int GetAnswerGroup(int answerIndex)
		{
			if (AnswerGroups == null || answerIndex < 0 || answerIndex >= AnswerGroups.Count)
			{
				return 0;
			}
			return AnswerGroups[answerIndex];
		}

		public bool IsAcceptable(int answerIndex, string keyword)
		{
			if (AnswerKeywords == null || answerIndex < 0 || answerIndex >= AnswerKeywords.Count)
			{
				return false;
			}
			if (KeywordEquals(AnswerKeywords[answerIndex], keyword))
			{
				return true;
			}
			if (AnswerAlternatives == null || answerIndex >= AnswerAlternatives.Count)
			{
				return false;
			}
			return (AnswerAlternatives[answerIndex]?.Keywords)?.Any((string alternate) => KeywordEquals(alternate, keyword)) ?? false;
		}

		private static bool KeywordEquals(string answer, string keyword)
		{
			string text = answer?.Trim();
			if (!string.IsNullOrEmpty(text))
			{
				return string.Equals(text, keyword?.Trim(), StringComparison.Ordinal);
			}
			return false;
		}

		public HashSet<int> MatchSwapGroup(int group, IReadOnlyList<(int blankIndex, string keyword)> fillsInOrder)
		{
			List<int> answerSlots = new List<int>();
			int num = AnswerKeywords?.Count ?? 0;
			for (int i = 0; i < num; i++)
			{
				if (GetAnswerGroup(i) == group)
				{
					answerSlots.Add(i);
				}
			}
			Dictionary<int, int> slotOwner = new Dictionary<int, int>();
			HashSet<int> hashSet = new HashSet<int>();
			for (int j = 0; j < fillsInOrder.Count; j++)
			{
				if (TryAssign(j, new HashSet<int>()))
				{
					hashSet.Add(fillsInOrder[j].blankIndex);
				}
			}
			return hashSet;
			bool TryAssign(int fill, HashSet<int> visited)
			{
				foreach (int item in answerSlots)
				{
					if (IsAcceptable(item, fillsInOrder[fill].keyword) && visited.Add(item) && (!slotOwner.TryGetValue(item, out var value) || TryAssign(value, visited)))
					{
						slotOwner[item] = fill;
						return true;
					}
				}
				return false;
			}
		}

		public PPClozeQuestionMeta()
		{
		}

		public PPClozeQuestionMeta(PPClozeQuestionRawData rawData, List<string> problems = null)
		{
			SentenceKey = rawData.sentence_key;
			List<List<string>> answerOptions = rawData.GetAnswerOptions();
			AnswerKeywords = answerOptions.Select((List<string> o) => o[0]).ToList();
			AnswerGroups = rawData.GetSwapGroups(AnswerKeywords.Count, problems);
			AnswerAlternatives = (answerOptions.Any((List<string> o) => o.Count > 1) ? answerOptions.Select((List<string> o) => new PPClozeAnswerAlternates
			{
				Keywords = o.Skip(1).ToList()
			}).ToList() : new List<PPClozeAnswerAlternates>());
		}
	}
}
