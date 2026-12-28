using System.Collections.Generic;
using System.Linq;
using Common.Utilities;
using PeepingHG2.Event;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using PeepingHG2.View;
using UnityEngine;

namespace PeepingHG2.Manager
{
	public class PPMonitorManager : PPMangerBase
	{
		private Dictionary<string, bool> m_MonitorStates = new Dictionary<string, bool>();

		public List<GameObject> FogOfWars = new List<GameObject>();

		private List<PPMonitorView> m_RegisteredViews = new List<PPMonitorView>();

		private List<PPMonitorCamera> m_RegisteredCameras = new List<PPMonitorCamera>();

		private string m_CurrentSingleViewTargetId;

		public PPMonitorRedDot RedDot { get; private set; }

		public PPMonitorView CurrentActiveMonitor { get; private set; }

		public MonitorViewMode CurrentViewMode { get; private set; }

		public event PPSimpleEvent OnMonitorSetup;

		public static PPMonitorManager Create(List<PPMonitoredAreaView> areas, List<PPMonitorView> views)
		{
			return new PPMonitorManager(areas, views);
		}

		private PPMonitorManager(List<PPMonitoredAreaView> areas, List<PPMonitorView> views)
		{
			if (areas != null)
			{
				foreach (PPMonitoredAreaView area in areas)
				{
					if (area.FogOfWar != null)
					{
						RegisterFog(area.FogOfWar);
					}
					if (area.MonitorCamera != null)
					{
						RegisterCamera(area.MonitorCamera);
					}
				}
			}
			if (views != null)
			{
				foreach (PPMonitorView view in views)
				{
					if (view != null)
					{
						view.Init();
						RegisterView(view);
					}
				}
			}
			Singleton<PPMainApplication>.Instance.StoryManager.OnConditionIdChanged += HandleConditionIdChanged;
			RedDot = new PPMonitorRedDot(this);
		}

		public void SetViewMode(MonitorViewMode mode, string targetId = null)
		{
			CurrentViewMode = mode;
			m_CurrentSingleViewTargetId = targetId;
			RefreshAllViews();
		}

		public override void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			m_MonitorStates.Clear();
			RedDot.Reload(data);
			if (data != null && data.Monitors != null)
			{
				foreach (SavedMonitorData monitor in data.Monitors)
				{
					m_MonitorStates[monitor.MonitorId] = monitor.HasSetUp;
				}
			}
			SetupDefaultMonitor("DoubleMirror");
			SetupDefaultMonitor("Rin_Curtain");
			CheckSpecialCameraCondition();
			RefreshAllViews();
			foreach (PPMonitorView registeredView in m_RegisteredViews)
			{
				if (GetMonitorSetupState(registeredView.ID))
				{
					Singleton<PPMainApplication>.Instance.StoryManager.AddCompletedConditionId("Monitor_" + registeredView.ID);
				}
			}
			finish?.Invoke();
		}

		private void RegisterFog(GameObject fog)
		{
			if (!FogOfWars.Contains(fog))
			{
				FogOfWars.Add(fog);
			}
		}

		private void RegisterView(PPMonitorView view)
		{
			if (!m_RegisteredViews.Contains(view))
			{
				m_RegisteredViews.Add(view);
				bool monitorSetupState = GetMonitorSetupState(view.ID);
				view.RefreshState(monitorSetupState, isInstallPointVisible: false);
			}
		}

		private void RegisterCamera(PPMonitorCamera camera)
		{
			if (!m_RegisteredCameras.Contains(camera))
			{
				m_RegisteredCameras.Add(camera);
			}
		}

		public bool IsInstallPointVisible()
		{
			PPGameDesignConfig pPGameDesignConfig = ((Singleton<PPSceneFinder>.Instance != null) ? Singleton<PPSceneFinder>.Instance.DesignConfig : null);
			if (pPGameDesignConfig == null)
			{
				return true;
			}
			string monitorInstallPointVisibleConditionId = pPGameDesignConfig.MonitorInstallPointVisibleConditionId;
			if (string.IsNullOrEmpty(monitorInstallPointVisibleConditionId))
			{
				return true;
			}
			return ((Singleton<PPMainApplication>.Instance != null) ? Singleton<PPMainApplication>.Instance.StoryManager : null)?.HasCompletedConditionId(monitorInstallPointVisibleConditionId) ?? false;
		}

		public bool GetMonitorSetupState(string id)
		{
			bool flag = false;
			if (m_MonitorStates.TryGetValue(id, out var value))
			{
				flag = value;
			}
			else
			{
				PPMonitorView pPMonitorView = m_RegisteredViews.FirstOrDefault((PPMonitorView v) => v.ID == id);
				flag = pPMonitorView != null && pPMonitorView.IsSetUpByDefault;
			}
			if (!flag)
			{
				return false;
			}
			switch (CurrentViewMode)
			{
			case MonitorViewMode.System:
			{
				PPMonitorView pPMonitorView2 = m_RegisteredViews.FirstOrDefault((PPMonitorView v) => v.ID == id);
				if (pPMonitorView2 != null && pPMonitorView2.IsForSingleViewOnly)
				{
					return false;
				}
				return true;
			}
			case MonitorViewMode.Single:
				return id == m_CurrentSingleViewTargetId;
			default:
				return true;
			}
		}

