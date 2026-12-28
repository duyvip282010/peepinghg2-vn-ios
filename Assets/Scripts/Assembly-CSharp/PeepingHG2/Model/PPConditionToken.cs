using System;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPConditionToken
	{
		[Tooltip("辨識 ID，為了動態移除用，不填也可")]
		public string TokenKey;

		[Tooltip("檢查類型，檢查持有特定物品、檢查特定時段或是特定劇情後才可進入")]
		public PPConditionType TokenType;

		public string ID;

		public PPWeekday Weekday = PPWeekday.Any;

		public PPTimeOfDay TimeOfDay = PPTimeOfDay.Any;

		[Tooltip("拒絕放行時要觸發的對話 ID")]
		public string DialogueIDWhenNotSatisfied;

		[Tooltip("進入確認彈窗設定")]
		public PPConditionPopupSetting PopupSetting;

		public PPConditionToken()
		{
		}

		public PPConditionToken(PPConditionType type, string id, string dialogueID = "", string key = "")
		{
			TokenType = type;
			ID = id;
			DialogueIDWhenNotSatisfied = dialogueID;
			TokenKey = key;
		}

		public static PPConditionToken CreateTimePhase(PPWeekday weekday, PPTimeOfDay timeOfDay, string dialogueID = "", string key = "")
		{
			return new PPConditionToken
			{
				TokenType = PPConditionType.TimePhase,
				Weekday = weekday,
				TimeOfDay = timeOfDay,
				DialogueIDWhenNotSatisfied = dialogueID,
				TokenKey = key
			};
		}
	}
}
