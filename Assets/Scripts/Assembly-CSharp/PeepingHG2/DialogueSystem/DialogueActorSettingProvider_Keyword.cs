using System;
using System.Collections.Generic;
using LuXuan.AssetManagement;
using LuXuan.DialogueSystem;
using PeepingHG2.Keyword;

namespace PeepingHG2.DialogueSystem
{
	public class DialogueActorSettingProvider_Keyword : IDialogueActorSettingProvider, IDisposable
	{
		private readonly IAssetService _assetService;

		private IList<IDialogueActorSettings> _actorSettings;

		private Dictionary<DialogueActorId, IDialogueActorSettings> _actorSettingDic = new Dictionary<DialogueActorId, IDialogueActorSettings>();

		private const string ActorSettingsLabel = "DialogueActorSettings";

		public bool IsInitialized { get; private set; }

		public DialogueActorSettingProvider_Keyword(IAssetService assetService, IKeywordRepository keywordRepository)
		{
			IsInitialized = false;
			_assetService = assetService;
			LoadActorSettings(assetService, keywordRepository);
		}

		private IList<IDialogueActorSettings> LoadActorSettings(IAssetService assetService, IKeywordRepository keywordRepository)
		{
			if (_actorSettings != null)
			{
				return _actorSettings;
			}
			_actorSettings = new List<IDialogueActorSettings>();
			string[] assetKeys = new string[1] { "DialogueActorSettings" };
			IList<DialogueActorSettings_Keyword> list = assetService.LoadAssetsSync(assetKeys, (DialogueActorSettings_Keyword loadedSettings) =>
			{
				if (_actorSettingDic.ContainsKey(loadedSettings.Actor))
				{
					throw new Exception($"[DialogueActorSettingProvider_Keyword.LoadActorSettings] 已經有相同的對話角色編號：{loadedSettings.Actor}，請檢查是否兩個對話角色設置到同一種類！");
				}
				loadedSettings.SetKeywordRepository(keywordRepository);
				_actorSettingDic[loadedSettings.Actor] = loadedSettings;
				_actorSettings.Add(loadedSettings);
			});
			IsInitialized = true;
			return list as IList<IDialogueActorSettings>;
		}

		public void Dispose()
		{
			_assetService.ReleaseAsset(_actorSettings);
		}

		public IDialogueActorSettings Get(DialogueActorId actor)
		{
			if (!_actorSettingDic.ContainsKey(actor))
			{
				throw new Exception($"[DialogueActorSettingProvider_Keyword.Get] 沒有對應的對話角色編號：{actor}，請檢查是否有設置對應的對話角色！");
			}
			return _actorSettingDic[actor];
		}

		public IEnumerable<IDialogueActorSettings> GetAll()
		{
			return _actorSettings;
		}
	}
}
