using Common.Utilities;
using PeepingHG2.Event;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.View
{
	public class PPDragInteractionArea : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, IBeginDragHandler, IDragHandler, IEndDragHandler
	{
		public delegate void DragProgressDelegate(float normalizedProgress);

		public string AreaId;

		private Vector2 m_DragDirection = Vector2.up;

		private float m_TargetDistance = 0.5f;

		private float m_CurrentDragPixels;

		private bool m_IsDragging;

		private PeepingHG2.PPBaseCursorType m_HoverCursor = PeepingHG2.PPBaseCursorType.Interactable;

		private PPDragHint m_Hint;

		private bool m_IsClosing;

		[Tooltip("按住拖曳時隱藏滑鼠游標，放開再顯示（手套提示會代替游標）")]
		public bool HideCursorWhilePressed = true;

		private bool m_HidCursor;

		private bool m_SetHoverCursor;

		public event DragProgressDelegate OnDragProgress;

		public event PPSimpleEvent OnDragEnd;

		public event PPSimpleEvent OnPress;

		public event PPSimpleEvent OnReleaseWithoutDrag;

		private void OnDisable()
		{
			ShowCursorIfHidden();
			if (m_SetHoverCursor)
			{
				m_SetHoverCursor = false;
				PPCursor instance = Singleton<PPCursor>.Instance;
				if (instance != null)
				{
					instance.SetCursor(PeepingHG2.PPBaseCursorType.Normal);
				}
			}
		}

		private void HideCursor()
		{
			if (HideCursorWhilePressed && Cursor.visible)
			{
				Cursor.visible = false;
				m_HidCursor = true;
			}
		}

		private void ShowCursorIfHidden()
		{
			if (m_HidCursor)
			{
				Cursor.visible = true;
				m_HidCursor = false;
			}
		}

		public void Init(Vector2 direction, float targetDistance, PeepingHG2.PPBaseCursorType hoverCursor)
		{
			m_DragDirection = direction.normalized;
			m_TargetDistance = targetDistance;
			m_HoverCursor = hoverCursor;
			m_CurrentDragPixels = 0f;
			m_IsDragging = false;
			m_IsClosing = false;
			if (m_Hint == null)
			{
				m_Hint = GetComponent<PPDragHint>();
			}
			if (m_Hint != null)
			{
				m_Hint.Init(direction, targetDistance);
			}
		}

		public void UpdateHintProgress(float progress)
		{
			if (m_Hint != null)
			{
				m_Hint.SetProgress(progress);
			}
		}

		public void SetHintIdle()
		{
			if (m_Hint != null)
			{
				m_Hint.SetIdle();
			}
		}

		public void FadeOutAndDeactivate()
		{
			m_IsClosing = true;
			if (m_Hint == null)
			{
				gameObject.SetActive(value: false);
				return;
			}
			m_Hint.FadeOut(() =>
			{
				if (m_IsClosing)
				{
					gameObject.SetActive(value: false);
				}
			});
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			if (!m_IsClosing && !m_IsDragging)
			{
				Singleton<PPCursor>.Instance.SetCursor(m_HoverCursor);
				m_SetHoverCursor = true;
			}
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			if (!m_IsDragging)
			{
				Singleton<PPCursor>.Instance.SetCursor(PeepingHG2.PPBaseCursorType.Normal);
				m_SetHoverCursor = false;
			}
		}

		public void OnPointerDown(PointerEventData eventData)
		{
			if (!m_IsClosing)
			{
				HideCursor();
				if (m_Hint != null)
				{
					m_Hint.SetPressed(pressed: true);
				}
				OnPress?.Invoke();
			}
		}

		public void OnPointerUp(PointerEventData eventData)
		{
			ShowCursorIfHidden();
			if (!m_IsClosing)
			{
				if (m_Hint != null)
				{
					m_Hint.SetPressed(pressed: false);
				}
				if (!m_IsDragging)
				{
					OnReleaseWithoutDrag?.Invoke();
				}
			}
		}

		public void OnBeginDrag(PointerEventData eventData)
		{
			m_IsDragging = true;
			Singleton<PPCursor>.Instance.SetCursor(m_HoverCursor);
			m_SetHoverCursor = true;
		}

		public void OnDrag(PointerEventData eventData)
		{
			float num = Screen.height;
			float num2 = Vector2.Dot(eventData.delta, m_DragDirection);
			m_CurrentDragPixels += num2;
			float num3 = m_TargetDistance * num;
			float normalizedProgress = Mathf.Clamp01(m_CurrentDragPixels / num3);
			OnDragProgress?.Invoke(normalizedProgress);
		}

		public void OnEndDrag(PointerEventData eventData)
		{
			m_IsDragging = false;
			Singleton<PPCursor>.Instance.SetCursor(PeepingHG2.PPBaseCursorType.Normal);
			m_SetHoverCursor = false;
			OnDragEnd?.Invoke();
		}

		public void ResetProgress()
		{
			m_CurrentDragPixels = 0f;
		}

		public void ForceSetProgress(float progress)
		{
			float num = m_TargetDistance * (float)Screen.height;
			m_CurrentDragPixels = progress * num;
		}
	}
}
