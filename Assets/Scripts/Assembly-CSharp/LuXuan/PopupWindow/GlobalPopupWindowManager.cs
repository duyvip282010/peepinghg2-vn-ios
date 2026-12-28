using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using LuXuan.AssetManagement;
using LuXuan.UI;
using UnityEngine;

namespace LuXuan.PopupWindow
{
	public sealed class GlobalPopupWindowManager : IGlobalPopupWindowManager, IDisposable
	{
		private readonly IAssetService _assetService;

		private readonly IList<GameObject> _popupWindowPrefabs;

		private readonly Dictionary<PopupWindowType, PopupWindow> _popupWindows = new Dictionary<PopupWindowType, PopupWindow>();

		private const string AssetLabel = "PopupWindow";

		private const string ParentName = "PopupWindows";

		public PopupWindow CurrentPopupWindow { get; private set; }

		public PopupWindowType CurrentWindowType { get; private set; }

		public bool IsOpened
		{
			get
			{
				if (CurrentPopupWindow != null)
				{
					return CurrentPopupWindow.IsOpened;
				}
				return false;
			}
		}

		public GlobalPopupWindowManager(IAssetService assetService, IUILayerManager uILayerManager)
		{
			_assetService = assetService;
			_popupWindowPrefabs = InstantiatePopupWindows(_assetService, uILayerManager);
		}

		private IList<GameObject> InstantiatePopupWindows(IAssetService assetService, IUILayerManager uILayerManager)
		{
			GameObject gameObject = new GameObject("PopupWindows");
			UnityEngine.Object.DontDestroyOnLoad(gameObject);
			string[] assetKeys = new string[1] { "PopupWindow" };
			IList<GameObject> list = assetService.LoadAssetsSync<GameObject>(assetKeys);
			foreach (GameObject item in list)
			{
				GameObject gameObject2 = UnityEngine.Object.Instantiate(item, gameObject.transform);
				gameObject2.name = item.name;
				if (gameObject2.TryGetComponent<PopupWindow>(out var component))
				{
					PopupWindowType type = component.Type;
					if (_popupWindows.ContainsKey(type))
					{
						throw new Exception($"[PopupWindowManager] 已經有相同的彈跳視窗編號：{type}，請檢查是否兩個彈跳視窗設置到同一種類！");
					}
					component.Initialize(uILayerManager);
					_popupWindows.Add(type, component);
				}
			}
			return list;
		}

		public void Dispose()
		{
			_assetService.ReleaseAsset(_popupWindowPrefabs);
		}

		public void Open(PopupWindowType windowType, PopupWindowSetting setting)
		{
			OpenAsync(windowType, setting).Forget();
		}

		public UniTask OpenAsync(PopupWindowType windowType, PopupWindowSetting setting)
		{
			CurrentWindowType = windowType;
			CurrentPopupWindow = _popupWindows[windowType];
			CurrentPopupWindow.SetSetting(setting);
			return CurrentPopupWindow.OpenAsync(instant: false);
		}

		public void Close()
		{
			CloseAsync().Forget();
		}

		public async UniTask CloseAsync()
		{
			if (CurrentPopupWindow == null)
			{
				throw new Exception("[PopupWindowManager.Close] 沒有開啟任何彈跳視窗，無法關閉。");
			}
			if (CurrentPopupWindow.IsOpened)
			{
				await CurrentPopupWindow.CloseAsync(instant: false);
				CurrentPopupWindow = null;
				CurrentWindowType = PopupWindowType.None;
			}
		}
	}
}
