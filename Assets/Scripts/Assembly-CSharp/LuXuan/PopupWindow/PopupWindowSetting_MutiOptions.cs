using UnityEngine;
using UnityEngine.Localization;

namespace LuXuan.PopupWindow
{
	public class PopupWindowSetting_MutiOptions : PopupWindowSetting
	{
		public PopupWindowSetting_MutiOptions()
		{
		}

		public PopupWindowSetting_MutiOptions(LocalizedString title, LocalizedString message, Sprite icon, PopupWindowButtonSetting[] buttonSettings, int buttonSettingOnCancel)
			: base(title, message, icon, buttonSettings, buttonSettingOnCancel)
		{
		}
	}
}
