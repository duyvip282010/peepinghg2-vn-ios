using PeepingHG2.View;

namespace PeepingHG2.Model
{
	public class PPWebpageModel
	{
		public string Keyword { get; private set; }

		public PPBaseWebpageView Prefab { get; private set; }

		public static PPWebpageModel Create(PPWebpageMeta data)
		{
			return new PPWebpageModel(data);
		}

		private PPWebpageModel(PPWebpageMeta data)
		{
			Keyword = data.keyword;
			Prefab = data.webpagePrefab;
		}
	}
}
