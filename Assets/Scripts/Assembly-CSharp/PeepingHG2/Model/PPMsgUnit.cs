using System;
using PeepingHG2.Messenger;
using UnityEngine.Localization;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPMsgUnit
	{
		public enum MessageType
		{
			Regular = 0,
			PlayerOption = 1,
			Image = 2,
			End = 3,
			OptionResponse = 4,
			AddCondition = 5
		}

		public string SpeakerID { get; private set; }

		public LocalizedString Content { get; private set; }

		public MessageType Type { get; set; }

		public bool IsDeletable { get; private set; }

		public string NeedOptionKey { get; private set; }

		public string NeedEventId { get; private set; }

		public string[] NeedConditionIds { get; private set; }

		public string OptionGroup { get; private set; }

		public float TypingTime { get; private set; }

		public PPMsgUnit(PPMsgUnitMeta meta)
		{
			SpeakerID = meta.SpeakerID;
			Content = new LocalizedString("Messenger", meta.ContentKey);
			Type = meta.Type;
			IsDeletable = meta.IsDeletable;
			NeedOptionKey = meta.NeedOptionKey;
			NeedEventId = meta.NeedEventId;
			NeedConditionIds = meta.NeedConditionIds;
			OptionGroup = meta.OptionGroup ?? string.Empty;
			TypingTime = meta.TypingTime;
		}
	}
}
