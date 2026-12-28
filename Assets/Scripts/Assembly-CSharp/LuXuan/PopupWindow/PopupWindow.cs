using System;
using LuXuan.UI;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace LuXuan.PopupWindow
{
	public abstract class PopupWindow : CanvasOpenClose
	{
		[Tooltip("（選填）用於關閉彈跳視窗的按鈕。")]
		[SerializeField]
		private LButton _cancelButton;

		private PopupWindowButton _currentCancelButton;

		[Header("Popup Window")]
		[Tooltip("彈跳視窗的種類，主要供 GlobalPopupWindowManager 辨識要開啟哪個彈跳視窗。如果想直接在其他功能中使用此彈跳視窗的話，可能就用不到。")]
		[SerializeField]
		private PopupWindowType _type;

		[Tooltip("（選填）要顯示圖示的 Image。")]
		[SerializeField]
		private Image _iconImage;

		[Tooltip("（選填）要顯示標題的 Text。")]
		[SerializeField]
		private LocalizeStringEvent _titleEvent;

		[Tooltip("（選填）要顯示訊息的 Text。")]
		[SerializeField]
		private LocalizeStringEvent _messageEvent;

		[Tooltip("要顯示 Button 們。")]
		[SerializeField]
		private PopupWindowButton[] _buttons;

		public override GameObject FirstFocusWhenInteractable
		{
			get
			{
				if (_buttons.Length != 0 && _buttons[0] != null)
				{
					return _buttons[0].gameObject;
				}
				return null;
			}
		}

		public PopupWindowType Type => _type;

		protected override void OnAfterClosed()
		{
			ResetSetting();
			base.OnAfterClosed();
		}

		public override void OnCancel()
		{
			if (_currentCancelButton != null)
			{
				_currentCancelButton.Press();
			}
			else
			{
				Close(instant: false);
			}
		}

		public virtual void SetSetting<TSetting>(TSetting setting) where TSetting : PopupWindowSetting
		{
			if (_titleEvent != null)
			{
				_titleEvent.StringReference = setting.Title;
			}
			if (_messageEvent != null)
			{
				_messageEvent.StringReference = setting.Message;
			}
			if (_iconImage != null)
			{
				_iconImage.sprite = setting.Icon;
			}
			if (_cancelButton != null)
			{
				_cancelButton.SetOnClickAction(OnCancel);
			}
			PopupWindowButtonSetting[] buttonSettings = setting.ButtonSettings;
			if (buttonSettings == null)
			{
				return;
			}
			int num = Mathf.Min(buttonSettings.Length, _buttons.Length);
			int buttonSettingOnCancel = setting.ButtonSettingOnCancel;
			if (buttonSettingOnCancel >= 0 && buttonSettingOnCancel < num)
			{
				_currentCancelButton = _buttons[buttonSettingOnCancel];
			}
			for (int i = 0; i < _buttons.Length; i++)
			{
				if (num > i)
				{
					PopupWindowButtonSetting obj = buttonSettings[i];
					obj.OnClick = (PopupWindowButtonSetting.OnClickHandler)Delegate.Combine(obj.OnClick, (PopupWindowButtonSetting.OnClickHandler)(() =>
					{
						Close(instant: false);
					}));
					_buttons[i].SetSetting(buttonSettings[i]);
					_buttons[i].Activate(active: true);
				}
				else
				{
					_buttons[i].Activate(active: false);
				}
			}
		}

		public virtual void ResetSetting()
		{
			if (_messageEvent != null)
			{
				_messageEvent.StringReference = null;
			}
			if (_iconImage != null)
			{
				_iconImage.sprite = null;
			}
			if (_titleEvent != null)
			{
				_titleEvent.StringReference = null;
			}
			if (_cancelButton != null)
			{
				_cancelButton.ResetOnClickAction();
			}
			for (int i = 0; i < _buttons.Length; i++)
			{
				_buttons[i].ResetSetting();
			}
			_currentCancelButton = null;
		}
	}
}
