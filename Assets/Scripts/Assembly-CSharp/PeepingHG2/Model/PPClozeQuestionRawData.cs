using System.Collections.Generic;
using System.Linq;

namespace PeepingHG2.Model
{
	public class PPClozeQuestionRawData
	{
		public string entry_id;

		public string entry_title_key;

		public string entry_detail_key;

		public string sentence_key;

		public string answer_keyword_1;

		public string answer_keyword_2;

		public string answer_keyword_3;

		public string answer_keyword_4;

		public string answer_keyword_5;

		public string answer_keyword_6;

		public string answer_keyword_7;

		public string answer_keyword_8;

		public string answer_keyword_9;

		public string answer_keyword_10;

		public string swap_groups;

		private static readonly char[] AnswerOptionSeparators = new char[3] { ',', '，', '、' };

		private static readonly char[] SwapGroupSeparators = new char[2] { ';', '；' };

		private static readonly char[] SwapMemberSeparators = new char[3] { ',', '，', '、' };

		public string[] GetAnswerSlots()
		{
			return new string[10] { answer_keyword_1, answer_keyword_2, answer_keyword_3, answer_keyword_4, answer_keyword_5, answer_keyword_6, answer_keyword_7, answer_keyword_8, answer_keyword_9, answer_keyword_10 };
		}

		public List<string> GetAnswers()
		{
			return (from options in GetAnswerOptions()
				select options[0]).ToList();
		}

		public List<List<string>> GetAnswerOptions()
		{
			List<List<string>> list = new List<List<string>>();
			string[] answerSlots = GetAnswerSlots();
			for (int i = 0; i < answerSlots.Length; i++)
			{
				List<string> list2 = ParseAnswerSlot(answerSlots[i]);
				if (list2.Count == 0)
				{
					break;
				}
				list.Add(list2);
			}
			return list;
		}

		public static List<string> ParseAnswerSlot(string slot)
		{
			List<string> list = new List<string>();
			if (string.IsNullOrWhiteSpace(slot))
			{
				return list;
			}
			string[] array = slot.Split(AnswerOptionSeparators);
			for (int i = 0; i < array.Length; i++)
			{
				string text = array[i].Trim();
				if (text.Length != 0 && !list.Contains(text))
				{
					list.Add(text);
				}
			}
			return list;
		}

		public List<int> GetSwapGroups(int answerCount, List<string> problems)
		{
			List<int> list = new List<int>(new int[answerCount]);
			if (string.IsNullOrWhiteSpace(swap_groups))
			{
				return list;
			}
			int num = 0;
			string[] array = swap_groups.Split(SwapGroupSeparators);
			foreach (string text in array)
			{
				if (string.IsNullOrWhiteSpace(text))
				{
					continue;
				}
				List<int> list2 = new List<int>();
				string[] array2 = text.Split(SwapMemberSeparators);
				for (int j = 0; j < array2.Length; j++)
				{
					string text2 = array2[j].Trim();
					if (text2.Length == 0)
					{
						continue;
					}
					if (!int.TryParse(text2, out var result))
					{
						problems?.Add("swap_groups 的「" + text2 + "」不是數字，已略過。");
						continue;
					}
					if (result < 1 || result > answerCount)
					{
						problems?.Add($"swap_groups 的 {result} 超出範圍（這題只有 {answerCount} 個答案，可填 1~{answerCount}），已略過。");
						continue;
					}
					int num2 = result - 1;
					if (list2.Contains(num2) || list[num2] != 0)
					{
						problems?.Add($"swap_groups 的 {result} 重複出現（一欄只能屬於一組），已略過。");
					}
					else
					{
						list2.Add(num2);
					}
				}
				if (list2.Count < 2)
				{
					problems?.Add("swap_groups 的「" + text.Trim() + "」有效欄位不到 2 個，無法互換，已略過整組。");
					continue;
				}
				num++;
				foreach (int item in list2)
				{
					list[item] = num;
				}
			}
			return list;
		}
	}
}
