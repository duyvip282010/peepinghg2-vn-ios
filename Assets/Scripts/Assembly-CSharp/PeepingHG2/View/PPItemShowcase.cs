using UnityEngine;

namespace PeepingHG2.View
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
	public class PPItemShowcase : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("排版用的對話框位置參考框，執行時自動關閉")]
		private GameObject m_LayoutGuide;

		private CanvasGroup m_CanvasGroup;

		public bool IsClosing { get; set; }

		public CanvasGroup CanvasGroup
		{
			get
			{
				if (m_CanvasGroup == null)
				{
					m_CanvasGroup = GetComponent<CanvasGroup>();
				}
				return m_CanvasGroup;
			}
		}

		private void Awake()
		{
			if (m_LayoutGuide != null)
			{
				m_LayoutGuide.SetActive(value: false);
			}
			CanvasGroup.blocksRaycasts = false;
			CanvasGroup.interactable = false;
		}
	}
}
