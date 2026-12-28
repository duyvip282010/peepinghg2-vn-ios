using System;

namespace PeepingHG2.Model
{
	[Serializable]
	public class PPXCharacterProfileMeta
	{
		public string CharacterId;

		public string NameKey;

		public string BioKey;

		public string XId;

		public int JoinYear;

		public int JoinMonth;

		public int FollowingCount;

		public int FollowerCount;

		public string MostVisitedCharacterId;

		public PPXCharacterProfileMeta(PPXCharacterProfileRawData raw)
		{
			CharacterId = raw.character_id;
			NameKey = raw.key_X_name;
			BioKey = raw.key_bio;
			XId = raw.X_id;
			JoinYear = raw.join_year;
			JoinMonth = raw.join_month;
			FollowingCount = raw.following;
			FollowerCount = raw.followers;
			MostVisitedCharacterId = raw.most_visited;
		}
	}
}
