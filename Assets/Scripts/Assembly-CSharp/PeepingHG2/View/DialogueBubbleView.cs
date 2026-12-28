using System;
using System.Collections;
using System.Threading;
using Common.Utilities;
using Cysharp.Threading.Tasks;
using FMOD.Studio;
using FMODUnity;
using PeepingHG2.Keyword;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using TMPro;
using UnityEngine;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Playables;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class DialogueBubbleView : MonoBehaviour
	{
		[Header("Required References")]
		[SerializeField]
		private RectTransform m_RectTransform;

		[SerializeField]
		private CanvasGroup m_CanvasGroup;

		[SerializeField]
		private LocalizeStringEvent m_LocalizeStringEvent;

		[SerializeField]
		private LayoutElement m_LayoutElement;

		[SerializeField]
		private KeywordCollector_Bubble m_KeywordCollector;

		[Header("Typewriter Settings")]
		[SerializeField]
		private bool m_UseTypewriter = true;

		[SerializeField]
		private float m_CharactersPerSecond = 10f;

		[SerializeField]
		private EventReference m_TypewriterSfx;

		[SerializeField]
		private float m_SfxCooldown = 0.5f;

		[Header("Settings")]
		[SerializeField]
		private float m_MaxWidth = 3f;

		[Header("Emoji Support")]
		[SerializeField]
		private SpriteRenderer m_EmojiRenderer;

		private IDisposable m_UpdateDisposable;

		private CancellationTokenSource m_TypewriterCts;

		private float m_DisplayDeadline = float.PositiveInfinity;

		private float m_ReadStartTime;

		private int m_VisibleCharacterCount = -1;

		private Coroutine m_LingerCoroutine;

		private EventInstance m_Voice;

		private bool m_IsVoicePending;

		private bool m_HasVoice;

		private float m_VoiceEndTime;

		private float m_VoiceVolume;

		private const float VoiceGateFadeSeconds = 0.1f;

		private const float VoiceTailSeconds = 0.25f;

		private Playable m_HeldTimelineRoot;

		private bool m_IsHoldingTimeline;

		private bool m_IsTimelineHoldAbandoned;

		public bool IsLingering => m_LingerCoroutine != null;

		public CanvasGroup CanvasGroup => m_CanvasGroup;

		public SpriteRenderer EmojiRenderer => m_EmojiRenderer;

		public LocalizeStringEvent LocalizeStringEvent => m_LocalizeStringEvent;

		private void Awake()
		{
			m_LocalizeStringEvent.OnUpdateString.AddListener(OnUpdateString);
		}

		private void OnDestroy()
		{
			m_LocalizeStringEvent.OnUpdateString.RemoveListener(OnUpdateString);
			if (m_KeywordCollector != null)
			{
				m_KeywordCollector.StopUpdateColor();
			}
			StopTypewriter();
			StopVoice();
			m_UpdateDisposable?.Dispose();
		}

		private void OnEnable()
		{
			TMP_Text tMPText = GetTMPText();
			if (tMPText != null)
			{
				tMPText.ForceMeshUpdate();
			}
		}

		private void OnDisable()
		{
			StopTypewriter();
			StopVoice();
			m_UpdateDisposable?.Dispose();
			m_UpdateDisposable = null;
			if (m_LingerCoroutine != null)
			{
				m_LingerCoroutine = null;
				UnityEngine.Object.Destroy(gameObject);
			}
		}

		private TMP_Text GetTMPText()
		{
			if (m_KeywordCollector != null && m_KeywordCollector.TMPText != null)
			{
				return m_KeywordCollector.TMPText;
			}
			return GetComponentInChildren<TMP_Text>();
		}

		private void StopTypewriter()
		{
			if (m_TypewriterCts != null)
			{
				m_TypewriterCts.Cancel();
				m_TypewriterCts.Dispose();
				m_TypewriterCts = null;
			}
		}

		private void OnUpdateString(string text)
		{
			StopTypewriter();
			m_UpdateDisposable?.Dispose();
			if (m_IsVoicePending)
			{
				m_IsVoicePending = false;
				StartVoice();
			}
			if (m_UseTypewriter)
			{
				m_TypewriterCts = new CancellationTokenSource();
				StartTypewriter(text, m_TypewriterCts.Token).Forget();
				return;
			}
			TMP_Text tMPText = GetTMPText();
			if (tMPText != null)
			{
				tMPText.text = text;
				tMPText.maxVisibleCharacters = 99999;
				tMPText.ForceMeshUpdate();
				m_VisibleCharacterCount = tMPText.textInfo.characterCount;
			}
			UpdateLayout();
			if (m_KeywordCollector != null)
			{
				m_KeywordCollector.UpdateDectectingLinkChanged();
				m_KeywordCollector.UpdateAllLinkColor();
			}
		}

		private async UniTaskVoid StartTypewriter(string text, CancellationToken token)
		{
			TMP_Text tmp = GetTMPText();
			if (tmp == null)
			{
				return;
			}
			tmp.text = text;
			tmp.maxVisibleCharacters = 99999;
			UpdateLayout();
			tmp.maxVisibleCharacters = 0;
			await UniTask.Yield(PlayerLoopTiming.LastPostLateUpdate, token);
			if (this == null || token.IsCancellationRequested)
			{
				return;
			}
			tmp.ForceMeshUpdate();
			UpdateLayout();
			int totalVisibleCharacters = (m_VisibleCharacterCount = tmp.textInfo.characterCount);
			tmp.maxVisibleCharacters = 0;
			if (m_KeywordCollector != null)
			{
				m_KeywordCollector.UpdateDectectingLinkChanged();
			}
			float elapsed = 0f;
			float duration = GetTypingDuration(totalVisibleCharacters);
			float lastSfxTime = 0f - m_SfxCooldown;
			while (tmp.maxVisibleCharacters < totalVisibleCharacters)
			{
				elapsed += Time.deltaTime;
				float num = ((duration > 0f) ? Mathf.Clamp01(elapsed / duration) : 1f);
				tmp.maxVisibleCharacters = Mathf.FloorToInt(num * (float)totalVisibleCharacters);
				if (m_KeywordCollector != null)
				{
					m_KeywordCollector.UpdateAllLinkColor();
				}
				if (Time.time - lastSfxTime >= m_SfxCooldown && !m_TypewriterSfx.IsNull && !m_HasVoice && IsSfxAudible())
				{
					Singleton<PPMainApplication>.Instance.AudioManager.PlayOneShot(m_TypewriterSfx);
					lastSfxTime = Time.time;
				}
				await UniTask.Yield(token);
				if (this == null || token.IsCancellationRequested)
				{
					return;
				}
			}
			tmp.maxVisibleCharacters = totalVisibleCharacters;
			if (m_KeywordCollector != null)
			{
				m_KeywordCollector.UpdateAllLinkColor();
			}
			m_TypewriterCts?.Dispose();
			m_TypewriterCts = null;
		}

		private float GetTypingDuration(int characterCount)
		{
			PPGameDesignConfig pPGameDesignConfig = ((Singleton<PPSceneFinder>.Instance != null) ? Singleton<PPSceneFinder>.Instance.DesignConfig : null);
			float localeSpeedMultiplier = GetLocaleSpeedMultiplier(pPGameDesignConfig);
			float num = ((pPGameDesignConfig != null) ? pPGameDesignConfig.BubbleMinDwellTime : 2f);
			float a = (float)characterCount / (m_CharactersPerSecond * localeSpeedMultiplier);
			float b = m_DisplayDeadline - Time.time - num;
			return Mathf.Max(Mathf.Min(a, b), 0f);
		}

		private static float GetLocaleSpeedMultiplier(PPGameDesignConfig designConfig)
		{
			if (designConfig == null)
			{
				return 1f;
			}
			Locale selectedLocale = LocalizationSettings.SelectedLocale;
			return designConfig.GetBubbleTypewriterSpeedMultiplier((selectedLocale != null) ? selectedLocale.Identifier.Code : null);
		}

		public float GetRemainingReadSeconds()
		{
			if (m_VisibleCharacterCount <= 0)
			{
				return 0f;
			}
			PPGameDesignConfig pPGameDesignConfig = ((Singleton<PPSceneFinder>.Instance != null) ? Singleton<PPSceneFinder>.Instance.DesignConfig : null);
			float a = ((pPGameDesignConfig != null) ? pPGameDesignConfig.BubbleReadingCharactersPerSecond : 12f);
			float num = (float)m_VisibleCharacterCount / (Mathf.Max(a, 0.1f) * GetLocaleSpeedMultiplier(pPGameDesignConfig));
			return m_ReadStartTime + num - Time.time;
		}

		public float GetRemainingVoiceSeconds()
		{
			if (!m_Voice.isValid())
			{
				return 0f;
			}
			return Mathf.Max(m_VoiceEndTime - Time.time, 0f);
		}

		public float GetRemainingLingerSeconds()
		{
			return Mathf.Max(GetRemainingReadSeconds(), GetRemainingVoiceSeconds());
		}

		public void LingerThenDestroy(float lingerSeconds, float fadeDuration)
		{
			if (!isActiveAndEnabled)
			{
				UnityEngine.Object.Destroy(gameObject);
				return;
			}
			if (lingerSeconds <= 0f)
			{
				StopVoice();
			}
			if (m_LingerCoroutine != null)
			{
				StopCoroutine(m_LingerCoroutine);
			}
			m_LingerCoroutine = StartCoroutine(LingerRoutine(lingerSeconds, fadeDuration));
		}

		private IEnumerator LingerRoutine(float lingerSeconds, float fadeDuration)
		{
			if (lingerSeconds > 0f)
			{
				yield return new WaitForSeconds(lingerSeconds);
			}
			float startAlpha = m_CanvasGroup.alpha;
			for (float elapsed = 0f; elapsed < fadeDuration; elapsed += Time.deltaTime)
			{
				SetAlpha(Mathf.Lerp(startAlpha, 0f, elapsed / fadeDuration));
				yield return null;
			}
			m_LingerCoroutine = null;
			UnityEngine.Object.Destroy(gameObject);
		}

		private bool IsSfxAudible()
		{
			if (m_CanvasGroup == null || m_CanvasGroup.alpha <= 0.01f)
			{
				return false;
			}
			if (IsInCameraView())
			{
				return !IsCoveredByCG();
			}
			return false;
		}

		private static bool IsCoveredByCG()
		{
			if (Singleton<PPCharacterCGView>.Instance != null && Singleton<PPCharacterCGView>.Instance.IsShowing)
			{
				return true;
			}
			if (Singleton<PPDualCharacterCGView>.Instance != null && Singleton<PPDualCharacterCGView>.Instance.IsShowing)
			{
				return true;
			}
			return false;
		}

		private bool IsVoiceAudible()
		{
			if (IsInCameraView())
			{
				return !IsCoveredByCG();
			}
			return false;
		}

		private bool IsInCameraView()
		{
			UnityEngine.Camera main = UnityEngine.Camera.main;
			if (main == null)
			{
				return false;
			}
			Vector3 vector = main.WorldToViewportPoint(transform.position);
			if (vector.z > 0f && vector.x >= 0f && vector.x <= 1f && vector.y >= 0f)
			{
				return vector.y <= 1f;
			}
			return false;
		}

		private static PPAudioManager GetAudioManager()
		{
			if (Singleton<PPMainApplication>.Instance != null)
			{
				return Singleton<PPMainApplication>.Instance.AudioManager;
			}
			if (Singleton<PPGalleryApplication>.Instance != null)
			{
				return Singleton<PPGalleryApplication>.Instance.AudioManager;
			}
			return null;
		}

		private void StartVoice()
		{
			PPAudioManager audioManager = GetAudioManager();
			if (audioManager != null)
			{
				m_Voice = audioManager.PlayBubbleVoice(m_LocalizeStringEvent.StringReference, out var lengthSeconds);
				if (m_Voice.isValid())
				{
					m_HasVoice = true;
					m_VoiceEndTime = ((lengthSeconds > 0f) ? (Time.time + lengthSeconds) : 0f);
					m_VoiceVolume = (IsVoiceAudible() ? 1f : 0f);
					m_Voice.setVolume(m_VoiceVolume);
				}
			}
		}

		public void StopVoice()
		{
			m_IsVoicePending = false;
			m_VoiceEndTime = 0f;
			ReleaseTimelineHold();
			if (m_Voice.isValid())
			{
				PPAudioManager audioManager = GetAudioManager();
				if (audioManager != null)
				{
					audioManager.StopBubbleVoice(m_Voice);
				}
				else
				{
					m_Voice.stop(FMOD.Studio.STOP_MODE.IMMEDIATE);
					m_Voice.release();
				}
				m_Voice = default;
			}
		}

		public void TryHoldTimelineUntilVoiceEnds(Playable timelineRoot)
		{
			if (!m_IsHoldingTimeline && !m_IsTimelineHoldAbandoned && !(GetRemainingVoiceSeconds() <= 0f) && timelineRoot.IsValid() && timelineRoot.GetSpeed() != 0.0)
			{
				timelineRoot.SetSpeed(0.0);
				m_HeldTimelineRoot = timelineRoot;
				m_IsHoldingTimeline = true;
			}
		}

		private void ReleaseTimelineHold()
		{
			if (m_IsHoldingTimeline)
			{
				m_IsHoldingTimeline = false;
				if (m_HeldTimelineRoot.IsValid() && m_HeldTimelineRoot.GetSpeed() == 0.0)
				{
					m_HeldTimelineRoot.SetSpeed(1.0);
				}
				m_HeldTimelineRoot = default;
			}
		}

		private void UpdateTimelineHold()
		{
			if (m_IsHoldingTimeline)
			{
				if (!m_HeldTimelineRoot.IsValid() || m_HeldTimelineRoot.GetSpeed() != 0.0)
				{
					m_IsHoldingTimeline = false;
					m_IsTimelineHoldAbandoned = true;
					m_HeldTimelineRoot = default;
				}
				else if (GetRemainingVoiceSeconds() <= 0f)
				{
					ReleaseTimelineHold();
				}
			}
		}

		private void Update()
		{
			UpdateTimelineHold();
			if (!m_Voice.isValid())
			{
				return;
			}
			PPAudioManager audioManager = GetAudioManager();
			if (audioManager == null || audioManager.IsDialogueVoicePlaying)
			{
				StopVoice();
				return;
			}
			if (m_VoiceEndTime > 0f && Time.time > m_VoiceEndTime + 0.25f)
			{
				StopVoice();
				return;
			}
			float num = (IsVoiceAudible() ? 1f : 0f);
			if (!Mathf.Approximately(m_VoiceVolume, num))
			{
				m_VoiceVolume = Mathf.MoveTowards(m_VoiceVolume, num, Time.unscaledDeltaTime / 0.1f);
				m_Voice.setVolume(m_VoiceVolume);
			}
		}

		private void UpdateLayout()
		{
			TMP_Text tMPText = GetTMPText();
			if (!(tMPText == null) && !(m_LayoutElement == null))
			{
				m_LayoutElement.enabled = false;
				if (tMPText.preferredWidth > m_MaxWidth)
				{
					m_LayoutElement.enabled = true;
					m_LayoutElement.preferredWidth = m_MaxWidth;
				}
				LayoutRebuilder.MarkLayoutForRebuild(m_RectTransform);
			}
		}

		public void Configure(bool isEmoji, Sprite sprite, LocalizedString localizedString, float availableSeconds = float.PositiveInfinity)
		{
			m_DisplayDeadline = Time.time + availableSeconds;
			m_ReadStartTime = Time.time;
			m_VisibleCharacterCount = -1;
			StopVoice();
			m_HasVoice = false;
			m_IsTimelineHoldAbandoned = false;
			if (isEmoji && sprite != null)
			{
				StopTypewriter();
				m_CanvasGroup.gameObject.SetActive(value: false);
				m_EmojiRenderer.gameObject.SetActive(value: true);
				m_EmojiRenderer.sprite = sprite;
				if (m_KeywordCollector != null)
				{
					m_KeywordCollector.StopUpdateColor();
				}
			}
			else
			{
				m_CanvasGroup.gameObject.SetActive(value: true);
				m_EmojiRenderer.gameObject.SetActive(value: false);
				m_IsVoicePending = Application.isPlaying && localizedString != null;
				SetLocalizedString(localizedString);
				if (m_KeywordCollector != null)
				{
					m_KeywordCollector.StartUpdateColor();
				}
			}
		}

		public void SetLocalizedString(LocalizedString localizedString)
		{
			if (localizedString != null)
			{
				m_LocalizeStringEvent.StringReference = localizedString;
			}
		}

		public void SetAlpha(float alpha)
		{
			m_CanvasGroup.alpha = alpha;
			if (m_EmojiRenderer.gameObject.activeSelf)
			{
				Color color = m_EmojiRenderer.color;
				color.a = alpha;
				m_EmojiRenderer.color = color;
			}
		}
	}
}
