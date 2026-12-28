using Common.Utilities;
using PeepingHG2.Manager;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPMonitorUnreadMark : MonoBehaviour
	{
		[Tooltip("紅點物件。")]
		[SerializeField]
		private GameObject m_UnreadMark;

		private PPComputerUnreadState m_UnreadState;

		private void OnEnable()
		{
			m_UnreadState = ((Singleton<PPMainApplication>.Instance != null) ? Singleton<PPMainApplication>.Instance.ComputerUnreadState : null);
			if (m_UnreadState != null)
			{
				m_UnreadState.OnChanged += UpdateUnreadMark;
				UpdateUnreadMark();
			}
		}

		private void OnDisable()
		{
			if (m_UnreadState != null)
			{
				m_UnreadState.OnChanged -= UpdateUnreadMark;
				m_UnreadState = null;
			}
		}

		private void UpdateUnreadMark()
		{
			if (!(m_UnreadMark == null) && m_UnreadState != null)
			{
				m_UnreadMark.SetActive(m_UnreadState.HasNewMonitorContent);
			}
		}
	}
}
