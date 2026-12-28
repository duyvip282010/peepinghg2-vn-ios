using System;
using LuXuan.Audio;
using LuXuan.SaveSystem;
using PeepingHG2.SaveSystem;

namespace PeepingHG2.GameConfiguration
{
	public sealed class GameConfig : IGameConfig, IDisposable
	{
		private readonly SaveService_Config _configSave;

		private readonly GameLocaleConfig _locale;

		private readonly AudioConfig _audio;

		private readonly ISaver _saver;

		public GameLocaleConfig Locale => _locale;

		public AudioConfig Audio => _audio;

		public GameConfig(SaveService_Config configSave, ILAudioBankManager audioBankManager)
		{
			_configSave = configSave;
			_locale = new GameLocaleConfig(audioBankManager);
			_audio = new AudioConfig(audioBankManager);
			_saver = new GameConfigSaver(_locale, _audio);
			_configSave.RegisterSaver(_saver);
			_configSave.ApplySaverData(_saver);
		}

		public void Dispose()
		{
			_configSave.UnregisterSaver(_saver);
		}
	}
}
