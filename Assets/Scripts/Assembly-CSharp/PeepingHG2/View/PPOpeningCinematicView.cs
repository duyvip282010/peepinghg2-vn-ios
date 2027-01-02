using DG.Tweening;
using PeepingHG2.Event;
using UnityEngine;
using UnityEngine.Playables;

namespace PeepingHG2.View
{
	public class PPOpeningCinematicView : MonoBehaviour
	{
		[SerializeField]
		private PlayableDirector m_Director;

		[Tooltip("prefab root 的 CanvasGroup，跳過時用來淡出")]
		[SerializeField]
		private CanvasGroup m_CanvasGroup;

		[Tooltip("疊在動畫內容最上層的純黑幕。只負責遮住「決定要不要播」之前那幾幀，Play() 時撤掉")]
		[SerializeField]
		private GameObject m_Cover;

		[Tooltip("墊在動畫內容最底層的純黑底。整段動畫都不撤，\n因為 timeline 開頭不一定是不透明的，少了這層就會從動畫後面透出場景")]
		[SerializeField]
		private GameObject m_Backdrop;

		[Tooltip("長按跳過的感應區。沒有指定就是不能跳過")]
		[SerializeField]
		private PPHoldToSkipView m_SkipView;

		[Tooltip("跳過時淡出的時間，避免畫面硬切")]
		[SerializeField]
		private float m_SkipFadeDuration = 0.35f;

		[Header("除錯")]
		[Tooltip("時序記錄。要追這段流程的問題時再打開")]
		[SerializeField]
		private bool m_LogTiming;

		private PPSimpleEvent m_OnComplete;

		private Tween m_FadeTween;

		private bool m_IsPlaying;

		private bool m_IsWaitingForDecision;

		private void Reset()
		{
			m_Director = GetComponent<PlayableDirector>();
			m_CanvasGroup = GetComponent<CanvasGroup>();
		}

		private void Awake()
		{
			if (m_Cover != null)
			{
				m_Cover.SetActive(value: true);
			}
			if (m_Backdrop != null)
			{
				m_Backdrop.SetActive(value: true);
			}
			if (m_CanvasGroup != null)
			{
				m_CanvasGroup.alpha = 1f;
			}
			if (m_SkipView != null)
			{
				m_SkipView.gameObject.SetActive(value: false);
			}
			m_IsWaitingForDecision = true;
			Log("Awake");
		}

		private void Update()
		{
			if (m_IsWaitingForDecision)
			{
				Log("waiting");
			}
		}

		private void Log(string tag)
		{
			if (m_LogTiming)
			{
				GetComponent<Canvas>();
			}
		}

		public void Dismiss()
		{
			Log("Dismiss");
			m_IsWaitingForDecision = false;
			m_OnComplete = null;
			m_IsPlaying = false;
			gameObject.SetActive(value: false);
		}

		public void Play(PPSimpleEvent onComplete)
		{
			Log("Play");
			if (m_IsPlaying)
			{
				return;
			}
			m_IsWaitingForDecision = false;
			m_OnComplete = onComplete;
			if (m_Director == null)
			{
				PPLog.Error("[PPOpeningCinematicView] 沒有指定 PlayableDirector，直接跳過開場動畫");
				Finish();
				return;
			}
			m_Director.stopped += HandleDirectorStopped;
			m_IsPlaying = true;
			gameObject.SetActive(value: true);
			if (m_CanvasGroup != null)
			{
				m_CanvasGroup.alpha = 1f;
			}
			if (m_SkipView != null)
			{
				m_SkipView.gameObject.SetActive(value: true);
				m_SkipView.OnSkip += HandleSkip;
			}
			try
			{
				m_Director.time = 0.0;
				m_Director.Play();
				m_Director.Evaluate();
			}
			catch (System.Exception ex)
			{
				PPLog.Error("[PPOpeningCinematicView] Director.Play/Evaluate exception: " + ex.Message);
				Finish();
				return;
			}
			if (m_Cover != null)
			{
				m_Cover.SetActive(value: false);
			}
		}

		private void HandleSkip()
		{
			if (!m_IsPlaying)
			{
				return;
			}
			if (m_SkipView != null)
			{
				m_SkipView.OnSkip -= HandleSkip;
			}
			if (m_CanvasGroup == null || m_SkipFadeDuration <= 0f)
			{
				m_Director.Stop();
				return;
			}
			m_FadeTween?.Kill();
			m_FadeTween = m_CanvasGroup.DOFade(0f, m_SkipFadeDuration).OnComplete(() =>
			{
				m_Director.Stop();
			});
		}

		private void HandleDirectorStopped(PlayableDirector director)
		{
			Finish();
		}

		private void Finish()
		{
			if (m_Director != null)
			{
				m_Director.stopped -= HandleDirectorStopped;
			}
			if (m_SkipView != null)
			{
				m_SkipView.OnSkip -= HandleSkip;
			}
			m_FadeTween?.Kill();
			m_FadeTween = null;
			m_IsPlaying = false;
			gameObject.SetActive(value: false);
			PPSimpleEvent onComplete = m_OnComplete;
			m_OnComplete = null;
			onComplete?.Invoke();
		}
	}
}
