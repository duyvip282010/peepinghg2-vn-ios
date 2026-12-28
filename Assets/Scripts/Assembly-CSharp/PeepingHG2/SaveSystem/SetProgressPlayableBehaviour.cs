using System;
using LuXuan.SaveSystem;
using LuXuan.Unity.Timeline;
using UnityEngine.Playables;

namespace PeepingHG2.SaveSystem
{
	[Serializable]
	public class SetProgressPlayableBehaviour : LPlayableBehaviour
	{
		public string Id;

		public ProgressData Data;

		public bool AddIfNotExist;

		public bool ShouldSave;

		public byte SlotNumber;

		private IProgressSaveTimelineMediator _mediator;

		private ISaveTimelineMediator_Game _saveMediator;

		internal void SetMediator(IProgressSaveTimelineMediator mediator, ISaveTimelineMediator_Game saveMediator)
		{
			_mediator = mediator;
			_saveMediator = saveMediator;
		}

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			if (!IsPlayable())
			{
				return;
			}
			if (AddIfNotExist)
			{
				if (!_mediator.ContainProgress(Id))
				{
					_mediator.AddProgress(Id, Data);
				}
			}
			else
			{
				_mediator.SetProgress(Id, Data);
			}
			if (ShouldSave)
			{
				_saveMediator.Save(SlotNumber);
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
				throw new NullReferenceException("[SetProgressPlayableBehaviour.IsPlayable] 未設置 ProgressSaveTimelineMediator，請檢查是否有在 PlayableDirector 的物件上設置。");
			}
			return true;
		}
	}
}
