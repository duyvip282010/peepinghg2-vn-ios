using System.Collections.Generic;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using LuXuan.PopupWindow;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPPageView_FridgeCalendar : PPPageViewBase
	{
		[SerializeField]
		private RectTransform m_Confiner;

		[SerializeField]
		private List<PPCalendarGridView> m_GridCells;

		[SerializeField]
		private List<PPMagneticView> m_PresetMagnets;

		[SerializeField]
		private List<MagneticSnapPair> m_SnapPairs;

		private PPMagneticManager m_Manager => Singleton<PPMainApplication>.Instance.MagneticManager;

		private PPPartySettingsMeta m_PartyMeta
		{
			get
			{
				if (!(Singleton<PPSceneFinder>.Instance != null))
				{
					return null;
				}
				return Singleton<PPSceneFinder>.Instance.PartySettingsMeta;
			}
		}

		public RectTransform Confiner => m_Confiner;

		public void UpdateView()
		{
			if (m_Manager == null)
			{
				return;
			}
			List<PPMagneticModel> allMagnets = m_Manager.GetAllMagnets();
			HashSet<string> hashSet = new HashSet<string>();
			if (m_PresetMagnets != null)
			{
				foreach (PPMagneticView presetMagnet in m_PresetMagnets)
				{
					if (presetMagnet == null)
					{
						continue;
					}
					Vector2 anchoredPosition = presetMagnet.RectTransform.anchoredPosition;
					presetMagnet.Init(presetMagnet.ID, this);
					hashSet.Add(presetMagnet.ID);
					PPMagneticModel magnetic = m_Manager.GetMagnetic(presetMagnet.ID);
					if (magnetic != null)
					{
						if (!magnetic.HasHomePosition)
						{
							magnetic.SetHomePosition(anchoredPosition);
						}
						presetMagnet.UpdateView();
					}
					else
					{
						var (weekDay, timeOfDay, flag) = GetGridData(presetMagnet.RectTransform.position);
						m_Manager.AddMagnetic(presetMagnet.ID, weekDay, timeOfDay, presetMagnet.RectTransform.anchoredPosition, !flag, hasTriggeredDialogue: false);
					}
				}
			}
			foreach (PPMagneticModel item in allMagnets)
			{
				if (!hashSet.Contains(item.ID))
				{
					m_Manager.RemoveMagnetic(item.ID);
				}
			}
		}

		public (PPWeekday, PPTimeOfDay, bool) GetGridData(Vector2 screenPoint)
		{
			UnityEngine.Camera cam = null;
			Canvas componentInParent = GetComponentInParent<Canvas>();
			if (componentInParent.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				cam = componentInParent.worldCamera;
			}
			foreach (PPCalendarGridView gridCell in m_GridCells)
			{
				if (!(gridCell == null) && RectTransformUtility.RectangleContainsScreenPoint(gridCell.RectTransform, screenPoint, cam))
				{
					return (gridCell.WeekDay, gridCell.TimeOfDay, true);
				}
			}
			return (PPWeekday.Monday, PPTimeOfDay.Morning, false);
		}

		public PPCalendarGridView GetSnapGrid(string magnetID, Vector2 screenPoint)
		{
			if (m_SnapPairs == null)
			{
				return null;
			}
			UnityEngine.Camera cam = null;
			Canvas componentInParent = GetComponentInParent<Canvas>();
			if (componentInParent.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				cam = componentInParent.worldCamera;
			}
			foreach (MagneticSnapPair snapPair in m_SnapPairs)
			{
				if (snapPair.MagnetID != magnetID)
				{
					continue;
				}
				foreach (PPCalendarGridView gridCell in m_GridCells)
				{
					if (!(gridCell == null) && gridCell.WeekDay == snapPair.WeekDay && gridCell.TimeOfDay == snapPair.TimeOfDay && RectTransformUtility.RectangleContainsScreenPoint(gridCell.RectTransform, screenPoint, cam))
					{
						return gridCell;
					}
				}
			}
			return null;
		}

		public void UpdateSnapConditions(string magnetID)
		{
			if (m_Manager == null)
			{
				return;
			}
			UpdatePartyCondition(magnetID);
			if (m_SnapPairs == null)
			{
				return;
			}
			PPStoryManager storyManager = Singleton<PPMainApplication>.Instance.StoryManager;
			PPMagneticModel magnetic = m_Manager.GetMagnetic(magnetID);
			foreach (MagneticSnapPair snapPair in m_SnapPairs)
			{
				if (!(snapPair.MagnetID != magnetID) && !string.IsNullOrEmpty(snapPair.ConditionId))
				{
					if (magnetic != null && !magnetic.IsOutOfTimeslot && magnetic.WeekDay == snapPair.WeekDay && magnetic.TimeOfDay == snapPair.TimeOfDay)
					{
						storyManager.AddCompletedConditionId(snapPair.ConditionId);
					}
					else
					{
						storyManager.RemoveCompletedConditionId(snapPair.ConditionId);
					}
				}
			}
		}

		private void UpdatePartyCondition(string magnetID)
		{
			PPPartySettingsMeta partyMeta = m_PartyMeta;
			if (partyMeta == null)
			{
				return;
			}
			PPPartySetting partySettingByMagnetId = partyMeta.GetPartySettingByMagnetId(magnetID);
			if (partySettingByMagnetId != null && !string.IsNullOrEmpty(partySettingByMagnetId.ConditionId))
			{
				PPMagneticModel magnetic = m_Manager.GetMagnetic(magnetID);
				bool num = magnetic != null && !magnetic.IsOutOfTimeslot;
				PPStoryManager storyManager = Singleton<PPMainApplication>.Instance.StoryManager;
				if (num)
				{
					storyManager.AddCompletedConditionId(partySettingByMagnetId.ConditionId);
				}
				else
				{
					storyManager.RemoveCompletedConditionId(partySettingByMagnetId.ConditionId);
				}
			}
		}

		public void ResetOtherPartyMagnetsOnSlot(string magnetID, PPWeekday weekDay, PPTimeOfDay timeOfDay)
		{
			PPPartySettingsMeta partyMeta = m_PartyMeta;
			if (partyMeta == null || m_Manager == null || !partyMeta.IsPartyMagnet(magnetID))
			{
				return;
			}
			foreach (PPPartySetting party in partyMeta.Parties)
			{
				if (!string.IsNullOrEmpty(party.MagnetId) && !(party.MagnetId == magnetID))
				{
					PPMagneticModel magnetic = m_Manager.GetMagnetic(party.MagnetId);
					if (magnetic != null && !magnetic.IsOutOfTimeslot && magnetic.WeekDay == weekDay && magnetic.TimeOfDay == timeOfDay && m_Manager.ResetToHome(party.MagnetId))
					{
						RefreshMagnetView(party.MagnetId);
						UpdatePartyCondition(party.MagnetId);
					}
				}
			}
		}

		public bool TryHandlePartyMagnetDrop(string magnetID, PPWeekday weekDay, PPTimeOfDay timeOfDay, Vector2 anchoredPosition)
		{
			PPPartySettingsMeta partyMeta = m_PartyMeta;
			if (partyMeta == null || m_Manager == null)
			{
				return false;
			}
			if (!partyMeta.IsPartyMagnet(magnetID))
			{
				return false;
			}
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (!instance.GameTimeManager.CanAdvanceTime(out var _))
			{
				ResetPartyMagnet(magnetID);
				return true;
			}
			PopupWindowButtonSetting popupWindowButtonSetting = new PopupWindowButtonSetting(PPExtension.GetUILocalizedString("Confirm"), () =>
			{
				ConfirmPartyMagnetDropAsync(magnetID, weekDay, timeOfDay, anchoredPosition).Forget();
			});
			PopupWindowButtonSetting popupWindowButtonSetting2 = new PopupWindowButtonSetting(PPExtension.GetUILocalizedString("Cancel"), () =>
			{
				ResetPartyMagnet(magnetID);
			});
			PopupWindowSetting_MutiOptions setting = new PopupWindowSetting_MutiOptions(PPExtension.GetUILocalizedString("party_confirm_title"), PPExtension.GetUILocalizedString("party_confirm_message"), null, new PopupWindowButtonSetting[2] { popupWindowButtonSetting, popupWindowButtonSetting2 }, 1);
			instance.GlobalPopupWindowManager.Open(PopupWindowType.MutiOptions, setting);
			return true;
		}

		private void ResetPartyMagnet(string magnetID)
		{
			if (m_Manager != null)
			{
				m_Manager.ResetToHome(magnetID);
				if (this != null)
				{
					RefreshMagnetView(magnetID);
				}
				UpdatePartyCondition(magnetID);
			}
		}

		private async UniTaskVoid ConfirmPartyMagnetDropAsync(string magnetID, PPWeekday weekDay, PPTimeOfDay timeOfDay, Vector2 anchoredPosition)
		{
			PPMainApplication app = Singleton<PPMainApplication>.Instance;
			IGlobalPopupWindowManager popupManager = app.GlobalPopupWindowManager;
			await UniTask.WaitUntil(() => Singleton<PPMainApplication>.Instance == null || popupManager == null || !popupManager.IsOpened);
			if (!(Singleton<PPMainApplication>.Instance == null))
			{
				if (this != null)
				{
					OnCancel();
				}
				ResetOtherPartyMagnetsOnSlot(magnetID, weekDay, timeOfDay);
				bool hasTriggeredDialogue = m_Manager.GetMagnetic(magnetID)?.HasTriggeredDialogue ?? false;
				m_Manager.UpdateMagnetic(magnetID, weekDay, timeOfDay, anchoredPosition, isOutOfTimeslot: false, hasTriggeredDialogue);
				UpdatePartyCondition(magnetID);
				PPGameTimeModel gameTime = app.GameTimeManager.GameTime;
				if (gameTime.WeekDay != weekDay || gameTime.TimeOfDay != timeOfDay)
				{
					app.GameTimeManager.JumpTo(weekDay, timeOfDay);
				}
				else if (!app.IsDialogueRunning)
				{
					app.GameManager.TryTriggerLocationStory();
				}
			}
		}

		private void RefreshMagnetView(string magnetID)
		{
			if (m_PresetMagnets == null)
			{
				return;
			}
			foreach (PPMagneticView presetMagnet in m_PresetMagnets)
			{
				if (presetMagnet != null && presetMagnet.ID == magnetID)
				{
					presetMagnet.UpdateView();
					break;
				}
			}
		}

		public string GetSnapDialogue(string magnetID, PPWeekday weekDay, PPTimeOfDay timeOfDay)
		{
			if (m_SnapPairs == null)
			{
				return null;
			}
			foreach (MagneticSnapPair snapPair in m_SnapPairs)
			{
				if (snapPair.MagnetID == magnetID && snapPair.WeekDay == weekDay && snapPair.TimeOfDay == timeOfDay)
				{
					return snapPair.DialogueID;
				}
			}
			return null;
		}

		public Vector3 ClampToConfiner(Vector3 worldPosition)
		{
			if (m_Confiner == null)
			{
				return worldPosition;
			}
			Vector3[] array = new Vector3[4];
			m_Confiner.GetWorldCorners(array);
			float x = Mathf.Clamp(worldPosition.x, array[0].x, array[2].x);
			float y = Mathf.Clamp(worldPosition.y, array[0].y, array[2].y);
			return new Vector3(x, y, worldPosition.z);
		}
	}
}
