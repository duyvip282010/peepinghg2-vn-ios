using System;
using LuXuan.Localization;
using LuXuan.UI;
using TMPro;
using UnityEngine;

namespace PeepingHG2.Keyword
{
	public class KeywordCollector_TextMeshPro : TMP_LinkPointer, IKeywordCollectable
	{
		[SerializeField]
		private string _collectEffectTextSettingKey = "Generic_Normal";

		[SerializeField]
		private float _collectEffectFontSize = 24f;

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

		private void CollectKeyword(int index)
		{
			TMP_LinkInfo currentLinkInfo = GetCurrentLinkInfo(index);
			CollectKeyword(currentLinkInfo);
		}

		private void CollectKeyword(TMP_LinkInfo linkInfo)
		{
			string[] array = KeywordCollectUtil.SplitKeywordIds(linkInfo.GetLinkID());
			if (array.Length == 0)
			{
				return;
			}
			string linkText = linkInfo.GetLinkText();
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
						UseMouseAsStartPosition = true
					};
					OnKeywordCollected?.Invoke(text, arg);
				}
			}
		}

		private bool HasUncollectedKeyword(int linkIndex)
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

		protected override void OnLinkClickedMethod(TMP_LinkInfo linkInfo)
		{
			CollectKeyword(linkInfo);
		}

		protected override bool IsLinkShowable(int linkIndex)
		{
			return HasUncollectedKeyword(linkIndex);
		}

		protected override bool IsLinkPointable(int linkIndex)
		{
			return HasUncollectedKeyword(linkIndex);
		}
	}
}
