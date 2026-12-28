using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPMenuView_TempBagItemSelected : MonoBehaviour
	{
		[Header("UI")]
		[SerializeField]
		private LocalizeStringEvent m_ItemNameStringEvent;

		[SerializeField]
		private Image m_ItemImage;

		[SerializeField]
		private LocalizeStringEvent m_ItemDescStringEvent;

		[SerializeField]
		private Button m_UseButton;

		private IPPMenuView_TempBagItemSelectedDelegate m_Delegate;

		private string m_CurrentItemId;

		public void Init(IPPMenuView_TempBagItemSelectedDelegate d)
		{
			m_Delegate = d;
		}

		public void UpdateView(PPItemModel itemModel)
		{
			m_CurrentItemId = itemModel.ItemId;
			m_ItemNameStringEvent.StringReference = PPExtension.GetItemLocalizedString(itemModel.ItemId);
			m_ItemImage.sprite = itemModel.Img;
			m_ItemDescStringEvent.StringReference = PPExtension.GetItemLocalizedString(itemModel.DescKey);
			m_UseButton.gameObject.SetActive(m_Delegate.IsButtonActive(m_CurrentItemId));
		}

		public void HandleUseClick()
		{
			m_Delegate.OnUseItem(m_CurrentItemId);
		}
	}
}
