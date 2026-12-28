using System;
using Common.Utilities;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2
{
	public class PPInteractableArea_Cursor : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler
	{
		[SerializeField]
		private PPBaseCursorType m_FocusedCursorType;

		private bool m_IsHovering;

		private PPInteractableManager m_InteractableManager;

		private bool IsDialogueActive
		{
			get
			{
				if (m_InteractableManager != null)
				{
					return m_InteractableManager.HasDialogueStarted;
				}
				return false;
			}
		}

		private void OnEnable()
		{
			TryBindDialogueEvents();
		}

		private void OnDisable()
		{
			m_IsHovering = false;
		}

		private void OnDestroy()
		{
			UnbindDialogueEvents();
		}

		public void OnPointerEnter(PointerEventData eventData)
		{
			m_IsHovering = true;
			TryBindDialogueEvents();
			if (!IsDialogueActive)
			{
				Singleton<PPCursor>.Instance.SetCursor(m_FocusedCursorType);
			}
		}

		public void OnPointerExit(PointerEventData eventData)
		{
			m_IsHovering = false;
			Singleton<PPCursor>.Instance.SetCursor(PPBaseCursorType.Normal);
		}

		private void TryBindDialogueEvents()
		{
			if (m_InteractableManager == null && !(Singleton<PPMainApplication>.Instance == null))
			{
				PPInteractableManager interactableManager = Singleton<PPMainApplication>.Instance.InteractableManager;
				if (interactableManager != null)
				{
					m_InteractableManager = interactableManager;
					PPInteractableManager interactableManager2 = m_InteractableManager;
					interactableManager2.OnDialogueStarted = (PPSimpleEvent)Delegate.Combine(interactableManager2.OnDialogueStarted, new PPSimpleEvent(HandleDialogueStarted));
					PPInteractableManager interactableManager3 = m_InteractableManager;
					interactableManager3.OnDialogueEnded = (PPSimpleEvent)Delegate.Combine(interactableManager3.OnDialogueEnded, new PPSimpleEvent(HandleDialogueEnded));
				}
			}
		}

		private void UnbindDialogueEvents()
		{
			if (m_InteractableManager != null)
			{
				PPInteractableManager interactableManager = m_InteractableManager;
				interactableManager.OnDialogueStarted = (PPSimpleEvent)Delegate.Remove(interactableManager.OnDialogueStarted, new PPSimpleEvent(HandleDialogueStarted));
				PPInteractableManager interactableManager2 = m_InteractableManager;
				interactableManager2.OnDialogueEnded = (PPSimpleEvent)Delegate.Remove(interactableManager2.OnDialogueEnded, new PPSimpleEvent(HandleDialogueEnded));
				m_InteractableManager = null;
			}
		}

		private void HandleDialogueStarted()
		{
			if (m_IsHovering)
			{
				Singleton<PPCursor>.Instance.SetCursor(PPBaseCursorType.Normal);
			}
		}

		private void HandleDialogueEnded()
		{
			if (m_IsHovering)
			{
				Singleton<PPCursor>.Instance.SetCursor(m_FocusedCursorType);
			}
		}
	}
}
