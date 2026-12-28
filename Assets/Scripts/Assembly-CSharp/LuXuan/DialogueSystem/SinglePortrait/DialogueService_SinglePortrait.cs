using System;
using System.Threading;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using PeepingHG2.Manager;

namespace LuXuan.DialogueSystem.SinglePortrait
{
	public class DialogueService_SinglePortrait : IDisposable
	{
		private readonly DialoguePresenter_SinglePortrait _presenter;

		private readonly IDialogueNodeEditorMediator _nodeEditorMediator;

		private readonly IDialoguePortraitParamsUpdater _portraitParamsUpdater;

		private readonly ISetDialogueUITypeUseCase _setDialogueUITypeUseCase;

		private readonly IStartDialogueUseCase _startDialogueUseCase;

		private readonly IStopDialogueUseCase _stopDialogueUseCase;

		private readonly ISetDialoguePortraitUseCase _setDialoguePortraitUseCase;

		private readonly IStartDialogueLineUseCase _startDialogueLineUseCase;

		private readonly IStartDialogueOptionUseCase _startDialogueOptionUseCase;

		private CancellationTokenSource _startDialogueCts;

		public event Action<string> OnDialogueStart;

		public event Action<string> OnDialogueEnd;

		public event Action<string> OnDialogueStop;

		public event Action<string> OnDialogueNotFound;

		public DialogueService_SinglePortrait(DialoguePresenter_SinglePortrait presenter, IDialogueActorSettingProvider actorSettingProvider, IDialogueNodeEditorMediatorProvider nodeEditorMediatorProvider, IDialogueTextFormatter textFormatter)
		{
			_presenter = presenter;
			_portraitParamsUpdater = new DialoguePortraitParamsUpdater_Default();
			_nodeEditorMediator = nodeEditorMediatorProvider.Create();
			_setDialogueUITypeUseCase = new SetDialogueUITypeUseCase(_nodeEditorMediator);
			_startDialogueUseCase = new StartDialogueUseCase(_nodeEditorMediator);
			_stopDialogueUseCase = new StopDialogueUseCase(_nodeEditorMediator);
			_setDialoguePortraitUseCase = new SetDialoguePortraitUseCase(actorSettingProvider, _nodeEditorMediator, _portraitParamsUpdater);
			_startDialogueLineUseCase = new StartDialogueLineUseCase(actorSettingProvider, _nodeEditorMediator, textFormatter);
			_startDialogueOptionUseCase = new StartDialogueOptionUseCase(_nodeEditorMediator, textFormatter);
			_setDialogueUITypeUseCase.OnSetDialogueUIType += _presenter.SetDialogueUIType;
			_setDialoguePortraitUseCase.OnSetDialoguePortrait += _presenter.SetPortrait;
			_startDialogueLineUseCase.OnDialogueLineStart += _presenter.ShowDialogueLine;
			_startDialogueOptionUseCase.OnDialogueOptionsStart += _presenter.ShowDialogueOptions;
		}

		public void Dispose()
		{
			CancelStartDialogue();
			_nodeEditorMediator.Dispose();
			_setDialogueUITypeUseCase.OnSetDialogueUIType -= _presenter.SetDialogueUIType;
			_setDialoguePortraitUseCase.OnSetDialoguePortrait -= _presenter.SetPortrait;
			_startDialogueLineUseCase.OnDialogueLineStart -= _presenter.ShowDialogueLine;
			_startDialogueOptionUseCase.OnDialogueOptionsStart -= _presenter.ShowDialogueOptions;
		}

		public void SetDialogueUIType(DialogueUiType uiType)
		{
			_setDialogueUITypeUseCase.SetDialogueUIType(uiType);
		}

		public void RegisterDialogueSubUI(DialogueCanvasUI_SinglePortrait subUI)
		{
			_presenter.RegisterDialogueSubUI(subUI);
		}

		public void UnregisterDialogueSubUI(DialogueCanvasUI_SinglePortrait subUI)
		{
			_presenter.UnregisterDialogueSubUI(subUI);
		}

		public void ShowDialogueUI(DialogueUiType uiType, bool checkIfHid, bool instant)
		{
			_presenter.ShowDialogueUI(uiType, checkIfHid, instant);
		}

		public void HideDialogueUI(bool checkIfShowed, bool instant, Action onFinish = null)
		{
			_presenter.HideDialogueUI(checkIfShowed, instant, disposePortraitLoaders: true, onFinish);
			_portraitParamsUpdater.ResetAllEmotionIds();
		}

		private static void StopDialogueLineVoice()
		{
			PPAudioManager pPAudioManager = null;
			if (Singleton<PPMainApplication>.Instance != null)
			{
				pPAudioManager = Singleton<PPMainApplication>.Instance.AudioManager;
			}
			else if (Singleton<PPGalleryApplication>.Instance != null)
			{
				pPAudioManager = Singleton<PPGalleryApplication>.Instance.AudioManager;
			}
			pPAudioManager?.StopVoice();
		}

		public bool IsShowingDialogueUI()
		{
			return _presenter.IsShowingDialogueUI();
		}

		public bool IsDialogueRunning()
		{
			if (_startDialogueCts == null)
			{
				return false;
			}
			return !_startDialogueCts.IsCancellationRequested;
		}

		public void StartDialogue(string dialogueId)
		{
			StartDialogueInternal(dialogueId).Forget();
		}

		private async UniTaskVoid StartDialogueInternal(string dialogueId)
		{
			if (IsDialogueRunning())
			{
				PPLog.Warning("[DialogueService_SinglePortrait.StartDialogue] 對話正在進行中，無法再次開始對話");
				return;
			}
			OnDialogueStart?.Invoke(dialogueId);
			CancellationTokenSource cts = (_startDialogueCts = new CancellationTokenSource());
			bool isCanceled = false;
			bool isDialogueFound = true;
			try
			{
				isDialogueFound = await _startDialogueUseCase.StartDialogueAsync(dialogueId, cts.Token);
				StopDialogueLineVoice();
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
				PPLog.Error($"[DialogueService_SinglePortrait] 對話 [{dialogueId}] 執行中發生例外，強制結束這段對話。\n{arg}");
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
					if (!isDialogueFound)
					{
						OnDialogueNotFound?.Invoke(dialogueId);
					}
					OnDialogueEnd?.Invoke(dialogueId);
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
				OnDialogueStop?.Invoke(dialogueId);
			}
		}

		public void SetDialoguePortrait(DialogueActorId actorId, DialoguePortraitParams portraitParams)
		{
			_setDialoguePortraitUseCase.SetDialoguePortrait(actorId, portraitParams);
		}

		public void StartDialogueLine(DialogueActorId actorId, DialogueStringParams dialogueLineParams, Action onFinish)
		{
			_startDialogueLineUseCase.StartDialogueLine(actorId, dialogueLineParams, onFinish);
		}

		public void SetDialogueLineAdvanceLocked(bool isLocked)
		{
			_presenter.SetDialogueLineAdvanceLocked(isLocked);
		}

		public void StartDialogueOptions(DialogueOptionParams optionParams, Action<int> onOptionSelected)
		{
			_startDialogueOptionUseCase.StartDialogueOptions(optionParams, onOptionSelected);
		}
	}
}
