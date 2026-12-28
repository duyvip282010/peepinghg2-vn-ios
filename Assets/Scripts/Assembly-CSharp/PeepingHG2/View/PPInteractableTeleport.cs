using System.Collections;
using Common.Utilities;
using PeepingHG2.Manager;
using PeepingHG2.Model;
using UnityEngine;

namespace PeepingHG2.View
{
	public class PPInteractableTeleport : MonoBehaviour, IPPInteractableObjStateViewDelegate
	{
		[Header("Interaction Component")]
		[SerializeField]
		private PPInteractableObjStateView m_InteractStateView;

		[Header("Animation Settings")]
		[SerializeField]
		private Animator m_Animator;

		[SerializeField]
		private string m_AnimationTriggerName;

		[Tooltip("Time to wait before teleporting (duration of the animation)")]
		[SerializeField]
		private float m_AnimationDuration = 1f;

		[Header("Teleport Settings")]
		[SerializeField]
		private PPLocationType m_TargetLocation;

		[SerializeField]
		private Vector3 m_TargetPosition;

		[SerializeField]
		private bool m_HasCustomFade;

		[SerializeField]
		private float m_FadeDuration = 0.5f;

		public bool IsAllowedToInteractWhenUncontrollable => false;

		private void Start()
		{
			if (Singleton<PPSceneFinder>.Instance != null && Singleton<PPSceneFinder>.Instance.PlayerView != null && m_InteractStateView != null)
			{
				m_InteractStateView.Init(this, Singleton<PPSceneFinder>.Instance.PlayerView);
			}
		}

		public void HandleInteract()
		{
			StartCoroutine(TeleportRoutine());
		}

		public void HandleTriggerEnter(Collider2D collision)
		{
		}

		public void HandleTriggerExit(Collider2D collision)
		{
		}

		private IEnumerator TeleportRoutine()
		{
			if (m_Animator != null && !string.IsNullOrEmpty(m_AnimationTriggerName))
			{
				m_Animator.SetTrigger(m_AnimationTriggerName);
				yield return new WaitForSeconds(m_AnimationDuration);
			}
			if (Singleton<PPMainApplication>.Instance != null && Singleton<PPMainApplication>.Instance.GameManager != null)
			{
				Singleton<PPMainApplication>.Instance.GameManager.TeleportToLocation(m_TargetLocation, m_TargetPosition, null, null, m_HasCustomFade, m_FadeDuration);
			}
		}

		public bool CheckStoryModelnMonitorMode()
		{
			return false;
		}
	}
}
