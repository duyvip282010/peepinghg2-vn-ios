using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class UnityUITextTemplate : UnityUIContentTemplate
	{
		[Tooltip("Text UI element.")]
		[SerializeField]
		private UITextField m_text;

		public UITextField text
		{
			get
			{
				return m_text;
			}
			set
			{
				m_text = value;
			}
		}

		public virtual void Awake()
		{
			if (UITextField.IsNull(text) && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: UI Text is unassigned.", this);
			}
		}

		public void Assign(string text)
		{
			name = text;
			this.text.text = text;
		}

		public bool Matches(string text)
		{
			return this.text.text == text;
		}
	}
}
