using System;
using System.Collections;
using System.Collections.Generic;
using Common.Utilities;
using PeepingHG2.Character;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using UnityEngine;
using UnityEngine.EventSystems;

namespace PeepingHG2.View
{
	public class PPInteractableObjStateView : MonoBehaviour, IPPInteractableAreaDelegate
	{
		[SerializeField]
		private PPInteractableArea m_InteractableArea;

		[SerializeField]
		private List<OutlineController> m_TargetOutlineController;

		[Header("UI ref")]
		[SerializeField]
		private Transform m_BubbleAnchor;

		[SerializeField]
		private GameObject m_InteractIndicator_Monitor;

		[Header("面向設定 (選填)")]
		[SerializeField]
		private Animator m_InteractAnimator;

		[SerializeField]
		private bool m_UpdateFacingDirection;

		private bool IsTouchAreaActive;

		private bool m_IsMonitorModeActiveInternal;

		private bool m_IsPointerHighlight;

		private bool m_IsTriggerHighlight;

		protected IPPInteractableObjStateViewDelegate m_Delegate;

		private PPInteractableManager m_InteractableManager;

		private Coroutine m_HoverCheckCoroutine;

		public Transform BubbleAnchor => m_BubbleAnchor;

		public bool IsAllowedToInteractWhenUncontrollable => m_Delegate.IsAllowedToInteractWhenUncontrollable;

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

		public void Init(IPPInteractableObjStateViewDelegate d, CharacterView_Protagonist playerView, PPInteractableManager interactableManager = null)
		{
			m_Delegate = d;
			m_InteractableArea?.Init(playerView, this);
			m_InteractableArea?.gameObject.SetActive(value: true);
			PPMainApplication instance = Singleton<PPMainApplication>.Instance;
			instance.OnMonitorModeChanged = (PPSimpleEvent)Delegate.Combine(instance.OnMonitorModeChanged, new PPSimpleEvent(HandleOnMonitorModeChanged));
			BindDialogueEvents(interactableManager ?? Singleton<PPMainApplication>.Instance.InteractableManager);
			IsTouchAreaActive = true;
			m_IsMonitorModeActiveInternal = false;
			HandleOnMonitorModeChanged();
		}

		private void BindDialogueEvents(PPInteractableManager manager)
		{
			if (manager != null && manager != m_InteractableManager)
			{
				UnbindDialogueEvents();
				m_InteractableManager = manager;
				PPInteractableManager interactableManager = m_InteractableManager;
				interactableManager.OnDialogueStarted = (PPSimpleEvent)Delegate.Combine(interactableManager.OnDialogueStarted, new PPSimpleEvent(HandleDialogueStateChanged));
				PPInteractableManager interactableManager2 = m_InteractableManager;
				interactableManager2.OnDialogueEnded = (PPSimpleEvent)Delegate.Combine(interactableManager2.OnDialogueEnded, new PPSimpleEvent(HandleDialogueStateChanged));
			}
		}

		private void UnbindDialogueEvents()
		{
			if (m_InteractableManager != null)
			{
				PPInteractableManager interactableManager = m_InteractableManager;
				interactableManager.OnDialogueStarted = (PPSimpleEvent)Delegate.Remove(interactableManager.OnDialogueStarted, new PPSimpleEvent(HandleDialogueStateChanged));
				PPInteractableManager interactableManager2 = m_InteractableManager;
				interactableManager2.OnDialogueEnded = (PPSimpleEvent)Delegate.Remove(interactableManager2.OnDialogueEnded, new PPSimpleEvent(HandleDialogueStateChanged));
				m_InteractableManager = null;
			}
		}

		private void HandleDialogueStateChanged()
		{
			RefreshHighlight();
		}

		public void SetActive(bool active)
		{
			gameObject.SetActive(active);
			if (active)
			{
				UpdateInteractableAreaInMonitorMode();
			}
		}

		private void SetHighlight(bool highlight)
		{
			if (m_TargetOutlineController == null)
			{
				return;
			}
			foreach (OutlineController item in m_TargetOutlineController)
			{
				if (item != null)
				{
					item.SetHighlight(highlight);
				}
			}
		}

		private void UpdateInteractableAreaInMonitorMode()
		{
			if (Singleton<PPMainApplication>.Instance.IsMonitorActive && !(m_InteractableArea == null))
			{
				bool active = m_Delegate.CheckStoryModelnMonitorMode();
				if (!m_IsMonitorModeActiveInternal)
				{
					IsTouchAreaActive = m_InteractableArea.gameObject.activeSelf;
					m_IsMonitorModeActiveInternal = true;
				}
				m_InteractableArea?.gameObject.SetActive(active);
				if (m_InteractIndicator_Monitor != null)
				{
					m_InteractIndicator_Monitor.SetActive(active);
				}
			}
		}

