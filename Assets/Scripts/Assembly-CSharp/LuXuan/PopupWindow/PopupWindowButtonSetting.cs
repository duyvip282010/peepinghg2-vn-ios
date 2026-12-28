using UnityEngine.Localization;

namespace LuXuan.PopupWindow
{
	public class PopupWindowButtonSetting
	{
		public delegate void OnClickHandler();

		public LocalizedString Option;

		public OnClickHandler OnClick;

		public PopupWindowButtonSetting(LocalizedString option, OnClickHandler onClick)
		{
			Option = option;
			OnClick = onClick;
		}

		public void InvokeOnClickEvent()
		{
			OnClick?.Invoke();
		}
	}
}
