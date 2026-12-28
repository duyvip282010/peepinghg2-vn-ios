using System;
using System.Collections.Generic;
using Common.Utilities;
using FMODUnity;
using LuXuan.PopupWindow;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.View
{
	public class PPPageView_MiniMap : PPPageViewBase, IPPPageView_MiniMapItemDelegate
	{
		[Serializable]
		private class Floor
		{
			[ParamLabel("樓層切換鈕")]
			public LToggle Toggle;

			[ParamLabel("平面圖面板（底下放傳送點）")]
			public GameObject Panel;

			[ParamLabel("整層都沒去過時隱藏樓層鈕（防劇透用，例如 4.5F）")]
			public bool HideUntilVisited;

			[NonSerialized]
			public List<PPPageView_MiniMapItem> Items = new List<PPPageView_MiniMapItem>();

			[NonSerialized]
			public List<PPPageView_MiniMapRoom> Rooms = new List<PPPageView_MiniMapRoom>();

			[NonSerialized]
			public Action<bool> SwitchHandler;
		}

		[Header("樓層（由上到下的顯示順序不影響邏輯）")]
		[SerializeField]
		private List<Floor> m_Floors = new List<Floor>();

		[SerializeField]
		[ParamLabel("樓層切換鈕的群組（同時只會有一層是選中的）")]
		private LToggleGroup m_FloorGroup;

		[Header("離開")]
		[SerializeField]
		private LButton m_CloseButton;

		[Header("SFX")]
		[Tooltip("確認彈窗按「是」、確定要傳送時播放。留空不播。\n註：傳送樹裡的傳送節點仍會照它自己的設定播門聲（預設門聲），兩者會疊在一起。")]
		[SerializeField]
		private EventReference m_SfxRef_TravelDepart;

		[Tooltip("傳送完成、黑幕開始淡出的瞬間播放（主角已在目的地）。留空不播。")]
		[SerializeField]
		private EventReference m_SfxRef_TravelArrive;

		private Floor m_CurrentFloor;

		private bool m_IsRefreshRequested;

		private bool m_IsSubscribed;

		private static Action s_PendingArriveSfx;

		public override void Init(IUILayerManager uILayerManager, ISingletonViewRootDelegate d)
		{
			base.Init(uILayerManager, d);
			foreach (Floor floor in m_Floors)
			{
				if (floor == null)
				{
					continue;
				}
				floor.Items.Clear();
				floor.Rooms.Clear();
				if (floor.Panel != null)
				{
					floor.Items.AddRange(floor.Panel.GetComponentsInChildren<PPPageView_MiniMapItem>(includeInactive: true));
					floor.Rooms.AddRange(floor.Panel.GetComponentsInChildren<PPPageView_MiniMapRoom>(includeInactive: true));
				}
				foreach (PPPageView_MiniMapItem item in floor.Items)
				{
					item.Init(this);
				}
				if (!(floor.Toggle != null))
				{
					continue;
				}
				Floor captured = floor;
				floor.SwitchHandler = (bool isOn) =>
				{
					if (isOn)
					{
						ShowFloorPanel(captured);
					}
				};
				LToggle toggle = floor.Toggle;
				toggle.OnSwitch = (Action<bool>)Delegate.Combine(toggle.OnSwitch, floor.SwitchHandler);
				if (m_FloorGroup != null)
				{
					m_FloorGroup.AddToggle(floor.Toggle);
				}
			}
			if (m_CloseButton != null)
			{
				m_CloseButton.OnClick += OnCancel;
			}
			if (Singleton<PPHUD>.Instance != null)
			{
				Singleton<PPHUD>.Instance.SetTimePhaseOnTop(onTop: true);
			}
			Subscribe();
			RefreshReachability();
			SelectFloor(FindFloorOf(Singleton<PPMainApplication>.Instance.GameManager.GameModel.CurrentLocationType) ?? FirstUsableFloor());
		}

		protected override void OnDestroy()
		{
			Unsubscribe();
			if (Singleton<PPHUD>.Instance != null)
			{
				Singleton<PPHUD>.Instance.SetTimePhaseOnTop(onTop: false);
			}
			foreach (Floor floor in m_Floors)
			{
				if (floor != null && floor.Toggle != null && floor.SwitchHandler != null)
				{
					LToggle toggle = floor.Toggle;
					toggle.OnSwitch = (Action<bool>)Delegate.Remove(toggle.OnSwitch, floor.SwitchHandler);
				}
			}
			if (m_CloseButton != null)
			{
				m_CloseButton.OnClick -= OnCancel;
			}
			base.OnDestroy();
		}

		private void Subscribe()
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (!(instance == null) && !m_IsSubscribed)
			{
				m_IsSubscribed = true;
				instance.GameTimeManager.OnTimeOfDayChanged += RequestRefresh;
				instance.GameTimeManager.OnWeekdayChanged += RequestRefresh;
				instance.StoryManager.OnConditionIdChanged += RequestRefresh;
				instance.GameManager.GameModel.OnVisitedLocationsReloaded += RequestRefresh;
				instance.OnDialogueStarted += HandleDialogueStarted;
			}
		}

		private void Unsubscribe()
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (!(instance == null) && m_IsSubscribed)
			{
				m_IsSubscribed = false;
				if (instance.GameTimeManager != null)
				{
					instance.GameTimeManager.OnTimeOfDayChanged -= RequestRefresh;
					instance.GameTimeManager.OnWeekdayChanged -= RequestRefresh;
				}
				if (instance.StoryManager != null)
				{
					instance.StoryManager.OnConditionIdChanged -= RequestRefresh;
				}
				if (instance.GameManager != null && instance.GameManager.GameModel != null)
				{
					instance.GameManager.GameModel.OnVisitedLocationsReloaded -= RequestRefresh;
				}
				instance.OnDialogueStarted -= HandleDialogueStarted;
			}
		}

		private void RequestRefresh()
		{
			m_IsRefreshRequested = true;
		}

		private void LateUpdate()
		{
			if (m_IsRefreshRequested)
			{
				m_IsRefreshRequested = false;
				RefreshReachability();
			}
		}

		private void HandleDialogueStarted(string dialogueId)
		{
			Singleton<PPMainApplication>.Instance.GlobalPopupWindowManager?.Close();
			OnCancel();
		}

		private void RefreshReachability()
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			PPTravelGateManager travelGateManager = instance.TravelGateManager;
			PPGameModel gameModel = instance.GameManager.GameModel;
			HashSet<PPLocationType> hashSet = ((travelGateManager != null) ? travelGateManager.GetFastTravelLocations() : new HashSet<PPLocationType>());
			foreach (Floor floor in m_Floors)
			{
				if (floor == null)
				{
					continue;
				}
				bool flag = false;
				foreach (PPPageView_MiniMapItem item in floor.Items)
				{
					bool flag2 = gameModel.HasVisited(item.LocationType);
					item.SetVisited(flag2);
					item.SetReachable(hashSet.Contains(item.LocationType));
					flag |= flag2;
				}
				foreach (PPPageView_MiniMapRoom room in floor.Rooms)
				{
					room.SetVisited(gameModel.HasVisited(room.LocationType));
				}
				if (floor.Toggle != null)
				{
					bool flag3 = flag || !floor.HideUntilVisited;
					if (floor.Toggle.gameObject.activeSelf != flag3)
					{
						floor.Toggle.gameObject.SetActive(flag3);
					}
					floor.Toggle.interactable = flag;
				}
			}
		}

		private void SelectFloor(Floor target)
		{
			if (target == null)
			{
				return;
			}
			if (target.Toggle != null)
			{
				if (m_FloorGroup != null)
				{
					m_FloorGroup.SwitchToToggle(target.Toggle, ignoreSameToggle: false, notifyEvent: false, playAudio: false, instantTransition: true);
				}
				else
				{
					target.Toggle.Switch(isOn: true, notifyEvent: false, playAudio: false, instantTransition: true);
				}
			}
			ShowFloorPanel(target);
		}

		private void ShowFloorPanel(Floor target)
		{
			if (target == null)
			{
				return;
			}
			m_CurrentFloor = target;
			foreach (Floor floor in m_Floors)
			{
				if (floor != null && floor.Panel != null)
				{
					floor.Panel.SetActive(floor == target);
				}
			}
		}

		private Floor FindFloorOf(PPLocationType locationType)
		{
			foreach (Floor floor in m_Floors)
			{
				if (floor == null)
				{
					continue;
				}
				foreach (PPPageView_MiniMapItem item in floor.Items)
				{
					if (item.LocationType == locationType)
					{
						return floor;
					}
				}
			}
			return null;
		}

		private Floor FirstUsableFloor()
		{
			foreach (Floor floor in m_Floors)
			{
				if (floor != null && floor.Toggle != null && floor.Toggle.interactable)
				{
					return floor;
				}
			}
			if (m_Floors.Count <= 0)
			{
				return null;
			}
			return m_Floors[0];
		}

		public void OnMiniMapItemClicked(PPPageView_MiniMapItem item)
		{
			if (!(item == null) && item.IsReachable)
			{
				string value = ((item.DisplayName != null && !item.DisplayName.IsEmpty) ? item.DisplayName.GetLocalizedString() : item.LocationType.ToString());
				LocalizedString uILocalizedString = PPExtension.GetUILocalizedString("FastTravel_Title");
				LocalizedString uILocalizedString2 = PPExtension.GetUILocalizedString("FastTravel_Confirm", new Dictionary<string, string> { { "location", value } });
				PopupWindowButtonSetting popupWindowButtonSetting = new PopupWindowButtonSetting(PPExtension.GetUILocalizedString("Confirm"), () =>
				{
					Travel(item.LocationType, item.EntranceName, item.DirectTravelStoryId);
				});
				PopupWindowButtonSetting popupWindowButtonSetting2 = new PopupWindowButtonSetting(PPExtension.GetUILocalizedString("Cancel"), null);
				PopupWindowSetting_MutiOptions setting = new PopupWindowSetting_MutiOptions(uILocalizedString, uILocalizedString2, null, new PopupWindowButtonSetting[2] { popupWindowButtonSetting, popupWindowButtonSetting2 }, 1);
				Singleton<PPMainApplication>.Instance.GlobalPopupWindowManager.Open(PopupWindowType.MutiOptions, setting);
			}
		}

		private void Travel(PPLocationType destination, string entranceName, string directTravelStoryId)
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			PPTravelGateManager travelGateManager = instance.TravelGateManager;
			if (travelGateManager == null || !travelGateManager.TryGetTravelTrigger(destination, out var triggerId))
			{
				RefreshReachability();
				return;
			}
			PPGameManager gameManager = instance.GameManager;
			instance.AudioManager?.PlayOneShot(m_SfxRef_TravelDepart);
			ArmArriveSfx(destination, m_SfxRef_TravelArrive);
			Unsubscribe();
			OnCancel();
			if (string.IsNullOrEmpty(triggerId))
			{
				PPLocationModel locationModel = instance.InteractableManager.GetLocationModel(destination);
				if (locationModel != null)
				{
					gameManager.TeleportToLocation(destination, locationModel.GetEntrancePosition(entranceName), null);
				}
				else
				{
					DisarmArriveSfx();
				}
				return;
			}
			if (!string.IsNullOrEmpty(entranceName))
			{
				gameManager.SetTeleportEntranceOverride(destination, entranceName);
			}
			if (!string.IsNullOrEmpty(directTravelStoryId))
			{
				instance.StartDialogue(directTravelStoryId, gameManager.ClearTeleportEntranceOverride);
			}
			else if (!instance.TriggerStoryByTriggerId(triggerId, gameManager.ClearTeleportEntranceOverride))
			{
				DisarmArriveSfx();
				gameManager.ClearTeleportEntranceOverride();
				PPLog.Warning($"[PPPageView_MiniMap] 快速傳送到 {destination} 失敗：trigger {triggerId} 沒有可觸發的劇情");
			}
		}

		private static void ArmArriveSfx(PPLocationType destination, EventReference arriveSfx)
		{
			DisarmArriveSfx();
			if (arriveSfx.IsNull)
			{
				return;
			}
			PPTransitionView instance = Singleton<PPTransitionView>.Instance;
			if (instance == null)
			{
				return;
			}
			s_PendingArriveSfx = () =>
			{
				DisarmArriveSfx();
				PPMainApplication instance2 = Singleton<PPMainApplication>.Instance;
				if (!(instance2 == null) && instance2.GameManager != null && instance2.GameManager.GameModel != null && instance2.GameManager.GameModel.CurrentLocationType == destination)
				{
					instance2.AudioManager?.PlayOneShot(arriveSfx);
				}
			};
			instance.OnFadeOutStarted += s_PendingArriveSfx;
		}

		private static void DisarmArriveSfx()
		{
			if (s_PendingArriveSfx != null)
			{
				if (Singleton<PPTransitionView>.Instance != null)
				{
					Singleton<PPTransitionView>.Instance.OnFadeOutStarted -= s_PendingArriveSfx;
				}
				s_PendingArriveSfx = null;
			}
		}
	}
}
