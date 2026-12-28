using DG.Tweening;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPInteractableObjView_PlayerComputer : PPInteractableObjView
	{
		[SerializeField]
		private Transform m_SitPosTransform;

		public override void HandleInteract()
		{
			m_InteractableManager.SetSittingAtComputer(sitting: true);
			m_PlayerView.transform.position = m_SitPosTransform.position;
			m_PlayerView.SetSit();
			DOVirtual.DelayedCall(0.5f, () =>
			{
				bool flag = m_InteractableManager.HandleInteract(m_Model.Id);
				m_InteractableManager.SetSittingAtComputer(sitting: false);
				if (!flag)
				{
					m_PlayerView.StandUp();
				}
			});
		}
	}
}
