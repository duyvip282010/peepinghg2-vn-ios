using System.Collections.Generic;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;

namespace PeepingHG2.View
{
	public class PPResearchLogView : PPBaseWebpageView, IPPResearchLogButtonDelegate
	{
		[Header("資料來源")]
		[SerializeField]
		private PPResearchLogMeta m_Meta;

		[Header("左側邊欄")]
		[Tooltip("條目按鈕的容器")]
		[SerializeField]
		private Transform m_SidebarContainer;

		[Tooltip("條目按鈕 prefab（需掛 PPResearchLogButton）")]
		[SerializeField]
		private PPResearchLogButton m_SidebarItemPrefab;

		[Header("標題欄")]
		[Tooltip("副標題按鈕的容器")]
		[SerializeField]
		private Transform m_TitleContainer;

		[Tooltip("副標題按鈕 prefab（需掛 PPResearchLogButton）")]
		[SerializeField]
		private PPResearchLogButton m_TitleItemPrefab;

		[Header("內容")]
		[SerializeField]
		private LocalizeStringEvent m_ContentDisplay;

		[Tooltip("內容文字元件，用於清空顯示")]
		[SerializeField]
		private TMP_Text m_ContentText;

		[Header("選中文字同步")]
		[Tooltip("同步顯示當前選中側欄條目的文字（無選中時清空）")]
		[SerializeField]
		private TMP_Text m_SelectedEntryLabel;

		[Tooltip("同步顯示當前選中副標題的文字（無選中時清空）")]
		[SerializeField]
		private TMP_Text m_SelectedTitleLabel;

		[Tooltip("副標題同步文字有內容時開啟、被清空時關閉的物件（可留空）")]
		[SerializeField]
		private GameObject m_SelectedTitleLabelRoot;

		private readonly List<PPResearchLogButton> m_SidebarButtons = new List<PPResearchLogButton>();

		private readonly List<PPResearchLogButton> m_TitleButtons = new List<PPResearchLogButton>();

		private int m_SelectedEntryIndex = -1;

		private LocalizeStringEvent m_SyncedEntryEvent;

		private LocalizeStringEvent m_SyncedTitleEvent;

		public override void UpdateView()
		{
			BuildSidebar();
			m_SelectedEntryIndex = -1;
			ClearTitles();
			ClearContent();
			SyncSelectedLabel(ref m_SyncedEntryEvent, null, OnSelectedEntryStringUpdated);
			SyncSelectedLabel(ref m_SyncedTitleEvent, null, OnSelectedTitleStringUpdated);
		}

		private void BuildSidebar()
		{
			ClearButtons(m_SidebarButtons, m_SidebarContainer);
			if (m_Meta == null)
			{
				return;
			}
			for (int i = 0; i < m_Meta.Entries.Count; i++)
			{
				PPResearchLogEntry pPResearchLogEntry = m_Meta.Entries[i];
				if (pPResearchLogEntry != null)
				{
					PPResearchLogButton pPResearchLogButton = Object.Instantiate(m_SidebarItemPrefab, m_SidebarContainer);
					pPResearchLogButton.Setup(i, CreateEntry(pPResearchLogEntry.sidebarKey), this);
					m_SidebarButtons.Add(pPResearchLogButton);
				}
			}
		}

		public void OnResearchLogButtonClicked(PPResearchLogButton button)
		{
			if (m_SidebarButtons.Contains(button))
			{
				HandleSidebarClicked(button);
			}
			else if (m_TitleButtons.Contains(button))
			{
				HandleTitleClicked(button);
			}
		}

		private void HandleSidebarClicked(PPResearchLogButton clickedButton)
		{
			int num = (m_SelectedEntryIndex = clickedButton.Index);
			foreach (PPResearchLogButton sidebarButton in m_SidebarButtons)
			{
				sidebarButton.SetSelected(sidebarButton.Index == num);
			}
			SyncSelectedLabel(ref m_SyncedEntryEvent, clickedButton, OnSelectedEntryStringUpdated);
			SyncSelectedLabel(ref m_SyncedTitleEvent, null, OnSelectedTitleStringUpdated);
			BuildTitles(num);
			ClearContent();
		}

