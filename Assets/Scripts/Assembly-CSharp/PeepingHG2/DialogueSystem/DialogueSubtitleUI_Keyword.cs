using System;
using System.Threading;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using Febucci.UI.Core;
using LuXuan.DialogueSystem;
using LuXuan.DialogueSystem.Unity;
using LuXuan.Localization;
using LuXuan.UI;
using PeepingHG2.Keyword;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using R3;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Settings;

namespace PeepingHG2.DialogueSystem
{
	public class DialogueSubtitleUI_Keyword<TKeywordCollector> : DialogueSubtitleUI_Mono where TKeywordCollector : TMP_LinkShower, IKeywordCollectable
	{
		[Header("Actor Name")]
		[Tooltip("（選填）")]
		[SerializeField]
		private LocalizedText_TextMeshProUGUI _actorNameText;

		[Tooltip("（選填）")]
		[SerializeField]
		private string _actoNameTextSettingKey = "Generic_Bold";

		[Header("Subtitle")]
		[SerializeField]
		private LocalizedText_TextMeshProUGUI _subtitleText;

		[SerializeField]
		private string _subtitleTextSettingKey = "Generic_Normal";

		[SerializeField]
		private TypewriterCore _typewriter;

		[Tooltip("（選填）")]
		[SerializeField]
		private GameObject _advanceTip;

		[SerializeField]
		private float _delayAfterTypewriterShowed = 0.15f;

		[Header("Playback")]
		[SerializeField]
		private float _fastSpeedMultiplier = 4f;

		[SerializeField]
		private float _autoAdvanceDelay = 0.5f;

		[SerializeField]
		private float _fastAutoAdvanceDelay = 0.1f;

		[Header("Keyword")]
		[SerializeField]
		private TKeywordCollector _keywordCollector;

		private Action _onFinish;

		private CancellationTokenSource _showCts;

		private CancellationTokenSource _modeChangeCts;

		private CancellationTokenSource _autoAdvanceCts;

		private IDisposable _updateTextAnimatorDisposable;

		private Action<DialoguePlaybackMode> _onPlaybackModeChanged;

		private float _readStartTime;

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

		public override bool IsSkippable
		{
			get
			{
				if (_onFinish != null)
				{
					return !IsAdvanceLocked;
				}
				return false;
			}
		}

		public override void Dispose()
		{
			CancelShow();
			CancelModeChangeAdvance();
			_updateTextAnimatorDisposable?.Dispose();
			UnsubscribePlaybackMode();
			ClearAdvanceLock();
			IsShowed = false;
			_onFinish = null;
		}

		public override void ResetSubtitle()
		{
			Hide();
		}

		public override void Show(DialogueString actorName, ILocalizationService localizationService, DialogueString subtitle, Action onFinish)
		{
			ShowInternal(actorName, localizationService, subtitle, onFinish).Forget();
		}

