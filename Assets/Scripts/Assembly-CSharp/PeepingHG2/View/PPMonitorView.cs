using Common.Utilities;
using FMODUnity;
using LuXuan.PopupWindow;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.View
{
	public class PPMonitorView : MonoBehaviour, IPPInteractableObjStateViewDelegate
	{
		[SerializeField]
		private string m_ID;

		[SerializeField]
		private MonitorLocationType m_LocationType;

		[SerializeField]
		private bool m_IsSetUpByDefault;

		[SerializeField]
		private bool m_IsForSingleViewOnly;

		[Tooltip("此鏡位吃哪一種監視器道具（嚴格對應）")]
		[SerializeField]
		private PPMonitorType m_MonitorType;

		public Transform FocusAnchor;

		[SerializeField]
		private GameObject m_ActiveStateObj;

		[Header("Interaction")]
		[SerializeField]
		private PPInteractableObjStateView m_InteractStateView;

		[Tooltip("安裝前顯示的預覽 icon，Init 時會換成對應道具的 Img")]
		[SerializeField]
		private SpriteRenderer m_PreviewIcon;

		[Tooltip("安裝完成當下播的音效（Standard/Advanced 共用一顆）")]
		[SerializeField]
		private EventReference m_SetupSFX;

		public string ID => m_ID;

		public MonitorLocationType LocationType => m_LocationType;

		public bool IsSetUpByDefault => m_IsSetUpByDefault;

		public bool IsForSingleViewOnly => m_IsForSingleViewOnly;

		public PPMonitorType MonitorType => m_MonitorType;

		public string RequiredItemId => PPConst.GetMonitorItemId(m_MonitorType);

		private bool HasNoInstallPoint => m_ID == "Rin_PetCamera";

		public bool IsAllowedToInteractWhenUncontrollable => false;

		public void Init()
		{
			if (m_ID == "Rin_PetCamera")
			{
				if (m_InteractStateView != null)
				{
					m_InteractStateView.SetActive(active: false);
				}
				return;
			}
			if (m_InteractStateView != null && Singleton<PPSceneFinder>.Instance != null)
			{
				m_InteractStateView.Init(this, Singleton<PPSceneFinder>.Instance.PlayerView);
			}
			RefreshPreviewIcon();
		}

		private void RefreshPreviewIcon()
		{
			if (!(m_PreviewIcon == null) && !(Singleton<PPMainApplication>.Instance == null))
			{
				PPItemModel itemModel = Singleton<PPMainApplication>.Instance.GameManager.GetItemModel(RequiredItemId);
				if (itemModel != null && itemModel.Img != null)
				{
					m_PreviewIcon.sprite = itemModel.Img;
				}
			}
		}

		public void RefreshState(bool isSetUp, bool isInstallPointVisible)
		{
			if (m_ActiveStateObj != null)
			{
				m_ActiveStateObj.SetActive(isSetUp);
			}
			if (m_InteractStateView != null)
			{
				bool flag = (!isSetUp & isInstallPointVisible) && !HasNoInstallPoint;
				if (m_InteractStateView.gameObject.activeSelf != flag)
				{
					m_InteractStateView.SetActive(flag);
				}
			}
		}

		public void Interact()
		{
			if (!Singleton<PPMainApplication>.Instance.MonitorManager.IsInstallPointVisible())
			{
				return;
			}
			PPGameManager gameManager = Singleton<PPMainApplication>.Instance.GameManager;
			PPBagItemModel monitorItem = gameManager.GetBagItemModel(RequiredItemId);
			bool num = monitorItem != null && monitorItem.Number > 0;
			bool flag = m_MonitorType == PPMonitorType.Advanced;
			if (num)
			{
				LocalizedString uILocalizedString = PPExtension.GetUILocalizedString("Computer_Monitor");
				LocalizedString uILocalizedString2 = PPExtension.GetUILocalizedString(flag ? "Monitor_Setup_Advanced" : "Monitor_Setup");
				PopupWindowButtonSetting popupWindowButtonSetting = new PopupWindowButtonSetting(PPExtension.GetUILocalizedString("Confirm"), () =>
				{
					monitorItem.AddNumber(-1);
					Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(m_SetupSFX, transform.position);
					Singleton<PPMainApplication>.Instance.MonitorManager.SetupMonitor(m_ID);
				});
				PopupWindowButtonSetting popupWindowButtonSetting2 = new PopupWindowButtonSetting(PPExtension.GetUILocalizedString("Cancel"), null);
				PopupWindowSetting_MutiOptions setting = new PopupWindowSetting_MutiOptions(uILocalizedString, uILocalizedString2, null, new PopupWindowButtonSetting[2] { popupWindowButtonSetting, popupWindowButtonSetting2 }, 1);
				Singleton<PPMainApplication>.Instance.GlobalPopupWindowManager.Open(PopupWindowType.MutiOptions, setting);
			}
			else
			{
				LocalizedString uILocalizedString3 = PPExtension.GetUILocalizedString("Computer_Monitor");
				LocalizedString uILocalizedString4 = PPExtension.GetUILocalizedString(flag ? "Monitor_NoCamera_Advanced" : "Monitor_NoCamera");
				PopupWindowButtonSetting popupWindowButtonSetting3 = new PopupWindowButtonSetting(PPExtension.GetUILocalizedString("Confirm"), null);
				PopupWindowSetting_MutiOptions setting2 = new PopupWindowSetting_MutiOptions(uILocalizedString3, uILocalizedString4, null, new PopupWindowButtonSetting[1] { popupWindowButtonSetting3 }, 0);
				Singleton<PPMainApplication>.Instance.GlobalPopupWindowManager.Open(PopupWindowType.MutiOptions, setting2);
			}
		}

		public void HandleInteract()
		{
			Interact();
		}

		public void HandleTriggerEnter(Collider2D collision)
		{
		}

		public void HandleTriggerExit(Collider2D collision)
		{
		}

		public bool CheckStoryModelnMonitorMode()
		{
			return false;
		}
	}
}
