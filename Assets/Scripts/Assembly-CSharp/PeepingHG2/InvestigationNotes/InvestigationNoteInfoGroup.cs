using System;
using PeepingHG2.Keyword;
using UnityEngine;

namespace PeepingHG2.InvestigationNotes
{
	[Serializable]
	public class InvestigationNoteInfoGroup
	{
		[SerializeField]
		private InvestigationNoteInfoGroupType _groupType;

		[SerializeField]
		private InvestigationNoteKeyword[] _keywords;

		private IKeywordRepository _keywordRepository;

		public InvestigationNoteInfoGroupType GroupType
		{
			get
			{
				return _groupType;
			}
			set
			{
				_groupType = value;
			}
		}

		public int KeywordCount => _keywords.Length;

		public void SetKeywordRepository(IKeywordRepository keywordRepository)
		{
			_keywordRepository = keywordRepository;
			InvestigationNoteKeyword[] keywords = _keywords;
			for (int i = 0; i < keywords.Length; i++)
			{
				keywords[i].SetKeywordRepository(keywordRepository);
			}
		}

		public InvestigationNoteKeyword GetKeyword(int index)
		{
			return _keywords[index];
		}

		public bool TryGetKeywordByOrder(int order, out InvestigationNoteKeyword keyword)
		{
			InvestigationNoteKeyword[] keywords = _keywords;
			foreach (InvestigationNoteKeyword investigationNoteKeyword in keywords)
			{
				if (investigationNoteKeyword.Order == order)
				{
					keyword = investigationNoteKeyword;
					return true;
				}
			}
			keyword = null;
			return false;
		}

		public bool HaveKeyword(InvestigationNoteKeyword keyword)
		{
			return _keywordRepository.ContainsKeyword(keyword.Id);
		}

		public bool HaveAnyKeyword()
		{
			InvestigationNoteKeyword[] keywords = _keywords;
			foreach (InvestigationNoteKeyword investigationNoteKeyword in keywords)
			{
				if (_keywordRepository.ContainsKeyword(investigationNoteKeyword.Id))
				{
					return true;
				}
			}
			return false;
		}

		public bool HaveAnyNewKeyword()
		{
			InvestigationNoteKeyword[] keywords = _keywords;
			for (int i = 0; i < keywords.Length; i++)
			{
				if (keywords[i].IsNew())
				{
					return true;
				}
			}
			return false;
		}
	}
}
