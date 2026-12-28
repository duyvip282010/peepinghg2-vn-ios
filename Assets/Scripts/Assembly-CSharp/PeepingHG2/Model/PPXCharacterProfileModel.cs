using UnityEngine.Localization;

namespace PeepingHG2.Model
{
	public class PPXCharacterProfileModel
	{
		public string CharacterId { get; private set; }

		public LocalizedString DisplayName { get; private set; }

		public LocalizedString Bio { get; private set; }

		public string XId { get; private set; }

		public int JoinYear { get; private set; }

		public int JoinMonth { get; private set; }

		public int FollowingCount { get; private set; }

		public int FollowerCount { get; private set; }

		public string MostVisitedCharacterId { get; private set; }

		public bool IsFollowedByPlayer { get; set; }

		public PPXCharacterProfileModel(PPXCharacterProfileMeta meta)
		{
			CharacterId = meta.CharacterId;
			DisplayName = new LocalizedString("X", meta.NameKey);
			Bio = new LocalizedString("X", meta.BioKey);
			XId = meta.XId;
			JoinYear = meta.JoinYear;
			JoinMonth = meta.JoinMonth;
			FollowingCount = meta.FollowingCount;
			FollowerCount = meta.FollowerCount;
			MostVisitedCharacterId = meta.MostVisitedCharacterId;
			IsFollowedByPlayer = false;
		}
	}
}
