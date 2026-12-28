using System;
using System.Collections.Generic;
using Common.Utilities;
using UnityEngine;
using UnityEngine.Playables;

namespace PeepingHG2.Timeline.Condition
{
	[Serializable]
	public class ConditionBehaviour : PlayableBehaviour
	{
		[NonSerialized]
		public List<string> AddConditionIds;

		[NonSerialized]
		public List<string> RemoveConditionIds;

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			if (!Application.isPlaying)
			{
				return;
			}
			if (AddConditionIds != null)
			{
				foreach (string addConditionId in AddConditionIds)
				{
					if (!string.IsNullOrEmpty(addConditionId))
					{
						Singleton<PPNodeAction>.Instance.AddCondition(addConditionId);
					}
				}
			}
			if (RemoveConditionIds == null)
			{
				return;
			}
			foreach (string removeConditionId in RemoveConditionIds)
			{
				if (!string.IsNullOrEmpty(removeConditionId))
				{
					Singleton<PPNodeAction>.Instance.RemoveCondition(removeConditionId);
				}
			}
		}
	}
}
