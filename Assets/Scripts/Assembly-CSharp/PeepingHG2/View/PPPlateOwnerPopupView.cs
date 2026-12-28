using System.Collections.Generic;
using LuXuan.UI;
using PeepingHG2.Keyword;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Components;

namespace PeepingHG2.View
{
	public class PPPlateOwnerPopupView : CanvasOpenClose
	{
		[SerializeField]
		private GameObject m_FirstFocusWhenInteractable;

		[Header("車牌顯示")]
		[ParamLabel("顯示車牌的文字（標題、查詢車號…）")]
		[SerializeField]
		private List<TMP_Text> _plateTexts;

		public override GameObject FirstFocusWhenInteractable => m_FirstFocusWhenInteractable;

		public virtual void UpdateView(string plateKeyword)
		{
			if (_plateTexts == null)
			{
				return;
			}
			string text = KeywordCollectUtil.StripRichTextTags(PPExtension.GetKeywordHighlightText(plateKeyword));
			foreach (TMP_Text plateText in _plateTexts)
			{
				if (!(plateText == null))
				{
					if (plateText.TryGetComponent<LocalizeStringEvent>(out var component))
					{
						component.enabled = false;
					}
					plateText.text = text;
				}
			}
		}

		public virtual void HandleOnCloseClick()
		{
			OnCancel();
		}

		public override void OnCancel()
		{
			Close();
			Object.Destroy(gameObject);
		}
	}
}
