using System;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPLocationAccessControlModel
	{
		public string ActorId;

		public PPLocationType LocationType;

		public string ConditionId;

		public string CardId;

		public string EmployeeId;

		public bool IsGrantedByDefault;

		public PPAccessControlTriggerIds TriggerIds;

		public static PPLocationAccessControlModel Create(PPLocationAccessControlMeta meta)
		{
			return new PPLocationAccessControlModel(meta);
		}

		private PPLocationAccessControlModel(PPLocationAccessControlMeta meta)
		{
			ActorId = meta.ActorId;
			LocationType = meta.LocationType;
			ConditionId = meta.ConditionId;
			CardId = meta.CardId;
			EmployeeId = meta.EmployeeId;
			IsGrantedByDefault = meta.IsGrantedByDefault;
			TriggerIds = meta.TriggerIds;
		}
	}
}
