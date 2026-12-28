using System;
using System.Collections.Generic;
using LuXuan.AssetManagement;

namespace PeepingHG2.CG
{
	public sealed class CGSettingsProvider
	{
		private readonly IList<ICGSettings> _settings;

		private readonly Dictionary<string, ICGSettings> _settingsDict = new Dictionary<string, ICGSettings>();

		private const string SettingsPath = "CGSettings";

		public CGSettingsProvider(IAssetService assetService)
		{
			_settings = LoadSettings(assetService);
		}

		private IList<ICGSettings> LoadSettings(IAssetService assetService)
		{
			if (_settings != null)
			{
				return _settings;
			}
			string[] assetKeys = new string[1] { "CGSettings" };
			return assetService.LoadAssetsSync(assetKeys, (ICGSettings loadedSettings) =>
			{
				if (_settingsDict.ContainsKey(loadedSettings.Id))
				{
					throw new Exception("[CGSettingsService.LoadSettings] 已經有相同的 CG ID：" + loadedSettings.Id + "，請檢查兩個 CG 是否設置到同個 ID！");
				}
				_settingsDict[loadedSettings.Id] = loadedSettings;
			});
		}

		public ICGSettings GetSettings(string id)
		{
			if (!_settingsDict.ContainsKey(id))
			{
				throw new Exception("[CGSettingsService.GetSettings] 沒有找到 CG ID：" + id + " 的設置！");
			}
			return _settingsDict[id];
		}
	}
}
