using System;
using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.Manager;

namespace PeepingHG2.Keyword
{
	public class KeywordRepository : IKeywordRepository
	{
		private readonly Dictionary<string, Keyword> _keywords = new Dictionary<string, Keyword>();

		public event Action<string, Keyword> OnKeywordAdded;

		public event Action<string, Keyword> OnKeywordRemoved;

		public void AddKeyword(string keyword, bool notify = true)
		{
			Keyword data = new Keyword(isNew: true);
			AddKeyword(keyword, data, notify);
		}

		public void AddKeyword(string keyword, Keyword data, bool notify = true)
		{
			if (_keywords.ContainsKey(keyword))
			{
				bool flag = Singleton<PPMainApplication>.Instance != null && Singleton<PPMainApplication>.Instance.KeywordManager.HasCompletedKeyId(keyword);
				PPLog.Warning("[Keyword] KeywordRepository.AddKeyword 略過：" + keyword + " 已存在於 repository（PPKeywordManager 中" + (flag ? "也已存在" : "卻不存在！") + "）");
			}
			else
			{
				_keywords.Add(keyword, data);
				Singleton<PPMainApplication>.Instance.KeywordManager.AddKeyword(keyword, notify);
				if (notify)
				{
					OnKeywordAdded?.Invoke(keyword, data);
				}
			}
		}

		public void RemoveKeyword(string keyword, bool notify = true)
		{
			Singleton<PPMainApplication>.Instance.KeywordManager.RemoveKeyword(keyword, notify);
			if (_keywords.ContainsKey(keyword))
			{
				if (notify)
				{
					OnKeywordRemoved?.Invoke(keyword, _keywords[keyword]);
				}
				_keywords.Remove(keyword);
			}
		}

		public Keyword GetKeyword(string keyword)
		{
			return _keywords[keyword];
		}

		public Dictionary<string, Keyword> GetKeywords()
		{
			return new Dictionary<string, Keyword>(_keywords);
		}

		public bool TryGetKeyword(string keyword, out Keyword data)
		{
			return _keywords.TryGetValue(keyword, out data);
		}

		public bool ContainsKeyword(string keyword)
		{
			if (Singleton<PPMainApplication>.Instance == null)
			{
				return true;
			}
			return Singleton<PPMainApplication>.Instance.KeywordManager.HasCompletedKeyId(keyword);
		}

		public void ClearKeywords()
		{
			_keywords.Clear();
			Singleton<PPMainApplication>.Instance.KeywordManager.ClearKeywords();
		}
	}
}
