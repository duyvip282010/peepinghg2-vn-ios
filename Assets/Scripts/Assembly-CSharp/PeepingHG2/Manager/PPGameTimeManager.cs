using System;
using System.Threading;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using PeepingHG2.Event;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;

namespace PeepingHG2.Manager
{
	public class PPGameTimeManager : PPMangerBase
	{
		private bool m_IsAdvancedTimeStoryChecked;

		private bool m_IsCheckingAdvancedTimeAfterWeekday;

		private CancellationTokenSource m_DeferredStoryCheckCts;

		public PPGameTimeModel GameTime { get; private set; }

		public event PPSimpleEvent OnTimeOfDayChanged;

		public event PPSimpleEvent OnWeekdayChanged;

		public static PPGameTimeManager Create(PPTimeManagerTokensMeta meta)
		{
			return new PPGameTimeManager(meta);
		}

		private PPGameTimeManager(PPTimeManagerTokensMeta meta)
		{
			GameTime = PPGameTimeModel.Create();
			GameTime.OnTimeOfDayChanged += HandleTimeOfDayChanged;
			GameTime.OnWeekdayChanged += HandleWeekdayChanged;
		}

		public bool CanAdvanceTime(out string failedStoryId)
		{
			failedStoryId = null;
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			PPManualManager manualManager = instance.ManualManager;
			if (manualManager != null && !manualManager.IsUnlocked("time"))
			{
				failedStoryId = "NoAdvanceTime_FirstDay";
				return false;
			}
			if (Singleton<PPNodeAction>.Instance != null && Singleton<PPNodeAction>.Instance.IsMissionRunning)
			{
				return false;
			}
			PPStoryManager storyManager = instance.StoryManager;
			if (storyManager != null && storyManager.TryGetStoryModelByTriggerId("TimeLock", verbose: false) != null)
			{
				return false;
			}
			return true;
		}

		public bool AdvanceTime(bool ignoreGate = false)
		{
			if (!ignoreGate && !CanAdvanceTime(out var failedStoryId))
			{
				if (!string.IsNullOrEmpty(failedStoryId))
				{
					Singleton<PPMainApplication>.Instance.StartDialogue(failedStoryId);
				}
				return false;
			}
			m_IsAdvancedTimeStoryChecked = false;
			GameTime.AdvanceTime();
			m_IsAdvancedTimeStoryChecked = false;
			return true;
		}

		public bool AdvanceWeekday(bool ignoreGate = false)
		{
			if (!ignoreGate && !CanAdvanceTime(out var failedStoryId))
			{
				if (!string.IsNullOrEmpty(failedStoryId))
				{
					Singleton<PPMainApplication>.Instance.StartDialogue(failedStoryId);
				}
				return false;
			}
			m_IsAdvancedTimeStoryChecked = false;
			m_IsCheckingAdvancedTimeAfterWeekday = true;
			try
			{
				GameTime.AdvanceWeekday();
			}
			finally
			{
				m_IsCheckingAdvancedTimeAfterWeekday = false;
			}
			m_IsAdvancedTimeStoryChecked = false;
			return true;
		}

		private void RemoveSenarioConditions()
		{
			m_StoryManager.RemoveScenarioConditions();
		}

		private void RemoveWeeklyConditions()
		{
			m_StoryManager.RemoveWeeklyConditions();
		}

		public void ResetState(PPInteractableManager interactableManager)
		{
		}

		public override void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			CancelDeferredStoryCheck();
			if (data != null)
			{
				GameTime.Reload((PPWeekday)data.WeekDay, (PPTimeOfDay)data.TimeOfDay);
				if (Singleton<PPMainApplication>.Instance.InteractableManager != null)
				{
					ResetState(Singleton<PPMainApplication>.Instance.InteractableManager);
				}
			}
			base.Reload(data, finish);
		}

		private void HandleTimeOfDayChanged()
		{
			if (m_IsAdvancedTimeStoryChecked)
			{
				NotifyTimeOfDayChanged();
				return;
			}
			m_IsAdvancedTimeStoryChecked = true;
			if (Singleton<PPMainApplication>.Instance.IsDialogueRunning)
			{
				StartDeferredStoryCheck("AdvancedTime");
				NotifyTimeOfDayChanged();
			}
			else
			{
				Singleton<PPMainApplication>.Instance.TriggerStoryByTriggerId("AdvancedTime", () =>
				{
					NotifyTimeOfDayChanged();
				});
			}
		}

