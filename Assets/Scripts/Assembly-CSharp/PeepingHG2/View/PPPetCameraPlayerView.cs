using System;
using Common.Utilities;
using DG.Tweening;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Localization.Components;
using UnityEngine.UI;
using UnityEngine.Video;

namespace PeepingHG2.View
{
	public class PPPetCameraPlayerView : CanvasOpenClose
	{
		private class SliderScrubDetector : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler
		{
			public Action OnScrubBegin;

			public Action OnScrubEnd;

			public void OnPointerDown(PointerEventData eventData)
			{
				OnScrubBegin?.Invoke();
			}

			public void OnPointerUp(PointerEventData eventData)
			{
				OnScrubEnd?.Invoke();
			}
		}

		[SerializeField]
		private GameObject m_FirstFocusWhenInteractable;

		[Header("影片輸出")]
		[Tooltip("負責解碼播放的 VideoPlayer（渲染模式將於程式中設為 RenderTexture）。")]
		[SerializeField]
		private VideoPlayer m_VideoPlayer;

		[Tooltip("顯示影片畫面的 RawImage（texture 由程式在準備完成後指定）。")]
		[SerializeField]
		private RawImage m_Display;

		[Header("播放控制")]
		[ParamLabel("播放/暫停按鈕圖示")]
		[SerializeField]
		private Image m_PlayPauseIcon;

		[ParamLabel("播放 sprite（暫停中顯示）")]
		[SerializeField]
		private Sprite m_Sprite_Play;

		[ParamLabel("暫停 sprite（播放中顯示）")]
		[SerializeField]
		private Sprite m_Sprite_Pause;

		[Header("中央切換回饋（YT 式：點畫面 toggle，圖示放大淡出）")]
		[ParamLabel("播放圖示")]
		[Tooltip("暫停→播放時顯示並淡出的圖示。")]
		[SerializeField]
		private CanvasGroup m_PlayFeedback;

		[ParamLabel("暫停圖示")]
		[Tooltip("播放→暫停時顯示並淡出的圖示。")]
		[SerializeField]
		private CanvasGroup m_PauseFeedback;

		[ParamLabel("淡出時間")]
		[SerializeField]
		private float m_FeedbackFadeDuration = 0.5f;

		[ParamLabel("淡出時放大倍率")]
		[SerializeField]
		private float m_FeedbackEndScale = 1.3f;

		[Header("進度")]
		[Tooltip("時間軸進度條（可拖曳）。")]
		[SerializeField]
		private Slider m_ProgressSlider;

		[ParamLabel("目前時間文字")]
		[Tooltip("進度條左側，顯示目前播放秒數，如 00:13。")]
		[SerializeField]
		private TextMeshProUGUI m_CurrentTimeText;

		[ParamLabel("影片長度文字")]
		[Tooltip("進度條右側，顯示影片總長度，如 00:25。")]
		[SerializeField]
		private TextMeshProUGUI m_DurationText;

		[Header("錄影時間")]
		[ParamLabel("錄影時間文字")]
		[Tooltip("影片上方的錄影時間戳，格式同歷史紀錄格子（PPPetCameraVideoMeta.TimestampEntry）。")]
		[SerializeField]
		private LocalizeStringEvent m_RecordTimestamp;

		[Header("關鍵字熱點")]
		[ParamLabel("熱點圖層")]
		[Tooltip("影片上可點擊蒐集的關鍵字熱點（依影片資料的「關鍵字熱點軌跡」生成）。留空＝不顯示熱點。")]
		[SerializeField]
		private PPPetCameraKeywordHotspotLayer m_KeywordHotspotLayer;

		private IPetCameraVideoPlayer m_Player;

		private bool m_SuppressSliderCallback;

		private bool m_ResumeAfterScrub;

		private DG.Tweening.Sequence m_FeedbackSequence;

		private PPPetCameraVideoSource m_PendingSource;

