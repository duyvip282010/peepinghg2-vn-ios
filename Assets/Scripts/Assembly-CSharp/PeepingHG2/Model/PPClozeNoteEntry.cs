using System;
using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPClozeNoteEntry
	{
		public string EntryId;

		public string TitleKey;

		public string DetailKey;

		[Tooltip("條目 Icon（手動設定，Sync 會依 EntryId 沿用，不會清掉）")]
		public Sprite Icon;

		public List<PPClozeQuestionMeta> Questions = new List<PPClozeQuestionMeta>();
	}
}
