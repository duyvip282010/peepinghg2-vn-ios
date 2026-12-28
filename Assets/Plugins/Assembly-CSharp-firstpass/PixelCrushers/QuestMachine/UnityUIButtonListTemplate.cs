using UnityEngine;
using UnityEngine.Events;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class UnityUIButtonListTemplate : UnityUIContainerTemplate
	{
		[Tooltip("Template used to instantiate individual buttons.")]
		[SerializeField]
		private UnityUIButtonTemplate m_buttonTemplate;

		public UnityUIButtonTemplate buttonTemplate
		{
			get
			{
				return m_buttonTemplate;
			}
			set
			{
				m_buttonTemplate = value;
			}
		}

		public virtual void Awake()
		{
			if (buttonTemplate == null && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: Button Template is unassigned.", this);
			}
			buttonTemplate.gameObject.SetActive(value: false);
		}

		protected UnityUIButtonTemplate CreateInstance()
		{
			UnityUIButtonTemplate unityUIButtonTemplate = Object.Instantiate(buttonTemplate);
			AddInstanceToContainer(unityUIButtonTemplate);
			return unityUIButtonTemplate;
		}

		public UnityUIButtonTemplate AddButton(ButtonQuestContent button)
		{
			UnityUIButtonTemplate unityUIButtonTemplate = CreateInstance();
			unityUIButtonTemplate.Assign(button.image, button.color, button.count, button.runtimeText, button.actionList);
			unityUIButtonTemplate.groupNumber = button.groupNumber;
			return unityUIButtonTemplate;
		}

		public UnityUIButtonTemplate AddButton(Sprite image, int count, string caption, UnityAction unityAction)
		{
			UnityUIButtonTemplate unityUIButtonTemplate = CreateInstance();
			unityUIButtonTemplate.Assign(image, count, caption, unityAction);
			return unityUIButtonTemplate;
		}
	}
}
