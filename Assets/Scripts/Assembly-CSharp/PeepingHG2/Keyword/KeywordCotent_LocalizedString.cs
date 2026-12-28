using System;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.Keyword
{
	[Serializable]
	public class KeywordCotent_LocalizedString : IKeywordCotent<LocalizedString>
	{
		[SerializeField]
		private PPKeywordId _keyword = new PPKeywordId();

		[SerializeField]
		private LocalizedString _content;

		public string Keyword
		{
			get
			{
				return _keyword.Id;
			}
			set
			{
				_keyword = new PPKeywordId(value);
			}
		}

		public LocalizedString Content
		{
			get
			{
				return _content;
			}
			set
			{
				_content = value;
			}
		}
	}
}
