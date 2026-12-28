using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPPageView_FullImg : PPPageViewBase
	{
		[SerializeField]
		private Image m_Img;

		public void UpdateView(Sprite sprite)
		{
			m_Img.sprite = sprite;
		}
	}
}
