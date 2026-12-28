using System.Collections.Generic;
using System.Linq;
using LuXuan.DialogueSystem;
using UnityEngine;
using UnityEngine.Localization;

namespace PeepingHG2.Model
{
	public class PPCharacterDataModel
	{
		public DialogueActorId CharacterKey { get; private set; }

		public LocalizedString Status_Messenger { get; private set; }

		public LocalizedString DisplayName_Messenger { get; private set; }

		public Sprite CharacterPortrait_Messenger { get; private set; }

		public Sprite CharacterPortrait_X { get; private set; }

		public List<PPCharacterInvestigationPortrait> CharacterPortrait_Investigations { get; private set; }

		public static PPCharacterDataModel Create(PPCharacterData characterData)
		{
			return new PPCharacterDataModel(characterData);
		}

		private PPCharacterDataModel(PPCharacterData characterData)
		{
			CharacterKey = characterData.CharacterKey;
			Status_Messenger = characterData.Status_Messenger;
			DisplayName_Messenger = characterData.DisplayName_Messenger;
			CharacterPortrait_Messenger = characterData.CharacterPortrait_Messenger;
			CharacterPortrait_X = characterData.CharacterPortrait_X;
			CharacterPortrait_Investigations = characterData.CharacterPortrait_Investigations.Select((PPCharacterInvestigationPortrait portrait) => new PPCharacterInvestigationPortrait(portrait.KeywordId?.Id, portrait.Portrait, portrait.RequiredConditionIds, portrait.UseNormalPortraitItem)).ToList();
		}
	}
}
