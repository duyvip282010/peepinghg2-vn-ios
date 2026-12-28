using UnityEngine;

namespace PeepingHG2.View.PumpGame
{
	public class PPAnimatorState_RumbleTrigger : StateMachineBehaviour
	{
		[SerializeField]
		private float m_Strength = 0.1f;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			PPPageView_PumpGame componentInParent = animator.GetComponentInParent<PPPageView_PumpGame>();
			if (componentInParent != null)
			{
				componentInParent.SetRumbleActive(active: true, m_Strength);
			}
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			PPPageView_PumpGame componentInParent = animator.GetComponentInParent<PPPageView_PumpGame>();
			if (componentInParent != null)
			{
				componentInParent.SetRumbleActive(active: false);
			}
		}
	}
}
