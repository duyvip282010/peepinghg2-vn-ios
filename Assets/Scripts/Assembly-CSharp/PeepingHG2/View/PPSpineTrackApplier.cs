using System.Collections.Generic;
using PeepingHG2.Model;

namespace PeepingHG2.View
{
	public static class PPSpineTrackApplier
	{
		public const int FirstAdditionalTrack = 1;

		public static void Apply(PPSpinePlayer player, List<PPAnimationTrack> tracks, float mixDuration = -1f, bool holdClearedUntilMixEnd = false)
		{
			if (player == null)
			{
				return;
			}
			int num = tracks?.Count ?? 0;
			for (int i = 0; i < num; i++)
			{
				PPAnimationTrack pPAnimationTrack = tracks[i];
				int track = 1 + i;
				if (pPAnimationTrack == null || string.IsNullOrEmpty(pPAnimationTrack.AnimationName))
				{
					player.ClearTrackIfPlaying(track, holdClearedUntilMixEnd);
				}
				else
				{
					player.SetAnimation(track, pPAnimationTrack.AnimationName, pPAnimationTrack.IsLoop, mixDuration);
				}
			}
			player.ClearTracksFrom(1 + num, holdClearedUntilMixEnd);
		}
	}
}
