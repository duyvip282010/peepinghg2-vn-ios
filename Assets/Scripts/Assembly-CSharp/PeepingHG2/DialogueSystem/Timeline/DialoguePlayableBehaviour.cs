using System;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using LuXuan.DialogueSystem;
using LuXuan.Localization;
using PeepingHG2.DialogueSystem.NodeCanvas;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using PeepingHG2.View;
using UnityEngine;
using UnityEngine.Playables;

namespace PeepingHG2.DialogueSystem.Timeline
{
	[Serializable]
	public class DialoguePlayableBehaviour : PlayableBehaviour
	{
		public bool UpdatePortrait;

		public PPShowSpineSettingModel PortraitSettings;

		public DialogueNodeLineParams DialogueLine;

		public bool ForceFullPlayback;

		[NonSerialized]
		public bool IsDialogueFinished = true;

		[NonSerialized]
		public PlayableDirector Director;

		private bool _isRecovering;

		private bool _finishPendingDuringRecovery;

		private bool _advanceLockActive;

		public bool hasAdjacentClip;

		public bool isAtTimelineEnd;

		public bool isLastClipOfTrack;

		public double clipEnd;

		public override void OnGraphStart(Playable playable)
		{
			Director = playable.GetGraph().GetResolver() as PlayableDirector;
		}

		public override void OnGraphStop(Playable playable)
		{
			if (Application.isPlaying)
			{
				UnlockAdvance();
			}
		}

		public override void OnBehaviourPlay(Playable playable, FrameData info)
		{
			if (Application.isPlaying)
			{
				StartRecovery();
				IsDialogueFinished = false;
				if (UpdatePortrait)
				{
					Singleton<PPNodeAction>.Instance.ShowSpinePortrait(PortraitSettings);
				}
				DialogueLine.LocalizedString.Arguments = null;
				DialogueStringParams dialogueLineParams = new DialogueStringParams(new LocalizationKey((Guid)DialogueLine.LocalizedString.TableReference, (long)DialogueLine.LocalizedString.TableEntryReference), DialogueLine.GetArguments());
				Singleton<PPCoreApplication>.Instance.DialogueService.StartDialogueLine(PortraitSettings.Actor, dialogueLineParams, OnDialogueLineFinish);
				if (ForceFullPlayback)
				{
					Singleton<PPCoreApplication>.Instance.DialogueService.SetDialogueLineAdvanceLocked(isLocked: true);
					_advanceLockActive = true;
				}
			}
		}

		public void UnlockAdvance()
		{
			if (_advanceLockActive)
			{
				_advanceLockActive = false;
				if (Singleton<PPCoreApplication>.Instance != null)
				{
					Singleton<PPCoreApplication>.Instance.DialogueService.SetDialogueLineAdvanceLocked(isLocked: false);
				}
			}
		}

		private async void StartRecovery()
		{
			_isRecovering = true;
			_finishPendingDuringRecovery = false;
			await UniTask.Delay(100, DelayType.UnscaledDeltaTime);
			_isRecovering = false;
			if (_finishPendingDuringRecovery)
			{
				_finishPendingDuringRecovery = false;
				ProcessFinishLogic();
			}
		}

		public override void OnBehaviourPause(Playable playable, FrameData info)
		{
			if (!Application.isPlaying)
			{
				return;
			}
			UnlockAdvance();
			if (IsDialogueFinished || !(Director != null) || !Director.playableGraph.IsValid())
			{
				return;
			}
			double time = playable.GetTime();
			double duration = playable.GetDuration();
			if (!(time >= duration - 0.02))
			{
				return;
			}
			Playable rootPlayable = Director.playableGraph.GetRootPlayable(0);
			if (rootPlayable.IsValid() && rootPlayable.GetSpeed() > 0.0)
			{
				rootPlayable.SetSpeed(0.0);
				if (clipEnd > 0.0)
				{
					Director.time = clipEnd;
				}
			}
		}

		private void OnDialogueLineFinish()
		{
			ProcessFinishLogic();
		}

		private void ProcessFinishLogic()
		{
			if (IsDialogueFinished)
			{
				return;
			}
			if (_isRecovering)
			{
				_finishPendingDuringRecovery = true;
				return;
			}
			IsDialogueFinished = true;
			if (Director == null || !Director.playableGraph.IsValid())
			{
				return;
			}
			if (Director.playableGraph.GetRootPlayable(0).GetSpeed() == 0.0)
			{
				ResumeTimelineAfterFrame();
			}
			if (clipEnd > 0.0)
			{
				Director.time = clipEnd;
			}
			if (!hasAdjacentClip)
			{
				try
				{
					Singleton<PPCoreApplication>.Instance.DialogueService.HideDialogueUI(checkIfShowed: false, instant: false);
					Singleton<PPDialoguePortraitView>.Instance.Hide();
				}
				catch (Exception arg)
				{
					PPLog.Error($"[DialoguePlayableBehaviour] Error hiding Dialogue UI: {arg}");
				}
			}
			if (isLastClipOfTrack)
			{
				Singleton<PPDialoguePortraitView>.Instance.Hide();
			}
		}

		private async void ResumeTimelineAfterFrame()
		{
			await UniTask.Yield();
			if (Director != null && Director.playableGraph.IsValid())
			{
				Director.playableGraph.GetRootPlayable(0).SetSpeed(1.0);
			}
		}
	}
}
