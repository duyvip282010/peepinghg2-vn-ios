using System.Collections.Generic;
using Common.Utilities;
using HowTungTung;
using LuXuan.DialogueSystem;
using PeepingHG2.Manager;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.View
{
	public class PPMenuView_DialogueHistory : PPPageViewBase
	{
		[SerializeField]
		private VerticalInfiniteScrollView m_ScrollView;

		private string[] m_SpeakerNames;

		private string[] m_DialogueTexts;

		private int m_Count;

		private bool m_PendingApply;

		public void UpdateView(IReadOnlyList<DialogueHistoryEntry> entries)
		{
			ResolveLocalizedTexts(entries);
			m_PendingApply = true;
		}

		public void HandleCloseClick()
		{
			OnCancel();
		}

		protected override void OnOpening()
		{
			base.OnOpening();
			if (m_PendingApply)
			{
				m_PendingApply = false;
				ApplyToScrollView();
			}
		}

		private void ApplyToScrollView()
		{
			m_ScrollView.Initialize();
			RectTransform content = m_ScrollView.scrollRect.content;
			content.anchorMin = new Vector2(0f, 1f);
			content.anchorMax = new Vector2(1f, 1f);
			content.pivot = new Vector2(0.5f, 1f);
			Canvas.ForceUpdateCanvases();
			m_ScrollView.Clear();
			if (m_Count != 0)
			{
				float width = content.rect.width;
				PPMenuView_DialogueHistoryItem pPMenuView_DialogueHistoryItem = m_ScrollView.cellPrefab as PPMenuView_DialogueHistoryItem;
				for (int i = 0; i < m_Count; i++)
				{
					float y = pPMenuView_DialogueHistoryItem.MeasureHeight(m_SpeakerNames[i], m_DialogueTexts[i], width);
					PPMenuView_DialogueHistoryItemPayload data = new PPMenuView_DialogueHistoryItemPayload(m_SpeakerNames[i], m_DialogueTexts[i]);
					m_ScrollView.Add(new InfiniteCellData(new Vector2(0f, y), data));
				}
				m_ScrollView.Refresh();
				m_ScrollView.SnapLast(0f);
			}
		}

		private static string ResolveSpeakerName(DialogueActorId actorId, PPCharacterSettingManager charSettingManager, IDialogueTextFormatter textFormatter)
		{
			if (actorId == "Protagonist" && textFormatter.TryGetArgument("ProtagonistName", out var value) && !string.IsNullOrEmpty(value))
			{
				return value;
			}
			if (charSettingManager == null)
			{
				if (!(Singleton<PPGalleryApplication>.Instance != null))
				{
					return actorId.Id;
				}
				return Singleton<PPGalleryApplication>.Instance.GetActorName(actorId);
			}
			try
			{
				LocalizedString characterName = charSettingManager.GetCharacterName(actorId.Id);
				if (characterName != null)
				{
					return textFormatter.FormatLocalizedString(characterName);
				}
			}
			catch
			{
			}
			return actorId.Id;
		}

		private void ResolveLocalizedTexts(IReadOnlyList<DialogueHistoryEntry> entries)
		{
			m_Count = entries?.Count ?? 0;
			m_SpeakerNames = new string[m_Count];
			m_DialogueTexts = new string[m_Count];
			if (m_Count != 0)
			{
				PPCharacterSettingManager charSettingManager = ((Singleton<PPMainApplication>.Instance != null) ? Singleton<PPMainApplication>.Instance.CharacterSettingManager : null);
				IDialogueTextFormatter dialogueTextFormatter = Singleton<PPCoreApplication>.Instance.DialogueTextFormatter;
				for (int i = 0; i < m_Count; i++)
				{
					DialogueHistoryEntry dialogueHistoryEntry = entries[i];
					m_SpeakerNames[i] = ResolveSpeakerName(dialogueHistoryEntry.ActorId, charSettingManager, dialogueTextFormatter);
					LocalizedString localizedString = new LocalizedString
					{
						TableReference = dialogueHistoryEntry.LocaleId.Table,
						TableEntryReference = dialogueHistoryEntry.LocaleId.TableEntry
					};
					m_DialogueTexts[i] = dialogueTextFormatter.FormatLocalizedString(localizedString);
				}
			}
		}
	}
}
