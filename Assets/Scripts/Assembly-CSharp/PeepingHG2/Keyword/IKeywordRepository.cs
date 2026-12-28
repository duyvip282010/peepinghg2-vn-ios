using System;
using System.Collections.Generic;

namespace PeepingHG2.Keyword
{
	public interface IKeywordRepository
	{
		event Action<string, Keyword> OnKeywordAdded;

		event Action<string, Keyword> OnKeywordRemoved;

		void AddKeyword(string keyword, bool notify = true);

		void AddKeyword(string keyword, Keyword data, bool notify = true);

		void RemoveKeyword(string keyword, bool notify = true);

		Keyword GetKeyword(string keyword);

		Dictionary<string, Keyword> GetKeywords();

		bool TryGetKeyword(string keyword, out Keyword data);

		bool ContainsKeyword(string keyword);

		void ClearKeywords();
	}
}
