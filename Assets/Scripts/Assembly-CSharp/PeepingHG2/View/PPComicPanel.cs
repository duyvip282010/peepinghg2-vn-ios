using DG.Tweening;
using UnityEngine;

namespace PeepingHG2.View
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(RectTransform))]
	public class PPComicPanel : MonoBehaviour
	{
		public enum EntranceType
		{
			[InspectorName("無（只靠 Animator）")]
			None = 0,
			[InspectorName("滑入")]
			Slide = 1,
			[InspectorName("淡入")]
			Fade = 2,
			[InspectorName("放大彈出")]
			Pop = 3
		}

		[Header("內建入場")]
		[SerializeField]
		[Tooltip("入場方式；選「無」就只播底下 Animator 的 clip")]
		private EntranceType m_Entrance = EntranceType.Slide;

		[SerializeField]
		[Tooltip("滑入的起點：相對終點的偏移（640×360 畫面的像素）。例：(-160, 0) 從左邊滑進來")]
		private Vector2 m_SlideFrom = new Vector2(-160f, 0f);

		[SerializeField]
		[Tooltip("放大彈出的起始縮放")]
		private float m_PopFromScale = 0.6f;

		[SerializeField]
		[Tooltip("滑入／放大彈出時是否同時淡入")]
		private bool m_FadeWithEntrance = true;

		[SerializeField]
		[Tooltip("入場秒數")]
		private float m_EntranceDuration = 0.35f;

		[SerializeField]
		[Tooltip("入場曲線")]
		private Ease m_Ease = Ease.OutCubic;

		[Header("動畫長度")]
		[SerializeField]
		[Tooltip("「播放分鏡格」推進秒數填 -1 時要等多久。0＝自動：取入場秒數與底下 Animator 目前 clip 長度的最大值")]
		private float m_DurationOverride;

		private RectTransform m_RectTransform;

		private CanvasGroup m_CanvasGroup;

		private bool m_RestCaptured;

		private Vector2 m_RestPosition;

		private Vector3 m_RestScale;

		private DG.Tweening.Sequence m_Entering;

		public string PanelId => gameObject.name;

		private RectTransform RectTransform
		{
			get
			{
				if (m_RectTransform == null)
				{
					m_RectTransform = (RectTransform)transform;
				}
				return m_RectTransform;
			}
		}

		private CanvasGroup CanvasGroup
		{
			get
			{
				if (m_CanvasGroup == null && !TryGetComponent<CanvasGroup>(out m_CanvasGroup))
				{
					m_CanvasGroup = gameObject.AddComponent<CanvasGroup>();
					m_CanvasGroup.blocksRaycasts = false;
					m_CanvasGroup.interactable = false;
				}
				return m_CanvasGroup;
			}
		}

		public float Play()
		{
			CaptureRestPose();
			KillEntering();
			gameObject.SetActive(value: false);
			RectTransform.anchoredPosition = m_RestPosition;
			RectTransform.localScale = m_RestScale;
			if (m_CanvasGroup != null || m_Entrance != EntranceType.None)
			{
				CanvasGroup.alpha = 1f;
			}
			gameObject.SetActive(value: true);
			float a = PlayEntrance();
			if (m_DurationOverride > 0f)
			{
				return m_DurationOverride;
			}
			return Mathf.Max(a, GetAnimatorDuration());
		}

		public void Close()
		{
			KillEntering();
			gameObject.SetActive(value: false);
		}

		private float PlayEntrance()
		{
			if (m_Entrance == EntranceType.None)
			{
				return 0f;
			}
			float num = Mathf.Max(0f, m_EntranceDuration);
			m_Entering = DOTween.Sequence().SetLink(gameObject);
			switch (m_Entrance)
			{
			case EntranceType.Slide:
				RectTransform.anchoredPosition = m_RestPosition + m_SlideFrom;
				m_Entering.Join(RectTransform.DOAnchorPos(m_RestPosition, num).SetEase(m_Ease));
				if (m_FadeWithEntrance)
				{
					JoinFade(num);
				}
				break;
			case EntranceType.Fade:
				JoinFade(num);
				break;
			case EntranceType.Pop:
				RectTransform.localScale = m_RestScale * m_PopFromScale;
				m_Entering.Join(RectTransform.DOScale(m_RestScale, num).SetEase(m_Ease));
				if (m_FadeWithEntrance)
				{
					JoinFade(num);
				}
				break;
			}
			return num;
		}

		private void JoinFade(float duration)
		{
			CanvasGroup.alpha = 0f;
			m_Entering.Join(CanvasGroup.DOFade(1f, duration));
		}

		private float GetAnimatorDuration()
		{
			float num = 0f;
			Animator[] componentsInChildren = GetComponentsInChildren<Animator>();
			foreach (Animator animator in componentsInChildren)
			{
				if (animator.isActiveAndEnabled && !(animator.runtimeAnimatorController == null))
				{
					animator.Update(0f);
					AnimatorStateInfo currentAnimatorStateInfo = animator.GetCurrentAnimatorStateInfo(0);
					if (currentAnimatorStateInfo.length > num)
					{
						num = currentAnimatorStateInfo.length;
					}
				}
			}
			return num;
		}

		private void CaptureRestPose()
		{
			if (!m_RestCaptured)
			{
				m_RestCaptured = true;
				m_RestPosition = RectTransform.anchoredPosition;
				m_RestScale = RectTransform.localScale;
			}
		}

		private void KillEntering()
		{
			if (m_Entering != null && m_Entering.IsActive())
			{
				m_Entering.Kill();
			}
			m_Entering = null;
		}

		private void OnDestroy()
		{
			KillEntering();
		}
	}
}
