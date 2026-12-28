using System;
using UnityEngine;
using UnityEngine.Playables;

namespace LuXuan.Unity.Timeline
{
	[RequireComponent(typeof(PlayableDirector))]
	public class TimelineController : MonoBehaviour, ITimelineController
	{
		[SerializeField]
		private string _id;

		[SerializeField]
		protected PlayableDirector _playableDirector;

		public virtual string Id => _id;

		public virtual bool IsPlaying
		{
			get
			{
				if (_playableDirector == null)
				{
					return false;
				}
				return _playableDirector.state == PlayState.Playing;
			}
		}

		public event Action<string> OnPlay;

		public event Action<string> OnStop;

		public event Action<string> OnPause;

		public event Action<string> OnResume;

		public virtual void Play()
		{
			_playableDirector.Play();
			OnPlay?.Invoke(_id);
		}

		public virtual void Stop()
		{
			_playableDirector.Stop();
			OnStop?.Invoke(_id);
		}

		public virtual void Pause()
		{
			_playableDirector.Pause();
			OnPause?.Invoke(_id);
		}

		public virtual void Resume()
		{
			_playableDirector.Resume();
			OnResume?.Invoke(_id);
		}
	}
}
