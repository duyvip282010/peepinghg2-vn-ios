using UnityEngine;

namespace PeepingHG2.View
{
	[RequireComponent(typeof(Collider2D))]
	public class PPInteractableArea_Proximity : MonoBehaviour
	{
		[Header("要轉交的互動區。留空會自動往父層找")]
		[SerializeField]
		private PPInteractableArea m_Owner;

		public PPInteractableArea Owner => m_Owner;

		private void Awake()
		{
			if (m_Owner == null)
			{
				m_Owner = GetComponentInParent<PPInteractableArea>();
			}
		}

		private void OnTriggerEnter2D(Collider2D collision)
		{
			if (!(m_Owner == null))
			{
				m_Owner.NotifyPlayerEnter(collision);
			}
		}

		private void OnTriggerExit2D(Collider2D collision)
		{
			if (!(m_Owner == null))
			{
				m_Owner.NotifyPlayerExit(collision);
			}
		}
	}
}
