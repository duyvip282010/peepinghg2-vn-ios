using System;
using System.Collections.Generic;
using LuXuan.Localization;
using LuXuan.UI;
using UnityEngine;

namespace LuXuan.DialogueSystem.SinglePortrait
{
	public class DialogueUI_SinglePortrait : MonoBehaviour, IDialogueUI_SinglePortrait
	{
		[SerializeField]
		private DialogueUiType _defaultUIType = new DialogueUiType("Default");

		[SerializeField]
		private DialogueCanvasUI_SinglePortrait[] _subUis;

		private readonly Dictionary<DialogueUiType, DialogueCanvasUI_SinglePortrait> _subUIDict = new Dictionary<DialogueUiType, DialogueCanvasUI_SinglePortrait>();

		private DialogueCanvasUI_SinglePortrait _currentSubUI;

		private DialogueUiType _currentUIType;

		private IUILayerManager _uILayerManager;

		public bool IsShowing
		{
			get
			{
				if (_currentSubUI == null)
				{
					return false;
				}
				if (!_currentSubUI.IsOpened)
				{
					return _currentSubUI.IsOpening;
				}
				return true;
			}
		}

		private void Awake()
		{
			EnsureSubUIDict();
		}

		private void EnsureSubUIDict()
		{
			DialogueCanvasUI_SinglePortrait[] subUis = _subUis;
			foreach (DialogueCanvasUI_SinglePortrait dialogueCanvasUI_SinglePortrait in subUis)
			{
				if (!_subUIDict.ContainsKey(dialogueCanvasUI_SinglePortrait.UIType))
				{
					_subUIDict[dialogueCanvasUI_SinglePortrait.UIType] = dialogueCanvasUI_SinglePortrait;
				}
			}
		}

		public void Initialize(IUILayerManager uILayerManager)
		{
			EnsureSubUIDict();
			_uILayerManager = uILayerManager;
			foreach (DialogueCanvasUI_SinglePortrait value in _subUIDict.Values)
			{
				value.Initialize(uILayerManager);
			}
		}

		public void RegisterSubUI(DialogueCanvasUI_SinglePortrait subUI)
		{
			if (!(subUI == null))
			{
				_subUIDict[subUI.UIType] = subUI;
				if (_uILayerManager != null)
				{
					subUI.Initialize(_uILayerManager);
				}
			}
		}

		public void UnregisterSubUI(DialogueCanvasUI_SinglePortrait subUI)
		{
			if (!(subUI == null))
			{
				if (_subUIDict.TryGetValue(subUI.UIType, out var value) && value == subUI)
				{
					_subUIDict.Remove(subUI.UIType);
				}
				if (_currentSubUI == subUI)
				{
					_currentSubUI = null;
				}
			}
		}

		public void SetUIType(DialogueUiType uiType)
		{
			_currentUIType = uiType;
		}

		public void Show(DialogueUiType uiType, bool checkIfHid, bool instant)
		{
			if (!_subUIDict.ContainsKey(uiType))
			{
				throw new KeyNotFoundException($"[DialogueUI_SinglePortrait.Show] 沒有找到對應的 DialogueCanvasUI，無法顯示 uiType[{uiType}] 的對話 UI。");
			}
			_currentUIType = uiType;
			_currentSubUI = _subUIDict[_currentUIType];
			_currentSubUI.Show(checkIfHid, instant);
		}

		public void Hide(bool checkIfShowed, bool instant, Action onFinish = null)
		{
			if (_currentSubUI != null)
			{
				_currentSubUI.Hide(checkIfShowed, instant, OnFinish);
			}
			else
			{
				onFinish?.Invoke();
			}
			void OnFinish()
			{
				_currentSubUI = null;
				onFinish?.Invoke();
			}
		}

		public void SetPortrait(DialogueActorId actorId, DialoguePortraitParams pParams, IDialoguePortraitLoader loader)
		{
			ValidateCurrentUI();
			_currentSubUI.SetPortrait(actorId, pParams, loader);
		}

		public void ShowDialogueLine(DialogueActor actor, ILocalizationService localizationService, DialogueString dialogueLine, Action onFinish)
		{
			ValidateAndShowCurrentUI();
			_currentSubUI.ShowDialogueLine(actor, localizationService, dialogueLine, onFinish);
		}

		public void SetDialogueLineAdvanceLocked(bool isLocked)
		{
			if (!(_currentSubUI == null))
			{
				_currentSubUI.SetSubtitleAdvanceLocked(isLocked);
			}
		}

		public void ShowDialogueOptions(ILocalizationService localizationService, DialogueOptions dialogueOptions, Action<int> onOptionSelected)
		{
			ValidateAndShowCurrentUI();
			_currentSubUI.ShowDialogueOptions(localizationService, dialogueOptions, onOptionSelected);
		}

		private void ValidateCurrentUI()
		{
			if (DialogueUiType.IsNullOrEmpty(_currentUIType))
			{
				_currentUIType = _defaultUIType;
			}
			_currentSubUI = _subUIDict[_currentUIType];
		}

		private void ValidateAndShowCurrentUI()
		{
			if (DialogueUiType.IsNullOrEmpty(_currentUIType))
			{
				_currentUIType = _defaultUIType;
			}
			if (_currentSubUI != null && _currentSubUI.UIType != _currentUIType)
			{
				Hide(checkIfShowed: false, instant: true);
				Show(_currentUIType, checkIfHid: false, instant: true);
			}
			else
			{
				Show(_currentUIType, checkIfHid: false, instant: false);
			}
		}
	}
}