		private async UniTaskVoid ShowInternal(DialogueString actorName, ILocalizationService localizationService, DialogueString subtitle, Action onFinish)
		{
			if (IsShowing || IsShowed)
			{
				Hide();
			}
			ClearAdvanceLock();
			_showCts = new CancellationTokenSource();
			SetAdvanceTip(isShow: false);
			_onFinish = onFinish;
			if (_actorNameText != null)
			{
				actorName.LocalizedText.TextSetting = localizationService.GetLocalizedTextSetting(_actoNameTextSettingKey);
				_actorNameText.SetTextProperties(actorName.LocalizedText);
			}
			subtitle.LocalizedText.TextSetting = localizationService.GetLocalizedTextSetting(_subtitleTextSettingKey);
			_subtitleText.SetTextProperties(subtitle.LocalizedText);
			SubscribePlaybackMode();
			_typewriter.ShowText(subtitle.LocalizedText.Text);
			_readStartTime = Time.time;
			_typewriter.StartShowingText(restart: true);
			ApplyTypewriterSpeed(Singleton<PPCoreApplication>.Instance.DialoguePlaybackMode);
			_updateTextAnimatorDisposable = Observable.EveryUpdate().Subscribe((Unit _) =>
			{
				UpdateTextAnimator();
			});
			_keywordCollector.StartUpdateColor();
			UpdateTextAnimator();
			await UniTask.WaitWhile(() => _typewriter.isShowingText, PlayerLoopTiming.Update, _showCts.Token);
			await UniTask.Delay((int)(_delayAfterTypewriterShowed * 1000f), ignoreTimeScale: false, PlayerLoopTiming.Update, _showCts.Token);
			DialoguePlaybackMode dialoguePlaybackMode = Singleton<PPCoreApplication>.Instance.DialoguePlaybackMode;
			if (dialoguePlaybackMode == DialoguePlaybackMode.Auto || dialoguePlaybackMode == DialoguePlaybackMode.Fast)
			{
				IsShowed = true;
				SetAdvanceTip(isShow: false);
				int num = (int)(((dialoguePlaybackMode == DialoguePlaybackMode.Fast) ? _fastAutoAdvanceDelay : _autoAdvanceDelay) * 1000f);
				if (dialoguePlaybackMode == DialoguePlaybackMode.Auto)
				{
					int autoAdvanceWaitMs = GetAutoAdvanceWaitMs();
					if (autoAdvanceWaitMs > num)
					{
						num = autoAdvanceWaitMs;
					}
				}
				CancellationTokenSource showCts = _showCts;
				CancellationTokenSource autoAdvanceCts = (_autoAdvanceCts = new CancellationTokenSource());
				try
				{
					await UniTask.Delay(num, ignoreTimeScale: false, PlayerLoopTiming.Update, autoAdvanceCts.Token);
					await WaitWhilePauseMenuOpen(autoAdvanceCts.Token);
				}
				catch (OperationCanceledException)
				{
					if (_showCts != showCts)
					{
						throw;
					}
					_showCts.Dispose();
					_showCts = null;
					_updateTextAnimatorDisposable.Dispose();
					if (IsSkippable && Singleton<PPCoreApplication>.Instance.DialoguePlaybackMode == DialoguePlaybackMode.Manual)
					{
						SetAdvanceTip(isShow: true);
					}
					return;
				}
				finally
				{
					if (_autoAdvanceCts == autoAdvanceCts)
					{
						_autoAdvanceCts = null;
						autoAdvanceCts.Dispose();
					}
				}
				_showCts.Dispose();
				_showCts = null;
				_updateTextAnimatorDisposable.Dispose();
				UnsubscribePlaybackMode();
				AdvanceDialogue();
			}
			else
			{
				_showCts.Dispose();
				_showCts = null;
				_updateTextAnimatorDisposable.Dispose();
				if (IsSkippable)
				{
					SetAdvanceTip(isShow: true);
				}
				IsShowed = true;
			}
		}

		private void SubscribePlaybackMode()
		{
			UnsubscribePlaybackMode();
			_onPlaybackModeChanged = HandlePlaybackModeChanged;
			Singleton<PPCoreApplication>.Instance.OnDialoguePlaybackModeChanged += _onPlaybackModeChanged;
		}

		private void HandlePlaybackModeChanged(DialoguePlaybackMode mode)
		{
			ApplyTypewriterSpeed(mode);
			switch (mode)
			{
			case DialoguePlaybackMode.Manual:
				CancelModeChangeAdvance();
				CancelAutoAdvance();
				break;
			case DialoguePlaybackMode.Auto:
			case DialoguePlaybackMode.Fast:
				if (IsShowed && IsSkippable)
				{
					CancelModeChangeAdvance();
					_modeChangeCts = new CancellationTokenSource();
					AdvanceAfterVoiceIfNeeded(mode, _modeChangeCts.Token).Forget();
				}
				break;
			}
		}

		private async UniTaskVoid AdvanceAfterVoiceIfNeeded(DialoguePlaybackMode mode, CancellationToken ct)
		{
			if (mode == DialoguePlaybackMode.Auto)
			{
				int autoAdvanceWaitMs = GetAutoAdvanceWaitMs();
				if (autoAdvanceWaitMs > 0)
				{
					try
					{
						await UniTask.Delay(autoAdvanceWaitMs, ignoreTimeScale: false, PlayerLoopTiming.Update, ct);
					}
					catch (OperationCanceledException)
					{
						return;
					}
				}
			}
			try
			{
				await WaitWhilePauseMenuOpen(ct);
			}
			catch (OperationCanceledException)
			{
				return;
			}
			if (!ct.IsCancellationRequested)
			{
				AdvanceDialogue();
			}
		}

		private static UniTask WaitWhilePauseMenuOpen(CancellationToken ct)
		{
			PPCoreApplication instance = Singleton<PPCoreApplication>.Instance;
			if (instance == null || !instance.IsPauseMenuOpen)
			{
				return UniTask.CompletedTask;
			}
			return UniTask.WaitWhile(() => Singleton<PPCoreApplication>.Instance != null && Singleton<PPCoreApplication>.Instance.IsPauseMenuOpen, PlayerLoopTiming.Update, ct);
		}

		private int GetAutoAdvanceWaitMs()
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
			if (pPAudioManager != null && pPAudioManager.IsCurrentLineVoiced)
			{
				return pPAudioManager.GetCurrentVoiceRemainingMs();
			}
			return GetReadRemainingMs();
		}

