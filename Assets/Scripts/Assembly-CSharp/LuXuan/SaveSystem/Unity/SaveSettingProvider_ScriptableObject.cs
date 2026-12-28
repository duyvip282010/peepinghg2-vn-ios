using System;
using System.Collections.Generic;
using LuXuan.AssetManagement;

namespace LuXuan.SaveSystem.Unity
{
	public class SaveSettingProvider_ScriptableObject : ISaveSettingProvider
	{
		private readonly IAssetService _assetService;

		private readonly IList<ISaveSettings> _saveSettings;

		private readonly Dictionary<string, ISaveSettings> _saveSettingDic = new Dictionary<string, ISaveSettings>();

		private const string SaveSettingsLabel = "SaveSettings";

		public SaveSettingProvider_ScriptableObject(IAssetService assetService)
		{
			_assetService = assetService;
			_saveSettings = LoadSaveSettings(assetService);
		}

		private IList<ISaveSettings> LoadSaveSettings(IAssetService assetService)
		{
			if (_saveSettings != null)
			{
				return _saveSettings;
			}
			string[] assetKeys = new string[1] { "SaveSettings" };
			return assetService.LoadAssetsSync(assetKeys, (ISaveSettings loadedSettings) =>
			{
				if (_saveSettingDic.ContainsKey(loadedSettings.SaveType))
				{
					throw new Exception("[SaveSettingProvider_ScriptableObject.LoadSaveSettings] 已經有相同的存檔設定：" + loadedSettings.SaveType + "，請檢查是否設定到同一個！");
				}
				_saveSettingDic[loadedSettings.SaveType] = loadedSettings;
			});
		}

		public void Dispose()
		{
			_assetService.ReleaseAsset(_saveSettings);
		}

		public T Get<T>(string saveType) where T : ISaveSettings
		{
			if (_saveSettingDic.TryGetValue(saveType, out var value))
			{
				return (T)value;
			}
			throw new Exception($"[SaveSettingProvider_ScriptableObject.Get] 沒有找到對應的存檔設定：名稱 - {saveType} 類型 - {typeof(T)}，請檢查是否有設定好！");
		}

		public IEnumerable<ISaveSettings> GetAll()
		{
			return _saveSettings;
		}
	}
}
