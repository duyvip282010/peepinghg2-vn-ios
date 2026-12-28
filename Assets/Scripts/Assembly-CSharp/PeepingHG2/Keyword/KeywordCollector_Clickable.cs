using System;
using System.Collections;
using Common.Utilities;
using LuXuan.Localization;
using LuXuan.UI;
using PeepingHG2.HUD;
using PeepingHG2.Manager;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.Keyword
{
	public class KeywordCollector_Clickable : TMP_LinkShower, IKeywordCollectable, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		[SerializeField]
		private string _collectEffectTextSettingKey = "Generic_Normal";

		[SerializeField]
		private float _collectEffectFontSize = 30f;

		[SerializeField]
		private GameObject m_HoverHighlightObject;

		private KeywordCollectorClickableDelegate m_delegate;

		private Coroutine _cursorCheckCoroutine;

		private bool _isHovering;

		private UnityEngine.Camera _eventCamera;

		private UnityEngine.Camera EventCamera
		{
			get
			{
				Canvas canvas = ((TMPText != null) ? TMPText.canvas : null);
				if (canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay)
				{
					return null;
				}
				if (_eventCamera == null)
				{
					_eventCamera = ((canvas.worldCamera != null) ? canvas.worldCamera : UnityEngine.Camera.main);
				}
				return _eventCamera;
			}
		}

		protected override TMP_LinkFlowSettings LinkStyleSettings => KeywordCollectUtil.GetLinkStyleSettings();

		public event Action<string, KeywordCollectedEffectDto> OnKeywordCollected;

		protected override void Awake()
		{
			base.Awake();
			m_delegate = Singleton<PPCoreApplication>.Instance.MainHUDPresenter;
			SetHighlightObjectActive(isActive: false);
		}

		public void SetCollectableCondition(KeywordCollectableCondition condition)
		{
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			_isHovering = true;
			if (HasUncollectedKeywords())
			{
				if (_cursorCheckCoroutine != null)
				{
					StopCoroutine(_cursorCheckCoroutine);
				}
				_cursorCheckCoroutine = StartCoroutine(CheckCursorCoroutine());
			}
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			_isHovering = false;
			if (_cursorCheckCoroutine != null)
			{
				StopCoroutine(_cursorCheckCoroutine);
				_cursorCheckCoroutine = null;
			}
			Singleton<PPCursor>.Instance.SetCursor(PPBaseCursorType.Normal);
			SetHighlightObjectActive(isActive: false);
		}

		private IEnumerator CheckCursorCoroutine()
		{
			int lastLinkIndex = -2;
			while (_isHovering)
			{
				int num = TMP_TextUtilities.FindIntersectingLink(TMPText, PPPointerUtil.GetPointerScreenPosition(), EventCamera);
				if (num != lastLinkIndex)
				{
					lastLinkIndex = num;
					if (num != -1 && IsLinkShowable(num))
					{
						Singleton<PPCursor>.Instance.SetCursor(PPBaseCursorType.Interactable);
						SetHighlightObjectActive(isActive: true);
					}
					else
					{
						Singleton<PPCursor>.Instance.SetCursor(PPBaseCursorType.Normal);
						SetHighlightObjectActive(isActive: false);
					}
				}
				yield return null;
			}
		}

		public bool HasUncollectedKeywords()
		{
			if (TMPText == null || TMPText.textInfo == null)
			{
				return false;
			}
			for (int i = 0; i < TMPText.textInfo.linkCount; i++)
			{
				if (IsLinkShowable(i))
				{
					return true;
				}
			}
			return false;
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			UnityEngine.Camera pressEventCamera = eventData.pressEventCamera;
			int num = TMP_TextUtilities.FindIntersectingLink(TMPText, eventData.position, pressEventCamera);
			if (num != -1 && IsLinkShowable(num))
			{
				CollectKeyword(num);
				UpdateAllLinkColor();
			}
		}

		public void CollectAllKeywords()
		{
			for (int i = 0; i < TMPText.textInfo.linkCount; i++)
			{
				if (IsLinkShowable(i))
				{
					CollectKeyword(i);
				}
			}
			UpdateAllLinkColor();
		}

		private void CollectKeyword(int linkIndex)
		{
			TMP_LinkInfo currentLinkInfo = GetCurrentLinkInfo(linkIndex);
			string[] array = KeywordCollectUtil.SplitKeywordIds(currentLinkInfo.GetLinkID());
			if (array.Length == 0)
			{
				return;
			}
			string linkText = currentLinkInfo.GetLinkText();
			Vector2 linkTextCharacterCenterRectPosition = TMPText.GetLinkTextCharacterCenterRectPosition(TMPText.transform, linkIndex, currentLinkInfo.linkTextLength / 2);
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (!Singleton<PPMainApplication>.Instance.KeywordManager.HasCompletedKeyId(text))
				{
					string textString = ((array.Length == 1) ? linkText : KeywordCollectUtil.GetCollectEffectText(text, linkText));
					KeywordCollectedEffectDto effectDto = new KeywordCollectedEffectDto
					{
						LocalizedTextProperty = new LocalizedTextProperty(textString, null),
						TextSettingKey = _collectEffectTextSettingKey,
						FontSize = _collectEffectFontSize,
						StartPositon = linkTextCharacterCenterRectPosition
					};
					m_delegate.OnKeywordCollectorClickableCollect(text, effectDto);
				}
			}
		}

		protected override bool IsLinkShowable(int linkIndex)
		{
			string currentLinkID = GetCurrentLinkID(linkIndex);
			if (string.IsNullOrEmpty(currentLinkID))
			{
				return false;
			}
			string[] array = KeywordCollectUtil.SplitKeywordIds(currentLinkID);
			foreach (string keyword in array)
			{
				if (!Singleton<PPMainApplication>.Instance.KeywordManager.HasCompletedKeyId(keyword))
				{
					return true;
				}
			}
			return false;
		}

		private void SetHighlightObjectActive(bool isActive)
		{
			if (!(m_HoverHighlightObject == null))
			{
				m_HoverHighlightObject.SetActive(isActive);
			}
		}
	}
}
