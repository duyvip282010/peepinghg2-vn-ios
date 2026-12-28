using System;
using Cysharp.Threading.Tasks;
using LuXuan.DialogueSystem.Unity;
using LuXuan.Localization;
using LuXuan.UI;
using PeepingHG2.View;
using UnityEngine;
using UnityEngine.InputSystem;

namespace LuXuan.DialogueSystem.SinglePortrait
{
	public class DialogueCanvasUI_SinglePortrait : CanvasOpenClose
	{
		[Header("Dialogue")]
		[SerializeField]
		private DialogueUiType _uiType = new DialogueUiType("Default");

		[Tooltip("（可選填）")]
		[SerializeField]
		private DialoguePortraitUI _portraitUI;

		[SerializeField]
		private DialogueSubtitleUI_Mono _subtitleUI;

		[Tooltip("（可選填）沒有設置時，此 UI 無法顯示對話選項。")]
		[SerializeField]
		private DialogueOptionUI_Mono _optionUI;

		[SerializeField]
		private string _advanceInputActionName = "AdvanceDialogue";

		[SerializeField]
		private LButton _advanceButton;

		[SerializeField]
		private DialoguePlaybackToggleView _playbackToggleView;

		private InputAction _advanceInputAction;

		private Action<InputAction.CallbackContext> _onInputAdvanceDialogueAction;

		public DialogueUiType UIType => _uiType;

		public override GameObject FirstFocusWhenInteractable => null;

		private void Awake()
		{
			_advanceInputAction = InputSystem.actions.FindAction(_advanceInputActionName);
			_onInputAdvanceDialogueAction = (InputAction.CallbackContext obj) =>
			{
				OnAdvanceDialogue();
			};
		}

		protected override void OnDestroy()
		{
			base.OnDestroy();
			_subtitleUI.Dispose();
			_advanceInputAction.performed -= _onInputAdvanceDialogueAction;
			_onInputAdvanceDialogueAction = null;
			_advanceButton.ResetOnClickAction();
		}

		public void Show(bool checkIfHid, bool instant)
		{
			Open(instant, checkIfHid, notify: true, playAudio: true);
		}

		public void Hide(bool checkIfShowed, bool instant, Action onFinish)
		{
			_advanceInputAction.performed -= _onInputAdvanceDialogueAction;
			_advanceButton.ResetOnClickAction();
			if (onFinish != null)
			{
				CloseAsync(instant, checkIfShowed, notify: true, playAudio: true).ContinueWith(onFinish);
			}
			else
			{
				Close(instant, checkIfShowed, notify: true, playAudio: true);
			}
		}

		protected override void OnBeforeOpened()
		{
			base.OnBeforeOpened();
			_advanceInputAction.performed += _onInputAdvanceDialogueAction;
			_advanceButton.SetOnClickAction(OnAdvanceDialogue);
			if (_playbackToggleView != null)
			{
				_playbackToggleView.Initialize();
			}
		}

		protected override void OnAfterClosed()
		{
			base.OnAfterClosed();
			if (_portraitUI != null)
			{
				_portraitUI.ResetPortrait();
			}
			_subtitleUI.ResetSubtitle();
			if (_optionUI != null)
			{
				_optionUI.ResetOptions();
			}
			_advanceInputAction.performed -= _onInputAdvanceDialogueAction;
			_advanceButton.ResetOnClickAction();
			if (_playbackToggleView != null)
			{
				_playbackToggleView.Dispose();
			}
		}

		public void SetPortrait(DialogueActorId actorId, DialoguePortraitParams pParams, IDialoguePortraitLoader loader)
		{
			if (!(_portraitUI == null))
			{
				_portraitUI.ActivatePortrait(actorId, pParams, loader);
			}
		}

		public void ShowDialogueLine(DialogueActor actor, ILocalizationService localizationService, DialogueString dialogueLine, Action onFinish)
		{
			_subtitleUI.Show(actor.Name, localizationService, dialogueLine, onFinish);
			if (_optionUI != null)
			{
				_optionUI.Hide();
			}
		}

		public void SetSubtitleAdvanceLocked(bool isLocked)
		{
			_subtitleUI.SetAdvanceLocked(isLocked);
		}

		public void ShowDialogueOptions(ILocalizationService localizationService, DialogueOptions dialogueOptions, Action<int> onOptionSelected)
		{
			if (_optionUI == null)
			{
				PPLog.Error($"[DialogueCanvasUI_SinglePortrait.ShowDialogueOptions] uiType[{_uiType}] 沒有設置 OptionUI，無法顯示對話選項，對話將會卡住。");
				return;
			}
			if (_playbackToggleView != null && _playbackToggleView.IsHidden)
			{
				_playbackToggleView.SetHidden(hidden: false);
			}
			_optionUI.Show(localizationService, dialogueOptions, onOptionSelected);
			_subtitleUI.SetAdvanceTip(isShow: false);
		}

		private void OnAdvanceDialogue()
		{
			if (IsInteractable)
			{
				if (_playbackToggleView != null && _playbackToggleView.IsHidden)
				{
					_playbackToggleView.SetHidden(hidden: false);
				}
				else
				{
					SkipDialogueLine();
				}
			}
		}

		public void SkipDialogueLine()
		{
			if ((_optionUI != null && (_optionUI.IsShowing || _optionUI.IsShowed)) || !_subtitleUI.IsSkippable)
			{
				return;
			}
			if (!_subtitleUI.IsShowed)
			{
				if (_subtitleUI.IsShowing)
				{
					_subtitleUI.SkipShowing();
				}
			}
			else
			{
				_subtitleUI.AdvanceDialogue();
			}
		}

		public override void OnCancel()
		{
		}
	}
}
