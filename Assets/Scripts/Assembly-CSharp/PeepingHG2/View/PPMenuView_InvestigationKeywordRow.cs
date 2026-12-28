using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMenuView_InvestigationKeywordRow : PPBadgeableViewBase
	{
		[Tooltip("前綴文字。row_group 在 Keyword 表有翻譯時顯示（例如「時刻：」），沒有就整個隱藏")]
		[SerializeField]
		private TextMeshProUGUI m_PrefixText;

		[Header("Separator")]
		[Tooltip("子項之間的分隔符（「、」「／」「，」…），空白＝只靠間距。要測不同分隔符改這裡就好")]
		[SerializeField]
		private string m_Separator = "";

		[Tooltip("分隔符的樣板（保持停用），每個分隔符都是它的複本；掛 PPFlowLayoutNoBreakBefore 才不會孤懸在行首")]
		[SerializeField]
		private TextMeshProUGUI m_SeparatorTemplate;

		private readonly List<PPMenuView_InvestigationKeywordDescItem> m_Items = new List<PPMenuView_InvestigationKeywordDescItem>();

		public string RowGroup { get; private set; }

		public IReadOnlyList<PPMenuView_InvestigationKeywordDescItem> Items => m_Items;

		public void Setup(string rowGroup)
		{
			RowGroup = rowGroup;
			if (m_PrefixText != null)
			{
				string keywordLocalizedText = PPExtension.GetKeywordLocalizedText(rowGroup, string.Empty, Singleton<PPCoreApplication>.Instance.DialogueTextFormatter.ArgumentDic);
				m_PrefixText.text = keywordLocalizedText;
				m_PrefixText.gameObject.SetActive(!string.IsNullOrEmpty(keywordLocalizedText));
			}
			if (m_SeparatorTemplate != null)
			{
				m_SeparatorTemplate.gameObject.SetActive(value: false);
			}
			UpdateBadgeIcon(isNew: false);
		}

		public void AddItem(PPMenuView_InvestigationKeywordDescItem item)
		{
			if (!(item == null))
			{
				if (m_Items.Count > 0 && !string.IsNullOrEmpty(m_Separator) && m_SeparatorTemplate != null)
				{
					TextMeshProUGUI textMeshProUGUI = Object.Instantiate(m_SeparatorTemplate, transform);
					textMeshProUGUI.text = m_Separator;
					textMeshProUGUI.gameObject.SetActive(value: true);
				}
				item.transform.SetParent(transform, worldPositionStays: false);
				item.transform.SetAsLastSibling();
				item.Row = this;
				m_Items.Add(item);
			}
		}

		public bool HasNewKeywords()
		{
			for (int i = 0; i < m_Items.Count; i++)
			{
				PPKeywordModel pPKeywordModel = ((m_Items[i] != null) ? m_Items[i].Model : null);
				if (pPKeywordModel != null && pPKeywordModel.IsNew)
				{
					return true;
				}
			}
			return false;
		}

		public void RefreshBadge()
		{
			UpdateBadgeIcon(HasNewKeywords());
		}

		public void MarkAllRead(PPKeywordManager keywordManager)
		{
			for (int i = 0; i < m_Items.Count; i++)
			{
				PPKeywordModel pPKeywordModel = ((m_Items[i] != null) ? m_Items[i].Model : null);
				if (pPKeywordModel != null && pPKeywordModel.IsNew)
				{
					keywordManager.SetKeywordIsRead(pPKeywordModel);
				}
			}
			RefreshBadge();
		}
	}
}