		private int GetReadRemainingMs()
		{
			int charactersCount = _typewriter.TextAnimator.CharactersCount;
			if (charactersCount <= 0)
			{
				return 0;
			}
			PPGameDesignConfig pPGameDesignConfig = null;
			if (Singleton<PPSceneFinder>.Instance != null)
			{
				pPGameDesignConfig = Singleton<PPSceneFinder>.Instance.DesignConfig;
			}
			else if (Singleton<PPGalleryApplication>.Instance != null)
			{
				pPGameDesignConfig = Singleton<PPGalleryApplication>.Instance.DesignConfig;
			}
			float a = 12f;
			float num = 1f;
			if (pPGameDesignConfig != null)
			{
				Locale selectedLocale = LocalizationSettings.SelectedLocale;
				a = pPGameDesignConfig.BubbleReadingCharactersPerSecond;
				num = pPGameDesignConfig.GetBubbleTypewriterSpeedMultiplier((selectedLocale != null) ? selectedLocale.Identifier.Code : null);
			}
			float num2 = (float)charactersCount / (Mathf.Max(a, 0.1f) * num);
			float num3 = _readStartTime + num2 - Time.time;
			if (!(num3 > 0f))
			{
				return 0;
			}
			return (int)(num3 * 1000f);
		}

		private void CancelModeChangeAdvance()
		{
			if (_modeChangeCts != null)
			{
				_modeChangeCts.Cancel();
				_modeChangeCts.Dispose();
				_modeChangeCts = null;
			}
		}

		private void UnsubscribePlaybackMode()
		{
			if (_onPlaybackModeChanged != null)
			{
				Singleton<PPCoreApplication>.Instance.OnDialoguePlaybackModeChanged -= _onPlaybackModeChanged;
				_onPlaybackModeChanged = null;
			}
		}

		private void ApplyTypewriterSpeed(DialoguePlaybackMode mode)
		{
			bool flag = mode == DialoguePlaybackMode.Fast && !IsAdvanceLocked;
			_typewriter.SetTypewriterSpeed(flag ? _fastSpeedMultiplier : 1f);
		}

		protected override void OnAdvanceLockChanged(bool isLocked)
		{
			ApplyTypewriterSpeed(Singleton<PPCoreApplication>.Instance.DialoguePlaybackMode);
			if (isLocked)
			{
				SetAdvanceTip(isShow: false);
			}
			else if (IsShowed && IsSkippable)
			{
				DialoguePlaybackMode dialoguePlaybackMode = Singleton<PPCoreApplication>.Instance.DialoguePlaybackMode;
				if (dialoguePlaybackMode == DialoguePlaybackMode.Auto || dialoguePlaybackMode == DialoguePlaybackMode.Fast)
				{
					CancelModeChangeAdvance();
					_modeChangeCts = new CancellationTokenSource();
					AdvanceAfterVoiceIfNeeded(dialoguePlaybackMode, _modeChangeCts.Token).Forget();
				}
				else
				{
					SetAdvanceTip(isShow: true);
				}
			}
		}

		private void CancelShow()
		{
			if (_showCts != null)
			{
				_showCts.Cancel();
				_showCts.Dispose();
				_showCts = null;
			}
			CancelAutoAdvance();
		}

		private void CancelAutoAdvance()
		{
			CancellationTokenSource autoAdvanceCts = _autoAdvanceCts;
			if (autoAdvanceCts != null)
			{
				_autoAdvanceCts = null;
				autoAdvanceCts.Cancel();
				autoAdvanceCts.Dispose();
			}
		}

		public override void Hide()
		{
			CancelShow();
			CancelModeChangeAdvance();
			_updateTextAnimatorDisposable?.Dispose();
			UnsubscribePlaybackMode();
			ClearAdvanceLock();
			IsShowed = false;
			_onFinish = null;
			SetAdvanceTip(isShow: false);
			_typewriter.StopShowingText();
			_keywordCollector.StopUpdateColor();
		}

		public virtual void UpdateTextAnimator()
		{
			_typewriter.TextAnimator.Animate(Time.deltaTime);
		}

		public override void SkipShowing()
		{
			if (IsSkippable)
			{
				_typewriter.SkipTypewriter();
			}
		}

		public override void AdvanceDialogue()
		{
			if (IsSkippable)
			{
				_keywordCollector.CollectAllKeywords();
				Action onFinish = _onFinish;
				_onFinish = null;
				onFinish?.Invoke();
			}
		}

		public override void SetAdvanceTip(bool isShow)
		{
			if (_advanceTip != null && _advanceTip.activeSelf != isShow)
			{
				_advanceTip.SetActive(isShow);
			}
		}
	}
}
