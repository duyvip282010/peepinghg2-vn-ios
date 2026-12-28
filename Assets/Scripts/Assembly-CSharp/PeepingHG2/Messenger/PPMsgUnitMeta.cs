using System;
using System.Globalization;
using PeepingHG2.Model;

namespace PeepingHG2.Messenger
{
	[Serializable]
	public class PPMsgUnitMeta
	{
		public string SpeakerID;

		public string ContentKey;

		public PPMsgUnit.MessageType Type;

		public bool IsDeletable;

		public string NeedOptionKey;

		public string NeedEventId;

		public string[] NeedConditionIds;

		public string OptionGroup;

		public float TypingTime;

		public PPMsgUnitMeta(PPMessengerRawData rawData)
		{
			SpeakerID = rawData.CharacterID;
			ContentKey = rawData.Key;
			IsDeletable = rawData.deletable == "TRUE" || rawData.deletable == "1";
			NeedOptionKey = rawData.need_option_key;
			NeedEventId = rawData.need_event_id;
			OptionGroup = string.Empty;
			if (string.IsNullOrEmpty(rawData.need_condition_ids))
			{
				NeedConditionIds = new string[0];
			}
			else
			{
				NeedConditionIds = rawData.need_condition_ids.ToTrimmedList().ToArray();
			}
			TypingTime = 0f;
			if (!string.IsNullOrWhiteSpace(rawData.typing_time))
			{
				if (float.TryParse(rawData.typing_time.Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
				{
					TypingTime = result;
					return;
				}
				PPLog.Warning("[Sheet] Message with GroupName '" + rawData.GroupName + "', Key '" + rawData.Key + "' has an unparsable 'typing_time': '" + rawData.typing_time + "'. Falling back to the default duration.");
			}
		}
	}
}
