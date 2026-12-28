using System.Collections.Generic;
using PeepingHG2.Character;
using PeepingHG2.Event;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPInteractableObjView : PPInteractableObjViewBase, IPPInteractableObjStateViewDelegate
	{
		[Space]
		[Header("狀態清單，根據劇情設定的 id 放上對應的物件")]
		[SerializeField]
		private List<string> m_States;

		[Header("狀態對應的物件")]
		[SerializeField]
		private List<PPInteractableObjStateView> m_StateViews;

		protected Dictionary<string, PPInteractableObjStateView> m_StateViewsDic = new Dictionary<string, PPInteractableObjStateView>();

		public PPSimpleEvent OnStateViewUpdated;

		protected CharacterView_Protagonist m_PlayerView;

		public override void Init(CharacterView_Protagonist playerView, PPInteractableObjModel model, PPInteractableManager interactableManager)
		{
			m_StateViewsDic = new Dictionary<string, PPInteractableObjStateView>();
			for (int i = 0; i < m_States.Count; i++)
			{
				m_StateViewsDic.Add(m_States[i], m_StateViews[i]);
			}
			foreach (PPInteractableObjStateView stateView in m_StateViews)
			{
				stateView.Init(this, playerView, interactableManager);
			}
			m_PlayerView = playerView;
			base.Init(playerView, model, interactableManager);
		}

		protected override void HandleModelUpdated()
		{
			if (!m_Model.IsShow)
			{
				foreach (PPInteractableObjStateView value in m_StateViewsDic.Values)
				{
					value.SetActive(active: false);
				}
				return;
			}
			foreach (KeyValuePair<string, PPInteractableObjStateView> item in m_StateViewsDic)
			{
				bool flag = item.Key == m_Model.State;
				if (flag)
				{
					m_CurrentStateView = item.Value;
				}
				item.Value.SetActive(flag);
			}
			if (m_Model.LocationType != PPLocationType.FixedObject)
			{
				m_Trans.position = m_Model.Position;
				OnStateViewUpdated?.Invoke();
			}
		}

		public override void HandleTriggerEnter(Collider2D collision)
		{
			m_InteractableManager.RegisterInteractableObj(m_Model);
		}

		public override void HandleTriggerExit(Collider2D collision)
		{
			m_InteractableManager.UnregisterInteractableObj(m_Model);
		}

		public override void UpdateTriggerHighlight(bool highlight)
		{
			bool flag = false;
			foreach (PPInteractableObjStateView stateView in m_StateViews)
			{
				if (!(stateView == null) && (!highlight || stateView.gameObject.activeInHierarchy))
				{
					stateView.UpdateTriggerHighlight(highlight);
					flag = true;
				}
			}
			if (!flag && m_CurrentStateView != null)
			{
				m_CurrentStateView.UpdateTriggerHighlight(highlight);
			}
		}

		public override void HandleInteract()
		{
			m_InteractableManager.HandleInteract(m_Model.Id);
		}

		public override Transform GetBubbleAnchor()
		{
			if (m_CurrentStateView == null || !m_CurrentStateView.gameObject.activeInHierarchy)
			{
				return null;
			}
			Transform bubbleAnchor = m_CurrentStateView.BubbleAnchor;
			if (bubbleAnchor == null)
			{
				return base.GetBubbleAnchor();
			}
			if (!bubbleAnchor.gameObject.activeInHierarchy)
			{
				return null;
			}
			return bubbleAnchor;
		}
	}
}
