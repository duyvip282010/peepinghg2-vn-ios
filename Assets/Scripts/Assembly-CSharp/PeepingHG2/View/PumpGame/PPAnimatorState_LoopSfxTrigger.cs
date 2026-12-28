using UnityEngine;

namespace PeepingHG2.View.PumpGame
{
	public class PPAnimatorState_LoopSfxTrigger : StateMachineBehaviour
	{
		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			PPPageView_PumpGame componentInParent = animator.GetComponentInParent<PPPageView_PumpGame>();
			if (componentInParent != null)
			{
				componentInParent.SetOnLoopSfxActive(active: true);
			}
		}

		public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			PPPageView_PumpGame componentInParent = animator.GetComponentInParent<PPPageView_PumpGame>();
			if (componentInParent != null)
			{
				componentInParent.SetOnLoopSfxActive(active: false);
			}
		}
	}
}
