using System.Collections;
using Common.Utilities;
using LuXuan.PopupWindow;
using PeepingHG2.Character;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.View
{
	public class PPInstallableView : PPInteractableObjViewBase, IPPInstallableView
	{
		[Header("基本設定")]
		[SerializeField]
		private string m_ID;

		[SerializeField]
		[Tooltip("需求的物品 ID")]
		private string m_ItemID;

		[SerializeField]
		[Tooltip("對應劇情的 Condition ID")]
		private string m_ConditionID;

		[SerializeField]
		[Tooltip("不能互動的 Condition ID")]
		private string m_ConditionID_CannotInteract;

		[Header("獨白設定")]
		[SerializeField]
		[ParamLabel("安裝前")]
		[Tooltip("有道具時觸發的對話。安裝確認選項與安裝後台詞都由這個對話樹處理（選項接「安裝物件」節點）")]
		private string m_DialogueBeforeInstallation;

		[SerializeField]
		[ParamLabel("沒物品")]
		private string m_DialogueNoItem;

		[SerializeField]
		[ParamLabel("移除後")]
		private string m_DialogueAfterUninstall;

		[Header("視覺與動畫")]
		[SerializeField]
		private GameObject m_InstalledVisual;

		[SerializeField]
		private Animator m_Animator;

		[SerializeField]
		private string m_AnimationTriggerName = "Install";

		[SerializeField]
		private string m_AnimationTriggerName_Uninstall = "UnInstall";

		[SerializeField]
		[Tooltip("安裝後是否仍保持互動區域開啟 (用於安裝後的功能互動)")]
		protected bool m_StayInteractableAfterInstalled;

		public string ID => m_ID;

		public override void Init(CharacterView_Protagonist playerView, PPInteractableObjModel model, PPInteractableManager interactableManager)
		{
			base.Init(playerView, model, interactableManager);
			interactableManager.RegisterInstallable(this);
			StartCoroutine(RefreshStateRoutine(interactableManager));
		}

		protected virtual IEnumerator RefreshStateRoutine(PPInteractableManager interactableManager)
		{
			yield return null;
			bool isInstalled = interactableManager.IsInstalled(m_ID);
			if (m_CurrentStateView != null)
			{
				m_CurrentStateView.SetActive(active: false);
			}
			SetInstalled(isInstalled, playAnimation: false);
		}

		public virtual void SetInstalled(bool isInstalled, bool playAnimation)
		{
			if (m_InstalledVisual != null)
			{
				m_InstalledVisual.SetActive(isInstalled);
			}
			bool flag = !isInstalled || m_StayInteractableAfterInstalled;
			if (m_CurrentStateView != null)
			{
				m_CurrentStateView.SetActive(flag);
			}
			if (!flag && m_Model != null && m_InteractableManager != null)
			{
				m_InteractableManager.UnregisterInteractableObj(m_Model);
			}
			if (playAnimation && m_Animator != null)
			{
				if (isInstalled && !string.IsNullOrEmpty(m_AnimationTriggerName))
				{
					m_Animator.SetTrigger(m_AnimationTriggerName);
				}
				else if (!isInstalled && !string.IsNullOrEmpty(m_AnimationTriggerName_Uninstall))
				{
					m_Animator.SetTrigger(m_AnimationTriggerName_Uninstall);
				}
			}
		}

		public override void HandleInteract()
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			PPGameManager gameManager = instance.GameManager;
			if (instance.InteractableManager.IsInstalled(m_ID))
			{
				OnInteractAfterInstalled();
				return;
			}
			PPBagItemModel bagItemModel = gameManager.GetBagItemModel(m_ItemID);
			if (bagItemModel != null && bagItemModel.Number > 0)
			{
				if (!string.IsNullOrEmpty(m_DialogueBeforeInstallation))
				{
					instance.StartDialogue(m_DialogueBeforeInstallation);
				}
				else
				{
					PPLog.Error("[" + m_ID + "] 未設定「安裝前」對話，無法進入安裝流程。");
				}
			}
			else if (!string.IsNullOrEmpty(m_DialogueNoItem))
			{
				instance.StartDialogue(m_DialogueNoItem);
			}
		}

		public override void HandleTriggerEnter(Collider2D collision)
		{
			if (m_Model != null && m_InteractableManager != null)
			{
				m_InteractableManager.RegisterInteractableObj(m_Model);
			}
		}

		public override void HandleTriggerExit(Collider2D collision)
		{
			if (m_Model != null && m_InteractableManager != null)
			{
				m_InteractableManager.UnregisterInteractableObj(m_Model);
			}
		}

		public override void UpdateTriggerHighlight(bool highlight)
		{
			if (m_CurrentStateView != null)
			{
				m_CurrentStateView.UpdateTriggerHighlight(highlight);
			}
		}

		public override bool CheckStoryModelnMonitorMode()
		{
			return false;
		}

		protected virtual void OnInteractAfterInstalled()
		{
			if (string.IsNullOrEmpty(m_ConditionID_CannotInteract) || Singleton<PPMainApplication>.Instance.StoryManager.HasCompletedConditionId(m_ConditionID_CannotInteract))
			{
				ShowUninstallConfirmPopup();
			}
		}

		public void InstallByDialogue()
		{
			if (Singleton<PPMainApplication>.Instance.InteractableManager.IsInstalled(m_ID))
			{
				PPLog.Error("[" + m_ID + "] 安裝失敗：物件已經是安裝狀態。");
				return;
			}
			PPBagItemModel bagItemModel = Singleton<PPMainApplication>.Instance.GameManager.GetBagItemModel(m_ItemID);
			if (bagItemModel == null || bagItemModel.Number <= 0)
			{
				PPLog.Error("[" + m_ID + "] 安裝失敗：背包中沒有 " + m_ItemID + "。");
			}
			else
			{
				ExecuteInstallation();
			}
		}

		protected void ShowUninstallConfirmPopup()
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			LocalizedString uILocalizedString = PPExtension.GetUILocalizedString("pump_WindowTitle");
			LocalizedString uILocalizedString2 = PPExtension.GetUILocalizedString("pump_Uninstall");
			PopupWindowButtonSetting popupWindowButtonSetting = new PopupWindowButtonSetting(PPExtension.GetUILocalizedString("Confirm"), () =>
			{
				ExecuteUninstallation();
			});
			PopupWindowButtonSetting popupWindowButtonSetting2 = new PopupWindowButtonSetting(PPExtension.GetUILocalizedString("Cancel"), null);
			PopupWindowSetting_MutiOptions setting = new PopupWindowSetting_MutiOptions(uILocalizedString, uILocalizedString2, null, new PopupWindowButtonSetting[2] { popupWindowButtonSetting, popupWindowButtonSetting2 }, 1);
			instance.GlobalPopupWindowManager.Open(PopupWindowType.MutiOptions, setting);
		}

		protected virtual void ExecuteInstallation()
		{
			Singleton<PPMainApplication>.Instance.GameManager.RemoveItem(m_ItemID);
			if (!string.IsNullOrEmpty(m_ConditionID))
			{
				Singleton<PPMainApplication>.Instance.StoryManager.AddCompletedConditionId(m_ConditionID);
			}
			Singleton<PPMainApplication>.Instance.InteractableManager.SetInstalled(m_ID, isInstalled: true);
			SetInstalled(isInstalled: true, playAnimation: true);
		}

		protected virtual void ExecuteUninstallation()
		{
			Singleton<PPMainApplication>.Instance.GameManager.AddItem(m_ItemID);
			if (!string.IsNullOrEmpty(m_ConditionID))
			{
				Singleton<PPMainApplication>.Instance.StoryManager.RemoveCompletedConditionId(m_ConditionID);
			}
			Singleton<PPMainApplication>.Instance.InteractableManager.SetInstalled(m_ID, isInstalled: false);
			SetInstalled(isInstalled: false, playAnimation: true);
			if (!string.IsNullOrEmpty(m_DialogueAfterUninstall))
			{
				Singleton<PPMainApplication>.Instance.StartDialogue(m_DialogueAfterUninstall);
			}
		}
	}
}
