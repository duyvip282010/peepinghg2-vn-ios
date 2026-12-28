using UnityEngine;

namespace PixelCrushers.QuestMachine
{
	[AddComponentMenu("")]
	public class UnityUIIconListTemplate : UnityUIContainerTemplate
	{
		[Tooltip("Template used to instantiate individual icons.")]
		[SerializeField]
		private UnityUIIconTemplate m_iconTemplate;

		public UnityUIIconTemplate iconTemplate
		{
			get
			{
				return m_iconTemplate;
			}
			set
			{
				m_iconTemplate = value;
			}
		}

		public virtual void Awake()
		{
			if (iconTemplate == null && Debug.isDebugBuild)
			{
				Debug.LogError("Quest Machine: Icon Template is unassigned.", this);
			}
			iconTemplate.gameObject.SetActive(value: false);
		}

		public UnityUIIconTemplate AddIcon(IconQuestContent icon)
		{
			UnityUIIconTemplate unityUIIconTemplate = Object.Instantiate(iconTemplate);
			AddInstanceToContainer(unityUIIconTemplate);
			unityUIIconTemplate.image.sprite = icon.image;
			unityUIIconTemplate.image.color = icon.color;
			unityUIIconTemplate.countText.text = icon.count.ToString();
			unityUIIconTemplate.countText.enabled = icon.count > 1;
			unityUIIconTemplate.captionText.text = icon.runtimeText;
			Transform parent = unityUIIconTemplate.captionText.gameObject.transform.parent;
			if (parent != transform)
			{
				parent.gameObject.SetActive(!string.IsNullOrEmpty(icon.runtimeText));
			}
			return unityUIIconTemplate;
		}
	}
}