		private PPPetCameraVideoMeta m_Video;

		private bool m_IsWaitingStory;

		public override GameObject FirstFocusWhenInteractable => m_FirstFocusWhenInteractable;

		public bool StoryTriggerEnabled { get; set; }

		public Action CancelOverride { get; set; }

		protected virtual IPetCameraVideoPlayer CreatePlayer()
		{
			return new VideoPlayerPetCameraPlayer(m_VideoPlayer, m_Display);
		}

		public override void Initialize(IUILayerManager uILayerManager)
		{
			base.Initialize(uILayerManager);
			m_Player = CreatePlayer();
			m_Player.OnProgress += HandleOnProgress;
			m_Player.OnPlayStateChanged += HandleOnPlayStateChanged;
			m_Player.OnCompleted += HandleOnCompleted;
			if (m_KeywordHotspotLayer != null)
			{
				m_KeywordHotspotLayer.Bind(m_Player);
			}
			if (m_ProgressSlider != null)
			{
				m_ProgressSlider.onValueChanged.AddListener(HandleOnSliderChanged);
				SliderScrubDetector sliderScrubDetector = m_ProgressSlider.gameObject.AddComponent<SliderScrubDetector>();
				sliderScrubDetector.OnScrubBegin = HandleOnScrubBegin;
				sliderScrubDetector.OnScrubEnd = HandleOnScrubEnd;
			}
		}

		protected override void OnDestroy()
		{
			if (m_FeedbackSequence != null && m_FeedbackSequence.IsActive())
			{
				m_FeedbackSequence.Kill();
			}
			if (m_Player != null)
			{
				m_Player.OnProgress -= HandleOnProgress;
				m_Player.OnPlayStateChanged -= HandleOnPlayStateChanged;
				m_Player.OnCompleted -= HandleOnCompleted;
				m_Player.Stop();
			}
			if (m_ProgressSlider != null)
			{
				m_ProgressSlider.onValueChanged.RemoveListener(HandleOnSliderChanged);
			}
			base.OnDestroy();
		}

		public void Setup(PPPetCameraVideoMeta video)
		{
			m_ResumeAfterScrub = false;
			ResetFeedback(m_PlayFeedback);
			ResetFeedback(m_PauseFeedback);
			m_Video = video;
			PPPetCameraVideoButton.ApplyTimestamp(m_RecordTimestamp, video);
			if (m_KeywordHotspotLayer != null)
			{
				m_KeywordHotspotLayer.Setup(video?.KeywordTracks);
			}
			m_PendingSource = video?.Source;
			if (IsOpened || IsOpening)
			{
				LoadPendingSource();
			}
			RefreshTimeUI(0f);
			RefreshPlayPauseIcon();
		}

		protected override void OnOpening()
		{
			base.OnOpening();
			LoadPendingSource();
		}

		private void LoadPendingSource()
		{
			if (m_PendingSource != null)
			{
				PPPetCameraVideoSource pendingSource = m_PendingSource;
				m_PendingSource = null;
				m_Player.Load(pendingSource);
			}
		}

		public void HandleOnPlayPauseClick()
		{
			if (m_Player.IsPlaying)
			{
				m_Player.Pause();
				PlayToggleFeedback(m_PauseFeedback);
			}
			else if (!m_IsWaitingStory)
			{
				PPTriggerId pPTriggerId = ((m_Video != null) ? m_Video.StoryTriggerId : null);
				PPMainApplication instance = Singleton<PPMainApplication>.Instance;
				if (StoryTriggerEnabled && !PPTriggerId.IsNullOrEmpty(pPTriggerId) && instance != null)
				{
					m_IsWaitingStory = true;
					instance.TriggerStoryByTriggerId(pPTriggerId, HandleOnTriggerStoryComplete);
				}
				else
				{
					StartPlay();
				}
			}
		}

