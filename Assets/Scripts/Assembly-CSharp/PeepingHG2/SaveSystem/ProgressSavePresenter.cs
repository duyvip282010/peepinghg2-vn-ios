using System;
using LuXuan.SaveSystem;

namespace PeepingHG2.SaveSystem
{
	public class ProgressSavePresenter : IDisposable
	{
		private readonly IProgressSave _progressSave;

		private readonly SaveService_Game _gameSave;

		private readonly ISaver _saver;

		public ProgressSavePresenter(IProgressSave progressSave, SaveService_Game gameSave)
		{
			_progressSave = progressSave;
			_gameSave = gameSave;
			_saver = new ProgressSaver(progressSave);
			_gameSave.RegisterSaver(_saver);
		}

		public void Dispose()
		{
			_gameSave.UnregisterSaver(_saver);
		}
	}
}
