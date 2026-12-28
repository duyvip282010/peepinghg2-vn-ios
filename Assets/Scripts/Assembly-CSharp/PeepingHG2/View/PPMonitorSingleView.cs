using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMonitorSingleView : PPPageViewBase
	{
		[SerializeField]
		private GameObject m_CloseButton;

		private PPMonitorManager m_MonitorManager;

		private PPSimpleEvent m_OnClose;

		private PPInteractableManager m_InteractableManager;

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
			m_FirstFocusWhenInteractable = m_CloseButton;
			m_InteractableManager = Singleton<PPMainApplication>.Instance.InteractableManager;
		}

		public void UpdateView(string monitorId, PPSimpleEvent onClose = null)
		{
			m_MonitorManager = Singleton<PPMainApplication>.Instance.MonitorManager;
			m_OnClose = onClose;
			Singleton<PPMainApplication>.Instance.SetMonitorModeActive(isActive: true);
			foreach (GameObject fogOfWar in m_MonitorManager.FogOfWars)
			{
				fogOfWar.SetActive(value: true);
			}
			if (monitorId == "DoubleMirror")
			{
				Singleton<PPSceneFinder>.Instance.Tunnnel_FogOfWar_AC.Play("Show", 0, 0f);
			}
			m_MonitorManager.SetViewMode(MonitorViewMode.Single, monitorId);
			m_MonitorManager.SelectMonitor(monitorId);
		}

		public override void OnCancel()
		{
			if (!m_InteractableManager.HasDialogueStarted)
			{
				CloseInternal();
			}
		}

		public void ForceClose()
		{
			CloseInternal();
		}

		private void CloseInternal()
		{
			m_MonitorManager.ExitMonitorMode();
			Singleton<PPSceneFinder>.Instance.Tunnnel_FogOfWar_AC.Play("Close", 0, 0f);
			m_OnClose?.Invoke();
			base.OnCancel();
		}
	}
}
