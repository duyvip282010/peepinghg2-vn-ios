using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using LuXuan.AssetManagement;
using UnityEngine;

namespace LuXuan.DialogueSystem.Unity
{
	public abstract class DialoguePortraitLoader<TObject> : IDialoguePortraitLoader, IDisposable where TObject : UnityEngine.Object
	{
		private readonly IAssetService _assetService;

		private readonly Dictionary<string, TObject> _loadedAssets = new Dictionary<string, TObject>();

		private CancellationTokenSource _cts;

		public bool IsLoading { get; private set; }

		public DialoguePortraitLoader(IAssetService assetService)
		{
			_assetService = assetService;
		}

		public void Dispose()
		{
			CancelLoading();
			if (_loadedAssets.Count <= 0)
			{
				return;
			}
			foreach (TObject value in _loadedAssets.Values)
			{
				if (value != null)
				{
					_assetService.ReleaseAsset(value);
				}
			}
			_loadedAssets.Clear();
		}

		public void LoadPortraitCallback(DialoguePortraitId Id, string assetPath, Action<IDialoguePortrait> callback)
		{
			LoadPortraitCallbackInternalAsync(Id, assetPath, callback).Forget();
		}

		private async UniTask LoadPortraitCallbackInternalAsync(DialoguePortraitId Id, string assetPath, Action<IDialoguePortrait> callback)
		{
			if (DialoguePortraitId.IsNullOrEmpty(Id))
			{
				return;
			}
			if (!_loadedAssets.ContainsKey(assetPath))
			{
				await UniTask.WaitUntil(() => !IsLoading);
				IsLoading = true;
				_loadedAssets[assetPath] = null;
				_cts = new CancellationTokenSource();
				TObject val = await _assetService.LoadAssetAsync<TObject>(assetPath);
				if (_cts.IsCancellationRequested)
				{
					_assetService.ReleaseAsset(val);
					OnLoadFinish();
				}
				else
				{
					_loadedAssets[assetPath] = val;
					InvokeCallback(callback, Id, val);
					OnLoadFinish();
				}
			}
			else if (_loadedAssets[assetPath] != null)
			{
				InvokeCallback(callback, Id, _loadedAssets[assetPath]);
			}
			void OnLoadFinish()
			{
				IsLoading = false;
				_cts.Dispose();
				_cts = null;
			}
		}

		protected abstract void InvokeCallback(Action<IDialoguePortrait> callback, DialoguePortraitId Id, TObject loadedAsset);

		public void CancelLoading()
		{
			if (IsLoading && _cts != null)
			{
				_cts.Cancel();
				_cts.Dispose();
				_cts = null;
			}
		}
	}
}
