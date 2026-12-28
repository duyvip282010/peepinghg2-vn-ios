using UnityEngine;
using UnityEngine.Localization;

namespace LuXuan.PopupWindow
{
	public abstract class PopupWindowSetting
	{
		public LocalizedString Title;

		public LocalizedString Message;

		public Sprite Icon;

		public PopupWindowButtonSetting[] ButtonSettings;

		public int ButtonSettingOnCancel;

		public PopupWindowSetting()
		{
			Title = null;
			Message = null;
			Icon = null;
			ButtonSettings = null;
			ButtonSettingOnCancel = -1;
		}

		public PopupWindowSetting(LocalizedString title, LocalizedString message, Sprite icon, PopupWindowButtonSetting[] buttonSettings, int buttonSettingOnCancel)
		{
			Title = title;
			Message = message;
			Icon = icon;
			ButtonSettings = buttonSettings;
			ButtonSettingOnCancel = buttonSettingOnCancel;
		}
	}
}