		private void HandleWeekdayChanged()
		{
			if (m_IsAdvancedTimeStoryChecked)
			{
				NotifyWeekdayChanged();
				return;
			}
			m_IsAdvancedTimeStoryChecked = true;
			string[] triggerIds = ((!m_IsCheckingAdvancedTimeAfterWeekday) ? new string[1] { "AdvancedDay" } : new string[2] { "AdvancedDay", "AdvancedTime" });
			if (Singleton<PPMainApplication>.Instance.IsDialogueRunning)
			{
				StartDeferredStoryCheck(triggerIds);
				NotifyWeekdayChanged();
			}
			else
			{
				TriggerStoriesInSequence(triggerIds, 0, () =>
				{
					NotifyWeekdayChanged();
				});
			}
		}

		private void TriggerStoriesInSequence(string[] triggerIds, int index, PPSimpleEvent onComplete)
		{
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			if (instance == null || index >= triggerIds.Length)
			{
				onComplete?.Invoke();
				return;
			}
			instance.TriggerStoryByTriggerId(triggerIds[index], () =>
			{
				TriggerStoriesInSequence(triggerIds, index + 1, onComplete);
			});
		}

		private void StartDeferredStoryCheck(params string[] triggerIds)
		{
			CancelDeferredStoryCheck();
			m_DeferredStoryCheckCts = new CancellationTokenSource();
			CheckStoryAfterDialogueAsync(triggerIds, m_DeferredStoryCheckCts).Forget();
		}

		private void CancelDeferredStoryCheck()
		{
			if (m_DeferredStoryCheckCts != null)
			{
				m_DeferredStoryCheckCts.Cancel();
				m_DeferredStoryCheckCts.Dispose();
				m_DeferredStoryCheckCts = null;
			}
		}

		private async UniTaskVoid CheckStoryAfterDialogueAsync(string[] triggerIds, CancellationTokenSource cts)
		{
			CancellationToken token = cts.Token;
			try
			{
				do
				{
					await UniTask.WaitUntil(() => Singleton<PPMainApplication>.Instance == null || !Singleton<PPMainApplication>.Instance.IsDialogueRunning, PlayerLoopTiming.Update, token);
					await UniTask.Yield(PlayerLoopTiming.Update, token);
					if (Singleton<PPMainApplication>.Instance == null)
					{
						return;
					}
				}
				while (Singleton<PPMainApplication>.Instance.IsDialogueRunning);
				TriggerStoriesInSequence(triggerIds, 0, () =>
				{
					PPMainApplication instance = Singleton<PPMainApplication>.Instance;
					if (instance != null && instance.GameManager != null)
					{
						instance.GameManager.TryTriggerLocationStory();
					}
				});
			}
			catch (OperationCanceledException)
			{
			}
			finally
			{
				if (m_DeferredStoryCheckCts == cts)
				{
					m_DeferredStoryCheckCts = null;
				}
				cts.Dispose();
			}
		}

		public void JumpToTimeOfDay(PPTimeOfDay timeOfDay)
		{
			GameTime.JumpToTimeOfDay(timeOfDay);
		}

		public void JumpToWeekday(PPWeekday weekday)
		{
			GameTime.JumpToWeekday(weekday);
		}

		public void JumpTo(PPWeekday weekday, PPTimeOfDay timeOfDay)
		{
			m_IsAdvancedTimeStoryChecked = false;
			GameTime.JumpTo(weekday, timeOfDay);
			m_IsAdvancedTimeStoryChecked = false;
		}

		private void NotifyTimeOfDayChanged()
		{
			RemoveSenarioConditions();
			OnTimeOfDayChanged?.Invoke();
		}

		private void NotifyWeekdayChanged()
		{
			RemoveSenarioConditions();
			RemoveWeeklyConditions();
			OnWeekdayChanged?.Invoke();
		}
	}
}
