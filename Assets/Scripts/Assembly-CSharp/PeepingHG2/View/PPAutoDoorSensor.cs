using UnityEngine;

namespace PeepingHG2.View
{
	[RequireComponent(typeof(Collider2D))]
	public class PPAutoDoorSensor : MonoBehaviour
	{
		private PPAutoDoorView m_Owner;

		public void SetOwner(PPAutoDoorView owner)
		{
			m_Owner = owner;
		}

		private void Awake()
		{
			if (m_Owner == null)
			{
				m_Owner = GetComponentInParent<PPAutoDoorView>();
			}
		}

		private void OnDisable()
		{
			if (!(m_Owner == null))
			{
				if (!gameObject.activeSelf || !enabled)
				{
					m_Owner.NotifySensorCleared(this);
				}
				else
				{
					m_Owner.ForgetSensor(this);
				}
			}
		}

		private void OnTriggerEnter2D(Collider2D collision)
		{
			if (!(m_Owner == null))
			{
				m_Owner.NotifyEnter(this, collision);
			}
		}

		private void OnTriggerExit2D(Collider2D collision)
		{
			if (!(m_Owner == null))
			{
				m_Owner.NotifyExit(this, collision);
			}
		}
	}
}
