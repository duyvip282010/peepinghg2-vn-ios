using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace PeepingHG2.DialogueSystem.Timeline
{
	public class DialoguePlayableMixer : PlayableBehaviour
	{
		private PlayableDirector _director;

		public override void OnGraphStart(Playable playable)
		{
			_director = playable.GetGraph().GetResolver() as PlayableDirector;
		}

		public override void ProcessFrame(Playable playable, FrameData info, object playerData)
		{
			PlayableDirector playableDirector = playerData as PlayableDirector;
			if (!Application.isPlaying || playableDirector == null)
			{
				return;
			}
			TimelineAsset timelineAsset = playableDirector.playableAsset as TimelineAsset;
			if (timelineAsset == null)
			{
				return;
			}
			_ = 1.0 / timelineAsset.editorSettings.frameRate;
			int inputCount = playable.GetInputCount();
			for (int i = 0; i < inputCount; i++)
			{
				if (!(playable.GetInputWeight(i) > 0f))
				{
					continue;
				}
				ScriptPlayable<DialoguePlayableBehaviour> playable2 = (ScriptPlayable<DialoguePlayableBehaviour>)playable.GetInput(i);
				DialoguePlayableBehaviour behaviour = playable2.GetBehaviour();
				double num = ((!behaviour.isAtTimelineEnd) ? (playable2.GetDuration() - 0.1) : (playable2.GetDuration() - 0.15));
				bool flag = playable2.GetTime() >= num;
				if (!behaviour.IsDialogueFinished & flag)
				{
					behaviour.UnlockAdvance();
					PlayableGraph playableGraph = playableDirector.playableGraph;
					if (playableGraph.IsValid() && playableGraph.GetRootPlayable(0).GetSpeed() != 0.0)
					{
						playableGraph.GetRootPlayable(0).SetSpeed(0.0);
					}
					break;
				}
			}
		}
	}
}
