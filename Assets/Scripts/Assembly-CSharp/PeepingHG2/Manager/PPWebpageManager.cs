using PeepingHG2.Model;
using PeepingHG2.View;

namespace PeepingHG2.Manager
{
	public class PPWebpageManager : PPMangerBase
	{
		private readonly PPWebpageDataModel _webpageModel;

		private PPWebpageManager(PPWebpageDataModel webpageModel)
		{
			_webpageModel = webpageModel;
		}

		public static PPWebpageManager Create(PPWebpageDataMeta webpageData)
		{
			return new PPWebpageManager(PPWebpageDataModel.Create(webpageData));
		}

		public PPBaseWebpageView TryGetWebpage(string keyword)
		{
			if (_webpageModel == null)
			{
				return null;
			}
			return _webpageModel.TryGetWebpage(keyword);
		}
	}
}
