using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using LuXuan.DialogueSystem;
using LuXuan.DialogueSystem.Unity;
using LuXuan.Localization;
using LuXuan.ObjectPool.Unity;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.DialogueSystem
{
	public class DialogueOptionUI_PeepingHG2 : DialogueOptionUI_Mono
	{
		[SerializeField]
		private SimpleGameObjectPoolMono _buttonPool;

		[SerializeField]
		private Transform _buttonParent;

		[SerializeField]
		private Transform _buttonPoolParent;

		[SerializeField]
		private string _buttonTextSettingKey = "Generic_Normal";

		[Tooltip("（可選填）")]
		[SerializeField]
		private DialogueOptionAvailableTimer _availableTimer;

		[SerializeField]
		private float _selectableDelay = 0.25f;

		[Header("Stack Layout（第 0 個選項在最上面，格位由底部往上堆疊，anchor bottom-right）")]
		[SerializeField]
		private float _buttonHeight = 60f;

		[SerializeField]
		private float _xOffsetPerStep = -30f;

		[SerializeField]
		private float _ySpacing = 10f;

		private readonly List<SimplePooledGameObjectMono> _optionButtonPooledObjs = new List<SimplePooledGameObjectMono>();

		private readonly List<DialogueOptionButton> _optionButtons = new List<DialogueOptionButton>();

		private CancellationTokenSource _showCts;

		public override bool IsShowing
		{
			get
			{
				if (_showCts == null)
				{
					return false;
				}
				return !_showCts.IsCancellationRequested;
			}
		}

		public override bool IsShowed { get; protected set; }

		public override void Dispose()
		{
			CancelShow();
			IsShowed = false;
		}

		public override void ResetOptions()
		{
			Hide();
		}

		public override void Show(ILocalizationService localizationService, DialogueOptions dialogueOptions, Action<int> onOptionSelected)
		{
			ShowInternal(localizationService, dialogueOptions, onOptionSelected).Forget();
		}

		private async UniTaskVoid ShowInternal(ILocalizationService localizationService, DialogueOptions dialogueOptions, Action<int> onOptionSelected)
		{
			if (IsShowing || IsShowed)
			{
				Hide();
			}
			_showCts = new CancellationTokenSource();
			for (int i = 0; i < dialogueOptions.Count; i++)
			{
				SimplePooledGameObjectMono simplePooledGameObjectMono = _buttonPool.Get(_buttonParent, worldPositionStays: false);
				_optionButtonPooledObjs.Add(simplePooledGameObjectMono);
				DialogueOptionButton component = simplePooledGameObjectMono.GetComponent<DialogueOptionButton>();
				DialogueString optionString = dialogueOptions.GetOptionString(i);
				optionString.LocalizedText.TextSetting = localizationService.GetLocalizedTextSetting(_buttonTextSettingKey);
				component.SetOnClickAction(Hide);
				component.Show(optionString, i, onOptionSelected);
				component.interactable = false;
				_optionButtons.Add(component);
			}
			LayoutOptionsBottomUp();
			if (_availableTimer != null)
			{
				_availableTimer.SetAndShowAvailableTime(dialogueOptions.AvailableTime);
			}
			await UniTask.Delay((int)(_selectableDelay * 1000f), ignoreTimeScale: false, PlayerLoopTiming.Update, _showCts.Token);
			int num = -1;
			for (int j = 0; j < _optionButtons.Count; j++)
			{
				bool isDisabled = dialogueOptions.GetOptionString(j).IsDisabled;
				_optionButtons[j].interactable = !isDisabled;
				if (!isDisabled && num == -1)
				{
					num = j;
				}
			}
			if (_availableTimer != null)
			{
				_availableTimer.StartCountdown(() =>
				{
					onOptionSelected(0);
				});
			}
			if (num != -1)
			{
				FocusOption(num);
			}
			_showCts.Dispose();
			_showCts = null;
			IsShowed = true;
		}

		private void CancelShow()
		{
			if (_showCts != null)
			{
				_showCts.Cancel();
				_showCts.Dispose();
				_showCts = null;
			}
		}

		public override void Hide()
		{
			CancelShow();
			IsShowed = false;
			RecycleOptionButtons();
			if (_availableTimer != null)
			{
				_availableTimer.Stop();
			}
		}

		public override void FocusOption(int index)
		{
			if (index >= 0 && index < _optionButtons.Count && _optionButtons[index] != null && _optionButtons[index].interactable)
			{
				EventSystem.current.SetSelectedGameObject(_optionButtons[index].gameObject);
			}
		}

		private void LayoutOptionsBottomUp()
		{
			float num = _buttonHeight + _ySpacing;
			for (int i = 0; i < _optionButtons.Count; i++)
			{
				int num2 = _optionButtons.Count - 1 - i;
				((RectTransform)_optionButtons[i].transform).anchoredPosition = new Vector2((float)num2 * _xOffsetPerStep, (float)num2 * num);
			}
		}

		private void RecycleOptionButtons()
		{
			if (_optionButtons.Count != 0)
			{
				foreach (DialogueOptionButton optionButton in _optionButtons)
				{
					optionButton.Hide();
				}
				_optionButtons.Clear();
			}
			if (_optionButtonPooledObjs.Count == 0)
			{
				return;
			}
			foreach (SimplePooledGameObjectMono optionButtonPooledObj in _optionButtonPooledObjs)
			{
				optionButtonPooledObj.RecycleItselfBackToPool(_buttonPoolParent, worldPositionStays: false, insertToFirst: false);
			}
			_optionButtonPooledObjs.Clear();
		}
	}
}
