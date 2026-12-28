using System;
using System.Collections.Generic;
using UnityEngine;

namespace PeepingHG2.Model
{
	public abstract class PPAudioTrackSettingsMetaBase : ScriptableObject
	{
		public const float DEFAULT_FADE_IN_DURATION = 1f;

		[Header("場地專屬音軌")]
		public List<PPAudioLocationTrack> LocationTracks = new List<PPAudioLocationTrack>();

		[Header("特殊事件音軌（最高優先）")]
		[Tooltip("多條同時生效時，清單由下往上取第一個滿足者（與劇情表慣例一致）")]
		public List<PPAudioConditionTrack> ConditionTracks = new List<PPAudioConditionTrack>();

		public bool TryGetActiveConditionTrack(Func<string, bool> hasCondition, out PPAudioConditionTrack track)
		{
			for (int num = ConditionTracks.Count - 1; num >= 0; num--)
			{
				if (IsConditionTrackActive(ConditionTracks[num], hasCondition))
				{
					track = ConditionTracks[num];
					return true;
				}
			}
			track = null;
			return false;
		}

		private static bool IsConditionTrackActive(PPAudioConditionTrack track, Func<string, bool> hasCondition)
		{
			if (string.IsNullOrEmpty(track.StartConditionId))
			{
				return false;
			}
			if (!hasCondition(track.StartConditionId))
			{
				return false;
			}
			if (!string.IsNullOrEmpty(track.EndConditionId) && hasCondition(track.EndConditionId))
			{
				return false;
			}
			return true;
		}

		public bool TryGetLocationTrack(PPLocationType locationType, PPTimeOfDay timeOfDay, out PPAudioLocationTrack track)
		{
			foreach (PPAudioLocationTrack locationTrack in LocationTracks)
			{
				if (locationTrack.LocationType == locationType && locationTrack.IsActiveAt(timeOfDay))
				{
					track = locationTrack;
					return true;
				}
			}
			track = null;
			return false;
		}
	}
}