		public bool IsMonitorInstalled(string id)
		{
			if (m_MonitorStates.TryGetValue(id, out var value))
			{
				return value;
			}
			PPMonitorView pPMonitorView = m_RegisteredViews.FirstOrDefault((PPMonitorView v) => v.ID == id);
			if (pPMonitorView != null)
			{
				return pPMonitorView.IsSetUpByDefault;
			}
			return false;
		}

		public bool IsKnownMonitorId(string id)
		{
			return m_RegisteredViews.Any((PPMonitorView v) => v.ID == id && !v.IsForSingleViewOnly);
		}

		public IEnumerable<string> GetRedDotMonitorIds()
		{
			foreach (PPMonitorView registeredView in m_RegisteredViews)
			{
				if (!(registeredView == null) && !registeredView.IsForSingleViewOnly && IsMonitorInstalled(registeredView.ID))
				{
					yield return registeredView.ID;
				}
			}
		}

		public void SetupMonitor(string id)
		{
			if (!m_MonitorStates.ContainsKey(id))
			{
				m_MonitorStates.Add(id, value: true);
			}
			else
			{
				m_MonitorStates[id] = true;
			}
			PPMonitorView pPMonitorView = m_RegisteredViews.FirstOrDefault((PPMonitorView v) => v.ID == id);
			if (pPMonitorView != null)
			{
				pPMonitorView.RefreshState(isSetUp: true, IsInstallPointVisible());
			}
			Singleton<PPMainApplication>.Instance.StoryManager.AddCompletedConditionId("Monitor_" + id);
			OnMonitorSetup?.Invoke();
		}

		private void HandleConditionIdChanged()
		{
			CheckSpecialCameraCondition();
			RefreshAllViews();
		}

		private void CheckSpecialCameraCondition()
		{
			if (Singleton<PPMainApplication>.Instance.StoryManager.HasCompletedConditionId("has_hacked_pet_Camera") && !GetMonitorSetupState("Rin_PetCamera"))
			{
				SetupMonitor("Rin_PetCamera");
			}
		}

		public bool SelectMonitor(string id)
		{
			PPMonitorView pPMonitorView = m_RegisteredViews.FirstOrDefault((PPMonitorView v) => v.ID == id);
			if (pPMonitorView == null)
			{
				PPLog.Warning("Monitor with ID " + id + " not found.");
				return false;
			}
			if (CurrentActiveMonitor != null && CurrentActiveMonitor == pPMonitorView)
			{
				return false;
			}
			SwitchFocus(pPMonitorView, pPMonitorView.LocationType);
			return true;
		}

		private void SwitchFocus(PPMonitorView targetMonitor, MonitorLocationType targetLocation)
		{
			CurrentActiveMonitor = targetMonitor;
			foreach (PPMonitorCamera registeredCamera in m_RegisteredCameras)
			{
				if (registeredCamera.LocationType == targetLocation)
				{
					registeredCamera.Activate(isActive: true);
					Vector3 position = ((targetMonitor.FocusAnchor != null) ? targetMonitor.FocusAnchor.position : targetMonitor.transform.position);
					registeredCamera.WarpTo(position);
				}
				else
				{
					registeredCamera.Activate(isActive: false);
				}
			}
		}

		public void DeactivateAllCameras()
		{
			CurrentActiveMonitor = null;
			foreach (PPMonitorCamera registeredCamera in m_RegisteredCameras)
			{
				registeredCamera.Activate(isActive: false);
			}
		}

		public void ExitMonitorMode()
		{
			DeactivateAllCameras();
			foreach (GameObject fogOfWar in FogOfWars)
			{
				fogOfWar.SetActive(value: false);
			}
			SetViewMode(MonitorViewMode.World);
			m_MainApplication.SetMonitorModeActive(isActive: false);
		}

		private void RefreshAllViews()
		{
			bool isInstallPointVisible = IsInstallPointVisible();
			foreach (PPMonitorView registeredView in m_RegisteredViews)
			{
				bool monitorSetupState = GetMonitorSetupState(registeredView.ID);
				registeredView.RefreshState(monitorSetupState, isInstallPointVisible);
			}
		}

		public Dictionary<string, bool> GetSaveData()
		{
			return new Dictionary<string, bool>(m_MonitorStates);
		}

		private void SetupDefaultMonitor(string id)
		{
			if (!m_MonitorStates.ContainsKey(id))
			{
				m_MonitorStates.Add(id, value: true);
			}
		}
	}
}
