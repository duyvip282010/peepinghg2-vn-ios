using System.Collections.Generic;
using System.Linq;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using LuXuan.DialogueSystem;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.View.KeyMakingGame;
using PeepingHG2.View.LaserPointerGame;
using PeepingHG2.View.PerpetualMotionMachine;
using PeepingHG2.View.PumpGame;
using PeepingHG2.View.ScaleButtonGame;
using PeepingHG2.View.TouchGame;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPPage : SingletonViewRootBase
	{
		private IUILayerManager m_UILayerManager;

		private readonly Stack<PPPageViewBase> m_PageStack = new Stack<PPPageViewBase>();

		private Dictionary<string, GameObject> _npcComputerViewMap;

		private Dictionary<string, GameObject> _npcRoomComputerViewMap;

		[Space]
		[SerializeField]
		[ParamLabel("合約頁面")]
		private GameObject m_ContractView;

		[SerializeField]
		[ParamLabel("阻擋頁面")]
		private GameObject m_BlockView;

		[SerializeField]
		[ParamLabel("全圖頁面")]
		private GameObject m_FullImgView;

		[SerializeField]
		[ParamLabel("冰箱週曆頁面")]
		private GameObject m_FridgeCalender;

		[SerializeField]
		[ParamLabel("植物頁面")]
		private GameObject m_PlantsView;

		[SerializeField]
		[ParamLabel("診斷書頁面")]
		private GameObject m_DiagnosisView;

		[SerializeField]
		[ParamLabel("電梯頁面")]
		private GameObject m_ElevatorView;

		[SerializeField]
		[ParamLabel("強制只能到三樓電梯頁面")]
		private GameObject m_ForceTo3FElevatorView;

		[SerializeField]
		[ParamLabel("業績教學電腦頁面")]
		private GameObject m_TutorialComputerView;

		[SerializeField]
		[ParamLabel("剪鑰匙遊戲頁面")]
		private GameObject m_KeyMakingGameView;

		[SerializeField]
		[ParamLabel("水泵小遊戲頁面")]
		private GameObject m_PumpGameView;

		[SerializeField]
		[ParamLabel("水之試煉頁面")]
		private GameObject m_WaterCleanse;

		[SerializeField]
		[ParamLabel("雷射筆小遊戲頁面")]
		private GameObject m_LaserPointerGame;

		[SerializeField]
		[ParamLabel("毛手毛腳頁面")]
		private GameObject m_TouchGameView;

		[SerializeField]
		[ParamLabel("數字鎖頁面")]
		private GameObject m_DigitalLockView;

		[SerializeField]
		[ParamLabel("單一監控頁面")]
		private GameObject m_MonitorSingleView;

		[SerializeField]
		[ParamLabel("音階按鈕遊戲頁面")]
		private GameObject m_ScaleButtonGameView;

		[SerializeField]
		[ParamLabel("永動機頁面")]
		private GameObject m_PerpetualMotionMachineView;

		[SerializeField]
		[ParamLabel("大樓監視器頁面")]
		private GameObject m_BuildingSurveillanceView;

		[SerializeField]
		[ParamLabel("快速移動小地圖頁面")]
		private GameObject m_MiniMapView;

		[SerializeField]
		[ParamLabel("車牌查詢頁面")]
		private GameObject m_PlateLookupView;

		[Header("電腦頁面")]
		[SerializeField]
		[ParamLabel("主角")]
		private GameObject m_ComputerView;

		[SerializeField]
		private List<NpcComputerViewMapping> _npcComputerViews;

		[Header("房間電腦頁面（與辦公室電腦不同 prefab）")]
		[SerializeField]
		[ParamLabel("主角房間")]
		private GameObject m_RoomComputerView;

		[SerializeField]
		private List<NpcComputerViewMapping> _npcRoomComputerViews;

		public static PPPage Instance { get; private set; }

		public PPPageViewBase CurrentPage { get; private set; }

		public void Init(IUILayerManager uILayerManager)
		{
			m_UILayerManager = uILayerManager;
		}

		protected override void Awake()
		{
			base.Awake();
			Instance = this;
			_npcComputerViewMap = _npcComputerViews.ToDictionary((NpcComputerViewMapping mapping) => mapping.OwnerID.Id, (NpcComputerViewMapping mapping) => mapping.ComputerPrefab);
			_npcRoomComputerViewMap = (_npcRoomComputerViews ?? new List<NpcComputerViewMapping>()).ToDictionary((NpcComputerViewMapping mapping) => mapping.OwnerID.Id, (NpcComputerViewMapping mapping) => mapping.ComputerPrefab);
		}

		public void ShowPage(PPPageViewBase pageView, bool closeCurrPage = true)
		{
			if ((m_PageStack.Count > 0) & closeCurrPage)
			{
				Object.Destroy(m_PageStack.Pop().gameObject);
			}
			base.Show(canClickOutside: false);
			SetBlockRaycast(isBlocking: true);
			m_PageStack.Push(pageView);
			pageView.OpenPage();
			m_UILayerManager.Refresh();
			CurrentPage = pageView;
			RefreshPageBgm();
		}

		public override void Hide(bool disposeChildren = true)
		{
			base.Hide(disposeChildren);
			if (disposeChildren)
			{
				m_PageStack.Clear();
				RefreshPageBgm();
			}
		}

		private void RefreshPageBgm()
		{
			PPBgmManager pPBgmManager = Singleton<PPMainApplication>.Instance?.BgmManager;
			if (pPBgmManager == null)
			{
				return;
			}
			foreach (PPPageViewBase item in m_PageStack)
			{
				if (item != null && item.HasPageBgm)
				{
					pPBgmManager.SetOverride(item.PageBgm, item.PageBgmFadeInDuration);
					return;
				}
			}
			pPBgmManager.ClearOverride();
		}

		public new void OnHide()
		{
			HideCurrentPage();
		}

		public void HideCurrentPage(PPSimpleEvent onHideComplete = null)
		{
			if (m_PageStack.Count > 0)
			{
				Object.Destroy(m_PageStack.Pop().gameObject);
				onHideComplete?.Invoke();
			}
			if (m_PageStack.Count == 0)
			{
				base.Hide(disposeChildren: false);
			}
			else
			{
				m_UILayerManager.Refresh();
			}
			RefreshPageBgm();
		}

		public void SetBlockRaycast(bool isBlocking)
		{
			m_CanvasGroup.blocksRaycasts = isBlocking;
		}

		private T CreatePageView<T>(GameObject prefab, bool destroyExisting = true) where T : PPPageViewBase
		{
			T val = CreateView<T>(prefab, destroyExisting);
			val.Init(m_UILayerManager, this);
			return val;
		}

		public void ShowContract(PPSimpleEvent onConfirm = null)
		{
			PPPageView_Contract pPPageView_Contract = CreatePageView<PPPageView_Contract>(m_ContractView);
			pPPageView_Contract.UpdateView(onConfirm);
			ShowPage(pPPageView_Contract);
		}

		public void ShowBlock(PPSimpleEvent onClicked = null)
		{
			PPPageView_Block pPPageView_Block = CreatePageView<PPPageView_Block>(m_BlockView);
			pPPageView_Block.SetClickCallback(onClicked);
			ShowPage(pPPageView_Block);
		}

		public void HideBlock(PPSimpleEvent onHideComplete = null)
		{
			if (m_PageStack.Count > 0 && m_PageStack.Peek() is PPPageView_Block)
			{
				HideCurrentPage(onHideComplete);
			}
		}

		public void ShowFullImg(Sprite sprite)
		{
			if (m_PageStack.Count > 0 && m_PageStack.Peek() is PPPageView_FullImg pPPageView_FullImg)
			{
				pPPageView_FullImg.UpdateView(sprite);
				return;
			}
			PPPageView_FullImg pPPageView_FullImg2 = CreatePageView<PPPageView_FullImg>(m_FullImgView);
			pPPageView_FullImg2.UpdateView(sprite);
			ShowPage(pPPageView_FullImg2);
		}

		public void ShowElevator(PPSimpleEvent onTeleportComplete = null, PPSimpleEvent onShowComplete = null, bool hasCustomDuration = false, float customDuration = 0.5f, PPSimpleEvent onCancel = null)
		{
			PPPageView_Elevator pPPageView_Elevator = CreatePageView<PPPageView_Elevator>(m_ElevatorView);
			pPPageView_Elevator.UpdateView(onTeleportComplete, onShowComplete, hasCustomDuration, customDuration, onCancel);
			ShowPage(pPPageView_Elevator);
		}

		public void ShowForceTo3FElevator(PPSimpleEvent onTeleportComplete = null, PPSimpleEvent onShowComplete = null, bool hasCustomDuration = false, float customDuration = 0.5f)
		{
			PPPageView_Elevator pPPageView_Elevator = CreatePageView<PPPageView_Elevator>(m_ForceTo3FElevatorView);
			pPPageView_Elevator.UpdateView(onTeleportComplete, onShowComplete, hasCustomDuration, customDuration);
			ShowPage(pPPageView_Elevator);
		}

		public void ShowFridgeCalender()
		{
			PPPageView_FridgeCalendar pPPageView_FridgeCalendar = CreatePageView<PPPageView_FridgeCalendar>(m_FridgeCalender);
			pPPageView_FridgeCalendar.UpdateView();
			ShowPage(pPPageView_FridgeCalendar);
		}

		public void ShowPlants(PPSimpleEvent onComplete = null)
		{
			PPPageView_Plants pPPageView_Plants = CreatePageView<PPPageView_Plants>(m_PlantsView);
			pPPageView_Plants.UpdateView(onComplete);
			ShowPage(pPPageView_Plants);
		}

		public void ShowDiagnosis(PPSimpleEvent onComplete = null)
		{
			PPPageView_Diagnosis pPPageView_Diagnosis = CreatePageView<PPPageView_Diagnosis>(m_DiagnosisView);
			pPPageView_Diagnosis.UpdateView(onComplete);
			ShowPage(pPPageView_Diagnosis);
		}

		public void ShowWaterCleanse(PPSimpleEvent onComplete = null)
		{
			PPPageView_WaterCleanse pPPageView_WaterCleanse = CreatePageView<PPPageView_WaterCleanse>(m_WaterCleanse);
			pPPageView_WaterCleanse.UpdateView(onComplete);
			ShowPage(pPPageView_WaterCleanse);
		}

		public void ShowKeyMakingGame()
		{
			PPPageView_KeyMakingGame pageView = CreatePageView<PPPageView_KeyMakingGame>(m_KeyMakingGameView);
			ShowPage(pageView);
		}

		public void ShowPumpGame(bool isClickValveAutomatically = false)
		{
			PPPageView_PumpGame pPPageView_PumpGame = CreatePageView<PPPageView_PumpGame>(m_PumpGameView);
			ShowPage(pPPageView_PumpGame);
			pPPageView_PumpGame.UpdateView(isClickValveAutomatically);
		}

		public void ShowTouchGame(DialogueActorId actorId, PPSimpleEvent onComplete = null)
		{
			PPPageView_TouchGame pPPageView_TouchGame = CreatePageView<PPPageView_TouchGame>(m_TouchGameView);
			pPPageView_TouchGame.UpdateView(actorId, onComplete);
			ShowPage(pPPageView_TouchGame);
		}

		public void ShowLaserPointerGame(PPSimpleEvent onShown = null)
		{
			PPLaserSceneLoader.OpenAsync(() =>
			{
				PPPageView_LaserPointerGame pageView = CreatePageView<PPPageView_LaserPointerGame>(m_LaserPointerGame);
				ShowPage(pageView);
			}, onShown).Forget();
		}

		public void ShowDigitalLock()
		{
			PPPageView_DigitalLock pPPageView_DigitalLock = CreatePageView<PPPageView_DigitalLock>(m_DigitalLockView);
			pPPageView_DigitalLock.UpdateView();
			ShowPage(pPPageView_DigitalLock);
		}

		public void ShowComputer(string _ownerID = null)
		{
			GameObject value;
			if (string.IsNullOrEmpty(_ownerID) || _ownerID == "Protagonist")
			{
				PPPageView_Computer pPPageView_Computer = CreatePageView<PPPageView_Computer>(m_ComputerView);
				pPPageView_Computer.UpdateView();
				ShowPage(pPPageView_Computer);
			}
			else if (_npcComputerViewMap.TryGetValue(_ownerID, out value))
			{
				PPPageView_ComputerNPC pPPageView_ComputerNPC = CreatePageView<PPPageView_ComputerNPC>(value);
				pPPageView_ComputerNPC.UpdateView();
				ShowPage(pPPageView_ComputerNPC);
			}
			else
			{
				PPLog.Warning("No computer view found for owner ID: " + _ownerID + ". Using default main character view.");
				PPPageView_Computer pPPageView_Computer2 = CreatePageView<PPPageView_Computer>(m_ComputerView);
				pPPageView_Computer2.UpdateView();
				ShowPage(pPPageView_Computer2);
			}
		}

		public void ShowRoomComputer(string _ownerID = null)
		{
			GameObject value;
			if (string.IsNullOrEmpty(_ownerID) || _ownerID == "Protagonist")
			{
				if (m_RoomComputerView == null)
				{
					PPLog.Warning("Room computer view (main character) is not assigned. Using office computer view.");
					ShowComputer();
					return;
				}
				PPPageView_Computer pPPageView_Computer = CreatePageView<PPPageView_Computer>(m_RoomComputerView);
				pPPageView_Computer.SetIsRoomComputer(isRoomComputer: true);
				pPPageView_Computer.UpdateView();
				ShowPage(pPPageView_Computer);
			}
			else if (_npcRoomComputerViewMap.TryGetValue(_ownerID, out value))
			{
				PPPageView_ComputerNPC pPPageView_ComputerNPC = CreatePageView<PPPageView_ComputerNPC>(value);
				pPPageView_ComputerNPC.SetIsRoomComputer(isRoomComputer: true);
				pPPageView_ComputerNPC.UpdateView();
				ShowPage(pPPageView_ComputerNPC);
			}
			else
			{
				PPLog.Warning("No room computer view found for owner ID: " + _ownerID + ". Using office computer view.");
				ShowComputer(_ownerID);
			}
		}

		public void ShowTutorialComputer()
		{
			PPPageView_TutorialComputer pPPageView_TutorialComputer = CreatePageView<PPPageView_TutorialComputer>(m_TutorialComputerView);
			pPPageView_TutorialComputer.UpdateView();
			ShowPage(pPPageView_TutorialComputer);
		}

		public void ShowScaleButtonGame(PPSimpleEvent onComplete = null)
		{
			PPPageView_ScaleButtonGame pPPageView_ScaleButtonGame = CreatePageView<PPPageView_ScaleButtonGame>(m_ScaleButtonGameView);
			pPPageView_ScaleButtonGame.UpdateView(onComplete);
			ShowPage(pPPageView_ScaleButtonGame);
		}

		public void ShowPerpetualMotionMachine()
		{
			PPPageView_PerpetualMotionMachine pageView = CreatePageView<PPPageView_PerpetualMotionMachine>(m_PerpetualMotionMachineView);
			ShowPage(pageView);
		}

		public void ShowBuildingSurveillance(PPSimpleEvent onComplete = null)
		{
			PPPageView_BuildingSurveillance pPPageView_BuildingSurveillance = CreatePageView<PPPageView_BuildingSurveillance>(m_BuildingSurveillanceView);
			pPPageView_BuildingSurveillance.UpdateView(onComplete);
			ShowPage(pPPageView_BuildingSurveillance);
		}

		public void ShowSingleMonitor(string monitorId, PPSimpleEvent onComplete = null)
		{
			PPMonitorSingleView pPMonitorSingleView = CreatePageView<PPMonitorSingleView>(m_MonitorSingleView);
			pPMonitorSingleView.UpdateView(monitorId, onComplete);
			ShowPage(pPMonitorSingleView);
		}

		public void ShowMiniMap()
		{
			PPPageView_MiniMap pageView = CreatePageView<PPPageView_MiniMap>(m_MiniMapView);
			ShowPage(pageView);
		}

		public void ShowPlateLookup()
		{
			PPPlateLookupView pPPlateLookupView = CreateView<PPPlateLookupView>(m_PlateLookupView, destroyExisting: false);
			if (pPPlateLookupView == null)
			{
				return;
			}
			pPPlateLookupView.Initialize(m_UILayerManager);
			base.Show(canClickOutside: false);
			SetBlockRaycast(isBlocking: true);
			pPPlateLookupView.AfterClosed += () =>
			{
				if (m_PageStack.Count == 0)
				{
					base.Hide(disposeChildren: false);
				}
			};
			pPPlateLookupView.Open();
			m_UILayerManager.Refresh();
		}
	}
}
