using Common.Utilities;
using NodeCanvas.Framework;
using ParadoxNotion.Design;
using PeepingHG2.Manager;
using PeepingHG2.Timeline;
using UnityEngine;
using UnityEngine.Playables;

namespace PeepingHG2.DialogueSystem.NodeCanvas
{
	[Name("播放 Timeline", 0)]
	[Category("Timeline")]
	[Description("播放指定的 Timeline Asset。當 Timeline 播放結束時，會自動執行下一個節點。")]
	[Color("ff6666")]
	public class DialogueNode_PlayTimeline : ActionBasedDTNode
	{
		public PlayableAsset _playableAsset;

		[Tooltip("提前多少秒結束節點（0 表示等待完整播放結束）")]
		public float _endEarlyOffset;

		private PPTimelineDirector _director;

		private PlayableDirector _playableDirector;

		private bool _isStarted;

		private double _targetEndTime;

		public override string name
		{
			get
			{
				if (!(_playableAsset != null))
				{
					return "Play Timeline";
				}
				return "Play " + _playableAsset.name;
			}
		}

		protected override Status OnNodeExecute(Component agent, IBlackboard blackboard)
		{
			_director = Singleton<PPSceneFinder>.Instance.PPTimelineDirector;
			_playableDirector = Singleton<PPSceneFinder>.Instance.PPTimelineDirector.GetPlayableDirector();
			if (_director == null)
			{
				return Error("PPSceneFinder.Instance.PPTimelineDirector is null. Please check the assignment in the scene.");
			}
			if (_playableAsset == null)
			{
				return Error("Timeline Asset is not assigned in the node.");
			}
			_director.Play(_playableAsset);
			_isStarted = true;
			_targetEndTime = _playableAsset.duration - (double)_endEarlyOffset;
			return Status.Running;
		}

		protected override void OnNodeUpdate()
		{
			if (_isStarted && _director != null && _playableDirector != null && (_playableDirector.time >= _targetEndTime || !_director.IsPlaying))
			{
				_isStarted = false;
				NodeEnd();
			}
		}

		protected override void OnReset()
		{
			base.OnReset();
			if (_isStarted && _director != null)
			{
				_director.Stop();
			}
			_isStarted = false;
		}

		public override void OnGraphPaused()
		{
			base.OnGraphPaused();
			if (_isStarted && _director != null)
			{
				_director.Pause();
			}
		}
	}
}