		private void HandleOnMonitorModeChanged()
		{
			if (m_Delegate == null || Singleton<PPMainApplication>.Instance == null)
			{
				return;
			}
			if (Singleton<PPMainApplication>.Instance.IsMonitorActive)
			{
				if (!(m_InteractableArea == null))
				{
					bool active = m_Delegate.CheckStoryModelnMonitorMode();
					if (!m_IsMonitorModeActiveInternal)
					{
						IsTouchAreaActive = m_InteractableArea.gameObject.activeSelf;
						m_IsMonitorModeActiveInternal = true;
					}
					m_InteractableArea?.gameObject.SetActive(active);
					if (m_InteractIndicator_Monitor != null)
					{
						m_InteractIndicator_Monitor.SetActive(active);
					}
					m_IsPointerHighlight = false;
					m_IsTriggerHighlight = false;
					RefreshHighlight();
				}
				return;
			}
			if (m_IsMonitorModeActiveInternal)
			{
				if (m_InteractableArea != null)
				{
					m_InteractableArea.gameObject.SetActive(IsTouchAreaActive);
				}
				m_IsMonitorModeActiveInternal = false;
			}
			if (m_InteractIndicator_Monitor != null)
			{
				m_InteractIndicator_Monitor.SetActive(value: false);
			}
		}

		public void UpdatePointerHighlight(bool highlight)
		{
			m_IsPointerHighlight = highlight;
			RefreshHighlight();
		}

		public void UpdateTriggerHighlight(bool highlight)
		{
			m_IsTriggerHighlight = highlight;
			RefreshHighlight();
		}

		private void RefreshHighlight()
		{
			if (m_InteractableManager == null && Singleton<PPMainApplication>.Instance != null)
			{
				BindDialogueEvents(Singleton<PPMainApplication>.Instance.InteractableManager);
			}
			bool flag = m_IsPointerHighlight || m_IsTriggerHighlight;
			SetHighlight(flag && !IsDialogueActive);
		}

		public virtual void HandlePointerClick(PointerEventData eventData, Vector3? approachPos = null)
		{
			bool flag = Singleton<PPMainApplication>.Instance != null && Singleton<PPMainApplication>.Instance.IsMonitorActive;
			if (m_UpdateFacingDirection && m_InteractAnimator != null && approachPos.HasValue && !flag)
			{
				UpdateInteractDirection(approachPos.Value);
			}
			HandleInteract();
		}

		private void UpdateInteractDirection(Vector3 targetPos)
		{
			Vector2 vector = (targetPos - transform.position).normalized;
			Vector2 zero = Vector2.zero;
			zero = ((!(Mathf.Abs(vector.x) > Mathf.Abs(vector.y))) ? new Vector2(0f, Mathf.Sign(vector.y)) : new Vector2(Mathf.Sign(vector.x), 0f));
			m_InteractAnimator.SetFloat("InteractDirX", zero.x);
			m_InteractAnimator.SetFloat("InteractDirY", zero.y);
		}

		public virtual void HandlePointerEnter(PointerEventData eventData)
		{
			StartHoverCheck();
		}

		public virtual void HandlePointerExit(PointerEventData eventData)
		{
			StopHoverCheck();
		}

		public virtual void HandleTriggerEnter(Collider2D collision)
		{
			m_Delegate.HandleTriggerEnter(collision);
		}

		public virtual void HandleTriggerExit(Collider2D collision)
		{
			m_Delegate.HandleTriggerExit(collision);
		}

		public virtual void HandleInteract()
		{
			m_Delegate.HandleInteract();
		}

		private void OnDestroy()
		{
			if (Singleton<PPMainApplication>.Instance != null)
			{
				PPMainApplication instance = Singleton<PPMainApplication>.Instance;
				instance.OnMonitorModeChanged = (PPSimpleEvent)Delegate.Remove(instance.OnMonitorModeChanged, new PPSimpleEvent(HandleOnMonitorModeChanged));
			}
			UnbindDialogueEvents();
		}

		private void OnDisable()
		{
			if (m_HoverCheckCoroutine != null)
			{
				StopCoroutine(m_HoverCheckCoroutine);
				m_HoverCheckCoroutine = null;
			}
			m_IsPointerHighlight = false;
		}

		private void StartHoverCheck()
		{
			StopHoverCheck();
			UpdatePointerHighlight(highlight: true);
			m_HoverCheckCoroutine = StartCoroutine(HoverCheckRoutine());
		}

		private void StopHoverCheck()
		{
			if (m_HoverCheckCoroutine != null)
			{
				StopCoroutine(m_HoverCheckCoroutine);
				m_HoverCheckCoroutine = null;
			}
			UpdatePointerHighlight(highlight: false);
		}

		private IEnumerator HoverCheckRoutine()
		{
			WaitForSeconds wait = new WaitForSeconds(0.2f);
			do
			{
				yield return wait;
				if (m_InteractableArea == null)
				{
					StopHoverCheck();
					yield break;
				}
			}
			while (m_InteractableArea.IsMouseOver());
			StopHoverCheck();
		}
	}
}
