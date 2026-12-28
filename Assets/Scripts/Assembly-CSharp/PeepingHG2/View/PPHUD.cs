using System;
using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace PeepingHG2.View
{
	public class PPHUD : Singleton<PPHUD>
	{
		[Header("UI")]
		[SerializeField]
		private CanvasGroup m_CanvasGroup;

		[Header("Sub Elements")]
		[SerializeField]
		private PPHUDView_TimePhase m_TimePhaseHUD;

		[SerializeField]
		private PPHUDView_MissionTimer m_MissionTimerHUD;

		[SerializeField]
		private PPBadgeableViewBase m_InvestigationBtnView;

		[Tooltip("快速傳送鈕：持有 item_boost_remote 才顯示；不能存檔的時候（限時任務中、對話中）反灰")]
		[SerializeField]
		private LButton m_FastTravelBtn;

		[Tooltip("快進 toggle＋LOG 鈕：對話外也能操作，對話中隱藏（由對話框上的同款按鈕接手）")]
		[SerializeField]
		private PPHUDView_DialoguePlayback m_DialoguePlaybackHUD;

		[Header("Temp")]
		[SerializeField]
		private TextMeshProUGUI m_GoldText;

		[SerializeField]
		private LocalizeStringEvent m_WorkStateStringEvent;

		private const int TIME_PHASE_ON_TOP_SORTING_ORDER = 12;

		public void Show()
		{
			m_CanvasGroup.SetInteract(active: true, 1f);
		}

		public void Hide()
		{
			m_CanvasGroup.SetInteract(active: false, 0.5f);
		}

		public void SetVisible(bool visible)
		{
			m_CanvasGroup.SetInteract(visible, visible ? 1f : 0f);
		}

		public void SetTimePhaseOnTop(bool onTop)
		{
			if (!(m_TimePhaseHUD == null))
			{
				Canvas component = m_TimePhaseHUD.GetComponent<Canvas>();
				if (component == null)
				{
					PPLog.Warning("[PPHUD] hud-time-phase 上沒有 Canvas，無法拉到頁面前面。", this);
					return;
				}
				component.overrideSorting = onTop;
				component.sortingOrder = (onTop ? 12 : 0);
			}
		}

		public void Init()
		{
			m_TimePhaseHUD.Init();
			if (m_DialoguePlaybackHUD != null)
			{
				m_DialoguePlaybackHUD.Init();
			}
			Singleton<PPMainApplication>.Instance.KeywordManager.OnKeywordUpdated += HandleKeywordAdded;
			PPGameModel gameModel = Singleton<PPMainApplication>.Instance.GameManager.GameModel;
			gameModel.OnGoldChanged = (PPSimpleEvent)Delegate.Combine(gameModel.OnGoldChanged, new PPSimpleEvent(HandleGoldUpdated));
			Singleton<PPMainApplication>.Instance.GameManager.GameModel.OnWorkStateChanged += HandleWorkStateUpdated;
			Singleton<PPMainApplication>.Instance.OnDialogueStarted += HandleDialogueStarted;
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			instance.OnDialogueComplete = (PPSimpleEvent)Delegate.Combine(instance.OnDialogueComplete, new PPSimpleEvent(HandleDialogueComplete));
			Singleton<PPMainApplication>.Instance.GameManager.OnItemAdded += HandleItemAddedForManual;
			Singleton<PPMainApplication>.Instance.GameManager.OnHornyValueAdded += HandleHornyValueAddedForManual;
			Singleton<PPMainApplication>.Instance.GameManager.OnBagItemListUpdated += RefreshFastTravelButton;
			HandleGoldUpdated();
			HandleWorkStateUpdated();
			RefreshFastTravelButton();
		}

		private void HandleDialogueStarted(string dialogueId)
		{
			Hide();
			if (m_DialoguePlaybackHUD != null)
			{
				m_DialoguePlaybackHUD.SetVisible(visible: false);
			}
		}

		private void HandleDialogueComplete()
		{
			Show();
			if (m_DialoguePlaybackHUD != null)
			{
				m_DialoguePlaybackHUD.SetVisible(visible: true);
			}
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			if (Singleton<PPMainApplication>.Instance != null)
			{
				if (Singleton<PPMainApplication>.Instance.KeywordManager != null)
				{
					Singleton<PPMainApplication>.Instance.KeywordManager.OnKeywordUpdated -= HandleKeywordAdded;
				}
				if (Singleton<PPMainApplication>.Instance.GameManager != null)
				{
					PPGameModel gameModel = Singleton<PPMainApplication>.Instance.GameManager.GameModel;
					gameModel.OnGoldChanged = (PPSimpleEvent)Delegate.Remove(gameModel.OnGoldChanged, new PPSimpleEvent(HandleGoldUpdated));
					Singleton<PPMainApplication>.Instance.GameManager.GameModel.OnWorkStateChanged -= HandleWorkStateUpdated;
					Singleton<PPMainApplication>.Instance.GameManager.OnItemAdded -= HandleItemAddedForManual;
					Singleton<PPMainApplication>.Instance.GameManager.OnHornyValueAdded -= HandleHornyValueAddedForManual;
					Singleton<PPMainApplication>.Instance.GameManager.OnBagItemListUpdated -= RefreshFastTravelButton;
				}
			}
		}

		public void RefreshAll()
		{
			m_TimePhaseHUD.UpdateView();
			RefreshFastTravelButton();
		}

		public void RefreshTimeAdvanceButtons()
		{
			if (m_TimePhaseHUD != null)
			{
				m_TimePhaseHUD.RefreshAdvanceButtonsVisibility();
			}
		}

		public void RefreshFastTravelButton()
		{
			if (!(m_FastTravelBtn == null))
			{
				PPMainApplication instance = Singleton<PPMainApplication>.Instance;
				bool flag = instance != null && instance.GameManager != null && instance.GameManager.HasItemInBag("item_boost_remote");
				bool flag2 = Singleton<PPNodeAction>.Instance != null && Singleton<PPNodeAction>.Instance.IsMissionRunning;
				m_FastTravelBtn.gameObject.SetActive(flag && !flag2);
			}
		}

		private bool CanFastTravelNow()
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (instance != null && instance.SaveLoadManager != null && instance.SaveLoadManager.CanSaveNow)
			{
				return !instance.IsMonitorActive;
			}
			return false;
		}

		private void Update()
		{
			if (!(m_FastTravelBtn == null) && m_FastTravelBtn.gameObject.activeSelf)
			{
				bool flag = CanFastTravelNow();
				if (m_FastTravelBtn.interactable != flag)
				{
					m_FastTravelBtn.interactable = flag;
				}
			}
		}

		public void HandleFastTravelClick()
		{
			if (CanFastTravelNow())
			{
				PPPage.Instance.ShowMiniMap();
			}
		}

		public void HandleInvestigationClick()
		{
			PPMenu.Instance.ShowInvestigationMenu();
		}

		public void HandleBagClick()
		{
			PPMenu.Instance.ShowBagMenu();
		}

		public void HandleManualClick()
		{
			Singleton<PPCoreApplication>.Instance.GameConfigMenu.Open(instant: false);
		}

		private void HandleItemAddedForManual(string itemId, int count)
		{
			switch (itemId)
			{
			case "item_monitor":
			case "item_monitor_advanced":
			case "item_petcamhack":
				PPMenu.Instance?.TryShowTutorial("monitor");
				break;
			}
		}

		private void HandleHornyValueAddedForManual(string actorId, int amount)
		{
			PPMenu.Instance?.TryShowTutorial("horny");
		}

		private void HandleKeywordAdded()
		{
			m_InvestigationBtnView.UpdateBadgeIcon(Singleton<PPMainApplication>.Instance.KeywordManager.HasNewKeywords());
		}

		private void HandleGoldUpdated()
		{
			m_GoldText.text = "$" + Singleton<PPMainApplication>.Instance.GameManager.CurrentGold;
		}

		private void HandleWorkStateUpdated()
		{
			m_WorkStateStringEvent.StringReference = PPExtension.GetUILocalizedString(Singleton<PPMainApplication>.Instance.GameManager.CurrentWorkState.ToLocalizedKey());
		}

		public void ShowMissionTimer()
		{
			m_MissionTimerHUD.Show();
		}

		public void HideMissionTimer()
		{
			m_MissionTimerHUD.Hide();
		}

		public void UpdateMissionTimer(float remainingTime)
		{
			m_MissionTimerHUD.UpdateTimer(remainingTime);
		}
	}
}
