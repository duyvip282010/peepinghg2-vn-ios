using System;
using Common.Utilities;
using DG.Tweening;
using FMODUnity;
using PeepingHG2.Event;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPTransitionView : Singleton<PPTransitionView>
	{
		[SerializeField]
		private CanvasGroup _canvasGroup;

		[Tooltip("傳送場景時預設播放的音效（開關門聲）。\n只有 PPGameManager.TeleportToLocation 會取用它，純轉場演出或 CG 用的 Show() 不會播。")]
		[SerializeField]
		private EventReference m_SfxRef_TeleportDefault;

		private DG.Tweening.Sequence m_Sequence;

		public EventReference TeleportDefaultSfx => m_SfxRef_TeleportDefault;

		public bool IsPlaying
		{
			get
			{
				if (m_Sequence != null)
				{
					return m_Sequence.IsActive();
				}
				return false;
			}
		}

		public event Action OnFadeOutStarted;

		private void NotifyFadeOutStarted()
		{
			OnFadeOutStarted?.Invoke();
		}

		public void Init()
		{
			Hide();
		}

		public void Show(PPSimpleEvent onShowComplete, PPSimpleEvent onTransitionComplete, bool hasCustomDuration = false, float duration = 0.5f)
		{
			m_Sequence?.Kill();
			float num = 0.5f;
			float interval = (hasCustomDuration ? duration : num);
			bool flag = _canvasGroup.alpha >= 1f;
			_canvasGroup.SetInteract(active: true);
			m_Sequence = DOTween.Sequence();
			if (!flag)
			{
				m_Sequence.Append(_canvasGroup.DOFade(1f, 0.5f));
			}
			m_Sequence.AppendCallback(() =>
			{
				onShowComplete?.Invoke();
			});
			m_Sequence.AppendInterval(interval);
			m_Sequence.AppendCallback(NotifyFadeOutStarted);
			m_Sequence.Append(_canvasGroup.DOFade(0f, 0.5f));
			m_Sequence.AppendCallback(() =>
			{
				Hide();
				onTransitionComplete?.Invoke();
			});
			m_Sequence.Play();
		}

		public void Open(PPSimpleEvent onComplete)
		{
			m_Sequence?.Kill();
			_canvasGroup.SetInteract(active: true);
			m_Sequence = DOTween.Sequence();
			m_Sequence.Append(_canvasGroup.DOFade(1f, 0.5f));
			m_Sequence.AppendCallback(() =>
			{
				onComplete?.Invoke();
			});
			m_Sequence.Play();
		}

		public void Close(PPSimpleEvent onComplete, float delay = 0f)
		{
			m_Sequence?.Kill();
			m_Sequence = DOTween.Sequence();
			if (delay > 0f)
			{
				m_Sequence.AppendInterval(delay);
			}
			m_Sequence.AppendCallback(NotifyFadeOutStarted);
			m_Sequence.Append(_canvasGroup.DOFade(0f, 0.5f));
			m_Sequence.AppendCallback(() =>
			{
				Hide();
				onComplete?.Invoke();
			});
			m_Sequence.Play();
		}

		public void Hide()
		{
			m_Sequence?.Kill();
			m_Sequence = null;
			_canvasGroup.SetInteract(active: false);
			_canvasGroup.alpha = 0f;
		}
	}
}
