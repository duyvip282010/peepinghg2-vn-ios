using UnityEngine;
using UnityEngine.Localization;

namespace LuXuan.PopupWindow
{
	public class PopupWindowSetting_ProgressBar : PopupWindowSetting
	{
		public PopupWindowProgressBarSetting ProgressBarSetting { get; set; }

		public PopupWindowSetting_ProgressBar()
		{
		}

		public PopupWindowSetting_ProgressBar(LocalizedString title, LocalizedString message, Sprite icon, PopupWindowButtonSetting[] buttonSettings, int buttonSettingOnCancel, PopupWindowProgressBarSetting progressBarSetting)
			: base(title, message, icon, buttonSettings, buttonSettingOnCancel)
		{
			ProgressBarSetting = progressBarSetting;
		}
	}
}
