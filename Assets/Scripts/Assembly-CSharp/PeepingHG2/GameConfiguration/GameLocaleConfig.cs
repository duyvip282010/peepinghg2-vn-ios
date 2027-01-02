using System;
using System.Collections.Generic;
using FMODUnity;
using LuXuan.Audio;
using LuXuan.SaveSystem;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace PeepingHG2.GameConfiguration
{
	public class GameLocaleConfig
	{
		[Serializable]
		public class SavedData : ISavedData
		{
			public string ScriptLocaleIdentifier;

			public string VoiceLocaleIdentifier;

			public SavedData()
			{
				ScriptLocaleIdentifier = null;
				VoiceLocaleIdentifier = null;
			}

			public SavedData(GameLocaleConfig gameLocaleOptions)
			{
				ScriptLocaleIdentifier = gameLocaleOptions.ScriptLocaleIdentifier;
				VoiceLocaleIdentifier = gameLocaleOptions.VoiceLocaleIdentifier;
			}

			public string GetDefaultValue_ScriptLocale()
			{
				if (!LocalizationSettings.HasSettings)
				{
					return null;
				}
				return LocalizationSettings.SelectedLocale?.Identifier.Code ?? "en";
			}

			public string GetDefaultValue_VoiceLocale()
			{
				string text = (LocalizationSettings.HasSettings ? LocalizationSettings.SelectedLocale?.Identifier.Code : null);
				if (!EnabledVoiceLocaleCodes.Contains(text))
				{
					return EnabledVoiceLocaleCodes[0];
				}
				return text;
			}

			public bool IsEmpty()
			{
				if (string.IsNullOrEmpty(ScriptLocaleIdentifier))
				{
					return string.IsNullOrEmpty(VoiceLocaleIdentifier);
				}
				return false;
			}
		}

		private readonly ILAudioBankManager _audioBankManager;

		private string _scriptLocaleIdentifier;

		public static readonly bool EnableJapaneseVoice = true;

		private string _voiceLocaleIdentifier;

		public string ScriptLocaleIdentifier
		{
			get
			{
				return _scriptLocaleIdentifier;
			}
			set
			{
				_scriptLocaleIdentifier = value;
			}
		}

		public static List<string> AvailableVoiceLocaleCodes { get; private set; } = new List<string> { "ja", "zh-TW" };

		public static List<string> EnabledVoiceLocaleCodes { get; private set; } = AvailableVoiceLocaleCodes.FindAll(IsVoiceLocaleEnabled);

		public string VoiceLocaleIdentifier
		{
			get
			{
				return _voiceLocaleIdentifier;
			}
			set
			{
				_voiceLocaleIdentifier = value;
				ApplyVoiceLocaleBank(_voiceLocaleIdentifier);
			}
		}

		public GameLocaleConfig(ILAudioBankManager audioBankManager)
		{
			_audioBankManager = audioBankManager;
			_scriptLocaleIdentifier = null;
			_voiceLocaleIdentifier = null;
			Initialize();
		}

		public GameLocaleConfig(ILAudioBankManager audioBankManager, string scriptLocaleIdentifier, string voiceLocaleIdentifier)
		{
			_audioBankManager = audioBankManager;
			_scriptLocaleIdentifier = scriptLocaleIdentifier;
			_voiceLocaleIdentifier = voiceLocaleIdentifier;
			Initialize();
		}

		public void Initialize()
		{
			if (!_audioBankManager.IsInitialized)
			{
				throw new InvalidOperationException("[GameLocaleOptions.Initialize] 需要 ILAudioManager 先初始化完成。");
			}
			VoiceLocaleIdentifier = ResolveVoiceLocale(_voiceLocaleIdentifier);
			LocalizationSettings.SelectedLocaleChanged += OnSelectedLocaleChanged;
		}

		public void Dispose()
		{
			LocalizationSettings.SelectedLocaleChanged -= OnSelectedLocaleChanged;
		}

		private void OnSelectedLocaleChanged(Locale locale)
		{
			if (locale != null) ScriptLocaleIdentifier = locale.Identifier.Code;
		}

		private static bool IsVoiceLocaleEnabled(string localeCode)
		{
			if (!(localeCode != "ja"))
			{
				return EnableJapaneseVoice;
			}
			return true;
		}

		private static string ResolveVoiceLocale(string localeCode)
		{
			if (!EnabledVoiceLocaleCodes.Contains(localeCode))
			{
				return new SavedData().GetDefaultValue_VoiceLocale();
			}
			return localeCode;
		}

		private void ApplyVoiceLocaleBank(string newLocale)
		{
			foreach (string availableVoiceLocaleCode in AvailableVoiceLocaleCodes)
			{
				if (!(availableVoiceLocaleCode == newLocale))
				{
					ForceUnloadBank("Voice_" + availableVoiceLocaleCode);
				}
			}
			if (!string.IsNullOrEmpty(newLocale))
			{
				try
				{
					// On iOS (3GB RAM on iPhone 7 Plus), loadSamples: false avoids decoding the 89MB Voice_ja bank into RAM at boot.
					RuntimeManager.LoadBank("Voice_" + newLocale, loadSamples: false);
					UnityEngine.Debug.Log("[FMOD-IOS] GameLocaleConfig LoadBank Voice_" + newLocale + " (loadSamples=false) OK");
				}
				catch (BankLoadException ex)
				{
					PPLog.Warning("[GameLocaleConfig] Voice_" + newLocale + ".bank 載入失敗（fspro 尚未整合或 bank 沒 build）：" + ex.Message);
				}
				catch (Exception ex)
				{
					UnityEngine.Debug.LogError("[FMOD-IOS] GameLocaleConfig Voice_" + newLocale + " err: " + ex.Message);
				}
			}
		}

		private static void ForceUnloadBank(string bankName)
		{
			for (int i = 0; i < 8; i++)
			{
				if (!RuntimeManager.HasBankLoaded(bankName))
				{
					return;
				}
				RuntimeManager.UnloadBank(bankName);
			}
			PPLog.Warning($"[GameLocaleConfig] ForceUnloadBank('{bankName}') 跑了 {8} 次仍未卸載，停止避免無限迴圈");
		}

		public SavedData GetSaveData()
		{
			return new SavedData(this);
		}

		public void ApplySaveData(SavedData data)
		{
			if (data == null)
			{
				data = new SavedData();
			}
			ScriptLocaleIdentifier = (string.IsNullOrEmpty(data.ScriptLocaleIdentifier) ? data.GetDefaultValue_ScriptLocale() : data.ScriptLocaleIdentifier);
			VoiceLocaleIdentifier = ResolveVoiceLocale(data.VoiceLocaleIdentifier);
			ApplyScriptLocale(ScriptLocaleIdentifier);
		}

		private void ApplyScriptLocale(string localeCode)
		{
			if (!LocalizationSettings.HasSettings || string.IsNullOrEmpty(localeCode))
			{
				return;
			}
			Locale selectedLocale = LocalizationSettings.SelectedLocale;
			if (!(selectedLocale != null) || !(selectedLocale.Identifier.Code == localeCode))
			{
				Locale locale = LocalizationSettings.AvailableLocales.Locales.Find((Locale locale2) => locale2.Identifier.Code == localeCode);
				if (locale == null)
				{
					PPLog.Warning("[GameLocaleConfig] 存檔的文本語言 '" + localeCode + "' 沒有對應的 Locale，維持目前的 '" + selectedLocale?.Identifier.Code + "'");
					_scriptLocaleIdentifier = selectedLocale?.Identifier.Code;
				}
				else
				{
					LocalizationSettings.SelectedLocale = locale;
				}
			}
		}
	}
}
