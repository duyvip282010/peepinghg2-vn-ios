using System;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPConditionPopupSetting
	{
		[Tooltip("是否開啟進入確認彈窗")]
		public bool UsePopup;

		public LocalizedString Title;

		public LocalizedString Message;

		public LocalizedString YesLabel;

		public LocalizedString NoLabel;

		public Sprite Icon;
	}
}
