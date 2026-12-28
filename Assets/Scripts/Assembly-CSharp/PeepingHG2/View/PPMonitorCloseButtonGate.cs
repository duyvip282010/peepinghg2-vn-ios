using Common.Utilities;
using LuXuan.UI;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMonitorCloseButtonGate : MonoBehaviour
	{
		[Tooltip("離開鈕（LButton）；留空＝同物件上的 LButton")]
		[SerializeField]
		private LButton m_Button;

		private void Awake()
		{
			if (m_Button == null)
			{
				m_Button = GetComponent<LButton>();
			}
		}

		private void OnEnable()
		{
			Refresh();
		}

		private void Update()
		{
			Refresh();
		}

		private void Refresh()
		{
			if (!(m_Button == null))
			{
				PPMainApplication instance = Singleton<PPMainApplication>.Instance;
				PPInteractableManager pPInteractableManager = ((instance != null) ? instance.InteractableManager : null);
				bool flag = pPInteractableManager == null || !pPInteractableManager.HasDialogueStarted;
				if (m_Button.interactable != flag)
				{
					m_Button.interactable = flag;
				}
			}
		}
	}
}
