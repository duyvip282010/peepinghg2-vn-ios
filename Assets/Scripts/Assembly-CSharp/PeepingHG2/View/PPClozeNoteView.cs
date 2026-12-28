using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using FMODUnity;
using NodeCanvas.DialogueTrees;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPClozeNoteView : PPBaseWebpageView, IPPResearchLogButtonDelegate
	{
		[Header("資料來源")]
		[SerializeField]
		private PPClozeNoteMeta m_Meta;

		[Header("左側邊欄")]
		[Tooltip("條目按鈕的容器")]
		[SerializeField]
		private Transform m_SidebarContainer;

		[Tooltip("條目按鈕 prefab（需掛 PPResearchLogButton）")]
		[SerializeField]
		private PPResearchLogButton m_SidebarItemPrefab;

		[Header("Tab 列")]
		[Tooltip("題目 Tab 按鈕的容器")]
		[SerializeField]
		private Transform m_TabContainer;

		[Tooltip("題目 Tab 按鈕 prefab（需掛 PPResearchLogButton）")]
		[SerializeField]
		private PPResearchLogButton m_TabItemPrefab;

		[Header("內容標題")]
		[Tooltip("內容頁的大標，點選條目後會更新成該條目的標題文字")]
		[SerializeField]
		private LocalizeStringEvent m_TitleDisplay;

		[Header("詳細資訊")]
		[SerializeField]
		private LocalizeStringEvent m_DetailDisplay;

		[Tooltip("詳細資訊文字元件，用於清空顯示")]
		[SerializeField]
		private TMP_Text m_DetailText;

		[Header("題目區")]
		[Tooltip("題目 view 的容器")]
		[SerializeField]
		private Transform m_QuestionContainer;

		[Tooltip("題目 view prefab（需掛 PPClozeQuestionView）")]
		[SerializeField]
		private PPClozeQuestionView m_QuestionPrefab;

		[Header("好感度進度（ClozeNote 進度）")]
		[Tooltip("好感度 Toggle，依序對應第 1、2、3… 個完成的條目；已完成幾個條目就開啟幾顆")]
		[SerializeField]
		private List<Toggle> m_ProgressToggles = new List<Toggle>();

		[Tooltip("好感度 +1 的演出時長（秒），新開啟的 Toggle 顯示後停留此時間")]
		[SerializeField]
		private float m_ProgressAnimDuration = 1.2f;

		[Tooltip("好感度動畫完成後、關閉頁面前的停頓（秒）")]
		[SerializeField]
		private float m_PostCompletePause = 1f;

		[Header("SFX")]
		[Tooltip("一道填充題全部填對、金色掃光開始時播放。留空不播。")]
		[SerializeField]
		private EventReference m_SfxRef_QuestionSolved;

		[Tooltip("整個條目解完、左上角好感度多亮一顆時播放。留空不播。")]
		[SerializeField]
		private EventReference m_SfxRef_ProgressUp;

		[Tooltip("空格選了不是該格答案的關鍵字時播放。留空不播。")]
		[SerializeField]
		private EventReference m_SfxRef_WrongAnswer;

		private const string EntryCompletedConditionIdPrefix = "seven-stories-completed-";

		private readonly List<PPResearchLogButton> m_SidebarButtons = new List<PPResearchLogButton>();

		private readonly List<PPResearchLogButton> m_TabButtons = new List<PPResearchLogButton>();

		private readonly List<PPClozeQuestionView> m_QuestionViews = new List<PPClozeQuestionView>();

		private IReadOnlyList<PPClozeNoteEntry> m_Entries;

		private int m_SelectedEntryIndex = -1;

		private bool m_IsLocked;

		private Action m_OnRequestCloseHost;

		public void SetOnRequestCloseHost(Action onRequestCloseHost)
		{
			m_OnRequestCloseHost = onRequestCloseHost;
		}

		public override void UpdateView()
		{
			IReadOnlyList<PPClozeNoteEntry> entries;
			if (!(m_Meta != null))
			{
				IReadOnlyList<PPClozeNoteEntry> readOnlyList = new List<PPClozeNoteEntry>();
				entries = readOnlyList;
			}
			else
			{
				entries = m_Meta.GetEntries();
			}
			m_Entries = entries;
			m_IsLocked = false;
			SyncEntryCompletedConditions();
			if (m_Meta != null && Singleton<PPNodeAction>.Instance != null)
			{
				Singleton<PPNodeAction>.Instance.UnlockGalleries(m_Meta.GetEarnedGalleryIds());
			}
			InitProgressToggles();
			BuildSidebar();
			m_SelectedEntryIndex = -1;
			ClearTabs();
			ClearQuestions();
			ClearDetail();
			if (m_SidebarButtons.Count > 0)
			{
				HandleSidebarClicked(m_SidebarButtons[0].Index);
			}
		}

		private void BuildSidebar()
		{
			ClearButtons(m_SidebarButtons, m_SidebarContainer);
			if (m_Entries == null)
			{
				return;
			}
			for (int i = 0; i < m_Entries.Count; i++)
			{
				PPClozeNoteEntry pPClozeNoteEntry = m_Entries[i];
				if (pPClozeNoteEntry != null)
				{
					PPResearchLogButton pPResearchLogButton = UnityEngine.Object.Instantiate(m_SidebarItemPrefab, m_SidebarContainer);
					pPResearchLogButton.Setup(i, CreateEntry(pPClozeNoteEntry.TitleKey), this);
					pPResearchLogButton.SetIcon(pPClozeNoteEntry.Icon);
					pPResearchLogButton.SetCompleted(IsEntryCompleted(pPClozeNoteEntry));
					m_SidebarButtons.Add(pPResearchLogButton);
				}
			}
		}

		public void OnResearchLogButtonClicked(PPResearchLogButton button)
		{
			if (m_SidebarButtons.Contains(button))
			{
				HandleSidebarClicked(button.Index);
			}
			else if (m_TabButtons.Contains(button))
			{
				HandleTabClicked(button.Index);
			}
		}

		private void HandleSidebarClicked(int entryIndex)
		{
			if (m_IsLocked)
			{
				return;
			}
			m_SelectedEntryIndex = entryIndex;
			foreach (PPResearchLogButton sidebarButton in m_SidebarButtons)
			{
				sidebarButton.SetSelected(sidebarButton.Index == entryIndex);
			}
			if (m_Entries != null && entryIndex >= 0 && entryIndex < m_Entries.Count)
			{
				PPClozeNoteEntry pPClozeNoteEntry = m_Entries[entryIndex];
				ShowTitle(pPClozeNoteEntry.TitleKey);
				ShowDetail(pPClozeNoteEntry.DetailKey);
				BuildQuestions(pPClozeNoteEntry);
				BuildTabs(pPClozeNoteEntry);
				if (pPClozeNoteEntry.Questions.Count > 0)
				{
					HandleTabClicked(GetFocusQuestionIndex(pPClozeNoteEntry));
				}
			}
		}

		private static int GetFocusQuestionIndex(PPClozeNoteEntry entry)
		{
			for (int i = 0; i < entry.Questions.Count; i++)
			{
				PPClozeQuestionMeta pPClozeQuestionMeta = entry.Questions[i];
				if (pPClozeQuestionMeta != null && !PPClozeNoteProgress.IsQuestionCompleted(pPClozeQuestionMeta.SentenceKey))
				{
					return i;
				}
			}
			return 0;
		}

		private void BuildQuestions(PPClozeNoteEntry entry)
		{
			ClearQuestions();
			for (int i = 0; i < entry.Questions.Count; i++)
			{
				PPClozeQuestionMeta pPClozeQuestionMeta = entry.Questions[i];
				if (pPClozeQuestionMeta != null)
				{
					PPClozeQuestionView pPClozeQuestionView = UnityEngine.Object.Instantiate(m_QuestionPrefab, m_QuestionContainer);
					pPClozeQuestionView.Setup(pPClozeQuestionMeta);
					pPClozeQuestionView.OnBlankLocked += HandleBlankLocked;
					pPClozeQuestionView.OnSolved += HandleQuestionSolved;
					pPClozeQuestionView.OnCompleted += HandleQuestionCompleted;
					pPClozeQuestionView.OnSuccessEffectStarted += HandleSuccessEffectStarted;
					pPClozeQuestionView.OnSuccessEffectFinished += HandleSuccessEffectFinished;
					pPClozeQuestionView.OnFilledWrong += HandleFilledWrong;
					pPClozeQuestionView.gameObject.SetActive(value: false);
					m_QuestionViews.Add(pPClozeQuestionView);
				}
			}
		}

		private void BuildTabs(PPClozeNoteEntry entry)
		{
			ClearButtons(m_TabButtons, m_TabContainer);
			for (int num = entry.Questions.Count - 1; num >= 0; num--)
			{
				PPClozeQuestionMeta pPClozeQuestionMeta = entry.Questions[num];
				if (pPClozeQuestionMeta != null)
				{
					PPResearchLogButton pPResearchLogButton = UnityEngine.Object.Instantiate(m_TabItemPrefab, m_TabContainer);
					pPResearchLogButton.Setup(num, pPClozeQuestionMeta.Ordinal.ToString(), this);
					pPResearchLogButton.SetInteractable(IsQuestionUnlocked(entry, num));
					m_TabButtons.Add(pPResearchLogButton);
				}
			}
		}

		private void HandleTabClicked(int questionIndex)
		{
			if (m_IsLocked || !IsQuestionUnlocked(GetSelectedEntry(), questionIndex))
			{
				return;
			}
			foreach (PPResearchLogButton tabButton in m_TabButtons)
			{
				tabButton.SetSelected(tabButton.Index == questionIndex);
			}
			for (int i = 0; i < m_QuestionViews.Count; i++)
			{
				m_QuestionViews[i].gameObject.SetActive(i == questionIndex);
			}
		}

		private void HandleBlankLocked(PPClozeQuestionMeta question, int blankIndex, string keyword)
		{
			if (question != null)
			{
				PPClozeNoteProgress.SetBlankAnswer(question.SentenceKey, blankIndex, keyword);
				Singleton<PPMainApplication>.Instance.SaveLoadManager?.RequestAutoSave();
			}
		}

		private void HandleQuestionSolved(PPClozeQuestionMeta question)
		{
			if (question != null)
			{
				PPClozeNoteProgress.MarkQuestionCompleted(question.SentenceKey);
				Singleton<PPMainApplication>.Instance.SaveLoadManager?.RequestAutoSave();
				RefreshTabLocks();
			}
		}

		private void HandleQuestionCompleted(PPClozeQuestionMeta question)
		{
			if (m_QuestionViews.Count == 0 || !m_QuestionViews.All((PPClozeQuestionView v) => v != null && v.IsCompleted))
			{
				int num = m_QuestionViews.FindIndex((PPClozeQuestionView v) => v != null && v.Question == question);
				if (num >= 0 && num + 1 < m_QuestionViews.Count)
				{
					HandleTabClicked(num + 1);
				}
			}
			else
			{
				if (m_Entries == null || m_SelectedEntryIndex < 0 || m_SelectedEntryIndex >= m_Entries.Count)
				{
					return;
				}
				foreach (PPResearchLogButton sidebarButton in m_SidebarButtons)
				{
					if (sidebarButton != null && sidebarButton.Index == m_SelectedEntryIndex)
					{
						sidebarButton.SetCompleted(isCompleted: true);
					}
				}
				int num2 = CountCompletedEntries();
				DialogueTree rewardDialogue = ((m_Meta != null) ? m_Meta.GetRewardDialogueForLevel(num2) : null);
				RunEntryRewardFlow(num2, rewardDialogue).Forget();
			}
		}

		private PPClozeNoteEntry GetSelectedEntry()
		{
			if (m_Entries == null || m_SelectedEntryIndex < 0 || m_SelectedEntryIndex >= m_Entries.Count)
			{
				return null;
			}
			return m_Entries[m_SelectedEntryIndex];
		}

		private static bool IsQuestionUnlocked(PPClozeNoteEntry entry, int questionIndex)
		{
			if (entry == null || questionIndex >= entry.Questions.Count)
			{
				return false;
			}
			if (questionIndex <= 0)
			{
				return true;
			}
			PPClozeQuestionMeta pPClozeQuestionMeta = entry.Questions[questionIndex - 1];
			if (pPClozeQuestionMeta != null)
			{
				return PPClozeNoteProgress.IsQuestionCompleted(pPClozeQuestionMeta.SentenceKey);
			}
			return false;
		}

		private void RefreshTabLocks()
		{
			PPClozeNoteEntry selectedEntry = GetSelectedEntry();
			if (selectedEntry == null)
			{
				return;
			}
			foreach (PPResearchLogButton tabButton in m_TabButtons)
			{
				if (tabButton != null)
				{
					tabButton.SetInteractable(IsQuestionUnlocked(selectedEntry, tabButton.Index));
				}
			}
		}

		private int CountCompletedEntries()
		{
			if (!(m_Meta != null))
			{
				return 0;
			}
			return m_Meta.CountCompletedEntries();
		}

		private static bool IsEntryCompleted(PPClozeNoteEntry entry)
		{
			return PPClozeNoteMeta.IsEntryCompleted(entry);
		}

		private async UniTaskVoid RunEntryRewardFlow(int newFavorability, DialogueTree rewardDialogue)
		{
			m_IsLocked = true;
			CancellationToken token = this.GetCancellationTokenOnDestroy();
			await AnimateProgressTo(newFavorability);
			await UniTask.Delay(TimeSpan.FromSeconds(m_PostCompletePause), ignoreTimeScale: false, PlayerLoopTiming.Update, token);
			OnCancel();
			m_OnRequestCloseHost?.Invoke();
			if (rewardDialogue != null)
			{
				Singleton<PPMainApplication>.Instance.StartDialogue(rewardDialogue.name, () =>
				{
					AddEntryCompletedCondition(newFavorability);
				});
			}
			else
			{
				AddEntryCompletedCondition(newFavorability);
			}
		}

		private static void AddEntryCompletedCondition(int completedEntryCount)
		{
			Singleton<PPMainApplication>.Instance.StoryManager.AddCompletedConditionId("seven-stories-completed-" + completedEntryCount);
		}

		private void SyncEntryCompletedConditions()
		{
			int num = CountCompletedEntries();
			for (int i = 1; i <= num; i++)
			{
				AddEntryCompletedCondition(i);
			}
		}

		private async UniTask AnimateProgressTo(int targetValue)
		{
			SetProgressToggles(targetValue);
			Singleton<PPMainApplication>.Instance.AudioManager?.PlayOneShot(m_SfxRef_ProgressUp);
			await UniTask.Delay(TimeSpan.FromSeconds(m_ProgressAnimDuration), ignoreTimeScale: false, PlayerLoopTiming.Update, this.GetCancellationTokenOnDestroy());
		}

		private void InitProgressToggles()
		{
			SetProgressToggles(CountCompletedEntries());
		}

		private void SetProgressToggles(int count)
		{
			for (int i = 0; i < m_ProgressToggles.Count; i++)
			{
				if (!(m_ProgressToggles[i] == null))
				{
					m_ProgressToggles[i].SetIsOnWithoutNotify(i < count);
				}
			}
		}

		private void HandleSuccessEffectStarted(PPClozeQuestionView view)
		{
			m_IsLocked = true;
			Singleton<PPMainApplication>.Instance.AudioManager?.PlayOneShot(m_SfxRef_QuestionSolved);
		}

		private void HandleFilledWrong(PPClozeQuestionView view)
		{
			Singleton<PPMainApplication>.Instance.AudioManager?.PlayOneShot(m_SfxRef_WrongAnswer);
		}

		private void HandleSuccessEffectFinished(PPClozeQuestionView view)
		{
			m_IsLocked = false;
		}

		public override void HandleOnCloseClick()
		{
			if (!m_IsLocked)
			{
				base.HandleOnCloseClick();
			}
		}

		private void ShowTitle(string titleKey)
		{
			if (!(m_TitleDisplay == null))
			{
				m_TitleDisplay.enabled = true;
				m_TitleDisplay.StringReference = CreateEntry(titleKey);
				m_TitleDisplay.RefreshString();
			}
		}

		private void ShowDetail(string detailKey)
		{
			if (!(m_DetailDisplay == null))
			{
				m_DetailDisplay.enabled = true;
				m_DetailDisplay.StringReference = CreateEntry(detailKey);
				m_DetailDisplay.RefreshString();
			}
		}

		private void ClearDetail()
		{
			ClearLocalizedDisplay(m_TitleDisplay);
			if (m_DetailDisplay != null)
			{
				m_DetailDisplay.StringReference = new LocalizedString();
				m_DetailDisplay.enabled = false;
			}
			if (m_DetailText != null)
			{
				m_DetailText.text = string.Empty;
			}
		}

		private static void ClearLocalizedDisplay(LocalizeStringEvent display)
		{
			if (!(display == null))
			{
				display.StringReference = new LocalizedString();
				display.enabled = false;
				TMP_Text componentInChildren = display.GetComponentInChildren<TMP_Text>(includeInactive: true);
				if (componentInChildren != null)
				{
					componentInChildren.text = string.Empty;
				}
			}
		}

		private void ClearTabs()
		{
			ClearButtons(m_TabButtons, m_TabContainer);
		}

		private void ClearQuestions()
		{
			foreach (PPClozeQuestionView questionView in m_QuestionViews)
			{
				if (questionView != null)
				{
					questionView.OnBlankLocked -= HandleBlankLocked;
					questionView.OnSolved -= HandleQuestionSolved;
					questionView.OnCompleted -= HandleQuestionCompleted;
					questionView.OnSuccessEffectStarted -= HandleSuccessEffectStarted;
					questionView.OnSuccessEffectFinished -= HandleSuccessEffectFinished;
					questionView.OnFilledWrong -= HandleFilledWrong;
					UnityEngine.Object.Destroy(questionView.gameObject);
				}
			}
			m_QuestionViews.Clear();
			if (!(m_QuestionContainer != null))
			{
				return;
			}
			foreach (Transform item in m_QuestionContainer)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}

		private void ClearButtons(List<PPResearchLogButton> buttons, Transform container)
		{
			foreach (PPResearchLogButton button in buttons)
			{
				if (button != null)
				{
					UnityEngine.Object.Destroy(button.gameObject);
				}
			}
			buttons.Clear();
			if (!(container != null))
			{
				return;
			}
			foreach (Transform item in container)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}

		private static LocalizedString CreateEntry(string key)
		{
			return new LocalizedString("Web", key);
		}
	}
}
