using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPAccessControlView : CanvasOpenClose, IPPAccessControlView_LoginDelegate, IPPAccessControlView_ListDelegate
	{
		[SerializeField]
		private GameObject m_FirstFocusWhenInteractable;

		[SerializeField]
		private PPAccessControlView_Login m_LoginView;

		[SerializeField]
		private PPAccessControlView_List m_ListView;

		[SerializeField]
		private PPAccessControlView_Setting m_SettingView;

		[Tooltip("登入成功（看到門禁清單）時發的條件")]
		[SerializeField]
		private string m_ConditionId_LoginSuccess = "has_checked_secret_gate";

		public override GameObject FirstFocusWhenInteractable => m_FirstFocusWhenInteractable;

		public override void Initialize(IUILayerManager uILayerManager)
		{
			base.Initialize(uILayerManager);
			m_LoginView.Init(this);
			m_ListView.Init(this);
			m_SettingView.Initialize();
			m_LoginView.gameObject.SetActive(value: true);
			m_ListView.gameObject.SetActive(value: false);
			m_SettingView.gameObject.SetActive(value: false);
			PPGameDesignConfig pPGameDesignConfig = ((Singleton<PPSceneFinder>.Instance != null) ? Singleton<PPSceneFinder>.Instance.DesignConfig : null);
			if (pPGameDesignConfig != null && pPGameDesignConfig.SkipComputerLoginAfterSuccess && !string.IsNullOrEmpty(m_ConditionId_LoginSuccess) && Singleton<PPMainApplication>.Instance.StoryManager.HasCompletedConditionId(m_ConditionId_LoginSuccess))
			{
				ShowMainView();
			}
		}

		public override void OnCancel()
		{
			Close();
			Object.Destroy(gameObject);
		}

		void IPPAccessControlView_LoginDelegate.OnLoginSuccess()
		{
			if (!string.IsNullOrEmpty(m_ConditionId_LoginSuccess))
			{
				Singleton<PPMainApplication>.Instance.StoryManager.AddCompletedConditionId(m_ConditionId_LoginSuccess);
			}
			ShowMainView();
		}

		private void ShowMainView()
		{
			m_LoginView.gameObject.SetActive(value: false);
			m_ListView.gameObject.SetActive(value: true);
			m_ListView.UpdateView();
			m_SettingView.gameObject.SetActive(value: true);
			m_SettingView.UpdateView();
		}

		void IPPAccessControlView_LoginDelegate.OnCancel()
		{
			OnCancel();
		}

		void IPPAccessControlView_ListDelegate.OnSettingButtonClicked()
		{
		}
	}
}