		private void HandleOnTriggerStoryComplete()
		{
			m_IsWaitingStory = false;
			if (!(this == null) && m_Player != null && !m_Player.IsPlaying)
			{
				StartPlay();
			}
		}

		private void StartPlay()
		{
			m_Player.Play();
			PlayToggleFeedback(m_PlayFeedback);
		}

		public void HandleOnCloseClick()
		{
			OnCancel();
		}

		private void HandleOnSliderChanged(float value)
		{
			if (!m_SuppressSliderCallback)
			{
				m_Player.Seek(value * m_Player.Duration);
			}
		}

		private void HandleOnScrubBegin()
		{
			if (m_Player.IsPlaying)
			{
				m_ResumeAfterScrub = true;
				m_Player.Pause();
			}
		}

		private void HandleOnScrubEnd()
		{
			if (m_ResumeAfterScrub)
			{
				m_ResumeAfterScrub = false;
				if (!(m_Player.Duration > 0f) || !(m_Player.CurrentTime >= m_Player.Duration - 0.05f))
				{
					m_Player.Play();
				}
			}
		}

		private void HandleOnProgress(float seconds)
		{
			RefreshTimeUI(seconds);
		}

		private void HandleOnPlayStateChanged()
		{
			RefreshPlayPauseIcon();
		}

		private void HandleOnCompleted()
		{
			RefreshPlayPauseIcon();
		}

		private void RefreshPlayPauseIcon()
		{
			if (!(m_PlayPauseIcon == null))
			{
				Sprite sprite = (m_Player.IsPlaying ? m_Sprite_Pause : m_Sprite_Play);
				if (sprite != null)
				{
					m_PlayPauseIcon.sprite = sprite;
				}
			}
		}

		private void RefreshTimeUI(float seconds)
		{
			if (m_ProgressSlider != null && m_Player.Duration > 0f)
			{
				m_SuppressSliderCallback = true;
				m_ProgressSlider.value = Mathf.Clamp01(seconds / m_Player.Duration);
				m_SuppressSliderCallback = false;
			}
			if (m_CurrentTimeText != null)
			{
				m_CurrentTimeText.text = FormatTime(seconds);
			}
			if (m_DurationText != null)
			{
				m_DurationText.text = FormatTime(m_Player.Duration);
			}
		}

		private void PlayToggleFeedback(CanvasGroup icon)
		{
			if (!(icon == null))
			{
				if (m_FeedbackSequence != null && m_FeedbackSequence.IsActive())
				{
					m_FeedbackSequence.Kill();
				}
				ResetFeedback(m_PlayFeedback);
				ResetFeedback(m_PauseFeedback);
				icon.gameObject.SetActive(value: true);
				icon.alpha = 1f;
				icon.transform.localScale = Vector3.one;
				m_FeedbackSequence = DOTween.Sequence().Join(icon.DOFade(0f, m_FeedbackFadeDuration).SetEase(Ease.OutQuad)).Join(icon.transform.DOScale(m_FeedbackEndScale, m_FeedbackFadeDuration).SetEase(Ease.OutQuad))
					.OnComplete(() =>
					{
						icon.gameObject.SetActive(value: false);
					});
			}
		}

		private void ResetFeedback(CanvasGroup icon)
		{
			if (!(icon == null))
			{
				icon.interactable = false;
				icon.blocksRaycasts = false;
				icon.alpha = 0f;
				icon.transform.localScale = Vector3.one;
				icon.gameObject.SetActive(value: false);
			}
		}

		private static string FormatTime(float seconds)
		{
			if (seconds < 0f)
			{
				seconds = 0f;
			}
			int num = Mathf.FloorToInt(seconds);
			return $"{num / 60:00}:{num % 60:00}";
		}

		public override void OnCancel()
		{
			if (CancelOverride != null)
			{
				CancelOverride();
				return;
			}
			m_Player.Stop();
			Close();
			UnityEngine.Object.Destroy(gameObject);
		}
	}
}
