using LuXuan.Sequence.Unity;
using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.Timeline;
using VContainer;

namespace PeepingHG2.Sequence
{
	public class LSequence_PlayTimeline : LSequence_Mono
	{
		[SerializeField]
		private string _timelineId;

		[Tooltip("如果沒有設定，則會使用 _timelineId")]
		[SerializeField]
		private TimelineAsset _timelineAsset;

		[Inject]
		private TimelineManager _timelineManager;

		private ITimelineController _timelineController;

		protected override void OnStartPlaying()
		{
			string id = ((_timelineAsset != null) ? _timelineAsset.name : _timelineId);
			_timelineController = _timelineManager.Play(id);
		}

		public override void OnPlaying()
		{
			if (_timelineController != null && !_timelineController.IsPlaying)
			{
				OnEnd();
			}
		}

		protected override void OnEnd()
		{
			base.OnEnd();
			_timelineController = null;
		}

		protected override void OnStop()
		{
			_timelineManager.Stop(_timelineId);
			_timelineController = null;
		}
	}
}
