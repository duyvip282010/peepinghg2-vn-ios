using System;

namespace LuXuan.PopupWindow
{
	public class PopupWindow_MutiOptions : PopupWindow
	{
		public override void SetSetting<TSetting>(TSetting setting)
		{
			if (!(setting is PopupWindowSetting_MutiOptions))
			{
				throw new Exception($"[PopupWindow_MutiOptions.SetContent] 傳入的設定類型 {setting.GetType()} 不是 {typeof(PopupWindowSetting_MutiOptions)}。");
			}
			base.SetSetting(setting);
		}
	}
}
