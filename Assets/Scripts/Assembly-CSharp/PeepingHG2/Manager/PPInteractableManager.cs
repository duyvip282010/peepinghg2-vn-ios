using System;
using System.Collections.Generic;
using System.Linq;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using PeepingHG2.Character;
using PeepingHG2.Event;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using PeepingHG2.View;
using UnityEngine;

namespace PeepingHG2.Manager
{
	public class PPInteractableManager : PPMangerBase
	{
		private PPSceneFinder m_SceneFinder;

		private CharacterView_Protagonist m_PlayerView;

		private Dictionary<string, PPInteractableObjModel> m_InteractableObjDic = new Dictionary<string, PPInteractableObjModel>();

		private Dictionary<PPLocationType, PPLocationModel> m_LocationDic = new Dictionary<PPLocationType, PPLocationModel>();

		private Dictionary<PPLocationType, PPCamera> m_CameraDic = new Dictionary<PPLocationType, PPCamera>();

		private List<PPInteractableObjModel> m_CanInteractObjList = new List<PPInteractableObjModel>();

		private List<PPInteractableObjView_LocationBased> m_LocationBasedViews = new List<PPInteractableObjView_LocationBased>();

		private Dictionary<string, IPPInstallableView> m_InstallableViewDic = new Dictionary<string, IPPInstallableView>();

		private HashSet<string> m_InstalledObjectIds = new HashSet<string>();

		private HashSet<string> m_RemovedWaypointTokenKeys = new HashSet<string>();

		private Dictionary<string, List<string>> m_PosTagsByActor = new Dictionary<string, List<string>>();

		private PPAccessControlModel m_AccessControlModel;

		public PPSimpleEvent OnWaypointTokenRemoved;

		public PPSimpleEvent OnInstallableUpdated;

		public PPSimpleEvent OnDialogueStarted;

		public PPSimpleEvent OnDialogueEnded;

		private bool isPlayerControllable = true;

		private bool hasDialogueStarted;

		private bool isSittingAtComputer;

		private bool isComputerPageOpen;

		private bool isMonitorActive;

		public PPAccessControlModel AccessControlModel => m_AccessControlModel;

		public bool HasDialogueStarted => hasDialogueStarted;

		public bool IsComputerPageOpen => isComputerPageOpen;

		public static PPInteractableManager Create(PPSceneFinder sceneFinder)
		{
			return new PPInteractableManager(sceneFinder);
		}

		private PPInteractableManager(PPSceneFinder sceneFinder)
		{
			m_SceneFinder = sceneFinder;
			m_InteractableObjDic = new Dictionary<string, PPInteractableObjModel>();
			m_LocationDic = new Dictionary<PPLocationType, PPLocationModel>();
			m_CameraDic = new Dictionary<PPLocationType, PPCamera>();
			m_CanInteractObjList = new List<PPInteractableObjModel>();
			m_PlayerView = sceneFinder.PlayerView;
			isPlayerControllable = true;
			hasDialogueStarted = false;
			isSittingAtComputer = false;
			isComputerPageOpen = false;
			isMonitorActive = false;
			m_AccessControlModel = PPAccessControlModel.Create(sceneFinder.AccessControlMeta);
			for (int i = 0; i < sceneFinder.Locations.Count; i++)
			{
				PPLocationType locationType = sceneFinder.Locations[i].LocationType;
				PPInteractableLocation pPInteractableLocation = sceneFinder.Locations[i];
				pPInteractableLocation.Init(m_PlayerView);
				pPInteractableLocation.SetExtraCameraActive(active: false);
				m_LocationDic.Add(locationType, new PPLocationModel(locationType, locationType.ToString(), pPInteractableLocation));
				PPCamera camera = pPInteractableLocation.Camera;
				camera.Init(GetLocationModel(locationType));
				m_CameraDic.Add(locationType, camera);
			}
			List<PPInteractableObjViewBase> list = new List<PPInteractableObjViewBase>();
			list.AddRange(sceneFinder.InteractableCharacters);
			foreach (PPInteractableLocation location in sceneFinder.Locations)
			{
				list.AddRange(location.InteractableObjects);
			}
			foreach (PPInteractableLocation location2 in sceneFinder.Locations)
			{
				list.AddRange(location2.WaypointInteractableObjects);
			}
			foreach (PPInteractableObjViewBase item2 in list)
			{
				PPInteractableObjModel pPInteractableObjModel = new PPInteractableObjModel(item2);
				item2.Init(m_PlayerView, pPInteractableObjModel, this);
				if (item2 is PPInteractableObjView_LocationBased item)
				{
					m_LocationBasedViews.Add(item);
				}
				if (!string.IsNullOrEmpty(pPInteractableObjModel.Id))
				{
					if (m_InteractableObjDic.ContainsKey(pPInteractableObjModel.Id))
					{
						PPLog.Warning("重複的互動物件 id: " + pPInteractableObjModel.Id + " 物件是 " + pPInteractableObjModel.View.name);
					}
					else
					{
						m_InteractableObjDic.Add(pPInteractableObjModel.Id, pPInteractableObjModel);
					}
				}
			}
			m_LocationDic.Add(PPLocationType.FixedObject, new PPLocationModel(PPLocationType.FixedObject, PPLocationType.FixedObject.ToString(), null));
			if (sceneFinder.Installables == null)
			{
				return;
			}
			foreach (PPInstallableView installable in sceneFinder.Installables)
			{
				if (installable != null)
				{
					installable.Init(m_PlayerView, new PPInteractableObjModel(installable), this);
				}
			}
		}

