using LuXuan.InteractSystem;
using LuXuan.Unity.Timeline;
using UnityEngine;
using VContainer;

namespace PeepingHG2.InteractSystem
{
	public class InteractableMono_StartTimeline : InteractableMono
	{
		[SerializeField]
		private string _timelineId;

		[Inject]
		private readonly TimelineManager _timelineManager;

		public override void OnStartInteract(IInteractor interactor)
		{
			_timelineManager.Play(_timelineId);
		}

		public override void OnUpdateInteract(IInteractor interactor)
		{
		}

		public override void OnStopInteract(IInteractor interactor)
		{
		}
	}
}
