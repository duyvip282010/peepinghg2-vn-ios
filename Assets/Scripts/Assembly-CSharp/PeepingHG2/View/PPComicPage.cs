using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.View
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
	public class PPComicPage : MonoBehaviour
	{
		[SerializeField]
		[Tooltip("排版用的對話框位置參考框，執行時自動關閉")]
		private GameObject m_LayoutGuide;

		private CanvasGroup m_CanvasGroup;

		private PPComicPanel[] m_Panels;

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
			PPComicPanel[] panels = GetPanels();
			for (int i = 0; i < panels.Length; i++)
			{
				panels[i].gameObject.SetActive(value: false);
			}
		}

		private PPComicPanel[] GetPanels()
		{
			if (m_Panels == null)
			{
				m_Panels = GetComponentsInChildren<PPComicPanel>(includeInactive: true);
			}
			return m_Panels;
		}

		public bool TryGetPanel(string panelId, out PPComicPanel panel)
		{
			panel = null;
			if (string.IsNullOrEmpty(panelId))
			{
				return false;
			}
			PPComicPanel[] panels = GetPanels();
			foreach (PPComicPanel pPComicPanel in panels)
			{
				if (pPComicPanel != null && pPComicPanel.PanelId == panelId)
				{
					panel = pPComicPanel;
					return true;
				}
			}
			return false;
		}

		public void CloseAllPanels(PPComicPanel except = null)
		{
			PPComicPanel[] panels = GetPanels();
			foreach (PPComicPanel pPComicPanel in panels)
			{
				if (pPComicPanel != null && pPComicPanel != except && pPComicPanel.gameObject.activeSelf)
				{
					pPComicPanel.Close();
				}
			}
		}

		public static List<string> CollectPanelIds(GameObject pageRoot)
		{
			List<string> list = new List<string>();
			if (pageRoot == null)
			{
				return list;
			}
			PPComicPanel[] componentsInChildren = pageRoot.GetComponentsInChildren<PPComicPanel>(includeInactive: true);
			foreach (PPComicPanel pPComicPanel in componentsInChildren)
			{
				if (pPComicPanel != null && !list.Contains(pPComicPanel.PanelId))
				{
					list.Add(pPComicPanel.PanelId);
				}
			}
			return list;
		}
	}
}
