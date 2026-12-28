using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

namespace PeepingHG2.View
{
	public class PPDragHint : MonoBehaviour
	{
		[SerializeField]
		private Image m_HandImage;

		[SerializeField]
		private Sprite m_OpenSprite;

		[SerializeField]
		private Sprite m_PinchSprite;

		[SerializeField]
		private GameObject m_Arrow;

		[SerializeField]
		private float m_FadeOutDuration = 0.15f;

		private const float k_IdleEpsilon = 0.001f;

		private RectTransform m_HandRect;

		private Vector2 m_HandOrigin;

		private float m_HandAlpha = 1f;

		private bool m_HasOrigin;

		private Vector2 m_Direction = Vector2.up;

		private float m_TargetDistance = 0.5f;

		private bool m_IsPressed;

		private float m_Progress;

		private bool m_IsIdle = true;

		private Tween m_FadeTween;

		private void Awake()
		{
			CacheOrigin();
		}

		private void OnDisable()
		{
			m_FadeTween?.Kill();
			m_FadeTween = null;
		}

		private void CacheOrigin()
		{
			if (!m_HasOrigin && !(m_HandImage == null))
			{
				m_HandRect = m_HandImage.rectTransform;
				m_HandOrigin = m_HandRect.anchoredPosition;
				m_HandAlpha = m_HandImage.color.a;
				m_HasOrigin = true;
			}
		}

		public void Init(Vector2 direction, float targetDistance)
		{
			CacheOrigin();
			m_Direction = direction.normalized;
			m_TargetDistance = targetDistance;
			m_IsPressed = false;
			m_Progress = 0f;
			SetIdle();
		}

		public void SetIdle()
		{
			m_IsIdle = true;
			RestoreHand();
			Refresh();
		}

		public void SetPressed(bool pressed)
		{
			m_IsPressed = pressed;
			if (pressed)
			{
				m_IsIdle = false;
				RestoreHand();
				Refresh();
			}
			else if (m_Progress > 0.001f)
			{
				FadeOutHand();
				Refresh();
			}
			else
			{
				SetIdle();
			}
		}

		public void FadeOut(TweenCallback onComplete)
		{
			if (m_HandImage == null)
			{
				onComplete?.Invoke();
				return;
			}
			FadeOutHand();
			if (m_FadeTween != null && m_FadeTween.IsActive())
			{
				m_FadeTween.OnComplete(onComplete);
			}
			else
			{
				onComplete?.Invoke();
			}
		}

		private void FadeOutHand()
		{
			if (!(m_HandImage == null) && (m_FadeTween == null || !m_FadeTween.IsActive()) && !(m_HandImage.color.a <= 0f))
			{
				m_FadeTween = DOTween.To(() => m_HandImage.color.a, SetHandAlpha, 0f, m_FadeOutDuration).SetEase(Ease.OutQuad);
			}
		}

		private void RestoreHand()
		{
			m_FadeTween?.Kill();
			m_FadeTween = null;
			if (m_HandImage != null)
			{
				SetHandAlpha(m_HandAlpha);
			}
		}

		private void SetHandAlpha(float alpha)
		{
			Color color = m_HandImage.color;
			color.a = alpha;
			m_HandImage.color = color;
		}

		public void SetProgress(float progress)
		{
			m_Progress = Mathf.Clamp01(progress);
			Refresh();
		}

		private void Refresh()
		{
			if (m_HandImage != null)
			{
				Sprite sprite = ((m_IsPressed && m_PinchSprite != null) ? m_PinchSprite : m_OpenSprite);
				if (sprite != null && m_HandImage.sprite != sprite)
				{
					m_HandImage.sprite = sprite;
				}
				if (m_HasOrigin)
				{
					Vector2 screenOffset = m_Direction * (m_Progress * m_TargetDistance * (float)Screen.height);
					m_HandRect.anchoredPosition = m_HandOrigin + ScreenToLocalOffset(screenOffset);
				}
			}
			if (m_Arrow != null && m_Arrow.activeSelf != m_IsIdle)
			{
				m_Arrow.SetActive(m_IsIdle);
			}
		}

		private Vector2 ScreenToLocalOffset(Vector2 screenOffset)
		{
			if (screenOffset == Vector2.zero)
			{
				return Vector2.zero;
			}
			RectTransform rectTransform = m_HandRect.parent as RectTransform;
			if (rectTransform == null)
			{
				return screenOffset;
			}
			UnityEngine.Camera cam = null;
			Canvas canvas = m_HandImage.canvas;
			if (canvas != null && canvas.rootCanvas.renderMode != RenderMode.ScreenSpaceOverlay)
			{
				cam = canvas.rootCanvas.worldCamera;
			}
			RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, Vector2.zero, cam, out var localPoint);
			RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform, screenOffset, cam, out var localPoint2);
			return localPoint2 - localPoint;
		}
	}
}
