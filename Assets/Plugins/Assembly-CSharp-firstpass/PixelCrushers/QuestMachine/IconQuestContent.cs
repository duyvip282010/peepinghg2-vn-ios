using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	public class IconQuestContent : QuestContent
	{
		[Tooltip("The image.")]
		[SerializeField]
		private Sprite m_image;

		[Tooltip("Image color.")]
		[SerializeField]
		private Color m_color = Color.white;

		[Tooltip("The caption. Can be blank.")]
		[SerializeField]
		private StringField m_caption;

		[Tooltip("The count to show on the count label. If 0 or 1, count is not shown.")]
		[SerializeField]
		private int m_count;

		[HideInInspector]
		[SerializeField]
		private string m_imageNameProxy;

		public Sprite image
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

		public Color color
		{
			get
			{
				return m_color;
			}
			set
			{
				m_color = value;
			}
		}

		public virtual StringField caption
		{
			get
			{
				return m_caption;
			}
			set
			{
				m_caption = value;
			}
		}

		public virtual int count
		{
			get
			{
				return m_count;
			}
			set
			{
				m_count = value;
			}
		}

		public override StringField originalText
		{
			get
			{
				return caption;
			}
			set
			{
				caption = value;
			}
		}

		public virtual string captionText => StringField.GetStringValue(caption);

		public override string GetEditorName()
		{
			if (StringField.IsNullOrEmpty(m_caption))
			{
				if (!(m_image != null))
				{
					return "Icon";
				}
				return "Icon: " + m_image.name;
			}
			return "Icon: " + ((m_count > 1) ? (m_count + " ") : string.Empty) + m_caption;
		}

		public override void OnBeforeProxySerialization()
		{
			base.OnBeforeProxySerialization();
			m_imageNameProxy = QuestMachine.GetImagePath(m_image);
		}

		public override void OnAfterProxyDeserialization()
		{
			base.OnAfterProxyDeserialization();
			if (m_image == null)
			{
				m_image = QuestMachine.GetImage(m_imageNameProxy);
			}
			m_imageNameProxy = null;
		}

		public override void SetDefaultTextTable(TextTable textTable)
		{
			if (m_caption == null)
			{
				m_caption = new StringField();
			}
			m_caption.SetDefaultTextTable(textTable);
		}
	}
}
