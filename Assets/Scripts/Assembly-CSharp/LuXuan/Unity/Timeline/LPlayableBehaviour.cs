using UnityEngine;
using UnityEngine.Playables;

namespace LuXuan.Unity.Timeline
{
	public abstract class LPlayableBehaviour : PlayableBehaviour
	{
		public override void OnBehaviourPause(Playable playable, FrameData info)
		{
			double duration = playable.GetDuration();
			double time = playable.GetTime();
			double num = time + (double)info.deltaTime;
			if ((info.effectivePlayState == PlayState.Paused && num > duration) || Mathf.Approximately((float)time, (float)duration))
			{
				OnBehaviourEnd(playable, info);
			}
		}

		public virtual void OnBehaviourEnd(Playable playable, FrameData info)
		{
		}
	}
}
