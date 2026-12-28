using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using LuXuan.AssetManagement;

namespace LuXuan.Audio.FMOD
{
	public sealed class LAudioBankManager_Fmod : ILAudioBankManager, IDisposable
	{
		private readonly IAssetService _assetService;

		private readonly string[] _initBanks;

		private readonly IList<string> _loadedBanks;

		private const string _assetPath_AudioBank = "AudioBanks";

		public bool IsInitialized { get; private set; }

		public bool IsLoadingBank { get; private set; }

		public LAudioBankManager_Fmod(IAssetService assetService)
		{
			_assetService = assetService;
			_initBanks = new string[2] { "Master", "Master.strings" };
			_loadedBanks = new List<string>();
			Initialize();
		}

		private void Initialize()
		{
			if (!IsInitialized)
			{
				LoadBankInternal(_initBanks, isAsync: false).Forget();
				IsInitialized = true;
			}
		}

		public void Dispose()
		{
			ReleaseLastLoadedBankAssets();
		}

		public void LoadBankSync(params string[] bankNames)
		{
			LoadBankInternal(bankNames, isAsync: false).Forget();
		}

		public UniTask LoadBankAsync(params string[] bankNames)
		{
			return LoadBankInternal(bankNames, isAsync: true);
		}

		private async UniTask LoadBankInternal(IList<string> bankNames, bool isAsync)
		{
			IsLoadingBank = true;
			IList<string> list = new List<string>();
			foreach (string bankName in bankNames)
			{
				if (!_loadedBanks.Contains(bankName))
				{
					_loadedBanks.Add(bankName);
					list.Add(bankName);
				}
				else
				{
					PPLog.Warning("[LAudioManager.LoadBankAsync] 已經載入過此 Bank，不會重覆載入，Bank：" + bankName);
				}
			}
			await UniTask.CompletedTask;
			IsLoadingBank = false;
		}

		public void UnloadBank(params string[] bankNames)
		{
			UnloadBankInternal(bankNames);
		}

		private void UnloadBankInternal(string[] bankNames)
		{
			foreach (string text in bankNames)
			{
				if (!string.IsNullOrEmpty(text))
				{
					_loadedBanks.Remove(text);
				}
			}
		}

		public void SwitchBankSync(params string[] bankNames)
		{
			SwitchBankInternal(bankNames, isAsync: false).Forget();
		}

		public UniTask SwitchBankAsync(params string[] bankNames)
		{
			return SwitchBankInternal(bankNames, isAsync: true);
		}

		private async UniTask SwitchBankInternal(IList<string> bankNames, bool isAsync)
		{
			IList<string> list = new List<string>(_loadedBanks);
			foreach (string item in list)
			{
				if (!bankNames.Contains(item))
				{
					UnloadBank(item);
				}
			}
			list = bankNames.Except(_loadedBanks).ToList();
			if (list.Count > 0)
			{
				await LoadBankInternal(list, isAsync);
			}
		}

		private void ReleaseLastLoadedBankAssets()
		{
		}

		private IList<string> GetAddressKeys_AudioBank(IList<string> bankNames)
		{
			IList<string> list = new List<string>();
			foreach (string bankName in bankNames)
			{
				list.Add("AudioBanks/" + bankName + ".bytes");
			}
			return list;
		}
	}
}
