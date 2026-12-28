using System;
using LuXuan.Localization;
using LuXuan.UI;
using TMPro;
using UnityEngine;

namespace PeepingHG2.Keyword
{
	public class KeywordCollector_DialogueText : TMP_LinkShower, IKeywordCollectable
	{
		[SerializeField]
		private string _collectEffectTextSettingKey = "Generic_Normal";

		[SerializeField]
		private float _collectEffectFontSize = 30f;

		private KeywordCollectableCondition _isCollectable;

		protected override TMP_LinkFlowSettings LinkStyleSettings => KeywordCollectUtil.GetLinkStyleSettings();

		public event Action<string, KeywordCollectedEffectDto> OnKeywordCollected;

		public void SetCollectableCondition(KeywordCollectableCondition condition)
		{
			_isCollectable = condition;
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
				if (_isCollectable == null || !_isCollectable(text))
				{
					string textString = ((array.Length == 1) ? linkText : KeywordCollectUtil.GetCollectEffectText(text, linkText));
					KeywordCollectedEffectDto arg = new KeywordCollectedEffectDto
					{
						LocalizedTextProperty = new LocalizedTextProperty(textString, null),
						TextSettingKey = _collectEffectTextSettingKey,
						FontSize = _collectEffectFontSize,
						StartPositon = linkTextCharacterCenterRectPosition
					};
					OnKeywordCollected?.Invoke(text, arg);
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
			if (_isCollectable == null)
			{
				return true;
			}
			string[] array = KeywordCollectUtil.SplitKeywordIds(currentLinkID);
			foreach (string keyword in array)
			{
				if (!_isCollectable(keyword))
				{
					return true;
				}
			}
			return false;
		}
	}
}
