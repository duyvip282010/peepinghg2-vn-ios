using System;
using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.Playables;

namespace LuXuan.Unity.Animation
{
	[Serializable]
	public class AnimatorParametersPlayableBehavior : LPlayableBehaviour
	{
		[SerializeReference]
		[SubclassSelector]
		private ISetAnimatorParamsHandler[] _setParamsHandlers;

		private Animator _trackBinding;

		public void SetTrackBinding(Animator animator)
		{
			_trackBinding = animator;
		}

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			if (IsPlayable())
			{
				ISetAnimatorParamsHandler[] setParamsHandlers = _setParamsHandlers;
				for (int i = 0; i < setParamsHandlers.Length; i++)
				{
					setParamsHandlers[i].SetParams(_trackBinding);
				}
			}
		}

		private bool IsPlayable()
		{
			if (_trackBinding == null)
			{
				PPLog.Warning("Animator is not set.");
				return false;
			}
			return true;
		}
	}
}
