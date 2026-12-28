using Common.Utilities;
using DG.Tweening;
using LuXuan.UI;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPSpriteAnimationView : Singleton<PPSpriteAnimationView>
	{
		[SerializeField]
		private CanvasGroup m_CanvasGroup;

		[SerializeField]
		private RectTransform m_Root;

		[Header("照片項目")]
		[Tooltip("動圖視窗（含展示區與底部操作列）：顯示照片項目時整個關掉")]
		[SerializeField]
		private GameObject m_SpriteWindowRoot;

		[Tooltip("照片視窗：顯示照片項目（PPGalleryEntry.Photo）時打開，其餘時間關閉")]
		[SerializeField]
		private GameObject m_PhotoWindowRoot;

		[Tooltip("照片視窗裡顯示照片的 Image，只換 sprite，尺寸／比例照場景上的設定")]
		[SerializeField]
		private Image m_PhotoImage;

		[Header("Party 互動")]
		[Tooltip("Party 動圖才顯示的操作 UI（速度條列、按鈕列），一般動圖時整組隱藏")]
		[SerializeField]
		private GameObject[] m_PartyControlRoots;

		[Tooltip("速度條，只影響 Sex（Active），範圍讀 party_settings")]
		[SerializeField]
		private Slider m_SpeedSlider;

		[Tooltip("重置：回到 Sex")]
		[SerializeField]
		private LButton m_ResetBtn;

		[Tooltip("射精：播 Climax，播完自動接 Post-Climax 循環")]
		[SerializeField]
		private LButton m_ClimaxBtn;

		[Tooltip("事後：播 Break")]
		[SerializeField]
		private LButton m_BreakBtn;

		private PPPartyCharacterView m_PartyCharacter;

		private bool m_IsClimaxPlaying;

		private PPPartySettingsMeta PartySettings
		{
			get
			{
				PPGalleryApplication instance = Singleton<PPGalleryApplication>.Instance;
				if (!(instance != null) || !(instance.GalleryStoriesMeta != null))
				{
					return null;
				}
				return instance.GalleryStoriesMeta.PartySettings;
			}
		}

		protected override void Awake()
		{
			base.Awake();
			if (m_ResetBtn != null)
			{
				m_ResetBtn.OnClick += HandleResetClicked;
			}
			if (m_ClimaxBtn != null)
			{
				m_ClimaxBtn.OnClick += HandleClimaxClicked;
			}
			if (m_BreakBtn != null)
			{
				m_BreakBtn.OnClick += HandleBreakClicked;
			}
			if (m_SpeedSlider != null)
			{
				m_SpeedSlider.minValue = 0f;
				m_SpeedSlider.maxValue = 1f;
				m_SpeedSlider.onValueChanged.AddListener(HandleSpeedSliderChanged);
			}
			SetPartyControlsVisible(visible: false);
			SetPhotoMode(null);
		}

		public void Show()
		{
			m_CanvasGroup.DOKill();
			m_CanvasGroup.SetInteract(active: false, 0f);
			m_CanvasGroup.DOFade(1f, 0.3f).OnComplete(() =>
			{
				m_CanvasGroup.SetInteract(active: true);
			});
		}

		public void Hide()
		{
			ClearRoot();
			Singleton<PPGalleryApplication>.Instance?.SetSpriteMusic(null);
			SetPartyControlsVisible(visible: false);
			SetPhotoMode(null);
			m_CanvasGroup.DOKill();
			m_CanvasGroup.DOFade(0f, 0.3f).OnComplete(() =>
			{
				m_CanvasGroup.SetInteract(active: false);
			});
		}

		public void Display(PPGalleryEntry story)
		{
			ClearRoot();
			bool flag = story?.IsPhoto ?? false;
			SetPhotoMode(flag ? story.Photo : null);
			if (!flag && story != null && story.Prefab != null)
			{
				GameObject gameObject = Object.Instantiate(story.Prefab, m_Root);
				m_PartyCharacter = gameObject.GetComponentInChildren<PPPartyCharacterView>(includeInactive: true);
				if (m_PartyCharacter != null)
				{
					StartPartyInteraction();
				}
				else
				{
					PlayAnimation(gameObject, story.Animation);
				}
			}
			SetPartyControlsVisible(m_PartyCharacter != null);
			Singleton<PPGalleryApplication>.Instance?.SetSpriteMusic(story);
		}

		private void PlayAnimation(GameObject instance, string animationName)
		{
			if (string.IsNullOrEmpty(animationName))
			{
				return;
			}
			Animator component = instance.GetComponent<Animator>();
			if (component != null)
			{
				component.Play(animationName);
				return;
			}
			Animation component2 = instance.GetComponent<Animation>();
			if (component2 != null)
			{
				component2.Play(animationName);
			}
		}

		private void SetPhotoMode(Sprite photo)
		{
			bool flag = photo != null;
			if (m_PhotoImage != null)
			{
				m_PhotoImage.sprite = photo;
			}
			if (m_PhotoWindowRoot != null)
			{
				m_PhotoWindowRoot.SetActive(flag);
			}
			if (m_SpriteWindowRoot != null)
			{
				m_SpriteWindowRoot.SetActive(!flag);
			}
		}

		private void ClearRoot()
		{
			m_PartyCharacter = null;
			m_IsClimaxPlaying = false;
			for (int num = m_Root.childCount - 1; num >= 0; num--)
			{
				Object.Destroy(m_Root.GetChild(num).gameObject);
			}
		}

		private void StartPartyInteraction()
		{
			m_IsClimaxPlaying = false;
			PPPartySettingsMeta partySettings = PartySettings;
			if (m_SpeedSlider != null && partySettings != null)
			{
				m_SpeedSlider.SetValueWithoutNotify(partySettings.GetDefaultSliderNormalizedValue());
			}
			m_PartyCharacter.EnterActive(m_PartyCharacter.CurrentPositionIndex, GetCurrentAnimSpeed());
			UpdatePartyControlsInteractable();
		}

		private void HandleResetClicked()
		{
			if (!(m_PartyCharacter == null) && !m_IsClimaxPlaying)
			{
				m_PartyCharacter.EnterActive(m_PartyCharacter.CurrentPositionIndex, GetCurrentAnimSpeed());
			}
		}

		private void HandleClimaxClicked()
		{
			if (m_PartyCharacter == null || m_IsClimaxPlaying)
			{
				return;
			}
			m_IsClimaxPlaying = true;
			UpdatePartyControlsInteractable();
			PPPartyCharacterView character = m_PartyCharacter;
			character.EnterClimax(null, () =>
			{
				if (!(character != m_PartyCharacter))
				{
					m_IsClimaxPlaying = false;
					UpdatePartyControlsInteractable();
				}
			});
		}

		private void HandleBreakClicked()
		{
			if (!(m_PartyCharacter == null) && !m_IsClimaxPlaying)
			{
				m_PartyCharacter.EnterBreak();
			}
		}

		private void HandleSpeedSliderChanged(float value)
		{
			if (!(m_PartyCharacter == null) && !m_IsClimaxPlaying && m_PartyCharacter.State == PPPartyCharacterState.Active)
			{
				m_PartyCharacter.SetAnimatorSpeed(GetCurrentAnimSpeed());
			}
		}

		private float GetCurrentAnimSpeed()
		{
			PPPartySettingsMeta partySettings = PartySettings;
			if (partySettings == null || m_SpeedSlider == null)
			{
				return 1f;
			}
			return partySettings.GetAnimSpeed(m_SpeedSlider.normalizedValue);
		}

		private void SetPartyControlsVisible(bool visible)
		{
			if (m_PartyControlRoots == null)
			{
				return;
			}
			GameObject[] partyControlRoots = m_PartyControlRoots;
			foreach (GameObject gameObject in partyControlRoots)
			{
				if (gameObject != null)
				{
					gameObject.SetActive(visible);
				}
			}
		}

		private void UpdatePartyControlsInteractable()
		{
			bool interactable = !m_IsClimaxPlaying;
			if (m_ResetBtn != null)
			{
				m_ResetBtn.interactable = interactable;
			}
			if (m_ClimaxBtn != null)
			{
				m_ClimaxBtn.interactable = interactable;
			}
			if (m_BreakBtn != null)
			{
				m_BreakBtn.interactable = interactable;
			}
			if (m_SpeedSlider != null)
			{
				m_SpeedSlider.interactable = interactable;
			}
		}
	}
}
