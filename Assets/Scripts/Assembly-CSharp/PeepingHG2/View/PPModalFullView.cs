using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPModalFullView : MonoBehaviour
	{
		[SerializeField]
		private Image m_Img;

		[SerializeField]
		private Sprite[] m_Sprites;

		public void Show(int index)
		{
			m_Img.sprite = m_Sprites[index];
		}
	}
}
