using System;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPAccessControlTriggerIds
	{
		[Tooltip("點開下拉選單時觸發。劇情表有對到列就演劇情、不展開選單（用來擋修改）；沒對到照常展開")]
		public string DropdownClick;

		[Tooltip("改選成「有權限」時觸發（選回原本的值不觸發）")]
		public string Granted;

		[Tooltip("改選成「沒權限」時觸發（選回原本的值不觸發）")]
		public string Denied;

		[Tooltip("點卡片 ID 欄位時觸發（只有玩家新增的卡片能改 ID，meta 的卡片填了也不會用到）。劇情表有對到列就演劇情、不開關鍵字選單；沒對到照常開")]
		public string CardIdClick;
	}
}
