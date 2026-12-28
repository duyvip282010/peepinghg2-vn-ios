using System;
using System.Collections.Generic;
using LuXuan.SaveSystem;

namespace PeepingHG2.Keyword
{
	public class KeywordSaver : Saver<KeywordSaver.SavedData>
	{
		[Serializable]
		public struct SavedData : ISavedData
		{
			public Dictionary<string, Keyword> Keywords;

			public SavedData(Dictionary<string, Keyword> data)
			{
				Keywords = data;
			}

			public readonly bool IsEmpty()
			{
				return Keywords == null;
			}
		}

		private readonly IKeywordRepository _keywordRepository;

		public override string Key => "Keyword";

		public KeywordSaver(IKeywordRepository keywordRepository)
		{
			_keywordRepository = keywordRepository;
		}

		public override SavedData RecordData()
		{
			return new SavedData(_keywordRepository.GetKeywords());
		}

		public override void ApplyData(SavedData data)
		{
			if (ISavedData.IsNullOrEmpty(data))
			{
				data = new SavedData(new Dictionary<string, Keyword>());
			}
			_keywordRepository.ClearKeywords();
			foreach (KeyValuePair<string, Keyword> keyword in data.Keywords)
			{
				_keywordRepository.AddKeyword(keyword.Key, keyword.Value, notify: false);
			}
		}
	}
}
