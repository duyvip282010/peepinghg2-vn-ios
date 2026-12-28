using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPFreeHPositionButton : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		[SerializeField]
		private Toggle m_Toggle;

		[SerializeField]
		private Image m_IconImage;

		[SerializeField]
		private Image m_BackgroundImage;

		[Header("Colors")]
		[SerializeField]
		private Color m_OnColor = Color.gray;

		[SerializeField]
		private Color m_OffColor = Color.white;

		[SerializeField]
		private Color m_HoverColor = new Color(0.8f, 0.8f, 0.8f, 1f);

		private bool m_IsHovered;

		public Toggle Toggle => m_Toggle;

		private void Awake()
		{
			if (m_Toggle != null)
			{
				m_Toggle.onValueChanged.AddListener(OnToggleValueChanged);
				OnToggleValueChanged(m_Toggle.isOn);
			}
		}

		private void OnDestroy()
		{
			if (m_Toggle != null)
			{
				m_Toggle.onValueChanged.RemoveListener(OnToggleValueChanged);
			}
		}

		public void Init(Sprite icon, ToggleGroup toggleGroup)
		{
			if (m_IconImage != null)
			{
				m_IconImage.sprite = icon;
			}
			if (m_Toggle != null)
			{
				m_Toggle.group = toggleGroup;
			}
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			m_IsHovered = true;
			UpdateColor();
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			m_IsHovered = false;
			UpdateColor();
		}

		private void OnToggleValueChanged(bool isOn)
		{
			UpdateColor();
		}

		private void UpdateColor()
		{
			if (m_Toggle.isOn)
			{
				m_IconImage.color = m_OnColor;
				m_BackgroundImage.color = m_OnColor;
			}
			else
			{
				m_IconImage.color = (m_IsHovered ? m_HoverColor : m_OffColor);
				m_BackgroundImage.color = (m_IsHovered ? m_HoverColor : m_OffColor);
			}
		}
	}
}
