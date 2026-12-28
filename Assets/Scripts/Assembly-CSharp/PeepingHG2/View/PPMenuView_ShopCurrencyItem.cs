using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPMenuView_ShopCurrencyItem : MonoBehaviour
	{
		[Tooltip("（選填）貨幣圖示，金幣商店不需要")]
		[SerializeField]
		private Image m_IconImage;

		[SerializeField]
		private TextMeshProUGUI m_NumberText;

		public void UpdateView(PPShopCurrencyData data)
		{
			if (m_IconImage != null)
			{
				m_IconImage.sprite = data.Icon;
				m_IconImage.enabled = data.Icon != null;
			}
			if (m_NumberText != null)
			{
				m_NumberText.text = data.Text;
			}
		}
	}
}
