using System;
using System.Collections.Generic;
using LuXuan.AssetManagement;

namespace LuXuan.DialogueSystem.Unity
{
	public sealed class DialogueActorSettingProvider_ScriptableObject : IDialogueActorSettingProvider, IDisposable
	{
		private readonly IAssetService _assetService;

		private readonly IList<IDialogueActorSettings> _actorSettings;

		private readonly Dictionary<DialogueActorId, IDialogueActorSettings> _actorSettingDic = new Dictionary<DialogueActorId, IDialogueActorSettings>();

		private const string ActorSettingsLabel = "DialogueActorSettings";

		public DialogueActorSettingProvider_ScriptableObject(IAssetService assetService)
		{
			_assetService = assetService;
			_actorSettings = LoadActorSettings(assetService);
		}

		private IList<IDialogueActorSettings> LoadActorSettings(IAssetService assetService)
		{
			if (_actorSettings != null)
			{
				return _actorSettings;
			}
			string[] assetKeys = new string[1] { "DialogueActorSettings" };
			return assetService.LoadAssetsSync(assetKeys, (IDialogueActorSettings loadedSettings) =>
			{
				if (_actorSettingDic.ContainsKey(loadedSettings.Actor))
				{
					throw new Exception($"[DialogueActorSettingProvider.LoadActorSettings] 已經有相同的對話角色編號：{loadedSettings.Actor}，請檢查是否兩個對話角色設置到同一種類！");
				}
				_actorSettingDic[loadedSettings.Actor] = loadedSettings;
			});
		}

		public void Dispose()
		{
			_assetService.ReleaseAsset(_actorSettings);
		}

		public IDialogueActorSettings Get(DialogueActorId actor)
		{
			if (!_actorSettingDic.ContainsKey(actor))
			{
				throw new Exception($"[DialogueActorSettingProvider.Get] 沒有對應的對話角色編號：{actor}，請檢查是否有設置對應的對話角色！");
			}
			return _actorSettingDic[actor];
		}

		public IEnumerable<IDialogueActorSettings> GetAll()
		{
			return _actorSettings;
		}
	}
}
