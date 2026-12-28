using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	public class PPCharacterPositionSettingModel
	{
		public string ActorId;

		public PPLocationType LocationType;

		public List<string> ConditionIds;

		public List<string> SkipConditionIds;

		public List<string> NeedKeyIds;

		public List<string> ItemIds;

		public List<string> SkipItemIds;

		public Vector2 Position;

		public string State;

		public List<string> PosTags;

		public PPCharacterPositionSettingModel(PPDefaultCharacterPositionSetting setting)
		{
			ActorId = setting.ActorId;
			LocationType = setting.LocationType;
			ConditionIds = setting.ConditionIds;
			SkipConditionIds = new List<string>();
			NeedKeyIds = new List<string>();
			ItemIds = new List<string>();
			SkipItemIds = new List<string>();
			Position = setting.Position;
			State = setting.State;
			PosTags = setting.PosTags ?? new List<string>();
		}

		public PPCharacterPositionSettingModel(PPEventCharacterPositionSetting setting)
		{
			ActorId = setting.ActorId;
			LocationType = setting.LocationType;
			ConditionIds = setting.ConditionIds;
			SkipConditionIds = setting.SkipConditionIds;
			NeedKeyIds = setting.NeedKeyIds;
			ItemIds = setting.ItemIds;
			SkipItemIds = setting.SkipItemIds;
			Position = setting.Position;
			State = setting.State;
			PosTags = setting.PosTags ?? new List<string>();
		}
	}
}
