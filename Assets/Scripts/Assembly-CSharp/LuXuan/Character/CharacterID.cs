namespace LuXuan.Character
{
	public readonly struct CharacterID
	{
		private readonly int _id;

		public CharacterID(int id)
		{
			_id = id;
		}

		public static implicit operator int(CharacterID characterId)
		{
			return characterId._id;
		}

		public static explicit operator CharacterID(int id)
		{
			return new CharacterID(id);
		}

		public static implicit operator CharacterID(CharacterEnum characterEnum)
		{
			return new CharacterID((int)characterEnum);
		}
	}
}
