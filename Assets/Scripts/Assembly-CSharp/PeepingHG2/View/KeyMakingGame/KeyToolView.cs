using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.View.KeyMakingGame
{
	[RequireComponent(typeof(CanvasGroup))]
	public class KeyToolView : MonoBehaviour, IPointerClickHandler, IEventSystemHandler, IPointerEnterHandler, IPointerExitHandler
	{
		[SerializeField]
		private CanvasGroup m_CanvasGroup;

		[SerializeField]
		private KeyMakingToolType m_ToolType;

		[SerializeField]
		private Animator m_Animator;

		public Transform Tooltip;

		private IPPKeyToolViewDelegate m_Delegate;

		private Vector2 m_OriginalAnchoredPos;

		private Transform m_OriginalParent;

		private Vector2 m_OrigAnchorMin;

		private Vector2 m_OrigAnchorMax;

		private Vector2 m_OrigPivot;

		private bool isFloating;

		private Tween m_HighlightTween;

		public KeyMakingToolType ToolType => m_ToolType;

		public RectTransform RectTrans => transform as RectTransform;

		public Animator Animator => m_Animator;

		public void Init(IPPKeyToolViewDelegate d)
		{
			m_Delegate = d;
			m_OriginalAnchoredPos = RectTrans.anchoredPosition;
			m_OriginalParent = transform.parent;
			m_OrigAnchorMin = RectTrans.anchorMin;
			m_OrigAnchorMax = RectTrans.anchorMax;
			m_OrigPivot = RectTrans.pivot;
		}

		public void OnPointerClick(PointerEventData eventData)
		{
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				m_Delegate?.OnToolClicked(this);
			}
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			m_Delegate?.OnToolHoverEnter(this);
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			m_Delegate?.OnToolHoverExit(this);
		}

		public void SetHighlight(bool isHighlight)
		{
			if (!isFloating)
			{
				m_HighlightTween?.Kill();
				float endValue = (isHighlight ? (m_OriginalAnchoredPos.y + 32f) : m_OriginalAnchoredPos.y);
				m_HighlightTween = RectTrans.DOAnchorPosY(endValue, 0.25f);
			}
		}

		public void SetFloating(bool IsFloating, RectTransform floatLayer = null)
		{
			isFloating = IsFloating;
			m_HighlightTween?.Kill();
			m_CanvasGroup.blocksRaycasts = !isFloating;
			if (!isFloating)
			{
				RectTrans.anchorMin = m_OrigAnchorMin;
				RectTrans.anchorMax = m_OrigAnchorMax;
				RectTrans.pivot = m_OrigPivot;
				transform.SetParent(m_OriginalParent);
				RectTrans.anchoredPosition = m_OriginalAnchoredPos;
				return;
			}
			if (floatLayer != null)
			{
				transform.SetParent(floatLayer, worldPositionStays: false);
			}
			RectTransform rectTrans = RectTrans;
			RectTransform rectTrans2 = RectTrans;
			Vector2 vector = (RectTrans.pivot = new Vector2(0.5f, 0.5f));
			Vector2 anchorMin = (rectTrans2.anchorMax = vector);
			rectTrans.anchorMin = anchorMin;
			m_Animator.Play("Pickup", 0);
			transform.SetAsLastSibling();
		}
	}
}
