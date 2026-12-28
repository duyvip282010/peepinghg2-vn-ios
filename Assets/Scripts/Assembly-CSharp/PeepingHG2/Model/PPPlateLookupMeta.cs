using System;
using PeepingHG2.View;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPPlateLookupMeta
	{
		[ParamLabel("關鍵字（車牌）")]
		public PPKeywordId keyword;

		[ParamLabel("車主資料 Popup Prefab")]
		public PPPlateOwnerPopupView ownerPopupPrefab;
	}
}
