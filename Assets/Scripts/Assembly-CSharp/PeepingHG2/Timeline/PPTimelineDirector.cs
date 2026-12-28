using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.Timeline
{
	[RequireComponent(typeof(PlayableDirector))]
	public class PPTimelineDirector : TimelineController
	{
		private PlayableAsset _currentTimelineAsset
		{
			get
			{
				if (!(_playableDirector != null))
				{
					return null;
				}
				return _playableDirector.playableAsset as TimelineAsset;
			}
		}

		public override string Id
		{
			get
			{
				if (!(_currentTimelineAsset != null))
				{
					return "";
				}
				return _currentTimelineAsset.name;
			}
		}

		public override bool IsPlaying
		{
			get
			{
				if (_playableDirector != null)
				{
					return _playableDirector.state == PlayState.Playing;
				}
				return false;
			}
		}

		public void Play(PlayableAsset timelineAsset)
		{
			_playableDirector.playableAsset = timelineAsset;
			_playableDirector.time = 0.0;
			Play();
		}

		public PlayableDirector GetPlayableDirector()
		{
			return _playableDirector;
		}
	}
}