		public void StopPlayerSearchPath()
		{
			m_PlayerView.StopMove();
		}

		public void SetDialogueStarted(bool started)
		{
			hasDialogueStarted = started;
			UpdatePlayerControllable();
			if (hasDialogueStarted)
			{
				OnDialogueStarted?.Invoke();
				return;
			}
			OnDialogueEnded?.Invoke();
			UpdateCanInteractObjListHighlight();
		}

		public void SetPlayerControllable(bool controllable)
		{
			isPlayerControllable = controllable;
			UpdatePlayerControllable();
		}

		public void SetSittingAtComputer(bool sitting)
		{
			isSittingAtComputer = sitting;
			UpdatePlayerControllable();
		}

		public void SetComputerPageOpen(bool open)
		{
			isComputerPageOpen = open;
			UpdatePlayerControllable();
		}

		public void HandleComputerClosed(string ownerId, bool isRoomComputer)
		{
			m_PlayerView.StandUp();
			if (string.IsNullOrEmpty(ownerId))
			{
				PPLog.Warning("[Computer] 電腦頁的 _ownerID 空白，組不出關閉 trigger id，請檢查 prefab");
			}
			else if (!m_MainApplication.IsDialogueRunning)
			{
				SetSittingAtComputer(sitting: true);
				TriggerComputerClosedStoryNextFrame(PPConst.ComputerClosedTriggerId(ownerId, isRoomComputer)).Forget();
			}
		}

		private async UniTaskVoid TriggerComputerClosedStoryNextFrame(string triggerId)
		{
			await UniTask.Yield(PlayerLoopTiming.Update);
			if (!(Singleton<PPMainApplication>.Instance == null))
			{
				if (!m_MainApplication.IsDialogueRunning)
				{
					m_MainApplication.TriggerStoryByTriggerId(triggerId);
				}
				SetSittingAtComputer(sitting: false);
			}
		}

		public void SetMonitorActive(bool active)
		{
			isMonitorActive = active;
			UpdatePlayerControllable();
		}

		private void UpdatePlayerControllable()
		{
			bool controllable = !hasDialogueStarted && isPlayerControllable && !isSittingAtComputer && !isComputerPageOpen && !isMonitorActive;
			m_PlayerView.SetControllable(controllable);
		}

		public void SetProtagonistDirection(CharacterView_Protagonist.ProtagonistFacingDirection direction)
		{
			m_PlayerView.SetFacingDirection(direction);
		}

		public PPInteractableObjModel GetInteractableObjModel(string id)
		{
			if (!m_InteractableObjDic.TryGetValue(id, out var value))
			{
				return null;
			}
			return value;
		}

