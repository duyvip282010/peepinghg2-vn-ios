using System;
using System.IO;
using LuXuan.SaveSystem.Newtonsoft;
using PeepingHG2.GameConfiguration;
using PeepingHG2.SaveSystem;

namespace UnityEngine.Localization.Settings
{
	[Serializable]
	[DisplayName("SaveSystem Locale Selector", null)]
	public class SaveSystemLocaleSelector : IStartupLocaleSelector
	{
		private const string ConfigFileName = "configuration.json";

		public Locale GetStartupLocale(ILocalesProvider availableLocales)
		{
			string text = ReadSavedScriptLocaleCode();
			if (!string.IsNullOrEmpty(text))
			{
				return availableLocales.GetLocale(text);
			}
			return null;
		}

		private static string ReadSavedScriptLocaleCode()
		{
			string text = Path.Combine(Application.persistentDataPath, "configuration.json");
			if (!File.Exists(text))
			{
				return null;
			}
			SavedDataSerializer_NewtonJson savedDataSerializer_NewtonJson = new SavedDataSerializer_NewtonJson();
			string[] array = new string[3]
			{
				text,
				text + ".tmp",
				text + ".bak"
			};
			foreach (string text2 in array)
			{
				SavedRecordData_Configuration savedRecordData_Configuration;
				try
				{
					if (File.Exists(text2))
					{
						string text3 = File.ReadAllText(text2);
						if (!string.IsNullOrEmpty(text3))
						{
							savedRecordData_Configuration = savedDataSerializer_NewtonJson.Deserialize<SavedRecordData_Configuration>(text3);
							goto IL_00a6;
						}
					}
				}
				catch (Exception ex)
				{
					PPLog.Warning("[SaveSystemLocaleSelector] 設定存檔無法解析，試下一個：" + text2 + "，訊息：" + ex.Message);
				}
				continue;
				IL_00a6:
				if (savedRecordData_Configuration == null)
				{
					continue;
				}
				try
				{
					string data = savedRecordData_Configuration.GetData(new GameConfigSaver().Key);
					if (string.IsNullOrEmpty(data))
					{
						return null;
					}
					return savedDataSerializer_NewtonJson.Deserialize<GameConfigSaver.SavedData>(data)?.Locale?.ScriptLocaleIdentifier;
				}
				catch (Exception ex2)
				{
					PPLog.Warning("[SaveSystemLocaleSelector] 讀取設定存檔的語言失敗，改用後面的 Selector：" + ex2.Message);
					return null;
				}
			}
			return null;
		}
	}
}
