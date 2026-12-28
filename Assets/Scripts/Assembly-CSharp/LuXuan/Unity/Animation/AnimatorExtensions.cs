using UnityEngine;

namespace LuXuan.Unity.Animation
{
	public static class AnimatorExtensions
	{
		public static bool HasParameter(this Animator animator, string name)
		{
			AnimatorControllerParameter[] parameters = animator.parameters;
			for (int i = 0; i < parameters.Length; i++)
			{
				if (parameters[i].name == name)
				{
					return true;
				}
			}
			return false;
		}

		public static bool HasStateInAnyLayer(this Animator animator, string stateName)
		{
			int stateID = Animator.StringToHash(stateName);
			for (int i = 0; i < animator.layerCount; i++)
			{
				if (animator.HasState(i, stateID))
				{
					return true;
				}
			}
			return false;
		}

		public static float GetAnimationClipLength(this Animator animator, string clipName)
		{
			float num = -9999f;
			RuntimeAnimatorController runtimeAnimatorController = animator.runtimeAnimatorController;
			for (int i = 0; i < runtimeAnimatorController.animationClips.Length; i++)
			{
				if (runtimeAnimatorController.animationClips[i].name == clipName)
				{
					num = runtimeAnimatorController.animationClips[i].length;
				}
			}
			if (num == -9999f)
			{
				PPLog.Error($"No found the animation clip \"{clipName}\", the value will return 0.0f");
				return 0f;
			}
			return num;
		}

		public static YieldInstruction WaitForAnimationClip(this Animator animator, string clipName)
		{
			return animator.WaitForAnimationClip(clipName, 0f);
		}

		public static YieldInstruction WaitForAnimationClip(this Animator animator, string clipName, float additionalTime)
		{
			return new WaitForSeconds(animator.GetAnimationClipLength(clipName) + additionalTime);
		}
	}
}
