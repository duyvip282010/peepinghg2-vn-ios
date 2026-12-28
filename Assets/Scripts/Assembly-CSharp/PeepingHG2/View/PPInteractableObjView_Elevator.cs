using System.Collections.Generic;
using Common.Utilities;
using DG.Tweening;
using PeepingHG2.Character;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPInteractableObjView_Elevator : PPInteractableObjView_Animation
	{
		[Header("可以互動的區域")]
		[SerializeField]
		private List<PPInteractableObjStateView> m_StateViews;

		[SerializeField]
		private Transform m_InElevatorPosition;

		[SerializeField]
		private Transform m_OutElevatorPosition;

		private bool m_IsWaitingDoorOpen;

		private bool m_IsWalkingIn;

		private bool IsEntering
		{
			get
			{
				if (m_IsWaitingDoorOpen)
				{
					return true;
				}
				if (!m_IsWalkingIn)
				{
					return false;
				}
				CharacterPathfinding_2DTopDown moveAI = Singleton<PPSceneFinder>.Instance.PlayerView.MoveAI;
				if (moveAI.HasPath)
				{
					return moveAI.Destination == m_InElevatorPosition.position;
				}
				return false;
			}
		}

		public override void Init(CharacterView_Protagonist playerView, PPInteractableObjModel model, PPInteractableManager interactableManager)
		{
			foreach (PPInteractableObjStateView stateView in m_StateViews)
			{
				stateView.Init(this, playerView, interactableManager);
			}
			base.Init(playerView, model, interactableManager);
		}

		protected override void HandleModelUpdated()
		{
			gameObject.SetActive(m_Model.IsShow);
		}

		public override void HandleTriggerEnter(Collider2D collision)
		{
			if (collision.CompareTag("Player"))
			{
				ShowElevatorPage();
			}
		}

		public override void HandleInteract()
		{
			ShowElevatorPage();
		}

		private void ShowElevatorPage()
		{
			if (IsEntering || Singleton<PPMainApplication>.Instance.TriggerStoryByTriggerId(TriggerId))
			{
				return;
			}
			m_IsWaitingDoorOpen = true;
			m_IsWalkingIn = false;
			m_Animator.Play("Open");
			CharacterView_Protagonist playerView = Singleton<PPSceneFinder>.Instance.PlayerView;
			PPPage.Instance.ShowBlock();
			DOTween.Sequence().AppendInterval(1f).AppendCallback(() =>
			{
				m_IsWaitingDoorOpen = false;
				m_IsWalkingIn = true;
				playerView.ForceSearchPath(m_InElevatorPosition.position, () =>
				{
					m_IsWalkingIn = false;
					PPPage.Instance.ShowElevator(null, () =>
					{
						m_Animator.Play("Closed_Idle");
					}, hasCustomDuration: false, 0.5f, () =>
					{
						playerView.ForceSearchPath(m_OutElevatorPosition.position, () =>
						{
							m_Animator.Play("Close");
						});
					});
				});
			})
				.Play();
		}
	}
}
