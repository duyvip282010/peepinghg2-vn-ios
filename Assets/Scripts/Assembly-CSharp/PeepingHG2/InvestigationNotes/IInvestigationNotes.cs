using System;
using LuXuan.Localization;
using LuXuan.UI;

namespace PeepingHG2.InvestigationNotes
{
	public interface IInvestigationNotes : IMenu, IUILayer
	{
		InvestigationNotePortraitUI PortraitUI { get; }

		event Action OnNoNewKeywords;

		void SetLocalizationService(ILocalizationService localizationService);
	}
}
