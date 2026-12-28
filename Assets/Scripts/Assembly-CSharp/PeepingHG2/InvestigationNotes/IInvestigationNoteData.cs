using UnityEngine;

namespace PeepingHG2.InvestigationNotes
{
	public interface IInvestigationNoteData
	{
		InvestigationNoteCharacterEnum Character { get; }

		int Order { get; }

		IInvestigationNoteData DeepCopy();

		string GetCharacterName();

		bool IsPortraitKeywordNew();

		void SetPortraitKeyword(bool isNew);

		bool TryGetCharacterPortrait(out Sprite sprite);

		InvestigationNoteInfoGroup[] GetInfoGroups();

		InvestigationNoteInfoGroup FindInfoGroup(InvestigationNoteInfoGroupType groupType);

		bool HaveAnyKeyword();

		bool HaveAnyNewKeyword();
	}
}
