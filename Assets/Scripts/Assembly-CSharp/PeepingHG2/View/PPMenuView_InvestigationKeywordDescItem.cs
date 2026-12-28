using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPMenuView_InvestigationKeywordDescItem : PPBadgeableViewBase, IPointerEnterHandler, IEventSystemHandler
	{
		[SerializeField]
		private TextMeshProUGUI m_KeywordDescText;

		[SerializeField]
		private RectTransform m_Rect;

		[Header("Inline (row_group)")]
		[Tooltip("開啟時寬度貼合文字（放在列容器內的短關鍵字變體用），關閉時維持 prefab 的固定寬度")]
		[SerializeField]
		private bool m_FitWidthToText;

		[Tooltip("貼合文字時左右要多留的寬度（文字左邊距＋右側紅點的空間）")]
		[SerializeField]
		private float m_TextPaddingX = 14f;

		private IPPMenuView_InvestigationKeywordDescItemDelegate m_Delegate;

		private LButton m_Button;

		private float TEXT_PADDING_Y = 5f;

		public PPKeywordModel Model { get; private set; }

		public string Keyword => Model?.Keyword;

		public PPMenuView_InvestigationKeywordRow Row { get; set; }

		private void Awake()
		{
			m_Button = GetComponent<LButton>();
		}

		public void UpdateView(PPKeywordModel model, IPPMenuView_InvestigationKeywordDescItemDelegate d)
		{
			m_Delegate = d;
			Model = model;
			m_KeywordDescText.text = PPExtension.GetKeywordLocalizedText(model.DisplayKey, "", Singleton<PPCoreApplication>.Instance.DialogueTextFormatter.ArgumentDic);
			m_Rect.SetHeight(m_KeywordDescText.preferredHeight + TEXT_PADDING_Y);
			if (m_FitWidthToText)
			{
				float num = m_KeywordDescText.preferredWidth + m_TextPaddingX;
				m_Rect.SetWidth(num);
				if (!TryGetComponent<LayoutElement>(out var component))
				{
					component = gameObject.AddComponent<LayoutElement>();
				}
				component.preferredWidth = num;
				component.preferredHeight = -1f;
			}
		}

		public void HandleClick()
		{
			m_Delegate?.OnKeywordDescItemClicked(Keyword, this);
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			if (!(m_Button != null) || m_Button.IsInteractable())
			{
				m_Delegate?.OnKeywordDescItemHovered(this);
			}
		}
	}
}
