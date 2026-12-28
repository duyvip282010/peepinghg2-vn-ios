using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPGalleryPaginationItemView : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI m_PageIndexText;

		[SerializeField]
		private Image m_Indicator;

		[SerializeField]
		private Color m_ActiveColor = Color.white;

		[SerializeField]
		private Color m_InactiveColor = Color.gray;

		private int m_PageIndex;

		private IPPGalleryPaginationItemViewDelegate m_Delegate;

		public void UpdateView(int pageIndex, bool isCurrentPage, IPPGalleryPaginationItemViewDelegate d)
		{
			m_PageIndex = pageIndex;
			m_Delegate = d;
			m_PageIndexText.text = (pageIndex + 1).ToString();
			m_Indicator.color = (isCurrentPage ? m_ActiveColor : m_InactiveColor);
		}

		public void HandleClick()
		{
			m_Delegate.OnPaginationClicked(m_PageIndex);
		}
	}
}
