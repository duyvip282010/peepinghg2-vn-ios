using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using LuXuan.DialogueSystem;

namespace PeepingHG2.DialogueSystem
{
	public class DialogueController_AutoBubble : IDialogueController_AutoBubble, IDisposable
	{
		private DialoguePresenter_AutoBubble _presenter;

		private readonly IDialogueNodeEditorMediator _nodeEditorMediator;

		private readonly ISetDialogueUITypeUseCase _setDialogueUITypeUseCase;

		private readonly IStartDialogueUseCase _startDialogueUseCase;

		private readonly IStopDialogueUseCase _stopDialogueUseCase;

		private readonly IStartDialogueLineUseCase _startDialogueLineUseCase;

		private CancellationTokenSource _startDialogueCts;

		public DialogueController_AutoBubble(DialoguePresenterFactory_AutoBubble presenterFactory, IDialogueActorSettingProvider actorSettingProvider, IDialogueNodeEditorMediatorProvider nodeEditorMediatorProvider, IDialogueTextFormatter textFormatter)
		{
			_presenter = presenterFactory.Create();
			_nodeEditorMediator = nodeEditorMediatorProvider.Create();
			_setDialogueUITypeUseCase = new SetDialogueUITypeUseCase(_nodeEditorMediator);
			_startDialogueUseCase = new StartDialogueUseCase(_nodeEditorMediator);
			_stopDialogueUseCase = new StopDialogueUseCase(_nodeEditorMediator);
			_startDialogueLineUseCase = new StartDialogueLineUseCase(actorSettingProvider, _nodeEditorMediator, textFormatter);
			_setDialogueUITypeUseCase.OnSetDialogueUIType += _presenter.SetDialogueUIType;
			_startDialogueLineUseCase.OnDialogueLineStart += _presenter.ShowDialogueLine;
		}

		public void Dispose()
		{
			CancelStartDialogue();
			_nodeEditorMediator.Dispose();
			_setDialogueUITypeUseCase.OnSetDialogueUIType -= _presenter.SetDialogueUIType;
			_startDialogueLineUseCase.OnDialogueLineStart -= _presenter.ShowDialogueLine;
		}

		public void SetDialogueUIType(DialogueUiType uiType)
		{
			_setDialogueUITypeUseCase.SetDialogueUIType(uiType);
		}

		public void ShowDialogueUI(DialogueUiType uiType, bool checkIfHid, bool instant)
		{
			_presenter.ShowDialogueUI(uiType, checkIfHid, instant);
		}

		public void HideDialogueUI(bool checkIfShowed, bool instant, Action onFinish = null)
		{
			_presenter.HideDialogueUI(checkIfShowed, instant, onFinish);
		}

		public bool IsDialogueRunning()
		{
			if (_startDialogueCts == null)
			{
				return false;
			}
			return !_startDialogueCts.IsCancellationRequested;
		}

		public void StartDialogue(string dialogueId, Action onEnd)
		{
			StartDialogueInternal(dialogueId, onEnd).Forget();
		}

		private async UniTaskVoid StartDialogueInternal(string dialogueId, Action onEnd)
		{
			if (IsDialogueRunning())
			{
				StopDialogue(dialogueId, instantHideUI: true);
			}
			CancellationTokenSource cts = (_startDialogueCts = new CancellationTokenSource());
			bool isCanceled = false;
			try
			{
				await _startDialogueUseCase.StartDialogueAsync(dialogueId, cts.Token);
				bool isHiding = true;
				HideDialogueUI(checkIfShowed: false, instant: false, () =>
				{
					isHiding = false;
				});
				await UniTask.WaitWhile(() => isHiding, PlayerLoopTiming.Update, cts.Token);
			}
			catch (OperationCanceledException)
			{
				isCanceled = true;
			}
			catch (Exception arg)
			{
				PPLog.Error($"[DialogueController_AutoBubble] 氣泡對話 [{dialogueId}] 執行中發生例外，強制結束這段對話。{arg}");
				HideDialogueUI(checkIfShowed: false, instant: true);
			}
			finally
			{
				if (!isCanceled)
				{
					if (_startDialogueCts == cts)
					{
						_startDialogueCts = null;
					}
					cts.Dispose();
					onEnd?.Invoke();
				}
			}
		}

		private void CancelStartDialogue()
		{
			if (_startDialogueCts != null)
			{
				_startDialogueCts.Cancel();
				_startDialogueCts.Dispose();
				_startDialogueCts = null;
			}
		}

		public void StopDialogue(string dialogueId, bool instantHideUI, Action onUiHidden = null)
		{
			if (IsDialogueRunning())
			{
				CancelStartDialogue();
				_stopDialogueUseCase.StopDialogue(dialogueId);
				HideDialogueUI(checkIfShowed: false, instantHideUI, onUiHidden);
			}
		}

		public void StartDialogueLine(DialogueActorId actorId, DialogueStringParams dialogueLineParams, Action onFinish)
		{
			_startDialogueLineUseCase.StartDialogueLine(actorId, dialogueLineParams, onFinish);
		}
	}
}
