using Common.Utilities;
using Cysharp.Threading.Tasks;
using LuXuan.DialogueSystem;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Messenger;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPPageView_Computer : PPPageViewBase
	{
		[ParamLabel("電腦主人")]
		[SerializeField]
		private DialogueActorId _ownerID;

		[ParamLabel("監視器啟用condition ID")]
		[SerializeField]
		private string eventID_UnlockMonitor;

		[ParamLabel("寵物監視器啟用事件ID")]
		[SerializeField]
		private string eventID_UnlockPetMonitor;

		[Space]
		[Header("按鈕")]
		[ParamLabel("業績")]
		[SerializeField]
		private LButton m_Performance_Btn;

		[ParamLabel("聊天室")]
		[SerializeField]
		private LButton m_Messenger_Btn;

		[ParamLabel("瀏覽器")]
		[SerializeField]
		private LButton m_Browser_Btn;

		[ParamLabel("監控系統")]
		[SerializeField]
		private LButton m_Monitor_Btn;

		[ParamLabel("寵物監視器")]
		[SerializeField]
		private LButton m_PetMonitor_Btn;

		[Space]
		[Header("頁面")]
		[ParamLabel("業績系統")]
		[SerializeField]
		private GameObject _taskSystemView;

		[ParamLabel("聊天室")]
		[SerializeField]
		private GameObject _messengerView;

		[ParamLabel("瀏覽器")]
		[SerializeField]
		private GameObject _browserView;

		[ParamLabel("監視系統")]
		[SerializeField]
		private GameObject _monitorSysemView;

		[ParamLabel("寵物攝影機")]
		[SerializeField]
		private GameObject _petCameraView;

		[ParamLabel("子視窗生成位置")]
		[Tooltip("留空＝生在頁面 root。指定時要放在 root 最後一個子物件（子頁沒有自己的 Canvas，靠階層順序蓋過桌面）。監視系統固定生在 root。")]
		[SerializeField]
		private RectTransform m_SubViewRoot;

		[Space]
		[Header("紅點")]
		[ParamLabel("寵物監視器未觀看紅點")]
		[SerializeField]
		private GameObject m_PetMonitor_UnreadMark;

		private PPPetCameraManager m_PetCameraManager;

		private bool m_IsRoomComputer;

		private bool m_HasNotifiedClosed;

		protected override bool LocksPlayerControl => true;

		public void SetIsRoomComputer(bool isRoomComputer)
		{
			m_IsRoomComputer = isRoomComputer;
		}

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
		}

		public void UpdateView()
		{
			_ = Singleton<PPMainApplication>.Instance.GameManager.CurrentWorkState;
			if (!Singleton<PPMainApplication>.Instance.StoryManager.HasCompletedConditionId(eventID_UnlockPetMonitor))
			{
				m_PetMonitor_Btn.gameObject.SetActive(value: false);
			}
			if (!Singleton<PPMainApplication>.Instance.StoryManager.HasCompletedConditionId(eventID_UnlockMonitor))
			{
				m_Monitor_Btn.gameObject.SetActive(value: false);
			}
			m_PetCameraManager = Singleton<PPMainApplication>.Instance.PetCameraManager;
			if (m_PetCameraManager != null)
			{
				m_PetCameraManager.OnUnreadStatusChanged -= UpdatePetMonitorUnreadMark;
				m_PetCameraManager.OnUnreadStatusChanged += UpdatePetMonitorUnreadMark;
			}
			UpdatePetMonitorUnreadMark();
		}

		private void UpdatePetMonitorUnreadMark()
		{
			if (m_PetMonitor_UnreadMark != null)
			{
				m_PetMonitor_UnreadMark.SetActive(m_PetCameraManager != null && m_PetCameraManager.HasUnwatchedVideos);
			}
		}

		protected override void OnDestroy()
		{
			if (m_PetCameraManager != null)
			{
				m_PetCameraManager.OnUnreadStatusChanged -= UpdatePetMonitorUnreadMark;
			}
			base.OnDestroy();
		}

		public override void OnCancel()
		{
			base.OnCancel();
			if (!m_HasNotifiedClosed)
			{
				m_HasNotifiedClosed = true;
				string ownerId = (string.IsNullOrEmpty(_ownerID.Id) ? "Protagonist" : _ownerID.Id);
				Singleton<PPMainApplication>.Instance?.InteractableManager?.HandleComputerClosed(ownerId, m_IsRoomComputer);
			}
		}

		public void HandleOnPerformanceClick()
		{
			PPTaskSystemView pPTaskSystemView = CreateCanvasView<PPTaskSystemView>(_taskSystemView);
			pPTaskSystemView.UpdateView().Forget();
			pPTaskSystemView.Open();
			PPMenu.Instance?.TryShowTutorial("performance");
		}

		public void HandleOnMessengerClick()
		{
			PPMessengerView pPMessengerView = CreateCanvasView<PPMessengerView>(_messengerView);
			pPMessengerView.UpdateView(_ownerID);
			pPMessengerView.Open();
			PPMenu.Instance?.TryShowTutorial("messenger");
		}

		public void HandleOnBrowserClick()
		{
			CreateCanvasView<PPBrowserView>(_browserView).Open();
			PPMenu.Instance?.TryShowTutorial("browser");
		}

		public void HandleOnCloseClick()
		{
			OnCancel();
		}

		public void HandleOnMonitorClick()
		{
			PPMonitorSystemView pPMonitorSystemView = CreateCanvasView<PPMonitorSystemView>(_monitorSysemView, transform);
			pPMonitorSystemView.UpdateView();
			if (_canvasGroup != null)
			{
				_canvasGroup.alpha = 0f;
			}
			pPMonitorSystemView.AfterClosed += () =>
			{
				if (_canvasGroup != null)
				{
					_canvasGroup.alpha = 1f;
				}
			};
			pPMonitorSystemView.Open();
		}

		public void HandleOnPetMonitorClick()
		{
			if (_petCameraView == null)
			{
				PPLog.Warning("[PPPageView_Computer] 沒有指定寵物攝影機頁面 prefab。", this);
				return;
			}
			PPPetCameraView pPPetCameraView = CreateCanvasView<PPPetCameraView>(_petCameraView);
			if (pPPetCameraView != null)
			{
				pPPetCameraView.UpdateView();
				pPPetCameraView.Open();
			}
		}

		public void HandleFinishMsg()
		{
			OnCancel();
		}

		private T CreateCanvasView<T>(GameObject prefab) where T : CanvasOpenClose
		{
			return CreateCanvasView<T>(prefab, (m_SubViewRoot != null) ? m_SubViewRoot : transform);
		}

		private T CreateCanvasView<T>(GameObject prefab, Transform parent) where T : CanvasOpenClose
		{
			GameObject gameObject = Object.Instantiate(prefab, parent);
			if (!gameObject.TryGetComponent<T>(out var component))
			{
				PPLog.Error("[PPPageView_Computer] Prefab " + prefab.name + " does not contain required component " + typeof(T).Name + ".", prefab);
				Object.Destroy(gameObject);
				return null;
			}
			component.Initialize(_uILayerManager);
			return component;
		}
	}
}
