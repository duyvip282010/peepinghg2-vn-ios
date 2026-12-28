using LuXuan.Localization;
using LuXuan.UI;

namespace PeepingHG2.Pause
{
	public interface IPauseMenu : IMenu, IUILayer
	{
		void SetLocalization(ILocalizationService localizationService);
	}
}
