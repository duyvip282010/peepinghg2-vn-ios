using System;
using LuXuan.SaveSystem;

namespace PeepingHG2.GameConfiguration
{
	public class GameConfigSaver : Saver<GameConfigSaver.SavedData>
	{
		[Serializable]
		public class SavedData : ISavedData
		{
			public GameLocaleConfig.SavedData Locale;

			public AudioConfig.SavedData Audio;

			public SavedData()
			{
				Locale = new GameLocaleConfig.SavedData();
				Audio = new AudioConfig.SavedData();
			}

			public SavedData(GameLocaleConfig.SavedData locale, AudioConfig.SavedData audio)
			{
				Locale = locale;
				Audio = audio;
			}

			public bool IsEmpty()
			{
				if (Locale.IsEmpty())
				{
					return Audio.IsEmpty();
				}
				return false;
			}
		}

		private readonly GameLocaleConfig _gameLocaleConfig;

		private readonly AudioConfig _audioConfig;

		public override string Key { get; } = "GameConfigurations";

		public GameConfigSaver()
		{
		}

		public GameConfigSaver(GameLocaleConfig gameLocaleConfig, AudioConfig audioConfig)
		{
			_gameLocaleConfig = gameLocaleConfig;
			_audioConfig = audioConfig;
		}

		public override SavedData RecordData()
		{
			return new SavedData(_gameLocaleConfig.GetSaveData(), _audioConfig.GetSaveData());
		}

		public override void ApplyData(SavedData data)
		{
			if (ISavedData.IsNullOrEmpty(data))
			{
				data = new SavedData();
			}
			_gameLocaleConfig.ApplySaveData(data.Locale);
			_audioConfig.ApplySaveData(data.Audio);
		}
	}
}
