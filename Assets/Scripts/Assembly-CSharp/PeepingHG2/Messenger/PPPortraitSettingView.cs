using System.Collections.Generic;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.Messenger
{
	public class PPPortraitSettingView : CanvasOpenClose, IPPPPPortraitItemViewDelegate
	{
		[SerializeField]
		private GameObject m_FirstFocusWhenInteractable;

		[SerializeField]
		private Transform _portraitListContainer;

		[SerializeField]
		private PPPortraitItemView _selectablePortraitItemPrefab;

		private PPMessengerManager _messengerManager;

		private PPPortraitDatabase _portraitDatabase;

		private List<PPPortraitItemView> _itemInstances = new List<PPPortraitItemView>();

		public override GameObject FirstFocusWhenInteractable => m_FirstFocusWhenInteractable;

		public override void Initialize(IUILayerManager uILayerManager)
		{
			base.Initialize(uILayerManager);
			_messengerManager = Singleton<PPMainApplication>.Instance.MessengerManager;
			_portraitDatabase = _messengerManager.UserProfileModel.PortraitDatabase;
		}

		protected override void OnBeforeOpened()
		{
			base.OnBeforeOpened();
			LoadDataAsync().Forget();
		}

		public async UniTask LoadDataAsync()
		{
			RefreshPortraitList();
			await UniTask.Yield();
			_canvasGroup.DOFade(1f, 0.3f).ToUniTask().Forget();
		}

		public override void OnCancel()
		{
			Close();
			ClearPortraitList();
			Object.Destroy(gameObject);
		}

		private void RefreshPortraitList()
		{
			ClearPortraitList();
			if (_portraitDatabase == null || _portraitDatabase.Portraits == null || _portraitDatabase.Portraits.Count == 0)
			{
				PPLog.Error("PPPortraitDatabase is not assigned or is empty.");
				return;
			}
			string portraitId = _messengerManager.UserProfileModel.PortraitId;
			foreach (PPPortraitData portrait in _portraitDatabase.Portraits)
			{
				PPPortraitItemView pPPortraitItemView = Object.Instantiate(_selectablePortraitItemPrefab, _portraitListContainer);
				bool isSelected = portrait.Id == portraitId;
				pPPortraitItemView.Init(portrait.Id, this, isSelected);
				_itemInstances.Add(pPPortraitItemView);
			}
		}

		private void ClearPortraitList()
		{
			foreach (PPPortraitItemView itemInstance in _itemInstances)
			{
				if (itemInstance != null)
				{
					Object.Destroy(itemInstance.gameObject);
				}
			}
			_itemInstances.Clear();
		}

		void IPPPPPortraitItemViewDelegate.OnItemClicked(string portraitId)
		{
			_messengerManager.UpdatePortraitId(portraitId);
		}

		public void HandleOnCloseClick()
		{
			OnCancel();
		}
	}
}
