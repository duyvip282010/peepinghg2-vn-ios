using UnityEngine;

namespace LuXuan.Unity.Animation
{
	public class SetParamsOnEnterSMB : StateMachineBehaviour
	{
		[SerializeReference]
		[SubclassSelector]
		private ISetAnimatorParamsHandler[] _setParamsHandlers;

		public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
		{
			ISetAnimatorParamsHandler[] setParamsHandlers = _setParamsHandlers;
			for (int i = 0; i < setParamsHandlers.Length; i++)
			{
				setParamsHandlers[i].SetParams(animator);
			}
		}
	}
}
