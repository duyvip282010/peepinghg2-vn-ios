using LuXuan.UI;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace LuXuan.PopupWindow
{
	public class PopupWindowButton : LButton
	{
		[Tooltip("要顯示按鈕選項的 Text。")]
		[SerializeField]
		private LocalizeStringEvent _optionEvent;

		private PopupWindowButtonSetting _currentSetting;

		public virtual void Activate(bool active)
		{
			if (gameObject.activeSelf != active)
			{
				gameObject.SetActive(active);
			}
		}

		public virtual void SetSetting(PopupWindowButtonSetting setting)
		{
			_currentSetting = setting;
			SetOnClickAction(_currentSetting.InvokeOnClickEvent);
			if (_optionEvent != null)
			{
				_optionEvent.StringReference = setting.Option;
			}
		}

		public virtual void ResetSetting()
		{
			ResetOnClickAction();
			_currentSetting = null;
		}
	}
}
