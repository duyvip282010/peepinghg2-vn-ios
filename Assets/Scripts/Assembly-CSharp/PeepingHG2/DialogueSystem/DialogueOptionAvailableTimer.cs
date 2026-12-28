using System;
using R3;
using TMPro;
using UnityEngine;

namespace PeepingHG2.DialogueSystem
{
	public class DialogueOptionAvailableTimer : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _text;

		private readonly ReactiveProperty<float> _remainingTime = new ReactiveProperty<float>();

		private IDisposable _timerDisposable;

		private void Awake()
		{
			_remainingTime.Subscribe((float time) =>
			{
				_text.text = time.ToString("F2");
			}).AddTo(this);
		}

		private void Start()
		{
			Hide();
		}

		public void SetAndShowAvailableTime(float availableTime)
		{
			if (!(availableTime <= 0f))
			{
				_remainingTime.Value = availableTime;
				Show();
			}
		}

		public void StartCountdown(Action onTimeOut)
		{
			if (_remainingTime.Value <= 0f)
			{
				return;
			}
			_timerDisposable?.Dispose();
			_timerDisposable = Observable.EveryUpdate().Subscribe((Unit _) =>
			{
				_remainingTime.Value -= Time.deltaTime;
				if (_remainingTime.Value <= 0f)
				{
					_timerDisposable.Dispose();
					onTimeOut?.Invoke();
				}
			}).AddTo(this);
		}

		public void Stop()
		{
			Hide();
			_remainingTime.Value = 0f;
			_timerDisposable?.Dispose();
		}

		private void Show()
		{
			if (!_text.enabled)
			{
				_text.enabled = true;
			}
		}

		private void Hide()
		{
			if (_text.enabled)
			{
				_text.enabled = false;
			}
		}
	}
}
