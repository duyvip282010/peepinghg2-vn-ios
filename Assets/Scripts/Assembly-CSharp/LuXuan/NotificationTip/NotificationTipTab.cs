using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LuXuan.Localization;
using UnityEngine;

namespace LuXuan.NotificationTip
{
	public class NotificationTipTab : MonoBehaviour, INotificationTipTab
	{
		[SerializeField]
		private NotificationTipTabModel[] _models;

		private NotificationTipTabModel _currentModel;

		private float _showDuration;

		private float _showCounter;

		private int _stackNumbers;

		private TweenerCore<Vector3, Vector3, VectorOptions> _posTweener;

		private CancellationTokenSource _showCts;

		private ILocalizationService _localizationService;

		public NotificationTipParams CurrentParams { get; private set; }

		public bool IsShowed { get; private set; }

		public bool IsShowing { get; private set; }

		public bool IsHiding { get; private set; }

		public float ShowingTime { get; private set; }

		public event Action OnShowed;

		public event Action OnHid;

		private void Awake()
		{
			NotificationTipTabModel[] models = _models;
			foreach (NotificationTipTabModel obj in models)
			{
				obj.Initialize();
				obj.Activate(ative: false);
				obj.ResetContent();
			}
		}

		private void OnDestroy()
		{
			DisposeShowCts();
		}

		public void Activate(bool active)
		{
			if (gameObject.activeSelf != active)
			{
				gameObject.SetActive(active);
			}
		}

		public void ResetContent()
		{
			CurrentParams = default;
			if (_currentModel != null)
			{
				_currentModel.ResetContent();
				_currentModel = null;
			}
			ResetDuration();
			ResetStack();
			IsShowed = false;
			IsShowing = false;
			IsHiding = false;
			ShowingTime = 0f;
		}

		public bool IsIdle()
		{
			if (!IsShowed && !IsShowing)
			{
				return !IsHiding;
			}
			return false;
		}

		public virtual void Show(ILocalizationService localizationService, NotificationTipParams tParams, float showDuration)
		{
			ShowInternal(localizationService, tParams, showDuration).Forget();
		}

		private async UniTaskVoid ShowInternal(ILocalizationService localizationService, NotificationTipParams tParams, float showDuration)
		{
			if (!IsShowed && !IsShowing)
			{
				IsShowing = true;
				CurrentParams = tParams;
				_localizationService = localizationService;
				SwitchModel(localizationService, tParams);
				ShowingTime = Time.unscaledTime;
				SetDuration(showDuration);
				AddStack(tParams.StackNumbers);
				Activate(active: true);
				RefreshCancellationToken(ref _showCts);
				await _currentModel.ShowTransitionAsync(_showCts.Token);
				IsShowing = false;
				IsShowed = true;
				OnShowed?.Invoke();
				while (_showCounter < _showDuration)
				{
					_showCounter += Time.unscaledDeltaTime;
					await UniTask.Yield(_showCts.Token);
				}
				_showCts?.Dispose();
				_showCts = null;
				Hide();
			}
		}

		public virtual void Hide()
		{
			HideInternal().Forget();
		}

		private async UniTaskVoid HideInternal()
		{
			if (IsShowed && !IsHiding)
			{
				IsHiding = true;
				DisposeShowCts();
				await _currentModel.HideTransitionAsync();
				IsHiding = false;
				IsShowed = false;
				Activate(active: false);
				ResetContent();
				OnHid?.Invoke();
			}
		}

		private void SwitchModel(ILocalizationService localizationService, NotificationTipParams tParams)
		{
			NotificationTipTabStyle tabStyle = tParams.TabStyle;
			NotificationTipTabModel[] models = _models;
			foreach (NotificationTipTabModel notificationTipTabModel in models)
			{
				if (notificationTipTabModel.Style == tabStyle)
				{
					_currentModel = notificationTipTabModel;
					notificationTipTabModel.Activate(ative: true);
				}
				else
				{
					notificationTipTabModel.Activate(ative: false);
				}
			}
			if (_currentModel == null)
			{
				throw new NullReferenceException($"[NotificationTipTab.SwitchModel] 找不到要切換的模組：{tabStyle}");
			}
			_currentModel.SetMessageText(localizationService, tParams.LocalizedMessage);
			_currentModel.SetIcon(tParams.Icon);
		}

		public void SetDuration(float duration)
		{
			_showDuration = duration;
			_showCounter = 0f;
		}

		public void ResetDuration()
		{
			_showDuration = 0f;
			_showCounter = 0f;
		}

		public bool IsStackable()
		{
			if (IsShowing || IsShowed)
			{
				return !IsHiding;
			}
			return false;
		}

		public void AddStack(int stackNumber)
		{
			_stackNumbers += stackNumber;
			if (_stackNumbers > CurrentParams.StackLimit)
			{
				_stackNumbers = CurrentParams.StackLimit;
			}
			if (!(_currentModel == null))
			{
				if (CurrentParams.MessageBuilder != null)
				{
					_currentModel.SetMessageText(_localizationService, new LocalizedTextProperty(CurrentParams.MessageBuilder(_stackNumbers), null));
					_currentModel.ResetStackNumber();
				}
				else
				{
					_currentModel.SetStackNumber(_stackNumbers);
				}
			}
		}

		public void ResetStack()
		{
			_stackNumbers = 0;
			if (_currentModel != null)
			{
				_currentModel.ResetStackNumber();
			}
		}

		public virtual void Move(Vector3 pos, float duration, bool snapping)
		{
			if (_posTweener.IsActive())
			{
				_posTweener.Kill();
			}
			if (duration == 0f)
			{
				transform.localPosition = pos;
			}
			else
			{
				_posTweener = transform.DOLocalMove(pos, duration, snapping).SetUpdate(isIndependentUpdate: true);
			}
		}

		private CancellationToken RefreshCancellationToken(ref CancellationTokenSource cts)
		{
			if (cts != null)
			{
				cts.Cancel();
				cts.Dispose();
			}
			cts = new CancellationTokenSource();
			return cts.Token;
		}

		private void DisposeShowCts()
		{
			if (_showCts != null)
			{
				_showCts.Cancel();
				_showCts.Dispose();
				_showCts = null;
			}
		}
	}
}
