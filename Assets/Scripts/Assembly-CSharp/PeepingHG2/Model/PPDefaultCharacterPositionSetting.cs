using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPDefaultCharacterPositionSetting
	{
		public string ActorId;

		public PPLocationType LocationType;

		public List<string> ConditionIds;

		public Vector2 Position;

		public string State;

		public List<string> PosTags;

		public PPDefaultCharacterPositionSetting()
		{
		}

		public PPDefaultCharacterPositionSetting(PPCharacterSettingRawData rawData, PPLocationType locationType)
		{
			ActorId = rawData.actor_id;
			LocationType = locationType;
			NumberStyles style = NumberStyles.Float;
			CultureInfo invariantCulture = CultureInfo.InvariantCulture;
			if (float.TryParse(rawData.position_x, style, invariantCulture, out var result) && float.TryParse(rawData.position_y, style, invariantCulture, out var result2))
			{
				Position = new Vector2(result, result2);
			}
			else
			{
				Position = Vector2.zero;
			}
			ConditionIds = rawData.condition_ids.ToTrimmedList();
			State = rawData.state;
			PosTags = rawData.pos_tag.ToTrimmedList();
		}
	}
}
