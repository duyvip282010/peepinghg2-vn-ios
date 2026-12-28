using Common.Utilities;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPInteractableAreaDelegate_Elevator : IPPInteractableObjStateViewDelegate
	{
		private PPTriggerId m_TriggerId;

		public bool IsAllowedToInteractWhenUncontrollable => false;

		public PPInteractableAreaDelegate_Elevator(PPTriggerId triggerId)
		{
			m_TriggerId = triggerId;
		}

		public void HandleTriggerEnter(Collider2D collision)
		{
		}

		public void HandleTriggerExit(Collider2D collision)
		{
		}

		public void HandleInteract()
		{
			if (!Singleton<PPMainApplication>.Instance.TriggerStoryByTriggerId(m_TriggerId))
			{
				PPPage.Instance.ShowElevator();
			}
		}

		public bool CheckStoryModelnMonitorMode()
		{
			return false;
		}
	}
}
