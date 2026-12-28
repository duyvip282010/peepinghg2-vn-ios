using UnityEngine;

namespace LuXuan.Unity.Animation
{
	public class PlayAnimationOnEnterSMB : StateMachineBehaviour
	{
		[SerializeField]
		private string _layerName;

		[SerializeField]
		private string _animationName;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			if (!string.IsNullOrEmpty(_layerName) && !string.IsNullOrEmpty(_animationName))
			{
				int layerIndex2 = animator.GetLayerIndex(_layerName);
				if (layerIndex2 != -1)
				{
					animator.Play(_animationName, layerIndex2);
				}
			}
		}
	}
}
