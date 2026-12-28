using System;
using System.Collections.Generic;
using LuXuan.DialogueSystem;
using LuXuan.Localization;
using LuXuan.UI;
using UnityEngine;

namespace PeepingHG2.DialogueSystem
{
	public class DialogueUI_AutoBubble : MonoBehaviour, IDialogueUI_AutoBubble
	{
		[SerializeField]
		private DialogueUiType _defaultUIType = new DialogueUiType("Default");

		[SerializeField]
		private DialogueCanvasUI_AutoBubble[] _subUis;

		private readonly Dictionary<DialogueUiType, DialogueCanvasUI_AutoBubble> _subUIDict = new Dictionary<DialogueUiType, DialogueCanvasUI_AutoBubble>();

		private DialogueCanvasUI_AutoBubble _currentSubUI;

		private DialogueUiType _currentUIType;

		private void Awake()
		{
			DialogueCanvasUI_AutoBubble[] subUis = _subUis;
			foreach (DialogueCanvasUI_AutoBubble dialogueCanvasUI_AutoBubble in subUis)
			{
				_subUIDict[dialogueCanvasUI_AutoBubble.UIType] = dialogueCanvasUI_AutoBubble;
			}
		}

		public void Initialize(IUILayerManager uILayerManager)
		{
			DialogueCanvasUI_AutoBubble[] subUis = _subUis;
			for (int i = 0; i < subUis.Length; i++)
			{
				subUis[i].Initialize(uILayerManager);
			}
		}

		public void Activate(bool active)
		{
			DialogueCanvasUI_AutoBubble[] subUis = _subUis;
			for (int i = 0; i < subUis.Length; i++)
			{
				subUis[i].Activate(active);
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
				throw new KeyNotFoundException($"[DialogueUI_AutoBubble.Show] 沒有找到對應的 DialogueCanvasUI，無法顯示 uiType[{uiType}] 的對話 UI。");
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

		public void ShowDialogueLine(IDialogueUIReference_AutoBubble uiReference, DialogueActor actor, ILocalizationService localizationService, DialogueString dialogueLine, Action onFinish)
		{
			ValidateAndShowCurrentUI();
			_currentSubUI.ShowDialogueLine(uiReference, actor, localizationService, dialogueLine, onFinish);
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
				Show(_currentUIType, checkIfHid: false, instant: false);
			}
			else
			{
				Show(_currentUIType, checkIfHid: false, instant: false);
			}
		}
	}
}
