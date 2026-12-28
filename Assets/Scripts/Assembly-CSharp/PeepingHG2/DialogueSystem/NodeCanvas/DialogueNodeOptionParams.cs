using System;
using NodeCanvas.Framework;
using UnityEngine;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Serializable]
	public class DialogueNodeOptionParams
	{
		public DialogueNodeLineParams DialogueLine;

		public ConditionTask Condition;

		[Tooltip("物品 ID，若有填寫則會自動將該物品在背包中的數量注入到翻譯字串的 {ItemCount} 參數中。")]
		public string ItemId;

		[Tooltip("若勾選且物品數量為 0 時，該選項會變成無法點擊。")]
		public bool DisableIfItemNotEnough;

		public DialogueNodeOptionParams()
		{
			DialogueLine = new DialogueNodeLineParams();
			Condition = null;
		}

		public DialogueNodeOptionParams(DialogueNodeLineParams dialogueLine)
		{
			DialogueLine = dialogueLine;
			Condition = null;
		}
	}
}
