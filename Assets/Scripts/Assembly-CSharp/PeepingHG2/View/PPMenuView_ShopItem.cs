using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPMenuView_ShopItem : MonoBehaviour
	{
		[Header("UI")]
		[SerializeField]
		private TextMeshProUGUI m_ItemNameText;

		[SerializeField]
		private TextMeshProUGUI m_ItemNumberText;

		[SerializeField]
		private TextMeshProUGUI m_ItemPriceText;

		[Tooltip("（選填）售價圖示，按鈕商店用來顯示要花哪一顆按鈕")]
		[SerializeField]
		private Image m_CostIconImage;

		[SerializeField]
		private GameObject m_SelectedImage;

		[SerializeField]
		private Color[] m_ActiveColors;

		private PPItemModel m_ItemModel;

		private IPPShopSource m_Source;

		private IPPMenuView_ShopItemDelegate m_Delegate;

		public void UpdateView(PPItemModel itemModel, IPPShopSource source, IPPMenuView_ShopItemDelegate d)
		{
			m_ItemModel = itemModel;
			m_Source = source;
			m_Delegate = d;
			Refresh();
		}

		public void Refresh()
		{
			if (m_ItemModel != null)
			{
				m_ItemPriceText.text = m_Source.GetCostText(m_ItemModel.ItemId);
				if (m_CostIconImage != null)
				{
					Sprite costIcon = m_Source.GetCostIcon(m_ItemModel.ItemId);
					m_CostIconImage.sprite = costIcon;
					m_CostIconImage.enabled = costIcon != null;
				}
				m_ItemNumberText.text = m_Source.GetRemainNumber(m_ItemModel.ItemId).ToString();
				UpdateCanBuyState();
			}
		}

		private void UpdateCanBuyState()
		{
			bool flag = m_Source.CanBuy(m_ItemModel.ItemId);
			bool flag2 = m_Source.IsRevealed(m_ItemModel.ItemId);
			Color color = m_ActiveColors[(!flag) ? 1u : 0u];
			m_ItemNameText.color = color;
			m_ItemNumberText.color = color;
			m_ItemPriceText.color = color;
			m_ItemNameText.text = (flag2 ? PPExtension.GetItemLocalizedText(m_ItemModel.ItemId) : "？？？");
		}

		public void HandleClick()
		{
			m_Delegate.OnShopItemClicked(m_ItemModel);
		}

		public void UpdateSelected(PPItemModel selectedItemModel)
		{
			bool active = m_ItemModel.ItemId == selectedItemModel.ItemId;
			m_SelectedImage.SetActive(active);
		}
	}
}
