using UnityEngine;
using UnityEngine.UI;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class UnityUIIconTemplate : UnityUIContentTemplate
	{
		[Tooltip("Image UI element for icon's image.")]
		[SerializeField]
		private Image m_image;

		[Tooltip("Text UI element for count. Shown if icon's count is greater than 1.")]
		[SerializeField]
		private UITextField m_countText;

		[Tooltip("Text UI element for icon's caption.")]
		[SerializeField]
		private UITextField m_captionText;

		public Image image
		{
			get
			{
				return m_image;
			}
			set
			{
				m_image = value;
			}
		}

		public UITextField countText
		{
			get
			{
				return m_countText;
			}
			set
			{
				m_countText = value;
			}
		}

		public UITextField captionText
		{
			get
			{
				return m_captionText;
			}
			set
			{
				m_captionText = value;
			}
		}

		public virtual void Awake()
		{
		}

		public virtual void Assign(Sprite sprite, int count, string caption)
		{
			Assign(sprite, Color.white, count, caption);
		}

		public virtual void Assign(Sprite sprite, Color color, int count, string caption)
		{
			if (image != null)
			{
				image.sprite = sprite;
				image.color = color;
			}
			if (countText != null)
			{
				countText.text = count.ToString();
				countText.enabled = count > 1;
			}
			if (captionText != null)
			{
				captionText.text = caption;
				Transform parent = captionText.gameObject.transform.parent;
				if (parent != transform)
				{
					parent.gameObject.SetActive(!string.IsNullOrEmpty(caption));
				}
			}
		}
	}
}
