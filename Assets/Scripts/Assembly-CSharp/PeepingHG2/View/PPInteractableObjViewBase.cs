using System;
using Common.Utilities;
using PeepingHG2.Character;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPInteractableObjViewBase : MonoBehaviour, IPPInteractableObjStateViewDelegate
	{
		[Header("用於觸發劇情的 id。同時也是透過這個 id 來設定情境")]
		public PPTriggerId TriggerId;

		[SerializeField]
		protected Transform m_Trans;

		[SerializeField]
		protected PPInteractableObjStateView m_CurrentStateView;

		[SerializeField]
		protected bool m_IsAllowedToInteractWhenUncontrollable;

		protected PPInteractableObjModel m_Model;

		protected PPInteractableManager m_InteractableManager;

		public bool IsAllowedToInteractWhenUncontrollable => m_IsAllowedToInteractWhenUncontrollable;

		public Vector2 InteractPosition => ((m_Trans != null) ? m_Trans : transform).position;

		public virtual void Init(CharacterView_Protagonist playerView, PPInteractableObjModel model, PPInteractableManager interactableManager)
		{
			m_CurrentStateView?.Init(this, playerView, interactableManager);
			m_Model = model;
			PPInteractableObjModel model2 = m_Model;
			model2.OnModelUpdated = (PPSimpleEvent)Delegate.Combine(model2.OnModelUpdated, new PPSimpleEvent(HandleModelUpdated));
			m_InteractableManager = interactableManager;
		}

		protected virtual void HandleModelUpdated()
		{
		}

		protected virtual void OnDestroy()
		{
			if (m_Model != null)
			{
				PPInteractableObjModel model = m_Model;
				model.OnModelUpdated = (PPSimpleEvent)Delegate.Remove(model.OnModelUpdated, new PPSimpleEvent(HandleModelUpdated));
			}
		}

		public virtual void UpdateTriggerHighlight(bool highlight)
		{
		}

		public virtual void HandleTriggerEnter(Collider2D collision)
		{
		}

		public virtual void HandleTriggerExit(Collider2D collision)
		{
		}

		public virtual void HandleInteract()
		{
		}

		public virtual bool CheckStoryModelnMonitorMode()
		{
			if (string.IsNullOrEmpty(TriggerId.Id))
			{
				return false;
			}
			return Singleton<PPMainApplication>.Instance.StoryManager.TryGetStoryModelByTriggerId(TriggerId.Id)?.NeedModel.IsMonitor ?? false;
		}

		public virtual Transform GetBubbleAnchor()
		{
			if (m_Trans == null || !m_Trans.gameObject.activeInHierarchy)
			{
				return null;
			}
			return m_Trans;
		}
	}
}
