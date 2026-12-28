using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using LuXuan.DialogueSystem;
using PeepingHG2.DialogueSystem;
using PeepingHG2.Event;
using PeepingHG2.Keyword;
using PeepingHG2.Model;
using PeepingHG2.SaveSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.Manager
{
	public class PPCharacterSettingManager : PPMangerBase
	{
		private Dictionary<string, IDialogueActorSettings> m_DialogueActorNameMap;

		private DialogueActorSettingProvider_Keyword m_DialogueActorSettingProvider;

		public PPCharacterSettingsModel CharacterSettingsModel { get; private set; }

		public PPCharacterDatabaseModel CharacterDatabaseModel { get; private set; }

		public static PPCharacterSettingManager Create(PPDefaultCharacterSettingsMeta defaultMeta, PPEventCharacterSettingsMeta eventMeta, DialogueActorSettingProvider_Keyword dialogueActorSettingProvider, PPCharacterDatabase characterDatabase)
		{
			return new PPCharacterSettingManager(defaultMeta, eventMeta, dialogueActorSettingProvider, characterDatabase);
		}

		private PPCharacterSettingManager(PPDefaultCharacterSettingsMeta defaultMeta, PPEventCharacterSettingsMeta eventMeta, DialogueActorSettingProvider_Keyword dialogueActorSettingProvider, PPCharacterDatabase characterDatabase)
		{
			CharacterSettingsModel = PPCharacterSettingsModel.Create(defaultMeta, eventMeta);
			m_DialogueActorSettingProvider = dialogueActorSettingProvider;
			m_DialogueActorNameMap = new Dictionary<string, IDialogueActorSettings>();
			CharacterDatabaseModel = PPCharacterDatabaseModel.Create(characterDatabase);
		}

		public override async void Reload(SavedRecordData_Game data = null, PPSimpleEvent finish = null)
		{
			await ReloadDialogueActorSetting();
			base.Reload(data, finish);
		}

		private async UniTask ReloadDialogueActorSetting()
		{
			await UniTask.WaitUntil(() => m_DialogueActorSettingProvider.IsInitialized);
			foreach (IDialogueActorSettings item in m_DialogueActorSettingProvider.GetAll())
			{
				m_DialogueActorNameMap[item.Actor.ToString()] = item;
			}
		}

		public PPCharacterSettingModel GetSettingByChapter(int chapter, int part)
		{
			return CharacterSettingsModel.GetSettingByChapter(chapter, part);
		}

		public PPCharacterSettingModel GetSettingByEvent(string eventId)
		{
			return CharacterSettingsModel.GetSettingByEvent(eventId);
		}

		public bool HasDialogueActorSetting(string actorName)
		{
			if (!string.IsNullOrEmpty(actorName))
			{
				return m_DialogueActorNameMap.ContainsKey(actorName);
			}
			return false;
		}

		public IDialogueActorSettings GetDialogueActorSetting(string actorName)
		{
			if (m_DialogueActorNameMap.TryGetValue(actorName, out var value))
			{
				return value;
			}
			PPLog.Error("[PPCharacterSettingManager] GetDialogueActorSetting failed, actorName: " + actorName);
			return null;
		}

		public LocalizedString GetCharacterName(string actorName)
		{
			DialogueActorSettings_Keyword dialogueActorSettings_Keyword = GetDialogueActorSetting(actorName) as DialogueActorSettings_Keyword;
			LocalizedString result = dialogueActorSettings_Keyword.DefaultNameKeyword;
			for (int num = dialogueActorSettings_Keyword.NameKeywords.Length - 1; num >= 0; num--)
			{
				KeywordCotent_LocalizedString keywordCotent_LocalizedString = dialogueActorSettings_Keyword.NameKeywords[num];
				string keyword = keywordCotent_LocalizedString.Keyword;
				if (!string.IsNullOrEmpty(keyword) && m_KeywordManager.HasCompletedKeyId(keyword))
				{
					result = keywordCotent_LocalizedString.Content;
					break;
				}
			}
			return result;
		}

		public LocalizedString GetCharacterRealName(string actorName)
		{
			DialogueActorSettings_Keyword dialogueActorSettings_Keyword = GetDialogueActorSetting(actorName) as DialogueActorSettings_Keyword;
			LocalizedString defaultNameKeyword = dialogueActorSettings_Keyword.DefaultNameKeyword;
			if (dialogueActorSettings_Keyword.NameKeywords.Length < 1)
			{
				return defaultNameKeyword;
			}
			int num = dialogueActorSettings_Keyword.NameKeywords.Length;
			return dialogueActorSettings_Keyword.NameKeywords[num - 1].Content;
		}

		public LocalizedString GetCharacterMessengerStatus(string characterKey)
		{
			return GetCharacterData(characterKey)?.Status_Messenger;
		}

		public bool TryGetMessengerDisplayName(string characterKey, out LocalizedString displayName)
		{
			displayName = null;
			PPCharacterDataModel characterData = GetCharacterData(characterKey);
			if (characterData == null || characterData.DisplayName_Messenger == null || characterData.DisplayName_Messenger.IsEmpty)
			{
				return false;
			}
			displayName = characterData.DisplayName_Messenger;
			return true;
		}

		public PPCharacterDataModel GetCharacterData(string characterKey)
		{
			return CharacterDatabaseModel.GetCharacterData(characterKey);
		}

		public Sprite GetCurrentInvestigationPortrait(string characterKey)
		{
			return GetCurrentInvestigationPortraitEntry(characterKey)?.Portrait;
		}

		public bool ShouldUseNormalInvestigationPortraitItem(string characterKey)
		{
			return GetCurrentInvestigationPortraitEntry(characterKey)?.UseNormalPortraitItem ?? false;
		}

		private PPCharacterInvestigationPortrait GetCurrentInvestigationPortraitEntry(string characterKey)
		{
			PPCharacterDataModel characterData = GetCharacterData(characterKey);
			if (characterData == null)
			{
				return null;
			}
			PPCharacterInvestigationPortrait result = null;
			foreach (PPCharacterInvestigationPortrait characterPortrait_Investigation in characterData.CharacterPortrait_Investigations)
			{
				if (IsInvestigationPortraitUnlocked(characterPortrait_Investigation))
				{
					result = characterPortrait_Investigation;
				}
			}
			return result;
		}

		private bool IsInvestigationPortraitUnlocked(PPCharacterInvestigationPortrait portrait)
		{
			if (portrait == null)
			{
				return false;
			}
			bool result = false;
			if (!PPKeywordId.IsNullOrEmpty(portrait.KeywordId))
			{
				result = true;
				if (!m_KeywordManager.HasCompletedKeyId(portrait.KeywordId.Id))
				{
					return false;
				}
			}
			if (portrait.RequiredConditionIds != null)
			{
				foreach (string requiredConditionId in portrait.RequiredConditionIds)
				{
					if (!string.IsNullOrWhiteSpace(requiredConditionId))
					{
						result = true;
						if (!m_StoryManager.HasCompletedConditionId(requiredConditionId.Trim()))
						{
							return false;
						}
					}
				}
			}
			return result;
		}

		public Sprite GetMessengerPortrait(string characterKey)
		{
			return GetCharacterData(characterKey)?.CharacterPortrait_Messenger;
		}

		public Sprite GetXPortrait(string characterKey)
		{
			return GetCharacterData(characterKey)?.CharacterPortrait_X;
		}
	}
}
