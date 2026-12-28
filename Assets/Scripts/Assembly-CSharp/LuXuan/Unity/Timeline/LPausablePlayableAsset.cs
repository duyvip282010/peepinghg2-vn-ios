using UnityEngine.Playables;

namespace LuXuan.Unity.Timeline
{
	public abstract class LPausablePlayableAsset : PlayableAsset
	{
		public abstract LPausablePlayableBehaviour GetPausablePlayableBehaviour();
	}
}
