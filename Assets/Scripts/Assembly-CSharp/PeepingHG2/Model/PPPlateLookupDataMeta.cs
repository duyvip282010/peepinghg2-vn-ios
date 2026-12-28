using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[CreateAssetMenu(fileName = "PPPlateLookupDataBase", menuName = "PeepingHG2/車牌查詢設定資料")]
	public class PPPlateLookupDataMeta : ScriptableObject
	{
		[SerializeField]
		private List<PPPlateLookupMeta> _plateLookups;

		public List<PPPlateLookupMeta> PlateLookups => _plateLookups;
	}
}