		private void BuildTitles(int entryIndex)
		{
			ClearButtons(m_TitleButtons, m_TitleContainer);
			if (m_Meta == null || entryIndex < 0 || entryIndex >= m_Meta.Entries.Count)
			{
				return;
			}
			List<PPResearchLogTopic> topics = m_Meta.Entries[entryIndex].topics;
			if (topics == null)
			{
				return;
			}
			for (int i = 0; i < topics.Count; i++)
			{
				PPResearchLogTopic pPResearchLogTopic = topics[i];
				if (pPResearchLogTopic != null)
				{
					PPResearchLogButton pPResearchLogButton = Object.Instantiate(m_TitleItemPrefab, m_TitleContainer);
					pPResearchLogButton.Setup(i, CreateEntry(pPResearchLogTopic.titleKey), this);
					m_TitleButtons.Add(pPResearchLogButton);
				}
			}
		}

		private void HandleTitleClicked(PPResearchLogButton clickedButton)
		{
			int index = clickedButton.Index;
			foreach (PPResearchLogButton titleButton in m_TitleButtons)
			{
				titleButton.SetSelected(titleButton.Index == index);
			}
			SyncSelectedLabel(ref m_SyncedTitleEvent, clickedButton, OnSelectedTitleStringUpdated);
			List<PPResearchLogTopic> topics = m_Meta.Entries[m_SelectedEntryIndex].topics;
			if (index >= 0 && index < topics.Count)
			{
				ShowContent(topics[index].contentKey);
			}
		}

		private void ShowContent(string contentKey)
		{
			if (!(m_ContentDisplay == null))
			{
				m_ContentDisplay.enabled = true;
				m_ContentDisplay.StringReference = CreateEntry(contentKey);
				m_ContentDisplay.RefreshString();
			}
		}

		private void ClearTitles()
		{
			ClearButtons(m_TitleButtons, m_TitleContainer);
		}

		private void ClearContent()
		{
			if (m_ContentDisplay != null)
			{
				m_ContentDisplay.StringReference = new LocalizedString();
				m_ContentDisplay.enabled = false;
			}
			if (m_ContentText != null)
			{
				m_ContentText.text = string.Empty;
			}
		}

		private void ClearButtons(List<PPResearchLogButton> buttons, Transform container)
		{
			foreach (PPResearchLogButton button in buttons)
			{
				if (button != null)
				{
					Object.Destroy(button.gameObject);
				}
			}
			buttons.Clear();
			if (!(container != null))
			{
				return;
			}
			foreach (Transform item in container)
			{
				Object.Destroy(item.gameObject);
			}
		}

		private void SyncSelectedLabel(ref LocalizeStringEvent syncedEvent, PPResearchLogButton button, UnityAction<string> handler)
		{
			if (syncedEvent != null)
			{
				syncedEvent.OnUpdateString.RemoveListener(handler);
			}
			syncedEvent = ((button != null) ? button.Label : null);
			if (syncedEvent != null)
			{
				syncedEvent.OnUpdateString.AddListener(handler);
				syncedEvent.RefreshString();
			}
			else
			{
				handler(string.Empty);
			}
		}

		private void OnSelectedEntryStringUpdated(string value)
		{
			if (m_SelectedEntryLabel != null)
			{
				m_SelectedEntryLabel.text = value;
			}
		}

		private void OnSelectedTitleStringUpdated(string value)
		{
			if (m_SelectedTitleLabel != null)
			{
				m_SelectedTitleLabel.text = value;
			}
			if (m_SelectedTitleLabelRoot != null)
			{
				m_SelectedTitleLabelRoot.SetActive(!string.IsNullOrEmpty(value));
			}
		}

		private static LocalizedString CreateEntry(string key)
		{
			return new LocalizedString("Web", key);
		}
	}
}
