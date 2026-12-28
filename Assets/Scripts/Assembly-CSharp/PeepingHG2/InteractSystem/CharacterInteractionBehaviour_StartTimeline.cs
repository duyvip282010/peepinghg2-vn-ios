using LuXuan.Unity.Timeline;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Timeline;
using VContainer;

namespace PeepingHG2.InteractSystem
{
	public class CharacterInteractionBehaviour_StartTimeline : CharacterInteractionBehaviour
	{
		[Header("要播放的 timeline，可以不填 timelineId")]
		[SerializeField]
		private TimelineAsset _timelineAsset;

		[SerializeField]
		private string _timelineId;

		[Inject]
		private readonly TimelineManager _timelineManager;

		public override void HandlePointerClick(PointerEventData eventData)
		{
			HandleInteract();
		}

		public override void HandleInteract()
		{
			string id = (string.IsNullOrEmpty(_timelineId) ? _timelineAsset.name : _timelineId);
			_timelineManager.Play(id);
		}
	}
}