		public PPLocationModel GetLocationModel(PPLocationType locationType)
		{
			if (!m_LocationDic.TryGetValue(locationType, out var value))
			{
				return null;
			}
			return value;
		}

		public void UpdateCharacterSetting(PPCharacterTimeOfDaySettingModel timeOfDaySettingModel)
		{
			foreach (PPCharacterPositionSettingModel positionSetting in timeOfDaySettingModel.PositionSettings)
			{
				string actorId = positionSetting.ActorId;
				PPLocationType locationType = positionSetting.LocationType;
				Vector2 position = positionSetting.Position;
				string state = positionSetting.State;
				if (IsPositionSettingConditionMet(positionSetting))
				{
					ApplyCharacterPosition(actorId, locationType, position, state);
					m_PosTagsByActor[actorId] = positionSetting.PosTags;
				}
			}
		}

		public bool HasPosTag(string posTag)
		{
			foreach (List<string> value in m_PosTagsByActor.Values)
			{
				if (value == null)
				{
					continue;
				}
				foreach (string item in value)
				{
					if (string.Equals(item, posTag, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
			return false;
		}

		public void ClearPosTags(string actorId)
		{
			if (!string.IsNullOrEmpty(actorId))
			{
				m_PosTagsByActor.Remove(actorId);
			}
		}

		public bool IsPositionSettingConditionMet(PPCharacterPositionSettingModel model)
		{
			if (model.ConditionIds.Count > 0 && !m_MainApplication.StoryManager.AreAllConditionsMet(model.ConditionIds))
			{
				return false;
			}
			if (model.NeedKeyIds.Count > 0 && !model.NeedKeyIds.All((string id) => m_MainApplication.KeywordManager.HasCompletedKeyId(id)))
			{
				return false;
			}
			if (model.ItemIds.Count > 0 && !model.ItemIds.All((string id) => m_MainApplication.GameManager.HasItemInBag(id)))
			{
				return false;
			}
			if (model.SkipConditionIds.Count > 0 && m_MainApplication.StoryManager.AreAllConditionsMet(model.SkipConditionIds))
			{
				return false;
			}
			if (model.SkipItemIds.Count > 0 && model.SkipItemIds.All((string id) => m_MainApplication.GameManager.HasItemInBag(id)))
			{
				return false;
			}
			return true;
		}

		public void UpdateProtagonistPosition(PPLocationType locationType, Vector2 localPosition, string state = "idle")
		{
			m_PlayerView.StandUp();
			UpdateCharacterPosition("Protagonist", locationType, localPosition, state);
		}

		public void ShowProtagonist(string state = "idle")
		{
			PPInteractableObjModel interactableObjModel = GetInteractableObjModel("Protagonist");
			if (interactableObjModel == null)
			{
				PPLog.Error("[PPInteractableManager] ShowProtagonist Failed: 找不到 Protagonist 的 model");
			}
			else
			{
				interactableObjModel.UpdateModel(m_PlayerView.transform.position, state, m_GameManager.GameModel.CurrentLocationType);
			}
		}

		public void UpdateCharacterPosition(string actorId, PPLocationType locationType, Vector2 localPosition, string state = "idle")
		{
			ClearPosTags(actorId);
			ApplyCharacterPosition(actorId, locationType, localPosition, state);
		}

		private void ApplyCharacterPosition(string actorId, PPLocationType locationType, Vector2 localPosition, string state)
		{
			PPInteractableObjModel interactableObjModel = GetInteractableObjModel(actorId);
			if (interactableObjModel == null)
			{
				return;
			}
			if (!locationType.IsShow())
			{
				interactableObjModel.UpdateModelToHide();
				return;
			}
			PPLocationModel locationModel = GetLocationModel(locationType);
			if (locationModel == null)
			{
				PPLog.Warning($"更新角色 {actorId} 的位置到 {locationType} 失敗，找不到 {locationType} 的 model，請檢查場景設定");
				interactableObjModel.UpdateModelToHide();
			}
			else
			{
				Vector2 position = locationModel.Position + localPosition;
				interactableObjModel.UpdateModel(position, state, locationType);
			}
		}

		public bool HandleInteract(string triggerId)
		{
			return m_MainApplication.TriggerStoryByTriggerId(triggerId);
		}

		private PPInteractableObjModel GetClosestInteractableObj()
		{
			if (m_CanInteractObjList.Count == 0)
			{
				return null;
			}
			Vector2 playerPos = m_PlayerView.transform.position;
			return m_CanInteractObjList.OrderBy((PPInteractableObjModel obj) => Vector2.Distance(obj.View.InteractPosition, playerPos)).First();
		}

		private void UpdateCanInteractObjListHighlight()
		{
			foreach (PPInteractableObjModel canInteractObj in m_CanInteractObjList)
			{
				canInteractObj.View.UpdateTriggerHighlight(highlight: false);
			}
			GetClosestInteractableObj()?.View.UpdateTriggerHighlight(highlight: true);
		}

		public void RegisterInteractableObj(PPInteractableObjModel model)
		{
			if (!m_CanInteractObjList.Contains(model))
			{
				m_CanInteractObjList.Add(model);
				UpdateCanInteractObjListHighlight();
			}
		}

		public void UnregisterInteractableObj(PPInteractableObjModel model)
		{
			model.View.UpdateTriggerHighlight(highlight: false);
			if (m_CanInteractObjList.Contains(model))
			{
				m_CanInteractObjList.Remove(model);
				UpdateCanInteractObjListHighlight();
			}
		}

		public void TryInteractFromInput()
		{
			if (m_CanInteractObjList.Count != 0)
			{
				PPInteractableObjModel closestInteractableObj = GetClosestInteractableObj();
				if (m_PlayerView.IsControllable || closestInteractableObj.View.IsAllowedToInteractWhenUncontrollable)
				{
					closestInteractableObj.View.HandleInteract();
				}
			}
		}

		private void UpdateTunnelFogOfWar(PPLocationType locationType)
		{
			if (m_SceneFinder != null && m_SceneFinder.Tunnnel_FogOfWar_AC != null)
			{
				bool active = locationType == PPLocationType.F4_secret_tunnel;
				m_SceneFinder.Tunnnel_FogOfWar_AC.gameObject.SetActive(active);
			}
		}

		private void UpdateHimariRoomFogOfWar(PPLocationType locationType)
		{
			if (m_SceneFinder != null && m_SceneFinder.HimariRoom_FogOfWar_AC != null)
			{
				bool active = locationType == PPLocationType.F4_Room_Manager;
				m_SceneFinder.HimariRoom_FogOfWar_AC.gameObject.SetActive(active);
			}
		}

		public PPCamera UpdateCurrentLocationType(PPLocationType locationType)
		{
			PPCamera result = null;
			foreach (KeyValuePair<PPLocationType, PPCamera> item in m_CameraDic)
			{
				item.Value.Activate(item.Key == locationType);
				if (item.Key == locationType)
				{
					result = item.Value;
				}
			}
			foreach (KeyValuePair<PPLocationType, PPLocationModel> item2 in m_LocationDic)
			{
				if (!(item2.Value.Location == null))
				{
					item2.Value.Location.SetExtraCameraActive(item2.Key == locationType);
				}
			}
			UpdateTunnelFogOfWar(locationType);
			UpdateHimariRoomFogOfWar(locationType);
			foreach (PPInteractableObjView_LocationBased locationBasedView in m_LocationBasedViews)
			{
				locationBasedView.UpdateForCurrentLocation(locationType);
			}
			return result;
		}

		public PPCamera GetLocationCamera(PPLocationType locationType)
		{
			if (!m_CameraDic.TryGetValue(locationType, out var value))
			{
				PPLog.Error($"找不到 {locationType} 的鏡頭，請檢查場景設定");
				return null;
			}
			return value;
		}

		public Vector3 GetPlayerPosition()
		{
			return m_PlayerView.transform.position;
		}

		public override void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			m_RemovedWaypointTokenKeys.Clear();
			m_InstalledObjectIds.Clear();
			if (data != null)
			{
				if (data.RemovedTransportationTokenKeys != null)
				{
					foreach (string removedTransportationTokenKey in data.RemovedTransportationTokenKeys)
					{
						m_RemovedWaypointTokenKeys.Add(removedTransportationTokenKey);
					}
				}
				if (data.InstalledObjectIds != null)
				{
					foreach (string installedObjectId in data.InstalledObjectIds)
					{
						m_InstalledObjectIds.Add(installedObjectId);
					}
				}
				foreach (IPPInstallableView value in m_InstallableViewDic.Values)
				{
					bool isInstalled = m_InstalledObjectIds.Contains(value.ID);
					value.SetInstalled(isInstalled, playAnimation: false);
				}
				PPLocationType currentLocationType = (PPLocationType)data.CurrentLocationType;
				UpdateCurrentLocationType(currentLocationType);
				Vector3 vector = new Vector3(data.PlayerPositionX, data.PlayerPositionY, data.PlayerPositionZ);
				if (vector != Vector3.zero)
				{
					m_PlayerView.transform.position = vector;
				}
				else
				{
					PPLocationModel locationModel = GetLocationModel(currentLocationType);
					if (locationModel != null)
					{
						m_PlayerView.transform.position = locationModel.Position;
					}
				}
			}
			else
			{
				foreach (PPLocationAccessControlModel locationAccessControl in m_AccessControlModel.LocationAccessControls)
				{
					if (locationAccessControl.IsGrantedByDefault && !string.IsNullOrEmpty(locationAccessControl.ConditionId))
					{
						m_MainApplication.StoryManager.AddCompletedConditionId(locationAccessControl.ConditionId);
					}
				}
				UpdateCurrentLocationType(PPLocationType.F1_Hall);
			}
			foreach (KeyValuePair<PPLocationType, PPLocationModel> item in m_LocationDic)
			{
				if (item.Value.Location != null)
				{
					item.Value.Location.Reload();
				}
			}
			m_GameManager.OnBagItemListUpdated -= RefreshRunShoes;
			m_GameManager.OnBagItemListUpdated += RefreshRunShoes;
			RefreshRunShoes();
			base.Reload(data, finish);
		}

		private void RefreshRunShoes()
		{
			if (!(m_PlayerView == null))
			{
				float moveSpeedMultiplier = 1f;
				PPGameDesignConfig designConfig = m_SceneFinder.DesignConfig;
				if (designConfig != null && m_GameManager.HasItemInBag("item_run"))
				{
					moveSpeedMultiplier = Mathf.Max(designConfig.RunShoesSpeedMultiplier, 0.1f);
				}
				m_PlayerView.SetMoveSpeedMultiplier(moveSpeedMultiplier);
			}
		}

		public void RegisterInstallable(IPPInstallableView installable)
		{
			if (!string.IsNullOrEmpty(installable.ID))
			{
				if (!m_InstallableViewDic.ContainsKey(installable.ID))
				{
					m_InstallableViewDic.Add(installable.ID, installable);
				}
				if (m_InstalledObjectIds.Contains(installable.ID))
				{
					installable.SetInstalled(isInstalled: true, playAnimation: false);
				}
			}
		}

		public IPPInstallableView GetInstallable(string id)
		{
			if (string.IsNullOrEmpty(id))
			{
				return null;
			}
			m_InstallableViewDic.TryGetValue(id, out var value);
			return value;
		}

		public bool IsInstalled(string id)
		{
			return m_InstalledObjectIds.Contains(id);
		}

		public void SetInstalled(string id, bool isInstalled)
		{
			if (string.IsNullOrEmpty(id))
			{
				return;
			}
			bool flag = false;
			if (isInstalled)
			{
				if (!m_InstalledObjectIds.Contains(id))
				{
					m_InstalledObjectIds.Add(id);
					flag = true;
				}
			}
			else if (m_InstalledObjectIds.Contains(id))
			{
				m_InstalledObjectIds.Remove(id);
				flag = true;
			}
			if (flag)
			{
				OnInstallableUpdated?.Invoke();
			}
		}

		public IEnumerable<string> GetInstalledObjectIds()
		{
			return m_InstalledObjectIds;
		}
	}
}
