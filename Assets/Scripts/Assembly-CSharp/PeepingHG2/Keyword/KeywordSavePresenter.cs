using System;
using LuXuan.SaveSystem;
using PeepingHG2.SaveSystem;

namespace PeepingHG2.Keyword
{
	public class KeywordSavePresenter : IDisposable
	{
		private readonly IKeywordRepository _keywordRepository;

		private readonly SaveService_Game _gameSave;

		private readonly ISaver _saver;

		public KeywordSavePresenter(IKeywordRepository keywordRepository, SaveService_Game gameSave)
		{
			_keywordRepository = keywordRepository;
			_gameSave = gameSave;
			_saver = new KeywordSaver(_keywordRepository);
		}

		public void Dispose()
		{
		}
	}
}
