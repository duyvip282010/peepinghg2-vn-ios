using DG.Tweening;
using LuXuan.UI;
using PeepingHG2.Model;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPPetCameraVideoButton : MonoBehaviour, ISelectHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		[Header("Button Component")]
		[SerializeField]
		private LButton m_Button;

		[Header("Display")]
		[SerializeField]
		private Image m_Thumbnail;

		[SerializeField]
		private LocalizeStringEvent m_Title;

		[ParamLabel("時間戳文字")]
		[SerializeField]
		private LocalizeStringEvent m_Timestamp;

		[Header("Hover 放大")]
		[ParamLabel("放大倍率")]
		[SerializeField]
		private float m_HoverScale = 1.05f;

		[ParamLabel("縮放時間")]
		[SerializeField]
		private float m_HoverScaleDuration = 0.1f;

		[Header("Hover 亮邊外框")]
		[ParamLabel("外框圖")]
		[SerializeField]
		private Image m_HighlightFrame;

		private IPPPetCameraVideoButtonDelegate m_Delegate;

		private Tweener m_ScaleTweener;

		private Tweener m_HighlightTweener;

		public string VideoId { get; private set; }

		public void Init(IPPPetCameraVideoButtonDelegate d)
		{
			m_Delegate = d;
			if (m_Button != null)
			{
				m_Button.OnClickUnityEvent.RemoveListener(HandleOnButtonClick);
				m_Button.OnClickUnityEvent.AddListener(HandleOnButtonClick);
			}
		}

		public void Setup(PPPetCameraVideoMeta video)
		{
			VideoId = video?.Id;
			SetHighlightAlpha(0f);
			if (video != null)
			{
				if (m_Thumbnail != null)
				{
					m_Thumbnail.sprite = video.Thumbnail;
				}
				if (m_Title != null && video.Title != null)
				{
					m_Title.StringReference = video.Title;
				}
				ApplyTimestamp(m_Timestamp, video);
			}
			gameObject.SetActive(video != null);
		}

		public static void ApplyTimestamp(LocalizeStringEvent target, PPPetCameraVideoMeta video)
		{
			if (!(target == null))
			{
				if (video == null || video.TimestampEntry == null || video.TimestampEntry.IsEmpty)
				{
					target.gameObject.SetActive(value: false);
					return;
				}
				target.gameObject.SetActive(value: true);
				target.StringReference = video.TimestampEntry;
				target.StringReference.Arguments = new object[6]
				{
					video.Timestamp.Year,
					video.Timestamp.Month,
					video.Timestamp.Day,
					video.Timestamp.Hour,
					video.Timestamp.Minute,
					video.Timestamp.Second
				};
				target.RefreshString();
			}
		}

		public void Hide()
		{
			VideoId = null;
			gameObject.SetActive(value: false);
		}

		public void HandleOnButtonClick()
		{
			if (!string.IsNullOrEmpty(VideoId))
			{
				m_Delegate?.OnPetCameraVideoButtonClicked(this);
			}
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			if (!(m_Button != null) || m_Button.interactable)
			{
				ScaleTo(m_HoverScale);
				FadeHighlightTo(1f);
			}
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			ScaleTo(1f);
			FadeHighlightTo(0f);
		}

		private void ScaleTo(float scale)
		{
			if (m_ScaleTweener != null && m_ScaleTweener.IsActive())
			{
				m_ScaleTweener.Kill();
			}
			m_ScaleTweener = transform.DOScale(scale, m_HoverScaleDuration).SetEase(Ease.OutQuad);
		}

		private void FadeHighlightTo(float alpha)
		{
			if (!(m_HighlightFrame == null))
			{
				if (m_HighlightTweener != null && m_HighlightTweener.IsActive())
				{
					m_HighlightTweener.Kill();
				}
				m_HighlightTweener = m_HighlightFrame.DOFade(alpha, m_HoverScaleDuration).SetEase(Ease.OutQuad);
			}
		}

		private void OnDisable()
		{
			if (m_ScaleTweener != null && m_ScaleTweener.IsActive())
			{
				m_ScaleTweener.Kill();
			}
			transform.localScale = Vector3.one;
			if (m_HighlightTweener != null && m_HighlightTweener.IsActive())
			{
				m_HighlightTweener.Kill();
			}
			SetHighlightAlpha(0f);
		}

		private void SetHighlightAlpha(float alpha)
		{
			if (!(m_HighlightFrame == null))
			{
				Color color = m_HighlightFrame.color;
				color.a = alpha;
				m_HighlightFrame.color = color;
			}
		}

		public void OnSelect(BaseEventData eventData)
		{
			if ((!(m_Button != null) || m_Button.interactable) && (Mouse.current == null || !Mouse.current.leftButton.isPressed) && (Mouse.current == null || !(Mouse.current.delta.ReadValue().sqrMagnitude > 0.1f)))
			{
				HandleOnButtonClick();
			}
		}
	}
}
