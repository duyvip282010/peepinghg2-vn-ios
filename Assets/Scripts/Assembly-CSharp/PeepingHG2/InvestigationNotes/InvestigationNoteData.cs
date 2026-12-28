using PeepingHG2.Keyword;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.InvestigationNotes
{
	[CreateAssetMenu(fileName = "InvestigationNoteData", menuName = "PeepingHG2/InvestigationNoteData")]
	public class InvestigationNoteData : ScriptableObject, IInvestigationNoteData
	{
		[SerializeField]
		private InvestigationNoteCharacterEnum _character;

		[Tooltip("調查記錄中頭像的排序，數字越小越優先。")]
		[SerializeField]
		private int _order;

		[Tooltip("沒有獲得任何關鍵字時，要使用的名稱，也是預設的名稱。")]
		[SerializeField]
		private LocalizedString _characterName_NoKeyword;

		[Tooltip("根據獲得的關鍵字，來決定要使用哪個名稱。會依據排序從 0 開始往後決定優先序，假設獲得所有關鍵字的話，會使用最後面的名稱。")]
		[SerializeField]
		private KeywordCotent_LocalizedString[] _characterName_Keywords;

		[Tooltip("根據獲得的關鍵字，來決定是否要顯示頭像。")]
		[SerializeField]
		private KeywordCotent_Sprite _characterPortrait_Keyword;

		[SerializeField]
		private InvestigationNoteInfoGroup[] _infoGroups;

		private IKeywordRepository _keywordRepository;

		public InvestigationNoteCharacterEnum Character => _character;

		public int Order => _order;

		public void SetKeywordRepository(IKeywordRepository keywordRepository)
		{
			_keywordRepository = keywordRepository;
			InvestigationNoteInfoGroup[] infoGroups = _infoGroups;
			for (int i = 0; i < infoGroups.Length; i++)
			{
				infoGroups[i].SetKeywordRepository(keywordRepository);
			}
		}

		public IInvestigationNoteData DeepCopy()
		{
			InvestigationNoteData investigationNoteData = Object.Instantiate(this);
			investigationNoteData.name = name;
			return investigationNoteData;
		}

		public string GetCharacterName()
		{
			string localizedString = _characterName_NoKeyword.GetLocalizedString();
			for (int num = _characterName_Keywords.Length - 1; num >= 0; num--)
			{
				KeywordCotent_LocalizedString keywordCotent_LocalizedString = _characterName_Keywords[num];
				if (!string.IsNullOrEmpty(keywordCotent_LocalizedString.Keyword) && _keywordRepository.ContainsKeyword(keywordCotent_LocalizedString.Keyword))
				{
					localizedString = keywordCotent_LocalizedString.Content.GetLocalizedString();
					break;
				}
			}
			return localizedString;
		}

		public bool IsPortraitKeywordNew()
		{
			if (_keywordRepository.TryGetKeyword(_characterPortrait_Keyword.Keyword, out var data))
			{
				return data.IsNew;
			}
			return false;
		}

		public void SetPortraitKeyword(bool isNew)
		{
			if (_keywordRepository.TryGetKeyword(_characterPortrait_Keyword.Keyword, out var data))
			{
				data.IsNew = isNew;
			}
		}

		public bool TryGetCharacterPortrait(out Sprite sprite)
		{
			if (_keywordRepository.ContainsKeyword(_characterPortrait_Keyword.Keyword))
			{
				sprite = _characterPortrait_Keyword.Content;
				return true;
			}
			sprite = null;
			return false;
		}

		public InvestigationNoteInfoGroup[] GetInfoGroups()
		{
			return _infoGroups;
		}

		public InvestigationNoteInfoGroup FindInfoGroup(InvestigationNoteInfoGroupType groupType)
		{
			for (int i = 0; i < _infoGroups.Length; i++)
			{
				if (_infoGroups[i].GroupType == groupType)
				{
					return _infoGroups[i];
				}
			}
			return null;
		}

		public bool HaveAnyKeyword()
		{
			KeywordCotent_LocalizedString[] characterName_Keywords = _characterName_Keywords;
			foreach (KeywordCotent_LocalizedString keywordCotent_LocalizedString in characterName_Keywords)
			{
				if (_keywordRepository.ContainsKeyword(keywordCotent_LocalizedString.Keyword))
				{
					return true;
				}
			}
			if (_keywordRepository.ContainsKeyword(_characterPortrait_Keyword.Keyword))
			{
				return true;
			}
			InvestigationNoteInfoGroup[] infoGroups = _infoGroups;
			for (int i = 0; i < infoGroups.Length; i++)
			{
				if (infoGroups[i].HaveAnyKeyword())
				{
					return true;
				}
			}
			return false;
		}

		public bool HaveAnyNewKeyword()
		{
			if (_keywordRepository.TryGetKeyword(_characterPortrait_Keyword.Keyword, out var data) && data.IsNew)
			{
				return true;
			}
			InvestigationNoteInfoGroup[] infoGroups = _infoGroups;
			for (int i = 0; i < infoGroups.Length; i++)
			{
				if (infoGroups[i].HaveAnyNewKeyword())
				{
					return true;
				}
			}
			return false;
		}
	}
}
