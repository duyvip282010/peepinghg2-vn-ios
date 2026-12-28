using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPHoldToSkipView : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerExitHandler
	{
		[Header("長按設定")]
		[Tooltip("要按住幾秒才會觸發跳過")]
		[SerializeField]
		private float m_HoldDuration = 1.5f;

		[Header("進度提示")]
		[Tooltip("整組圓環提示，用來淡入淡出")]
		[SerializeField]
		private CanvasGroup m_IndicatorGroup;

		[Tooltip("圓環進度。Image 的 Type 要設成 Filled、Fill Method 設成 Radial 360")]
		[SerializeField]
		private Image m_RadialFill;

		[SerializeField]
		private float m_FadeInDuration = 0.12f;

		[SerializeField]
		private float m_FadeOutDuration = 0.25f;

		private bool m_IsHolding;

		private bool m_HasFired;

		private float m_Timer;

		private Tween m_FadeTween;

		public event Action OnSkip;

		private void OnEnable()
		{
			m_IsHolding = false;
			m_HasFired = false;
			m_Timer = 0f;
			m_FadeTween?.Kill();
			m_FadeTween = null;
			if (m_IndicatorGroup != null)
			{
				m_IndicatorGroup.alpha = 0f;
			}
			if (m_RadialFill != null)
			{
				m_RadialFill.fillAmount = 0f;
			}
		}

		private void OnDisable()
		{
			m_IsHolding = false;
			m_FadeTween?.Kill();
			m_FadeTween = null;
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (!m_HasFired && (eventData == null || eventData.button == PointerEventData.InputButton.Left))
			{
				m_IsHolding = true;
				m_Timer = 0f;
				if (m_RadialFill != null)
				{
					m_RadialFill.fillAmount = 0f;
				}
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
			if (m_IsHolding)
			{
				m_IsHolding = false;
				m_Timer = 0f;
				FadeOutIndicator();
			}
		}

		private void Update()
		{
			if (m_IsHolding && !m_HasFired)
			{
				m_Timer += Time.deltaTime;
				if (m_RadialFill != null)
				{
					m_RadialFill.fillAmount = ((m_HoldDuration > 0f) ? Mathf.Clamp01(m_Timer / m_HoldDuration) : 1f);
				}
				if (!(m_Timer < m_HoldDuration))
				{
					m_HasFired = true;
					m_IsHolding = false;
					FadeOutIndicator();
					OnSkip?.Invoke();
				}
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

		private void FadeOutIndicator()
		{
			if (m_IndicatorGroup == null)
			{
				if (m_RadialFill != null)
				{
					m_RadialFill.fillAmount = 0f;
				}
				return;
			}
			m_FadeTween?.Kill();
			m_FadeTween = m_IndicatorGroup.DOFade(0f, m_FadeOutDuration).OnComplete(() =>
			{
				if (m_RadialFill != null)
				{
					m_RadialFill.fillAmount = 0f;
				}
			});
		}
	}
}
