using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.View
{
	public class PPHoldToFastForwardView : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
	{
		[Header("加速指示")]
		[Tooltip("加速指示 UI（例如 ▶▶ 圖示），按住時淡入、放開淡出")]
		[SerializeField]
		private CanvasGroup m_IndicatorGroup;

		[SerializeField]
		private float m_FadeInDuration = 0.12f;

		[SerializeField]
		private float m_FadeOutDuration = 0.25f;

		private Tween m_FadeTween;

		public bool IsHolding { get; private set; }

		private void OnEnable()
		{
			IsHolding = false;
			m_FadeTween?.Kill();
			m_FadeTween = null;
			if (m_IndicatorGroup != null)
			{
				m_IndicatorGroup.alpha = 0f;
			}
		}

		private void OnDisable()
		{
			IsHolding = false;
			m_FadeTween?.Kill();
			m_FadeTween = null;
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (eventData == null || eventData.button == PointerEventData.InputButton.Left)
			{
				IsHolding = true;
				FadeIndicator(1f, m_FadeInDuration);
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			CancelHold();
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			CancelHold();
		}

		private void CancelHold()
		{
			if (IsHolding)
			{
				IsHolding = false;
				FadeIndicator(0f, m_FadeOutDuration);
			}
		}

		private void FadeIndicator(float alpha, float duration)
		{
			if (!(m_IndicatorGroup == null))
			{
				m_FadeTween?.Kill();
				m_FadeTween = m_IndicatorGroup.DOFade(alpha, duration);
			}
		}
	}
}
