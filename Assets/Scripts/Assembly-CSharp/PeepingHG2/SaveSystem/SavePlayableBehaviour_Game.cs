using System;
using LuXuan.Unity.Timeline;
using UnityEngine.Playables;

namespace PeepingHG2.SaveSystem
{
	[Serializable]
	public class SavePlayableBehaviour_Game : LPlayableBehaviour
	{
		public byte SlotNumber;

		private ISaveTimelineMediator_Game _mediator;

		internal void SetMediator(ISaveTimelineMediator_Game mediator)
		{
			_mediator = mediator;
		}

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			if (IsPlayable())
			{
				_mediator.Save(SlotNumber);
			}
		}

		public override void OnPlayableDestroy(Playable playable)
		{
			if (IsPlayable())
			{
				_mediator = null;
			}
		}

		private bool IsPlayable()
		{
			if (_mediator == null)
			{
				throw new NullReferenceException("[SavePlayableBehaviour.IsPlayable] 未設置 SaveTimelineMediator，請檢查是否有在 PlayableDirector 的物件上設置。");
			}
			return true;
		}
	}
}
