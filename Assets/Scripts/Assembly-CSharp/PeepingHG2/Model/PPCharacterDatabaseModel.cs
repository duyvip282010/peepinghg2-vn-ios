using System.Collections.Generic;
using LuXuan.DialogueSystem;

namespace PeepingHG2.Model
{
	public class PPCharacterDatabaseModel
	{
		private Dictionary<string, PPCharacterDataModel> _characterMap = new Dictionary<string, PPCharacterDataModel>();

		public static PPCharacterDatabaseModel Create(PPCharacterDatabase database)
		{
			return new PPCharacterDatabaseModel(database);
		}

		private PPCharacterDatabaseModel(PPCharacterDatabase database)
		{
			_characterMap = new Dictionary<string, PPCharacterDataModel>();
			foreach (PPCharacterData character in database.Characters)
			{
				if (!(character == null) && !string.IsNullOrEmpty(character.CharacterKey))
				{
					if (_characterMap.ContainsKey(character.CharacterKey))
					{
						PPLog.Error($"[PPCharacterDatabaseModel] Character key '{character.CharacterKey}' already exists in the database.");
					}
					else
					{
						_characterMap.Add(character.CharacterKey, PPCharacterDataModel.Create(character));
					}
				}
			}
		}

		public PPCharacterDataModel GetCharacterData(string characterKey)
		{
			if (_characterMap.TryGetValue(characterKey, out var value))
			{
				return value;
			}
			PPLog.Warning("[PPCharacterDatabaseModel] Character data not found for key: '" + characterKey + "'. Please ensure a PPCharacterData asset with this key exists and is added to the database.");
			return null;
		}

		public PPCharacterDataModel GetCharacterData(DialogueActorId actorId)
		{
			return GetCharacterData(actorId.ToString());
		}
	}
}
