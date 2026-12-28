using LuXuan.UI;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPFreeHButton : MonoBehaviour
	{
		[SerializeField]
		private LButton m_Button;

		[SerializeField]
		private Toggle m_Toggle;

		[SerializeField]
		private Image m_IconImage;

		public LButton Button => m_Button;

		public Toggle Toggle => m_Toggle;

		public void Init(Sprite icon, bool isToggleMode)
		{
			if (m_IconImage != null)
			{
				m_IconImage.sprite = icon;
			}
			if (m_Button != null)
			{
				m_Button.gameObject.SetActive(!isToggleMode);
			}
			if (m_Toggle != null)
			{
				m_Toggle.gameObject.SetActive(isToggleMode);
			}
		}

		public void InitCycleMode(Sprite icon)
		{
			Init(icon, isToggleMode: true);
			if (m_Toggle != null && m_Toggle.graphic == m_IconImage)
			{
				m_Toggle.graphic = null;
			}
			if (m_IconImage != null)
			{
				m_IconImage.canvasRenderer.SetAlpha(1f);
			}
		}

		public void SetIcon(Sprite icon)
		{
			if (m_IconImage != null)
			{
				m_IconImage.sprite = icon;
			}
		}
	}
}
