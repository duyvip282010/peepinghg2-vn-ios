using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPMenuView_TempBagItem : MonoBehaviour
	{
		[SerializeField]
		private Image m_ItemImg;

		[SerializeField]
		private TextMeshProUGUI m_ItemNameText;

		[SerializeField]
		private TextMeshProUGUI m_ItemNumberText;

		[SerializeField]
		private GameObject m_SelectedImage;

		private PPBagItemModel m_ItemModel;

		private IPPMenuView_TempBagItemDelegate m_Delegate;

		public void UpdateView(PPBagItemModel itemModel, IPPMenuView_TempBagItemDelegate d)
		{
			m_ItemModel = itemModel;
			m_Delegate = d;
			m_ItemNameText.text = PPExtension.GetItemLocalizedText(itemModel.Item.ItemId);
			m_ItemNumberText.text = itemModel.Number.ToString();
			m_ItemImg.sprite = itemModel.Item.Img;
		}

		public void HandleClick()
		{
			m_Delegate.OnBagItemClicked(m_ItemModel);
		}

		public void SetButtonActiveState(bool isActive)
		{
			if (m_SelectedImage != null)
			{
				m_SelectedImage.SetActive(isActive);
			}
		}

		public void UpdateSelected(PPBagItemModel selectedItemModel)
		{
			bool buttonActiveState = m_ItemModel.Item.ItemId == selectedItemModel.Item.ItemId;
			SetButtonActiveState(buttonActiveState);
		}
	}
}
