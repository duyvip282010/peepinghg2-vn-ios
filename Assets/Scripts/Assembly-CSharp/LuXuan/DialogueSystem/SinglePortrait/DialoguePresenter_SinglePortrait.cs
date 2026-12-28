using System;
using System.Collections.Generic;
using LuXuan.AssetManagement;
using LuXuan.DialogueSystem.Unity;
using LuXuan.Localization;
using LuXuan.UI;
using VContainer.Unity;

namespace LuXuan.DialogueSystem.SinglePortrait
{
	public class DialoguePresenter_SinglePortrait : IStartable, IDisposable
	{
		private readonly ILocalizationService _localizationService;

		private readonly IUILayerManager _uILayerManager;

		private readonly IDialogueUI_SinglePortrait _dialogueUI;

		private readonly Dictionary<DialoguePortraitType, IDialoguePortraitLoader> _portraitLoaders;

		public DialoguePresenter_SinglePortrait(IAssetService assetService, ILocalizationService localizationService, IUILayerManager uILayerManager, IDialogueUI_SinglePortrait dialogueUI)
		{
			_localizationService = localizationService;
			_uILayerManager = uILayerManager;
			_dialogueUI = dialogueUI;
			_portraitLoaders = new Dictionary<DialoguePortraitType, IDialoguePortraitLoader>
			{
				[DialoguePortraitType.None] = new DialoguePortraitLoader_None(),
				[DialoguePortraitType.Sprite] = new DialoguePortraitLoader_Sprite(assetService),
				[DialoguePortraitType.Spine] = new DialoguePortraitLoader_Spine(assetService)
			};
		}

		public void Start()
		{
			_dialogueUI.Initialize(_uILayerManager);
		}

		public void Dispose()
		{
			DisposePortraitLoaders();
		}

		public void SetDialogueUIType(DialogueUiType uiType)
		{
			_dialogueUI.SetUIType(uiType);
		}

		public void RegisterDialogueSubUI(DialogueCanvasUI_SinglePortrait subUI)
		{
			_dialogueUI.RegisterSubUI(subUI);
		}

		public void UnregisterDialogueSubUI(DialogueCanvasUI_SinglePortrait subUI)
		{
			_dialogueUI.UnregisterSubUI(subUI);
		}

		public bool IsShowingDialogueUI()
		{
			return _dialogueUI.IsShowing;
		}

		public void ShowDialogueUI(DialogueUiType uiType, bool checkIfHid, bool instant)
		{
			_dialogueUI.Show(uiType, checkIfHid, instant);
		}

		public void HideDialogueUI(bool checkIfShowed, bool instant, bool disposePortraitLoaders, Action onFinish = null)
		{
			_dialogueUI.Hide(checkIfShowed, instant, OnFinish);
			void OnFinish()
			{
				if (disposePortraitLoaders)
				{
					DisposePortraitLoaders();
				}
				onFinish?.Invoke();
			}
		}

		public void SetPortrait(DialogueActorId actorId, DialoguePortraitParams portraitParams)
		{
			_dialogueUI.SetPortrait(actorId, portraitParams, _portraitLoaders[portraitParams.PortraitType]);
		}

		public void ShowDialogueLine(DialogueActor actor, DialogueString dialogueLine, Action onFinish)
		{
			_dialogueUI.ShowDialogueLine(actor, _localizationService, dialogueLine, onFinish);
		}

		public void SetDialogueLineAdvanceLocked(bool isLocked)
		{
			_dialogueUI.SetDialogueLineAdvanceLocked(isLocked);
		}

		public void ShowDialogueOptions(DialogueOptions options, Action<int> onOptionSelected)
		{
			_dialogueUI.ShowDialogueOptions(_localizationService, options, onOptionSelected);
		}

		private void DisposePortraitLoaders()
		{
			foreach (IDialoguePortraitLoader value in _portraitLoaders.Values)
			{
				value.CancelLoading();
				value.Dispose();
			}
		}
	}
}
