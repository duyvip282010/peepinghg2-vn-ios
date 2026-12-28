using System;
using UnityEngine;

namespace PeepingHG2.Keyword
{
	[Serializable]
	public class KeywordCotent_Sprite : IKeywordCotent<Sprite>
	{
		[SerializeField]
		private string _keyword = "Key_";

		[SerializeField]
		private Sprite _content;

		public string Keyword
		{
			get
			{
				return _keyword;
			}
			set
			{
				_keyword = value;
			}
		}

		public Sprite Content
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
