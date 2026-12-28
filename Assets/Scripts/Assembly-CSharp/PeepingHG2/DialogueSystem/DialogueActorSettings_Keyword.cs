using System;
using LuXuan.DialogueSystem;
using LuXuan.Localization;
using PeepingHG2.Keyword;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.DialogueSystem
{
	[CreateAssetMenu(fileName = "DialogueActorSettings_Keyword", menuName = "PeepingHG2/DialogueActorSettings_Keyword")]
	public class DialogueActorSettings_Keyword : ScriptableObject, IDialogueActorSettings
	{
		[SerializeField]
		private DialogueActorId _actor;

		[Header("沒有獲得任何關鍵字時，要使用的名稱，也是預設的名稱。")]
		[SerializeField]
		private LocalizedString _name_NoKeyword;

		[Header("根據獲得的關鍵字，來決定要使用哪個名稱。會依據排序從 0 開始往後決定優先序，假設獲得所有關鍵字的話，會使用最後面的名稱。")]
		[SerializeField]
		private KeywordCotent_LocalizedString[] _name_Keywords;

		[SerializeField]
		private DialoguePortraitSettings[] _portraitSettings;

		private IKeywordRepository _keywordRepository;

		public DialogueActorId Actor => _actor;

		public LocalizedString DefaultNameKeyword => _name_NoKeyword;

		public KeywordCotent_LocalizedString[] NameKeywords => _name_Keywords;

		internal void SetKeywordRepository(IKeywordRepository keywordRepository)
		{
			_keywordRepository = keywordRepository;
		}

		public DialogueStringParams GetNameStringParams()
		{
			if (_actor == "Protagonist")
			{
				return new DialogueStringParams(new LocalizationKey("UI", "ProtagonistName"), new LocalizationArguments(null));
			}
			LocalizedString localizedString = _name_NoKeyword;
			for (int num = _name_Keywords.Length - 1; num >= 0; num--)
			{
				KeywordCotent_LocalizedString keywordCotent_LocalizedString = _name_Keywords[num];
				if (!string.IsNullOrEmpty(keywordCotent_LocalizedString.Keyword) && _keywordRepository.ContainsKeyword(keywordCotent_LocalizedString.Keyword))
				{
					localizedString = keywordCotent_LocalizedString.Content;
					break;
				}
			}
			return new DialogueStringParams(new LocalizationKey((Guid)localizedString.TableReference, (long)localizedString.TableEntryReference), new LocalizationArguments(localizedString.Arguments, localizedString));
		}

		public DialoguePortraitSettings GetPortraitSettings(DialoguePortraitId id)
		{
			if (DialoguePortraitId.IsNullOrEmpty(id))
			{
				return default;
			}
			DialoguePortraitSettings[] portraitSettings = _portraitSettings;
			for (int i = 0; i < portraitSettings.Length; i++)
			{
				DialoguePortraitSettings result = portraitSettings[i];
				if (result.PortraitId == id)
				{
					return result;
				}
			}
			return default;
		}
	}
}
