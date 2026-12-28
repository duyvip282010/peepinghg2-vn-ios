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
	public class KeywordCollector_Bubble : TMP_LinkShower, IKeywordCollectable, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		[SerializeField]
		private string _collectEffectTextSettingKey = "Generic_Normal";

		[SerializeField]
		private float _collectEffectFontSize = 30f;

		private KeywordCollectorClickableDelegate m_delegate;

		private Coroutine _cursorCheckCoroutine;

		private bool _isHovering;

		protected override TMP_LinkFlowSettings LinkStyleSettings => KeywordCollectUtil.GetLinkStyleSettings();

		public event Action<string, KeywordCollectedEffectDto> OnKeywordCollected;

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
			if (Singleton<PPCursor>.Instance != null)
			{
				Singleton<PPCursor>.Instance.SetCursor(PPBaseCursorType.Normal);
			}
		}

		protected override void OnDisable()
		{
			base.OnDisable();
			_isHovering = false;
			if (_cursorCheckCoroutine != null)
			{
				StopCoroutine(_cursorCheckCoroutine);
				_cursorCheckCoroutine = null;
			}
			if (Singleton<PPCursor>.Instance != null)
			{
				Singleton<PPCursor>.Instance.SetCursor(PPBaseCursorType.Normal);
			}
		}

		private IEnumerator CheckCursorCoroutine()
		{
			int lastLinkIndex = -2;
			while (_isHovering)
			{
				UnityEngine.Camera camera = ((TMPText.canvas != null && TMPText.canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : UnityEngine.Camera.main);
				int num = TMP_TextUtilities.FindIntersectingLink(TMPText, PPPointerUtil.GetPointerScreenPosition(), camera);
				if (num != lastLinkIndex)
				{
					lastLinkIndex = num;
					if (num != -1 && IsLinkShowable(num))
					{
						if (Singleton<PPCursor>.Instance != null)
						{
							Singleton<PPCursor>.Instance.SetCursor(PPBaseCursorType.Interactable);
						}
					}
					else if (Singleton<PPCursor>.Instance != null)
					{
						Singleton<PPCursor>.Instance.SetCursor(PPBaseCursorType.Normal);
					}
				}
				yield return null;
			}
		}

		private bool HasUncollectedKeywords()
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
			TryInitializeDelegate();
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
			if (TMPText == null || TMPText.textInfo == null)
			{
				return;
			}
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
			TryInitializeDelegate();
			TMP_LinkInfo currentLinkInfo = GetCurrentLinkInfo(linkIndex);
			string[] array = KeywordCollectUtil.SplitKeywordIds(currentLinkInfo.GetLinkID());
			if (array.Length == 0)
			{
				return;
			}
			Vector3 vector = TMPText.GetLinkTextCharacterCenterRectPosition(TMPText.transform, linkIndex, currentLinkInfo.linkTextLength / 2);
			Vector2 startPositon = vector;
			if (UnityEngine.Camera.main != null)
			{
				startPositon = UnityEngine.Camera.main.WorldToScreenPoint(vector);
			}
			string linkText = currentLinkInfo.GetLinkText();
			string[] array2 = array;
			foreach (string text in array2)
			{
				if (IsKeywordUncollected(text))
				{
					string textString = ((array.Length == 1) ? linkText : KeywordCollectUtil.GetCollectEffectText(text, linkText));
					KeywordCollectedEffectDto keywordCollectedEffectDto = new KeywordCollectedEffectDto
					{
						LocalizedTextProperty = new LocalizedTextProperty(textString, null),
						TextSettingKey = _collectEffectTextSettingKey,
						FontSize = _collectEffectFontSize,
						StartPositon = startPositon
					};
					if (m_delegate != null)
					{
						m_delegate.OnKeywordCollectorClickableCollect(text, keywordCollectedEffectDto);
					}
					OnKeywordCollected?.Invoke(text, keywordCollectedEffectDto);
				}
			}
		}

		private void TryInitializeDelegate()
		{
			if (m_delegate == null && Singleton<PPCoreApplication>.Instance != null)
			{
				m_delegate = Singleton<PPCoreApplication>.Instance.MainHUDPresenter;
			}
		}

		protected override bool IsLinkShowable(int linkIndex)
		{
			TryInitializeDelegate();
			string currentLinkID = GetCurrentLinkID(linkIndex);
			if (string.IsNullOrEmpty(currentLinkID))
			{
				return false;
			}
			string[] array = KeywordCollectUtil.SplitKeywordIds(currentLinkID);
			foreach (string keywordID in array)
			{
				if (IsKeywordUncollected(keywordID))
				{
					return true;
				}
			}
			return false;
		}

		private bool IsKeywordUncollected(string keywordID)
		{
			if (Singleton<PPMainApplication>.Instance == null || Singleton<PPMainApplication>.Instance.KeywordManager == null)
			{
				return true;
			}
			return !Singleton<PPMainApplication>.Instance.KeywordManager.HasCompletedKeyId(keywordID);
		}
	}
}
