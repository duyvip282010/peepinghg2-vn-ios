using System.Collections.Generic;
using PeepingHG2.View;

namespace PeepingHG2.Model
{
	public class PPWebpageDataModel
	{
		private readonly Dictionary<string, PPWebpageModel> _allWebpages;

		public static PPWebpageDataModel Create(PPWebpageDataMeta database)
		{
			return new PPWebpageDataModel(database);
		}

		private PPWebpageDataModel(PPWebpageDataMeta database)
		{
			_allWebpages = new Dictionary<string, PPWebpageModel>();
			if (!(database != null) || database.Webpages == null)
			{
				return;
			}
			foreach (PPWebpageMeta webpage in database.Webpages)
			{
				if (webpage != null)
				{
					PPWebpageModel pPWebpageModel = PPWebpageModel.Create(webpage);
					if (!_allWebpages.ContainsKey(pPWebpageModel.Keyword))
					{
						_allWebpages.Add(pPWebpageModel.Keyword, pPWebpageModel);
					}
				}
			}
		}

		public PPBaseWebpageView TryGetWebpage(string keyword)
		{
			if (_allWebpages.TryGetValue(keyword, out var value))
			{
				return value.Prefab;
			}
			return null;
		}
	}
}
