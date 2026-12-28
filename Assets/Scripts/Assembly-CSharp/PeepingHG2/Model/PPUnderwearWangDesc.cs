using System;
using NodeCanvas.DialogueTrees;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPUnderwearWangDesc
	{
		public string ItemId;

		public DialogueTree Desc;

		[Tooltip("特殊衣物：勾了＝嗅診只播上面這棵對話樹，播完消耗衣物，不走正規提示流程（不揭露提示、不播提示劇情）。itemId 不必含角色名")]
		public bool ReplaceHint;
	}
}
