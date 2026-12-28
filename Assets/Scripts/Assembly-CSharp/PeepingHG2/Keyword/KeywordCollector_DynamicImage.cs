using System;
using Common.Utilities;
using LuXuan.Localization;
using LuXuan.UI;
using PeepingHG2.HUD;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.Keyword
{
	public class KeywordCollector_DynamicImage : MonoBehaviour
	{
		[Tooltip("要收集的關鍵字 ID（Keyword 表的 key）。由程式決定時留空，改呼叫 SetKeywordId()")]
		[SerializeField]
		private string _keywordId;

		[Tooltip("疊在圖片上的點擊按鈕。留空自動抓同物件上的 LButton")]
		[SerializeField]
		private LButton _clickButton;

		[Tooltip("Hover 時顯示的高亮框（可留空）")]
		[SerializeField]
		private GameObject _highlightFrame;

		[Tooltip("收集特效的起始位置。留空用本物件位置")]
		[SerializeField]
		private Transform _effectStartPoint;

		[SerializeField]
		private string _collectEffectTextSettingKey = "Generic_Normal";

		[SerializeField]
		private float _collectEffectFontSize = 30f;

		private KeywordCollectorClickableDelegate _keywordDelegate;

		private bool _isHovering;

		public bool HasUncollectedKeyword
		{
			get
			{
				if (!string.IsNullOrEmpty(_keywordId))
				{
					return !Singleton<PPMainApplication>.Instance.KeywordManager.HasCompletedKeyId(_keywordId);
				}
				return false;
			}
		}

		private void Awake()
		{
			if (_clickButton == null)
			{
				_clickButton = GetComponent<LButton>();
			}
			_keywordDelegate = Singleton<PPCoreApplication>.Instance.MainHUDPresenter;
		}

		private void OnEnable()
		{
			if (_clickButton == null)
			{
				PPLog.Error("[KeywordCollector_DynamicImage] 找不到 LButton，請指定 _clickButton 或掛在有 LButton 的物件上。", this);
				return;
			}
			_clickButton.OnClick += HandleClick;
			LButton clickButton = _clickButton;
			clickButton.OnPointerEnterAction = (Action)Delegate.Combine(clickButton.OnPointerEnterAction, new Action(HandlePointerEnter));
			LButton clickButton2 = _clickButton;
			clickButton2.OnPointerExitAction = (Action)Delegate.Combine(clickButton2.OnPointerExitAction, new Action(HandlePointerExit));
			UpdateButtonState();
		}

		private void OnDisable()
		{
			if (!(_clickButton == null))
			{
				_clickButton.OnClick -= HandleClick;
				LButton clickButton = _clickButton;
				clickButton.OnPointerEnterAction = (Action)Delegate.Remove(clickButton.OnPointerEnterAction, new Action(HandlePointerEnter));
				LButton clickButton2 = _clickButton;
				clickButton2.OnPointerExitAction = (Action)Delegate.Remove(clickButton2.OnPointerExitAction, new Action(HandlePointerExit));
				if (_isHovering)
				{
					_isHovering = false;
					Singleton<PPCursor>.Instance.SetCursor(PPBaseCursorType.Normal);
				}
				SetHighlightActive(isActive: false);
			}
		}

		public void SetKeywordId(string keywordId)
		{
			_keywordId = keywordId;
			UpdateButtonState();
		}

		private void HandleClick()
		{
			if (HasUncollectedKeyword)
			{
				string collectEffectText = KeywordCollectUtil.GetCollectEffectText(_keywordId, _keywordId);
				KeywordCollectedEffectDto effectDto = new KeywordCollectedEffectDto
				{
					LocalizedTextProperty = new LocalizedTextProperty(collectEffectText, null),
					TextSettingKey = _collectEffectTextSettingKey,
					FontSize = _collectEffectFontSize,
					StartPositon = ((_effectStartPoint != null) ? _effectStartPoint.position : transform.position)
				};
				_keywordDelegate.OnKeywordCollectorClickableCollect(_keywordId, effectDto);
				UpdateButtonState();
			}
		}

		private void HandlePointerEnter()
		{
			_isHovering = true;
			ApplyHoverVisual();
		}

		private void HandlePointerExit()
		{
			_isHovering = false;
			ApplyHoverVisual();
		}

		private void ApplyHoverVisual()
		{
			bool flag = _isHovering && _clickButton.interactable;
			SetHighlightActive(flag);
			Singleton<PPCursor>.Instance.SetCursor(flag ? PPBaseCursorType.KeywordCollectable : PPBaseCursorType.Normal);
		}

		private void UpdateButtonState()
		{
			if (!(_clickButton == null))
			{
				_clickButton.interactable = HasUncollectedKeyword;
				if (_isHovering)
				{
					ApplyHoverVisual();
				}
				else
				{
					SetHighlightActive(isActive: false);
				}
			}
		}

		private void SetHighlightActive(bool isActive)
		{
			if (!(_highlightFrame == null))
			{
				_highlightFrame.SetActive(isActive);
			}
		}
	}
}
