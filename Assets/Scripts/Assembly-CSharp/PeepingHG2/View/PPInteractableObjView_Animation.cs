using UnityEngine;

namespace PeepingHG2.View
{
	public class PPInteractableObjView_Animation : PPInteractableObjViewBase
	{
		[SerializeField]
		protected Animator m_Animator;

		protected override void HandleModelUpdated()
		{
			m_Animator.Play(m_Model.State, 0, 0f);
		}
	}
}
