using System;
using System.Collections.Generic;
using UnityEngine.Timeline;

namespace LuXuan.Unity.Timeline
{
	public static class TimelineClipUtils
	{
		public static void CheckOverlappingClips(IEnumerable<TimelineClip> clips, Action<TimelineClip, TimelineClip, TimelineClip> onOverlapDetected)
		{
			if (clips == null)
			{
				return;
			}
			foreach (TimelineClip clip in clips)
			{
				TimelineClip arg = null;
				TimelineClip arg2 = null;
				foreach (TimelineClip clip2 in clips)
				{
					if (clip2 != clip && AreClipsOverlapping(clip, clip2))
					{
						if (clip2.start < clip.start)
						{
							arg = clip2;
						}
						else
						{
							arg2 = clip2;
						}
					}
				}
				onOverlapDetected?.Invoke(clip, arg, arg2);
			}
		}

		private static bool AreClipsOverlapping(TimelineClip clip1, TimelineClip clip2)
		{
			if (clip1 == null || clip2 == null)
			{
				return false;
			}
			if (clip1 == clip2)
			{
				return false;
			}
			if (clip1.start < clip2.end)
			{
				return clip1.end > clip2.start;
			}
			return false;
		}
	}
}
