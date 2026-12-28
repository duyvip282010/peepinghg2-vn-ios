namespace PeepingHG2.Model
{
	public class PPCharacterMergeRule
	{
		public string SourceCharacterIdA;

		public string SourceCharacterIdB;

		public string MergedCharacterId;

		public string ConditionId => "Fusion_" + MergedCharacterId;

		public bool IsSourceCharacter(string characterId)
		{
			if (!(characterId == SourceCharacterIdA))
			{
				return characterId == SourceCharacterIdB;
			}
			return true;
		}
	}
}
