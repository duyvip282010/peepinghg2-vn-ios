using Common.Utilities;
using FMODUnity;
using LuXuan.UI;
using PeepingHG2.Manager;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.Serialization;

namespace PeepingHG2.View
{
	public class PPHUDView_TimePhase : MonoBehaviour
	{
		[Header("UI References")]
		[SerializeField]
		private LocalizeStringEvent m_WeekdayText;

		[SerializeField]
		private LocalizeStringEvent m_TimeOfDayText;

		[SerializeField]
		private Animator timephase_ac;

		[SerializeField]
		private LButton m_AdvanceTimeButton;

		[Tooltip("推進一天：星期 +1、時段不動（禮拜二下午 → 禮拜三下午）。")]
		[FormerlySerializedAs("m_JumpToNextMorningButton")]
		[SerializeField]
		private LButton m_AdvanceWeekdayButton;

		[Header("Audio")]
		[Tooltip("手按 HUD 推進時段／推進一天，且真的有推進成功時播放。被時間閘門（社畜大全 time 條目未解鎖）擋下不播。")]
		[SerializeField]
		private EventReference m_AdvanceSfx;

		private PPGameTimeManager m_GameTimeManager;

		private PPManualManager m_ManualManager;

		private PPStoryManager m_StoryManager;

		public void Init()
		{
			m_GameTimeManager = Singleton<PPMainApplication>.Instance.GameTimeManager;
			if (m_GameTimeManager == null)
			{
				PPLog.Error("[PPHUDView_TimePhase] PPGameTimeManager not found in PPMainApplication.Instance.", this);
				return;
			}
			m_GameTimeManager.OnTimeOfDayChanged += HandleOnTimeOfDayChanged;
			m_GameTimeManager.OnWeekdayChanged += HandleOnWeekdayChanged;
			m_ManualManager = Singleton<PPMainApplication>.Instance.ManualManager;
			if (m_ManualManager != null)
			{
				m_ManualManager.OnManualUnlockUpdated += HandleOnManualUnlockUpdated;
			}
			m_StoryManager = Singleton<PPMainApplication>.Instance.StoryManager;
			if (m_StoryManager != null)
			{
				m_StoryManager.OnConditionIdChanged += HandleOnConditionIdChanged;
			}
			RefreshAdvanceButtonsVisibility();
		}

		private void OnDestroy()
		{
			if (m_GameTimeManager != null)
			{
				m_GameTimeManager.OnTimeOfDayChanged -= HandleOnTimeOfDayChanged;
				m_GameTimeManager.OnWeekdayChanged -= HandleOnWeekdayChanged;
			}
			if (m_ManualManager != null)
			{
				m_ManualManager.OnManualUnlockUpdated -= HandleOnManualUnlockUpdated;
			}
			if (m_StoryManager != null)
			{
				m_StoryManager.OnConditionIdChanged -= HandleOnConditionIdChanged;
			}
		}

		public void RefreshAdvanceButtonsVisibility()
		{
			if (m_GameTimeManager != null)
			{
				bool active = m_GameTimeManager.CanAdvanceTime(out var _);
				if (m_AdvanceTimeButton != null)
				{
					m_AdvanceTimeButton.gameObject.SetActive(active);
				}
				if (m_AdvanceWeekdayButton != null)
				{
					m_AdvanceWeekdayButton.gameObject.SetActive(active);
				}
			}
		}

		private void HandleOnManualUnlockUpdated()
		{
			RefreshAdvanceButtonsVisibility();
		}

		private void HandleOnConditionIdChanged()
		{
			RefreshAdvanceButtonsVisibility();
		}

		public void UpdateView()
		{
			if (m_GameTimeManager == null || m_GameTimeManager.GameTime == null)
			{
				PPLog.Warning("[PPHUDView_TimePhase] GameTimeManager or GameTime is null, cannot update view.", this);
				return;
			}
			if (m_WeekdayText != null)
			{
				m_WeekdayText.StringReference.TableEntryReference = m_GameTimeManager.GameTime.WeekDay.ToString();
			}
			if (m_TimeOfDayText != null)
			{
				m_TimeOfDayText.StringReference.TableEntryReference = m_GameTimeManager.GameTime.TimeOfDay.ToString();
				timephase_ac.SetInteger("TimeOfDay", (int)m_GameTimeManager.GameTime.TimeOfDay);
			}
			RefreshAdvanceButtonsVisibility();
		}

		public void HandleOnTimeOfDayChanged()
		{
			UpdateView();
		}

		public void HandleOnWeekdayChanged()
		{
			UpdateView();
		}

		public void HandleOnAdvanceTimeClick()
		{
			if (m_GameTimeManager != null && m_GameTimeManager.AdvanceTime())
			{
				PlayAdvanceSfx();
			}
		}

		public void HandleOnJumpToNextMorningClick()
		{
			if (m_GameTimeManager != null && m_GameTimeManager.AdvanceWeekday())
			{
				PlayAdvanceSfx();
			}
		}

		private void PlayAdvanceSfx()
		{
			if (!m_AdvanceSfx.IsNull)
			{
				Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(m_AdvanceSfx);
			}
		}
	}
}
