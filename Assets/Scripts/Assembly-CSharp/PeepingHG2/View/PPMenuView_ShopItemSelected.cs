using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using UnityEngine.UI.ProceduralImage;

namespace PeepingHG2.View
{
	public class PPMenuView_ShopItemSelected : MonoBehaviour
	{
		[Header("UI")]
		[SerializeField]
		private LocalizeStringEvent m_ItemNameStringEvent;

		[SerializeField]
		private Image m_ItemImage;

		[SerializeField]
		private LocalizeStringEvent m_ItemHaveNumberStringEvent;

		[SerializeField]
		private ProceduralImage m_ItemConditionBorderImage;

		[SerializeField]
		private TextMeshProUGUI m_ItemConditionText;

		[SerializeField]
		private LocalizeStringEvent m_ItemDescStringEvent;

		[SerializeField]
		private GameObject m_BuyButtonObj;

		[Tooltip("（選填）劇情條件未滿足、不能購買時顯示的提示列")]
		[SerializeField]
		private GameObject m_BuyConditionHintObj;

		[Header("State")]
		[Tooltip("0 : 可以購買 1 : 不能購買")]
		[SerializeField]
		private Color[] m_ConditionBgColors;

		[Tooltip("0 : 可以購買 1 : 不能購買")]
		[SerializeField]
		private Color[] m_ConditionTextColors;

		private const string KEY_ITEM_HAS = "item_has";

		public const string KEY_ITEM_CONDITION = "item_condition";

		private PPItemModel m_ItemModel;

		private IPPShopSource m_Source;

		public void Init(IPPShopSource source)
		{
			m_Source = source;
		}

		public void UpdateView(PPItemModel itemModel)
		{
			m_ItemModel = itemModel;
			m_ItemImage.sprite = itemModel.Img;
			Refresh();
		}

		public void Refresh()
		{
			if (m_ItemModel != null)
			{
				bool flag = m_Source.IsRevealed(m_ItemModel.ItemId);
				LocalizedString itemUnknownLocalizedString = PPExtension.GetItemUnknownLocalizedString();
				m_ItemNameStringEvent.StringReference = (flag ? PPExtension.GetItemLocalizedString(m_ItemModel.ItemId) : itemUnknownLocalizedString);
				m_ItemDescStringEvent.StringReference = (flag ? PPExtension.GetItemLocalizedString(m_ItemModel.DescKey) : itemUnknownLocalizedString);
				m_BuyButtonObj.SetActive(m_Source.CanBuy(m_ItemModel.ItemId));
				UpdateItemHaveNumberView();
				UpdateConditionView();
				UpdateBuyConditionHintView();
			}
		}

		private void UpdateBuyConditionHintView()
		{
			if (!(m_BuyConditionHintObj == null))
			{
				m_BuyConditionHintObj.SetActive(m_Source.IsBuyBlockedByCondition(m_ItemModel.ItemId));
			}
		}

		private void UpdateConditionView()
		{
			string conditionText = m_Source.GetConditionText(m_ItemModel.ItemId);
			bool flag = !string.IsNullOrEmpty(conditionText);
			m_ItemConditionBorderImage.gameObject.SetActive(flag);
			m_ItemConditionText.gameObject.SetActive(flag);
			if (flag)
			{
				m_ItemConditionText.text = conditionText;
				bool flag2 = m_Source.IsConditionMet(m_ItemModel.ItemId);
				m_ItemConditionBorderImage.color = m_ConditionBgColors[(!flag2) ? 1u : 0u];
				m_ItemConditionBorderImage.BorderWidth = (flag2 ? 1 : 0);
				m_ItemConditionText.color = m_ConditionTextColors[(!flag2) ? 1u : 0u];
			}
		}

		private void UpdateItemHaveNumberView()
		{
			int itemNumberInBag = Singleton<PPMainApplication>.Instance.GameManager.GetItemNumberInBag(m_ItemModel.ItemId);
			m_ItemHaveNumberStringEvent.StringReference = PPExtension.GetItemLocalizedString("item_has", new Dictionary<string, string> { 
			{
				"ItemNumber",
				itemNumberInBag.ToString()
			} });
		}
	}
}
