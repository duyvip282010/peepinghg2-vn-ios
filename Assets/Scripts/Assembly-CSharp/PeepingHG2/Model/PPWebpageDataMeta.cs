using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "PPWebpageDataBase", menuName = "PeepingHG2/網頁設定資料")]
	public class PPWebpageDataMeta : ScriptableObject
	{
		[SerializeField]
		private List<PPWebpageMeta> _webpages;

		public List<PPWebpageMeta> Webpages => _webpages;
	}
}
