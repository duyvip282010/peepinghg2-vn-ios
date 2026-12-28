namespace PeepingHG2.Model
{
	public class PPKeywordModel
	{
		public PPKeyGroupKeywordModel KeyGroup { get; private set; }

		public string Keyword { get; private set; }

		public string DescKey { get; private set; }

		public string DisplayKey
		{
			get
			{
				if (!string.IsNullOrEmpty(DescKey))
				{
					return DescKey;
				}
				return Keyword;
			}
		}

		public string RowGroup { get; private set; }

		public bool IsNew { get; private set; }

		public static PPKeywordModel Create(string keyword, PPKeyGroupKeywordModel keyGroup)
		{
			return new PPKeywordModel(keyword, null, null, isNew: false, keyGroup);
		}

		public static PPKeywordModel Create(string keyword, bool isNew, PPKeyGroupKeywordModel keyGroup)
		{
			return new PPKeywordModel(keyword, null, null, isNew, keyGroup);
		}

		public static PPKeywordModel Create(string keyword, string descKey, PPKeyGroupKeywordModel keyGroup)
		{
			return new PPKeywordModel(keyword, descKey, null, isNew: false, keyGroup);
		}

		public static PPKeywordModel Create(string keyword, string descKey, string rowGroup, PPKeyGroupKeywordModel keyGroup)
		{
			return new PPKeywordModel(keyword, descKey, rowGroup, isNew: false, keyGroup);
		}

		private PPKeywordModel(string keyword, string descKey, string rowGroup, bool isNew, PPKeyGroupKeywordModel keyGroup)
		{
			Keyword = keyword;
			DescKey = descKey;
			RowGroup = rowGroup;
			IsNew = isNew;
			KeyGroup = keyGroup;
		}

		public void SetIsNew(bool isNew)
		{
			IsNew = isNew;
		}
	}
}
