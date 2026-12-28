using System;
using PeepingHG2.Keyword;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.InvestigationNotes
{
	[Serializable]
	public class InvestigationNoteKeyword
	{
		[SerializeField]
		private string _id = "Key_";

		[Tooltip("在調查記錄中的排序，數字越小越靠前")]
		[SerializeField]
		private int _order;

		[SerializeField]
		private LocalizedString _content;

		private IKeywordRepository _keywordRepository;

		public string Id
		{
			get
			{
				return _id;
			}
			set
			{
				_id = value;
			}
		}

		public int Order
		{
			get
			{
				return _order;
			}
			set
			{
				_order = value;
			}
		}

		public void SetKeywordRepository(IKeywordRepository keywordRepository)
		{
			_keywordRepository = keywordRepository;
		}

		public string GetContentString()
		{
			return _content.GetLocalizedString();
		}

		public bool IsNew()
		{
			if (_keywordRepository.TryGetKeyword(_id, out var data))
			{
				return data.IsNew;
			}
			return false;
		}

		public void SetNew(bool isNew)
		{
			if (_keywordRepository.TryGetKeyword(_id, out var data))
			{
				data.IsNew = isNew;
			}
		}
	}
}
